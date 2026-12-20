using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using static Upatcher;
using static Helpers;
using J2534DotNet;
using static LoggerUtils;

namespace UniversalPatcher
{
    /// <summary>
    /// GM ALDL 8192 baud (OBD1) on a serial port: FTDI / TTL serial adapter on the ALDL data pin (one wire, the adapter
    /// usually echoes what we send).
    /// Frame: id, length (0x52 + total bytes), mode, data..., checksum (sum of all bytes = 0).
    /// Requests: mode 1 data list "F4 57 01 nn cs" (message nn), older ECMs "80 56 01 cs" (no message number),
    /// mode 8 silence chatter "F4 56 08 cs", mode 0 return to normal "F4 56 00 cs".
    /// </summary>
    public class AldlDevice : SerialDevice
    {
        public const string DeviceType = "ALDL 8192 baud";

        // Logger parameters of an ALDL data list are passive PIDs with Address = StreamBase | id << 8 | message
        public const int StreamBase = 0x0A1D0000;
        public const int NoMessageNumber = 0xFF;       // Mode 1 request without message number (1227165 etc.)

        public static int StreamAddress(int msgId, int message) { return StreamBase | (msgId & 0xFF) << 8 | (message & 0xFF); }
        public static bool IsStreamAddress(int address) { return (address & 0x7FFF0000) == StreamBase; }
        public static int StreamId(int address) { return (address >> 8) & 0xFF; }
        public static int StreamMessage(int address) { return address & 0xFF; }

        private readonly object portLock = new object();

        /// <summary>
        /// null = not known yet, detected from the first request
        /// </summary>
        public bool? Echo { get; set; }

        public int ReplyTimeout { get; set; } = 300;
        public int BaudRate { get; private set; } = 8192;

        public AldlDevice(IPort port) : base(port)
        {
            this.LogDeviceType = DataLogger.LoggingDevType.ALDL;
            this.MaxSendSize = 200;
            this.MaxReceiveSize = 200;
        }

        public override string GetDeviceType()
        {
            return DeviceType;
        }

        public override bool Initialize(int BaudRate, J2534InitParameters j2534Init)
        {
            try
            {
                Logger("Initializing " + this.ToString());
                SerialPortConfiguration configuration = new SerialPortConfiguration();
                configuration.BaudRate = 8192;      // FTDI and most USB serial drivers accept 8192 directly
                configuration.Timeout = 500;
                configuration.RtsEnable = false;
                configuration.DtrEnable = false;
                this.Port.OpenAsync(configuration);
                this.Port.DiscardBuffers();
                this.Connected = true;
                Logger("ALDL port open, 8192 baud. Switch ignition on before logging");
                return true;
            }
            catch (Exception ex)
            {
                LoggerBold("ALDL: unable to open port: " + ex.Message);
                return false;
            }
        }

        public static byte Checksum(byte[] b, int count)
        {
            int s = 0;
            for (int i = 0; i < count; i++) s += b[i];
            return (byte)((0x100 - (s & 0xFF)) & 0xFF);
        }

        public static bool ChecksumOk(byte[] frame)
        {
            int s = 0;
            foreach (byte x in frame) s += x;
            return (s & 0xFF) == 0;
        }

        /// <summary>
        /// Request bytes (id, length, mode, data) + checksum
        /// </summary>
        public static byte[] MakeFrame(int id, int mode, params byte[] data)
        {
            byte[] f = new byte[4 + data.Length];
            f[0] = (byte)id;
            f[1] = (byte)(0x55 + 1 + data.Length);
            f[2] = (byte)mode;
            Array.Copy(data, 0, f, 3, data.Length);
            f[f.Length - 1] = Checksum(f, f.Length - 1);
            return f;
        }

        private byte[] ReadBytes(int count, int timeoutMs)
        {
            if (count <= 0) return new byte[0];
            SerialByte sb = new SerialByte(count);
            this.Port.SetReadTimeout(Math.Max(10, timeoutMs));
            try
            {
                int n = this.Port.Receive(sb, 0, count);
                if (n < count) return null;
                return sb.Data;
            }
            catch (TimeoutException)
            {
                return null;
            }
        }

        /// <summary>
        /// Read one 8192 baud frame. Bytes before a plausible header are skipped
        /// </summary>
        public byte[] ReadFrame(int timeoutMs)
        {
            DateTime t0 = DateTime.Now;
            byte[] h = ReadBytes(2, timeoutMs);
            if (h == null) return null;
            int skipped = 0;
            while (h[1] < 0x55)
            {
                int left = timeoutMs - (int)DateTime.Now.Subtract(t0).TotalMilliseconds;
                if (left <= 0 || ++skipped > 256) return null;
                byte[] n = ReadBytes(1, left);
                if (n == null) return null;
                h[0] = h[1]; h[1] = n[0];
            }
            int total = h[1] - 0x52;
            int left2 = Math.Max(timeoutMs - (int)DateTime.Now.Subtract(t0).TotalMilliseconds, total * 2 + 20);
            byte[] rest = ReadBytes(total - 2, left2);
            if (rest == null) return null;
            byte[] f = new byte[total];
            f[0] = h[0]; f[1] = h[1];
            Array.Copy(rest, 0, f, 2, rest.Length);
            if (!ChecksumOk(f))
            {
                Debug.WriteLine("ALDL checksum error: " + BitConverter.ToString(f));
                return null;
            }
            return f;
        }

        /// <summary>
        /// Wait until the line has been quiet for quietMs (idle chatter between frames), max maxMs
        /// </summary>
        public void WaitQuiet(int quietMs, int maxMs)
        {
            DateTime t0 = DateTime.Now;
            DateTime last = DateTime.Now;
            int q = this.Port.GetReceiveQueueSize();
            while (DateTime.Now.Subtract(t0).TotalMilliseconds < maxMs)
            {
                Thread.Sleep(2);
                int n = this.Port.GetReceiveQueueSize();
                if (n != q) { q = n; last = DateTime.Now; }
                else if (DateTime.Now.Subtract(last).TotalMilliseconds >= quietMs) break;
            }
            this.Port.DiscardBuffers();
        }

        private static bool Same(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }

        /// <summary>
        /// Send a request and return the reply frame (id and mode of the request), null if none.
        /// The echo of the request is skipped. sameAsRequest: the reply looks like the request (mode 8)
        /// </summary>
        public byte[] Transact(byte[] request, int timeoutMs, bool sameAsRequest = false)
        {
            lock (portLock)
            {
                WaitLineIdle(3, 100);       // Don't start in the middle of another module's frame
                this.Port.DiscardBuffers();
                this.Port.Send(request);
                lastWrite = DateTime.Now;
                MessageSent(new OBDMessage(request));
                DateTime t0 = DateTime.Now;
                int matches = 0;
                for (int k = 0; k < 6; k++)
                {
                    int left = timeoutMs + request.Length * 2 - (int)DateTime.Now.Subtract(t0).TotalMilliseconds;
                    if (left <= 0) break;
                    byte[] f = ReadFrame(left);
                    if (f == null) break;
                    MessageReceived(new OBDMessage(f));
                    if (Same(f, request))
                    {
                        matches++;
                        if (sameAsRequest)
                        {
                            // Echo + ECM answer, or no echo: the first copy is the answer
                            if (Echo == false || matches >= 2) return f;
                            continue;
                        }
                        if (Echo == null) Echo = true;
                        continue;
                    }
                    if (f.Length >= 3 && f[0] == request[0] && f[2] == request[2])
                    {
                        if (Echo == null && k == 0) Echo = false;
                        return f;
                    }
                    // Other traffic (idle chatter of another module): keep listening
                }
                if (sameAsRequest && matches == 1 && Echo != true) return request;
                return null;
            }
        }

        // ---------------- Bus master ----------------
        // Several modules can share the ALDL line. The current bus master sends a heartbeat "F0 56 id cs" (id = the
        // master, F4 = PCM T-side, F1 = CCM...) between its idle messages. To take the bus, the mode 8 request is sent
        // to the master right after a heartbeat (with a small varying pre-delay, the serial adapter latency is unknown),
        // until the line stays quiet. The master starts chattering again after a few seconds unless it hears from us:
        // KeepAlive repeats mode 8 when nothing has been sent for a while. Mode 9 gives the bus back.
        // (Same method as flashhack / EEHack)

        /// <summary>
        /// Current bus master id from its heartbeat, 0 = the bus was silent (no chatter)
        /// </summary>
        public int BusMaster { get; private set; }

        /// <summary>
        /// Idle traffic was seen before a request: the master has resumed its chatter
        /// </summary>
        public bool ChatterSeen { get; set; }

        /// <summary>
        /// Frames heard while listening for the bus master (hex), for the log
        /// </summary>
        public List<string> IdleFrames = new List<string>();

        public int ListenMs { get; set; } = 1000;
        private static int lastPredelay = 0;
        private DateTime lastWrite = DateTime.MinValue;

        private static void SleepMs(int ms)
        {
            if (ms <= 0) return;
            Stopwatch sw = Stopwatch.StartNew();
            if (ms > 20) Thread.Sleep(ms - 15);
            while (sw.ElapsedMilliseconds < ms) Thread.SpinWait(50);
        }

        // All bytes that arrive within waitMs (at least one byte must come), empty if none
        private byte[] ReadAvailable(int waitMs)
        {
            Stopwatch sw = Stopwatch.StartNew();
            while (this.Port.GetReceiveQueueSize() == 0)
            {
                if (sw.ElapsedMilliseconds >= waitMs) return new byte[0];
                Thread.Sleep(1);
            }
            int n = this.Port.GetReceiveQueueSize();
            return ReadBytes(n, 100) ?? new byte[0];
        }

        // Discard incoming bytes until a gap of gapMs (or timeoutMs). Returns true if anything was received
        private bool Discard(int gapMs, int timeoutMs)
        {
            Stopwatch sw = Stopwatch.StartNew();
            bool any = false;
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                byte[] b = ReadAvailable(gapMs);
                if (b.Length == 0) break;
                any = true;
            }
            return any;
        }

        // ---------------- Chatter parsing ----------------
        // The idle traffic has no fixed scheme: modules send on their own timers, frames follow each other back to back
        // and a checksum can match by chance inside another frame's data (1 / 256). A frame is accepted only when it is
        // confirmed: the next frame starts right after it, it follows a confirmed frame, or the line went quiet after it.

        public class AldlFrame
        {
            public byte[] Data;
            public int Pos;
            public long Time;           // Stopwatch ms of the chunk that completed it
            public int Id { get { return Data[0]; } }
            public int Mode { get { return Data.Length > 3 ? Data[2] : -1; } }
            public bool IsHeartbeat { get { return Data.Length == 4 && Data[0] == 0xF0 && Data[1] == 0x56 && Data[2] > 0x52; } }
            public override string ToString() { return BitConverter.ToString(Data).Replace("-", ""); }
        }

        // Length of a valid frame starting at i (length byte and checksum), 0 if none or not complete
        public static int FrameAt(IList<byte> buf, int i)
        {
            if (i + 1 >= buf.Count) return 0;
            int len = buf[i + 1] - 0x52;
            if (len < 3 || len > 0xAD || i + len > buf.Count) return 0;
            int s = 0;
            for (int k = 0; k < len; k++) s += buf[i + k];
            return (s & 0xFF) == 0 ? len : 0;
        }

        /// <summary>
        /// Confirmed frames in a buffer. endIsGap: the line was quiet after the last byte
        /// </summary>
        public static List<AldlFrame> ParseFrames(IList<byte> buf, bool endIsGap, IList<long> times = null)
        {
            List<AldlFrame> res = new List<AldlFrame>();
            int i = 0, n = buf.Count;
            int lastEnd = -1;
            while (i < n)
            {
                int len = FrameAt(buf, i);
                if (len > 0)
                {
                    int j = i + len;
                    bool chainedBefore = lastEnd == i;
                    bool chainedAfter = j == n ? endIsGap : FrameAt(buf, j) > 0;
                    if (chainedBefore || chainedAfter)
                    {
                        byte[] d = new byte[len];
                        for (int k = 0; k < len; k++) d[k] = buf[i + k];
                        res.Add(new AldlFrame { Data = d, Pos = i, Time = times != null && times.Count > j - 1 ? times[j - 1] : 0 });
                        lastEnd = j;
                        i = j;
                        continue;
                    }
                }
                i++;
            }
            return res;
        }

        public static List<byte[]> SplitFrames(List<byte> buf)
        {
            return ParseFrames(buf, true).Select(f => f.Data).ToList();
        }

        /// <summary>
        /// Heartbeat interval of the bus master (ms), measured while listening
        /// </summary>
        public int HeartbeatMs { get; private set; } = 100;

        /// <summary>
        /// Summary of the modules heard on the bus: id, frame length, count
        /// </summary>
        public List<string> BusModules = new List<string>();

        /// <summary>
        /// Listen for the heartbeat "F0 56 id cs" of the current bus master. Returns its id, 0 if the bus is silent
        /// (nothing within 500 ms), -1 if there is traffic but no (repeated) heartbeat
        /// </summary>
        public int WaitForBusMaster(int timeoutMs)
        {
            this.Port.DiscardBuffers();
            List<byte> buf = new List<byte>();
            List<long> times = new List<long>();
            Stopwatch sw = Stopwatch.StartNew();
            bool gap = false;
            List<AldlFrame> frames = new List<AldlFrame>();
            int master = 0;
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                byte[] b = ReadAvailable(20);
                if (b.Length == 0)
                {
                    if (buf.Count == 0 && sw.ElapsedMilliseconds > 500) return 0;
                    gap = true;
                    continue;
                }
                long now = sw.ElapsedMilliseconds;
                buf.AddRange(b);
                foreach (byte x in b) times.Add(now);
                gap = false;
                if (buf.Count > 16384) { buf.RemoveRange(0, 8192); times.RemoveRange(0, 8192); }
                if (sw.ElapsedMilliseconds < ListenMs) continue;
                frames = ParseFrames(buf, gap, times);
                // The master: the id in confirmed heartbeats, at least twice
                List<IGrouping<int, AldlFrame>> hbs = frames.Where(f => f.IsHeartbeat).GroupBy(f => (int)f.Data[2]).OrderByDescending(g => g.Count()).ToList();
                if (hbs.Count > 0 && hbs[0].Count() >= 2)
                {
                    master = hbs[0].Key;
                    List<long> ts = hbs[0].Select(f => f.Time).ToList();
                    List<long> d = new List<long>();
                    for (int k = 1; k < ts.Count; k++) if (ts[k] > ts[k - 1]) d.Add(ts[k] - ts[k - 1]);
                    if (d.Count > 0) { d.Sort(); HeartbeatMs = (int)Math.Max(20, d[d.Count / 2]); }
                    break;
                }
            }
            frames = ParseFrames(buf, true, times);
            IdleFrames = frames.Select(f => f.ToString()).Distinct().Take(40).ToList();
            BusModules = frames.GroupBy(f => f.Id.ToString("X2") + " " + f.Data.Length).OrderBy(g => g.Key)
                .Select(g => "$" + g.Key.Substring(0, 2) + " (" + g.Key.Substring(3) + " bytes) x" + g.Count()).ToList();
            if (master > 0) return master;
            return buf.Count > 0 ? -1 : 0;
        }

        // Complete heartbeat of the master at the end of the buffer (within window bytes)
        private static int HeartbeatEnd(List<byte> buf, int master, int window)
        {
            for (int c = buf.Count - 4; c >= 0 && c >= buf.Count - window; c--)
                if (buf[c] == 0xF0 && buf[c + 1] == 0x56 && buf[c + 2] == master && ((0xF0 + 0x56 + master + buf[c + 3]) & 0xFF) == 0)
                    return c;
            return -1;
        }

        /// <summary>
        /// Mode 8 to the bus master, timed right after its heartbeat. Done when no heartbeat of the master comes for
        /// a few heartbeat intervals; the other modules may keep sending their own data
        /// </summary>
        public bool SilenceMaster(int master, int timeoutMs = 20000)
        {
            byte[] shutup = MakeFrame(master, 0x08);
            int predelay = lastPredelay > 2 ? lastPredelay - 1 : lastPredelay;
            int window = 12;
            int quietMs = Math.Max(300, HeartbeatMs * 3);
            List<byte> buf = new List<byte>();
            Stopwatch sw = Stopwatch.StartNew();
            long lastHeartbeat = 0, lastSend = -1;
            int tries = 0;
            lock (portLock)
            {
                this.Port.DiscardBuffers();
                while (sw.ElapsedMilliseconds < timeoutMs)
                {
                    byte[] b = ReadAvailable(10);
                    if (b.Length > 0)
                    {
                        buf.AddRange(b);
                        int hb = HeartbeatEnd(buf, master, window);
                        if (hb < 0 && buf.Count > window)
                        {
                            // A heartbeat further back (laggy adapter): too late to answer it, but it shows the master still talks
                            if (HeartbeatEnd(buf, master, buf.Count) >= 0) { lastHeartbeat = sw.ElapsedMilliseconds; buf.Clear(); }
                        }
                        if (hb >= 0)
                        {
                            lastHeartbeat = sw.ElapsedMilliseconds;
                            buf.Clear();
                            SleepMs(predelay);
                            this.Port.Send(shutup);
                            lastWrite = DateTime.Now;
                            lastSend = sw.ElapsedMilliseconds;
                            MessageSent(new OBDMessage(shutup));
                            tries++;
                            SleepMs(12);
                            this.Port.DiscardBuffers();     // Echo and a possible answer
                            predelay++;
                            if (predelay > 10) predelay = 0;
                        }
                        if (buf.Count > 1024) { window = 64; buf.RemoveRange(0, 512); }   // We keep missing the window
                    }
                    // Success: mode 8 sent and no heartbeat since for quietMs
                    if (lastSend >= 0 && lastHeartbeat <= lastSend && sw.ElapsedMilliseconds - lastSend >= quietMs)
                    {
                        lastPredelay = Math.Max(0, predelay - 1);
                        SilenceTries = tries;
                        this.Port.DiscardBuffers();
                        return true;
                    }
                    // Master quiet without our request (it stopped by itself / we missed it): nothing to silence
                    if (lastSend < 0 && sw.ElapsedMilliseconds - lastHeartbeat > Math.Max(2000, HeartbeatMs * 10)) { SilenceTries = 0; return true; }
                }
            }
            SilenceTries = tries;
            return false;
        }

        /// <summary>
        /// Mode 8 requests sent before the master went quiet (last SilenceMaster)
        /// </summary>
        public int SilenceTries { get; private set; }

        // Wait until the line has been idle gapMs (other modules send on their own timers); a heartbeat of the master
        // in the traffic means it chatters again
        private void WaitLineIdle(int gapMs, int maxMs)
        {
            List<byte> seen = new List<byte>();
            Stopwatch sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < maxMs)
            {
                byte[] b = ReadAvailable(gapMs);
                if (b.Length == 0) break;
                seen.AddRange(b);
            }
            if (seen.Count > 0 && BusMaster > 0 && HeartbeatEnd(seen, BusMaster, seen.Count) >= 0) ChatterSeen = true;
        }

        /// <summary>
        /// Take the bus: find the master from its heartbeat and silence it. True if the bus is ours (or silent)
        /// </summary>
        public bool BecomeBusMaster(Action<string> log)
        {
            for (int i = 0; i < 3; i++)
            {
                int master = WaitForBusMaster(5000);
                if (master > 0)
                {
                    if (log != null)
                    {
                        log("ALDL bus master: $" + master.ToString("X2") + " (heartbeat F0 56 " + master.ToString("X2") + ")");
                        if (BusModules.Count > 0) log("Heard on the bus: " + string.Join(", ", BusModules) + "; heartbeat every " + HeartbeatMs + " ms");
                    }
                    if (SilenceMaster(master))
                    {
                        BusMaster = master;
                        ChatterSeen = false;
                        if (log != null) log("ALDL bus master silenced after " + SilenceTries + " mode 8 request(s), predelay " + lastPredelay + " ms");
                        return true;
                    }
                    if (log != null) log("Could not silence the bus master, retrying...");
                }
                else if (master == 0)
                {
                    BusMaster = 0;
                    ChatterSeen = false;
                    if (log != null) log("ALDL bus is silent (no chatter)");
                    return true;
                }
                else if (log != null) log("ALDL traffic but no bus master heartbeat, retrying... " + string.Join(" ", IdleFrames.Take(4)));
            }
            return false;
        }

        /// <summary>
        /// Keep the master quiet: mode 8 again when nothing was sent for 1.5 s
        /// </summary>
        public void KeepAlive()
        {
            if (BusMaster <= 0 || DateTime.Now.Subtract(lastWrite).TotalMilliseconds < 1500) return;
            lock (portLock)
            {
                WaitLineIdle(3, 100);
                byte[] f = MakeFrame(BusMaster, 0x08);
                this.Port.Send(f);
                lastWrite = DateTime.Now;
                MessageSent(new OBDMessage(f));
                Discard(5, 100);    // Echo and a possible answer: none is needed
            }
        }

        /// <summary>
        /// Old name: take the bus (the id is used when no heartbeat is heard)
        /// </summary>
        public bool Silence(int msgId)
        {
            return BecomeBusMaster(null);
        }

        /// <summary>
        /// Mode 9 to the bus master: give the bus back (the chatter resumes)
        /// </summary>
        public void ReturnToNormal(int msgId)
        {
            try
            {
                if (BusMaster <= 0) return;
                lock (portLock)
                {
                    byte[] f = MakeFrame(BusMaster, 0x09);
                    this.Port.Send(f);
                    lastWrite = DateTime.Now;
                    MessageSent(new OBDMessage(f));
                    Thread.Sleep(30);
                    this.Port.DiscardBuffers();
                }
                BusMaster = 0;
            }
            catch (Exception ex) { Debug.WriteLine("ALDL ReturnToNormal: " + ex.Message); }
        }

        /// <summary>
        /// Mode 1 data list. Returns the data bytes (after the mode byte, without checksum), null if no reply
        /// </summary>
        public byte[] RequestDataList(int msgId, int message)
        {
            byte[] rq = message == NoMessageNumber ? MakeFrame(msgId, 0x01) : MakeFrame(msgId, 0x01, (byte)message);
            byte[] f = Transact(rq, ReplyTimeout);
            if (f == null || f.Length < 4) return null;
            byte[] data = new byte[f.Length - 4];
            Array.Copy(f, 3, data, 0, data.Length);
            return data;
        }

        public override bool SetProgramminVoltage(PinNumber pinNumber, uint voltage) { return false; }
        public override bool AddToFunctMsgLookupTable(byte[] FuncAddr, bool secondary) { return false; }
        public override bool DeleteFromFunctMsgLookupTable(byte[] FuncAddr, bool secondary) { return false; }
        public override bool ClearFunctMsgLookupTable(bool secondary) { return false; }
        public override bool SetJ2534Configs(string Configs, bool secondary) { return false; }
        public override bool StartPeriodicMsg(string PeriodicMsg, bool secondary) { return false; }
        public override bool StopPeriodicMsg(string PeriodicMsg, bool secondary) { return false; }
        public override bool ClearPeriodicMsg(bool secondary) { return false; }

        public override TimeoutScenario SetTimeout(TimeoutScenario scenario)
        {
            TimeoutScenario old = this.currentTimeoutScenario;
            this.currentTimeoutScenario = scenario;
            return old;
        }

        public override void SetWriteTimeout(int timeout)
        {
            if (this.Port != null) this.Port.SetWriteTimeout(timeout);
        }

        public override void SetReadTimeout(int timeout)
        {
            if (this.Port != null) this.Port.SetReadTimeout(timeout);
        }

        /// <summary>
        /// Console / scripts: send bytes as they are. The checksum is added when the bytes don't already sum to zero
        /// </summary>
        public override bool SendMessage(OBDMessage message, int responses)
        {
            try
            {
                byte[] b = message.GetBytes();
                if (!ChecksumOk(b))
                {
                    byte[] c = new byte[b.Length + 1];
                    Array.Copy(b, c, b.Length);
                    c[b.Length] = Checksum(b, b.Length);
                    b = c;
                }
                lock (portLock)
                {
                    this.Port.Send(b);
                }
                MessageSent(new OBDMessage(b));
                return true;
            }
            catch (Exception ex)
            {
                LoggerBold("ALDL send: " + ex.Message);
                return false;
            }
        }

        public override void ReceiveBufferedMessages()
        {
            Receive(20, false);
        }

        /// <summary>
        /// Frames on the line (chatter, replies to console messages) to the receive queue
        /// </summary>
        public override void Receive(int NumMessages, bool WaitForTimeout)
        {
            if (this.Port == null) return;
            for (int i = 0; i < Math.Max(1, NumMessages); i++)
            {
                byte[] f;
                lock (portLock)
                {
                    if (!WaitForTimeout && this.Port.GetReceiveQueueSize() < 2) return;
                    f = ReadFrame(WaitForTimeout ? 200 : 50);
                }
                if (f == null) return;
                OBDMessage m = new OBDMessage(f);
                m.TimeStamp = DateTime.Now.Ticks;
                this.Enqueue(m, true);
            }
        }

        protected override bool SetVpwSpeedInternal(VpwSpeed newSpeed) { return newSpeed == VpwSpeed.Standard; }

        public override void ClearMessageBuffer()
        {
            if (this.Port != null) this.Port.DiscardBuffers();
        }

        public override bool SetLoggingFilter() { return true; }
        public override bool SetAnalyzerFilter() { return true; }
        public override bool RemoveFilters(int[] filterIds) { return true; }
        public override bool RemoveFilters2(int[] filterIds) { return true; }
    }
}
