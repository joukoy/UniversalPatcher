using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Upatcher;
using static Helpers;
using static LoggerUtils;

namespace UniversalPatcher
{
    /// <summary>
    /// ALDL logging: the parameters are passive PIDs whose Address names an ALDL data list
    /// (AldlDevice.StreamAddress: message id + message number). Every needed data list is requested in turn
    /// (mode 1), its bytes go to the PIDs, and one log row is written per round.
    /// </summary>
    public partial class DataLogger
    {
        private List<int> aldlStreams = new List<int>();

        public static bool IsAldlPid(LogParam.PidSettings ps)
        {
            return ps != null && ps.Parameter != null && ps.Parameter.Type == LogParam.DefineBy.Passive && AldlDevice.IsStreamAddress(ps.Parameter.Address);
        }

        private bool StartAldlLogging()
        {
            AldlDevice dev = MainConnection.ObdDevice as AldlDevice;
            if (dev == null)
            {
                LoggerBold("ALDL logging needs the " + AldlDevice.DeviceType + " device");
                return false;
            }
            aldlStreams = LogPids.Where(x => IsAldlPid(x)).Select(x => x.Parameter.Address).Distinct().OrderBy(x => x).ToList();
            if (aldlStreams.Count == 0)
            {
                LoggerBold("No ALDL parameters in the profile. Add them with \"Import ALDL ->\" (datastream .DS)");
                return false;
            }
            int other = LogPids.Count(x => x.Parameter != null && x.Parameter.Type != LogParam.DefineBy.Math && x.Parameter.Type != LogParam.DefineBy.WB_Afr &&
                x.Parameter.Type != LogParam.DefineBy.WB_Raw && !IsAldlPid(x));
            if (other > 0)
                Logger(other + " parameters are not ALDL parameters, they stay empty");
            passive = false;
            int id = AldlDevice.StreamId(aldlStreams[0]);
            Logger("ALDL: " + aldlStreams.Count + " data list(s): " + string.Join(", ", aldlStreams.Select(a => "$" + AldlDevice.StreamId(a).ToString("X2") +
                (AldlDevice.StreamMessage(a) == AldlDevice.NoMessageNumber ? "" : " msg " + AldlDevice.StreamMessage(a)))));
            Logger("ALDL: listening for the bus master...");
            if (!dev.BecomeBusMaster(s => Logger(s)))
                LoggerBold("Could not take the ALDL bus (chatter continues), requesting data anyway");
            logTokenSource = new CancellationTokenSource();
            logToken = logTokenSource.Token;
            logTask = Task.Factory.StartNew(() => AldlLoggingLoop(dev), logToken, TaskCreationOptions.LongRunning, TaskScheduler.Default);

            logDecoderTokenSource = new CancellationTokenSource();
            logDecoderToken = logDecoderTokenSource.Token;
            logDecoderTask = Task.Factory.StartNew(() => LogDecoderLoop(), logDecoderToken, TaskCreationOptions.LongRunning, TaskScheduler.Default);

            if (writelog)
            {
                logWriterTokenSource = new CancellationTokenSource();
                logWriterToken = logWriterTokenSource.Token;
                logWriterTask = Task.Factory.StartNew(() => LogWriterLoop(), logWriterToken, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            }
            return true;
        }

        /// <summary>
        /// Data list bytes to the PIDs of that list: big endian value of NumBits at byte BitStartPos / 8
        /// </summary>
        public static void DecodeAldlData(IEnumerable<LogParam.PidSettings> pids, int stream, byte[] data)
        {
            foreach (LogParam.PidSettings ps in pids)
            {
                if (!IsAldlPid(ps) || ps.Parameter.Address != stream) continue;
                int pos = ps.Parameter.PassivePid.BitStartPos / 8;
                int bytes = Math.Max(1, (ps.Parameter.PassivePid.NumBits + 7) / 8);
                if (pos + bytes > data.Length) continue;
                ulong v = 0;
                for (int i = 0; i < bytes; i++) v = v << 8 | data[pos + i];
                ps.LastPassiveRawValue = v;
            }
        }

        private void AldlLoggingLoop(AldlDevice dev)
        {
            Thread.CurrentThread.IsBackground = true;
            LogRunning = true;
            int id = AldlDevice.StreamId(aldlStreams[0]);
            int failures = 0, resync = 0;
            long rows = 0;
            Logger("Logging started");
            try
            {
                while (!logToken.IsCancellationRequested)
                {
                    if (MainConnection.ObdDevice == null || !Connected) break;
                    if (dev.ChatterSeen)
                    {
                        // The master talks again: take the bus back
                        Logger("ALDL: chatter on the bus, taking the bus again");
                        dev.BecomeBusMaster(s => Logger(s));
                    }
                    dev.KeepAlive();
                    bool any = false;
                    foreach (int stream in aldlStreams)
                    {
                        if (logToken.IsCancellationRequested) break;
                        byte[] data = dev.RequestDataList(AldlDevice.StreamId(stream), AldlDevice.StreamMessage(stream));
                        if (data == null)
                        {
                            failures++;
                            continue;
                        }
                        failures = 0;
                        resync = 0;
                        any = true;
                        ReceivedBytes += data.Length;
                        DecodeAldlData(LogPids, stream, data);
                    }
                    if (any)
                    {
                        LogData ld = new LogData(LogPids);
                        ld.TimeStamp = DateTime.Now.Ticks;
                        FillRawValues(ld);
                        LastLogData = ld;
                        rows++;
                        if (writelog)
                        {
                            lock (LogFileQueue) { LogFileQueue.Enqueue(ld); }
                            logFileSignal.Set();
                        }
                        lock (LogEventQueue) { LogEventQueue.Enqueue(ld); }
                        logEventSignal.Set();
                    }
                    else if (failures >= aldlStreams.Count * 3)
                    {
                        if (resync >= Math.Max(1, AppSettings.LoggerRetryCount))
                        {
                            LoggerBold("ALDL: no data after retries, giving up");
                            logTokenSource.Cancel();
                            break;
                        }
                        resync++;
                        Logger("ALDL: no reply, taking the bus again (" + resync + ")");
                        dev.BecomeBusMaster(s => Logger(s));
                        failures = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error, AldlLoggingLoop: " + ex.Message);
            }
            try
            {
                if (MainConnection.ObdDevice != null && Connected)
                    dev.ReturnToNormal(id);
            }
            catch { }
            Logger("Logging stopped, " + rows + " rows");
            LogRunning = false;
        }
    }
}
