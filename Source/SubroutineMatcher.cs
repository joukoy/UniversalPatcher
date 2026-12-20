using System;
using System.Collections.Generic;
using System.Linq;

// Subroutine matching for 68k / CPU32 bins (tableseek generator, last effort for hard tables).
//
// The code of two bins (template and a test bin of another OS) is split into subroutines: call targets (jsr / bsr)
// are the starts, a subroutine ends at rts / rte / rtd / jmp / bra when no branch inside it jumps further.
// Every instruction becomes a token: its bytes with registers, addresses and branch targets masked out
// (M68kDecoder.ContextMasks), so the same source code compiled into another OS gives the same tokens.
//
// Subroutines are matched:
//   1. identical token sequence, unique in both bins
//   2. the k-th call of a matched pair <-> the k-th call of its partner (propagation, repeated)
//   3. similar sequence (3-token shingles, Jaccard >= 0.7, clear winner)
// Matched pairs are aligned instruction by instruction (identical or LCS), and every address operand pair votes:
// template address -> test bin address. A mapping is kept when at least 80 % of its votes agree.
// The result tells where a variable / table the template code uses is in the test bin, without any table list
// for that bin.

namespace UniversalPatcher
{
    public class M68kFunction
    {
        public int Start, End;
        public List<Insn> Insns = new List<Insn>();
        public ulong[] Tok;
        public ulong Hash;
        public List<int> CallIdx = new List<int>();    // Instruction index of each call (jsr / bsr)
        public List<int> CallTarget = new List<int>(); // Its target
        public HashSet<ulong> Shingles;
        public M68kFunction Match;
    }

    public class M68kCodeMap
    {
        public byte[] Buf;
        public List<M68kFunction> Funcs = new List<M68kFunction>();
        public Dictionary<int, M68kFunction> ByStart = new Dictionary<int, M68kFunction>();

        // skipLo..skipHi: calibration area, not decoded
        public static M68kCodeMap Build(byte[] buf, long skipLo, long skipHi)
        {
            M68kCodeMap m = new M68kCodeMap();
            m.Buf = buf;
            Dictionary<int, int> refs = new Dictionary<int, int>();
            for (int p = 0; p + 6 <= buf.Length; p += 2)
            {
                if (p >= skipLo && p < skipHi) { p = (int)skipHi - 2; continue; }
                int op = buf[p] << 8 | buf[p + 1];
                bool call = (op & 0xFF00) == 0x6100 || (op & 0xFFC0) == 0x4E80;     // bsr / jsr
                if (!call) continue;
                Insn ins = M68kDecoder.Decode(buf, p);
                if (ins == null) continue;
                int t = CallTarget(buf, ins);
                if (t < 0 || t >= buf.Length - 2 || (t & 1) != 0 || (t >= skipLo && t < skipHi)) continue;
                int c;
                refs.TryGetValue(t, out c);
                refs[t] = c + 1;
            }
            HashSet<int> starts = new HashSet<int>(refs.Keys);
            foreach (int s in refs.Keys.OrderBy(x => x))
            {
                M68kFunction f = Decode(buf, s, starts);
                if (f == null || f.Insns.Count < 3) continue;
                m.Funcs.Add(f);
                m.ByStart[s] = f;
            }
            return m;
        }

        // Target of jsr abs.l / jsr d16(PC) / bsr, -1 = other
        public static int CallTarget(byte[] buf, Insn ins)
        {
            int op = buf[ins.Pos] << 8 | buf[ins.Pos + 1];
            if (ins.Mnem == "bsr" || ins.Mnem == "bra" || ins.Mnem == "bcc" || ins.Mnem == "dbcc")
                return BranchTarget(buf, ins);
            if (ins.Mnem == "jsr" || ins.Mnem == "jmp")
            {
                int mode = (op >> 3) & 7, reg = op & 7;
                if (mode == 7 && reg == 1 && ins.Length >= 6)
                    return (int)(uint)(buf[ins.Pos + 2] << 24 | buf[ins.Pos + 3] << 16 | buf[ins.Pos + 4] << 8 | buf[ins.Pos + 5]);
                if (mode == 7 && reg == 2 && ins.Length >= 4)
                    return ins.Pos + 2 + (short)(buf[ins.Pos + 2] << 8 | buf[ins.Pos + 3]);
            }
            return -1;
        }

        public static int BranchTarget(byte[] buf, Insn ins)
        {
            foreach (InsnOperand o in ins.Operands)
            {
                if (o.Kind != OperandKind.Branch) continue;
                if (ins.Mnem == "dbcc") return ins.Pos + 2 + (short)(buf[o.Pos] << 8 | buf[o.Pos + 1]);
                if (o.Size == 1) return ins.Pos + 2 + (sbyte)buf[o.Pos];
                if (o.Size == 2) return ins.Pos + 2 + (short)(buf[o.Pos] << 8 | buf[o.Pos + 1]);
                if (o.Size == 4) return ins.Pos + 2 + (int)(buf[o.Pos] << 24 | buf[o.Pos + 1] << 16 | buf[o.Pos + 2] << 8 | buf[o.Pos + 3]);
            }
            return -1;
        }

        private static M68kFunction Decode(byte[] buf, int start, HashSet<int> starts)
        {
            M68kFunction f = new M68kFunction();
            f.Start = start;
            int p = start, maxTarget = start;
            while (p + 2 <= buf.Length && f.Insns.Count < 3000)
            {
                if (p != start && starts.Contains(p)) break;          // Next subroutine
                Insn ins = M68kDecoder.Decode(buf, p);
                if (ins == null || ins.Length <= 0 || ins.Mnem == "illegal") break;
                f.Insns.Add(ins);
                p += ins.Length;
                string mn = ins.Mnem;
                if (mn == "bcc" || mn == "bra" || mn == "dbcc")
                {
                    int t = BranchTarget(buf, ins);
                    if (t > maxTarget && t - start < 0x4000) maxTarget = t;
                }
                if (mn == "bsr" || mn == "jsr")
                {
                    int t = CallTarget(buf, ins);
                    if (t >= 0) { f.CallIdx.Add(f.Insns.Count - 1); f.CallTarget.Add(t); }
                }
                bool endIns = mn == "rts" || mn == "rte" || mn == "rtd" || mn == "rtr" || mn == "jmp" || mn == "bra";
                if (endIns && p > maxTarget) break;
            }
            if (f.Insns.Count == 0) return null;
            f.End = p;
            f.Tok = new ulong[f.Insns.Count];
            ulong h = 14695981039346656037UL;
            for (int i = 0; i < f.Insns.Count; i++)
            {
                f.Tok[i] = Token(buf, f.Insns[i]);
                h = (h ^ f.Tok[i]) * 1099511628211UL;
            }
            f.Hash = h ^ (ulong)f.Insns.Count;
            f.Shingles = new HashSet<ulong>();
            for (int i = 0; i + 2 < f.Tok.Length; i++)
                f.Shingles.Add((f.Tok[i] * 31 + f.Tok[i + 1]) * 31 + f.Tok[i + 2]);
            return f;
        }

        // Instruction bytes with registers, addresses and branch targets masked
        public static ulong Token(byte[] buf, Insn ins)
        {
            int[] masks = new int[ins.Length];
            for (int i = 0; i < masks.Length; i++) masks[i] = 0xFF;
            M68kDecoder.ContextMasks(buf, new List<Insn> { ins }, ins.Pos, masks, -1);
            // d16(An) / d16(PC) displacements too: struct layout / code distance changes between OS versions
            foreach (InsnOperand o in ins.Operands)
                if (o.Kind == OperandKind.Disp16)
                    for (int k = 0; k < o.Size; k++) if (o.Pos - ins.Pos + k < masks.Length) masks[o.Pos - ins.Pos + k] = 0;
            ulong h = 1469598103934665603UL ^ (ulong)ins.Length;
            for (int i = 0; i < ins.Length && ins.Pos + i < buf.Length; i++)
                h = (h ^ (ulong)(buf[ins.Pos + i] & masks[i])) * 1099511628211UL;
            return h;
        }
    }

    public static class SubroutineMatcher
    {
        public class Result
        {
            public Dictionary<uint, uint> AddrMap = new Dictionary<uint, uint>();   // Template address -> test bin address
            public int TemplateFuncs, TestFuncs, Matched, Exact, Mapped;
        }

        // Addresses as used in the table lists: $FFxxxxxx (RAM / registers) as 24 bit
        public static uint Norm(uint v)
        {
            return (v & 0xFF000000) == 0xFF000000 ? v & 0xFFFFFF : v;
        }

        public static Result Match(M68kCodeMap a, M68kCodeMap b)
        {
            Result res = new Result();
            res.TemplateFuncs = a.Funcs.Count;
            res.TestFuncs = b.Funcs.Count;
            foreach (M68kFunction f in a.Funcs) f.Match = null;
            foreach (M68kFunction f in b.Funcs) f.Match = null;

            // 1. Identical and unique in both
            Dictionary<ulong, List<M68kFunction>> ha = Group(a.Funcs), hb = Group(b.Funcs);
            Queue<M68kFunction> q = new Queue<M68kFunction>();
            foreach (KeyValuePair<ulong, List<M68kFunction>> kv in ha)
            {
                List<M68kFunction> lb;
                if (kv.Value.Count != 1 || !hb.TryGetValue(kv.Key, out lb) || lb.Count != 1) continue;
                if (kv.Value[0].Insns.Count < 4) continue;
                Pair(kv.Value[0], lb[0], q);
                res.Exact++;
            }
            Propagate(a, b, q);

            // 3. Similar ones, then propagate again
            Dictionary<ulong, List<M68kFunction>> inv = new Dictionary<ulong, List<M68kFunction>>();
            foreach (M68kFunction g in b.Funcs)
            {
                if (g.Match != null || g.Insns.Count < 6) continue;
                foreach (ulong s in g.Shingles)
                {
                    List<M68kFunction> l;
                    if (!inv.TryGetValue(s, out l)) inv[s] = l = new List<M68kFunction>();
                    if (l.Count < 50) l.Add(g);
                }
            }
            foreach (M68kFunction f in a.Funcs)
            {
                if (f.Match != null || f.Insns.Count < 6) continue;
                Dictionary<M68kFunction, int> common = new Dictionary<M68kFunction, int>();
                foreach (ulong s in f.Shingles)
                {
                    List<M68kFunction> l;
                    if (!inv.TryGetValue(s, out l)) continue;
                    foreach (M68kFunction g in l)
                    {
                        if (g.Match != null) continue;
                        int c;
                        common.TryGetValue(g, out c);
                        common[g] = c + 1;
                    }
                }
                double best = 0, second = 0;
                M68kFunction bestG = null;
                foreach (KeyValuePair<M68kFunction, int> kv in common)
                {
                    double j = (double)kv.Value / (f.Shingles.Count + kv.Key.Shingles.Count - kv.Value);
                    if (j > best) { second = best; best = j; bestG = kv.Key; }
                    else if (j > second) second = j;
                }
                if (bestG != null && best >= 0.7 && best - second >= 0.15) Pair(f, bestG, q);
            }
            Propagate(a, b, q);

            // Address votes from aligned instructions
            Dictionary<uint, Dictionary<uint, int>> votes = new Dictionary<uint, Dictionary<uint, int>>();
            foreach (M68kFunction f in a.Funcs)
            {
                if (f.Match == null) continue;
                res.Matched++;
                foreach (KeyValuePair<int, int> pr in Align(f, f.Match))
                    Vote(a.Buf, f.Insns[pr.Key], b.Buf, f.Match.Insns[pr.Value], votes);
            }
            foreach (KeyValuePair<uint, Dictionary<uint, int>> kv in votes)
            {
                int total = 0, top = 0;
                uint topV = 0;
                foreach (KeyValuePair<uint, int> v in kv.Value)
                {
                    total += v.Value;
                    if (v.Value > top) { top = v.Value; topV = v.Key; }
                }
                if (top * 5 >= total * 4) res.AddrMap[kv.Key] = topV;
            }
            res.Mapped = res.AddrMap.Count;
            return res;
        }

        private static Dictionary<ulong, List<M68kFunction>> Group(List<M68kFunction> fs)
        {
            Dictionary<ulong, List<M68kFunction>> d = new Dictionary<ulong, List<M68kFunction>>();
            foreach (M68kFunction f in fs)
            {
                List<M68kFunction> l;
                if (!d.TryGetValue(f.Hash, out l)) d[f.Hash] = l = new List<M68kFunction>();
                l.Add(f);
            }
            return d;
        }

        private static void Pair(M68kFunction f, M68kFunction g, Queue<M68kFunction> q)
        {
            if (f.Match != null || g.Match != null) return;
            f.Match = g;
            g.Match = f;
            q.Enqueue(f);
        }

        // 2. Calls at aligned instructions of a matched pair call matching subroutines
        private static void Propagate(M68kCodeMap a, M68kCodeMap b, Queue<M68kFunction> q)
        {
            while (q.Count > 0)
            {
                M68kFunction f = q.Dequeue();
                M68kFunction g = f.Match;
                Dictionary<int, int> map = new Dictionary<int, int>();
                foreach (KeyValuePair<int, int> pr in Align(f, g)) map[pr.Key] = pr.Value;
                for (int k = 0; k < f.CallIdx.Count; k++)
                {
                    int gi;
                    if (!map.TryGetValue(f.CallIdx[k], out gi)) continue;
                    int gk = g.CallIdx.IndexOf(gi);
                    if (gk < 0) continue;
                    M68kFunction fc, gc;
                    if (!a.ByStart.TryGetValue(f.CallTarget[k], out fc) || !b.ByStart.TryGetValue(g.CallTarget[gk], out gc)) continue;
                    if (fc.Match != null || gc.Match != null) continue;
                    if (fc.Hash != gc.Hash && Jaccard(fc, gc) < 0.5) continue;      // Too different to trust
                    Pair(fc, gc, q);
                }
            }
        }

        private static double Jaccard(M68kFunction f, M68kFunction g)
        {
            if (f.Shingles.Count == 0 || g.Shingles.Count == 0) return f.Tok.Length == g.Tok.Length ? 1 : 0;
            int c = f.Shingles.Count(s => g.Shingles.Contains(s));
            return (double)c / (f.Shingles.Count + g.Shingles.Count - c);
        }

        // Instruction index pairs with the same token (identical sequences: 1:1, otherwise longest common subsequence)
        public static List<KeyValuePair<int, int>> Align(M68kFunction f, M68kFunction g)
        {
            List<KeyValuePair<int, int>> r = new List<KeyValuePair<int, int>>();
            int n = f.Tok.Length, m = g.Tok.Length;
            if (f.Hash == g.Hash && n == m)
            {
                for (int i = 0; i < n; i++) r.Add(new KeyValuePair<int, int>(i, i));
                return r;
            }
            if ((long)n * m > 4000000) return r;
            ushort[,] L = new ushort[n + 1, m + 1];
            for (int i = n - 1; i >= 0; i--)
                for (int j = m - 1; j >= 0; j--)
                    L[i, j] = f.Tok[i] == g.Tok[j] ? (ushort)(L[i + 1, j + 1] + 1) : Math.Max(L[i + 1, j], L[i, j + 1]);
            int x = 0, y = 0;
            while (x < n && y < m)
            {
                if (f.Tok[x] == g.Tok[y]) { r.Add(new KeyValuePair<int, int>(x, y)); x++; y++; }
                else if (L[x + 1, y] >= L[x, y + 1]) x++;
                else y++;
            }
            return r;
        }

        private static void Vote(byte[] ba, Insn ia, byte[] bb, Insn ib, Dictionary<uint, Dictionary<uint, int>> votes)
        {
            if (ia.Operands.Count != ib.Operands.Count) return;
            for (int k = 0; k < ia.Operands.Count; k++)
            {
                InsnOperand oa = ia.Operands[k], ob = ib.Operands[k];
                if (oa.Kind != ob.Kind || oa.Size != ob.Size) continue;
                uint va, vb;
                if (oa.Kind == OperandKind.AbsWord && oa.Size == 2)
                {
                    va = Norm((uint)(short)(ba[oa.Pos] << 8 | ba[oa.Pos + 1]));
                    vb = Norm((uint)(short)(bb[ob.Pos] << 8 | bb[ob.Pos + 1]));
                }
                else if (oa.Size == 4 && (oa.Kind == OperandKind.AbsLong || oa.Kind == OperandKind.ImmLong || oa.Kind == OperandKind.BaseDisp32))
                {
                    va = Norm((uint)(ba[oa.Pos] << 24 | ba[oa.Pos + 1] << 16 | ba[oa.Pos + 2] << 8 | ba[oa.Pos + 3]));
                    vb = Norm((uint)(bb[ob.Pos] << 24 | bb[ob.Pos + 1] << 16 | bb[ob.Pos + 2] << 8 | bb[ob.Pos + 3]));
                    if (oa.Kind == OperandKind.ImmLong && va < 0x10000) continue;     // Constant, not an address
                }
                else continue;
                Dictionary<uint, int> d;
                if (!votes.TryGetValue(va, out d)) votes[va] = d = new Dictionary<uint, int>();
                int c;
                d.TryGetValue(vb, out c);
                d[vb] = c + 1;
            }
        }
    }
}
