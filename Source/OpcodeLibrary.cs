using System;
using System.Collections.Generic;

// Opcode library: partial disassemblers per CPU, used by the tableseek generator to find out how the code uses an
// address (actual table lookup by an instruction vs. a value stored in data / pointer tables) and which bytes around it
// change between revisions (branch targets, other variables).
//
// Only instruction lengths and operand positions are decoded, no full disassembly text.
//
// Motorola 68000 / CPU32 (68332, GM P01/P59/P12...): all 68000 instructions, CPU32 additions (link.l, extb, mul.l/div.l,
// chk2/cmp2, tbl, lpstop, bgnd, movec, moves, rtd) and the 68020 full format index extension word.

namespace UniversalPatcher
{
    public enum OperandKind
    {
        AbsLong,        // 32 bit absolute address: move.w $12345678,d0
        AbsWord,        // 16 bit absolute address, sign extended: move.w $8000,d0 = $FFFF8000
        ImmLong,        // 32 bit immediate: movea.l #$12345678,a0 / move.l #$12345678,d0
        ImmWord,        // 16 / 8 bit immediate
        BaseDisp32,     // 32 bit base displacement of full format index: lea ($12345678,a0,d0.l),a1
        Disp16,         // d16(An) / d16(PC)
        Branch          // Branch / jsr target or displacement
    }

    public class InsnOperand
    {
        public int Pos;             // Position of the operand bytes in the buffer
        public int Size;            // Bytes
        public OperandKind Kind;
    }

    public class Insn
    {
        public int Pos;
        public int Length;
        public string Mnem;         // Instruction group: move, movea, lea, pea, cmp, cmpa, tst, jsr, bcc...
        public List<InsnOperand> Operands = new List<InsnOperand>();

        // Operand that holds an address (32 bit): absolute, immediate to an address register / data, or index base
        public InsnOperand AddressOperandAt(int pos)
        {
            foreach (InsnOperand o in Operands)
                if (o.Pos == pos && o.Size == 4 && (o.Kind == OperandKind.AbsLong || o.Kind == OperandKind.ImmLong || o.Kind == OperandKind.BaseDisp32))
                    return o;
            return null;
        }
    }

    public static class M68kDecoder
    {
        private static int R16(byte[] b, int p)
        {
            return b[p] << 8 | b[p + 1];
        }

        // Decodes one instruction at pos. Returns null if the bytes are not a valid instruction.
        public static Insn Decode(byte[] buf, int pos)
        {
            if (pos < 0 || (pos & 1) != 0 || pos + 2 > buf.Length) return null;
            Insn ins = new Insn();
            ins.Pos = pos;
            int op = R16(buf, pos);
            int len = 2;
            int line = op >> 12;
            int mode = (op >> 3) & 7;
            int reg = op & 7;
            int size = (op >> 6) & 3;
            bool ok = true;

            switch (line)
            {
                case 0x0:
                    if ((op & 0x0138) == 0x0108)
                    {
                        ins.Mnem = "movep"; len = 4; ins.Operands.Add(Op(pos + 2, 2, OperandKind.Disp16));
                    }
                    else if ((op & 0x0100) != 0)
                    {
                        ins.Mnem = "btst"; ok = EA(buf, pos, mode, reg, 0, ref len, ins);  //Dynamic bit op
                    }
                    else if ((op & 0xFF00) == 0x0800)
                    {
                        ins.Mnem = "btst"; len = 4; ok = EA(buf, pos, mode, reg, 0, ref len, ins);
                    }
                    else if (op == 0x003C || op == 0x007C || op == 0x023C || op == 0x027C || op == 0x0A3C || op == 0x0A7C)
                    {
                        ins.Mnem = "logic_ccr"; len = 4;
                    }
                    else if ((op & 0xF9C0) == 0x00C0)
                    {
                        ins.Mnem = "chk2"; len = 4; ok = mode >= 2 && EA(buf, pos, mode, reg, 0, ref len, ins);
                    }
                    else if ((op & 0xFF00) == 0x0E00)
                    {
                        ins.Mnem = "moves"; len = 4; ok = size < 3 && EA(buf, pos, mode, reg, size, ref len, ins);
                    }
                    else
                    {
                        int sub = (op >> 9) & 7;
                        if (size == 3 || sub == 4 || sub == 7) { ok = false; break; }
                        string[] names = { "ori", "andi", "subi", "addi", "", "eori", "cmpi", "" };
                        ins.Mnem = names[sub];
                        ins.Operands.Add(size == 2 ? Op(pos + 2, 4, OperandKind.ImmLong) : Op(pos + 2, 2, OperandKind.ImmWord));
                        len += size == 2 ? 4 : 2;
                        ok = EA(buf, pos, mode, reg, size, ref len, ins);
                    }
                    break;

                case 0x1:
                case 0x2:
                case 0x3:
                    {
                        int sz = line == 1 ? 0 : (line == 3 ? 1 : 2);
                        int dmode = (op >> 6) & 7;
                        int dreg = (op >> 9) & 7;
                        if (dmode == 1 && sz == 0) { ok = false; break; }
                        if (dmode == 7 && dreg > 1) { ok = false; break; }
                        ins.Mnem = dmode == 1 ? "movea" : "move";
                        ok = EA(buf, pos, mode, reg, sz, ref len, ins) && EA(buf, pos, dmode, dreg, sz, ref len, ins);
                    }
                    break;

                case 0x4:
                    ok = Line4(buf, pos, op, mode, reg, size, ref len, ins);
                    break;

                case 0x5:
                    if (size == 3)
                    {
                        if (mode == 1) { ins.Mnem = "dbcc"; len = 4; ins.Operands.Add(Op(pos + 2, 2, OperandKind.Branch)); }
                        else if (mode == 7 && reg >= 2 && reg <= 4) { ins.Mnem = "trapcc"; len = reg == 2 ? 4 : (reg == 3 ? 6 : 2); }
                        else { ins.Mnem = "scc"; ok = EA(buf, pos, mode, reg, 0, ref len, ins); }
                    }
                    else
                    {
                        ins.Mnem = (op & 0x0100) != 0 ? "subq" : "addq";
                        ok = EA(buf, pos, mode, reg, size, ref len, ins);
                    }
                    break;

                case 0x6:
                    {
                        int d8 = op & 0xFF;
                        int cc = (op >> 8) & 0xF;
                        ins.Mnem = cc == 0 ? "bra" : (cc == 1 ? "bsr" : "bcc");
                        if (d8 == 0) { len = 4; ins.Operands.Add(Op(pos + 2, 2, OperandKind.Branch)); }
                        else if (d8 == 0xFF) { len = 6; ins.Operands.Add(Op(pos + 2, 4, OperandKind.Branch)); }
                        else ins.Operands.Add(Op(pos + 1, 1, OperandKind.Branch));
                    }
                    break;

                case 0x7:
                    if ((op & 0x0100) != 0) { ok = false; break; }
                    ins.Mnem = "moveq";
                    break;

                case 0x8:
                    if ((op & 0x01C0) == 0x00C0 || (op & 0x01C0) == 0x01C0) { ins.Mnem = "div"; ok = EA(buf, pos, mode, reg, 1, ref len, ins); }
                    else if ((op & 0x01F0) == 0x0100) ins.Mnem = "sbcd";
                    else { ins.Mnem = "or"; ok = EA(buf, pos, mode, reg, size, ref len, ins); }
                    break;

                case 0x9:
                case 0xD:
                    {
                        string b = line == 9 ? "sub" : "add";
                        int opm = (op >> 6) & 7;
                        if (opm == 3 || opm == 7) { ins.Mnem = b + "a"; ok = EA(buf, pos, mode, reg, opm == 3 ? 1 : 2, ref len, ins); }
                        else if ((op & 0x0100) != 0 && mode < 2) ins.Mnem = b + "x";
                        else { ins.Mnem = b; ok = EA(buf, pos, mode, reg, size, ref len, ins); }
                    }
                    break;

                case 0xB:
                    {
                        int opm = (op >> 6) & 7;
                        if (opm == 3 || opm == 7) { ins.Mnem = "cmpa"; ok = EA(buf, pos, mode, reg, opm == 3 ? 1 : 2, ref len, ins); }
                        else if ((op & 0x0100) != 0 && mode == 1) ins.Mnem = "cmpm";
                        else if ((op & 0x0100) != 0) { ins.Mnem = "eor"; ok = EA(buf, pos, mode, reg, size, ref len, ins); }
                        else { ins.Mnem = "cmp"; ok = EA(buf, pos, mode, reg, size, ref len, ins); }
                    }
                    break;

                case 0xC:
                    if ((op & 0x01C0) == 0x00C0 || (op & 0x01C0) == 0x01C0) { ins.Mnem = "mul"; ok = EA(buf, pos, mode, reg, 1, ref len, ins); }
                    else if ((op & 0x01F0) == 0x0100) ins.Mnem = "abcd";
                    else if ((op & 0x01F8) == 0x0140 || (op & 0x01F8) == 0x0148 || (op & 0x01F8) == 0x0188) ins.Mnem = "exg";
                    else { ins.Mnem = "and"; ok = EA(buf, pos, mode, reg, size, ref len, ins); }
                    break;

                case 0xE:
                    if (size == 3)
                    {
                        if ((op & 0x0800) != 0) { ok = false; break; }     //Bit field (68020+), not CPU32
                        ins.Mnem = "shift_mem";
                        ok = mode >= 2 && EA(buf, pos, mode, reg, 1, ref len, ins);
                    }
                    else ins.Mnem = "shift";
                    break;

                case 0xF:
                    if (op == 0xF800 && pos + 4 <= buf.Length && R16(buf, pos + 2) == 0x01C0) { ins.Mnem = "lpstop"; len = 6; }
                    else if ((op & 0xFFC0) == 0xF800) { ins.Mnem = "tbl"; len = 4; ok = EA(buf, pos, mode, reg, 1, ref len, ins); }    //CPU32 table lookup
                    else ok = false;
                    break;

                default:
                    ok = false;     //Line A
                    break;
            }
            if (!ok || pos + len > buf.Length) return null;
            ins.Length = len;
            return ins;
        }

        private static bool Line4(byte[] buf, int pos, int op, int mode, int reg, int size, ref int len, Insn ins)
        {
            switch (op)
            {
                case 0x4E70: ins.Mnem = "reset"; return true;
                case 0x4E71: ins.Mnem = "nop"; return true;
                case 0x4E73: ins.Mnem = "rte"; return true;
                case 0x4E75: ins.Mnem = "rts"; return true;
                case 0x4E76: ins.Mnem = "trapv"; return true;
                case 0x4E77: ins.Mnem = "rtr"; return true;
                case 0x4AFC: ins.Mnem = "illegal"; return true;
                case 0x4AFA: ins.Mnem = "bgnd"; return true;
                case 0x4E72: ins.Mnem = "stop"; len = 4; return true;
                case 0x4E74: ins.Mnem = "rtd"; len = 4; return true;
                case 0x4E7A:
                case 0x4E7B: ins.Mnem = "movec"; len = 4; return true;
            }
            if ((op & 0xFFF0) == 0x4E40) { ins.Mnem = "trap"; return true; }
            if ((op & 0xFFF8) == 0x4E50) { ins.Mnem = "link"; len = 4; return true; }
            if ((op & 0xFFF8) == 0x4808) { ins.Mnem = "link"; len = 6; return true; }
            if ((op & 0xFFF8) == 0x4E58) { ins.Mnem = "unlk"; return true; }
            if ((op & 0xFFF0) == 0x4E60) { ins.Mnem = "move_usp"; return true; }
            if ((op & 0xFFF8) == 0x4840) { ins.Mnem = "swap"; return true; }
            if ((op & 0xFFF8) == 0x4848) { ins.Mnem = "bkpt"; return true; }
            if ((op & 0xFFF8) == 0x4880 || (op & 0xFFF8) == 0x48C0 || (op & 0xFFF8) == 0x49C0) { ins.Mnem = "ext"; return true; }
            if ((op & 0xFB80) == 0x4880) { ins.Mnem = "movem"; len = 4; return mode >= 2 && EA(buf, pos, mode, reg, 1, ref len, ins); }
            if ((op & 0xF1C0) == 0x41C0) { ins.Mnem = "lea"; return mode >= 2 && mode != 3 && mode != 4 && EA(buf, pos, mode, reg, 2, ref len, ins); }
            if ((op & 0xF1C0) == 0x4180 || (op & 0xF1C0) == 0x4100) { ins.Mnem = "chk"; return EA(buf, pos, mode, reg, (op & 0x0080) != 0 ? 1 : 2, ref len, ins); }
            if ((op & 0xFFC0) == 0x4840) { ins.Mnem = "pea"; return mode >= 2 && EA(buf, pos, mode, reg, 2, ref len, ins); }
            if ((op & 0xFFC0) == 0x4E80 || (op & 0xFFC0) == 0x4EC0)
            {
                ins.Mnem = (op & 0x0040) != 0 ? "jmp" : "jsr";
                if (mode < 2 || mode == 3 || mode == 4) return false;
                bool r = EA(buf, pos, mode, reg, 2, ref len, ins);
                foreach (InsnOperand o in ins.Operands) if (o.Kind == OperandKind.AbsLong) o.Kind = OperandKind.Branch;
                return r;
            }
            if ((op & 0xFFC0) == 0x40C0 || (op & 0xFFC0) == 0x44C0 || (op & 0xFFC0) == 0x46C0) { ins.Mnem = "move_sr"; return EA(buf, pos, mode, reg, 1, ref len, ins); }
            if ((op & 0xFFC0) == 0x4800) { ins.Mnem = "nbcd"; return EA(buf, pos, mode, reg, 0, ref len, ins); }
            if ((op & 0xFFC0) == 0x4AC0) { ins.Mnem = "tas"; return EA(buf, pos, mode, reg, 0, ref len, ins); }
            if ((op & 0xFF80) == 0x4C00) { ins.Mnem = (op & 0x40) != 0 ? "div" : "mul"; len = 4; return EA(buf, pos, mode, reg, 2, ref len, ins); }
            if (size < 3)
            {
                int hi = op & 0xFF00;
                if (hi == 0x4000) { ins.Mnem = "negx"; return EA(buf, pos, mode, reg, size, ref len, ins); }
                if (hi == 0x4200) { ins.Mnem = "clr"; return EA(buf, pos, mode, reg, size, ref len, ins); }
                if (hi == 0x4400) { ins.Mnem = "neg"; return EA(buf, pos, mode, reg, size, ref len, ins); }
                if (hi == 0x4600) { ins.Mnem = "not"; return EA(buf, pos, mode, reg, size, ref len, ins); }
                if (hi == 0x4A00) { ins.Mnem = "tst"; return EA(buf, pos, mode, reg, size, ref len, ins); }
            }
            return false;
        }

        // Effective address extension words. size: 0 = byte, 1 = word, 2 = long (immediate size)
        private static bool EA(byte[] buf, int pos, int mode, int reg, int size, ref int len, Insn ins)
        {
            int at = pos + len;
            switch (mode)
            {
                case 0: case 1: case 2: case 3: case 4:
                    return true;
                case 5:
                    ins.Operands.Add(Op(at, 2, OperandKind.Disp16));
                    len += 2;
                    return true;
                case 6:
                    return Index(buf, at, ref len, ins);
                case 7:
                    switch (reg)
                    {
                        case 0: ins.Operands.Add(Op(at, 2, OperandKind.AbsWord)); len += 2; return true;
                        case 1: ins.Operands.Add(Op(at, 4, OperandKind.AbsLong)); len += 4; return true;
                        case 2: ins.Operands.Add(Op(at, 2, OperandKind.Disp16)); len += 2; return true;
                        case 3: return Index(buf, at, ref len, ins);
                        case 4:
                            if (size == 2) { ins.Operands.Add(Op(at, 4, OperandKind.ImmLong)); len += 4; }
                            else { ins.Operands.Add(Op(at, 2, OperandKind.ImmWord)); len += 2; }
                            return true;
                    }
                    return false;
            }
            return false;
        }

        // Brief (d8,An,Xn) or full format index extension
        private static bool Index(byte[] buf, int at, ref int len, Insn ins)
        {
            if (at + 2 > buf.Length) return false;
            int w = R16(buf, at);
            len += 2;
            if ((w & 0x0100) == 0) return true;     //Brief format
            if ((w & 0x0008) != 0) return false;
            int bds = (w >> 4) & 3;
            if (bds == 0) return false;
            if (bds == 2) { ins.Operands.Add(Op(at + 2, 2, OperandKind.Disp16)); len += 2; }
            else if (bds == 3) { ins.Operands.Add(Op(at + 2, 4, OperandKind.BaseDisp32)); len += 4; }
            int iis = w & 7;
            if (iis == 4) return false;
            int ods = iis & 3;
            if (iis != 0 && ods == 2) len += 2;
            else if (iis != 0 && ods == 3) len += 4;
            return true;
        }

        // Masks for a search pattern around a table lookup: 0xFF = byte must match, 0 = wildcard, other = only these
        // bits must match. Wildcarded: register fields (the compiler picks other registers in other revisions),
        // other addresses (abs.l / abs.w / #imm.l that look like addresses), branch and jsr targets. Kept: opcode
        // bits, addressing modes, constants, struct offsets d16(An).
        // masks[j] is for buf[from + j]; only bytes inside decoded instructions are changed.
        public static void ContextMasks(byte[] buf, List<Insn> insns, int from, int[] masks, int keepPos)
        {
            int L = masks.Length;
            Action<int, int> and = (pos, m) =>
            {
                int j = pos - from;
                if (j >= 0 && j < L) masks[j] &= m;
            };
            foreach (Insn ins in insns)
            {
                int op = R16(buf, ins.Pos);
                int hi = ins.Pos, lo = ins.Pos + 1;
                int mode = (op >> 3) & 7;
                int line = op >> 12;
                bool eaReg = mode <= 6;     // Bits 2-0 are a register (Dn, An, (An), (An)+, -(An), d16(An), index)
                switch (ins.Mnem)
                {
                    case "move":
                    case "movea":
                        if (((op >> 6) & 7) <= 6) and(hi, 0xF1);      // Destination register
                        if (eaReg) and(lo, 0xF8);
                        break;
                    case "or": case "and": case "sub": case "add": case "suba": case "adda": case "subx": case "addx":
                    case "cmp": case "cmpa": case "eor": case "cmpm": case "mul": case "div": case "lea": case "chk":
                    case "sbcd": case "abcd": case "exg":
                        if (!(ins.Mnem == "mul" || ins.Mnem == "div") || line != 4) and(hi, 0xF1);
                        if (eaReg) and(lo, 0xF8);
                        break;
                    case "moveq":
                        and(hi, 0xF1);
                        break;
                    case "shift":
                        and(lo, 0xF8);
                        if ((op & 0x20) != 0) and(hi, 0xF1);           // Count in a register
                        break;
                    case "ext": case "swap": case "dbcc": case "unlk": case "link":
                        and(lo, 0xF8);
                        break;
                    case "tst": case "clr": case "neg": case "not": case "negx": case "pea": case "jsr": case "jmp":
                    case "tas": case "nbcd": case "scc": case "addq": case "subq": case "movem": case "move_sr":
                    case "ori": case "andi": case "subi": case "addi": case "eori": case "cmpi": case "btst": case "shift_mem": case "tbl":
                        if (eaReg) and(lo, 0xF8);
                        break;
                }
                foreach (InsnOperand o in ins.Operands)
                {
                    if (o.Pos == keepPos) continue;         // The table address itself
                    bool wild = false;
                    switch (o.Kind)
                    {
                        case OperandKind.AbsLong:
                        case OperandKind.AbsWord:
                        case OperandKind.BaseDisp32:
                        case OperandKind.Branch:
                            wild = true;
                            break;
                        case OperandKind.ImmLong:
                            uint v = (uint)(buf[o.Pos] << 24 | buf[o.Pos + 1] << 16 | buf[o.Pos + 2] << 8 | buf[o.Pos + 3]);
                            wild = v >= 0x10000;        // Looks like an address, not a constant
                            break;
                    }
                    if (wild)
                        for (int k = 0; k < o.Size; k++) and(o.Pos + k, 0);
                }
                // Index extension word: index register (bits 15-12) varies
                if (mode == 6 || (mode == 7 && (op & 7) == 3))
                {
                    int ext = IndexExtPos(ins, buf);
                    if (ext >= 0) and(ext, 0x0F);
                }
            }
        }

        // Position of the index extension word of the source EA (first one after the opcode / immediates)
        private static int IndexExtPos(Insn ins, byte[] buf)
        {
            int p = ins.Pos + 2;
            foreach (InsnOperand o in ins.Operands)
                if (o.Kind == OperandKind.ImmWord || o.Kind == OperandKind.ImmLong) p = Math.Max(p, o.Pos + o.Size);
            if (ins.Mnem == "btst" || ins.Mnem == "movem" || ins.Mnem == "tbl" || ins.Mnem == "chk2" || ins.Mnem == "moves") p = ins.Pos + 4;
            return p + 2 <= ins.Pos + ins.Length ? p : -1;
        }

        private static InsnOperand Op(int pos, int size, OperandKind k)
        {
            InsnOperand o = new InsnOperand();
            o.Pos = pos;
            o.Size = size;
            o.Kind = k;
            return o;
        }

        // Instruction whose 32 bit address operand starts at addrPos (opcode up to 8 bytes before it), or null
        public static Insn InstructionUsing(byte[] buf, int addrPos)
        {
            for (int back = 2; back <= 8; back += 2)
            {
                Insn ins = Decode(buf, addrPos - back);
                if (ins != null && ins.AddressOperandAt(addrPos) != null && addrPos + 4 <= ins.Pos + ins.Length)
                    return ins;
            }
            return null;
        }

        // Instructions in [from, to): decoded forward from a known instruction start, and backwards by chaining
        // decodes that end exactly at a known start. Used to find bytes that change between revisions.
        // knownStarts (optional): instruction starts known from decoding whole subroutines. Backwards, a known
        // start is preferred over the shortest length that happens to decode
        public static List<Insn> DecodeAround(byte[] buf, int knownStart, int from, int to, HashSet<int> knownStarts = null)
        {
            List<Insn> res = new List<Insn>();
            int p = knownStart;
            while (p < to)
            {
                Insn ins = Decode(buf, p);
                if (ins == null) break;
                res.Add(ins);
                p += ins.Length;
            }
            int start = knownStart;
            while (start > from)
            {
                Insn found = null;
                if (knownStarts != null)
                    for (int back = 2; back <= 10 && start - back >= Math.Max(0, from - 10); back += 2)
                    {
                        if (!knownStarts.Contains(start - back)) continue;
                        Insn ins = Decode(buf, start - back);
                        if (ins != null && ins.Length == back) { found = ins; break; }
                    }
                if (found == null)
                    for (int back = 2; back <= 10 && start - back >= Math.Max(0, from - 10); back += 2)
                    {
                        Insn ins = Decode(buf, start - back);
                        if (ins != null && ins.Length == back) { found = ins; break; }
                    }
                if (found == null) break;
                res.Add(found);
                start = found.Pos;
            }
            return res;
        }
    }

    // PowerPC / VLE: instruction length and search pattern masks (same idea as M68kDecoder.ContextMasks)
    public static class PpcDecoder
    {
        // VLE: primary opcode nibble 1, 3, 5, 7 = 32 bit instruction, others 16 bit. Standard PowerPC: always 4
        public static int Length(byte[] buf, int pos, bool vle)
        {
            if (!vle) return 4;
            int nib = buf[pos] >> 4;
            return (nib & 1) != 0 && nib <= 7 ? 4 : 2;
        }

        // Instructions in [from, to) as (position, length), decoded forward from a known instruction start and
        // backwards as long as the previous length is unambiguous
        public static List<int[]> Around(byte[] buf, int knownStart, int from, int to, bool vle)
        {
            List<int[]> res = new List<int[]>();
            int p = knownStart;
            while (p < to && p + 2 <= buf.Length)
            {
                int l = Length(buf, p, vle);
                if (p + l > buf.Length) break;
                res.Add(new int[] { p, l });
                p += l;
            }
            p = knownStart;
            while (p > from)
            {
                if (!vle)
                {
                    if (p - 4 < 0) break;
                    res.Add(new int[] { p - 4, 4 });
                    p -= 4;
                    continue;
                }
                bool two = p - 2 >= 0 && Length(buf, p - 2, true) == 2;
                bool four = p - 4 >= 0 && Length(buf, p - 4, true) == 4;
                if (two && !four) { res.Add(new int[] { p - 2, 2 }); p -= 2; }
                else if (four && !two) { res.Add(new int[] { p - 4, 4 }); p -= 4; }
                else break;                         // Ambiguous: stop
            }
            return res;
        }

        // Masks: register fields (rD / rS always, rA unless it is a base register), branch targets.
        // keepFrom..keepTo = the table address bytes (not touched)
        public static void ContextMasks(byte[] buf, List<int[]> insns, int from, int[] masks, bool vle, ICollection<int> baseRegs)
        {
            int L = masks.Length;
            Action<int, int> and = (pos, m) =>
            {
                int j = pos - from;
                if (j >= 0 && j < L) masks[j] &= m;
            };
            foreach (int[] ins in insns)
            {
                int p = ins[0];
                byte a = buf[p];
                if (ins[1] == 2)
                {
                    // VLE 16 bit: branches se_b / se_bl / se_bc have the displacement in the second byte,
                    // the others have register / small immediate fields there
                    and(p + 1, 0);
                    continue;
                }
                byte b = buf[p + 1];
                int rA = b & 0x1F;
                bool keepA = baseRegs != null && baseRegs.Contains(rA);
                if (!vle && a >= 0x48 && a <= 0x4B) { and(p, 0xFC); and(p + 1, 0); and(p + 2, 0); and(p + 3, 0x03); continue; }   // b / bl
                if (!vle && a >= 0x40 && a <= 0x43) { and(p + 2, 0); and(p + 3, 0x03); continue; }                                   // bc
                if (vle && (a == 0x78 || a == 0x79)) { and(p + 1, 0); and(p + 2, 0); and(p + 3, 0x01); continue; }                  // e_b / e_bl
                if (vle && a == 0x7A) { and(p + 2, 0); and(p + 3, 0x01); continue; }                                                // e_bc
                bool dform = vle
                    ? (a >= 0x1C && a <= 0x1F) || (a >= 0x30 && a <= 0x3B) || (a >= 0x50 && a <= 0x5F) || (a >= 0x70 && a <= 0x73)
                    : (a >= 0x38 && a <= 0x3F) || (a >= 0x80 && a <= 0xDF) || (a >= 0x60 && a <= 0x6F);
                if (dform)
                {
                    and(p, 0xFC);                               // rD / rS high bits
                    and(p + 1, keepA ? 0x1F : 0);               // rD / rS low bits, rA
                }
            }
        }
    }
}
