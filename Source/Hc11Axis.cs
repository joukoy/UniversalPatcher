// 68HC11 table axes from code: a small emulator runs the code from the table load (LDX #table) to the table
// lookup, with the RAM inputs swept over 0..255. The lookup subtracts the header bytes from the inputs (SUBA 0,X /
// SUBB 1,X) and uses 16 counts per cell, so the input value where each cell starts is the axis breakpoint (raw).
// The code before the lookup can scale the input (ASLA: half size cells, two variables for two RPM ranges...),
// the emulator follows it as such.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace UniversalPatcher
{
    // Minimal 68HC11 CPU: enough for the code between a table load and its lookup
    public class Hc11Emu
    {
        public byte[] Buf;
        public Hc11Space Space;
        public Dictionary<int, Hc11Insn> Code;       // Decoded code (optional): used first
        public int A, B, X, Y, SP = 0x01FF, PC;
        public bool C, Z, N, V;
        // RAM 0000-1FFF: values written in this run (stamp = run number), otherwise Dflt (the inputs)
        public byte[] Dflt = new byte[0x2000];
        private byte[] ram = new byte[0x2000];
        private int[] stamp = new int[0x2000];
        private int[] readStamp = new int[0x2000];
        private int gen = 1;
        public List<int> RamReads = new List<int>();     // Addresses read below 0x2000 (first read of each), in order
        public long ReadHash;                            // Order independent hash of the addresses read
        public Func<Hc11Emu, Hc11Insn, bool> OnInsn;      // Called before each instruction; true = stop
        public int Steps;
        public string Stop;                               // Why the run stopped
        private int depth;

        public int D { get { return A << 8 | B; } set { A = (value >> 8) & 0xFF; B = value & 0xFF; } }

        public byte Read(int addr)
        {
            addr &= 0xFFFF;
            if (addr < 0x2000)
            {
                if (stamp[addr] == gen) return ram[addr];
                if (readStamp[addr] != gen) { readStamp[addr] = gen; RamReads.Add(addr); ReadHash += (addr + 1) * unchecked((long)0x9E3779B97F4A7C15UL); }
                return Dflt[addr];
            }
            int f = Space.FileOf(addr);
            return f >= 0 && f < Buf.Length ? Buf[f] : (byte)0xFF;
        }
        public int Read16(int addr) { return Read(addr) << 8 | Read(addr + 1); }
        public void Write(int addr, int v) { addr &= 0xFFFF; if (addr < 0x2000) { ram[addr] = (byte)v; stamp[addr] = gen; } }
        // New run: written RAM forgotten, registers cleared
        public void Reset()
        {
            gen++;
            RamReads.Clear(); ReadHash = 0;
            A = B = X = Y = 0; SP = 0x01FF; C = Z = N = V = false;
        }
        public void Write16(int addr, int v) { Write(addr, v >> 8); Write(addr + 1, v); }
        private void Push(int v) { Write(SP, v); SP = (SP - 1) & 0xFFFF; }
        private int Pull() { SP = (SP + 1) & 0xFFFF; return SP < 0x2000 && stamp[SP] == gen ? ram[SP] : 0; }

        private void NZ8(int r) { N = (r & 0x80) != 0; Z = (r & 0xFF) == 0; }
        private void NZ16(int r) { N = (r & 0x8000) != 0; Z = (r & 0xFFFF) == 0; }
        private int Add8(int a, int b, int c) { int r = a + b + c; C = r > 0xFF; V = ((~(a ^ b) & (a ^ r)) & 0x80) != 0; NZ8(r); return r & 0xFF; }
        private int Sub8(int a, int b, int c) { int r = a - b - c; C = r < 0; V = (((a ^ b) & (a ^ r)) & 0x80) != 0; NZ8(r); return r & 0xFF; }
        private int Add16(int a, int b) { int r = a + b; C = r > 0xFFFF; V = ((~(a ^ b) & (a ^ r)) & 0x8000) != 0; NZ16(r); return r & 0xFFFF; }
        private int Sub16(int a, int b) { int r = a - b; C = r < 0; V = (((a ^ b) & (a ^ r)) & 0x8000) != 0; NZ16(r); return r & 0xFFFF; }

        // Effective address of the operand
        private int Ea(Hc11Insn i)
        {
            switch (i.Mode)
            {
                case Hc11Mode.DIR: case Hc11Mode.EXT: return i.Val;
                case Hc11Mode.IX: return (X + i.Val) & 0xFFFF;
                case Hc11Mode.IY: return (Y + i.Val) & 0xFFFF;
                case Hc11Mode.BSD: case Hc11Mode.BRD: return Buf[i.Pos + i.OpLen];
                case Hc11Mode.BSX: case Hc11Mode.BRX: return (X + Buf[i.Pos + i.OpLen]) & 0xFFFF;
                case Hc11Mode.BSY: case Hc11Mode.BRY: return (Y + Buf[i.Pos + i.OpLen]) & 0xFFFF;
            }
            return -1;
        }
        private int Op8(Hc11Insn i) { return i.Mode == Hc11Mode.IMM8 ? i.Val : Read(Ea(i)); }
        private int Op16(Hc11Insn i) { return i.Mode == Hc11Mode.IMM16 ? i.Val : Read16(Ea(i)); }

        private Hc11Insn Fetch(int pc)
        {
            int f = Space.FileOf(pc);
            if (f < 0) return null;
            Hc11Insn ins;
            if (Code != null && Code.TryGetValue(f, out ins)) return ins;
            return Hc11Decoder.Decode(Buf, f, pc);
        }

        private bool Cond(string m)
        {
            switch (m)
            {
                case "BRA": return true;
                case "BRN": return false;
                case "BHI": return !C && !Z;
                case "BLS": return C || Z;
                case "BCC": return !C;
                case "BCS": return C;
                case "BNE": return !Z;
                case "BEQ": return Z;
                case "BVC": return !V;
                case "BVS": return V;
                case "BPL": return !N;
                case "BMI": return N;
                case "BGE": return N == V;
                case "BLT": return N != V;
                case "BGT": return !Z && N == V;
                case "BLE": return Z || N != V;
            }
            return false;
        }

        // Runs until OnInsn stops it, an RTS at the start level, an unknown instruction or maxSteps
        public void Run(int pc, int maxSteps)
        {
            PC = pc & 0xFFFF;
            Steps = 0; depth = 0; Stop = null;
            while (Stop == null)
            {
                if (++Steps > maxSteps) { Stop = "steps"; break; }
                Hc11Insn i = Fetch(PC);
                if (i == null) { Stop = "no code at " + PC.ToString("X4"); break; }
                if (OnInsn != null && OnInsn(this, i)) { Stop = "stopped"; break; }
                int next = (PC + i.Len) & 0xFFFF;
                string m = i.Mnem;
                int t, ea;
                switch (m)
                {
                    case "LDAA": A = Op8(i); NZ8(A); V = false; break;
                    case "LDAB": B = Op8(i); NZ8(B); V = false; break;
                    case "LDD": D = Op16(i); NZ16(D); V = false; break;
                    case "LDX": X = Op16(i); NZ16(X); V = false; break;
                    case "LDY": Y = Op16(i); NZ16(Y); V = false; break;
                    case "LDS": SP = Op16(i); break;
                    case "STAA": Write(Ea(i), A); NZ8(A); V = false; break;
                    case "STAB": Write(Ea(i), B); NZ8(B); V = false; break;
                    case "STD": Write16(Ea(i), D); NZ16(D); V = false; break;
                    case "STX": Write16(Ea(i), X); break;
                    case "STY": Write16(Ea(i), Y); break;
                    case "STS": Write16(Ea(i), SP); break;
                    case "ADDA": A = Add8(A, Op8(i), 0); break;
                    case "ADDB": B = Add8(B, Op8(i), 0); break;
                    case "ADCA": A = Add8(A, Op8(i), C ? 1 : 0); break;
                    case "ADCB": B = Add8(B, Op8(i), C ? 1 : 0); break;
                    case "SUBA": A = Sub8(A, Op8(i), 0); break;
                    case "SUBB": B = Sub8(B, Op8(i), 0); break;
                    case "SBCA": A = Sub8(A, Op8(i), C ? 1 : 0); break;
                    case "SBCB": B = Sub8(B, Op8(i), C ? 1 : 0); break;
                    case "CMPA": Sub8(A, Op8(i), 0); break;
                    case "CMPB": Sub8(B, Op8(i), 0); break;
                    case "ADDD": D = Add16(D, Op16(i)); break;
                    case "SUBD": D = Sub16(D, Op16(i)); break;
                    case "CPD": Sub16(D, Op16(i)); break;
                    case "CPX": Sub16(X, Op16(i)); break;
                    case "CPY": Sub16(Y, Op16(i)); break;
                    case "ANDA": A &= Op8(i); NZ8(A); V = false; break;
                    case "ANDB": B &= Op8(i); NZ8(B); V = false; break;
                    case "ORAA": A |= Op8(i); NZ8(A); V = false; break;
                    case "ORAB": B |= Op8(i); NZ8(B); V = false; break;
                    case "EORA": A ^= Op8(i); NZ8(A); V = false; break;
                    case "EORB": B ^= Op8(i); NZ8(B); V = false; break;
                    case "BITA": NZ8(A & Op8(i)); V = false; break;
                    case "BITB": NZ8(B & Op8(i)); V = false; break;
                    case "CLRA": A = 0; NZ8(0); C = V = false; break;
                    case "CLRB": B = 0; NZ8(0); C = V = false; break;
                    case "CLR": Write(Ea(i), 0); NZ8(0); C = V = false; break;
                    case "TSTA": NZ8(A); C = V = false; break;
                    case "TSTB": NZ8(B); C = V = false; break;
                    case "TST": NZ8(Read(Ea(i))); C = V = false; break;
                    case "INCA": A = (A + 1) & 0xFF; NZ8(A); break;
                    case "INCB": B = (B + 1) & 0xFF; NZ8(B); break;
                    case "DECA": A = (A - 1) & 0xFF; NZ8(A); break;
                    case "DECB": B = (B - 1) & 0xFF; NZ8(B); break;
                    case "INC": ea = Ea(i); t = (Read(ea) + 1) & 0xFF; Write(ea, t); NZ8(t); break;
                    case "DEC": ea = Ea(i); t = (Read(ea) - 1) & 0xFF; Write(ea, t); NZ8(t); break;
                    case "NEGA": A = Sub8(0, A, 0); break;
                    case "NEGB": B = Sub8(0, B, 0); break;
                    case "NEG": ea = Ea(i); Write(ea, Sub8(0, Read(ea), 0)); break;
                    case "COMA": A = ~A & 0xFF; NZ8(A); C = true; V = false; break;
                    case "COMB": B = ~B & 0xFF; NZ8(B); C = true; V = false; break;
                    case "COM": ea = Ea(i); t = ~Read(ea) & 0xFF; Write(ea, t); NZ8(t); C = true; V = false; break;
                    case "ASLA": C = (A & 0x80) != 0; A = (A << 1) & 0xFF; NZ8(A); break;
                    case "ASLB": C = (B & 0x80) != 0; B = (B << 1) & 0xFF; NZ8(B); break;
                    case "ASL": ea = Ea(i); t = Read(ea); C = (t & 0x80) != 0; t = (t << 1) & 0xFF; Write(ea, t); NZ8(t); break;
                    case "LSRA": C = (A & 1) != 0; A >>= 1; NZ8(A); break;
                    case "LSRB": C = (B & 1) != 0; B >>= 1; NZ8(B); break;
                    case "LSR": ea = Ea(i); t = Read(ea); C = (t & 1) != 0; t >>= 1; Write(ea, t); NZ8(t); break;
                    case "ASRA": C = (A & 1) != 0; A = (A >> 1) | (A & 0x80); NZ8(A); break;
                    case "ASRB": C = (B & 1) != 0; B = (B >> 1) | (B & 0x80); NZ8(B); break;
                    case "ROLA": t = A; A = ((A << 1) | (C ? 1 : 0)) & 0xFF; C = (t & 0x80) != 0; NZ8(A); break;
                    case "ROLB": t = B; B = ((B << 1) | (C ? 1 : 0)) & 0xFF; C = (t & 0x80) != 0; NZ8(B); break;
                    case "RORA": t = A; A = (A >> 1) | (C ? 0x80 : 0); C = (t & 1) != 0; NZ8(A); break;
                    case "RORB": t = B; B = (B >> 1) | (C ? 0x80 : 0); C = (t & 1) != 0; NZ8(B); break;
                    case "ASLD": C = (D & 0x8000) != 0; D = (D << 1) & 0xFFFF; NZ16(D); break;
                    case "LSRD": C = (D & 1) != 0; D = D >> 1; NZ16(D); break;
                    case "MUL": D = A * B; C = (B & 0x80) != 0; break;
                    case "IDIV": if (X == 0) { X = 0xFFFF; C = true; } else { t = D; int q = t / X, r = t % X; X = q; D = r; C = false; } break;
                    case "FDIV": if (X == 0 || X <= D) { X = 0xFFFF; C = true; } else { t = (int)(((long)D << 16) / X); int r = (int)(((long)D << 16) % X); X = t & 0xFFFF; D = r & 0xFFFF; C = false; } break;
                    case "TAB": B = A; NZ8(B); V = false; break;
                    case "TBA": A = B; NZ8(A); V = false; break;
                    case "ABA": A = Add8(A, B, 0); break;
                    case "SBA": A = Sub8(A, B, 0); break;
                    case "CBA": Sub8(A, B, 0); break;
                    case "ABX": X = (X + B) & 0xFFFF; break;
                    case "ABY": Y = (Y + B) & 0xFFFF; break;
                    case "INX": X = (X + 1) & 0xFFFF; Z = X == 0; break;
                    case "DEX": X = (X - 1) & 0xFFFF; Z = X == 0; break;
                    case "INY": Y = (Y + 1) & 0xFFFF; Z = Y == 0; break;
                    case "DEY": Y = (Y - 1) & 0xFFFF; Z = Y == 0; break;
                    case "XGDX": t = D; D = X; X = t; break;
                    case "XGDY": t = D; D = Y; Y = t; break;
                    case "TSX": X = (SP + 1) & 0xFFFF; break;
                    case "TSY": Y = (SP + 1) & 0xFFFF; break;
                    case "TXS": SP = (X - 1) & 0xFFFF; break;
                    case "TYS": SP = (Y - 1) & 0xFFFF; break;
                    case "INS": SP = (SP + 1) & 0xFFFF; break;
                    case "DES": SP = (SP - 1) & 0xFFFF; break;
                    case "PSHA": Push(A); break;
                    case "PSHB": Push(B); break;
                    case "PSHX": Push(X & 0xFF); Push(X >> 8); break;
                    case "PSHY": Push(Y & 0xFF); Push(Y >> 8); break;
                    case "PULA": A = Pull(); break;
                    case "PULB": B = Pull(); break;
                    case "PULX": X = Pull() << 8; X |= Pull(); break;
                    case "PULY": Y = Pull() << 8; Y |= Pull(); break;
                    case "CLC": C = false; break;
                    case "SEC": C = true; break;
                    case "CLV": V = false; break;
                    case "SEV": V = true; break;
                    case "SEI": case "CLI": case "NOP": case "WAI": break;
                    case "TPA": A = (C ? 1 : 0) | (V ? 2 : 0) | (Z ? 4 : 0) | (N ? 8 : 0); break;
                    case "TAP": C = (A & 1) != 0; V = (A & 2) != 0; Z = (A & 4) != 0; N = (A & 8) != 0; break;
                    case "BSET": ea = Ea(i); Write(ea, Read(ea) | Buf[i.Pos + i.OpLen + 1]); break;
                    case "BCLR": ea = Ea(i); Write(ea, Read(ea) & ~Buf[i.Pos + i.OpLen + 1]); break;
                    case "BRSET": ea = Ea(i); if ((~Read(ea) & Buf[i.Pos + i.OpLen + 1]) == 0) next = i.Target; break;
                    case "BRCLR": ea = Ea(i); if ((Read(ea) & Buf[i.Pos + i.OpLen + 1]) == 0) next = i.Target; break;
                    case "JMP": next = Ea(i); break;
                    case "BSR": case "JSR":
                        Push(next & 0xFF); Push(next >> 8); depth++;
                        next = m == "BSR" ? i.Target : Ea(i);
                        break;
                    case "RTS":
                        if (depth == 0) { Stop = "rts"; break; }
                        depth--; next = Pull() << 8; next |= Pull();
                        break;
                    default:
                        if (i.Mode == Hc11Mode.REL) { if (Cond(m)) next = i.Target; break; }
                        Stop = "unknown " + m; break;
                }
                PC = next;
            }
        }
    }

    // One axis of a table, as the code computes it
    public class Hc11Axis
    {
        public int Count;                   // Cells (breakpoints), from the table definition
        public int CodeCount = -1;          // Cells the code reaches: highest cell + 1 (at least; an input that is not clamped may not reach the end), -1 = unknown
        public int RowLength = -1;          // 3D: row length in the header (columns)
        public int Header = -1;             // Header byte subtracted from the input
        public int HeaderOffset = -1;       // Its offset from the table start the code loads
        public List<int> Vars = new List<int>();        // RAM inputs (in segment order)
        public int[] RawVar;                // Per breakpoint: RAM address of the input (-1 = not reached)
        public int[] Raw;                   // Per breakpoint: input value where the cell starts
        public string[] Extra;              // Per breakpoint: other inputs fixed for it, extrapolated...
        public string Note = "";
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            for (int k = 0; k < Count; k++)
            {
                if (k > 0) sb.Append(' ');
                sb.Append(RawVar[k] < 0 ? "?" : "[" + RawVar[k].ToString("X3") + "]" + Raw[k].ToString());
            }
            return sb.ToString();
        }
    }

    public class Hc11AxisResult
    {
        public int TableCpu;                // Address the code loads (header start)
        public int DataCpu;                 // First data byte
        public int LoadPos;                 // File position of the LDX / LDY
        public int LookupCpu;               // CPU address of the first header access (lookup routine)
        public string Routine = "";         // Kind of lookup
        public Hc11Axis Row, Col;           // Row = A input (rows, row stride), Col = B input (inside a row)
        public string Error;
        public List<Hc11AxisTracer.Sweep> Sweeps;
    }

    public static class Hc11AxisTracer
    {
        public static Action<string> Debug;
        public static int MaxRuns = 30000;          // Emulator runs per start point
        public static int MaxMs = 20000;            // Time per table
        private static readonly int[] Coarse = Enumerable.Range(0, 16).Concat(Enumerable.Range(2, 30).Select(x => x * 8)).Concat(new[] { 0x7F, 0x81, 0xFE, 0xFF }).Distinct().ToArray();
        private static readonly HashSet<int> CoarseSet = new HashSet<int>(Coarse);
        private class Run
        {
            public bool Loaded;                 // Passed the table load
            public List<int> AccPos = new List<int>();      // First table accesses: instruction position
            public List<int> AccEa = new List<int>();       // Their effective addresses
            public int A = -1, B = -1;          // Registers at the first access
            public List<int> Reads;             // RAM read before the first access
            public long Hash;
            public long Sig { get { return Hash * 31 + (Loaded ? 1 : 0) * 1000003L + (AccPos.Count > 0 ? AccPos[0] : -1); } }
        }

        public class Sweep
        {
            public Dictionary<int, byte> Ctx;   // Other inputs fixed for this sweep
            public int Var;
            public int[] A = new int[256], B = new int[256], Ea = new int[256], Pos = new int[256];
        }

        // tableCpu: address the code loads; loadPos: file position of the LDX / LDY # instruction;
        // dataCpu: first data byte (XDF address); elemSize: data element size
        public static Hc11AxisResult Trace(byte[] buf, Hc11Space sp, Hc11CodeMap cm, int tableCpu, int loadPos, int dataCpu, int elemSize, int rows, int cols)
        {
            Hc11AxisResult res = new Hc11AxisResult { TableCpu = tableCpu, LoadPos = loadPos, DataCpu = dataCpu };
            // Start points: the load itself and up to 24 instructions before it (the inputs are often loaded
            // before the table address), straight line back through the decoded code
            List<int> starts = new List<int> { loadPos };
            int p = loadPos;
            for (int k = 0; k < 24; k++)
            {
                int prev = -1;
                Hc11Insn pi = null;
                for (int d = 1; d <= 4 && prev < 0; d++)
                {
                    Hc11Insn c;
                    if (cm.Code.TryGetValue(p - d, out c) && c.Len == d) { prev = p - d; pi = c; }
                }
                // Not found by following the code (reached through a jump table...): decode back. A wrong guess
                // only gives a start that does not reach the load
                for (int d = 4; d >= 1 && prev < 0; d--)
                {
                    if (!sp.Contains(p - d)) continue;
                    Hc11Insn c = Hc11Decoder.Decode(buf, p - d, sp.CpuOf(p - d));
                    if (c != null && c.Len == d) { prev = p - d; pi = c; }
                }
                if (prev < 0) break;
                if (pi.Mnem == "RTS" || pi.Mnem == "RTI") break;
                p = prev;
                starts.Add(p);
            }
            starts.Reverse();       // Farthest first

            Hc11Emu emu = new Hc11Emu { Buf = buf, Space = sp, Code = cm.Code };
            int loadCpu = sp.CpuOf(loadPos);
            int tblEnd = Math.Max(tableCpu, dataCpu) + Math.Max(1, rows * cols) * elemSize;   // Exclusive: the next table may start right after
            for (int q = 0; q < 0x2000; q++) emu.Dflt[q] = 0x40;
            // One run: inputs = 0x40, the context values, and var = val (var -1 = none)
            Func<int, Dictionary<int, byte>, int, int, Run> run = (start, ctx, var, val) =>
            {
                Run r = new Run();
                foreach (KeyValuePair<int, byte> kv in ctx) emu.Dflt[kv.Key] = kv.Value;
                if (var >= 0) emu.Dflt[var] = (byte)val;
                emu.Reset();
                emu.OnInsn = (e, i) =>
                {
                    if (e.PC == loadCpu) r.Loaded = true;
                    if (!r.Loaded) return false;
                    if (i.Mode != Hc11Mode.IX && i.Mode != Hc11Mode.IY) return false;
                    int ea = ((i.Mode == Hc11Mode.IX ? e.X : e.Y) + i.Val) & 0xFFFF;
                    if (ea < tableCpu || ea >= tblEnd) return false;
                    if (r.AccPos.Count == 0) { r.A = e.A; r.B = e.B; r.Reads = e.RamReads.ToList(); r.Hash = e.ReadHash; }
                    r.AccPos.Add(i.Pos); r.AccEa.Add(ea);
                    return r.AccPos.Count >= 3;
                };
                emu.Run(sp.CpuOf(start), 300);
                if (r.Reads == null) { r.Reads = emu.RamReads.ToList(); r.Hash = emu.ReadHash; }
                foreach (KeyValuePair<int, byte> kv in ctx) emu.Dflt[kv.Key] = 0x40;
                if (var >= 0) emu.Dflt[var] = 0x40;
                return r;
            };

            System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();
            foreach (int start in starts)
            {
                if (clock.ElapsedMilliseconds > MaxMs) break;
                int runs = 0;       // Budget per start point
                // Explore: sweep every RAM input; a value that changes the path (other inputs read, the table
                // reached or not) opens a new context where that input is fixed and the others are swept
                List<Sweep> sweeps = new List<Sweep>();
                // Contexts to explore, best first: the table was reached (3), the load was passed (2), other (1)
                List<KeyValuePair<int, Dictionary<int, byte>>> queue = new List<KeyValuePair<int, Dictionary<int, byte>>>();
                HashSet<string> seen = new HashSet<string>();
                queue.Add(new KeyValuePair<int, Dictionary<int, byte>>(1, new Dictionary<int, byte>()));
                int ctxCount = 0;
                bool anyReach = false, anyLoaded = false;
                while (queue.Count > 0 && ctxCount < 24 && runs < MaxRuns && clock.ElapsedMilliseconds < MaxMs)
                {
                    if (ctxCount >= 2 && !anyLoaded) break;     // This start does not lead to the load
                    int bi = 0;
                    for (int q = 1; q < queue.Count; q++) if (queue[q].Key > queue[bi].Key) bi = q;
                    Dictionary<int, byte> ctx = queue[bi].Value;
                    queue.RemoveAt(bi);
                    ctxCount++;
                    Run r0 = run(start, ctx, -1, 0);
                    foreach (int var in r0.Reads.Distinct().Where(x => !ctx.ContainsKey(x)).Take(8).ToList())
                    {
                        Sweep s = new Sweep { Ctx = ctx, Var = var };
                        Dictionary<long, KeyValuePair<int, int>> sigs = new Dictionary<long, KeyValuePair<int, int>>();
                        // Coarse first (0..15, every 8th, ends): a full sweep only when the input moves the
                        // registers or the cell address at the table
                        bool full = false;
                        HashSet<long> moved = new HashSet<long>();
                        IEnumerable<int> order = Coarse.Concat(Enumerable.Range(0, 256).Where(x => !CoarseSet.Contains(x)));
                        int done = 0;
                        foreach (int v in order)
                        {
                            if (done++ == Coarse.Length)
                            {
                                if (moved.Count < 3) break;
                                full = true;
                            }
                            Run r = run(start, ctx, var, v);
                            runs++;
                            bool ok = r.Loaded && r.AccPos.Count > 0;
                            if (ok) anyReach = true;
                            if (r.Loaded) anyLoaded = true;
                            s.A[v] = ok ? r.A : -1; s.B[v] = ok ? r.B : -1;
                            s.Ea[v] = ok ? r.AccEa[0] : -1; s.Pos[v] = ok ? r.AccPos[0] : -1;
                            if (ok) moved.Add(((long)r.A << 32) | ((long)r.B << 16) | (uint)r.AccEa[0]);
                            long sig = r.Sig;
                            if (!sigs.ContainsKey(sig)) sigs[sig] = new KeyValuePair<int, int>(v, ok ? 3 : (r.Loaded ? 2 : 1));
                        }
                        if (!full) for (int v = 0; v < 256; v++) if (!CoarseSet.Contains(v)) { s.A[v] = s.B[v] = s.Ea[v] = s.Pos[v] = -1; }
                        if (full || moved.Count > 0) sweeps.Add(s);
                        if (sigs.Count > 1)
                            foreach (KeyValuePair<long, KeyValuePair<int, int>> kv in sigs)
                            {
                                Dictionary<int, byte> c = new Dictionary<int, byte>(ctx);
                                c[var] = (byte)kv.Value.Key;
                                string key = kv.Key.ToString() + "|" + string.Join(",", c.Keys.OrderBy(x => x));
                                if (seen.Add(key)) queue.Add(new KeyValuePair<int, Dictionary<int, byte>>(kv.Value.Value, c));
                            }
                    }
                }
                if (Debug != null) Debug("start " + sp.CpuOf(start).ToString("X4") + ": contexts " + ctxCount + ", sweeps " + sweeps.Count + ", reached " + anyReach);
                if (!anyReach) continue;
                res.Sweeps = sweeps;
                // The lookup: most common first access
                List<int> allPos = sweeps.SelectMany(s => s.Pos.Where(x => x >= 0)).ToList();
                if (allPos.Count == 0) continue;
                int firstPos = allPos.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;
                Hc11Insn first = cm.Code.ContainsKey(firstPos) ? cm.Code[firstPos] : Hc11Decoder.Decode(buf, firstPos, sp.CpuOf(firstPos));
                res.LookupCpu = sp.CpuOf(firstPos);
                Hc11Insn second = null;
                {
                    Hc11Insn c;
                    int q = first.Pos + first.Len;
                    for (int k = 0; k < 3 && cm.Code.TryGetValue(q, out c); k++) { if (c.Mnem == "SUBB" && c.Mode == first.Mode) { second = c; break; } q += c.Len; }
                }
                List<Sweep> atLookup = sweeps.Select(s => Only(s, firstPos)).ToList();
                if (first.Mnem == "SUBA" && second != null)
                {
                    res.Routine = "3D, header " + first.Val + "/" + second.Val + "/2 (row input - h0, column input - h1, row length; 16 counts per cell)";
                    res.Row = HeaderAxis(atLookup, true, emu.Read(tableCpu + first.Val), first.Val, rows);
                    res.Col = HeaderAxis(atLookup, false, emu.Read(tableCpu + second.Val), second.Val, cols);
                    res.Col.RowLength = emu.Read(tableCpu + 2);
                }
                else
                {
                    // Other lookups: the cell is the address the lookup reads (X / Y = table + cell index)
                    res.Routine = "index from address (" + first.Mnem + " " + first.Mode + " " + first.Val + ")";
                    res.Row = IndexAxis(atLookup, dataCpu, elemSize, rows > 1 ? rows : cols);
                }
                return res;
            }
            res.Error = "no run from the code before the load reaches a table access";
            return res;
        }

        // Where the code loads a table: LDX # / LDY # of the table (or of a header 1-4 bytes before it), or of a
        // 16 bit pointer list holding that address (LDX #list ... LDX n,X). Item1 = file position of the load
        // instruction, Item2 = the address the table access starts from (header start)
        public static List<Tuple<int, int>> FindLoads(byte[] buf, Hc11Space sp, Hc11CodeMap cm, int tableCpu)
        {
            List<Tuple<int, int>> res = new List<Tuple<int, int>>();
            Func<int, List<int>> loadsOf = v =>
            {
                List<int> l = new List<int>();
                List<Hc11Ref> rl;
                if (cm.Refs.TryGetValue(v, out rl))
                    foreach (Hc11Ref r in rl)
                        if (r.OperandPos == r.InsPos + r.Back && buf[r.InsPos + r.Back - 1] == 0xCE) l.Add(r.InsPos);
                return l;
            };
            for (int h = 0; h <= 4; h++)
                foreach (int p in loadsOf(tableCpu - h)) res.Add(Tuple.Create(p, tableCpu - h));
            if (res.Count > 0) return res;
            // Pointer lists: the table address stored as data, the list start (up to 128 bytes before) loaded
            for (int h = 0; h <= 4 && res.Count == 0; h++)
            {
                int v = tableCpu - h;
                byte hi = (byte)(v >> 8), lo = (byte)v;
                for (int q = sp.FileStart; q + 1 < sp.FileStart + sp.Size; q++)
                {
                    if (buf[q] != hi || buf[q + 1] != lo || cm.CodeBytes.Contains(q)) continue;
                    int cpuQ = sp.CpuOf(q);
                    for (int off = 0; off <= 128 && cpuQ - off >= 0x2000; off++)
                        foreach (int p in loadsOf(cpuQ - off))
                            if (!res.Exists(x => x.Item1 == p)) res.Add(Tuple.Create(p, v));
                }
            }
            return res;
        }

        private static Sweep Only(Sweep s, int pos)
        {
            Sweep o = new Sweep { Ctx = s.Ctx, Var = s.Var };
            for (int v = 0; v < 256; v++)
            {
                bool ok = s.Pos[v] == pos;
                o.A[v] = ok ? s.A[v] : -1; o.B[v] = ok ? s.B[v] : -1; o.Ea[v] = ok ? s.Ea[v] : -1; o.Pos[v] = ok ? pos : -1;
            }
            return o;
        }

        private static string CtxText(Dictionary<int, byte> ctx)
        {
            return ctx.Count == 0 ? "" : " (" + string.Join(", ", ctx.Select(kv => "[" + kv.Key.ToString("X3") + "]=" + kv.Value.ToString())) + ")";
        }

        // 3D lookup: breakpoint k where (input register - header) reaches 16 k
        private static Hc11Axis HeaderAxis(List<Sweep> sweeps, bool regA, int header, int hOff, int count)
        {
            Hc11Axis ax = new Hc11Axis { Count = count, Header = header, HeaderOffset = hOff };
            ax.RawVar = Enumerable.Repeat(-1, count).ToArray();
            ax.Raw = new int[count];
            ax.Extra = new string[count];
            for (int pass = 0; pass < 2; pass++)
            foreach (Sweep s in sweeps)
            {
                int[] a = regA ? s.A : s.B;
                if (a.Where(x => x >= 0).Distinct().Count() < 8) continue;      // This input does not move it
                if (!ax.Vars.Contains(s.Var)) ax.Vars.Add(s.Var);
                foreach (int x in a) if (x >= header) ax.CodeCount = Math.Max(ax.CodeCount, ((x - header) >> 4) + 1);
                double lastV = -1, step = 0;
                for (int k = 0; k < count; k++)
                {
                    int want = header + 16 * k;
                    int found = -1;
                    for (int v = 0; v < 255 && want <= 255; v++)
                        if (a[v] >= 0 && a[v + 1] >= 0 && a[v] <= want && a[v + 1] > want && a[v + 1] - a[v] <= 32) { found = v; break; }
                    if (found >= 0)
                    {
                        if (lastV >= 0) step = found - lastV;
                        lastV = found;
                        if (ax.RawVar[k] < 0 && pass == 0) { ax.RawVar[k] = s.Var; ax.Raw[k] = found; ax.Extra[k] = CtxText(s.Ctx); }
                    }
                    else if (pass == 1 && lastV >= 0 && step > 0 && ax.RawVar[k] < 0 && k > 0 && ax.RawVar[k - 1] == s.Var)
                    {
                        // Past the byte range or where the code switches to another input / table: the last cell
                        // is only the end point of the interpolation
                        lastV += step;
                        ax.RawVar[k] = s.Var; ax.Raw[k] = (int)lastV; ax.Extra[k] = want > 255 ? " (past 255, extrapolated)" : " (end of this input's range, extrapolated)";
                    }
                }
            }
            return ax;
        }

        // Other lookups: cell index = (address read - data start) / element size; breakpoint k where it reaches k
        private static Hc11Axis IndexAxis(List<Sweep> sweeps, int dataCpu, int elemSize, int count)
        {
            Hc11Axis ax = new Hc11Axis { Count = count };
            ax.RawVar = Enumerable.Repeat(-1, count).ToArray();
            ax.Raw = new int[count];
            ax.Extra = new string[count];
            foreach (Sweep s in sweeps)
            {
                int[] idx = s.Ea.Select(e => e < 0 ? -1 : (e - dataCpu) / Math.Max(1, elemSize)).ToArray();
                if (idx.Where(x => x >= 0).Distinct().Count() < 3) continue;
                if (!ax.Vars.Contains(s.Var)) ax.Vars.Add(s.Var);
                foreach (int x in idx) if (x >= 0) ax.CodeCount = Math.Max(ax.CodeCount, x + 1);
                for (int v = 1; v < 256; v++)
                {
                    if (idx[v] < 0 || idx[v - 1] < 0 || idx[v] <= idx[v - 1] || idx[v] - idx[v - 1] > 2) continue;
                    int k = idx[v];
                    if (k >= 0 && k < count && ax.RawVar[k] < 0) { ax.RawVar[k] = s.Var; ax.Raw[k] = v; ax.Extra[k] = CtxText(s.Ctx); }
                }
            }
            // Cells past the input range: same step as the two before (the last cell is only the end point)
            for (int k = 2; k < count; k++)
                if (ax.RawVar[k] < 0 && ax.RawVar[k - 1] >= 0 && ax.RawVar[k - 1] == ax.RawVar[k - 2])
                {
                    ax.RawVar[k] = ax.RawVar[k - 1]; ax.Raw[k] = 2 * ax.Raw[k - 1] - ax.Raw[k - 2]; ax.Extra[k] = " (past the input range, extrapolated)";
                }
            // Cell 0: one step below cell 1 (the input is clamped there)
            if (count > 2 && ax.RawVar[0] < 0 && ax.RawVar[1] >= 0 && ax.RawVar[2] == ax.RawVar[1])
            {
                ax.RawVar[0] = ax.RawVar[1]; ax.Raw[0] = 2 * ax.Raw[1] - ax.Raw[2]; ax.Extra[0] = " (below the clamp, extrapolated)";
            }
            return ax;
        }
    }

    // Scaling of one RAM input: real = Scale * raw + Offset (learned from table axis labels, or typed by the user)
    public class Hc11RamInput
    {
        public int Space;           // File start of the 64 kB space (T side 0, E side 10000 in an LT1 stacked bin)
        public string Address;      // RAM address, hex
        public double Scale = 1;
        public double Offset;
        public bool Signed;         // Raw value -128..127
        public string Units = "";
        public string Name = "";
        public int Tables;          // Tables the scaling was learned from (1000 = from a datastream definition)
        public string Source = "";  // Where the name / scaling comes from (datastream message and word, link)
        [XmlIgnore] public int Addr { get { return Convert.ToInt32(Address, 16); } }
    }

    // ALDL datastream definition (.DS text files: "ALDL MODE 1 MESSAGE n DATA LIST", word lines and conversions)
    public class AldlDsItem
    {
        public int Msg, Word;
        public string Name = "", Desc = "";
        public List<string> Conv = new List<string>();
        public SortedDictionary<int, string> Bits = new SortedDictionary<int, string>();   // Bit lines of a flag word
    }

    public static class AldlDs
    {
        // Message sections start at a "... DATA LIST ..." heading (message number from "MESSAGE n" in it or in the
        // lines just after, else counted), or at the old "WORD  BIT  DESCRIPTION" heading. Word lines: number at most
        // 6 spaces in, then NAME and description (two spaces between) or only a description. Bit lines are deeper
        public static Dictionary<int, Dictionary<int, AldlDsItem>> Parse(string file)
        {
            return ParseLines(File.ReadAllLines(file, Encoding.GetEncoding(1252)));
        }

        // Control characters (BEL, form feed...) in the old DOS files are not allowed in XML: spaces instead
        public static string CleanText(string s)
        {
            if (string.IsNullOrEmpty(s)) return s ?? "";
            return System.Text.RegularExpressions.Regex.Replace(s, @"[\x00-\x1F\x7F]", " ");
        }

        public static Dictionary<int, Dictionary<int, AldlDsItem>> ParseLines(string[] lines)
        {
            Dictionary<int, Dictionary<int, AldlDsItem>> msgs = new Dictionary<int, Dictionary<int, AldlDsItem>>();
            int cur = -1, sections = 0, lastWord = 0;
            AldlDsItem last = null;
            for (int li = 0; li < lines.Length; li++)
            {
                string line = CleanText(lines[li]).TrimEnd();
                string up = line.ToUpper();
                bool head = (up.Contains("DATA LIST") && !up.Contains("TRANSMIT")) || System.Text.RegularExpressions.Regex.IsMatch(up, @"^\s*(\.\.HEAD\d+L\s+)?WORD\s+BIT\s+(DESCRIPTION|LOCATION)");
                if (head)
                {
                    System.Text.RegularExpressions.Match mm = System.Text.RegularExpressions.Regex.Match(up, @"MESSAGE\s*(?:NUMBER\s*=\s*\$)?(\d+)");
                    int n = mm.Success ? int.Parse(mm.Groups[1].Value) : -1;
                    // Unnumbered page heading: continues the current message (a following numbered heading decides)
                    if (n < 0) { if (cur >= 0) continue; n = 0; }
                    // A heading repeated on the next page continues the same message
                    if (!msgs.ContainsKey(n) || n != cur) { if (!msgs.ContainsKey(n)) msgs[n] = new Dictionary<int, AldlDsItem>(); }
                    cur = n; sections = Math.Max(sections, n + 1); last = null; lastWord = 0;
                    continue;
                }
                if (cur < 0) continue;
                System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(line, @"^(\s{0,6})(\d{1,3})\s{2,}(\S.*)$");
                if (m.Success)
                {
                    int w = int.Parse(m.Groups[2].Value);
                    string rest = m.Groups[3].Value.Trim();
                    // A word number restarts low while words were running: new (unnumbered) message
                    if (w < lastWord - 3 && w <= 2 && msgs[cur].Count > 4) { cur = sections; sections++; msgs[cur] = new Dictionary<int, AldlDsItem>(); }
                    lastWord = w;
                    string name = "", desc = rest;
                    System.Text.RegularExpressions.Match nm = System.Text.RegularExpressions.Regex.Match(rest, @"^([A-Z0-9_+#./-]{2,12})\s{2,}(.*)$");
                    if (nm.Success && !rest.StartsWith("NOT USED")) { name = nm.Groups[1].Value; desc = nm.Groups[2].Value.Trim(); }
                    if (rest.StartsWith("NOT USED") || desc == "NOT USED") { name = ""; desc = "NOT USED"; }
                    last = new AldlDsItem { Msg = cur, Word = w, Name = name, Desc = desc };
                    if (name.Length == 0 && desc != "NOT USED") last.Name = desc.Length > 24 ? desc.Substring(0, 24).Trim() : desc;
                    msgs[cur][w] = last;
                    continue;
                }
                System.Text.RegularExpressions.Match bm = System.Text.RegularExpressions.Regex.Match(line, @"^\s{7,16}([0-7])\s{2,}(\S.*)$");
                if (last != null && bm.Success) { int b = int.Parse(bm.Groups[1].Value); if (!last.Bits.ContainsKey(b)) last.Bits[b] = bm.Groups[2].Value.Trim(); continue; }
                if (last != null && line.Contains("=") && line.StartsWith("        "))
                    last.Conv.Add(line.Trim());
            }
            foreach (int k in msgs.Keys.ToList()) if (msgs[k].Count == 0) msgs.Remove(k);
            return msgs;
        }

        // Linear conversion from the formulas: "N = RPM / 25", "DEG C = .75N - 40", "% TPS = N/2.55", "VOLTS = 5N/255",
        // "(kpa = (N + 28.06)/2.71)", "MPH = N/2", "GEAR = N + 1". Units preferred over volts / counts
        public static bool Linear(AldlDsItem it, out double scale, out double offset, out string units)
        {
            scale = 1; offset = 0; units = "";
            int bestRank = -1;
            foreach (string c0 in it.Conv)
            {
                string c = c0.Trim('(', ')', ' ').Replace(" ", "");
                int eq = c.IndexOf('=');
                if (eq < 1) continue;
                string l = c.Substring(0, eq), r = c.Substring(eq + 1);
                double s, o;
                string u;
                if (l == "N") { if (!Expr(r, out s, out o, out u)) continue; if (s == 0) continue; double s2 = 1 / s, o2 = -o / s; s = s2; o = o2; }     // N = f(unit)
                else { if (!Expr(r.Replace("N", "x"), out s, out o, out u, "x")) continue; u = l; }
                if (u == null || u.Length == 0) continue;
                int rank = u.ToUpper().Contains("VOLT") || u.ToUpper() == "N" || u.ToUpper().Contains("COUNT") ? 1 : (u.ToUpper().Contains("DEGF") ? 2 : 3);
                if (rank > bestRank) { bestRank = rank; scale = s; offset = o; units = u.Replace("DEGC", "\u00B0C").Replace("DEGF", "\u00B0F"); }
            }
            return bestRank >= 0;
        }

        // a*V + b with V the variable: forms "25", "RPM/25", "V/2.55", ".75V-40", "5V/255", "(V+28.06)/2.71", "V+1", "%*10.24"
        private static bool Expr(string e, out double a, out double b, out string unit, string v = null)
        {
            a = 1; b = 0; unit = null;
            System.Globalization.CultureInfo inv = System.Globalization.CultureInfo.InvariantCulture;
            System.Text.RegularExpressions.Match m;
            if (v == null)
            {
                // unit expression, unit = letters: "RPM/25", "%*10.24", "RPM*1"
                m = System.Text.RegularExpressions.Regex.Match(e, @"^([A-Za-z%]+)([*/])([0-9.]+)$");
                if (!m.Success) return false;
                unit = m.Groups[1].Value;
                double k = double.Parse(m.Groups[3].Value, inv);
                a = m.Groups[2].Value == "*" ? k : 1 / k;      // N = a * unit
                return true;
            }
            // (mx+c)/k + d  or  mx/k + d  or  mx + d
            m = System.Text.RegularExpressions.Regex.Match(e, @"^\(([0-9.]*)x([+-][0-9.]+)\)(?:([*/])([0-9.]+))?([+-][0-9.]+)?$");
            bool paren = m.Success;
            if (!paren) m = System.Text.RegularExpressions.Regex.Match(e, @"^([0-9.]*)x()(?:([*/])([0-9.]+))?([+-][0-9.]+)?$");
            if (!m.Success) return false;
            double mul = m.Groups[1].Value.Length > 0 ? double.Parse(m.Groups[1].Value, inv) : 1;
            double add1 = m.Groups[2].Value.Length > 0 ? double.Parse(m.Groups[2].Value, inv) : 0;
            double k2 = m.Groups[4].Value.Length > 0 ? double.Parse(m.Groups[4].Value, inv) : 1;
            if (m.Groups[3].Value == "/") k2 = 1 / k2;
            double add2 = m.Groups[5].Value.Length > 0 ? double.Parse(m.Groups[5].Value, inv) : 0;
            a = mul * k2; b = add1 * k2 + add2; unit = "";
            return true;
        }
    }

    // Names and scalings of RAM bytes from the ALDL datastream: the message lists in the bin (descriptor pointer
    // table: header xx xx F4 F4 80 n, n - 1 RAM addresses, FFFF = the next word is the MSB address of a 16 bit value) give the
    // RAM address of every datastream word. Values made by the other CPU of a stacked bin (LT1: E side) come over the
    // serial link: the received bytes are copied to RAM, the other side builds its send buffer from its RAM and from a
    // table of RAM addresses sent in rotating groups. Those are followed back to the other side's RAM
    public static class Hc11Aldl
    {
        public class Link
        {
            public int Space;           // File start of the space the RAM belongs to
            public int Ram;
            public int Bytes = 1;
            public AldlDsItem Item;
            public string Path = "";
        }

        private static int W(byte[] b, int p) { return b[p] << 8 | b[p + 1]; }

        public static List<Link> Find(byte[] buf, Dictionary<int, Dictionary<int, AldlDsItem>> ds, List<string> log)
        {
            List<Link> res = new List<Link>();
            List<Hc11Space> spaces = Hc11CodeMap.DetectSpaces(buf);
            if (spaces == null || spaces.Count == 0) { log.Add("Not a 68HC11 bin"); return res; }
            Hc11Space aldlSp = null;
            List<int> descs = null;
            // Descriptor pointer table: consecutive words pointing to headers xx xx F4 F4 80 n
            foreach (Hc11Space sp in spaces)
            {
                for (int p = sp.FileStart; p + 16 < sp.FileStart + sp.Size && descs == null; p++)
                {
                    List<int> l = new List<int>();
                    for (int k = 0; k < 16; k++)
                    {
                        int q = p + 2 * k;
                        if (q + 1 >= sp.FileStart + sp.Size) break;
                        int f = sp.FileOf(W(buf, q));
                        if (f < 0 || f + 10 >= buf.Length || buf[f + 2] != 0xF4 || buf[f + 3] != 0xF4 || buf[f + 4] != 0x80) break;
                        l.Add(f);
                    }
                    if (l.Count >= 3) { descs = l; aldlSp = sp; log.Add("ALDL message lists: pointer table at " + sp.CpuOf(p).ToString("X4") + " (space " + sp.FileStart.ToString("X") + "), " + l.Count + " messages"); }
                }
                if (descs != null) break;
            }
            if (descs == null) { log.Add("ALDL message lists not found (headers xx xx F4 F4 80 n)"); return res; }
            // RAM address of every word
            Dictionary<int, Link> byRam = new Dictionary<int, Link>();
            for (int msg = 0; msg < descs.Count; msg++)
            {
                int f = descs[msg];
                int n = buf[f + 5] - 1;
                Dictionary<int, AldlDsItem> items;
                ds.TryGetValue(msg, out items);
                if (items != null && items.Count > 0 && items.Keys.Max() > n + 2)
                    log.Add("Message " + msg + ": " + n + " words in the bin, the datastream has " + items.Keys.Max());
                for (int i = 0; i < n; i++)
                {
                    int a = W(buf, f + 10 + 2 * i);
                    AldlDsItem it = null;
                    if (items != null) items.TryGetValue(i + 1, out it);
                    if (it == null || it.Name.Length == 0) { if (a == 0xFFFF) i++; continue; }
                    int bytes = 1;
                    if (a == 0xFFFF && i + 1 < n) { a = W(buf, f + 10 + 2 * (i + 1)); bytes = 2; AldlDsItem lsb; if (items.TryGetValue(i + 2, out lsb) && lsb.Conv.Count > 0) { it = new AldlDsItem { Msg = it.Msg, Word = it.Word, Name = it.Name, Desc = it.Desc, Conv = lsb.Conv }; } i++; }
                    if (a >= 0x2000 || byRam.ContainsKey(a)) continue;
                    Link lk = new Link { Space = aldlSp.FileStart, Ram = a, Bytes = bytes, Item = it, Path = "msg " + msg + " word " + it.Word };
                    byRam[a] = lk;
                    res.Add(lk);
                }
            }
            log.Add(res.Count + " RAM addresses named from the datastream (space " + aldlSp.FileStart.ToString("X") + ")");
            Hc11Space other = spaces.FirstOrDefault(s => s != aldlSp);
            if (other != null)
            {
                try { LinkOther(buf, aldlSp, other, byRam, res, log); }
                catch (Exception ex) { log.Add("Link to the other side: " + ex.Message); }
            }
            return res;
        }

        // LD src / ST dst pairs (byte or word, direct or extended): dst -> sources
        private static Dictionary<int, List<int>> Moves(byte[] buf, Hc11Space sp)
        {
            Dictionary<int, List<int>> m = new Dictionary<int, List<int>>();
            int end = sp.FileStart + sp.Size - 6;
            for (int p = sp.FileStart + Math.Max(0, 0x2000 - sp.CpuBase); p < end; p++)
            {
                int o = buf[p];
                char r; int len; bool ext;
                if (!LdOp(o, out r, out len, out ext)) continue;
                int src = ext ? W(buf, p + 1) : buf[p + 1];
                int q = p + len;
                if (buf[q] == 0x01) q++;            // NOP between the two reads of a timer register
                char r2; int len2; bool ext2;
                if (!StOp(buf[q], out r2, out len2, out ext2) || r2 != r) continue;
                int dst = ext2 ? W(buf, q + 1) : buf[q + 1];
                if (dst >= 0x2000) continue;
                List<int> l;
                if (!m.TryGetValue(dst, out l)) { l = new List<int>(); m[dst] = l; }
                if (!l.Contains(src)) l.Add(src);
                if (r == 'D')
                {
                    if (!m.TryGetValue(dst + 1, out l)) { l = new List<int>(); m[dst + 1] = l; }
                    if (!l.Contains(src + 1)) l.Add(src + 1);
                }
            }
            return m;
        }
        private static bool LdOp(int o, out char r, out int len, out bool ext)
        {
            r = ' '; len = 3; ext = true;
            switch (o)
            {
                case 0xB6: r = 'A'; return true;
                case 0xF6: r = 'B'; return true;
                case 0xFC: r = 'D'; return true;
                case 0x96: r = 'A'; len = 2; ext = false; return true;
                case 0xD6: r = 'B'; len = 2; ext = false; return true;
                case 0xDC: r = 'D'; len = 2; ext = false; return true;
            }
            return false;
        }
        private static bool StOp(int o, out char r, out int len, out bool ext)
        {
            r = ' '; len = 3; ext = true;
            switch (o)
            {
                case 0xB7: r = 'A'; return true;
                case 0xF7: r = 'B'; return true;
                case 0xFD: r = 'D'; return true;
                case 0x97: r = 'A'; len = 2; ext = false; return true;
                case 0xD7: r = 'B'; len = 2; ext = false; return true;
                case 0xDD: r = 'D'; len = 2; ext = false; return true;
            }
            return false;
        }

        private static void LinkOther(byte[] buf, Hc11Space me, Hc11Space other, Dictionary<int, Link> byRam, List<Link> res, List<string> log)
        {
            // Receive buffer: LDX #rx shortly before LDAA SPDR (B6 10 2A) and STAA n,X (A7 n)
            int rx = -1;
            for (int p = me.FileStart + Math.Max(0, 0x2000 - me.CpuBase); p < me.FileStart + me.Size - 40 && rx < 0; p++)
            {
                if (buf[p] != 0xCE) continue;
                int v = W(buf, p + 1);
                if (v < 0x40 || v >= 0x2000 || (v >= 0x1000 && v < 0x1100)) continue;      // RAM, not the register block
                for (int q = p + 3; q < p + 30; q++)
                    if (buf[q] == 0xB6 && buf[q + 1] == 0x10 && buf[q + 2] == 0x2A && buf[q + 3] == 0xA7) { rx = v; break; }
            }
            if (rx < 0) { log.Add("Serial link: receive buffer not found (LDX #buffer ... LDAA $102A / STAA n,X)"); return; }
            Dictionary<int, List<int>> mMe = Moves(buf, me), mOther = Moves(buf, other);
            // Rotating groups on this side: LDAA #size; LDAB rx+k; MUL; LDX #area; ABX; then LDD/LDAA rx+j ; STD/STAA n,X
            int grpArea = -1, grpSize = 0, grpIdx = -1;
            Dictionary<int, int> grpFrom = new Dictionary<int, int>();       // offset in group -> rx byte
            for (int p = me.FileStart + Math.Max(0, 0x2000 - me.CpuBase); p < me.FileStart + me.Size - 40 && grpArea < 0; p++)
            {
                if (buf[p] != 0x86 || buf[p + 2] != 0xF6 || buf[p + 5] != 0x3D || buf[p + 6] != 0xCE || buf[p + 9] != 0x3A) continue;
                int idx = W(buf, p + 3);
                if (idx < rx || idx >= rx + 64) continue;
                grpSize = buf[p + 1]; grpArea = W(buf, p + 7); grpIdx = idx;
                for (int q = p + 10; q < p + 60; )
                {
                    char r; int len; bool ext;
                    if (!LdOp(buf[q], out r, out len, out ext) || !ext) break;
                    int src = W(buf, q + 1);
                    int o2 = buf[q + len];
                    if ((o2 == 0xED || o2 == 0xA7) && src >= rx && src < rx + 64)
                    {
                        int off = buf[q + len + 1];
                        grpFrom[off] = src;
                        if (r == 'D') grpFrom[off + 1] = src + 1;
                        q += len + 2;
                    }
                    else break;
                }
            }
            // Other side: groups from a table of RAM addresses (LDY #table; ABY; LDX k,Y; LDAA 0,X; STAA dir)
            int tbl = -1, stride = 0;
            Dictionary<int, int> grpTo = new Dictionary<int, int>();         // group offset -> send buffer byte (dir)
            int otherIdx = -1;
            for (int p = other.FileStart + Math.Max(0, 0x2000 - other.CpuBase); p < other.FileStart + other.Size - 40 && tbl < 0; p++)
            {
                if (buf[p] != 0x18 || buf[p + 1] != 0xCE || buf[p + 4] != 0x18 || buf[p + 5] != 0x3A) continue;
                if (buf[p - 3] != 0x86 || buf[p - 1] != 0x3D) continue;       // LDAA #stride; MUL before
                int t0 = W(buf, p + 2);
                int q = p + 6, j = 0;
                Dictionary<int, int> to = new Dictionary<int, int>();
                while (buf[q] == 0xCD && buf[q + 1] == 0xEE && buf[q + 3] == 0xA6 && buf[q + 4] == 0x00 && buf[q + 5] == 0x97)
                {
                    to[buf[q + 2] / 2] = buf[q + 6];
                    q += 7; j++;
                }
                if (j < 2) continue;
                tbl = t0; stride = buf[p - 2]; grpTo = to;
                // Index sent with the group: STAA dir right after TAB (96 xx 16 97 yy) a little before
                for (int b0 = p - 20; b0 < p; b0++)
                    if (buf[b0] == 0x96 && buf[b0 + 2] == 0x16 && buf[b0 + 3] == 0x97) otherIdx = buf[b0 + 4];
            }
            // Send buffer offset: the group index byte / the group bytes line up in both buffers
            int txBase = int.MinValue;
            if (otherIdx >= 0 && grpIdx >= 0) txBase = otherIdx - (grpIdx - rx);
            else if (grpTo.Count > 0 && grpFrom.Count > 0) txBase = grpTo[grpTo.Keys.Min()] - (grpFrom[grpFrom.Keys.Min()] - rx);
            log.Add("Serial link: receive buffer " + rx.ToString("X4") + (grpArea >= 0 ? ", groups of " + grpSize + " to " + grpArea.ToString("X4") : "") +
                (tbl >= 0 ? "; other side: group table " + tbl.ToString("X4") + " (" + stride / 2 + " addresses per group)" : "") +
                (txBase != int.MinValue ? ", its send buffer starts at " + txBase.ToString("X2") : ", send buffer not lined up"));
            int linked = 0;
            foreach (Link lk in res.ToList())
            {
                if (lk.Space != me.FileStart) continue;
                for (int bt = 0; bt < lk.Bytes; bt++)
                {
                    int ram = lk.Ram + bt;
                    int otherRam = -1; string path = null;
                    List<int> srcs;
                    if (mMe.TryGetValue(ram, out srcs))
                        foreach (int s in srcs)
                            if (s >= rx && s < rx + 64 && txBase != int.MinValue)
                            {
                                int dir = txBase + (s - rx);
                                List<int> os;
                                if (mOther.TryGetValue(dir, out os) && os.Count == 1) { otherRam = os[0]; path = "received at " + s.ToString("X4") + ", sent from " + dir.ToString("X2"); }
                            }
                    if (otherRam < 0 && grpArea >= 0 && ram >= grpArea && ram < grpArea + grpSize * 16 && tbl >= 0)
                    {
                        int g = (ram - grpArea) / grpSize, j = (ram - grpArea) % grpSize;
                        int fi = other.FileOf(tbl + g * stride + 2 * j);
                        if (fi >= 0 && fi + 1 < buf.Length && grpFrom.ContainsKey(j)) { otherRam = W(buf, fi); path = "group " + g + " byte " + j + " (table " + tbl.ToString("X4") + ")"; }
                    }
                    if (otherRam < 0 || otherRam >= 0x2000) continue;
                    if (res.Exists(x => x.Space == other.FileStart && x.Ram == otherRam)) continue;
                    res.Add(new Link { Space = other.FileStart, Ram = otherRam, Bytes = 1, Item = lk.Item, Path = lk.Path + (lk.Bytes > 1 ? (bt == 0 ? " MSB" : " LSB") : "") + ", " + me.FileStart.ToString("X") + ":" + ram.ToString("X4") + " " + path });
                    linked++;
                }
            }
            log.Add(linked + " RAM addresses of the other side (space " + other.FileStart.ToString("X") + ") linked through the serial link");
        }

        // Names, units and scalings into the RAM input list (datastream wins over learned scalings)
        public static int Merge(List<Link> links, List<Hc11RamInput> scaling)
        {
            int n = 0;
            foreach (Link lk in links)
            {
                double s, o; string u;
                bool lin = AldlDs.Linear(lk.Item, out s, out o, out u);
                bool lsbPart = lk.Path.EndsWith(" LSB") || lk.Path.Contains(" LSB,");
                for (int bt = 0; bt < (lk.Path.Contains(" MSB") || lsbPart ? 1 : lk.Bytes); bt++)
                {
                    int ram = lk.Ram + bt;
                    string adr = ram.ToString("X4");
                    Hc11RamInput r = scaling.FirstOrDefault(x => x.Space == lk.Space && x.Addr == ram);
                    if (r == null) { r = new Hc11RamInput { Space = lk.Space, Address = adr }; scaling.Add(r); }
                    r.Name = lk.Item.Name + (lk.Bytes > 1 || lk.Path.Contains("SB") ? (bt == 0 && !lsbPart ? " (MSB)" : " (LSB)") : "") + " - " +
                        System.Text.RegularExpressions.Regex.Replace(lk.Item.Desc.Replace("(MSB)", "").Replace("(LSB)", ""), @"\s+(MSB|LSB)$", "").Trim();
                    r.Source = "ALDL " + lk.Path;
                    if (lin)
                    {
                        // A 16 bit value read as its MSB byte: 256 counts per MSB step
                        double k = (lk.Bytes > 1 || lk.Path.Contains(" MSB")) && bt == 0 && !lsbPart ? 256 : 1;
                        r.Scale = Math.Round(s * k, 6); r.Offset = Math.Round(o, 4); r.Units = u; r.Tables = 1000;
                    }
                    n++;
                }
            }
            return n;
        }
    }

    // UniversalPatcher side: trace a list of tables, learn RAM input scalings from existing axis labels, make labels
    public static class Hc11AxisTool
    {
        public class Item
        {
            public TableData Td;
            public Hc11AxisResult Res;
            public int Space;
            public bool ViaList;
            public string RowLabels, ColLabels;     // New labels (null = none)
            public string Note = "";
        }

        public static string ScalingFile(PcmFile pcm)
        {
            string name = !string.IsNullOrEmpty(pcm.OS) ? pcm.OS : pcm.configFile;
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            return Path.Combine(System.Windows.Forms.Application.StartupPath, "XML", "Hc11RamInputs", name + ".xml");
        }

        public static List<Hc11RamInput> LoadScaling(string file)
        {
            try
            {
                if (!File.Exists(file)) return new List<Hc11RamInput>();
                using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                    return (List<Hc11RamInput>)new XmlSerializer(typeof(List<Hc11RamInput>)).Deserialize(fs);
            }
            catch { return new List<Hc11RamInput>(); }
        }

        public static void SaveScaling(string file, List<Hc11RamInput> l)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            using (FileStream fs = new FileStream(file, FileMode.Create))
                new XmlSerializer(typeof(List<Hc11RamInput>)).Serialize(fs, l.OrderBy(x => x.Space).ThenBy(x => x.Addr).ToList());
        }

        // Traces the tables (several at a time). progress(done, total)
        public static List<Item> Trace(byte[] buf, List<TableData> tds, Action<int, int> progress, Func<bool> cancel, out string error)
        {
            error = null;
            List<Item> items = new List<Item>();
            List<Hc11Space> spaces = Hc11CodeMap.DetectSpaces(buf);
            if (spaces == null || spaces.Count == 0) { error = "Not a 68HC11 bin (no reset / interrupt vectors found)"; return items; }
            List<Hc11CodeMap> maps = spaces.Select(s => Hc11CodeMap.Build(buf, s, null)).ToList();
            foreach (TableData td in tds) if (td.Rows * td.Columns > 1) items.Add(new Item { Td = td });
            int done = 0;
            Parallel.ForEach(items, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1) }, (it, state) =>
            {
                if (cancel != null && cancel()) { state.Stop(); return; }
                try { TraceOne(buf, maps, it); }
                catch (Exception ex) { it.Note = "error: " + ex.Message; }
                int d = Interlocked.Increment(ref done);
                if (progress != null) progress(d, items.Count);
            });
            return items;
        }

        private static void TraceOne(byte[] buf, List<Hc11CodeMap> maps, Item it)
        {
            TableData td = it.Td;
            int addr = (int)td.StartAddress();
            Hc11CodeMap cm = maps.FirstOrDefault(m => m.Space.Contains(addr));
            if (cm == null) { it.Note = "address outside the code spaces"; return; }
            Hc11Space sp = cm.Space;
            it.Space = sp.FileStart;
            int cpu = sp.CpuOf(addr);
            Hc11AxisResult best = null;
            foreach (Tuple<int, int> ld in Hc11AxisTracer.FindLoads(buf, sp, cm, cpu).Take(3))
            {
                Hc11AxisResult r = Hc11AxisTracer.Trace(buf, sp, cm, ld.Item2, ld.Item1, cpu, Math.Max(1, td.ElementSize()), td.Rows, td.Columns);
                int score = r.Error != null ? -1 : Found(r.Row) + Found(r.Col);
                int bestScore = best == null ? -2 : (best.Error != null ? -1 : Found(best.Row) + Found(best.Col));
                if (score > bestScore)
                {
                    best = r;
                    it.ViaList = !(buf[ld.Item1 + 1] == (ld.Item2 >> 8) && buf[ld.Item1 + 2] == (ld.Item2 & 0xFF)) &&
                                 !(buf[ld.Item1 + 2] == (ld.Item2 >> 8) && buf[ld.Item1 + 3] == (ld.Item2 & 0xFF));
                }
                if (best.Error == null && Complete(best)) break;
            }
            it.Res = best;
            if (best == null) it.Note = "no LDX # of the table or of a pointer list holding it";
            else if (best.Error != null) it.Note = best.Error;
        }

        private static int Found(Hc11Axis a) { return a == null ? 0 : a.RawVar.Count(x => x >= 0); }
        private static bool Complete(Hc11AxisResult r) { return r.Row != null && r.Row.RawVar.All(x => x >= 0) && (r.Col == null || r.Col.RawVar.All(x => x >= 0)); }

        // Which axis of the table each traced axis is: 3D row input = rows, column input = columns; other lookups
        // = along the rows when there is more than one row
        public static void AxesOf(Item it, out Hc11Axis rows, out Hc11Axis cols)
        {
            rows = cols = null;
            if (it.Res == null || it.Res.Error != null) return;
            if (it.Res.Col != null) { rows = it.Res.Row; cols = it.Res.Col; }
            else if (it.Td.Rows > 1) rows = it.Res.Row;
            else cols = it.Res.Row;
        }

        private static double[] Numbers(string hdr, int count)
        {
            if (string.IsNullOrWhiteSpace(hdr)) return null;
            string h = hdr.Trim();
            if (h.ToLower().StartsWith("table:") || h.ToLower().StartsWith("guid:")) return null;
            string[] p = h.Split(',');
            if (p.Length < count) return null;
            double[] r = new double[count];
            for (int i = 0; i < count; i++)
                if (!double.TryParse(p[i].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out r[i])) return null;
            if (r.Distinct().Count() < 2) return null;
            return r;
        }

        private static int[] RawSigned(Hc11Axis a, int var, out bool signed)
        {
            int[] raw = a.Raw.ToArray();
            List<int> seq = Enumerable.Range(0, a.Count).Where(k => a.RawVar[k] == var).Select(k => raw[k]).ToList();
            signed = false;
            for (int i = 0; i + 1 < seq.Count; i++)
                if (seq[i + 1] < seq[i]) signed = true;
            if (signed)
                for (int k = 0; k < a.Count; k++) if (a.RawVar[k] == var && raw[k] > 127) raw[k] -= 256;
            return raw;
        }

        // Fits real = Scale * raw + Offset for every RAM input from the tables' current axis labels and merges the
        // result into the list (more tables wins). Returns the number of inputs learned or changed
        public static int Learn(List<Item> items, List<Hc11RamInput> scaling)
        {
            Dictionary<string, List<Tuple<double, double, bool>>> fits = new Dictionary<string, List<Tuple<double, double, bool>>>();
            foreach (Item it in items)
            {
                Hc11Axis ra, ca;
                AxesOf(it, out ra, out ca);
                foreach (Tuple<Hc11Axis, string> ax in new[] { Tuple.Create(ra, it.Td.RowHeaders), Tuple.Create(ca, it.Td.ColumnHeaders) })
                {
                    if (ax.Item1 == null) continue;
                    double[] lab = Numbers(ax.Item2, ax.Item1.Count);
                    if (lab == null) continue;
                    foreach (int var in ax.Item1.Vars)
                    {
                        bool signed;
                        int[] raw = RawSigned(ax.Item1, var, out signed);
                        List<int> ks = Enumerable.Range(0, ax.Item1.Count).Where(k => ax.Item1.RawVar[k] == var && (ax.Item1.Extra[k] == null || !ax.Item1.Extra[k].Contains("extrapolated"))).ToList();
                        if (ks.Count < 2) continue;
                        double mx = ks.Average(k => (double)raw[k]), my = ks.Average(k => lab[k]);
                        double sxx = ks.Sum(k => (raw[k] - mx) * (raw[k] - mx));
                        if (sxx == 0) continue;
                        double a = ks.Sum(k => (raw[k] - mx) * (lab[k] - my)) / sxx, b = my - a * mx;
                        // Every label on the line (within a quarter step)
                        double step = Enumerable.Range(0, lab.Length - 1).Select(k => Math.Abs(lab[k + 1] - lab[k])).Where(x => x > 0).DefaultIfEmpty(1).Min();
                        if (ks.Any(k => Math.Abs(a * raw[k] + b - lab[k]) > step / 4)) continue;
                        string key = it.Space.ToString("X") + ":" + var.ToString("X");
                        if (!fits.ContainsKey(key)) fits[key] = new List<Tuple<double, double, bool>>();
                        fits[key].Add(Tuple.Create(Math.Round(a, 5), Math.Round(b, 3), signed));
                    }
                }
            }
            int changed = 0;
            foreach (KeyValuePair<string, List<Tuple<double, double, bool>>> kv in fits)
            {
                var g = kv.Value.GroupBy(x => x).OrderByDescending(x => x.Count()).First();
                int space = Convert.ToInt32(kv.Key.Split(':')[0], 16);
                string adr = kv.Key.Split(':')[1].PadLeft(4, '0');
                Hc11RamInput old = scaling.FirstOrDefault(x => x.Space == space && x.Addr == Convert.ToInt32(adr, 16));
                if (old != null && old.Tables > g.Count()) continue;      // Keep a scaling seen in more tables (or typed: Tables = 999)
                if (old == null) { old = new Hc11RamInput { Space = space, Address = adr }; scaling.Add(old); }
                if (old.Scale != g.Key.Item1 || old.Offset != g.Key.Item2) changed++;
                old.Scale = g.Key.Item1; old.Offset = g.Key.Item2; old.Signed = g.Key.Item3; old.Tables = g.Count();
            }
            return changed;
        }

        // Labels from the scalings: every breakpoint needs a scaled input
        public static void MakeLabels(List<Item> items, List<Hc11RamInput> scaling)
        {
            foreach (Item it in items)
            {
                Hc11Axis ra, ca;
                AxesOf(it, out ra, out ca);
                it.RowLabels = Labels(ra, it.Space, scaling);
                it.ColLabels = Labels(ca, it.Space, scaling);
            }
        }

        private static string Labels(Hc11Axis a, int space, List<Hc11RamInput> scaling)
        {
            if (a == null || a.RawVar.Any(x => x < 0)) return null;
            string[] l = new string[a.Count];
            Dictionary<int, int[]> rawOf = new Dictionary<int, int[]>();
            for (int k = 0; k < a.Count; k++)
            {
                Hc11RamInput s = scaling.FirstOrDefault(x => x.Space == space && x.Addr == a.RawVar[k]);
                if (s == null) return null;
                int raw = a.Raw[k];
                if (s.Signed && raw > 127 && raw < 256) raw -= 256;
                double v = s.Scale * raw + s.Offset;
                l[k] = Math.Round(v, 3).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            return string.Join(",", l);
        }

        // Text report: one line per axis
        public static string Report(List<Item> items, string scalingFile, List<Hc11RamInput> scaling)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("68HC11 table axes traced from the code");
            sb.AppendLine("Raw: [RAM address]value where each cell starts (e = extrapolated end point). RAM input scalings: " + scalingFile);
            sb.AppendLine();
            foreach (Hc11RamInput s in scaling.OrderBy(x => x.Space).ThenBy(x => x.Addr))
                sb.AppendLine("  space " + s.Space.ToString("X") + " [" + s.Address + "] = " + s.Scale.ToString(System.Globalization.CultureInfo.InvariantCulture) + " * raw + " + s.Offset.ToString(System.Globalization.CultureInfo.InvariantCulture) + (s.Signed ? " (signed)" : "") + " " + s.Units + " " + s.Name +
                    (s.Tables >= 1000 ? "  (" + s.Source + ")" : s.Tables > 0 ? "  (" + s.Tables + " tables)" : ""));
            sb.AppendLine();
            foreach (Item it in items.OrderBy(x => x.Td.StartAddress()))
            {
                sb.AppendLine(it.Td.StartAddress().ToString("X") + " " + it.Td.TableName + "  " + it.Td.Rows + " x " + it.Td.Columns);
                if (it.Res == null || it.Res.Error != null) { sb.AppendLine("   not traced: " + it.Note); continue; }
                sb.AppendLine("   lookup at " + it.Res.LookupCpu.ToString("X4") + ": " + (it.ViaList ? "through a pointer list, " : "") + it.Res.Routine);
                Hc11Axis ra, ca;
                AxesOf(it, out ra, out ca);
                foreach (Tuple<string, Hc11Axis, string, string> ax in new[] { Tuple.Create("rows", ra, it.Td.RowHeaders, it.RowLabels), Tuple.Create("columns", ca, it.Td.ColumnHeaders, it.ColLabels) })
                {
                    if (ax.Item2 == null) continue;
                    string raw = string.Join(" ", Enumerable.Range(0, ax.Item2.Count).Select(k => ax.Item2.RawVar[k] < 0 ? "?" : "[" + ax.Item2.RawVar[k].ToString("X3") + "]" + ax.Item2.Raw[k] + (ax.Item2.Extra[k] != null && ax.Item2.Extra[k].Contains("extrapolated") ? "e" : "")));
                    sb.AppendLine("   " + ax.Item1 + ": " + raw + (ax.Item2.CodeCount > 0 ? "   (code reaches " + ax.Item2.CodeCount + " cells" + (ax.Item2.RowLength > 0 ? ", header row length " + ax.Item2.RowLength : "") + ")" : ""));
                    foreach (int v in ax.Item2.Vars)
                    {
                        Hc11RamInput ri = scaling.FirstOrDefault(x => x.Space == it.Space && x.Addr == v);
                        if (ri != null && !string.IsNullOrEmpty(ri.Name)) sb.AppendLine("      [" + v.ToString("X3") + "] " + ri.Name + (ri.Units.Length > 0 ? " (" + ri.Units + ")" : ""));
                    }
                    if (!string.IsNullOrEmpty(ax.Item3)) sb.AppendLine("      now : " + ax.Item3);
                    if (ax.Item4 != null) sb.AppendLine("      code: " + ax.Item4 + (ax.Item3 != null && Same(ax.Item3, ax.Item4) ? "   (same)" : ""));
                }
            }
            return sb.ToString();
        }

        public static bool Same(string a, string b)
        {
            string[] x = (a ?? "").Split(','), y = (b ?? "").Split(',');
            if (x.Length != y.Length) return false;
            for (int i = 0; i < x.Length; i++)
            {
                double p, q;
                if (!double.TryParse(x[i].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out p) ||
                    !double.TryParse(y[i].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out q)) return false;
                if (Math.Abs(p - q) > Math.Max(0.01, Math.Abs(p) * 0.002)) return false;
            }
            return true;
        }
    }
}
