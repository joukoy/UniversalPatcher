using System;
using System.Collections.Generic;
using System.Linq;

// Motorola 68HC11: instruction decoder, code discovery and data references (tableseek generator).
//
// A 68HC11 sees 64 kB. A bin can hold more than one 64 kB address space: the LT1 PCM bin is the T-side and the
// E-side processor stacked (0x00000 and 0x10000). A 32 kB bin is the upper half (CPU 0x8000-0xFFFF).
// RAM / registers are at 0x0000-0x1FFF, vectors at the end of the space.
//
// Code is found by following the flow from the vectors, jump tables (LDX #tbl ; ASLB ; ABX ; LDX 0,X ; JMP 0,X)
// and, for code that is reached in other ways, a scan for load instructions with a data address followed by
// instructions that decode.

namespace UniversalPatcher
{
    public enum Hc11Mode { INH, IMM8, IMM16, DIR, EXT, IX, IY, REL, BSD, BSX, BSY, BRD, BRX, BRY }

    public class Hc11Insn
    {
        public int Pos;             // File position
        public int Len;
        public int OpLen;           // Opcode bytes (1, or 2 with a 18 / 1A / CD prefix)
        public string Mnem;
        public Hc11Mode Mode;
        public int Val = -1;        // Immediate / address / index offset
        public int Target = -1;     // Branch target, CPU address
    }

    public static class Hc11Decoder
    {
        private static readonly Dictionary<int, KeyValuePair<string, Hc11Mode>> P1 = new Dictionary<int, KeyValuePair<string, Hc11Mode>>();
        private static readonly Dictionary<int, KeyValuePair<string, Hc11Mode>> P18 = new Dictionary<int, KeyValuePair<string, Hc11Mode>>();
        private static readonly Dictionary<int, KeyValuePair<string, Hc11Mode>> P1A = new Dictionary<int, KeyValuePair<string, Hc11Mode>>();
        private static readonly Dictionary<int, KeyValuePair<string, Hc11Mode>> PCD = new Dictionary<int, KeyValuePair<string, Hc11Mode>>();

        private static int OperandLen(Hc11Mode m)
        {
            switch (m)
            {
                case Hc11Mode.INH: return 0;
                case Hc11Mode.IMM16: case Hc11Mode.EXT: case Hc11Mode.BSD: case Hc11Mode.BSX: case Hc11Mode.BSY: return 2;
                case Hc11Mode.BRD: case Hc11Mode.BRX: case Hc11Mode.BRY: return 3;
                default: return 1;
            }
        }

        private static void S(Dictionary<int, KeyValuePair<string, Hc11Mode>> t, int op, string m, Hc11Mode mode)
        {
            t[op] = new KeyValuePair<string, Hc11Mode>(m, mode);
        }

        static Hc11Decoder()
        {
            string[] inh0 = { "TEST", "NOP", "IDIV", "FDIV", "LSRD", "ASLD", "TAP", "TPA", "INX", "DEX", "CLV", "SEV", "CLC", "SEC", "CLI", "SEI" };
            for (int i = 0; i < 16; i++) S(P1, i, inh0[i], Hc11Mode.INH);
            S(P1, 0x10, "SBA", Hc11Mode.INH); S(P1, 0x11, "CBA", Hc11Mode.INH);
            S(P1, 0x12, "BRSET", Hc11Mode.BRD); S(P1, 0x13, "BRCLR", Hc11Mode.BRD);
            S(P1, 0x14, "BSET", Hc11Mode.BSD); S(P1, 0x15, "BCLR", Hc11Mode.BSD);
            S(P1, 0x16, "TAB", Hc11Mode.INH); S(P1, 0x17, "TBA", Hc11Mode.INH); S(P1, 0x19, "DAA", Hc11Mode.INH); S(P1, 0x1B, "ABA", Hc11Mode.INH);
            S(P1, 0x1C, "BSET", Hc11Mode.BSX); S(P1, 0x1D, "BCLR", Hc11Mode.BSX); S(P1, 0x1E, "BRSET", Hc11Mode.BRX); S(P1, 0x1F, "BRCLR", Hc11Mode.BRX);
            string[] br = { "BRA", "BRN", "BHI", "BLS", "BCC", "BCS", "BNE", "BEQ", "BVC", "BVS", "BPL", "BMI", "BGE", "BLT", "BGT", "BLE" };
            for (int i = 0; i < 16; i++) S(P1, 0x20 + i, br[i], Hc11Mode.REL);
            string[] inh3 = { "TSX", "INS", "PULA", "PULB", "DES", "TXS", "PSHA", "PSHB", "PULX", "RTS", "ABX", "RTI", "PSHX", "MUL", "WAI", "SWI" };
            for (int i = 0; i < 16; i++) S(P1, 0x30 + i, inh3[i], Hc11Mode.INH);
            Dictionary<int, string> un = new Dictionary<int, string> { { 0, "NEG" }, { 3, "COM" }, { 4, "LSR" }, { 6, "ROR" }, { 7, "ASR" }, { 8, "ASL" }, { 9, "ROL" }, { 0xA, "DEC" }, { 0xC, "INC" }, { 0xD, "TST" }, { 0xF, "CLR" } };
            foreach (KeyValuePair<int, string> kv in un)
            {
                S(P1, 0x40 + kv.Key, kv.Value + "A", Hc11Mode.INH);
                S(P1, 0x50 + kv.Key, kv.Value + "B", Hc11Mode.INH);
                S(P1, 0x60 + kv.Key, kv.Value, Hc11Mode.IX);
                S(P1, 0x70 + kv.Key, kv.Value, Hc11Mode.EXT);
            }
            S(P1, 0x6E, "JMP", Hc11Mode.IX); S(P1, 0x7E, "JMP", Hc11Mode.EXT);
            string[] a = { "SUBA", "CMPA", "SBCA", "SUBD", "ANDA", "BITA", "LDAA", "STAA", "EORA", "ADCA", "ORAA", "ADDA", "CPX", "JSR", "LDS", "STS" };
            string[] b = { "SUBB", "CMPB", "SBCB", "ADDD", "ANDB", "BITB", "LDAB", "STAB", "EORB", "ADCB", "ORAB", "ADDB", "LDD", "STD", "LDX", "STX" };
            HashSet<string> w16 = new HashSet<string> { "SUBD", "CPX", "LDS", "ADDD", "LDD", "LDX" };
            for (int i = 0; i < 16; i++)
            {
                foreach (KeyValuePair<int, string[]> t in new[] { new KeyValuePair<int, string[]>(0x80, a), new KeyValuePair<int, string[]>(0xC0, b) })
                {
                    string n = t.Value[i];
                    int op = t.Key + i;
                    if (op != 0x87 && op != 0x8D && op != 0x8F && op != 0xC7 && op != 0xCD && op != 0xCF)
                        S(P1, op, n, w16.Contains(n) ? Hc11Mode.IMM16 : Hc11Mode.IMM8);
                    S(P1, op + 0x10, n, Hc11Mode.DIR);
                    S(P1, op + 0x20, n, Hc11Mode.IX);
                    S(P1, op + 0x30, n, Hc11Mode.EXT);
                }
            }
            S(P1, 0x8D, "BSR", Hc11Mode.REL); S(P1, 0x8F, "XGDX", Hc11Mode.INH); S(P1, 0xCF, "STOP", Hc11Mode.INH);
            // 18: Y versions of the X indexed instructions, and the Y register instructions
            foreach (KeyValuePair<int, KeyValuePair<string, Hc11Mode>> kv in P1.ToList())
                if (kv.Value.Value == Hc11Mode.IX)
                    S(P18, kv.Key, kv.Value.Key.Replace("CPX", "CPY").Replace("LDX", "LDY").Replace("STX", "STY"), Hc11Mode.IY);
            S(P18, 0x08, "INY", Hc11Mode.INH); S(P18, 0x09, "DEY", Hc11Mode.INH);
            S(P18, 0x1C, "BSET", Hc11Mode.BSY); S(P18, 0x1D, "BCLR", Hc11Mode.BSY); S(P18, 0x1E, "BRSET", Hc11Mode.BRY); S(P18, 0x1F, "BRCLR", Hc11Mode.BRY);
            S(P18, 0x30, "TSY", Hc11Mode.INH); S(P18, 0x35, "TYS", Hc11Mode.INH); S(P18, 0x38, "PULY", Hc11Mode.INH); S(P18, 0x3A, "ABY", Hc11Mode.INH);
            S(P18, 0x3C, "PSHY", Hc11Mode.INH); S(P18, 0x8C, "CPY", Hc11Mode.IMM16); S(P18, 0x8F, "XGDY", Hc11Mode.INH); S(P18, 0x9C, "CPY", Hc11Mode.DIR);
            S(P18, 0xBC, "CPY", Hc11Mode.EXT); S(P18, 0xCE, "LDY", Hc11Mode.IMM16); S(P18, 0xDE, "LDY", Hc11Mode.DIR); S(P18, 0xDF, "STY", Hc11Mode.DIR);
            S(P18, 0xFE, "LDY", Hc11Mode.EXT); S(P18, 0xFF, "STY", Hc11Mode.EXT);
            S(P1A, 0x83, "CPD", Hc11Mode.IMM16); S(P1A, 0x93, "CPD", Hc11Mode.DIR); S(P1A, 0xA3, "CPD", Hc11Mode.IX); S(P1A, 0xB3, "CPD", Hc11Mode.EXT);
            S(P1A, 0xAC, "CPY", Hc11Mode.IX); S(P1A, 0xEE, "LDY", Hc11Mode.IX); S(P1A, 0xEF, "STY", Hc11Mode.IX);
            S(PCD, 0xA3, "CPD", Hc11Mode.IY); S(PCD, 0xAC, "CPX", Hc11Mode.IY); S(PCD, 0xEE, "LDX", Hc11Mode.IY); S(PCD, 0xEF, "STX", Hc11Mode.IY);
        }

        // pos: file position; cpuOfPos: CPU address of that position (for branch targets)
        public static Hc11Insn Decode(byte[] buf, int pos, int cpuOfPos)
        {
            if (pos < 0 || pos >= buf.Length) return null;
            int op = buf[pos], pre = 0;
            KeyValuePair<string, Hc11Mode> e;
            if (op == 0x18 || op == 0x1A || op == 0xCD)
            {
                if (pos + 1 >= buf.Length) return null;
                Dictionary<int, KeyValuePair<string, Hc11Mode>> t = op == 0x18 ? P18 : (op == 0x1A ? P1A : PCD);
                if (!t.TryGetValue(buf[pos + 1], out e)) return null;
                pre = 1;
            }
            else if (!P1.TryGetValue(op, out e)) return null;
            Hc11Insn ins = new Hc11Insn { Pos = pos, Mnem = e.Key, Mode = e.Value, OpLen = 1 + pre };
            ins.Len = ins.OpLen + OperandLen(e.Value);
            if (pos + ins.Len > buf.Length) return null;
            int q = pos + ins.OpLen;
            switch (e.Value)
            {
                case Hc11Mode.IMM16: case Hc11Mode.EXT: ins.Val = buf[q] << 8 | buf[q + 1]; break;
                case Hc11Mode.INH: break;
                default: ins.Val = buf[q]; break;
            }
            if (e.Value == Hc11Mode.REL) ins.Target = (cpuOfPos + ins.Len + (sbyte)buf[q]) & 0xFFFF;
            if (e.Value == Hc11Mode.BRD || e.Value == Hc11Mode.BRX || e.Value == Hc11Mode.BRY) ins.Target = (cpuOfPos + ins.Len + (sbyte)buf[q + 2]) & 0xFFFF;
            return ins;
        }

        // Bytes of the instruction that change when code or data moves: 16 bit addresses and branch displacements
        public static void ContextMasks(Hc11Insn ins, int wFrom, int[] masks)
        {
            int q = ins.Pos + ins.OpLen;
            Action<int> clear = p => { int j = p - wFrom; if (j >= 0 && j < masks.Length) masks[j] = 0; };
            switch (ins.Mode)
            {
                case Hc11Mode.EXT:
                    clear(q); clear(q + 1); break;
                case Hc11Mode.IMM16:
                    if (ins.Mnem == "LDX" || ins.Mnem == "LDY" || ins.Mnem == "CPX" || ins.Mnem == "CPY" || ins.Mnem == "LDS" || (ins.Val >= 0x2000)) { clear(q); clear(q + 1); }
                    break;
                case Hc11Mode.REL: clear(q); break;
                case Hc11Mode.BRD: case Hc11Mode.BRX: case Hc11Mode.BRY: clear(q + 2); break;
            }
        }
    }

    // One 64 kB address space in a bin
    public class Hc11Space
    {
        public int FileStart;       // File position of the space's first byte
        public int Size;            // Bytes in the file
        public int CpuBase;         // CPU address of FileStart (0 for 64 kB, 0x8000 for a 32 kB space)
        public int CpuOf(int filePos) { return filePos - FileStart + CpuBase; }
        public int FileOf(int cpu) { return cpu < CpuBase || cpu >= CpuBase + Size ? -1 : cpu - CpuBase + FileStart; }
        public bool Contains(int filePos) { return filePos >= FileStart && filePos < FileStart + Size; }
    }

    public class Hc11Ref
    {
        public int OperandPos;      // File position of the 2 address bytes
        public int InsPos;          // File position of the instruction
        public int Back;            // OperandPos - InsPos
        public string Mnem;
        public bool Flow;           // Found by following the code (not by the load instruction scan)
    }

    public class Hc11CodeMap
    {
        public Hc11Space Space;
        public Dictionary<int, Hc11Insn> Code = new Dictionary<int, Hc11Insn>();      // File position -> instruction
        public HashSet<int> CodeBytes = new HashSet<int>();
        public Dictionary<int, List<Hc11Ref>> Refs = new Dictionary<int, List<Hc11Ref>>();   // CPU address -> references

        // 64 kB spaces of a 68HC11 bin, or null when the bin does not look like 68HC11 code
        public static List<Hc11Space> DetectSpaces(byte[] buf)
        {
            List<Hc11Space> l = new List<Hc11Space>();
            if (buf.Length == 0x8000)
                l.Add(new Hc11Space { FileStart = 0, Size = 0x8000, CpuBase = 0x8000 });
            else if (buf.Length % 0x10000 == 0 && buf.Length <= 0x40000)
                for (int s = 0; s < buf.Length; s += 0x10000) l.Add(new Hc11Space { FileStart = s, Size = 0x10000, CpuBase = 0 });
            else return null;
            foreach (Hc11Space sp in l)
            {
                // Vectors at the end of the space: most point into the space's ROM and decode
                int ok = 0, n = 0;
                for (int v = 0xFFD6; v < 0x10000; v += 2)
                {
                    int f = sp.FileOf(v);
                    if (f < 0) continue;
                    n++;
                    int t = buf[f] << 8 | buf[f + 1];
                    int ft = sp.FileOf(t);
                    if (t >= 0x2000 && ft >= 0 && Hc11Decoder.Decode(buf, ft, t) != null) ok++;
                }
                if (n == 0 || ok * 4 < n * 3) return null;
                int reset = sp.FileOf(0xFFFE);
                int rv = buf[reset] << 8 | buf[reset + 1];
                if (rv < 0x2000 || sp.FileOf(rv) < 0) return null;
            }
            return l;
        }

        public static Hc11CodeMap Build(byte[] buf, Hc11Space sp, Func<int, bool> isData)
        {
            Hc11CodeMap m = new Hc11CodeMap();
            m.Space = sp;
            HashSet<int> starts = new HashSet<int>();
            for (int v = 0xFFC0; v < 0x10000; v += 2)
            {
                int f = sp.FileOf(v);
                if (f < 0) continue;
                int t = buf[f] << 8 | buf[f + 1];
                if (t >= 0x2000 && sp.FileOf(t) >= 0) starts.Add(sp.FileOf(t));
            }
            Explore(buf, sp, m, starts);
            int cmin = m.Code.Count > 0 ? m.Code.Keys.Min() : sp.FileStart, cmax = m.Code.Count > 0 ? m.Code.Keys.Max() : sp.FileStart + sp.Size;
            for (int round = 0; round < 20; round++)
            {
                HashSet<int> add = JumpTableTargets(buf, sp, m, cmin, cmax);
                add.ExceptWith(starts);
                if (add.Count == 0) break;
                starts.UnionWith(add);
                Explore(buf, sp, m, add);
            }
            foreach (Hc11Insn d in m.Code.Values)
                for (int k = 0; k < d.Len; k++) m.CodeBytes.Add(d.Pos + k);
            // References from the discovered code
            foreach (Hc11Insn d in m.Code.Values)
                AddRef(m, d, true);
            // Load instructions outside the discovered code: data address + 8 instructions that decode
            for (int p = sp.FileStart + Math.Max(0, 0x2000 - sp.CpuBase); p < sp.FileStart + sp.Size - 3; p++)
            {
                if (m.CodeBytes.Contains(p) || (isData != null && isData(p))) continue;
                Hc11Insn d = Hc11Decoder.Decode(buf, p, sp.CpuOf(p));
                if (d == null || !IsDataLoad(d)) continue;
                int fv = sp.FileOf(d.Val);
                if (d.Val < 0x2000 || fv < 0 || m.CodeBytes.Contains(fv)) continue;
                int q = p + d.Len;
                bool ok = true;
                for (int k = 0; k < 8 && ok; k++)
                {
                    Hc11Insn e = Hc11Decoder.Decode(buf, q, sp.CpuOf(q));
                    if (e == null) ok = false; else q += e.Len;
                }
                if (ok) AddRef(m, d, false);
            }
            return m;
        }

        private static readonly HashSet<string> Loads = new HashSet<string> { "LDX", "LDY", "LDD", "LDAA", "LDAB", "CPX", "CPY", "CPD", "CMPA", "CMPB", "ADDD", "SUBD", "ADDA", "ADDB", "SUBA", "SUBB", "ANDA", "ANDB", "ORAA", "ORAB", "BITA", "BITB", "EORA", "EORB", "ADCA", "ADCB", "SBCA", "SBCB" };
        private static bool IsDataLoad(Hc11Insn d)
        {
            if (!Loads.Contains(d.Mnem)) return false;
            if (d.Mode == Hc11Mode.EXT) return true;
            return d.Mode == Hc11Mode.IMM16 && (d.Mnem == "LDX" || d.Mnem == "LDY" || d.Mnem == "LDD" || d.Mnem == "CPX" || d.Mnem == "CPY" || d.Mnem == "CPD" || d.Mnem == "ADDD" || d.Mnem == "SUBD");
        }

        private static void AddRef(Hc11CodeMap m, Hc11Insn d, bool flow)
        {
            if ((d.Mode != Hc11Mode.IMM16 && d.Mode != Hc11Mode.EXT) || d.Mnem == "JSR" || d.Mnem == "JMP") return;
            if (d.Mode == Hc11Mode.IMM16 && !IsDataLoad(d)) return;
            int fv = m.Space.FileOf(d.Val);
            if (fv < 0 || m.CodeBytes.Contains(fv)) return;
            List<Hc11Ref> l;
            if (!m.Refs.TryGetValue(d.Val, out l)) m.Refs[d.Val] = l = new List<Hc11Ref>();
            l.Add(new Hc11Ref { OperandPos = d.Pos + d.OpLen, InsPos = d.Pos, Back = d.OpLen, Mnem = d.Mnem, Flow = flow });
        }

        private static void Explore(byte[] buf, Hc11Space sp, Hc11CodeMap m, IEnumerable<int> starts)
        {
            Stack<int> todo = new Stack<int>(starts);
            int lo = sp.FileOf(Math.Max(0x2000, sp.CpuBase));
            while (todo.Count > 0)
            {
                int p = todo.Pop();
                while (p >= lo && sp.Contains(p) && !m.Code.ContainsKey(p))
                {
                    Hc11Insn d = Hc11Decoder.Decode(buf, p, sp.CpuOf(p));
                    if (d == null || !sp.Contains(p + d.Len - 1)) break;
                    m.Code[p] = d;
                    if (d.Target >= 0 && sp.FileOf(d.Target) >= lo) todo.Push(sp.FileOf(d.Target));
                    if ((d.Mnem == "JSR" || d.Mnem == "JMP") && d.Mode == Hc11Mode.EXT && d.Val >= 0x2000 && sp.FileOf(d.Val) >= 0) todo.Push(sp.FileOf(d.Val));
                    if (d.Mnem == "RTS" || d.Mnem == "RTI" || d.Mnem == "STOP" || d.Mnem == "JMP" || d.Mnem == "BRA" || d.Mnem == "SWI") break;
                    p += d.Len;
                }
            }
        }

        // LDX #tbl ; ASLB ; ABX ; LDX 0,X ; JMP / JSR 0,X  (optional CMPB #n before it limits the table)
        private static HashSet<int> JumpTableTargets(byte[] buf, Hc11Space sp, Hc11CodeMap m, int cmin, int cmax)
        {
            HashSet<int> res = new HashSet<int>();
            List<int> ps = m.Code.Keys.OrderBy(x => x).ToList();
            for (int i = 0; i < ps.Count; i++)
            {
                Hc11Insn d = m.Code[ps[i]];
                if ((d.Mnem != "JMP" && d.Mnem != "JSR") || (d.Mode != Hc11Mode.IX && d.Mode != Hc11Mode.IY)) continue;
                int tbl = -1, bound = -1;
                bool abx = false;
                for (int k = i - 1; k >= Math.Max(0, i - 4); k--) { string mn = m.Code[ps[k]].Mnem; if (mn == "ABX" || mn == "ABY") abx = true; }
                if (!abx) continue;
                for (int k = i - 1; k >= Math.Max(0, i - 8); k--)
                {
                    Hc11Insn e = m.Code[ps[k]];
                    if ((e.Mnem == "LDX" || e.Mnem == "LDY") && e.Mode == Hc11Mode.IMM16) { tbl = e.Val; break; }
                }
                for (int k = i - 1; k >= Math.Max(0, i - 12); k--)
                {
                    Hc11Insn e = m.Code[ps[k]];
                    if ((e.Mnem == "CMPB" || e.Mnem == "CMPA") && e.Mode == Hc11Mode.IMM8) { bound = e.Val + 1; break; }
                }
                if (tbl < 0) continue;
                int n = bound > 0 && bound <= 64 ? bound : 32;
                for (int k = 0; k < n; k++)
                {
                    int fa = sp.FileOf(tbl + 2 * k);
                    if (fa < 0 || fa + 1 >= buf.Length) break;
                    int t = buf[fa] << 8 | buf[fa + 1];
                    int ft = sp.FileOf(t);
                    bool ok = ft >= cmin && ft <= cmax && Hc11Decoder.Decode(buf, ft, t) != null && !(t >= tbl && t < tbl + 2 * n);
                    if (!ok) { if (bound < 0) break; continue; }
                    res.Add(ft);
                }
            }
            return res;
        }

        // Instructions around a position: decoded code when known, otherwise forward decoding from the position
        public List<Hc11Insn> Around(byte[] buf, int insPos, int from, int to)
        {
            List<Hc11Insn> l = new List<Hc11Insn>();
            // Backwards: known instruction starts, or a decodable instruction ending exactly at the current start
            int start = insPos;
            while (start > from)
            {
                Hc11Insn found = null;
                for (int back = 1; back <= 5 && start - back >= Space.FileStart; back++)
                {
                    Hc11Insn c;
                    if (Code.TryGetValue(start - back, out c) && c.Len == back) { found = c; break; }
                }
                if (found == null)
                    for (int back = 1; back <= 5 && start - back >= Space.FileStart; back++)
                    {
                        Hc11Insn c = Hc11Decoder.Decode(buf, start - back, Space.CpuOf(start - back));
                        if (c != null && c.Len == back) { found = c; break; }
                    }
                if (found == null) break;
                l.Insert(0, found);
                start = found.Pos;
            }
            int p = insPos;
            while (p < to && Space.Contains(p))
            {
                Hc11Insn d = Hc11Decoder.Decode(buf, p, Space.CpuOf(p));
                if (d == null) break;
                l.Add(d);
                p += d.Len;
            }
            return l;
        }
    }
}
