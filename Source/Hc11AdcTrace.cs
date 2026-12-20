// 68HC11: RAM variables traced back to the A/D converter.
// Every read of an A/D result register (ADR1-ADR4, $1031-$1034) is followed forward through the code with a small
// taint interpreter: registers, stack and RAM written in the path carry the origin (A/D channel, from ADCTL $1030 and the
// external multiplexer bits written just before) and the operations on the way (multiply, add, shift, table lookup,
// subroutine). Stores of such values give derived RAM variables; their readers are followed the same way (levels).
// Values passed over the serial link between the two processors (Hc11Aldl) join the chains of both sides.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UniversalPatcher
{
    public class Hc11AdcSource
    {
        public int Space;           // File start of the space
        public int Channel;         // A/D input AN0-AN7
        public int Mux = -1;        // External multiplexer select written before the conversion, -1 = none
        public int MuxPort;
        public int Ctl;             // ADCTL value
        public List<int> ReadAt = new List<int>();     // CPU addresses of the result register reads
        public string Key { get { return Space + ":" + Channel + ":" + Mux; } }
        public override string ToString()
        {
            return "A/D AN" + Channel + (Mux >= 0 ? " mux " + Mux + " ($" + MuxPort.ToString("X4") + ")" : "");
        }
    }

    public class Hc11RamOrigin
    {
        public int Space;
        public int Ram;
        public int Level;                                   // 1 = stored straight from an A/D read path
        public HashSet<string> Adc = new HashSet<string>(); // Hc11AdcSource keys
        public HashSet<long> FromRam = new HashSet<long>(); // Space << 16 | address of RAM inputs
        public string Ops = "";                             // Operations from the inputs to this variable
        public List<int> StoreAt = new List<int>();
        public bool Serial;                                 // Copied from the other processor
        public long Key { get { return (long)Space << 16 | (uint)Ram; } }
    }

    public class Hc11AdcTrace
    {
        public Dictionary<string, Hc11AdcSource> Sources = new Dictionary<string, Hc11AdcSource>();
        public Dictionary<long, Hc11RamOrigin> Vars = new Dictionary<long, Hc11RamOrigin>();
        public int MaxLevel = 4;
        public int StepsPerPath = 48;
        public int StepsPerStart = 4000;

        private byte[] buf;

        // ---- Taint values ----
        private class Taint
        {
            public HashSet<string> Adc = new HashSet<string>();
            public HashSet<long> Ram = new HashSet<long>();
            public List<string> Ops = new List<string>();
            public Taint Copy() { Taint t = new Taint(); t.Adc.UnionWith(Adc); t.Ram.UnionWith(Ram); t.Ops.AddRange(Ops); return t; }
            public static Taint Merge(Taint a, Taint b)
            {
                if (a == null) return b == null ? null : b.Copy();
                Taint t = a.Copy();
                if (b != null) { t.Adc.UnionWith(b.Adc); t.Ram.UnionWith(b.Ram); foreach (string o in b.Ops) if (!t.Ops.Contains(o)) t.Ops.Add(o); }
                return t;
            }
            public Taint With(string op)
            {
                Taint t = Copy();
                if (t.Ops.Count == 0 || t.Ops[t.Ops.Count - 1] != op) t.Ops.Add(op);
                if (t.Ops.Count > 12) t.Ops.RemoveAt(0);
                return t;
            }
            public string Sig() { return string.Join(",", Adc.OrderBy(x => x)) + "|" + string.Join(",", Ram.OrderBy(x => x)) + "|" + Ops.Count; }
        }

        private class Reg
        {
            public bool Known;
            public int Value;
            public Taint T;
            public int TableBase = -1;      // Pointer = table base + tainted index (ABX / ABY)
            public Reg Copy() { return new Reg { Known = Known, Value = Value, T = T, TableBase = TableBase }; }
            public static Reg Const(int v) { return new Reg { Known = true, Value = v & 0xFFFF }; }
            public static Reg Unknown() { return new Reg(); }
        }

        private class State
        {
            public Reg A = Reg.Unknown(), B = Reg.Unknown(), X = Reg.Unknown(), Y = Reg.Unknown();
            public Dictionary<int, Taint> Mem = new Dictionary<int, Taint>();
            public List<Taint> Stack = new List<Taint>();
            public State Copy()
            {
                State s = new State { A = A.Copy(), B = B.Copy(), X = X.Copy(), Y = Y.Copy() };
                s.Mem = new Dictionary<int, Taint>(Mem);
                s.Stack = new List<Taint>(Stack);
                return s;
            }
            public string Sig()
            {
                return (A.T == null ? "-" : A.T.Sig()) + "/" + (B.T == null ? "-" : B.T.Sig()) + "/" + (X.Known ? X.Value.ToString() : "?") + (X.T == null ? "" : "t") +
                    "/" + (Y.Known ? Y.Value.ToString() : "?") + "/" + string.Join(",", Mem.Keys.OrderBy(k => k));
            }
        }

        // Source of tainted values for one trace: memory address -> taint
        private Func<int, int, Taint> sourceRead;     // (address, current insn cpu) -> taint or null

        public void Run(byte[] buffer, List<Hc11Space> spaces, Dictionary<long, long> serialLinks, List<string> log)
        {
            buf = buffer;
            Dictionary<int, Hc11CodeMap> maps = new Dictionary<int, Hc11CodeMap>();
            foreach (Hc11Space sp in spaces) maps[sp.FileStart] = Hc11CodeMap.Build(buf, sp, null);
            // Level 1: A/D reads
            foreach (Hc11Space sp in spaces)
            {
                Hc11CodeMap cm = maps[sp.FileStart];
                List<Hc11Insn> code = cm.Code.Values.OrderBy(c => c.Pos).ToList();
                Dictionary<int, int> index = new Dictionary<int, int>();
                for (int i = 0; i < code.Count; i++) index[code[i].Pos] = i;
                int reads = 0;
                for (int i = 0; i < code.Count; i++)
                {
                    Hc11Insn d = code[i];
                    int addr = ResultRegister(code, i);
                    if (addr < 0) continue;
                    reads++;
                    int ctl, mux, muxPort;
                    Context(code, i, out ctl, out mux, out muxPort);
                    Func<int, Hc11AdcSource> src = (a) =>
                    {
                        int r = a - 0x1031;
                        int ch = ctl < 0 ? -1 : ((ctl & 0x10) != 0 ? (ctl & 0x0C) + r : ctl & 0x0F);
                        Hc11AdcSource s = new Hc11AdcSource { Space = sp.FileStart, Channel = ch & 0x0F, Mux = mux, MuxPort = muxPort, Ctl = ctl };
                        if (ch < 0) s.Channel = 99;
                        Hc11AdcSource old;
                        if (Sources.TryGetValue(s.Key, out old)) s = old; else Sources[s.Key] = s;
                        if (!s.ReadAt.Contains(sp.CpuOf(d.Pos))) s.ReadAt.Add(sp.CpuOf(d.Pos));
                        return s;
                    };
                    int startCpu = sp.CpuOf(d.Pos);
                    sourceRead = (a, at) =>
                    {
                        // Only this read: later result reads in the path belong to other conversions
                        if (a < 0x1031 || a > 0x1034 || at != startCpu) return null;
                        Taint t = new Taint();
                        t.Adc.Add(src(a).Key);
                        return t;
                    };
                    TraceFrom(cm, d.Pos, 1);
                }
                log.Add("Space " + sp.FileStart.ToString("X") + ": " + reads + " A/D result reads");
            }
            // Serial link copies: the receiving variable gets the sender's origin
            if (serialLinks != null) ApplySerial(serialLinks, 1);
            // Next levels: readers of derived variables
            for (int level = 2; level <= MaxLevel; level++)
            {
                List<Hc11RamOrigin> prev = Vars.Values.Where(v => v.Level == level - 1).ToList();
                if (prev.Count == 0) break;
                foreach (Hc11RamOrigin v in prev)
                {
                    Hc11CodeMap cm = maps[v.Space];
                    long key = v.Key;
                    int ram = v.Ram;
                    sourceRead = (a, at) =>
                    {
                        if (a != ram) return null;
                        Taint t = new Taint();
                        t.Ram.Add(key);
                        return t;
                    };
                    foreach (Hc11Insn d in cm.Code.Values)
                        if ((d.Mode == Hc11Mode.DIR || d.Mode == Hc11Mode.EXT) && d.Val == ram && IsRead(d.Mnem))
                            TraceFrom(cm, d.Pos, level);
                }
                if (serialLinks != null) ApplySerial(serialLinks, level);
            }
            log.Add(Sources.Count + " A/D inputs, " + Vars.Count + " RAM variables traced back to them");
        }

        private void ApplySerial(Dictionary<long, long> links, int level)
        {
            foreach (KeyValuePair<long, long> kv in links)     // receiver -> sender
            {
                Hc11RamOrigin snd;
                if (!Vars.TryGetValue(kv.Value, out snd) || Vars.ContainsKey(kv.Key)) continue;
                Hc11RamOrigin r = new Hc11RamOrigin { Space = (int)(kv.Key >> 16), Ram = (int)(kv.Key & 0xFFFF), Level = Math.Max(level, snd.Level), Serial = true, Ops = "serial link" };
                r.FromRam.Add(kv.Value);
                Vars[r.Key] = r;
            }
        }

        private static bool IsRead(string m)
        {
            return m.StartsWith("LD") && m != "LDS" || m.StartsWith("ADD") || m.StartsWith("SUB") || m.StartsWith("ADC") || m.StartsWith("SBC");
        }

        // A/D result register read by this instruction, or -1
        private static int ResultRegister(List<Hc11Insn> code, int i)
        {
            Hc11Insn d = code[i];
            if (!IsRead(d.Mnem)) return -1;
            if (d.Mode == Hc11Mode.EXT && d.Val >= 0x1031 && d.Val <= 0x1034) return d.Val;
            if ((d.Mode == Hc11Mode.IX || d.Mode == Hc11Mode.IY) && d.Val >= 0x31 && d.Val <= 0x34)
            {
                // LDX #$1000 in the instructions before
                string reg = d.Mode == Hc11Mode.IX ? "LDX" : "LDY";
                for (int k = i - 1; k >= 0 && k >= i - 12; k--)
                    if (code[k].Mnem == reg) return code[k].Mode == Hc11Mode.IMM16 && code[k].Val == 0x1000 ? 0x1000 + d.Val : -1;
            }
            return -1;
        }

        // ADCTL written before the read (LDAA #ctl / STAA $1030) and the external multiplexer select (#m OR / STAA to a port)
        private static void Context(List<Hc11Insn> code, int i, out int ctl, out int mux, out int muxPort)
        {
            ctl = -1; mux = -1; muxPort = 0;
            int k;
            int ctlAt = -1;
            for (k = i - 1; k >= 0 && k >= i - 40; k--)
            {
                Hc11Insn d = code[k];
                if ((d.Mnem == "STAA" || d.Mnem == "STAB") && d.Mode == Hc11Mode.EXT && d.Val == 0x1030) { ctlAt = k; break; }
                if (d.Mnem == "RTS" || d.Mnem == "RTI") break;
            }
            if (ctlAt < 0) return;
            string acc = code[ctlAt].Mnem == "STAA" ? "LDAA" : "LDAB";
            for (k = ctlAt - 1; k >= 0 && k >= ctlAt - 6; k--)
                if (code[k].Mnem == acc) { if (code[k].Mode == Hc11Mode.IMM8) ctl = code[k].Val; break; }
            // Multiplexer: LDX #$100x ... LDAA #m / ORAA 0,X / STAA 0,X
            for (k = ctlAt - 1; k >= 0 && k >= ctlAt - 14; k--)
            {
                Hc11Insn d = code[k];
                if (d.Mnem == "ORAA" && d.Mode == Hc11Mode.IX && d.Val == 0 && k > 0 && code[k - 1].Mnem == "LDAA" && code[k - 1].Mode == Hc11Mode.IMM8)
                {
                    for (int j = k - 2; j >= 0 && j >= k - 8; j--)
                        if (code[j].Mnem == "LDX") { if (code[j].Mode == Hc11Mode.IMM16 && code[j].Val >= 0x1000 && code[j].Val < 0x1040) { mux = code[k - 1].Val; muxPort = code[j].Val; } break; }
                    break;
                }
                if (d.Mnem == "STAA" && d.Mode == Hc11Mode.EXT && d.Val >= 0x1000 && d.Val < 0x1010 && k > 0 && code[k - 1].Mnem == "LDAA" && code[k - 1].Mode == Hc11Mode.IMM8)
                {
                    mux = code[k - 1].Val; muxPort = d.Val; break;
                }
            }
        }

        private void TraceFrom(Hc11CodeMap cm, int startPos, int level)
        {
            Hc11Space sp = cm.Space;
            int budget = StepsPerStart;
            HashSet<string> seen = new HashSet<string>();
            Stack<KeyValuePair<int, State>> work = new Stack<KeyValuePair<int, State>>();
            work.Push(new KeyValuePair<int, State>(startPos, new State()));
            while (work.Count > 0 && budget > 0)
            {
                KeyValuePair<int, State> w = work.Pop();
                int pos = w.Key;
                State st = w.Value;
                for (int steps = 0; steps < StepsPerPath && budget > 0; steps++, budget--)
                {
                    if (!sp.Contains(pos)) break;
                    Hc11Insn d;
                    if (!cm.Code.TryGetValue(pos, out d)) { d = Hc11Decoder.Decode(buf, pos, sp.CpuOf(pos)); if (d == null) break; }
                    string sig = pos + "#" + st.Sig();
                    if (!seen.Add(sig)) break;
                    if (st.A.T == null && st.B.T == null && st.X.T == null && st.Y.T == null && st.Mem.Count == 0 && st.Stack.All(t => t == null) && pos != startPos)
                        break;      // Nothing tainted any more
                    int next = pos + d.Len;
                    int branch;
                    bool stop = Step(cm, d, st, level, out branch);
                    if (stop) break;
                    if (branch >= 0)
                    {
                        int fb = sp.FileOf(branch);
                        if (d.Mnem == "BRA" || d.Mnem == "JMP") { if (fb < 0) break; pos = fb; continue; }
                        if (fb >= 0) work.Push(new KeyValuePair<int, State>(fb, st.Copy()));
                    }
                    pos = next;
                }
            }
        }

        private Taint ReadMem(State st, int addr, int at)
        {
            Taint t;
            if (st.Mem.TryGetValue(addr, out t)) return t;
            return sourceRead(addr, at);
        }

        private int Addr(Hc11Insn d, State st, out Reg ptr)
        {
            ptr = null;
            switch (d.Mode)
            {
                case Hc11Mode.DIR:
                case Hc11Mode.EXT:
                    return d.Val;
                case Hc11Mode.IX:
                case Hc11Mode.IY:
                    Reg r = d.Mode == Hc11Mode.IX ? st.X : st.Y;
                    ptr = r;
                    if (r.Known && r.T == null) return (r.Value + d.Val) & 0xFFFF;
                    return -1;
            }
            return -1;
        }

        // Operand value of a read instruction: constant / taint
        private Reg Operand(Hc11Insn d, State st, bool word, int at)
        {
            if (d.Mode == Hc11Mode.IMM8 || d.Mode == Hc11Mode.IMM16) return Reg.Const(d.Val);
            Reg ptr;
            int a = Addr(d, st, out ptr);
            if (a >= 0)
            {
                Taint t = ReadMem(st, a, at);
                if (word) t = Taint.Merge(t, ReadMem(st, (a + 1) & 0xFFFF, at));
                if (t != null) return new Reg { T = t };
                if (a >= 0x2000 && buf != null) return Reg.Unknown();     // Calibration constant
                return Reg.Unknown();
            }
            if (ptr != null && ptr.T != null)
            {
                // Table lookup with a tainted index
                string tb = ptr.TableBase >= 0 ? "table $" + ((ptr.TableBase + d.Val) & 0xFFFF).ToString("X4") : "indexed";
                return new Reg { T = ptr.T.With(tb) };
            }
            return Reg.Unknown();
        }

        private void Store(Hc11CodeMap cm, Hc11Insn d, State st, Taint t, int bytes, int level)
        {
            Reg ptr;
            int a = Addr(d, st, out ptr);
            if (a < 0) return;
            for (int k = 0; k < bytes; k++)
            {
                if (t == null) st.Mem.Remove((a + k) & 0xFFFF);
                else st.Mem[(a + k) & 0xFFFF] = t;
            }
            if (t == null || a >= 0x1000 && a < 0x1040 || a >= 0x2000) return;
            Hc11Space sp = cm.Space;
            long key = (long)sp.FileStart << 16 | (uint)a;
            if (t.Ram.Contains(key) && t.Adc.Count == 0 && t.Ram.Count == 1) return;     // Written back to itself
            Hc11RamOrigin v;
            if (!Vars.TryGetValue(key, out v))
            {
                v = new Hc11RamOrigin { Space = sp.FileStart, Ram = a, Level = level };
                Vars[key] = v;
            }
            else if (v.Level < level) { if (!v.StoreAt.Contains(sp.CpuOf(d.Pos))) v.StoreAt.Add(sp.CpuOf(d.Pos)); return; }   // Shorter chain known
            v.Adc.UnionWith(t.Adc);
            foreach (long r in t.Ram) if (r != key) v.FromRam.Add(r);
            string ops = string.Join(", ", t.Ops);
            if (v.Ops.Length == 0 || ops.Length < v.Ops.Length) v.Ops = ops;
            if (!v.StoreAt.Contains(sp.CpuOf(d.Pos))) v.StoreAt.Add(sp.CpuOf(d.Pos));
        }

        // One instruction. Returns true to end the path. branch: CPU target of a branch / jump, -1 none
        private bool Step(Hc11CodeMap cm, Hc11Insn d, State st, int level, out int branch)
        {
            branch = -1;
            int at = cm.Space.CpuOf(d.Pos);
            string m = d.Mnem;
            Reg op;
            switch (m)
            {
                case "LDAA": st.A = Operand(d, st, false, at); return false;
                case "LDAB": st.B = Operand(d, st, false, at); return false;
                case "LDD":
                    op = Operand(d, st, true, at);
                    if (op.Known) { st.A = Reg.Const(op.Value >> 8); st.B = Reg.Const(op.Value & 0xFF); }
                    else
                    {
                        // Byte-wise taint when the two bytes come from different sources
                        Reg p;
                        int a = Addr(d, st, out p);
                        if (a >= 0) { Taint hi = ReadMem(st, a, at), lo = ReadMem(st, (a + 1) & 0xFFFF, at); st.A = new Reg { T = hi }; st.B = new Reg { T = lo }; }
                        else { st.A = op.Copy(); st.B = op.Copy(); }
                    }
                    return false;
                case "LDX": st.X = Operand(d, st, true, at); return false;
                case "LDY": st.Y = Operand(d, st, true, at); return false;
                case "STAA": Store(cm, d, st, st.A.T, 1, level); return false;
                case "STAB": Store(cm, d, st, st.B.T, 1, level); return false;
                case "STD":
                    {
                        Reg p;
                        int a = Addr(d, st, out p);
                        Taint t = Taint.Merge(st.A.T, st.B.T);
                        Store(cm, d, st, t, 2, level);
                        return false;
                    }
                case "STX": Store(cm, d, st, st.X.T, 2, level); return false;
                case "STY": Store(cm, d, st, st.Y.T, 2, level); return false;
                case "CLRA": st.A = Reg.Const(0); return false;
                case "CLRB": st.B = Reg.Const(0); return false;
                case "CLR": Store(cm, d, st, null, 1, level); return false;
                case "TAB": st.B = st.A.Copy(); return false;
                case "TBA": st.A = st.B.Copy(); return false;
                case "XGDX": { Reg a = st.A, b = st.B, x = st.X; Taint t = Taint.Merge(a.T, b.T); st.X = new Reg { Known = a.Known && b.Known, Value = (a.Value << 8 | b.Value) & 0xFFFF, T = t }; st.A = new Reg { Known = x.Known, Value = x.Value >> 8, T = x.T }; st.B = new Reg { Known = x.Known, Value = x.Value & 0xFF, T = x.T }; return false; }
                case "XGDY": { Reg a = st.A, b = st.B, y = st.Y; Taint t = Taint.Merge(a.T, b.T); st.Y = new Reg { Known = a.Known && b.Known, Value = (a.Value << 8 | b.Value) & 0xFFFF, T = t }; st.A = new Reg { Known = y.Known, Value = y.Value >> 8, T = y.T }; st.B = new Reg { Known = y.Known, Value = y.Value & 0xFF, T = y.T }; return false; }
                case "ABX":
                case "ABY":
                    {
                        Reg r = m == "ABX" ? st.X : st.Y;
                        Reg n;
                        if (st.B.T != null) n = new Reg { T = Taint.Merge(r.T, st.B.T), TableBase = r.Known && r.T == null ? r.Value : r.TableBase };
                        else if (r.Known && st.B.Known) n = Reg.Const(r.Value + st.B.Value);
                        else n = new Reg { T = r.T, TableBase = r.TableBase };
                        if (m == "ABX") st.X = n; else st.Y = n;
                        return false;
                    }
                case "INX": if (st.X.Known) st.X.Value = (st.X.Value + 1) & 0xFFFF; return false;
                case "DEX": if (st.X.Known) st.X.Value = (st.X.Value - 1) & 0xFFFF; return false;
                case "INY": if (st.Y.Known) st.Y.Value = (st.Y.Value + 1) & 0xFFFF; return false;
                case "DEY": if (st.Y.Known) st.Y.Value = (st.Y.Value - 1) & 0xFFFF; return false;
                case "MUL": { Taint t = Taint.Merge(st.A.T, st.B.T); if (t != null) t = t.With("×"); st.A = new Reg { T = t }; st.B = new Reg { T = t }; return false; }
                case "IDIV":
                case "FDIV": { Taint t = Taint.Merge(Taint.Merge(st.A.T, st.B.T), st.X.T); if (t != null) t = t.With("÷"); st.X = new Reg { T = t }; st.A = new Reg { T = t }; st.B = new Reg { T = t }; return false; }
                case "LSRD": case "ASLD":
                    { Taint t = Taint.Merge(st.A.T, st.B.T); if (t != null) t = t.With(m == "LSRD" ? "/2" : "×2"); st.A = new Reg { T = t }; st.B = new Reg { T = t }; return false; }
                case "ABA": st.A = new Reg { T = Mix(st.A.T, st.B.T, "+") }; return false;
                case "SBA": st.A = new Reg { T = Mix(st.A.T, st.B.T, "−") }; return false;
                case "PSHA": st.Stack.Add(st.A.T); return false;
                case "PSHB": st.Stack.Add(st.B.T); return false;
                case "PSHX": st.Stack.Add(st.X.T); st.Stack.Add(st.X.T); return false;
                case "PSHY": st.Stack.Add(st.Y.T); st.Stack.Add(st.Y.T); return false;
                case "PULA": st.A = new Reg { T = Pop(st) }; return false;
                case "PULB": st.B = new Reg { T = Pop(st) }; return false;
                case "PULX": { Pop(st); st.X = new Reg { T = Pop(st) }; return false; }
                case "PULY": { Pop(st); st.Y = new Reg { T = Pop(st) }; return false; }
                case "TSX": case "TSY": if (m == "TSX") st.X = Reg.Unknown(); else st.Y = Reg.Unknown(); return false;
                case "RTS": case "RTI": case "SWI": case "WAI": case "STOP": return true;
                case "JSR": case "BSR":
                    {
                        // Subroutine: results in A / B from the tainted inputs (lookup routines take X = table, A / B = input)
                        int target = d.Mode == Hc11Mode.REL ? d.Target : (d.Mode == Hc11Mode.EXT ? d.Val : -1);
                        // Input: A (lookup routines), else B / X. The result goes to A; B and X are left unknown
                        Taint t = st.A.T ?? st.B.T ?? st.X.T;
                        if (t != null)
                        {
                            string what = "sub $" + (target >= 0 ? target.ToString("X4") : "?") + (st.X.Known && st.X.T == null ? " (X=$" + st.X.Value.ToString("X4") + ")" : "");
                            t = t.With(what);
                        }
                        st.A = new Reg { T = t }; st.B = new Reg { T = st.A.T != null && st.B.T != null ? t : null }; st.X = Reg.Unknown(); st.Y = Reg.Unknown();
                        return false;
                    }
                case "JMP":
                    if (d.Mode == Hc11Mode.EXT) { branch = d.Val; return false; }
                    return true;
            }
            if (d.Mode == Hc11Mode.REL) { branch = d.Target; return false; }
            if (d.Mode == Hc11Mode.BRD || d.Mode == Hc11Mode.BRX || d.Mode == Hc11Mode.BRY) { branch = d.Target; return false; }
            // Accumulator arithmetic with a memory / immediate operand
            if (m.Length == 4 && (m.EndsWith("A") || m.EndsWith("B")) && (m.StartsWith("ADD") || m.StartsWith("SUB") || m.StartsWith("ADC") || m.StartsWith("SBC") || m.StartsWith("AND") || m.StartsWith("ORA") || m.StartsWith("EOR")))
            {
                bool isA = m.EndsWith("A");
                Reg acc = isA ? st.A : st.B;
                op = Operand(d, st, false, at);
                string sym = m.StartsWith("ADD") || m.StartsWith("ADC") ? "+" : m.StartsWith("SUB") || m.StartsWith("SBC") ? "−" : m.StartsWith("AND") ? "&" : m.StartsWith("ORA") ? "|" : "^";
                Reg r = new Reg { T = Mix(acc.T, op.T, sym) };
                if (r.T == null && acc.Known && op.Known) r = Reg.Const(acc.Value);
                if (isA) st.A = r; else st.B = r;
                return false;
            }
            if (m == "ADDD" || m == "SUBD")
            {
                op = Operand(d, st, true, at);
                Taint t = Mix(Taint.Merge(st.A.T, st.B.T), op.T, m == "ADDD" ? "+" : "−");
                st.A = new Reg { T = t }; st.B = new Reg { T = t };
                return false;
            }
            // Shifts / rotates / NEG / COM / INC / DEC on accumulators keep the taint
            if (m.Length >= 4 && (m.EndsWith("A") || m.EndsWith("B")) && (m.StartsWith("LSR") || m.StartsWith("ASR") || m.StartsWith("ASL") || m.StartsWith("ROR") || m.StartsWith("ROL") || m.StartsWith("NEG") || m.StartsWith("COM") || m.StartsWith("INC") || m.StartsWith("DEC")))
            {
                bool isA = m.EndsWith("A");
                Reg acc = isA ? st.A : st.B;
                string sym = m.StartsWith("LSR") || m.StartsWith("ASR") ? "/2" : m.StartsWith("ASL") ? "×2" : m.StartsWith("NEG") ? "neg" : m.StartsWith("COM") ? "not" : null;
                Reg r = new Reg { T = acc.T == null ? null : (sym != null ? acc.T.With(sym) : acc.T) };
                if (isA) st.A = r; else st.B = r;
                return false;
            }
            if (m == "STS" || m == "LDS" || m == "TXS" || m == "TYS" || m == "INS" || m == "DES") return false;
            return false;
        }

        private static Taint Pop(State st)
        {
            if (st.Stack.Count == 0) return null;
            Taint t = st.Stack[st.Stack.Count - 1];
            st.Stack.RemoveAt(st.Stack.Count - 1);
            return t;
        }

        private static Taint Mix(Taint a, Taint b, string sym)
        {
            if (a == null && b == null) return null;
            Taint t = Taint.Merge(a, b);
            if (a != null && b != null) t = t.With(sym + " input");
            else if (a != null) t = t.With(sym);
            return t;
        }

        // ---------------- Report ----------------
        // names: Space << 16 | address -> name (from the datastream / scaling file)
        // tableName: (space, CPU address) -> table name or null
        public string Report(Dictionary<long, string> names, Func<int, int, string> tableName = null)
        {
            this.tableName = tableName;
            StringBuilder sb = new StringBuilder();
            Func<long, string> name = k =>
            {
                string n;
                string side = (k >> 16) == 0 ? "" : "[" + (k >> 16).ToString("X") + "]";
                return side + "$" + (k & 0xFFFF).ToString("X4") + (names != null && names.TryGetValue(k, out n) ? " " + n : "");
            };
            sb.AppendLine("A/D INPUTS");
            foreach (Hc11AdcSource s in Sources.Values.OrderBy(x => x.Space).ThenBy(x => x.Channel).ThenBy(x => x.Mux))
            {
                List<Hc11RamOrigin> direct = Vars.Values.Where(v => v.Level == 1 && v.Adc.Contains(s.Key)).OrderBy(v => v.Ram).ToList();
                sb.AppendLine("  " + (s.Space == 0 ? "" : "[" + s.Space.ToString("X") + "] ") + s + "  (ADCTL $" + (s.Ctl < 0 ? "??" : s.Ctl.ToString("X2")) + ", read at " +
                    string.Join(" ", s.ReadAt.Take(4).Select(a => "$" + a.ToString("X4"))) + (s.ReadAt.Count > 4 ? " ..." : "") + ")");
                foreach (Hc11RamOrigin v in direct)
                    sb.AppendLine("      -> " + name(v.Key) + (v.Ops.Length > 0 ? "   [" + Compact(v.Ops, v.Space) + "]" : ""));
            }
            sb.AppendLine();
            sb.AppendLine("RAM VARIABLES BACK TO THE A/D INPUTS");
            Dictionary<long, string> chainCache = new Dictionary<long, string>();
            foreach (Hc11RamOrigin v in Vars.Values.OrderBy(x => x.Space).ThenBy(x => x.Ram))
            {
                if (names != null && !names.ContainsKey(v.Key) && v.Level > 1) continue;     // Named ones and the first level only
                sb.AppendLine("  " + name(v.Key) + "  <=  " + Chain(v, name, new HashSet<long>(), 0));
            }
            return sb.ToString();
        }

        private Func<int, int, string> tableName;

        // Operation list for reading: table lookups and subroutines kept, runs of arithmetic shortened to "calc"
        public string Compact(string ops, int space)
        {
            List<string> res = new List<string>();
            List<string> run = new List<string>();
            Action flush = () =>
            {
                if (run.Count == 0) return;
                if (run.Count <= 2) res.AddRange(run); else res.Add("calc");
                run.Clear();
            };
            foreach (string o0 in ops.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries))
            {
                string o = o0;
                System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(o, @"^sub \$([0-9A-F]{4}) \(X=\$([0-9A-F]{4})\)$");
                System.Text.RegularExpressions.Match tm = System.Text.RegularExpressions.Regex.Match(o, @"^table \$([0-9A-F]{4})$");
                if (m.Success) { flush(); res.Add("lookup " + TableText(Convert.ToInt32(m.Groups[2].Value, 16), space) + " (sub $" + m.Groups[1].Value + ")"); }
                else if (tm.Success) { flush(); res.Add("table " + TableText(Convert.ToInt32(tm.Groups[1].Value, 16), space)); }
                else if (o.StartsWith("sub ")) { flush(); res.Add(o); }
                else if (o != "indexed") run.Add(o.Replace(" input", ""));
            }
            flush();
            return string.Join(", ", res);
        }

        private string TableText(int cpu, int space)
        {
            string n = tableName != null ? tableName(space, cpu) : null;
            return "$" + cpu.ToString("X4") + (string.IsNullOrEmpty(n) ? "" : " \"" + n + "\"");
        }

        // Short description of a variable's A/D origin for names: "A/D AN5 mux 2, table $EED1"
        public string Describe(Hc11RamOrigin v)
        {
            HashSet<string> adc = new HashSet<string>();
            HashSet<long> seen = new HashSet<long>();
            Stack<Hc11RamOrigin> st = new Stack<Hc11RamOrigin>();
            st.Push(v);
            while (st.Count > 0)
            {
                Hc11RamOrigin x = st.Pop();
                if (!seen.Add(x.Key)) continue;
                adc.UnionWith(x.Adc);
                foreach (long r in x.FromRam) { Hc11RamOrigin p; if (Vars.TryGetValue(r, out p)) st.Push(p); }
            }
            string src = string.Join(" + ", adc.Where(a => Sources.ContainsKey(a)).Select(a => Sources[a].ToString()).Distinct().OrderBy(s => s));
            string ops = v.Ops.Length > 0 && !v.Serial ? Compact(v.Ops, v.Space) : "";
            return "from " + src + (v.Serial ? " (serial link)" : "") + (ops.Length > 0 && ops.Length < 60 ? ", " + ops : "");
        }

        private string Chain(Hc11RamOrigin v, Func<long, string> name, HashSet<long> seen, int depth)
        {
            seen.Add(v.Key);
            List<string> parts = new List<string>();
            foreach (string a in v.Adc) parts.Add(Sources.ContainsKey(a) ? Sources[a].ToString() + ((Sources[a].Space == v.Space) ? "" : " [" + Sources[a].Space.ToString("X") + "]") : a);
            foreach (long r in v.FromRam)
            {
                Hc11RamOrigin p;
                if (depth < 4 && !seen.Contains(r) && Vars.TryGetValue(r, out p)) parts.Add(name(r) + " <= " + Chain(p, name, seen, depth + 1));
                else parts.Add(name(r));
            }
            string ops = v.Ops.Length > 0 ? "[" + Compact(v.Ops, v.Space) + "] " : "";
            return ops + (parts.Count == 1 ? parts[0] : "(" + string.Join("; ", parts) + ")");
        }

        // Tuner helper: names from the RAM input list (and the datastream links), table names from the table list
        public static Hc11AdcTrace ForPcm(byte[] buf, List<TableData> tds, List<Hc11RamInput> scaling, List<Hc11Aldl.Link> links, List<string> log, out string report)
        {
            Hc11AdcTrace tr = new Hc11AdcTrace();
            report = "";
            List<Hc11Space> spaces = Hc11CodeMap.DetectSpaces(buf);
            if (spaces == null) { log.Add("Not a 68HC11 bin"); return tr; }
            Dictionary<long, string> names = new Dictionary<long, string>();
            if (scaling != null)
                foreach (Hc11RamInput s in scaling)
                    if (!string.IsNullOrEmpty(s.Name)) names[(long)s.Space << 16 | (uint)s.Addr] = s.Name;
            Dictionary<long, long> serial = new Dictionary<long, long>();
            if (links != null)
            {
                int aldlSpace = links.Count > 0 ? links[0].Space : 0;
                foreach (IGrouping<AldlDsItem, Hc11Aldl.Link> g in links.Where(l => l.Item != null).GroupBy(l => l.Item))
                {
                    Hc11Aldl.Link rx = g.FirstOrDefault(x => x.Space == aldlSpace);
                    if (rx == null) continue;
                    foreach (Hc11Aldl.Link tx in g.Where(x => x.Space != aldlSpace))
                        serial[(long)rx.Space << 16 | (uint)rx.Ram] = (long)tx.Space << 16 | (uint)tx.Ram;
                }
                foreach (Hc11Aldl.Link l in links)
                {
                    long k = (long)l.Space << 16 | (uint)l.Ram;
                    if (!names.ContainsKey(k) && l.Item != null) names[k] = l.Item.Name;
                }
            }
            tr.Run(buf, spaces, serial, log);
            Func<int, int, string> tn = (space, cpu) =>
            {
                if (tds == null) return null;
                Hc11Space sp = spaces.FirstOrDefault(s => s.FileStart == space);
                int f = sp != null ? sp.FileOf(cpu) : -1;
                if (f < 0) return null;
                foreach (TableData td in tds)
                {
                    long a = td.StartAddress();
                    if (f >= a && f < a + Math.Max(1, td.Size())) return td.TableName;
                }
                return null;
            };
            report = string.Join(Environment.NewLine, log) + Environment.NewLine + Environment.NewLine + tr.Report(names, tn);
            return tr;
        }
    }

}
