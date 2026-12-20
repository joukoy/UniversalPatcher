// TableSeekGenerator.cs
//
// 1) TableSeekGenerator: builds TableSeek patterns (SearchStr / UseHit / MSB) from example bins
//    in which the table addresses are already known (TableData lists, e.g. from XML or DBF import).
//    Idea: a table is normally referenced from code by a pointer. Find the pointer to the table
//    in every example bin, look at the bytes around it, keep the bytes that are identical in all
//    bins, wildcard the rest, then verify that the pattern really resolves to the table in every
//    bin and find out which hit number (UseHit) it is.
//    Pointer kinds: 32 bit value (BE/LE), lis/e_lis + low part pairs, and d(r2) / d(r13) small data area
//    accesses (TableSeek.BaseReg). Tables outside the bin are handled as RAM variables (TableSeek.Ram /
//    RamRange), for RAM logging from a2l / i6l imports. The CPU address base comes from the known tables,
//    the platform's DtcSearch.xml patterns, or the lis/e_lis pointers alone, in that order.
//
// 2) CpuDetector: very general CPU / instruction set guess from opcode "traces" (return
//    instructions, prologues, call opcodes) compared to what random data would give.
//
// Targets .NET Framework 4.0 (no Span<T>, no async).
//
// Usage:
//   var bins = new List<SeekExampleBin>();
//   bins.Add(new SeekExampleBin { Name = "a.bin", Buf = File.ReadAllBytes(...), Tables = tableDatasOfA });
//   bins.Add(new SeekExampleBin { Name = "b.bin", Buf = ..., Tables = tableDatasOfB });
//   List<string> failed;
//   var seeks = TableSeekGenerator.Generate(bins, new SeekGenOptions(), out failed);
//   TableSeekGenerator.SaveTableSeekFile(path, seeks);
//   var cpu = CpuDetector.IdentifyMany(bins.Select(b => b.Buf).ToList());

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using static Helpers;

namespace UniversalPatcher
{
    public class SeekExampleBin
    {
        public string Name;
        public byte[] Buf;
        public List<TableData> Tables;      // Tables with known addresses in this bin
        public string ConfigFile;           // Platform (PcmFile.configFile), used to pick DtcSearch.xml entries for address space detection
        public bool MSB = true;             // Byte order of the platform (PcmFile.platformConfig.MSB)
        public string Os;                   // OS id. Template mode: a test bin with the same OS as the template or an
                                            // earlier test bin is a check bin: same code, other calibration. The seek
                                            // must give the same address there; check bins are not counted in match %
    }

    public class SeekGenOptions
    {
        public int MaxPre = 40;             // Max context bytes before the pointer (template mode: whole instructions, see MaxContextInstructions)
        public int MaxPost = 40;            // Max context bytes after the pointer
        public int MinFixedBytes = 4;       // Pattern must have at least this many literal bytes
        public int MaxHit = 50;             // Reject patterns where table is not within first N matches
        public int MaxOccurrences = 16;     // Max pointer occurrences per bin to consider
        public int MaxStartOccurrences = 6; // Max occurrences of the first bin that are used as the start of a pattern
        public int MinBins = 1;             // Table must be known in at least this many bins
        public bool TryLittleEndian = true; // Also try little endian pointers if big endian fails
        public bool TrySplitPointers = true;    // Also try pointers built by two instructions (lis / e_lis + low part), the normal way on PowerPC
        public long AddressOffset = 0;      // Pointer stored in code = TableData.Address - AddressOffset
        public long AddressBase = 0;        // Memory address of file offset 0 (e.g. 0xFF800000). File address = TableData.Address - AddressBase
        public bool AutoDetectBase = true;  // If AddressBase is 0 and most addresses are beyond the bin size, guess base (1 MB aligned minimum address)
        public bool AutoDetectCpuBase = true;   // If AddressOffset is 0, find the address where the CPU sees the bin (pointers in code = file offset + CPU base)
        public bool UseDtcSearchHints = true;   // Use DtcSearch.xml entries of the platform (validated code patterns) to find the CPU address base
        public bool UseBaseRegisters = true;    // Also try addresses relative to r2 / r13 (EABI small data areas, d(r2) / d(r13) on PowerPC)
        public bool IncludeRam = true;      // Tables whose address is outside the bin are searched as RAM variables (a2l / i6l measurements)
        public long RamLo = 0;              // RAM window for RAM seeks. 0/0 = auto: 64 kB aligned range around the known RAM addresses
        public long RamHi = 0;              // Exclusive
        // Template mode (GenerateFromTemplate): patterns come from one bin with known tables and are tested on other bins
        public int MinMatchPct = 80;            // Keep seeks that find the table in at least this % of the test bins. Below 100 % the name gets " *xx%"
        public double MinDataSimilarity = 0.5;  // Test bin without the table known: data at the found address must look like the template's table (0..1)
        public bool GeneralizeTemplate = true;  // Wildcard branch targets and other pointers in the template context (they change between revisions)
        public int MaxTemplateCandidates = 4000; // Max patterns tested on the test bins per table (correct results before speed)
        // 68k / CPU32 (template mode): -1 = detect from the template bin, 0 = off, 1 = on
        public int Cpu68k = -1;
        public int MaxStructOffset = 64;        // Table may start this many bytes after the address the code uses (header, struct field, array element)
        public int MaxPtrIndex = 64;            // (not used, see MaxPtrTableOffset)
        public int MaxPtrTableOffset = 512;     // Pointer chains: entry may be this many bytes after the base the code loads (any record size)
        public int MaxRecordArrayOffset = 8192; // ... and this far in a regular record array (same record size all the way)
        public int MaxIndirectDepth = 3;        // Pointer chain levels (+D jumps). Transmission tables use up to 3
        public int MaxContextInstructions = 8;  // Template mode: up to this many whole instructions before / after the lookup
        // The generated TableSeek.Offset = AddressOffset - AddressBase (file address = found pointer + Offset)
        public bool SubroutineMatching = true;      // 68k: hard tables get their test bin addresses from matched subroutines
        public bool FixedHardwareRegisters = true;   // 68k: FFF000 and up are module registers, same address in every bin
        public bool BlockOffsets = true;             // Last resort: neighbour table's seek + offset (tables come in blocks)
        public int MaxBlockDistance = 0x200;         // Max distance from the neighbour table in the template
        public Action<int, int, string> Progress;
        public string Phase = "";                    // Current step, for the progress display (set by the generator)
        // Debug: only these tables (null = all), and a detailed log of how TraceTable is searched
        public HashSet<string> OnlyTables;
        public string TraceTable;
        public Action<string> Trace;
        public int MaxTraceLines = 20000;   // done, total, name. Called from worker threads!
        public volatile bool Cancel;
    }

    // A table pointer that the code builds from two instructions. On PowerPC calibration data is normally accessed
    // this way: the high part is loaded with lis (standard) or e_lis (VLE) and the low part is the immediate or the
    // displacement of a following instruction, so the 32 bit address does not exist as one value in the bin.
    // One template table in GenerateFromTemplate
    public class TemplateSeekResult
    {
        public string TableName;
        public TableSeek Seek;      // null = no pattern found
        public int Matched;         // Test bins where the seek finds the table
        public int Tested;          // Test bins
        public int MatchPct;
        public string Detail;       // Reason when Seek is null, otherwise which test bins failed
        public string Kind;         // How the code reaches the table: opcode, opcode + offset, pointer table +Dn, 32 bit value...
        public TableSeek AltSeek;   // Alternative search string (Fallback) for bins where Seek's pattern does not exist
        public bool Conflict;       // In some test bin this seek gives the same address as the seek of another table: not saved
        internal object PatObj, WinObj;
        internal int HitNo;
        internal bool Msb, LastResort;
        internal int Trust;         // 0 = direct opcode, 1 = pointer chain, 2 = raw 32 bit value, 9 = last resort
        internal long StructOff;
        internal uint TemplateAddr;         // Template table address (TableData.Address)
        internal long BaseOff;              // File position = pointer + StructOff + BaseOff (68HC11: start of the 64 kB space)
    }

    public class SplitPtrOcc
    {
        public uint Ptr;            // Address that the two instructions build
        public int Start;           // Position of the first address byte
        public int[] Off;           // Positions of the address bytes relative to Start: 4 bytes (standard PPC) or 3 bytes (VLE)
        public bool Signed;         // Low part is sign extended, TableSeek.SignedOffset
        public string Geo;          // Shape of the pair, for example "S1s" or "V4". Only the same shape can be compared between bins
        public int Back;            // Bytes from the opcode to the first address byte: the pattern must include the opcode (0 = not known)
    }

    public static class SplitPointerScanner
    {
        public static List<SplitPtrOcc> Scan(byte[] buf)
        {
            List<SplitPtrOcc> res = new List<SplitPtrOcc>();
            int n = buf.Length;

            // Standard PPC: lis rD,hi ... (up to 8 instructions later) addi / load / store rX,lo(rD) or ori rX,rD,lo
            for (int i = 0; i + 4 <= n; i += 4)
            {
                byte a = buf[i];
                byte b = buf[i + 1];
                if (a < 0x3C || a > 0x3F || (b & 0x1F) != 0) continue;     // lis = addis rD,0,hi
                int rD = ((a & 3) << 3) | (b >> 5);
                if (rD == 0) continue;
                int hi = (buf[i + 2] << 8) | buf[i + 3];
                for (int k = 1; k <= 8; k++)
                {
                    int j = i + 4 * k;
                    if (j + 4 > n) break;
                    byte a2 = buf[j];
                    byte b2 = buf[j + 1];
                    int lo = (buf[j + 2] << 8) | buf[j + 3];
                    bool isSigned;
                    uint ptr;
                    if ((a2 >= 0x38 && a2 <= 0x3B) || (a2 >= 0x80 && a2 <= 0xDF))
                    {
                        if ((b2 & 0x1F) != rD) continue;                    // Base register must be the lis register
                        isSigned = true;
                        ptr = unchecked((uint)((hi << 16) + (short)lo));
                    }
                    else if (a2 >= 0x60 && a2 <= 0x63)
                    {
                        if ((((a2 & 3) << 3) | (b2 >> 5)) != rD) continue;  // ori source register
                        isSigned = false;
                        ptr = unchecked((uint)((hi << 16) | lo));
                    }
                    else continue;

                    SplitPtrOcc o = new SplitPtrOcc();
                    o.Ptr = ptr;
                    o.Start = i + 2;
                    o.Off = new int[] { 0, 1, 4 * k, 4 * k + 1 };
                    o.Signed = isSigned;
                    o.Geo = "S" + k.ToString() + (isSigned ? "s" : "u");
                    res.Add(o);
                }
            }

            // VLE: e_lis rD,hi (hi < 0x100, only the low byte of the immediate is used) followed by e_add16i / e_lbz / e_lwz etc.
            // that uses rD with a signed 16 bit displacement
            for (int i = 0; i + 4 <= n; i += 2)
            {
                byte a = buf[i];
                byte b = buf[i + 1];
                byte c = buf[i + 2];
                byte hi = buf[i + 3];
                if (a < 0x70 || a > 0x73 || (c & 0xF8) != 0xE0 || (b & 0x1F) != 0 || (c & 7) != 0) continue;
                int rD = ((a & 3) << 3) | (b >> 5);
                if (rD == 0) continue;
                for (int gap = 4; gap <= 12; gap += 2)
                {
                    int j = i + gap;
                    if (j + 4 > n) break;
                    byte a2 = buf[j];
                    byte b2 = buf[j + 1];
                    bool dForm = (a2 >= 0x1C && a2 <= 0x1F) || (a2 >= 0x30 && a2 <= 0x3B) || (a2 >= 0x50 && a2 <= 0x5F);
                    if (!dForm || (b2 & 0x1F) != rD) continue;
                    int disp = (short)((buf[j + 2] << 8) | buf[j + 3]);

                    SplitPtrOcc o = new SplitPtrOcc();
                    o.Ptr = unchecked((uint)((hi << 16) + disp));
                    o.Start = i + 3;
                    o.Off = new int[] { 0, gap - 1, gap };
                    o.Signed = true;
                    o.Geo = "V" + gap.ToString();
                    res.Add(o);
                    break;
                }
            }
            return res;
        }
    }

    // One load of a base register: lis/addi, lis/ori (standard) or e_lis + e_add16i/e_add2i./e_or2i (VLE)
    public class BaseRegInit
    {
        public int Reg;
        public uint Value;
        public int Pos;         // File position of the lis / e_lis
        public bool Vle;
    }

    // Chosen value of one base register, with everything found for it
    public class BaseRegInfo
    {
        public int Reg;
        public uint Value;
        public int Pos;                 // Init used (file position), -1 = not chosen
        public bool StartupBlock;       // Set in the same block as r13 / r2 (startup code)
        public bool Ambiguous;          // Other values found too: check by hand
        public int Uses;                // d(rN) accesses in the code with this value
        public List<BaseRegInit> All = new List<BaseRegInit>();
    }

    // PowerPC base registers. EABI small data areas: the startup code loads r13 (_SDA_BASE_, RAM .sdata/.sbss) and
    // r2 (_SDA2_BASE_, constants in flash). Newer GM platforms also pin r14..r19 (or more) to RAM areas the same way.
    // The rest of the code reaches variables as d(rN) with a signed 16 bit displacement: address = rN + (short)d.
    // r14..r31 are also ordinary callee saved registers, so an r14+ value is used only when it is set in the same
    // startup block as r13 / r2.
    public static class BaseRegisterScanner
    {
        public static readonly int[] Regs = { 2, 13, 14, 15, 16, 17, 18, 19, 20, 21 };
        public const int StartupBlockSize = 0x400;     // r14+ init must be this close to the r13 / r2 init

        private static bool IsReg(int r)
        {
            return r == 2 || (r >= 13 && r <= 21);
        }

        // Startup self tests write patterns to every register (0x55555555, 0xAAAAAAAA, 1...): never a base address
        private static bool Plausible(uint v)
        {
            if (v < 0x10000) return false;
            byte b0 = (byte)(v >> 24);
            if ((byte)(v >> 16) == b0 && (byte)(v >> 8) == b0 && (byte)v == b0) return false;
            return true;
        }

        // Every base register load in the bin
        public static List<BaseRegInit> FindInits(byte[] buf)
        {
            List<BaseRegInit> res = new List<BaseRegInit>();
            int n = buf.Length;

            for (int i = 0; i + 4 <= n; i += 4)
            {
                byte a = buf[i];
                byte b = buf[i + 1];
                if (a < 0x3C || a > 0x3F || (b & 0x1F) != 0) continue;         // lis rD,hi
                int rD = ((a & 3) << 3) | (b >> 5);
                if (!IsReg(rD)) continue;
                uint hi = (uint)(buf[i + 2] << 8 | buf[i + 3]);
                for (int k = 1; k <= 4; k++)
                {
                    int j = i + 4 * k;
                    if (j + 4 > n) break;
                    byte a2 = buf[j];
                    byte b2 = buf[j + 1];
                    int lo = buf[j + 2] << 8 | buf[j + 3];
                    int f1 = ((a2 & 3) << 3) | (b2 >> 5);
                    int f2 = b2 & 0x1F;
                    if (f1 != rD || f2 != rD) continue;
                    if (a2 >= 0x38 && a2 <= 0x3B) { res.Add(Init(rD, unchecked((hi << 16) + (uint)(short)lo), i, false)); break; }  // addi rD,rD,lo
                    if (a2 >= 0x60 && a2 <= 0x63) { res.Add(Init(rD, (hi << 16) | (uint)lo, i, false)); break; }                    // ori rD,rD,lo
                }
            }

            for (int i = 0; i + 4 <= n; i += 2)
            {
                byte a = buf[i];
                byte b = buf[i + 1];
                byte c = buf[i + 2];
                if (a < 0x70 || a > 0x73 || (c & 0xF8) != 0xE0) continue;      // e_lis rD,UI
                int rD = ((a & 3) << 3) | (b >> 5);
                if (!IsReg(rD)) continue;
                uint hi = (uint)(((b & 0x1F) << 11) | ((c & 7) << 8) | buf[i + 3]);
                for (int gap = 4; gap <= 12; gap += 2)
                {
                    int j = i + gap;
                    if (j + 4 > n) break;
                    byte a2 = buf[j];
                    byte b2 = buf[j + 1];
                    byte c2 = buf[j + 2];
                    int f1 = ((a2 & 3) << 3) | (b2 >> 5);
                    if (f1 != rD) continue;
                    if (a2 >= 0x1C && a2 <= 0x1F && (b2 & 0x1F) == rD)
                    {
                        int si = (short)(c2 << 8 | buf[j + 3]);                     // e_add16i rD,rD,SI
                        res.Add(Init(rD, unchecked((hi << 16) + (uint)si), i, true));
                        break;
                    }
                    if (a2 >= 0x70 && a2 <= 0x73)
                    {
                        int ui = ((b2 & 0x1F) << 11) | ((c2 & 7) << 8) | buf[j + 3];
                        if ((c2 & 0xF8) == 0xC0) { res.Add(Init(rD, (hi << 16) | (uint)ui, i, true)); break; }                     // e_or2i rD,UI
                        if ((c2 & 0xF8) == 0x88) { res.Add(Init(rD, unchecked((hi << 16) + (uint)(short)ui), i, true)); break; }   // e_add2i. rD,SI
                    }
                }
            }
            res.RemoveAll(x => !Plausible(x.Value));
            res.Sort((x, y) => x.Pos.CompareTo(y.Pos));
            return res;
        }

        private static BaseRegInit Init(int reg, uint v, int pos, bool vle)
        {
            BaseRegInit r = new BaseRegInit();
            r.Reg = reg;
            r.Value = v;
            r.Pos = pos;
            r.Vle = vle;
            return r;
        }

        // Chosen value per register, with all inits found. countUses: count the d(rN) accesses (slower)
        public static List<BaseRegInfo> Analyze(byte[] buf, bool countUses)
        {
            List<BaseRegInit> inits = FindInits(buf);
            List<BaseRegInfo> res = new List<BaseRegInfo>();

            // r2 / r13: most common value (they are set once or a few times)
            Dictionary<int, BaseRegInfo> chosen = new Dictionary<int, BaseRegInfo>();
            foreach (int r in new int[] { 13, 2 })
            {
                List<BaseRegInit> l = inits.Where(x => x.Reg == r && x.Value != 0).ToList();
                if (l.Count == 0) continue;
                var best = l.GroupBy(x => x.Value).OrderByDescending(g => g.Count()).ThenBy(g => g.First().Pos).First();
                BaseRegInfo bi = new BaseRegInfo();
                bi.Reg = r;
                bi.Value = best.Key;
                bi.Pos = best.First().Pos;
                bi.All = l;
                bi.Ambiguous = l.Any(x => x.Value != best.Key);
                chosen[r] = bi;
            }

            // Startup block: the r13 (or r2) init of the chosen value that has the most other base registers set
            // next to it. A full bin can have a bootloader with its own, shorter startup code before the OS
            int anchor = -1;
            int anchorReg = chosen.ContainsKey(13) ? 13 : (chosen.ContainsKey(2) ? 2 : -1);
            if (anchorReg >= 0)
            {
                int bestCnt = -1;
                foreach (BaseRegInit a in chosen[anchorReg].All.Where(x => x.Value == chosen[anchorReg].Value))
                {
                    int cnt = inits.Where(x => x.Reg >= 14 && Math.Abs(x.Pos - a.Pos) <= StartupBlockSize).Select(x => x.Reg).Distinct().Count();
                    if (cnt > bestCnt) { bestCnt = cnt; anchor = a.Pos; }
                }
                chosen[anchorReg].Pos = anchor;
                // r2 (when r13 is the anchor): the init of the chosen value closest to the startup block
                if (anchorReg == 13 && chosen.ContainsKey(2))
                    chosen[2].Pos = chosen[2].All.Where(x => x.Value == chosen[2].Value).OrderBy(x => Math.Abs(x.Pos - anchor)).First().Pos;
            }
            if (chosen.ContainsKey(13)) chosen[13].StartupBlock = true;
            if (chosen.ContainsKey(2)) chosen[2].StartupBlock = anchor >= 0 && Math.Abs(chosen[2].Pos - anchor) <= StartupBlockSize;
            for (int r = 14; r <= 21; r++)
            {
                List<BaseRegInit> l = inits.Where(x => x.Reg == r && x.Value != 0).ToList();
                if (l.Count == 0) continue;
                BaseRegInfo bi = new BaseRegInfo();
                bi.Reg = r;
                bi.All = l;
                bi.Pos = -1;
                List<BaseRegInit> inBlock = anchor < 0 ? new List<BaseRegInit>() : l.Where(x => Math.Abs(x.Pos - anchor) <= StartupBlockSize).ToList();
                if (inBlock.Count > 0)
                {
                    bi.Value = inBlock[0].Value;
                    bi.Pos = inBlock[0].Pos;
                    bi.StartupBlock = true;
                    // Same register set again with another value in the startup code, or the same value set elsewhere
                    // with a different one: check by hand
                    bi.Ambiguous = inBlock.Any(x => x.Value != bi.Value);
                }
                chosen[r] = bi;
            }

            foreach (int r in Regs)
            {
                BaseRegInfo bi;
                if (!chosen.TryGetValue(r, out bi)) continue;
                if (countUses && bi.Pos >= 0) bi.Uses = ScanUses(buf, r, bi.Value).Count;
                res.Add(bi);
            }
            return res;
        }

        // Values used for table seeks: r2 / r13 always, r14..r21 only when set in the startup block
        public static Dictionary<int, uint> FindBases(byte[] buf)
        {
            Dictionary<int, uint> res = new Dictionary<int, uint>();
            foreach (BaseRegInfo bi in Analyze(buf, false))
                if (bi.Pos >= 0 && (bi.Reg == 2 || bi.Reg == 13 || bi.StartupBlock))
                    res[bi.Reg] = bi.Value;
            return res;
        }

        // Text report for manual checking. cpuBase: address where the CPU sees file offset 0
        public static string Report(byte[] buf, long cpuBase)
        {
            StringBuilder sb = new StringBuilder();
            List<BaseRegInfo> l = Analyze(buf, true);
            if (l.Count == 0)
            {
                sb.AppendLine("No base register (r2, r13, r14-r21) initialization found");
                return sb.ToString();
            }
            sb.AppendLine("Base registers (address = register + signed 16 bit displacement)");
            sb.AppendLine("Reg   Value       Set at (file / CPU)       Uses   Note");
            foreach (BaseRegInfo bi in l)
            {
                string at = bi.Pos >= 0 ? bi.Pos.ToString("X8") + " / " + ((long)bi.Pos + cpuBase).ToString("X8") : "-";
                string note = bi.Pos < 0 ? "not used: no init in the startup block, ordinary register?" :
                    (bi.StartupBlock ? "startup block" : "") + (bi.Ambiguous ? (bi.StartupBlock ? ", " : "") + "OTHER VALUES FOUND, CHECK" : "");
                sb.AppendLine(("r" + bi.Reg.ToString()).PadRight(6) + (bi.Pos >= 0 ? "0x" + bi.Value.ToString("X8") : "-").PadRight(12) + at.PadRight(26) + bi.Uses.ToString().PadLeft(5) + "   " + note);
            }
            sb.AppendLine();
            sb.AppendLine("All loads found (file position: value):");
            foreach (BaseRegInfo bi in l)
            {
                sb.Append("  r" + bi.Reg.ToString() + ":");
                int k = 0;
                foreach (BaseRegInit x in bi.All)
                {
                    if (k++ >= 12) { sb.Append(" ... (" + bi.All.Count.ToString() + " total)"); break; }
                    sb.Append(" " + x.Pos.ToString("X") + ":0x" + x.Value.ToString("X8") + (x.Vle ? "v" : ""));
                }
                sb.AppendLine();
            }
            sb.AppendLine("(v = VLE instructions)");
            return sb.ToString();
        }

        // Every D-form instruction that uses 'reg' as base register: addi / loads / stores (standard) and
        // e_add16i / e_lbz / e_lha / e_lhz / e_lwz / e_stb / e_sth / e_stw (VLE).
        // The two displacement bytes are the address bytes (Off = { 0, 1 }), Geo "R2" / "R13".
        public static List<SplitPtrOcc> ScanUses(byte[] buf, int reg, uint baseVal)
        {
            List<SplitPtrOcc> res = new List<SplitPtrOcc>();
            HashSet<int> seen = new HashSet<int>();
            string geo = "R" + reg.ToString();
            int n = buf.Length;
            for (int i = 0; i + 4 <= n; i += 2)
            {
                byte a = buf[i];
                if ((buf[i + 1] & 0x1F) != reg) continue;
                bool std = (i & 3) == 0 && ((a >= 0x38 && a <= 0x3B) || (a >= 0x80 && a <= 0xDF));
                bool vle = (a >= 0x1C && a <= 0x1F) || (a >= 0x30 && a <= 0x3B) || (a >= 0x50 && a <= 0x5F);
                if (!std && !vle) continue;
                if (!seen.Add(i + 2)) continue;
                int disp = (short)(buf[i + 2] << 8 | buf[i + 3]);
                SplitPtrOcc o = new SplitPtrOcc();
                o.Ptr = unchecked(baseVal + (uint)disp);
                o.Start = i + 2;
                o.Off = new int[] { 0, 1 };
                o.Signed = false;
                o.Geo = geo;
                res.Add(o);
            }
            return res;
        }
    }

    public class AddressSpaceResult
    {
        public long CpuBase;        // Address where the CPU sees file offset 0, for example 0x00000000 or 0x00800000
        public bool Found;          // A base was found
        public bool Confident;
        public int Votes;           // FromTables: tables that agree. FromCode: pointers that land inside the bin
        public int Total;           // FromTables: tables examined. FromCode: pointers found
        public int SecondBest;      // Votes of the runner up
        public string Method;       // "tables" or "code"
        public string Info;
    }

    // Finds the address space where the CPU sees the bin ("CPU base"). The address in the code is file offset + CPU base,
    // so the TableSeek Offset (file address = found address + Offset) is -CPU base.
    public static class AddressSpaceDetector
    {
        // Known tables (TableData.Address - addressBase = file offset) are looked for in the pointers the code builds
        // (lis/e_lis pairs) and in plain 32 bit words. The base that most tables agree on wins.
        public static AddressSpaceResult FromTables(List<SeekExampleBin> bins, long addressBase, List<List<SplitPtrOcc>> splitLists)
        {
            AddressSpaceResult res = new AddressSpaceResult();
            res.Method = "tables";
            Dictionary<long, HashSet<long>> splitVotes = new Dictionary<long, HashSet<long>>();
            Dictionary<long, HashSet<long>> wordVotes = new Dictionary<long, HashSet<long>>();
            int tables = 0;

            for (int bi = 0; bi < bins.Count; bi++)
            {
                SeekExampleBin b = bins[bi];
                if (b.Tables == null || b.Buf == null) continue;
                Dictionary<int, List<uint>> byLow = new Dictionary<int, List<uint>>();
                HashSet<uint> seen = new HashSet<uint>();
                foreach (TableData td in b.Tables)
                {
                    if (string.IsNullOrEmpty(td.Address)) continue;
                    string s = td.Address.Trim();
                    if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) s = s.Substring(2);
                    uint x;
                    if (!HexToUint(s, out x)) continue;
                    long f = (long)x - addressBase;
                    if (f < 0 || f >= b.Buf.Length) continue;
                    if (!seen.Add((uint)f)) continue;
                    List<uint> l;
                    if (!byLow.TryGetValue((int)(f & 0xFFFF), out l))
                    {
                        l = new List<uint>();
                        byLow[(int)(f & 0xFFFF)] = l;
                    }
                    l.Add((uint)f);
                    tables++;
                }
                if (byLow.Count == 0) continue;

                List<SplitPtrOcc> split = (splitLists != null && bi < splitLists.Count) ? splitLists[bi] : null;
                if (split == null) split = SplitPointerScanner.Scan(b.Buf);
                foreach (SplitPtrOcc o in split) Vote(byLow, splitVotes, bi, o.Ptr);

                byte[] buf = b.Buf;
                for (int i = 0; i + 4 <= buf.Length; i += 4)
                {
                    uint be = (uint)(buf[i] << 24 | buf[i + 1] << 16 | buf[i + 2] << 8 | buf[i + 3]);
                    uint le = (uint)(buf[i + 3] << 24 | buf[i + 2] << 16 | buf[i + 1] << 8 | buf[i]);
                    Vote(byLow, wordVotes, bi, be);
                    Vote(byLow, wordVotes, bi, le);
                }
            }
            res.Total = tables;
            if (tables == 0)
            {
                res.Info = "no tables with addresses inside the bins";
                return res;
            }

            // Pointers built by lis/e_lis pairs are reliable. Plain words are also instruction words and data,
            // so they only count when there is nothing better.
            long d;
            int best, second;
            string how = "lis/e_lis pointers";
            Pick(splitVotes, out d, out best, out second);
            int need = 2;
            if (best < 2)
            {
                Pick(wordVotes, out d, out best, out second);
                how = "32 bit words";
                need = 3;
            }
            res.CpuBase = d;
            res.Votes = best;
            res.SecondBest = second;
            res.Found = best >= 1;
            res.Confident = best >= need && best >= 2 * second;
            if (!res.Found)
                res.Info = "none of the " + tables.ToString() + " tables is referenced by a pointer in the code";
            else
                res.Info = "CPU address base 0x" + d.ToString("X8") + " (" + best.ToString() + " of " + tables.ToString() + " tables referenced by " + how + ", runner up " + second.ToString() + ")";
            return res;
        }

        // No tables needed: the pointers built by lis/e_lis pairs point into the flash, so the base is the start of the
        // window of the bin size that contains most of them.
        public static AddressSpaceResult FromCode(byte[] buf)
        {
            AddressSpaceResult res = new AddressSpaceResult();
            res.Method = "code";
            List<SplitPtrOcc> occ = SplitPointerScanner.Scan(buf);
            res.Total = occ.Count;
            if (occ.Count < 50)
            {
                res.Info = "too few lis/e_lis pointers (" + occ.Count.ToString() + ")";
                return res;
            }
            uint[] ptrs = new uint[occ.Count];
            for (int i = 0; i < ptrs.Length; i++) ptrs[i] = occ[i].Ptr;
            Array.Sort(ptrs);

            long size = buf.Length;
            int bestStart = 0, bestCnt = 0, j = 0;
            for (int i = 0; i < ptrs.Length; i++)
            {
                if (j < i) j = i;
                while (j < ptrs.Length && ptrs[j] < (long)ptrs[i] + size) j++;
                if (j - i > bestCnt) { bestCnt = j - i; bestStart = i; }
            }
            long b0 = ptrs[bestStart] & ~0xFFFFL;
            // The flash normally starts at a round address: prefer the roundest base that keeps the pointers inside
            long[] aligns = { 0x1000000, 0x400000, 0x100000 };
            foreach (long a in aligns)
            {
                long bc = b0 & ~(a - 1);
                int cnt = LowerBound(ptrs, bc + size) - LowerBound(ptrs, bc);
                if (cnt >= bestCnt * 0.98) { b0 = bc; break; }
            }
            res.CpuBase = b0;
            res.Votes = bestCnt;
            res.Found = true;
            res.Confident = bestCnt >= 50 && bestCnt * 10 >= ptrs.Length * 3;
            res.Info = "CPU address base 0x" + b0.ToString("X8") + " (" + bestCnt.ToString() + " of " + ptrs.Length.ToString() + " lis/e_lis pointers land inside the bin)";
            return res;
        }

        // DtcSearch.xml holds working code patterns for many platforms and revisions, together with the offset that
        // turns the pointer in the code into a file address. Run the patterns of the bin's platform, check that the code
        // search really lands on a DTC code table, and compare the address the CPU uses (decoded from the lis / e_lis
        // pair or the 32 bit value under the match) with the file address. The difference is the CPU base.
        // Works without any known tables.
        public static AddressSpaceResult FromDtcSearch(List<SeekExampleBin> bins, List<DtcSearchConfig> cfgs, List<List<SplitPtrOcc>> splitLists)
        {
            AddressSpaceResult res = new AddressSpaceResult();
            res.Method = "dtc";
            if (cfgs == null || cfgs.Count == 0)
            {
                res.Info = "DtcSearch.xml not loaded";
                return res;
            }
            Dictionary<long, int> votes = new Dictionary<long, int>();
            int tried = 0;
            for (int bi = 0; bi < bins.Count; bi++)
            {
                SeekExampleBin b = bins[bi];
                if (b.Buf == null || string.IsNullOrEmpty(b.ConfigFile)) continue;
                string cf = b.ConfigFile.ToUpperInvariant();
                List<SplitPtrOcc> split = (splitLists != null && bi < splitLists.Count) ? splitLists[bi] : null;
                if (split == null) split = SplitPointerScanner.Scan(b.Buf);
                Dictionary<int, List<SplitPtrOcc>> byStart = null;

                HashSet<long> binBases = new HashSet<long>();
                foreach (DtcSearchConfig dc in cfgs)
                {
                    if (dc == null || string.IsNullOrEmpty(dc.XMLFile)) continue;
                    string x = dc.XMLFile.ToUpperInvariant();
                    if (x != cf && x != cf + "-DTC2") continue;
                    if (byStart == null)
                    {
                        byStart = new Dictionary<int, List<SplitPtrOcc>>();
                        foreach (SplitPtrOcc o in split)
                        {
                            List<SplitPtrOcc> l;
                            if (!byStart.TryGetValue(o.Start, out l)) { l = new List<SplitPtrOcc>(); byStart[o.Start] = l; }
                            l.Add(o);
                        }
                    }
                    string cond = dc.ConditionalOffset ?? "";
                    tried++;
                    long bc;
                    if (DtcBase(b, dc.CodeSearch, dc.CodeOffset, cond.Contains("signed:code"), HasPart(cond, "code"), true, dc.CodeSteps, byStart, out bc))
                        binBases.Add(bc);
                    if (DtcBase(b, dc.StatusSearch, dc.StatusOffset, cond.Contains("signed:status"), HasPart(cond, "status"), false, 0, byStart, out bc))
                        binBases.Add(bc);
                }
                foreach (long v in binBases)
                {
                    int c;
                    votes.TryGetValue(v, out c);
                    votes[v] = c + 1;
                }
            }
            if (tried == 0)
            {
                res.Info = "no DtcSearch.xml entries for the platform";
                return res;
            }
            long d = 0;
            int best = 0, second = 0;
            foreach (KeyValuePair<long, int> kv in votes)
            {
                if (kv.Value > best) { second = best; best = kv.Value; d = kv.Key; }
                else if (kv.Value > second) second = kv.Value;
            }
            res.Total = bins.Count;
            res.Votes = best;
            res.SecondBest = second;
            res.CpuBase = d;
            res.Found = best > 0;
            res.Confident = best > 0 && best > second;
            if (!res.Found)
                res.Info = "DtcSearch.xml patterns of the platform did not find a DTC table";
            else
                res.Info = "CPU address base 0x" + d.ToString("X8") + " (DtcSearch.xml patterns agree in " + best.ToString() + " of " + bins.Count.ToString() + " bin(s), runner up " + second.ToString() + ")";
            return res;
        }

        private static bool HasPart(string cond, string name)
        {
            foreach (string p in cond.Split(','))
                if (p.Trim() == name) return true;
            return false;
        }

        // One DtcSearch pattern on one bin. Same address decoding as Upatcher.GetAddrbySearchString.
        private static bool DtcBase(SeekExampleBin b, string search, long offset, bool signedOff, bool condOff, bool isCode, int codeSteps,
            Dictionary<int, List<SplitPtrOcc>> byStart, out long cpuBase)
        {
            cpuBase = 0;
            if (string.IsNullOrEmpty(search)) return false;
            string[] parts = search.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (search.Contains("#")) return false;     // Table is in the pattern itself, no pointer
            string addrTok = search.Contains("@") ? "@" : "*";
            bool after = !search.Contains("@") && !search.Contains("*");
            int[] vals = new int[parts.Length];
            List<int> loc = new List<int>();
            for (int p = 0; p < parts.Length; p++)
            {
                string t = parts[p].Replace("r", "").Replace("k", "").Replace("x", "").Replace("y", "");
                if (parts[p].Contains(addrTok) && loc.Count < 4) loc.Add(p);
                int v;
                if (t == "*" || t == "@" || t.Length == 0) vals[p] = -1;
                else if (HexToInt(t, out v)) vals[p] = v & 0xFF;
                else return false;
            }
            if (after) { loc.Clear(); for (int k = 0; k < 4; k++) loc.Add(parts.Length + k); }
            if (loc.Count != 4) return false;
            byte[] buf = b.Buf;
            int len = parts.Length + (after ? 4 : 0);

            int first = -1;
            for (int k = 0; k < vals.Length; k++) if (vals[k] >= 0) { first = k; break; }
            if (first < 0) return false;
            int pos = 0, found = 0;
            while (found < 32)
            {
                int a = Array.IndexOf(buf, (byte)vals[first], pos + first);
                if (a < 0) break;
                int m = a - first;
                pos = m + 1;
                if (m + len > buf.Length) break;
                bool ok = true;
                for (int k = 0; k < vals.Length && ok; k++)
                    if (vals[k] >= 0 && buf[m + k] != vals[k]) ok = false;
                if (!ok) continue;
                found++;

                uint addr = b.MSB
                    ? (uint)(buf[m + loc[0]] << 24 | buf[m + loc[1]] << 16 | buf[m + loc[2]] << 8 | buf[m + loc[3]])
                    : (uint)(buf[m + loc[3]] << 24 | buf[m + loc[2]] << 16 | buf[m + loc[1]] << 8 | buf[m + loc[0]]);
                ushort w = (ushort)(buf[m + loc[2]] << 8 | buf[m + loc[3]]);
                if (condOff && w > 0x5000) addr -= 0x10000;
                if (signedOff && w > 0x8000) addr -= 0x10000;
                long f = (long)addr + offset;
                if (f < 0 || f + 2 > buf.Length) continue;
                if (isCode && !LooksLikeDtcTable(buf, (int)f, codeSteps <= 0 ? 2 : codeSteps, b.MSB)) continue;

                // Address that the CPU uses: the lis / e_lis pair whose address bytes are the pattern's address bytes,
                // otherwise the plain 32 bit value
                HashSet<int> locSet = new HashSet<int>();
                foreach (int l in loc) locSet.Add(m + l);
                long cpuPtr = -1;
                for (int s = m; s < m + len && cpuPtr < 0; s++)
                {
                    List<SplitPtrOcc> l;
                    if (!byStart.TryGetValue(s, out l)) continue;
                    foreach (SplitPtrOcc o in l)
                    {
                        bool inside = true;
                        foreach (int q in o.Off) if (!locSet.Contains(o.Start + q)) { inside = false; break; }
                        if (inside) { cpuPtr = o.Ptr; break; }
                    }
                }
                if (cpuPtr < 0)
                {
                    cpuPtr = b.MSB
                        ? (uint)(buf[m + loc[0]] << 24 | buf[m + loc[1]] << 16 | buf[m + loc[2]] << 8 | buf[m + loc[3]])
                        : (uint)(buf[m + loc[3]] << 24 | buf[m + loc[2]] << 16 | buf[m + loc[1]] << 8 | buf[m + loc[0]]);
                }
                // DtcSearch offsets also contain small corrections (+1, +2, -0x10000 for the signed low part), the CPU
                // base itself is 64 kB aligned
                cpuBase = (cpuPtr - f + 0x8000) & ~0xFFFFL;
                return true;
            }
            return false;
        }

        // At least 12 increasing, plausible DTC codes (P0xxx ... U3xxx, not 0000 / FFFF)
        private static bool LooksLikeDtcTable(byte[] buf, int f, int step, bool msb)
        {
            int prev = -1;
            for (int k = 0; k < 12; k++)
            {
                int p = f + k * step;
                if (p + 2 > buf.Length) return false;
                int c = msb ? (buf[p] << 8 | buf[p + 1]) : (buf[p + 1] << 8 | buf[p]);
                if (c == 0 || c == 0xFFFF || c <= prev) return false;
                prev = c;
            }
            return true;
        }

        private static int LowerBound(uint[] sorted, long value)
        {
            int lo = 0, hi = sorted.Length;
            while (lo < hi)
            {
                int mid = (lo + hi) / 2;
                if (sorted[mid] < value) lo = mid + 1; else hi = mid;
            }
            return lo;
        }

        private static void Vote(Dictionary<int, List<uint>> byLow, Dictionary<long, HashSet<long>> votes, int binIdx, uint p)
        {
            List<uint> l;
            if (!byLow.TryGetValue((int)(p & 0xFFFF), out l)) return;
            foreach (uint f in l)
            {
                long d = (long)p - f;
                HashSet<long> set;
                if (!votes.TryGetValue(d, out set))
                {
                    set = new HashSet<long>();
                    votes[d] = set;
                }
                set.Add(((long)binIdx << 32) | f);
            }
        }

        private static void Pick(Dictionary<long, HashSet<long>> votes, out long d, out int best, out int second)
        {
            d = 0; best = 0; second = 0;
            foreach (KeyValuePair<long, HashSet<long>> kv in votes)
            {
                int c = kv.Value.Count;
                if (c > best) { second = best; best = c; d = kv.Key; }
                else if (c > second) second = c;
            }
        }
    }

    public static class TableSeekGenerator
    {
        private class BinInfo
        {
            public SeekExampleBin Bin;
            public M68kCodeMap CodeMap;                                 // Template, 68k: subroutines (instruction boundaries)
            public List<Hc11Space> Hc11Spaces;                          // 68HC11: 64 kB address spaces in the bin
            public List<Hc11CodeMap> Hc11Maps;                          // 68HC11: code and references per space
            public List<Dictionary<uint, List<SplitPtrOcc>>> Hc11ByPtr; // 68HC11: CPU address -> references, per space
            public HashSet<long> TableAddrs;                            // Template: file addresses of its tables
            public long[] TableAddrsSorted;                             // Same, sorted (68HC11 list result check)
            public HashSet<int> InsnStarts;                             // Template, 68k: known instruction starts
            public int CheckOf = -1;                                    // Template mode: check bin of this bin (same OS), -1 = normal test bin
            public int[] ByteFreq = new int[256];
            public long CalLo, CalHi;                                   // Template: calibration area (file offsets), 0/0 = unknown
            public List<SplitPtrOcc> Split;                             // Pointers built from two instructions (lis / e_lis)
            public Dictionary<uint, List<SplitPtrOcc>> SplitByPtr;
            public Dictionary<int, uint> Bases;                         // r2 / r13 values loaded by the startup code
            public Dictionary<uint, List<SplitPtrOcc>> M68kByPtr;       // 68k: 32 bit address operands of decoded instructions
            public Dictionary<uint, List<SplitPtrOcc>> M68kWByPtr;      // 68k: 16 bit absolute (abs.w) operands, by 24 bit address (RAM variables)
            public Dictionary<uint, List<int>> RawDwords;               // 68k: every 32 bit value at even positions (pointer tables)
            public Dictionary<uint, List<SplitPtrOcc>> SdaByPtr;        // d(r2) / d(r13) accesses, indexed by address
            private HashSet<int> ptrBytes;
            private int[][] positions = new int[256][];

            // File positions of the address bytes of all lis/e_lis pairs and d(rN) accesses
            public HashSet<int> PointerBytePositions()
            {
                HashSet<int> p = ptrBytes;
                if (p != null) return p;
                lock (posLock)
                {
                    if (ptrBytes == null)
                    {
                        HashSet<int> h = new HashSet<int>();
                        if (Split != null)
                            foreach (SplitPtrOcc o in Split)
                                foreach (int k in o.Off) h.Add(o.Start + k);
                        if (SdaByPtr != null)
                            foreach (List<SplitPtrOcc> l in SdaByPtr.Values)
                                foreach (SplitPtrOcc o in l)
                                    foreach (int k in o.Off) h.Add(o.Start + k);
                        ptrBytes = h;
                    }
                }
                return ptrBytes;
            }
            private readonly object posLock = new object();

            // Ascending positions of one byte value in the bin. Built on demand, the pattern matcher uses them
            // instead of scanning the whole bin for every pattern
            public int[] PositionsOf(byte v)
            {
                int[] p = positions[v];
                if (p != null) return p;
                lock (posLock)
                {
                    p = positions[v];
                    if (p == null)
                    {
                        byte[] buf = Bin.Buf;
                        p = new int[ByteFreq[v]];
                        int k = 0;
                        for (int i = 0; i < buf.Length; i++)
                            if (buf[i] == v) p[k++] = i;
                        positions[v] = p;
                    }
                }
                return p;
            }
        }

        private class Entry
        {
            public int BinIdx;
            public uint Addr;
            public TableData Td;
            public bool Ram;        // Address is outside the bin: RAM variable, the code uses the address as such
        }

        // One place in a bin where the pointer of a table is used
        private class Occ
        {
            public int Start;       // Position of the first address byte
            public int[] Off;       // Positions of the address bytes relative to Start
            public string Geo;      // Shape of the instructions. Only the same shape can be compared between bins
            public bool Signed;
            public int Back;        // Opcode position = Start - Back (0 = no opcode known)
            public bool InCode;     // 68k template: the instruction is on a boundary found by decoding whole subroutines
        }

        private class Pat
        {
            public int[] Vals;      // -1 = wildcard / address byte
            public int[] APos;      // Positions of the address bytes in the pattern: 4 = 32 bit address, 3 = VLE hi byte + signed 16 bit displacement
            public bool Signed;     // TableSeek.SignedOffset
            public int BaseReg = -1;    // 2 = 2 address bytes are d(r2), 13 = d(r13). -1 = no base register
            public int[] Masks;         // null = Vals are exact bytes. Otherwise byte matches when (b & Masks[k]) == Vals[k] (TableSeek "VV/MM")
            public int[] Jumps;         // +D jumps: read 32 bit pointer at value + n (pointer tables)
            public long TsOffset;       // TableSeek.Offset, used by the jump emulation
            public bool AbsWord;        // 68k absolute short: 2 address bytes, sign extended (TableSeek.AbsWord)
            public uint AddrMask = 0xFFFFFFFF;  // Applied to the decoded address (TableSeek.AddressMask), CPU32: 0xFFFFFF
            public bool Plain16;        // 68HC11: 2 address bytes, unsigned 16 bit CPU address
        }

        private class Cand
        {
            public string Pattern;
            public int Hit;
            public int Len;
            public bool Signed;
            public int BaseReg = -1;
            public string Kind;
        }

        // Which decoded addresses count as hits. Must give the same result as TableSeek.SeekTables
        private class HitWindow
        {
            public bool Ram;
            public long Off;        // Flash: file address = pointer + Off, must be inside the bin
            public long Lo, Hi;     // RAM: pointer must be inside [Lo, Hi)
            public bool Valid(uint ptr, int fileLen)
            {
                if (Ram) return ptr != uint.MaxValue && ptr >= Lo && ptr < Hi;
                return (long)ptr + Off < fileLen;
            }
        }

        private static readonly int[] C4Off = { 0, 1, 2, 3 };

        public static List<TableSeek> Generate(List<SeekExampleBin> bins, SeekGenOptions opt, out List<string> failed)
        {
            if (opt == null) opt = new SeekGenOptions();
            // Diagnostics: tables that never reach pattern search are reported in 'failed' with a reason
            List<string> skipped = new List<string>();
            List<BinInfo> infos = Prepare(bins, opt, skipped);
            Dictionary<string, List<Entry>> groups = new Dictionary<string, List<Entry>>();
            List<string> names = new List<string>();
            for (int i = 0; i < infos.Count; i++)
            {
                SeekExampleBin b = infos[i].Bin;
                if (b.Tables == null || b.Tables.Count == 0)
                {
                    skipped.Add("[" + b.Name + "] has no tables (Tables is null or empty)");
                    continue;
                }
                int tooHigh = 0;
                foreach (TableData td in b.Tables)
                {
                    if (string.IsNullOrEmpty(td.TableName))
                    {
                        skipped.Add("[" + b.Name + "] table with empty TableName skipped");
                        continue;
                    }
                    if (string.IsNullOrEmpty(td.Address))
                    {
                        skipped.Add("[" + b.Name + "] " + td.TableName + ": empty Address");
                        continue;
                    }
                    uint addr;
                    string addrStr = td.Address.Trim();
                    if (addrStr.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) addrStr = addrStr.Substring(2);
                    if (!HexToUint(addrStr, out addr))
                    {
                        skipped.Add("[" + b.Name + "] " + td.TableName + ": cannot parse Address '" + td.Address + "'");
                        continue;
                    }
                    long fileAddr = (long)addr - opt.AddressBase;
                    bool ram = false;
                    if (fileAddr < 0 || fileAddr >= b.Buf.Length)
                    {
                        bool inRamWindow = (opt.RamLo == 0 && opt.RamHi == 0) || (addr >= opt.RamLo && addr < opt.RamHi);
                        if (!opt.IncludeRam || !inRamWindow)
                        {
                            tooHigh++;
                            if (tooHigh <= 3)
                                skipped.Add("[" + b.Name + "] " + td.TableName + ": Address " + addrStr + " is outside bin (base " + opt.AddressBase.ToString("X") + ", size " + b.Buf.Length.ToString("X") + ")");
                            continue;
                        }
                        ram = true;
                    }
                    List<Entry> list;
                    if (!groups.TryGetValue(td.TableName, out list))
                    {
                        list = new List<Entry>();
                        groups[td.TableName] = list;
                        names.Add(td.TableName);
                    }
                    Entry en = new Entry();
                    en.BinIdx = i;
                    en.Addr = addr;
                    en.Td = td;
                    en.Ram = ram;
                    list.Add(en);
                }
            }

            // RAM window: hits of RAM seeks only count inside it (stored in TableSeek.RamRange)
            if (opt.IncludeRam && opt.RamLo == 0 && opt.RamHi == 0)
            {
                long lo = long.MaxValue, hi = -1;
                foreach (List<Entry> l in groups.Values)
                    foreach (Entry en in l)
                        if (en.Ram)
                        {
                            if (en.Addr < lo) lo = en.Addr;
                            if (en.Addr > hi) hi = en.Addr;
                        }
                if (hi >= 0)
                {
                    opt.RamLo = lo & ~0xFFFFL;
                    opt.RamHi = (hi + 0x10000) & ~0xFFFFL;
                    skipped.Add("Info: RAM window 0x" + opt.RamLo.ToString("X8") + " - 0x" + opt.RamHi.ToString("X8") + " (set SeekGenOptions.RamLo / RamHi to override)");
                }
            }

            TableSeek[] results = new TableSeek[names.Count];
            string[] reasons = new string[names.Count];
            int done = 0;
            ParallelOptions po = new ParallelOptions();
            po.MaxDegreeOfParallelism = Environment.ProcessorCount;
            Parallel.For(0, names.Count, po, (idx, state) =>
            {
                if (opt.Cancel) { state.Stop(); return; }
                try
                {
                    string why;
                    results[idx] = BuildSeek(infos, groups[names[idx]], opt, out why);
                    reasons[idx] = why;
                }
                catch (Exception ex)
                {
                    reasons[idx] = "error: " + ex.Message;
                    System.Diagnostics.Debug.WriteLine("TableSeekGenerator " + names[idx] + ": " + ex.Message);
                }
                int d = Interlocked.Increment(ref done);
                if (opt.Progress != null) opt.Progress(d, names.Count, names[idx]);
            });

            failed = new List<string>();
            failed.AddRange(skipped);
            if (names.Count == 0)
                failed.Add("No usable tables found in " + infos.Count.ToString() + " bin(s); nothing to generate from");
            List<TableSeek> ret = new List<TableSeek>();
            for (int i = 0; i < names.Count; i++)
            {
                if (results[i] != null) ret.Add(results[i]);
                else failed.Add(names[i] + ": " + (reasons[i] ?? "not searched"));
            }
            return ret;
        }

        // Scans the bins (pointer indexes, base registers) and detects AddressBase / AddressOffset when not set
        private static List<BinInfo> Prepare(List<SeekExampleBin> bins, SeekGenOptions opt, List<string> skipped)
        {
            List<BinInfo> infos = new List<BinInfo>();
            foreach (SeekExampleBin b in bins)
            {
                BinInfo bi = new BinInfo();
                bi.Bin = b;
                for (int i = 0; i < b.Buf.Length; i++) bi.ByteFreq[b.Buf[i]]++;
                if (opt.TrySplitPointers)
                {
                    // Pointers that the code builds from lis / e_lis + low part, indexed by the address they build
                    bi.Split = SplitPointerScanner.Scan(b.Buf);
                    bi.SplitByPtr = new Dictionary<uint, List<SplitPtrOcc>>();
                    foreach (SplitPtrOcc o in bi.Split)
                    {
                        List<SplitPtrOcc> sl;
                        if (!bi.SplitByPtr.TryGetValue(o.Ptr, out sl))
                        {
                            sl = new List<SplitPtrOcc>();
                            bi.SplitByPtr[o.Ptr] = sl;
                        }
                        sl.Add(o);
                    }
                }
                if (opt.UseBaseRegisters)
                {
                    // d(r2) / d(r13) accesses, only when the startup code initializes the register
                    bi.Bases = BaseRegisterScanner.FindBases(b.Buf);
                    bi.SdaByPtr = new Dictionary<uint, List<SplitPtrOcc>>();
                    foreach (KeyValuePair<int, uint> kv in bi.Bases)
                    {
                        foreach (SplitPtrOcc o in BaseRegisterScanner.ScanUses(b.Buf, kv.Key, kv.Value))
                        {
                            List<SplitPtrOcc> sl;
                            if (!bi.SdaByPtr.TryGetValue(o.Ptr, out sl))
                            {
                                sl = new List<SplitPtrOcc>();
                                bi.SdaByPtr[o.Ptr] = sl;
                            }
                            sl.Add(o);
                        }
                    }
                }
                infos.Add(bi);
            }

            if (opt.UseBaseRegisters)
            {
                foreach (BinInfo bi in infos)
                {
                    if (bi.Bases == null || bi.Bases.Count == 0) continue;
                    StringBuilder sb = new StringBuilder();
                    foreach (KeyValuePair<int, uint> kv in bi.Bases.OrderBy(x => x.Key))
                        sb.Append(" r" + kv.Key.ToString() + "=0x" + kv.Value.ToString("X8"));
                    skipped.Add("Info: [" + bi.Bin.Name + "] base registers" + sb.ToString());
                }
            }

            if (opt.AddressBase == 0 && opt.AutoDetectBase)
            {
                // Window of the bin size that contains most table addresses. Maps and curves are calibration for sure,
                // so they decide when there are enough of them: a2l / i6l imports also have lots of RAM variables
                // whose addresses must not pull the base to the RAM.
                long maxSize = infos.Max(x => (long)x.Bin.Buf.Length);
                List<uint> all = new List<uint>();
                List<uint> maps = new List<uint>();
                foreach (BinInfo bi in infos)
                {
                    if (bi.Bin.Tables == null) continue;
                    foreach (TableData td in bi.Bin.Tables)
                    {
                        uint a;
                        if (!ParseAddr(td, out a)) continue;
                        all.Add(a);
                        if (td.Rows * td.Columns > 1) maps.Add(a);
                    }
                }
                List<uint> use = maps.Count >= 5 ? maps : all;
                if (use.Count > 0)
                {
                    long bestBase = 0;
                    int bestCnt = use.Count(a => a < maxSize);
                    foreach (long cand in use.Where(a => a >= maxSize).Select(a => (long)a & 0xFFF00000L).Distinct())
                    {
                        int c = use.Count(a => a >= cand && a < cand + maxSize);
                        if (c > bestCnt) { bestCnt = c; bestBase = cand; }
                    }
                    if (bestBase != 0)
                    {
                        opt.AddressBase = bestBase;
                        skipped.Add("Info: auto-detected AddressBase " + opt.AddressBase.ToString("X8") + " (" + bestCnt.ToString() + " of " + use.Count.ToString() + (use == maps ? " maps" : " tables") + " inside; override with SeekGenOptions.AddressBase)");
                    }
                }
            }

            // The table address in the database is not necessarily the address where the CPU sees the data, so the
            // pointer in the code can differ. Find the address space from the pointers that the known tables have in the
            // code; if that fails, from the platform's DtcSearch.xml patterns; finally from the lis/e_lis pointers alone.
            if (opt.AutoDetectCpuBase && opt.AddressOffset == 0)
            {
                List<List<SplitPtrOcc>> splitLists = new List<List<SplitPtrOcc>>();
                foreach (BinInfo sb in infos) splitLists.Add(sb.Split);
                AddressSpaceResult asr = AddressSpaceDetector.FromTables(bins, opt.AddressBase, splitLists);
                AddressSpaceResult dtc = null;
                if (opt.UseDtcSearchHints)
                {
                    dtc = AddressSpaceDetector.FromDtcSearch(bins, Upatcher.dtcSearchConfigs, splitLists);
                    skipped.Add("Info: DtcSearch.xml: " + dtc.Info);
                }
                if (!asr.Confident && dtc != null && dtc.Confident)
                {
                    asr = dtc;
                }
                else if (asr.Confident && dtc != null && dtc.Confident && dtc.CpuBase != asr.CpuBase)
                {
                    skipped.Add("Warning: CPU base from tables (0x" + asr.CpuBase.ToString("X8") + ") differs from DtcSearch.xml (0x" + dtc.CpuBase.ToString("X8") + "), using tables");
                }
                if (!asr.Confident)
                {
                    AddressSpaceResult code = AddressSpaceDetector.FromCode(infos[0].Bin.Buf);
                    if (code.Confident) asr = code;
                }
                if (asr.Confident)
                {
                    opt.AddressOffset = opt.AddressBase - asr.CpuBase;
                    string rel = opt.AddressOffset >= 0 ? "- 0x" + opt.AddressOffset.ToString("X") : "+ 0x" + (-opt.AddressOffset).ToString("X");
                    skipped.Add("Info: " + asr.Info + " [" + asr.Method + "]. Pointer in code = TableData.Address " + rel + ", TableSeek Offset " + (opt.AddressOffset - opt.AddressBase).ToString());
                }
                else
                {
                    skipped.Add("Info: CPU address base not detected (" + asr.Info + "). Assuming pointer in code = TableData.Address - AddressOffset (" + opt.AddressOffset.ToString("X") + "). Set SeekGenOptions.AddressOffset by hand if the search finds no pointers");
                }
            }
            return infos;
        }

        // ---------------------------------------------------------------------------------------------------------
        // Template mode: the loaded bin and its tables are the template. For every template table, patterns are
        // built around its pointer in the template bin and tested on the test bins:
        //  - test bin that knows the table (same TableName): the seek must find exactly its address
        //  - test bin without it: the seek must find an address, and for tables of 4+ elements the data there must
        //    look like the template's table (MinDataSimilarity)
        // The pattern that matches most test bins wins (then lowest hit number, then shortest). Results below 100 %
        // but at least MinMatchPct get " *xx%" in the name. All results, also failed ones, are in 'results'.
        // ---------------------------------------------------------------------------------------------------------
        public static List<TableSeek> GenerateFromTemplate(SeekExampleBin template, List<SeekExampleBin> testBins, SeekGenOptions opt,
            out List<TemplateSeekResult> results, out List<string> info)
        {
            if (opt == null) opt = new SeekGenOptions();
            info = new List<string>();
            results = new List<TemplateSeekResult>();
            List<SeekExampleBin> bins = new List<SeekExampleBin>();
            bins.Add(template);
            if (testBins != null)
            {
                // Normal test bins first, check bins (OS already seen) after them
                HashSet<string> osSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (!string.IsNullOrEmpty(template.Os)) osSeen.Add(template.Os.Trim());
                List<SeekExampleBin> checks = new List<SeekExampleBin>();
                foreach (SeekExampleBin b in testBins.Where(b => b != null && b.Buf != null))
                {
                    if (!string.IsNullOrEmpty(b.Os) && !osSeen.Add(b.Os.Trim())) checks.Add(b);
                    else bins.Add(b);
                }
                // Most different bins first: a wrong pattern is rejected after the first bin, which saves time
                // when there are many test bins. Similarity is also logged: a close OS revision tests little
                List<SeekExampleBin> prim = bins.Skip(1).ToList();
                Dictionary<SeekExampleBin, double> simOf = new Dictionary<SeekExampleBin, double>();
                HashSet<ulong> tHashes = BlockHashes(template.Buf, 2);
                foreach (SeekExampleBin b in prim.Concat(checks))
                {
                    simOf[b] = BinSimilarity(tHashes, b.Buf);
                    info.Add("Info: " + Path.GetFileName(b.Name ?? "") + (string.IsNullOrEmpty(b.Os) ? "" : " (OS " + b.Os + ")") + ": "
                        + ((int)Math.Round(simOf[b] * 100)).ToString() + " % same as template" + (checks.Contains(b) ? ", check bin" : ""));
                }
                prim = prim.OrderBy(b => simOf[b]).ToList();
                bins.RemoveRange(1, bins.Count - 1);
                bins.AddRange(prim);
                bins.AddRange(checks);
            }
            if (bins.Count < 2)
            {
                info.Add("No test bins");
                return new List<TableSeek>();
            }
            // 68k / CPU32: decode the template's instructions, so tables are found from the instructions that use them
            bool m68k = opt.Cpu68k == 1;
            bool vle = false;
            if (opt.Cpu68k < 0)
            {
                List<CpuGuess> g = CpuDetector.Identify(template.Buf);
                m68k = g.Count > 0 && g[0].Name.StartsWith("Motorola 68k") && g[0].Confidence > 0.2;
                vle = g.Count > 0 && g[0].Name.Contains("VLE");
                info.Add("Info: template CPU: " + (g.Count > 0 ? g[0].Name + " (confidence " + g[0].Confidence.ToString("0.00") + ")" : "unknown"));
            }
            // 68HC11: 64 kB address spaces with their own vectors (LT1: T-side and E-side stacked)
            List<Hc11Space> hcSpaces = opt.Cpu68k == 1 ? null : Hc11CodeMap.DetectSpaces(template.Buf);
            bool hc11 = hcSpaces != null;
            if (hc11)
            {
                m68k = false;
                vle = false;
                opt.AutoDetectBase = false;
                opt.AddressBase = 0;
                opt.AddressOffset = 0;
                info.Add("Info: 68HC11, " + hcSpaces.Count.ToString() + " address space" + (hcSpaces.Count > 1 ? "s" : "") + " (" + string.Join(", ", hcSpaces.Select(s => "file " + s.FileStart.ToString("X5") + " = CPU " + s.CpuBase.ToString("X4")).ToArray()) + ")");
            }
            if (m68k && opt.AddressBase == 0)
            {
                // 68k: file offset = CPU address. Do not guess a base: a list with mostly RAM variables ($FFxxxx)
                // would look like tables at a high base
                opt.AutoDetectBase = false;
                info.Add("Info: 68k: file offset = CPU address, AddressBase 0");
            }

            List<BinInfo> infos = Prepare(bins, opt, info);
            if (hc11)
            {
                // Table bytes of the template are not scanned for load instructions
                HashSet<int> tableBytes = new HashSet<int>();
                if (template.Tables != null)
                    foreach (TableData td in template.Tables)
                    {
                        uint a;
                        if (!ParseAddr(td, out a) || a >= template.Buf.Length) continue;
                        int sz = Math.Max(1, (int)td.Rows) * Math.Max(1, (int)td.Columns) * Math.Max(1, td.ElementSize());
                        for (int k = 0; k < sz && k < 0x2000; k++) tableBytes.Add((int)a + k);
                    }
                infos[0].TableAddrs = new HashSet<long>();
                if (template.Tables != null)
                    foreach (TableData td in template.Tables)
                    {
                        uint a;
                        if (ParseAddr(td, out a)) infos[0].TableAddrs.Add(a);
                    }
                for (int i = 0; i < infos.Count; i++)
                {
                    List<Hc11Space> sps = i == 0 ? hcSpaces : Hc11CodeMap.DetectSpaces(infos[i].Bin.Buf);
                    if (sps == null || sps.Count != hcSpaces.Count) { info.Add("Info: " + Path.GetFileName(infos[i].Bin.Name ?? "") + " has another 68HC11 layout"); continue; }
                    infos[i].Hc11Spaces = sps;
                    infos[i].Hc11Maps = new List<Hc11CodeMap>();
                    infos[i].Hc11ByPtr = new List<Dictionary<uint, List<SplitPtrOcc>>>();
                    foreach (Hc11Space sp in sps)
                    {
                        Hc11CodeMap cm = Hc11CodeMap.Build(infos[i].Bin.Buf, sp, i == 0 ? (Func<int, bool>)(p => tableBytes.Contains(p)) : null);
                        infos[i].Hc11Maps.Add(cm);
                        Dictionary<uint, List<SplitPtrOcc>> idx = new Dictionary<uint, List<SplitPtrOcc>>();
                        foreach (KeyValuePair<int, List<Hc11Ref>> kv in cm.Refs)
                        {
                            List<SplitPtrOcc> l = new List<SplitPtrOcc>();
                            foreach (Hc11Ref r in kv.Value.OrderBy(x => x.Flow ? 0 : 1))
                                l.Add(new SplitPtrOcc { Start = r.OperandPos, Off = new int[] { 0, 1 }, Geo = "HC11", Signed = false, Back = r.Back });
                            idx[(uint)kv.Key] = l;
                        }
                        infos[i].Hc11ByPtr.Add(idx);
                        if (i == 0)
                            info.Add("Info: 68HC11 space " + sp.FileStart.ToString("X5") + ": " + cm.Code.Count.ToString() + " instructions found by following the code, "
                                + cm.Refs.Count.ToString() + " data addresses used");
                    }
                }
            }
            int nCheck = 0;
            for (int i = 1; i < infos.Count; i++)
            {
                string os = (infos[i].Bin.Os ?? "").Trim();
                if (os.Length == 0) continue;
                for (int k = 0; k < i; k++)
                    if (infos[k].CheckOf < 0 && string.Equals((infos[k].Bin.Os ?? "").Trim(), os, StringComparison.OrdinalIgnoreCase))
                    {
                        infos[i].CheckOf = k;
                        nCheck++;
                        break;
                    }
            }
            if (nCheck > 0)
                info.Add("Info: " + nCheck.ToString() + " check bins (same OS as the template or another test bin, other calibration): the seek must give the same address there");
            if (infos.Count - 1 - nCheck == 0)
                info.Add("Info: all test bins have the template's OS: they only check the seeks, the patterns are not tested on other code");
            if (m68k)
            {
                // Calibration area = file range of the template's tables: the largest cluster of tables (gaps under
                // 16 kB). A few tables elsewhere (pointer lists in the boot area, constants in code) would otherwise
                // stretch it over the whole code, and code there would not be decoded.
                long dLo = long.MaxValue, dHi = 0;
                List<KeyValuePair<long, long>> spans = new List<KeyValuePair<long, long>>();
                if (template.Tables != null)
                    foreach (TableData td in template.Tables)
                    {
                        uint a;
                        if (!ParseAddr(td, out a)) continue;
                        long f = (long)a - opt.AddressBase;
                        if (f < 0 || f >= template.Buf.Length) continue;
                        long sz = (long)Math.Max(1, (int)td.Rows) * Math.Max(1, (int)td.Columns) * Math.Max(1, td.ElementSize());
                        spans.Add(new KeyValuePair<long, long>(f, f + sz));
                    }
                spans.Sort((x, y) => x.Key.CompareTo(y.Key));
                int bestCnt = 0;
                for (int i = 0; i < spans.Count; )
                {
                    long lo = spans[i].Key, hi = spans[i].Value;
                    int j = i + 1;
                    while (j < spans.Count && spans[j].Key - hi <= 0x4000) { hi = Math.Max(hi, spans[j].Value); j++; }
                    if (j - i > bestCnt) { bestCnt = j - i; dLo = lo; dHi = hi; }
                    i = j;
                }
                if (dLo != long.MaxValue && bestCnt < 16)
                {
                    // A few ROM addresses in a RAM list do not show where the calibration is
                    info.Add("Info: only " + bestCnt.ToString() + " template tables in the bin, calibration area not set");
                    dLo = long.MaxValue;
                }
                if (dLo == long.MaxValue) { dLo = 0; dHi = 0; }
                else if (bestCnt < spans.Count)
                    info.Add("Info: " + (spans.Count - bestCnt).ToString() + " template tables are outside the calibration area");
                infos[0].M68kByPtr = BuildM68kIndex(template.Buf, dLo, dHi);
                infos[0].M68kWByPtr = BuildM68kWordIndex(template.Buf, dLo, dHi);
                infos[0].CalLo = dLo;
                infos[0].CalHi = dHi;
                // Instruction boundaries from subroutines decoded from their start: the context before the
                // lookup is decoded backwards, and the tail of a longer instruction (2f 3c xxxx 8e 5a) can look like
                // an instruction of its own
                infos[0].CodeMap = M68kCodeMap.Build(template.Buf, dLo, dHi);
                infos[0].InsnStarts = new HashSet<int>();
                foreach (M68kFunction fn in infos[0].CodeMap.Funcs)
                    foreach (Insn ins in fn.Insns) infos[0].InsnStarts.Add(ins.Pos);
                info.Add("Info: calibration area 0x" + dLo.ToString("X") + " - 0x" + dHi.ToString("X") + " (not decoded as code)");
                infos[0].RawDwords = BuildRawIndex(template.Buf);
                info.Add("Info: 68k: " + infos[0].M68kByPtr.Count.ToString() + " different addresses used by instructions");
            }

            // Template tables
            List<Entry> entries = new List<Entry>();
            int hwSkipped = 0;
            HashSet<string> seen = new HashSet<string>();
            if (template.Tables != null)
            {
                foreach (TableData td in template.Tables)
                {
                    if (string.IsNullOrEmpty(td.TableName) || !seen.Add(td.TableName)) continue;
                    if (opt.OnlyTables != null && !opt.OnlyTables.Contains(td.TableName)) continue;
                    Entry en;
                    string why;
                    if (!Classify(td, 0, template.Buf.Length, opt, out en, out why))
                    {
                        TemplateSeekResult r = new TemplateSeekResult();
                        r.TableName = td.TableName;
                        r.Detail = why;
                        results.Add(r);
                        continue;
                    }
                    if (m68k && en.Ram && opt.FixedHardwareRegisters && (en.Addr & 0xFFFFFF) >= 0xFFF000) hwSkipped++;
                    entries.Add(en);
                }
            }
            if (hwSkipped > 0)
                info.Add("Info: " + hwSkipped.ToString() + " hardware registers (FFF000 and up): same address in every bin, a seek must find exactly that");

            // Known addresses in the test bins
            Dictionary<string, Entry>[] known = new Dictionary<string, Entry>[bins.Count];
            for (int i = 1; i < bins.Count; i++)
            {
                known[i] = new Dictionary<string, Entry>();
                if (bins[i].Tables == null) continue;
                foreach (TableData td in bins[i].Tables)
                {
                    Entry en;
                    string why;
                    if (string.IsNullOrEmpty(td.TableName) || known[i].ContainsKey(td.TableName)) continue;
                    if (Classify(td, i, bins[i].Buf.Length, opt, out en, out why)) known[i][td.TableName] = en;
                }
            }

            // Hardware registers: the address is known in every test bin (it is the same)
            if (m68k && opt.FixedHardwareRegisters)
                foreach (Entry e in entries)
                {
                    if (!e.Ram || (e.Addr & 0xFFFFFF) < 0xFFF000) continue;
                    for (int i = 1; i < bins.Count; i++)
                        if (!known[i].ContainsKey(e.Td.TableName))
                            known[i][e.Td.TableName] = new Entry { BinIdx = i, Addr = e.Addr, Td = e.Td, Ram = true };
                }

            if (opt.IncludeRam && opt.RamLo == 0 && opt.RamHi == 0)
            {
                List<Entry> ram = entries.Where(x => x.Ram).ToList();
                if (ram.Count > 0)
                {
                    opt.RamLo = ram.Min(x => (long)x.Addr) & ~0xFFFFL;
                    opt.RamHi = (ram.Max(x => (long)x.Addr) + 0x10000) & ~0xFFFFL;
                    info.Add("Info: RAM window 0x" + opt.RamLo.ToString("X8") + " - 0x" + opt.RamHi.ToString("X8"));
                }
            }

            TemplateSeekResult[] res = new TemplateSeekResult[entries.Count];
            int done = 0;
            opt.Phase = "Pass 1-2: searching tables";
            ParallelOptions po = new ParallelOptions();
            po.MaxDegreeOfParallelism = Environment.ProcessorCount;
            Parallel.For(0, entries.Count, po, (idx, state) =>
            {
                if (opt.Cancel) { state.Stop(); return; }
                try
                {
                    res[idx] = TemplateSeek(infos, entries[idx], known, opt, m68k, vle);
                }
                catch (Exception ex)
                {
                    res[idx] = new TemplateSeekResult { TableName = entries[idx].Td.TableName, Detail = "error: " + ex.Message };
                }
                int d = Interlocked.Increment(ref done);
                if (opt.Progress != null) opt.Progress(d, entries.Count, entries[idx].Td.TableName);
            });

            // Pass 3: hard tables (no seek, weak seek, data differs): addresses in the test bins from matched
            // subroutines, then the patterns are tested again against those addresses
            if (m68k && opt.SubroutineMatching && !opt.Cancel)
                SubroutinePass(res, entries, infos, known, opt, info, m68k, vle);
            opt.Phase = "Pass 4: block offsets, cross check";
            if (opt.Progress != null) opt.Progress(0, 1, "");

            // 68HC11: constants that are immediate values in the code
            if (infos[0].Hc11Maps != null && !opt.Cancel)
            {
                int ni = ImmediatePass(res, entries, infos, known, opt);
                if (ni > 0) info.Add("Info: " + ni.ToString() + " tables are immediate values in the code (seek with # on the value)");
            }
            // Pass 4 (last resort): tables without a good seek get the seek of a neighbour table in the same block
            if (opt.BlockOffsets)
            {
                int nb = BlockPass(res, entries, infos, opt);
                if (nb > 0) info.Add("Info: " + nb.ToString() + " tables use the seek of a neighbour table + offset (same block, last resort)");
            }
            int conflicts = CrossCheck(res, entries, infos, opt);
            if (conflicts > 0)
                info.Add("Info: " + conflicts.ToString() + " seeks dropped: in a test bin they give the same address as the seek of another table");

            List<TableSeek> ret = new List<TableSeek>();
            foreach (TemplateSeekResult r in res)
            {
                if (r == null) continue;
                results.Add(r);
                if (r.Seek != null && !r.Conflict && r.MatchPct >= opt.MinMatchPct)
                {
                    ret.Add(r.Seek);
                    if (r.AltSeek != null) ret.Add(r.AltSeek);      // Fallback, must come after the first one
                }
            }
            return ret;
        }

        // One way the code can reach a template table. Plans are tried in rank order: an instruction that uses the
        // address first, raw 32 bit values in data last. The hit count only decides between patterns of a plan.
        private class Plan
        {
            public string Kind;         // C4BE, C4LE, SPLIT, SDA, M68K
            public uint Ptr;            // Value that the code / data holds
            public int[] Jumps;         // +D jumps (pointer tables), null = direct
            public int StructOff;       // Table = final pointer + StructOff (added to TableSeek.Offset)
            public int Rank;
            public string Desc;
            // Length of the path from the code to the table: sum of the +D jumps + 32 per level (0 = direct).
            // The shortest path is the lookup the code really does; longer ones reach the table by coincidence
            public int Cost { get { if (Jumps == null) return 0; int c = 0; foreach (int j in Jumps) c += j + 32; return c; } }
        }

        // stage 0: instruction uses the address, 1: struct / array offset, 2: pointer tables, 3: raw 32 bit value.
        // Later stages are only built when the earlier ones did not give a perfect result (they are the slow ones)
        private const int PlanStages = 4;
        private static List<Plan> MakePlans(BinInfo bi0, uint target, bool ram, long winOff, SeekGenOptions opt, bool m68k, int stage)
        {
            List<Plan> plans = new List<Plan>();
            Func<string, uint, int[], int, int, string, bool> add = (kind, ptr, jumps, so, rank, desc) =>
            {
                if (plans.Count >= 16) return false;
                plans.Add(new Plan { Kind = kind, Ptr = ptr, Jumps = jumps, StructOff = so, Rank = stage, Desc = desc });
                return true;
            };
            if (bi0.Hc11Spaces != null)
            {
                // 68HC11: an instruction uses the table address, or a header 1-4 bytes before it (the lookup routine
                // reads the header: dimensions / scaling). Both are direct references, not last resort
                int si = bi0.Hc11Spaces.FindIndex(s => s.Contains((int)((long)target + winOff)));
                if (si < 0 || bi0.Hc11ByPtr == null) return plans;
                if (stage == 1 && opt.MaxIndirectDepth > 0)
                    AddIndirectHc11(bi0, si, target, opt, plans);
                if (stage == 3)
                {
                    // Member of an array: the code uses the array start and reads n,X (last resort, holds while
                    // the array keeps its layout). Nearest start first
                    int n3 = 0;
                    for (int d = 5; d <= 64 && n3 < 3 && target >= d; d++)
                    {
                        if (!bi0.Hc11ByPtr[si].ContainsKey(target - (uint)d)) continue;
                        if (!add("HC11:" + si.ToString(), target - (uint)d, null, d, 3, "array at " + (target - (uint)d).ToString("X4") + " + offset " + d.ToString())) break;
                        n3++;
                    }
                    return plans;
                }
                if (stage != 0) return plans;
                for (int k = 0; k <= 4; k++)
                {
                    if (target < k || !bi0.Hc11ByPtr[si].ContainsKey(target - (uint)k)) continue;
                    // A reference 1-4 bytes before the table that is the start of another table is not a header:
                    // it is that table, and the offset holds only while the two stay together (last resort)
                    bool prevTable = k > 0 && bi0.TableAddrs != null && bi0.TableAddrs.Contains((long)target - k + winOff);
                    if (!add("HC11:" + si.ToString(), target - (uint)k, null, k, 0, k == 0 ? "opcode" : (prevTable ? "opcode + offset " + k.ToString() + " (previous table)" : "opcode, header " + k.ToString() + " bytes"))) break;
                    if (prevTable) plans[plans.Count - 1].Rank = 3;
                }
                return plans;
            }
            Func<uint, bool> codeUses = v => bi0.M68kByPtr != null && bi0.M68kByPtr.ContainsKey(v);
            // Used as data by some instruction (not only as a jump table base)
            Func<uint, bool> dataUse = v =>
            {
                List<SplitPtrOcc> l;
                if (bi0.M68kByPtr == null || !bi0.M68kByPtr.TryGetValue(v, out l)) return false;
                foreach (SplitPtrOcc o in l)
                    if (!IsJumpTableUse(bi0.Bin.Buf, o.Start - o.Back)) return true;
                return false;
            };
            // +D reads the file at pointer + n. RAM variables too: lists in ROM (ETAS slew records, I/O tables)
            // hold their RAM address, and the code reaches them through the list
            bool indirectOk = m68k && winOff == 0 && opt.MaxIndirectDepth > 0;

            // Stage 0: an instruction uses the table address itself
            if (stage == 0)
            {
                if (m68k && codeUses(target)) add("M68K", target, null, 0, 0, "opcode");
                if (m68k && ram && bi0.M68kWByPtr != null && bi0.M68kWByPtr.ContainsKey(target)) add("M68KW", target, null, 0, 0, "opcode abs.w");
                if (opt.TrySplitPointers) add("SPLIT", target, null, 0, 0, "lis/addi");
                if (opt.UseBaseRegisters) add("SDA", target, null, 0, 0, "d(rN)");
            }

            // Stage 1: the address is stored in a pointer table, an instruction loads the table base -> +D jumps
            if (stage == 1 && indirectOk)
                AddIndirect(bi0, target, 0, opt, dataUse, add);

            // Stage 2: the 32 bit value anywhere (data or code)
            if (stage == 2)
            {
                add("C4BE", target, null, 0, 2, "32 bit value");
                if (opt.TryLittleEndian) add("C4LE", target, null, 0, 2, "32 bit value LE");
            }

            // Stage 3, last resort: the code uses the start of a struct / array and the table is at + offset.
            // Fails easily, because the data is not laid out the same way in every bin
            if (stage == 3 && m68k && !ram)
            {
                int found = 0;
                for (int d = 2; d <= opt.MaxStructOffset && found < 3; d += 2)
                {
                    if (target < (uint)d) break;
                    if (codeUses(target - (uint)d)) { add("M68K", target - (uint)d, null, d, 3, "opcode + offset " + d.ToString()); found++; }
                }
                if (indirectOk)
                {
                    for (int d = 2; d <= opt.MaxStructOffset && plans.Count < 16; d += 2)
                    {
                        if (target < (uint)d) break;
                        if (AddIndirect(bi0, target - (uint)d, d, opt, dataUse, add)) break;
                    }
                }
            }
            return plans;
        }

        // Pointer chains (indexed tables): the table address is stored in a pointer table / record array, whose
        // address is stored in another one, and so on; the code loads the first level. Searched from the table up,
        // shortest chain first: at every level the stored value is looked up, then a base 0..MaxPtrTableOffset bytes
        // before it (records can be any size, arrays can have a header) that an instruction uses as data, not as a
        // jump table. Result: code pattern @ + "+Dn" jumps from the first level down to the table.
        // 68HC11 pointer lists: the code loads a list base (LDX #list), adds an index (ASLB / ABX) and reads the
        // table address from the list (LDX 0,X). Transmission tables per mode / gear are reached this way, often
        // through two lists (mode -> list of gears -> table). The table address may point to a header 1-4 bytes
        // before the table. Jumps read 16 bit values; the jump value holds the space start (file = CPU + n)
        private static void AddIndirectHc11(BinInfo bi0, int si, uint target, SeekGenOptions opt, List<Plan> plans)
        {
            byte[] buf = bi0.Bin.Buf;
            Hc11Space sp = bi0.Hc11Spaces[si];
            Hc11CodeMap cm = bi0.Hc11Maps[si];
            Dictionary<uint, List<SplitPtrOcc>> refs = bi0.Hc11ByPtr[si];
            int spaceOff = sp.FileStart - sp.CpuBase;
            const int maxOff = 128;         // Index into one list (mode x gear lists of records reach 110 bytes)
            int depthMax = Math.Min(2, opt.MaxIndirectDepth);
            // Word value -> file positions of 16 bit values in data (not inside decoded instructions)
            Func<uint, List<int>> wordsOf = v =>
            {
                List<int> l = new List<int>();
                byte hi = (byte)(v >> 8), lo = (byte)v;
                int end = sp.FileStart + sp.Size - 1;
                for (int q = sp.FileStart + Math.Max(0, 0x2000 - sp.CpuBase); q < end && l.Count < 8; q++)
                    if (buf[q] == hi && buf[q + 1] == lo && !cm.CodeBytes.Contains(q) && !cm.CodeBytes.Contains(q + 1))
                        l.Add(q);
                return l;
            };
            // The list base is loaded into an index register: LDX # / LDY # (CE / 18 CE), or LDD # (CC) for an ADDD
            Func<uint, bool> listLoad = v =>
            {
                List<Hc11Ref> rl;
                if (!cm.Refs.TryGetValue((int)v, out rl)) return false;
                foreach (Hc11Ref r in rl)
                {
                    int op = buf[r.InsPos + r.Back - 1];
                    if (r.OperandPos == r.InsPos + r.Back && (op == 0xCE || op == 0xCC)) return true;
                }
                return false;
            };
            // Template tables in this space (CPU addresses): list entries point there, or to other lists nearby
            int tLo = int.MaxValue, tHi = -1;
            if (bi0.TableAddrs != null)
                foreach (long a in bi0.TableAddrs)
                    if (sp.Contains((int)a)) { tLo = Math.Min(tLo, sp.CpuOf((int)a)); tHi = Math.Max(tHi, sp.CpuOf((int)a)); }
            // A stored value is a list entry when other entries next to it also point to tables / lists (or are 0)
            Func<int, uint, bool> inList = (loc, value) =>
            {
                int good = 0;
                for (int d = -6; d <= 6; d += 2)
                {
                    int q = loc + d;
                    if (d == 0 || !sp.Contains(q) || !sp.Contains(q + 1)) continue;
                    int v = buf[q] << 8 | buf[q + 1];
                    if (v == 0 || (v >= tLo && v <= tHi) || Math.Abs(v - (int)value) <= 0x800) good++;
                }
                return good >= 2;
            };
            List<KeyValuePair<int, Plan>> found = new List<KeyValuePair<int, Plan>>();
            for (int k = 0; k <= 4; k++)
            {
                if (target < k) break;
                // A list entry that points to the start of another table is that table's pointer, not a header
                if (k > 0 && bi0.TableAddrs != null && bi0.TableAddrs.Contains((long)target - k + spaceOff)) continue;
                bool prevTable = false;
                List<KeyValuePair<uint, List<int>>> frontier = new List<KeyValuePair<uint, List<int>>>();
                frontier.Add(new KeyValuePair<uint, List<int>>(target - (uint)k, new List<int>()));
                HashSet<uint> visited = new HashSet<uint> { target - (uint)k };
                for (int depth = 1; depth <= depthMax && frontier.Count > 0; depth++)
                {
                    List<KeyValuePair<uint, List<int>>> next = new List<KeyValuePair<uint, List<int>>>();
                    foreach (KeyValuePair<uint, List<int>> fv in frontier)
                    {
                        foreach (int loc in wordsOf(fv.Key))
                        {
                            if (!inList(loc, fv.Key)) continue;
                            int cpuLoc = sp.CpuOf(loc);
                            for (int off = 0; off <= maxOff && cpuLoc - off >= 0x2000; off++)
                            {
                                uint b = (uint)(cpuLoc - off);
                                List<int> jumps = new List<int> { off };
                                jumps.AddRange(fv.Value);
                                if (refs.ContainsKey(b) && listLoad(b))
                                {
                                    int cost = jumps.Sum() + 32 * jumps.Count + k + (prevTable ? 1000 : 0) + ((off & 1) != 0 ? 4 : 0);
                                    string desc = "pointer list";
                                    foreach (int j in jumps) desc += " +W" + j.ToString();
                                    desc += k > 0 ? (prevTable ? " + offset " + k.ToString() + " (previous table)" : ", header " + k.ToString() + " bytes") : "";
                                    found.Add(new KeyValuePair<int, Plan>(cost, new Plan { Kind = "HC11:" + si.ToString(), Ptr = b, Jumps = jumps.Select(j => j + spaceOff).ToArray(), StructOff = k, Rank = prevTable ? 3 : 0, Desc = desc }));
                                }
                                if (depth < depthMax && visited.Add(b))
                                    next.Add(new KeyValuePair<uint, List<int>>(b, jumps));
                            }
                        }
                    }
                    // Next level only from list starts that are themselves stored as a pointer
                    frontier = next.Where(kv => wordsOf(kv.Key).Count > 0).OrderBy(kv => kv.Value.Sum()).Take(48).ToList();
                }
            }
            foreach (KeyValuePair<int, Plan> kv in found.OrderBy(x => x.Key).Take(12))
            {
                if (plans.Count >= 16) break;
                plans.Add(kv.Value);
            }
        }

        private static bool AddIndirect(BinInfo bi0, uint target, int structOff, SeekGenOptions opt,
            Func<uint, bool> dataUse, Func<string, uint, int[], int, int, string, bool> add)
        {
            if (bi0.RawDwords == null) return false;
            byte[] buf = bi0.Bin.Buf;
            // All chains up to MaxIndirectDepth are collected and tried cheapest first (cost = sum of the jump
            // offsets + 32 per level). Stopping at the first level with a code reference picked far bases: a table
            // base 400 bytes before the pointer reaches it too, but only in the template's layout. Real record arrays
            // use small offsets inside the record, even when that needs one more level.
            List<KeyValuePair<int, List<int>>> chains = new List<KeyValuePair<int, List<int>>>();
            List<uint> chainBase = new List<uint>();
            List<KeyValuePair<uint, List<int>>> frontier = new List<KeyValuePair<uint, List<int>>>();
            frontier.Add(new KeyValuePair<uint, List<int>>(target, new List<int>()));
            HashSet<uint> visited = new HashSet<uint>();
            visited.Add(target);
            for (int depth = 1; depth <= opt.MaxIndirectDepth; depth++)
            {
                List<KeyValuePair<uint, List<int>>> next = new List<KeyValuePair<uint, List<int>>>();
                foreach (KeyValuePair<uint, List<int>> fv in frontier)
                {
                    List<int> locs;
                    if (!bi0.RawDwords.TryGetValue(fv.Key, out locs)) continue;
                    foreach (int loc in locs.Take(8))
                    {
                        if ((loc & 1) != 0 || !LooksLikePointerTable(buf, loc)) continue;
                        // Regular record array (ETAS slew descriptors, I/O lists...): the entry can be far from the
                        // base the code uses, as long as every record between them has a pointer at the same place
                        int stride = RecordStride(buf, loc);
                        int maxOff = stride > 0 ? Math.Max(opt.MaxPtrTableOffset, opt.MaxRecordArrayOffset) : opt.MaxPtrTableOffset;
                        int firstBad = stride > 0 ? FirstNonRecord(buf, loc, stride, loc - maxOff) : loc;
                        for (int off = 0; off <= maxOff; off += 2)
                        {
                            long b = (long)loc - off;
                            if (b < 0) break;
                            if (off > opt.MaxPtrTableOffset && b <= firstBad) break;      // Outside the record array
                            List<int> jumps = new List<int>();
                            jumps.Add(off);
                            jumps.AddRange(fv.Value);
                            if (dataUse((uint)b))
                            {
                                int cost = 0;
                                foreach (int j in jumps) cost += j;
                                cost += 32 * jumps.Count;
                                chains.Add(new KeyValuePair<int, List<int>>(cost, jumps));
                                chainBase.Add((uint)b);
                            }
                            if (depth < opt.MaxIndirectDepth && bi0.RawDwords.ContainsKey((uint)b) && visited.Add((uint)b))
                                next.Add(new KeyValuePair<uint, List<int>>((uint)b, jumps));
                        }
                    }
                }
                // Cheapest continuations first, limited
                frontier = next.OrderBy(kv => kv.Value.Sum() + 32 * kv.Value.Count).Take(96).ToList();
                if (frontier.Count == 0) break;
            }
            if (chains.Count == 0) return false;
            // Cheapest 10, plus up to 6 one-level chains (code -> list base + record offset): cheap two-level chains
            // through an unrelated array would otherwise use up the limit before a long record list is tried
            List<int> sorted = Enumerable.Range(0, chains.Count).OrderBy(i => chains[i].Key).ToList();
            List<int> order = sorted.Take(10).ToList();
            order.AddRange(sorted.Skip(10).Where(i => chains[i].Value.Count == 1).Take(6));
            int added = 0;
            foreach (int i in order)
            {
                string desc = "pointer chain";
                foreach (int j in chains[i].Value) desc += " +D" + j.ToString();
                if (structOff > 0) desc += " + offset " + structOff.ToString();
                if (!add("M68K", chainBase[i], chains[i].Value.ToArray(), structOff, 1, desc)) break;
                if (++added >= 16) break;
            }
            return true;
        }

        // A stored pointer is believable when there are other pointers (inside the bin, even) next to it:
        // pointer tables and record arrays hold several. Filters values that only happen to be equal
        private static bool LooksLikePointerTable(byte[] buf, int loc)
        {
            for (int d = 4; d <= 24; d += 2)
            {
                foreach (int p in new int[] { loc - d, loc + d })
                {
                    if (p < 0 || p + 4 > buf.Length) continue;
                    uint v = (uint)(buf[p] << 24 | buf[p + 1] << 16 | buf[p + 2] << 8 | buf[p + 3]);
                    if (v >= 0x1000 && v < (uint)buf.Length && (v & 1) == 0) return true;
                    if ((v & 0xFFFF0000) == 0x00FF0000 || (v & 0xFFFF0000) == 0xFFFF0000) return true;     // RAM address (24 / 32 bit)
                }
            }
            return false;
        }

        // Record size of an array of records with a pointer at the same place in each (4..64 bytes), 0 = none.
        // Three records before the entry must have a pointer at the same place
        private static int RecordStride(byte[] buf, int loc)
        {
            for (int s = 4; s <= 64; s += 2)
            {
                bool ok = true;
                for (int k = 1; k <= 3 && ok; k++)
                    ok = LooksLikeStoredPtr(buf, loc - k * s);
                if (ok) return s;
            }
            return 0;
        }

        // Going back from loc by the record size: first place without a pointer (the array starts after it)
        private static int FirstNonRecord(byte[] buf, int loc, int stride, int limit)
        {
            int p = loc - stride;
            while (p >= limit && LooksLikeStoredPtr(buf, p)) p -= stride;
            return p;
        }

        private static bool LooksLikeStoredPtr(byte[] buf, int p)
        {
            if (p < 0 || p + 4 > buf.Length) return false;
            uint v = (uint)(buf[p] << 24 | buf[p + 1] << 16 | buf[p + 2] << 8 | buf[p + 3]);
            return (v >= 0x1000 && v < (uint)buf.Length) || (v & 0xFF000000) == 0xFF000000 || (v & 0xFFFF0000) == 0x00FF0000;
        }

        // 68k: instruction that loads a table base followed by jmp / jsr (An): a switch / case jump table,
        // its entries point to code, not to data
        private static bool IsJumpTableUse(byte[] buf, int insPos)
        {
            Insn ins = M68kDecoder.Decode(buf, insPos);
            if (ins == null) return false;
            int np = ins.Pos + ins.Length;
            if (np + 2 > buf.Length) return false;
            int op = buf[np] << 8 | buf[np + 1];
            return (op & 0xFFF8) == 0x4ED0 || (op & 0xFFF8) == 0x4E90;     // jmp (An) / jsr (An)
        }

        // One evaluated pattern
        private class Score
        {
            public string Pattern;
            public Pat Pat;
            public HitWindow Win;
            public Plan Plan;
            public int Hit;
            public int Matched;
            public int NotFound;        // Bins where the pattern is not found at all (counted only if Matched >= half)
            public bool[] Passed;       // Per bin: found the table
            public bool[] NF;           // Per bin: pattern not found at all
            public bool Unique;         // Every match gives the same address, in the template and in every test bin
            public int Dissimilar;      // Test bins where the data at the address does not look like the template's table
            public bool Generalized;    // Register fields / variable operands masked
            public int FixedBits;
            public List<string> Fails;

            // Ranking: most test bins, then not a "+ offset" plan (last resort), then unique (no hit count needed),
            // hit 1, earlier plan stage, generalized (survives register allocation changes), longer
            public bool BetterThan(Score o)
            {
                if (o == null) return true;
                // Bins without a wrong result first: a pattern that finds the table in 5 bins and nothing in 2
                // (table not in that OS) beats one that finds 6 and a wrong address in 1
                if (Matched + NotFound != o.Matched + o.NotFound) return Matched + NotFound > o.Matched + o.NotFound;
                if (Matched != o.Matched) return Matched > o.Matched;
                bool off = Plan.Rank >= 3, oOff = o.Plan.Rank >= 3;
                if (off != oOff) return !off;
                if (Unique != o.Unique) return Unique;
                if (Dissimilar != o.Dissimilar) return Dissimilar < o.Dissimilar;
                if ((Hit == 1) != (o.Hit == 1)) return Hit == 1;
                if (Plan.Rank != o.Plan.Rank) return Plan.Rank < o.Plan.Rank;
                // Pointer chains: the shortest path from the code wins over a longer pattern of a longer path
                if (Plan.Cost != o.Plan.Cost) return Plan.Cost < o.Plan.Cost;
                if (Generalized != o.Generalized) return Generalized;
                if (FixedBits != o.FixedBits) return FixedBits > o.FixedBits;
                return Hit < o.Hit;
            }
        }

        private static int PopCount(int m)
        {
            int c = 0;
            for (; m != 0; m >>= 1) c += m & 1;
            return c;
        }

        private static bool IsHard(TemplateSeekResult r, SeekGenOptions opt)
        {
            return r == null || r.Seek == null || r.MatchPct < 100 || r.LastResort || (r.Kind != null && r.Kind.Contains("data differs"));
        }

        // Pass 3 for hard tables: the template's code and each test bin's code are split into subroutines, matched
        // (SubroutineMatcher) and the address operands of matched instructions give template address -> test bin
        // address. Those become known addresses of the table in the test bins, and the table is searched again:
        // a pattern must now find exactly that address (no guessing from the data), and the known contexts let
        // the exact pattern variant wildcard the bytes that differ between the OS versions.
        // The new result replaces the old one only when it is better.
        private static void SubroutinePass(TemplateSeekResult[] res, List<Entry> entries, List<BinInfo> infos,
            Dictionary<string, Entry>[] known, SeekGenOptions opt, List<string> info, bool m68k, bool vle)
        {
            List<int> hard = new List<int>();
            for (int k = 0; k < res.Length; k++) if (IsHard(res[k], opt)) hard.Add(k);
            if (hard.Count == 0) return;
            BinInfo bi0 = infos[0];
            M68kCodeMap mt = bi0.CodeMap ?? M68kCodeMap.Build(bi0.Bin.Buf, bi0.CalLo, bi0.CalHi);
            Dictionary<uint, uint>[] maps = new Dictionary<uint, uint>[infos.Count];
            opt.Phase = "Pass 3: matching subroutines";
            for (int i = 1; i < infos.Count; i++)
            {
                if (opt.Cancel) return;
                if (opt.Progress != null) opt.Progress(i - 1, infos.Count - 1, Path.GetFileName(infos[i].Bin.Name ?? ""));
                M68kCodeMap mb = M68kCodeMap.Build(infos[i].Bin.Buf, bi0.CalLo, bi0.CalHi);
                SubroutineMatcher.Result r = SubroutineMatcher.Match(mt, mb);
                maps[i] = r.AddrMap;
                info.Add("Info: subroutines " + Path.GetFileName(infos[i].Bin.Name ?? "") + ": " + r.Matched.ToString() + " of " + r.TemplateFuncs.ToString()
                    + " matched (" + r.Exact.ToString() + " identical), " + r.Mapped.ToString() + " addresses mapped");
            }
            Dictionary<string, Entry>[] known2 = new Dictionary<string, Entry>[known.Length];
            for (int i = 1; i < known.Length; i++) known2[i] = known[i] != null ? new Dictionary<string, Entry>(known[i]) : new Dictionary<string, Entry>();
            List<int> todo = new List<int>();
            foreach (int k in hard)
            {
                Entry e = entries[k];
                uint key = SubroutineMatcher.Norm(e.Addr);
                bool any = false;
                for (int i = 1; i < infos.Count; i++)
                {
                    uint v;
                    if (maps[i] == null || known2[i].ContainsKey(e.Td.TableName) || !maps[i].TryGetValue(key, out v)) continue;
                    if (e.Addr != key) v |= e.Addr & 0xFF000000;          // Same form as the template's address
                    known2[i][e.Td.TableName] = new Entry { BinIdx = i, Addr = v, Td = e.Td, Ram = e.Ram };
                    any = true;
                }
                // Indexed tables (pointer chains): the code loads the base of the pointer table, an operand that the
                // matched subroutines map to the test bin. The same chain from there gives the table in that bin.
                // Shortest chain first: that is the lookup the code really does
                string chainNote = null;
                if (m68k && !e.Ram && opt.MaxIndirectDepth > 0)
                {
                    List<int> missing = new List<int>();
                    for (int i = 1; i < infos.Count; i++)
                        if (maps[i] != null && !known2[i].ContainsKey(e.Td.TableName)) missing.Add(i);
                    if (missing.Count > 0)
                    {
                        uint target = (uint)((long)e.Addr - opt.AddressOffset);
                        long baseOff = opt.AddressOffset - opt.AddressBase;
                        List<Plan> chains = MakePlans(bi0, target, false, baseOff, opt, true, 1).Where(pl => pl.Jumps != null && pl.Jumps.Length > 0).OrderBy(pl => pl.Cost).ToList();
                        foreach (int i in missing)
                        {
                            foreach (Plan pl in chains)
                            {
                                uint vb;
                                if (!maps[i].TryGetValue(SubroutineMatcher.Norm(pl.Ptr), out vb)) continue;
                                uint ptr = FollowChain(infos[i].Bin.Buf, vb, pl.Jumps);
                                if (ptr == uint.MaxValue) continue;
                                long a = (long)ptr + pl.StructOff + opt.AddressOffset;
                                long f = a - opt.AddressBase;
                                if (f < 0 || f >= infos[i].Bin.Buf.Length) continue;
                                if (bi0.CalHi > bi0.CalLo && (f < bi0.CalLo || f >= bi0.CalHi)) continue;      // Not in the calibration area: wrong path
                                // A short path (direct lookup: few levels, small offsets) is trusted; a long one only
                                // when the data there looks like the template's table (a long chain can end anywhere)
                                if (pl.Cost > MaxTrustedChainCost)
                                {
                                    int es = Math.Max(1, e.Td.ElementSize());
                                    int el = Math.Max(1, (int)e.Td.Rows) * Math.Max(1, (int)e.Td.Columns);
                                    double sim = Similarity(bi0.Bin.Buf, (long)e.Addr - opt.AddressBase, infos[i].Bin.Buf, f, es, el, bi0.Bin.MSB);
                                    if (sim < opt.MinDataSimilarity) continue;
                                }
                                known2[i][e.Td.TableName] = new Entry { BinIdx = i, Addr = (uint)a, Td = e.Td, Ram = false };
                                chainNote = (chainNote == null ? "" : chainNote + ", ") + BinName(infos[i], i) + " " + ((uint)a).ToString("X8") + " via " + pl.Desc;
                                any = true;
                                break;
                            }
                        }
                    }
                }
                if (any) todo.Add(k);
                Action<string> tr = Tracer(opt, e.Td.TableName);
                if (tr != null)
                {
                    tr("--- Pass 3, subroutine matching (table is hard: " + (res[k] == null || res[k].Seek == null ? "no seek" : res[k].Kind) + ")");
                    for (int i = 1; i < infos.Count; i++)
                    {
                        Entry kn;
                        tr("  " + BinName(infos[i], i) + ": " + (known2[i].TryGetValue(e.Td.TableName, out kn) ? "address " + kn.Addr.ToString("X8") + (known[i] != null && known[i].ContainsKey(e.Td.TableName) ? " (from its table list)" : " (from matched subroutines)") : "template address not used in matched subroutines"));
                    }
                    if (chainNote != null) tr("  same pointer chain from the matched subroutine: " + chainNote);
                    if (any) tr("  searching again with these addresses:");
                }
            }
            int better = 0, done = 0;
            opt.Phase = "Pass 3: searching hard tables again";
            ParallelOptions po = new ParallelOptions();
            po.MaxDegreeOfParallelism = Environment.ProcessorCount;
            Parallel.ForEach(todo, po, (k, state) =>
            {
                if (opt.Cancel) { state.Stop(); return; }
                int dn = Interlocked.Increment(ref done);
                if (opt.Progress != null) opt.Progress(dn, todo.Count, entries[k].Td.TableName);
                TemplateSeekResult n;
                try { n = TemplateSeek(infos, entries[k], known2, opt, m68k, vle); }
                catch { return; }
                TemplateSeekResult o = res[k];
                if (n == null || n.Seek == null || n.MatchPct < opt.MinMatchPct)
                {
                    Action<string> trn = Tracer(opt, entries[k].Td.TableName);
                    if (trn != null) trn("  pass 3: no usable seek with the subroutine addresses");
                    return;
                }
                bool take = o == null || o.Seek == null || n.MatchPct > o.MatchPct
                    || (o.LastResort && !n.LastResort)
                    || (n.MatchPct == o.MatchPct && n.LastResort == o.LastResort && o.Kind != null && o.Kind.Contains("data differs"));
                Action<string> trk = Tracer(opt, entries[k].Td.TableName);
                if (trk != null) trk("  pass 3 result " + (take ? "REPLACES the earlier seek: " : "is not better, the earlier seek stays: ") + (n.Kind ?? ""));
                if (take)
                {
                    n.Kind += ", subroutine checked";
                    res[k] = n;
                    Interlocked.Increment(ref better);
                }
            });
            info.Add("Info: subroutine matching: " + todo.Count.ToString() + " of " + hard.Count.ToString() + " hard tables got addresses in the test bins, "
                + better.ToString() + " got a better seek");
        }

        // Tables at different template addresses that still belong to one variable: bit fields of a word or long
        // (Var.Bit15 at FF1234, Var.Bit7 at FF1235) or a variable and its bit fields. The code reads the whole variable,
        // so in a test bin their seeks can find the same address; that is not a conflict.
        private static bool SameVariable(List<TemplateSeekResult> l, Dictionary<TemplateSeekResult, Entry> entryOf)
        {
            uint lo = uint.MaxValue, hi = 0;
            int maxSize = 1;
            bool anyBits = false;
            foreach (TemplateSeekResult r in l)
            {
                Entry e;
                if (!entryOf.TryGetValue(r, out e)) return false;
                string bm = (e.Td.BitMask ?? "").Trim();
                if (bm.Length > 0 && bm != "0") anyBits = true;
                int size = Math.Max(1, e.Td.ElementSize()) * Math.Max(1, (int)e.Td.Rows) * Math.Max(1, (int)e.Td.Columns);
                lo = Math.Min(lo, r.TemplateAddr);
                hi = Math.Max(hi, r.TemplateAddr);
                maxSize = Math.Max(maxSize, size);
            }
            if (!anyBits) return false;
            // All inside one variable: at most 4 bytes (long of bit fields), or inside the largest member
            return hi - lo < (uint)Math.Max(4, maxSize);
        }

        // Pass 4, last resort for tables that got no seek or only a weak one: tables usually come in blocks
        // (high / low, off / on, 1-2 / 2-3 / 3-4 ...) that keep their order in every OS. A neighbour table in the
        // same category, with a similar name, within MaxBlockDistance and with a good seek (unique, 100 %) gives:
        // neighbour's seek + (address difference) as Offset. Checked in every test bin:
        //  - the neighbour is found and the result stays in the calibration area
        //  - another good table of the block (if there is one) keeps the same distance to the neighbour, so the
        //    block has the same layout as in the template
        // A weak seek (hit count / offset plan) is replaced only when that second table confirmed the layout.
        // 68HC11: constants written into the code. The XDF points into an instruction (LDAA #$xx, CMPB #$xx,
        // LDD #$xxxx): the value is the immediate operand. The seek is the code around it with "#" on the
        // operand byte (TableSeek: the address is the position of the "#" byte). Only for tables without a seek
        private static int ImmediatePass(TemplateSeekResult[] res, List<Entry> entries, List<BinInfo> infos,
            Dictionary<string, Entry>[] known, SeekGenOptions opt)
        {
            BinInfo bi0 = infos[0];
            if (bi0.Hc11Maps == null) return 0;
            byte[] buf0 = bi0.Bin.Buf;
            int added = 0;
            for (int k = 0; k < res.Length; k++)
            {
                if (opt.Cancel) break;
                Entry e = entries[k];
                if (e.Ram || (res[k] != null && res[k].Seek != null && !res[k].LastResort && !res[k].Conflict && res[k].MatchPct >= opt.MinMatchPct)) continue;
                int a = (int)e.Addr;
                Hc11CodeMap cm = bi0.Hc11Maps.FirstOrDefault(m => m.Space.Contains(a));
                if (cm == null || !cm.CodeBytes.Contains(a)) continue;
                Hc11Insn ins = null;
                for (int s = a; s >= a - 4 && ins == null; s--)
                {
                    Hc11Insn c;
                    if (cm.Code.TryGetValue(s, out c) && s + c.Len > a) ins = c;
                }
                if (ins == null || (ins.Mode != Hc11Mode.IMM8 && ins.Mode != Hc11Mode.IMM16) || a < ins.Pos + ins.OpLen) continue;
                bool trace = opt.TraceTable != null && opt.TraceTable == e.Td.TableName;
                string best = null; int bestFrom = 0, bestMatched = 0, bestTested = 0, bestWrong = 0;
                string fails = "";
                foreach (int[] w in new[] { new[] { 6, 8 }, new[] { 10, 12 }, new[] { 16, 16 }, new[] { 24, 24 } })
                {
                    List<Hc11Insn> insns = cm.Around(buf0, ins.Pos, ins.Pos - w[0], ins.Pos + ins.Len + w[1]);
                    if (insns.Count == 0) continue;
                    int from = insns.Min(x => x.Pos), to = insns.Max(x => x.Pos + x.Len);
                    int L = to - from;
                    int[] masks = new int[L];
                    for (int j = 0; j < L; j++) masks[j] = 0xFF;
                    foreach (Hc11Insn x in insns) Hc11Decoder.ContextMasks(x, from, masks);
                    // The table's own bytes and other tables written into the code can be tuned: wildcards
                    for (int j = 0; j < L; j++)
                        if ((from + j >= ins.Pos + ins.OpLen && from + j < ins.Pos + ins.Len) || (bi0.TableAddrs != null && bi0.TableAddrs.Contains(from + j)))
                            masks[j] = 0;
                    int fixedBytes = masks.Count(m => m != 0);
                    if (fixedBytes < 6) continue;
                    int tPos = a - from;
                    List<int> t0 = FindMasked(buf0, buf0, from, masks, 2);
                    if (t0.Count != 1) { if (trace) opt.Trace("  immediate: " + L + " bytes, " + t0.Count + " hits in the template"); continue; }
                    int matched = 0, tested = 0, wrong = 0;
                    string f = "";
                    for (int i = 1; i < infos.Count; i++)
                    {
                        byte[] b = infos[i].Bin.Buf;
                        Entry kn = null;
                        bool hasKnown = known[i] != null && known[i].TryGetValue(e.Td.TableName, out kn) && !kn.Ram;
                        List<int> hits = FindMasked(b, buf0, from, masks, 2, b);
                        if (hits.Count == 0) { if (hasKnown) { tested++; wrong++; f += Path.GetFileName(infos[i].Bin.Name) + ": pattern not found; "; } continue; }
                        tested++;
                        if (hits.Count > 1) { wrong++; f += Path.GetFileName(infos[i].Bin.Name) + ": pattern found " + hits.Count + " times; "; continue; }
                        if (hasKnown && hits[0] + tPos != kn.Addr) { wrong++; f += Path.GetFileName(infos[i].Bin.Name) + ": gives " + (hits[0] + tPos).ToString("X") + ", table at " + kn.Addr.ToString("X") + "; "; continue; }
                        matched++;
                    }
                    if (trace) opt.Trace("  immediate: " + L + " bytes, " + matched + " of " + tested + " test bins");
                    if (best == null || matched * 1000 / Math.Max(1, tested) > bestMatched * 1000 / Math.Max(1, bestTested))
                    {
                        StringBuilder sb = new StringBuilder();
                        for (int j = 0; j < L; j++)
                        {
                            if (j > 0) sb.Append(' ');
                            if (j == tPos) sb.Append('#');
                            else if (masks[j] == 0) sb.Append('*');
                            else sb.Append(buf0[from + j].ToString("X2"));
                        }
                        best = sb.ToString(); bestFrom = from; bestMatched = matched; bestTested = tested; bestWrong = wrong; fails = f;
                    }
                    if (wrong == 0 && matched == tested) break;
                }
                if (best == null) continue;
                int pct = bestTested > 0 ? (int)Math.Floor(100.0 * bestMatched / bestTested) : 0;
                if (bestTested > 0 && pct < opt.MinMatchPct) continue;
                TableSeek ts = new TableSeek();
                ts.ImportTableData(e.Td);
                ts.SearchStr = best;
                ts.UseHit = "1";
                ts.MSB = true;
                ts.Offset = 0;
                ts.OriginFile = "generated";
                res[k] = new TemplateSeekResult
                {
                    TableName = e.Td.TableName, Seek = ts, Matched = bestMatched, Tested = bestTested, MatchPct = bestTested > 0 ? pct : 100,
                    Kind = "immediate value in code (" + ins.Mnem + " #)", Detail = fails.Length > 0 ? fails.TrimEnd(' ', ';') : null,
                    TemplateAddr = e.Addr, Trust = 0
                };
                added++;
            }
            return added;
        }

        // Masked pattern (template bytes at "from") in buf: positions of matches, at most max
        private static List<int> FindMasked(byte[] buf, byte[] tBuf, int from, int[] masks, int max, byte[] unused = null)
        {
            List<int> hits = new List<int>();
            int L = masks.Length;
            int first = Array.FindIndex(masks, m => m == 0xFF);
            if (first < 0) return hits;
            byte anchor = tBuf[from + first];
            for (int p = first; p <= buf.Length - L + first; p++)
            {
                if (buf[p] != anchor) continue;
                int s = p - first;
                bool ok = true;
                for (int j = 0; j < L && ok; j++)
                    if (masks[j] != 0 && (buf[s + j] & masks[j]) != (tBuf[from + j] & masks[j])) ok = false;
                if (ok) { hits.Add(s); if (hits.Count >= max) break; }
            }
            return hits;
        }

        private static int BlockPass(TemplateSeekResult[] res, List<Entry> entries, List<BinInfo> infos, SeekGenOptions opt)
        {
            BinInfo bi0 = infos[0];
            List<int> good = new List<int>();
            for (int k = 0; k < res.Length; k++)
            {
                TemplateSeekResult g = res[k];
                if (g != null && g.Seek != null && g.PatObj != null && !g.LastResort && !g.Conflict && !entries[k].Ram && g.MatchPct == 100)
                    good.Add(k);
            }
            good.Sort((x, y) => res[x].TemplateAddr.CompareTo(res[y].TemplateAddr));
            uint[] gAddr = good.Select(k => res[k].TemplateAddr).ToArray();
            int added = 0;
            for (int k = 0; k < res.Length; k++)
            {
                TemplateSeekResult r = res[k];
                if (r == null || entries[k].Ram) continue;
                bool weak = r.Seek == null || r.MatchPct < opt.MinMatchPct || r.LastResort;
                if (!weak) continue;
                uint target = entries[k].Addr;
                string cat = entries[k].Td.Category ?? "";
                // Neighbours by distance
                int pos = Array.BinarySearch(gAddr, target);
                if (pos < 0) pos = ~pos;
                List<int> near = new List<int>();
                for (int lo = pos - 1, hi = pos; lo >= 0 || hi < gAddr.Length; )
                {
                    long dl = lo >= 0 ? (long)target - gAddr[lo] : long.MaxValue;
                    long dh = hi < gAddr.Length ? (long)gAddr[hi] - target : long.MaxValue;
                    if (Math.Min(dl, dh) > opt.MaxBlockDistance) break;
                    if (dl <= dh) { near.Add(good[lo]); lo--; } else { near.Add(good[hi]); hi++; }
                }
                near = near.Where(n => string.Equals(entries[n].Td.Category ?? "", cat, StringComparison.OrdinalIgnoreCase)).ToList();
                // Similar name: any good table within the distance (when many neighbours are good, the one with the
                // similar name can be farther than the nearest six); layout check: the nearest ones
                List<int> similar = near.Where(n => NamesSimilar(entries[n].Td.TableName, entries[k].Td.TableName)).ToList();
                if (near.Count > 6) near = near.Take(6).ToList();
                Action<string> tr = Tracer(opt, entries[k].Td.TableName);
                if (tr != null)
                {
                    tr("--- Pass 4, block offset (table has " + (r.Seek == null ? "no seek" : "a weak seek: " + r.Kind) + ")");
                    tr("  good tables within " + opt.MaxBlockDistance.ToString("X") + " bytes, same category: " + (near.Count == 0 ? "none" : string.Join(", ", near.Select(n => entries[n].Td.TableName + " " + entries[n].Addr.ToString("X")).ToArray())));
                    tr("  with a similar name: " + (similar.Count == 0 ? "none (block offset not used)" : string.Join(", ", similar.Select(n => entries[n].Td.TableName).ToArray())));
                    if (opt.OnlyTables != null) tr("  (single table test: the neighbours are not searched, so this pass can not work here; it runs in the full generation)");
                }
                if (similar.Count == 0) continue;
                int a = similar[0];
                TemplateSeekResult anc = res[a];
                long delta = (long)target - anc.TemplateAddr;
                // Second table of the block for the layout check: another good one nearby
                int chk = -1;
                // (not much farther from this table than the neighbour: a far one can be in another block)
                foreach (int n in near)
                    if (n != a && Math.Abs((long)entries[n].Addr - target) <= 2 * Math.Abs(delta)) { chk = n; break; }
                bool ok = true, confirmed = chk >= 0;
                int found = 0, primaries = 0;
                for (int i = 1; i < infos.Count && ok; i++)
                {
                    if (infos[i].CheckOf < 0) primaries++;
                    uint pa = PtrAtHit(infos[i], (Pat)anc.PatObj, anc.Msb, (HitWindow)anc.WinObj, anc.HitNo);
                    if (pa == uint.MaxValue) continue;          // Neighbour (block) not in this bin
                    long addr = (long)pa + anc.StructOff + anc.BaseOff + delta;
                    if (bi0.CalHi > bi0.CalLo && target >= bi0.CalLo && target < bi0.CalHi)
                    {
                        long margin = Math.Max(0x2000, (bi0.CalHi - bi0.CalLo) / 8);
                        if (addr < bi0.CalLo - margin || addr >= bi0.CalHi + margin) { ok = false; break; }
                    }
                    if (chk >= 0)
                    {
                        TemplateSeekResult c = res[chk];
                        uint pc = PtrAtHit(infos[i], (Pat)c.PatObj, c.Msb, (HitWindow)c.WinObj, c.HitNo);
                        if (pc != uint.MaxValue && ((long)pc + c.StructOff + c.BaseOff) - ((long)pa + anc.StructOff + anc.BaseOff) != (long)c.TemplateAddr - anc.TemplateAddr)
                            ok = false;     // Block layout differs in this bin
                    }
                    if (infos[i].CheckOf < 0) found++;
                }
                if (tr != null) tr("  neighbour " + anc.TableName + " + " + delta.ToString() + (chk >= 0 ? ", layout check with " + res[chk].TableName : ", no second table for the layout check")
                    + ": " + (!ok ? "REJECTED (outside calibration area or layout differs in a bin)" : found == 0 ? "neighbour not found in any test bin" : (r.Seek != null && r.MatchPct >= opt.MinMatchPct && !confirmed) ? "not used, layout not confirmed and the weak seek stays" : "USED"));
                if (!ok || found == 0) continue;
                if (r.Seek != null && r.MatchPct >= opt.MinMatchPct && !confirmed) continue;   // Keep the weak seek: nothing better
                TableSeek ts = new TableSeek();
                ts.ImportTableData(entries[k].Td);
                ts.SearchStr = anc.Seek.SearchStr;
                ts.UseHit = anc.Seek.UseHit;
                ts.MSB = anc.Seek.MSB;
                ts.SignedOffset = anc.Seek.SignedOffset;
                ts.BaseReg = anc.Seek.BaseReg;
                ts.AbsWord = anc.Seek.AbsWord;
                ts.AddressMask = anc.Seek.AddressMask;
                ts.Offset = anc.Seek.Offset + delta;
                ts.OriginFile = "generated";
                r.Seek = ts;
                r.AltSeek = null;
                r.Matched = found;
                r.MatchPct = 100;
                r.Kind = "block: " + anc.TableName + (delta >= 0 ? " +" : " ") + delta.ToString() + (confirmed ? ", layout checked with " + res[chk].TableName : "") + " (last resort)";
                r.Detail = "seek of " + anc.TableName + " (" + anc.Kind + ") + offset " + delta.ToString();
                r.PatObj = anc.PatObj;
                r.WinObj = anc.WinObj;
                r.HitNo = anc.HitNo;
                r.Msb = anc.Msb;
                r.StructOff = anc.StructOff + delta;
                r.BaseOff = anc.BaseOff;
                r.TemplateAddr = target;
                r.LastResort = true;
                r.Trust = 8;
                added++;
            }
            return added;
        }

        // Names of the same block: same words when the numbers are left out (KE_2_1_Detent / KE_3_2_Detent,
        // ..._High / ..._Low and similar pairs count as the same word)
        private static bool NamesSimilar(string a, string b)
        {
            Func<string, HashSet<string>> words = s =>
            {
                HashSet<string> h = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string w in (s ?? "").Split('_', ' ', '.'))
                {
                    if (w.Length == 0 || w.All(char.IsDigit)) continue;
                    string x = w.ToLowerInvariant();
                    if (x == "high" || x == "low" || x == "hi" || x == "lo" || x == "on" || x == "off" || x == "min" || x == "max" || x == "upper" || x == "lower") x = "#pair";
                    h.Add(x);
                }
                return h;
            };
            HashSet<string> wa = words(a), wb = words(b);
            if (wa.Count == 0 || wb.Count == 0) return false;
            int common = wa.Count(w => wb.Contains(w));
            return common * 2 >= Math.Max(wa.Count, wb.Count) + 1 || (common == wa.Count && common == wb.Count);
        }

        // Two tables at different addresses in the template can not be at the same address in a test bin.
        // When that happens at least one of the seeks follows the wrong code. If only one of them is a good seek
        // The seek with the most reliable kind (direct opcode > pointer chain > 32 bit value > last resort) is kept
        // when it is the only one of that kind, otherwise all of them are dropped.
        private static int CrossCheck(TemplateSeekResult[] res, List<Entry> entries, List<BinInfo> infos, SeekGenOptions opt)
        {
            Dictionary<TemplateSeekResult, Entry> entryOf = new Dictionary<TemplateSeekResult, Entry>();
            for (int k = 0; k < res.Length; k++) if (res[k] != null) entryOf[res[k]] = entries[k];
            int dropped = 0;
            for (int i = 1; i < infos.Count; i++)
            {
                Dictionary<long, List<TemplateSeekResult>> byAddr = new Dictionary<long, List<TemplateSeekResult>>();
                foreach (TemplateSeekResult r in res)
                {
                    if (r == null || r.Seek == null || r.PatObj == null || r.MatchPct < opt.MinMatchPct) continue;
                    uint ptr = PtrAtHit(infos[i], (Pat)r.PatObj, r.Msb, (HitWindow)r.WinObj, r.HitNo);
                    if (ptr == uint.MaxValue) continue;
                    long key = (long)ptr + r.StructOff + r.BaseOff + (r.Seek.Ram ? (1L << 40) : 0);
                    List<TemplateSeekResult> l;
                    if (!byAddr.TryGetValue(key, out l)) byAddr[key] = l = new List<TemplateSeekResult>();
                    l.Add(r);
                }
                string bn = Path.GetFileName(infos[i].Bin.Name ?? ("bin " + i.ToString()));
                foreach (KeyValuePair<long, List<TemplateSeekResult>> kv in byAddr)
                {
                    List<TemplateSeekResult> l = kv.Value;
                    if (l.Count < 2) continue;
                    HashSet<uint> tAddr = new HashSet<uint>();
                    foreach (TemplateSeekResult r in l) tAddr.Add(r.TemplateAddr);
                    if (tAddr.Count < 2) continue;      // Same table / bit fields of the same variable
                    if (SameVariable(l, entryOf)) continue;
                    int bestTrust = int.MaxValue;
                    foreach (TemplateSeekResult r in l) bestTrust = Math.Min(bestTrust, r.Trust);
                    HashSet<uint> goodAddr = new HashSet<uint>();
                    foreach (TemplateSeekResult r in l) if (r.Trust == bestTrust) goodAddr.Add(r.TemplateAddr);
                    foreach (TemplateSeekResult r in l)
                    {
                        if (goodAddr.Count == 1 && r.Trust == bestTrust && bestTrust < 9) continue;
                        if (r.Conflict) continue;
                        r.Conflict = true;
                        dropped++;
                        List<string> other = new List<string>();
                        foreach (TemplateSeekResult o in l) if (o.TemplateAddr != r.TemplateAddr && other.Count < 3) other.Add(o.TableName);
                        r.Kind += ", conflict";
                        r.Detail = (string.IsNullOrEmpty(r.Detail) ? "" : r.Detail + "; ") + bn + ": same address " + (kv.Key & 0xFFFFFFFFFFL).ToString("X") + " as " + string.Join(", ", other.ToArray());
                    }
                }
            }
            return dropped;
        }

        // Template table -> best seek
        private static TemplateSeekResult TemplateSeek(List<BinInfo> infos, Entry entry, Dictionary<string, Entry>[] known, SeekGenOptions opt, bool m68k, bool vle)
        {
            TemplateSeekResult res = new TemplateSeekResult();
            res.TableName = entry.Td.TableName;
            int tested = 0;
            for (int i = 1; i < infos.Count; i++) if (infos[i].CheckOf < 0) tested++;
            if (tested == 0) tested = 1;            // Only check bins: the template counts as the tested bin
            res.Tested = tested;
            BinInfo bi0 = infos[0];
            byte[] buf0 = bi0.Bin.Buf;
            uint target = entry.Ram ? entry.Addr : (uint)((long)entry.Addr - opt.AddressOffset);
            if (m68k && entry.Ram) target &= 0xFFFFFF;      // CPU32: 24 bit address bus
            long baseOff = entry.Ram ? 0 : opt.AddressOffset - opt.AddressBase;
            int hcSpace = -1;
            if (bi0.Hc11Spaces != null)
            {
                // 68HC11: the pointer is the CPU address in the table's 64 kB space
                hcSpace = bi0.Hc11Spaces.FindIndex(s => s.Contains((int)entry.Addr));
                if (hcSpace >= 0)
                {
                    Hc11Space sp = bi0.Hc11Spaces[hcSpace];
                    target = (uint)sp.CpuOf((int)entry.Addr);
                    baseOff = sp.FileStart - sp.CpuBase;
                }
            }

            // Test bins that know the table: their pointer, for exact checking and for comparing the code around it
            uint[] knownPtr = new uint[infos.Count];
            bool[] hasKnown = new bool[infos.Count];
            for (int i = 1; i < infos.Count; i++)
            {
                Entry k;
                if (known[i] != null && known[i].TryGetValue(entry.Td.TableName, out k) && k.Ram == entry.Ram)
                {
                    hasKnown[i] = true;
                    knownPtr[i] = k.Ram ? k.Addr : (uint)((long)k.Addr - opt.AddressOffset - (hcSpace >= 0 ? baseOff : 0));
                }
            }

            Action<string> tr = Tracer(opt, entry.Td.TableName);
            if (tr != null)
            {
                tr("=== " + entry.Td.TableName + "  address " + entry.Addr.ToString("X8") + (entry.Ram ? " (RAM)" : "") + ", " + entry.Td.Rows.ToString() + " x " + entry.Td.Columns.ToString()
                    + ", element " + entry.Td.ElementSize().ToString() + " bytes, category " + (entry.Td.Category ?? ""));
                tr("Template: " + BinName(bi0, 0) + (bi0.CalHi > bi0.CalLo ? ", calibration area " + bi0.CalLo.ToString("X") + "-" + bi0.CalHi.ToString("X") : ""));
                if (!entry.Ram && entry.Addr < buf0.Length)
                {
                    int n = (int)Math.Min(64, buf0.Length - entry.Addr);
                    tr("Template data at " + entry.Addr.ToString("X") + ": " + BitConverter.ToString(buf0, (int)entry.Addr, n).Replace("-", " ") + (n == 64 ? " ..." : "")
                        + "   (8 bytes before: " + (entry.Addr >= 8 ? BitConverter.ToString(buf0, (int)entry.Addr - 8, 8).Replace("-", " ") : "") + ")");
                }
                for (int i = 1; i < infos.Count; i++)
                    tr("Test bin " + i.ToString() + ": " + BinName(infos[i], i) + (infos[i].CheckOf >= 0 ? " (check bin of " + BinName(infos[infos[i].CheckOf], infos[i].CheckOf) + ")" : "")
                        + (hasKnown[i] ? ", table known at " + knownPtr[i].ToString("X8") : ", table address not known"));
            }

            // Template table data, for similarity check in test bins that do not know the table
            int elemSize = Math.Max(1, entry.Td.ElementSize());
            int elems = Math.Max(1, (int)entry.Td.Rows) * Math.Max(1, (int)entry.Td.Columns);
            long tFile = (long)entry.Addr - opt.AddressBase;
            ICollection<int> baseRegs = bi0.Bases != null ? (ICollection<int>)bi0.Bases.Keys : new List<int>();

            int pre = opt.MaxPre, post = opt.MaxPost;
            Score best = null;
            List<Score> clean = new List<Score>();      // Candidates without a wrong result in any bin
            int evaluated = 0;
            bool pointerSeen = false;

            for (int stage = 0; stage < PlanStages; stage++)
            {
                // A perfect result (all bins, unique, hit 1, no offset) can not be beaten by a later stage
                if (best != null && best.Matched == tested && best.Unique && best.Dissimilar == 0 && best.Hit == 1 && best.Plan.Rank < 3) break;
                List<Plan> plans = MakePlans(bi0, target, entry.Ram, baseOff, opt, m68k, stage);
                if (tr != null) tr("--- Stage " + stage.ToString() + ": " + plans.Count.ToString() + " plans" + (best != null ? " (best so far: " + best.Plan.Desc + ", " + best.Matched.ToString() + "/" + tested.ToString() + ")" : ""));
                foreach (Plan plan in plans)
                {
                    string kind = plan.Kind;
                    bool msb = kind != "C4LE";
                    List<Occ> occ0 = GetOccurrences(bi0, kind, plan.Ptr, opt);
                    if (tr != null)
                    {
                        string refs = string.Join(", ", occ0.Take(8).Select(o => (o.Start - o.Back).ToString("X") + (m68k && o.Back > 0 ? " " + InsnName(buf0, o.Start - o.Back) + (bi0.InsnStarts != null && !o.InCode ? " (not in decoded code)" : "") : "")).ToArray());
                        tr("Plan " + plan.Desc + " [" + kind + "], pointer " + plan.Ptr.ToString("X8") + (plan.StructOff != 0 ? ", struct offset " + plan.StructOff.ToString() : "")
                            + ": " + occ0.Count.ToString() + " references in template" + (occ0.Count > 0 ? " (" + refs + (occ0.Count > 8 ? ", ..." : "") + ")" : ""));
                        // Code around the first references, for reading the log (and for an AI assistant)
                        foreach (Occ o in occ0.Take(3))
                            foreach (string line in CodeAround(bi0, kind, o, m68k, vle))
                                tr("    | " + line);
                    }
                    if (occ0.Count == 0) continue;
                    pointerSeen = true;

                    HitWindow win = new HitWindow();
                    win.Ram = entry.Ram;
                    win.Off = baseOff + plan.StructOff;
                    win.Lo = opt.RamLo;
                    win.Hi = opt.RamHi;
                    uint want = plan.Jumps == null ? plan.Ptr : target - (uint)plan.StructOff;

                    // Code around the pointer in the test bins that know the table (direct plans only)
                    List<Occ>[] occK = new List<Occ>[infos.Count];
                    if (plan.Jumps == null)
                        for (int i = 1; i < infos.Count; i++)
                            if (hasKnown[i]) occK[i] = GetOccurrences(infos[i], kind, knownPtr[i] - (uint)plan.StructOff, opt);

                    int tried = 0;
                    foreach (Occ o0 in occ0)
                    {
                        if (plan.Jumps != null && o0.Back > 0 && hcSpace < 0 && IsJumpTableUse(buf0, o0.Start - o0.Back)) continue;
                        // 68HC11 list: only the instruction that loads the list base (LDX # / LDY # / LDD #)
                        if (plan.Jumps != null && hcSpace >= 0 && (o0.Back == 0 || (buf0[o0.Start - 1] != 0xCE && buf0[o0.Start - 1] != 0xCC))) continue;    // Switch / case, not data
                        if (++tried > opt.MaxStartOccurrences) break;
                        int span = o0.Off[o0.Off.Length - 1] + 1;
                        int L = pre + span + post;
                        int wFrom = o0.Start - pre;              // Buffer position of window index 0
                        bool[] isAddr = new bool[L];
                        foreach (int x in o0.Off) isAddr[pre + x] = true;
                        int[] ref0 = Context(buf0, o0.Start, pre, L);

                        // Exact variant: template bytes, minus bytes that differ in test bins that know the table
                        int[] exact = new int[L];
                        for (int j = 0; j < L; j++) exact[j] = ref0[j] >= 0 ? 0xFF : 0;
                        for (int i = 1; i < infos.Count; i++)
                        {
                            if (occK[i] == null || occK[i].Count == 0) continue;
                            int[] bestCtx = null;
                            int bestSc = -1;
                            foreach (Occ q in occK[i])
                            {
                                if (q.Geo != o0.Geo || q.Signed != o0.Signed) continue;
                                int[] c = Context(infos[i].Bin.Buf, q.Start, pre, L);
                                int sc = 0;
                                for (int j = 0; j < L; j++)
                                    if (!isAddr[j] && c[j] >= 0 && c[j] == ref0[j]) sc++;
                                if (sc > bestSc) { bestSc = sc; bestCtx = c; }
                            }
                            if (bestCtx == null) continue;
                            for (int j = 0; j < L; j++)
                                if (!isAddr[j] && (bestCtx[j] < 0 || bestCtx[j] != ref0[j])) exact[j] = 0;
                        }

                        // Instructions around the lookup: pattern edges on instruction boundaries, and the generalized
                        // variant masks register fields, other addresses and branch targets
                        int insStart = -1;      // Start of the instruction that holds the address
                        List<int> starts = new List<int>(), ends = new List<int>();
                        int[] gen = (int[])exact.Clone();
                        bool decoded = false;
                        if (m68k && o0.Back > 0)
                        {
                            insStart = o0.Start - o0.Back;
                            List<Insn> insns = M68kDecoder.DecodeAround(buf0, insStart, wFrom, wFrom + L, bi0.InsnStarts);
                            int[] m = new int[L];
                            for (int j = 0; j < L; j++) m[j] = 0xFF;
                            M68kDecoder.ContextMasks(buf0, insns, wFrom, m, o0.Start);
                            for (int j = 0; j < L; j++) gen[j] &= m[j];
                            foreach (Insn ins in insns) { starts.Add(ins.Pos); ends.Add(ins.Pos + ins.Length); }
                            decoded = insns.Count > 0;
                        }
                        else if (kind.StartsWith("HC11:") && o0.Back > 0)
                        {
                            Hc11CodeMap cm = bi0.Hc11Maps[int.Parse(kind.Substring(5))];
                            insStart = o0.Start - o0.Back;
                            List<Hc11Insn> insns = cm.Around(buf0, insStart, wFrom, wFrom + L);
                            int[] m = new int[L];
                            for (int j = 0; j < L; j++) m[j] = 0xFF;
                            foreach (Hc11Insn ins in insns) Hc11Decoder.ContextMasks(ins, wFrom, m);
                            for (int j = 0; j < L; j++) gen[j] &= m[j];
                            foreach (Hc11Insn ins in insns) { starts.Add(ins.Pos); ends.Add(ins.Pos + ins.Len); }
                            decoded = insns.Count > 0;
                        }
                        else if (!m68k && (kind == "SPLIT" || kind == "SDA"))
                        {
                            bool v = o0.Geo.StartsWith("V") || (kind == "SDA" && vle);
                            insStart = o0.Start - (o0.Geo.StartsWith("V") ? 3 : 2);
                            List<int[]> insns = PpcDecoder.Around(buf0, insStart, wFrom, wFrom + L, v);
                            int[] m = new int[L];
                            for (int j = 0; j < L; j++) m[j] = 0xFF;
                            PpcDecoder.ContextMasks(buf0, insns, wFrom, m, v, baseRegs);
                            bool[] varb = VariableBytes(bi0, wFrom, L);
                            for (int j = 0; j < L; j++) { gen[j] &= m[j]; if (varb[j]) gen[j] = 0; }
                            foreach (int[] ins in insns) { starts.Add(ins[0]); ends.Add(ins[0] + ins[1]); }
                            decoded = insns.Count > 0;
                        }
                        else if (opt.GeneralizeTemplate)
                        {
                            bool[] varb = VariableBytes(bi0, wFrom, L);
                            for (int j = 0; j < L; j++) if (varb[j]) gen[j] = 0;
                        }
                        for (int j = 0; j < L; j++) if (isAddr[j]) { exact[j] = 0; gen[j] = 0; }

                        List<int[]> variants = new List<int[]>();
                        variants.Add(exact);
                        if (opt.GeneralizeTemplate && !gen.SequenceEqual(exact)) variants.Add(gen);

                        // Windows: whole instructions (0..4 before and after the lookup) when decoded, otherwise byte windows
                        List<int[]> windows = new List<int[]>();      // [from, to) as window indexes
                        int addrEnd = pre + span;
                        if (decoded && insStart >= 0)
                        {
                            List<int> fs = starts.Where(s => s <= insStart && s >= wFrom).Distinct().OrderByDescending(s => s).Take(opt.MaxContextInstructions + 1).ToList();
                            List<int> es = ends.Where(e => e >= wFrom + addrEnd && e <= wFrom + L).Distinct().OrderBy(e => e).Take(opt.MaxContextInstructions + 1).ToList();
                            foreach (int f in fs)
                                foreach (int e in es)
                                    windows.Add(new int[] { f - wFrom, e - wFrom });
                        }
                        if (windows.Count == 0)
                        {
                            int bp = Math.Min(pre, 24), bq = Math.Min(post, 24);      // Byte windows: shorter, there are many
                            for (int total = span; total <= span + bp + bq; total++)
                                for (int a = Math.Max(0, total - span - bq); a <= Math.Min(bp, total - span); a++)
                                    windows.Add(new int[] { pre - a, pre + span + (total - span - a) });
                        }

                        foreach (int[] w in windows)
                        {
                            int from = w[0], to = w[1];
                            if (from < 0 || to > L || from >= to) continue;
                            for (int vi = 0; vi < variants.Count; vi++)
                            {
                                int[] mk = variants[vi];
                                if (!isAddr[from] && mk[from] == 0) continue;           // No wildcards at the ends
                                if (!isAddr[to - 1] && mk[to - 1] == 0) continue;
                                if (o0.Off.Length == 2 && o0.Back == 0 && (from > pre - 2 || mk[pre - 2] == 0)) continue;     // d(rN): instruction must be in
                                if (o0.Back > 0 && (from > pre - o0.Back || mk[pre - o0.Back] == 0)) continue;  // 68k: opcode must be in

                                int fixedBits = 0, fullBytes = 0;
                                bool useful = false;
                                int n = to - from;
                                int[] vals = new int[n];
                                int[] masks = new int[n];
                                StringBuilder sb = new StringBuilder();
                                for (int j = from; j < to; j++)
                                {
                                    string tok;
                                    int m = mk[j];
                                    if (isAddr[j]) { tok = "@"; vals[j - from] = -1; masks[j - from] = 0; }
                                    else if (m == 0) { tok = "*"; vals[j - from] = -1; masks[j - from] = 0; }
                                    else
                                    {
                                        int v = ref0[j] & m;
                                        vals[j - from] = v;
                                        masks[j - from] = m;
                                        fixedBits += PopCount(m);
                                        if (m == 0xFF) { fullBytes++; tok = v.ToString("X2"); if (v != 0x00 && v != 0xFF) useful = true; }
                                        else tok = v.ToString("X2") + "/" + m.ToString("X2");
                                    }
                                    if (sb.Length > 0) sb.Append(' ');
                                    sb.Append(tok);
                                }
                                if (fixedBits < opt.MinFixedBytes * 8 || fullBytes == 0 || !useful) continue;

                                Pat pat = new Pat();
                                pat.Vals = vals;
                                pat.Masks = masks;
                                pat.Signed = o0.Signed && o0.Off.Length == 4;
                                pat.BaseReg = GeoBaseReg(o0.Geo);
                                pat.AbsWord = kind == "M68KW";
                                pat.Plain16 = kind.StartsWith("HC11:");
                                if (m68k && entry.Ram) pat.AddrMask = 0xFFFFFF;
                                pat.APos = new int[o0.Off.Length];
                                for (int k = 0; k < o0.Off.Length; k++) pat.APos[k] = pre + o0.Off[k] - from;
                                pat.Jumps = plan.Jumps;
                                pat.TsOffset = win.Off;

                                int hit0 = ResolveHit(bi0, pat, msb, win, want, opt.MaxHit);
                                if (hit0 < 0)
                                {
                                    if (tr != null) tr("    discarded " + sb.ToString() + ": does not give " + want.ToString("X8") + " in the template within hit " + opt.MaxHit.ToString());
                                    continue;
                                }
                                if (++evaluated > opt.MaxTemplateCandidates)
                                {
                                    if (tr != null) tr("Candidate limit " + opt.MaxTemplateCandidates.ToString() + " reached");
                                    goto finished;
                                }

                                bool unique = DistinctAddresses(bi0, pat, msb, win, 2) == 1;
                                int matched = 0, dissimilar = 0, notFound = 0;
                                List<string> fails = new List<string>();
                                bool[] passed = new bool[infos.Count];
                                bool[] nfBin = new bool[infos.Count];
                                passed[0] = true;
                                int primaries = 0;
                                for (int i = 1; i < infos.Count; i++) if (infos[i].CheckOf < 0) primaries++;
                                int seenPrim = 0;
                                for (int i = 1; i < infos.Count; i++)
                                {
                                    bool dis;
                                    if (infos[i].CheckOf >= 0)
                                    {
                                        // Check bin: same code as bin CheckOf, other calibration
                                        int pi = infos[i].CheckOf;
                                        if (!passed[pi]) continue;
                                        string cf = JudgeTestBin(infos[i], pat, msb, win, hit0, hasKnown[i], knownPtr[i] - (uint)plan.StructOff, bi0, tFile, elemSize, elems, entry, opt, plan.Rank, out dis);
                                        if (cf == null)
                                        {
                                            uint pc = PtrAtHit(infos[i], pat, msb, win, hit0);
                                            uint pp = PtrAtHit(infos[pi], pat, msb, win, hit0);
                                            if (pc != pp) cf = "found " + pc.ToString("X8") + ", same OS bin " + Path.GetFileName(infos[pi].Bin.Name ?? "") + " gives " + pp.ToString("X8");
                                            else if (unique && DistinctAddresses(infos[i], pat, msb, win, 2) != 1) unique = false;
                                        }
                                        if (cf != null)
                                        {
                                            passed[pi] = false;
                                            if (pi > 0) matched--;
                                            else matched = -1;      // Template's own OS: the seek depends on the calibration
                                            fails.Add(Path.GetFileName(infos[i].Bin.Name ?? ("bin " + i.ToString())) + " (check bin): " + cf);
                                        }
                                        if (matched < 0) break;
                                        continue;
                                    }
                                    // Can not beat the best any more (not when the best misses bins: an alternative search string
                                    // for those bins is looked for among all candidates)
                                    if (best != null && best.NotFound == 0 && matched + (primaries - seenPrim) < best.Matched)
                                    {
                                        if (tr != null) fails.Add("(stopped: can not beat the best any more)");
                                        break;
                                    }
                                    seenPrim++;
                                    string f = JudgeTestBin(infos[i], pat, msb, win, hit0, hasKnown[i], knownPtr[i] - (uint)plan.StructOff, bi0, tFile, elemSize, elems, entry, opt, plan.Rank, out dis);
                                    if (f == null)
                                    {
                                        matched++;
                                        passed[i] = true;
                                        if (dis) dissimilar++;
                                        if (unique && DistinctAddresses(infos[i], pat, msb, win, 2) != 1) unique = false;
                                    }
                                    else if (f == NotFoundMark) { notFound++; nfBin[i] = true; }
                                    else fails.Add(Path.GetFileName(infos[i].Bin.Name ?? ("bin " + i.ToString())) + ": " + f);
                                }
                                int wrong = fails.Count;
                                if (notFound > 0 && matched < (primaries + 1) / 2)
                                {
                                    // Found in less than half of the bins: not found counts as failed
                                    fails.Add("pattern not found in " + notFound.ToString() + " bins");
                                    notFound = 0;
                                }
                                Score sc2 = new Score();
                                sc2.NotFound = notFound;
                                sc2.Pattern = sb.ToString();
                                sc2.Pat = pat;
                                sc2.Win = win;
                                sc2.Plan = plan;
                                sc2.Hit = hit0;
                                if (primaries == 0) matched = matched < 0 ? 0 : 1;   // Only check bins
                                else if (matched < 0) matched = 0;
                                sc2.Matched = matched;
                                sc2.Unique = unique;
                                sc2.Dissimilar = dissimilar;
                                sc2.Generalized = vi > 0;
                                sc2.FixedBits = fixedBits;
                                sc2.Fails = fails;
                                sc2.Passed = passed;
                                sc2.NF = nfBin;
                                if (wrong == 0 && matched > 0 && clean.Count < 300) clean.Add(sc2);
                                bool isBest = sc2.BetterThan(best);
                                if (tr != null)
                                {
                                    StringBuilder ok = new StringBuilder();
                                    for (int i = 1; i < infos.Count; i++)
                                    {
                                        if (!passed[i] && !nfBin[i]) continue;
                                        uint pa = PtrAtHit(infos[i], pat, msb, win, hit0);
                                        ok.Append(ok.Length > 0 ? ", " : "").Append(BinName(infos[i], i)).Append(nfBin[i] ? " not found" : " " + (pa == uint.MaxValue ? "?" : ((long)pa + plan.StructOff).ToString("X")));
                                    }
                                    tr("  " + (isBest ? "NEW BEST " : "candidate ") + sb.ToString() + "  hit " + hit0.ToString() + (unique ? ", unique" : ", NOT unique")
                                        + ", " + matched.ToString() + "/" + primaries.ToString() + " bins" + (notFound > 0 ? ", not found in " + notFound.ToString() : "")
                                        + (dissimilar > 0 ? ", data differs in " + dissimilar.ToString() : ""));
                                    if (ok.Length > 0) tr("      bins: " + ok.ToString());
                                    foreach (string f in fails) tr("      fail: " + f);
                                }
                                if (isBest) best = sc2;
                            }
                        }
                    }
                }
            }
        finished:
            if (tr != null)
            {
                if (best == null) tr("RESULT: no seek (" + (pointerSeen ? "no candidate pattern resolves to the table" : "pointer not found in the template") + ")");
                else tr("RESULT: " + best.Plan.Desc + ": " + best.Pattern + "  hit " + best.Hit.ToString() + ", " + best.Matched.ToString() + "/" + tested.ToString() + " bins"
                    + (best.Unique ? ", unique" : ", not unique") + ", " + evaluated.ToString() + " candidates evaluated");
            }
            if (best == null)
            {
                if (!pointerSeen)
                    res.Detail = "pointer " + target.ToString("X8") + " not found in the template bin (" + (m68k ? "68k instructions, pointer tables, " : "") + "32 bit values" + (opt.TrySplitPointers ? ", lis/e_lis pairs" : "") + (opt.UseBaseRegisters ? ", d(rN)" : "") + ")";
                else
                    res.Detail = "pointer found in the template bin, but no pattern resolves to it within MaxHit " + opt.MaxHit.ToString();
                return res;
            }
            res.Matched = best.Matched;
            int effTested = tested - best.NotFound;     // Bins where the pattern (and maybe the table) does not exist
            res.MatchPct = effTested > 0 ? (int)Math.Floor(100.0 * best.Matched / effTested) : 0;
            Func<Score, TableSeek> makeSeek = sc =>
            {
                TableSeek s = new TableSeek();
                s.ImportTableData(entry.Td);
                string jumps = "";
                if (sc.Plan.Jumps != null)
                {
                    bool w = sc.Plan.Kind.StartsWith("HC11:");     // 16 bit list entries; negative = 32 kB space at CPU 8000
                    foreach (int j in sc.Plan.Jumps) jumps += (j < 0 ? " -" : " +") + (w ? "W" : "D") + Math.Abs(j).ToString();
                }
                s.SearchStr = sc.Pattern + jumps;
                s.UseHit = sc.Hit.ToString();
                s.MSB = sc.Plan.Kind != "C4LE";
                s.SignedOffset = sc.Pat.Signed;
                if (sc.Pat.BaseReg >= 0) s.BaseReg = "r" + sc.Pat.BaseReg.ToString();
                if (sc.Pat.AbsWord) s.AbsWord = true;
                if (sc.Pat.AddrMask != 0xFFFFFFFF) s.AddressMask = sc.Pat.AddrMask.ToString("X");
                if (entry.Ram)
                {
                    s.Ram = true;
                    s.Offset = 0;
                    s.RamRange = opt.RamLo.ToString("X8") + "-" + opt.RamHi.ToString("X8");
                    if (string.IsNullOrEmpty(s.Category)) s.Category = "RAM";
                }
                else
                {
                    s.Offset = baseOff + sc.Plan.StructOff;
                }
                s.OriginFile = "generated";
                return s;
            };
            TableSeek ts = makeSeek(best);

            // Alternative search string: the best pattern is not in some bins (the code there differs too much).
            // Another candidate that finds the table in those bins and gives no wrong address anywhere is saved
            // after it with Fallback = true: at seek time it is used only when the first one found nothing.
            Score alt = null;
            int altCover = 0;
            if (best.NotFound > 0 && best.NF != null)
            {
                foreach (Score c in clean)
                {
                    if (c == best || c.Passed == null) continue;
                    int cover = 0;
                    for (int i = 1; i < infos.Count; i++)
                        if (infos[i].CheckOf < 0 && best.NF[i] && c.Passed[i]) cover++;
                    if (cover > altCover || (cover == altCover && cover > 0 && c.BetterThan(alt))) { alt = c; altCover = cover; }
                }
                if (alt != null)
                {
                    res.Matched += altCover;
                    effTested = tested - (best.NotFound - altCover);
                    res.MatchPct = effTested > 0 ? (int)Math.Floor(100.0 * res.Matched / effTested) : 0;
                }
            }
            if (res.MatchPct < 100)
                ts.Name = entry.Td.TableName + " *" + res.MatchPct.ToString() + "%";
            res.Seek = ts;
            if (alt != null)
            {
                TableSeek a = makeSeek(alt);
                a.Name = ts.Name;
                a.Fallback = true;
                res.AltSeek = a;
            }
            bool lastResort = !best.Unique || best.Plan.Rank >= 3;
            // A 32 bit value in data (no code reference) whose pattern also holds addresses of other tables or
            // variables: works only while those stay where they are (ETAS slew lists, I/O descriptor lists...)
            bool otherAddr = best.Plan.Rank == 2 && PatternHoldsAddresses(best.Pat, infos[0]);
            if (otherAddr) lastResort = true;
            res.PatObj = best.Pat;
            res.WinObj = best.Win;
            res.HitNo = best.Hit;
            res.Msb = ts.MSB;
            res.LastResort = lastResort;
            res.Trust = lastResort ? 9 : best.Plan.Rank;
            res.StructOff = best.Plan.StructOff;
            res.TemplateAddr = entry.Addr;
            res.BaseOff = baseOff;
            res.Kind = best.Plan.Desc + (best.Unique ? ", unique" : ", hit " + best.Hit.ToString() + ", not unique") + (best.Generalized ? ", masked" : "") + (otherAddr ? ", data list, pattern holds other addresses" : "") + (lastResort ? " (last resort)" : "")
                + (best.Dissimilar > 0 ? ", data differs in " + best.Dissimilar.ToString() + " bin" + (best.Dissimilar > 1 ? "s" : "") : "")
                + (best.NotFound - altCover > 0 ? ", not in " + (best.NotFound - altCover).ToString() + " bin" + (best.NotFound - altCover > 1 ? "s" : "") : "")
                + (alt != null ? ", alternative search string for " + altCover.ToString() + " bin" + (altCover > 1 ? "s" : "") : "");
            res.Detail = best.Fails != null && best.Fails.Count > 0 ? string.Join("; ", best.Fails.ToArray()) : "";
            return res;
        }

        // 68k: bytes that change between revisions in the instructions around the lookup: other 32/16 bit
        // addresses, immediates that are addresses, branch and jsr targets. Instructions are decoded from the
        // opcode that uses the table (forward, and backwards by chaining)
        private static bool[] VariableBytes68k(byte[] buf, int opPos, int from, int L, int addrPos)
        {
            bool[] v = new bool[L];
            foreach (Insn ins in M68kDecoder.DecodeAround(buf, opPos, from, from + L))
            {
                foreach (InsnOperand o in ins.Operands)
                {
                    if (o.Kind == OperandKind.ImmWord || o.Kind == OperandKind.Disp16) continue;     //Constants and struct offsets stay
                    if (o.Pos == addrPos) continue;
                    for (int k = 0; k < o.Size; k++)
                    {
                        int j = o.Pos + k - from;
                        if (j >= 0 && j < L) v[j] = true;
                    }
                }
            }
            return v;
        }

        // null = the seek finds the table in this test bin, otherwise the reason why not
        private const string NotFoundMark = "pattern not found";

        // Trace writer for one table (null when that table is not traced)
        private static Action<string> Tracer(SeekGenOptions opt, string table)
        {
            if (opt.Trace == null || string.IsNullOrEmpty(opt.TraceTable) || !string.Equals(table, opt.TraceTable, StringComparison.OrdinalIgnoreCase))
                return null;
            int lines = 0;
            return s =>
            {
                lines++;
                if (lines < opt.MaxTraceLines) opt.Trace(s);
                else if (lines == opt.MaxTraceLines) opt.Trace("... trace stopped after " + opt.MaxTraceLines.ToString() + " lines");
            };
        }

        // Disassembly (68k, 68HC11) or hex lines around a reference: address, bytes, mnemonic; "<<" marks the reference
        private static List<string> CodeAround(BinInfo bi0, string kind, Occ o, bool m68k, bool vle)
        {
            List<string> l = new List<string>();
            byte[] buf = bi0.Bin.Buf;
            int ins = o.Start - o.Back;
            l.Add("--- reference at " + (o.Back > 0 ? ins : o.Start).ToString("X"));
            Func<int, int, string, string> line = (pos, len, mn) =>
                pos.ToString("X6") + "  " + BitConverter.ToString(buf, pos, Math.Min(len, Math.Max(0, buf.Length - pos))).Replace("-", " ").PadRight(20) + " " + mn
                + (pos <= o.Start && o.Start < pos + len ? "   <<" : "");
            if (m68k && o.Back > 0)
            {
                foreach (Insn i in M68kDecoder.DecodeAround(buf, ins, ins - 24, ins + 30, bi0.InsnStarts).OrderBy(x => x.Pos))
                    l.Add(line(i.Pos, i.Length, i.Mnem));
            }
            else if (kind.StartsWith("HC11:") && o.Back > 0 && bi0.Hc11Maps != null)
            {
                Hc11CodeMap cm = bi0.Hc11Maps[int.Parse(kind.Substring(5))];
                foreach (Hc11Insn i in cm.Around(buf, ins, ins - 16, ins + 20).OrderBy(x => x.Pos))
                {
                    string op = i.Mode == Hc11Mode.IMM16 || i.Mode == Hc11Mode.IMM8 ? " #$" + i.Val.ToString("X") : (i.Mode == Hc11Mode.EXT || i.Mode == Hc11Mode.DIR ? " $" + i.Val.ToString("X")
                        : (i.Mode == Hc11Mode.IX ? " " + i.Val.ToString() + ",X" : (i.Mode == Hc11Mode.IY ? " " + i.Val.ToString() + ",Y" : (i.Target >= 0 ? " $" + i.Target.ToString("X4") : ""))));
                    l.Add(line(i.Pos, i.Len, i.Mnem + op));
                }
            }
            else
            {
                int from = Math.Max(0, (o.Start & ~15) - 32), to = Math.Min(buf.Length, (o.Start & ~15) + 48);
                for (int p = from; p < to; p += 16)
                    l.Add(p.ToString("X6") + "  " + BitConverter.ToString(buf, p, Math.Min(16, to - p)).Replace("-", " ") + (p <= o.Start && o.Start < p + 16 ? "   << address bytes at " + o.Start.ToString("X") : ""));
            }
            return l;
        }

        // ---- Testing a search string by hand (for example one suggested by an AI assistant) ----

        // Runs a TableSeek search string in each bin like TableSeek.SeekTables does: hex bytes, * wildcard,
        // VV/MM masked byte, @ address bytes (4 = 32 bit, 2 = 16 bit: AbsWord sign extends), +Dn / -Dn pointer jumps.
        // Returns one line per bin: address of hit UseHit (+ Offset) and how many different addresses all hits give.
        public static List<string> TestSearchString(List<SeekExampleBin> bins, string searchStr, int useHit, long offset, bool absWord, bool msb, bool ram = false)
        {
            List<string> res = new List<string>();
            string main = searchStr.Trim();
            List<int> jumps = new List<int>();
            List<bool> jumpWord = new List<bool>();      // +W: 16 bit value, +D: 32 bit
            int jp = main.IndexOfAny(new[] { '+', '-' });
            while (jp >= 0 && jp + 1 < main.Length && "DdWw".IndexOf(main[jp + 1]) >= 0)
            {
                string rest = main.Substring(jp);
                main = main.Substring(0, jp).Trim();
                foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(rest, @"([+-])([DdWw])(\d+)"))
                {
                    jumps.Add(int.Parse(m.Groups[3].Value) * (m.Groups[1].Value == "-" ? -1 : 1));
                    jumpWord.Add(char.ToUpper(m.Groups[2].Value[0]) == 'W');
                }
                jp = -1;
            }
            string[] tok = main.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int n = tok.Length;
            int[] vals = new int[n], masks = new int[n];
            List<int> apos = new List<int>();
            for (int i = 0; i < n; i++)
            {
                string s = tok[i];
                if (s == "@") { vals[i] = -1; apos.Add(i); }
                else if (s == "*") vals[i] = -1;
                else if (s.Contains("/"))
                {
                    string[] vm = s.Split('/');
                    masks[i] = Convert.ToInt32(vm[1], 16);
                    vals[i] = Convert.ToInt32(vm[0], 16) & masks[i];
                }
                else { vals[i] = Convert.ToInt32(s, 16); masks[i] = 0xFF; }
            }
            if (apos.Count != 2 && apos.Count != 4) { res.Add("The search string needs 2 or 4 @ address bytes"); return res; }
            foreach (SeekExampleBin b in bins)
            {
                byte[] buf = b.Buf;
                List<long> addrs = new List<long>();
                for (int s = 0; s + n <= buf.Length; s++)
                {
                    bool ok = true;
                    for (int k = 0; k < n && ok; k++)
                        if (vals[k] >= 0 && (buf[s + k] & masks[k]) != vals[k]) ok = false;
                    if (!ok) continue;
                    long a;
                    if (apos.Count == 4)
                        a = msb ? (uint)(buf[s + apos[0]] << 24 | buf[s + apos[1]] << 16 | buf[s + apos[2]] << 8 | buf[s + apos[3]])
                                : (uint)(buf[s + apos[3]] << 24 | buf[s + apos[2]] << 16 | buf[s + apos[1]] << 8 | buf[s + apos[0]]);
                    else
                    {
                        int w = msb ? buf[s + apos[0]] << 8 | buf[s + apos[1]] : buf[s + apos[1]] << 8 | buf[s + apos[0]];
                        a = absWord ? (long)(short)w & 0xFFFFFF : w;
                    }
                    for (int ji = 0; ji < jumps.Count; ji++)
                    {
                        int j = jumps[ji];
                        int len = jumpWord[ji] ? 2 : 4;
                        if (a + j < 0 || a + j + len > buf.Length) { a = -1; break; }
                        a = jumpWord[ji] ? (long)(buf[a + j] << 8 | buf[a + j + 1])
                                         : (long)(uint)(buf[a + j] << 24 | buf[a + j + 1] << 16 | buf[a + j + 2] << 8 | buf[a + j + 3]);
                    }
                    if (a < 0) continue;
                    if (!ram && a + offset >= buf.Length) continue;     // Not a valid hit (as in TableSeek)
                    addrs.Add(a + offset);
                    s += n - 1;     // Next match after this one (as the seek does)
                }
                string name = System.IO.Path.GetFileName(b.Name ?? "");
                if (addrs.Count == 0) { res.Add(name + ": not found"); continue; }
                int distinct = addrs.Distinct().Count();
                res.Add(name + ": " + (useHit >= 1 && useHit <= addrs.Count ? "hit " + useHit.ToString() + " = " + addrs[useHit - 1].ToString("X") : "only " + addrs.Count.ToString() + " hits")
                    + ", " + addrs.Count.ToString() + " hit" + (addrs.Count > 1 ? "s" : "") + (distinct == 1 ? ", unique" : ", " + distinct.ToString() + " different addresses: " + string.Join(" ", addrs.Distinct().Take(6).Select(x => x.ToString("X")).ToArray())));
            }
            return res;
        }

        private static string InsnName(byte[] buf, int pos)
        {
            Insn ins = M68kDecoder.Decode(buf, pos);
            return ins == null ? "?" : ins.Mnem;
        }

        private static string BinName(BinInfo bi, int i)
        {
            return Path.GetFileName(bi.Bin.Name ?? ("bin " + i.ToString()));
        }

        // Hashes of 32 byte blocks at every 'step' bytes (rough code / data fingerprint of a bin). The template is
        // hashed at every even position (code moves in 2 byte steps), the test bins at every 16 bytes
        private static HashSet<ulong> BlockHashes(byte[] buf, int step)
        {
            HashSet<ulong> h = new HashSet<ulong>();
            for (int p = 0; p + 32 <= buf.Length; p += step)
            {
                ulong x = 14695981039346656037UL;
                bool allSame = true;
                for (int i = 0; i < 32; i++)
                {
                    x = (x ^ buf[p + i]) * 1099511628211UL;
                    if (buf[p + i] != buf[p]) allSame = false;
                }
                if (!allSame) h.Add(x);         // Empty (FF / 00) areas are not compared
            }
            return h;
        }

        // Part of the bin's blocks that exist somewhere in the template (0..1)
        private static double BinSimilarity(HashSet<ulong> tHashes, byte[] buf)
        {
            HashSet<ulong> h = BlockHashes(buf, 16);
            if (h.Count == 0) return 0;
            int same = 0;
            foreach (ulong x in h) if (tHashes.Contains(x)) same++;
            return (double)same / h.Count;
        }

        private static string JudgeTestBin(BinInfo bi, Pat pat, bool msb, HitWindow win, int hit, bool hasKnown, uint knownPtr,
            BinInfo bi0, long tFile, int elemSize, int elems, Entry entry, SeekGenOptions opt, int rank, out bool dissimilar)
        {
            dissimilar = false;
            uint ptr = PtrAtHit(bi, pat, msb, win, hit);
            if (ptr == uint.MaxValue)
            {
                // The pattern is not in this bin at all: the table (or the code using it) may not exist in this
                // OS. Not a wrong result; the caller decides (NotFoundMark)
                if (!hasKnown && DistinctAddresses(bi, pat, msb, win, 1) == 0) return NotFoundMark;
                return "no hit " + hit.ToString();
            }
            if (hasKnown)
                return ptr == knownPtr ? null : "found " + ptr.ToString("X8") + ", known " + knownPtr.ToString("X8");
            if (entry.Ram) return null;
            long f = (long)ptr + win.Off;
            // 68HC11: CPU addresses below 2000 are RAM / registers, not a calibration table
            if (bi0.Hc11Spaces != null && ptr < 0x2000)
                return "address " + ptr.ToString("X4") + " is RAM / registers";
            // 68HC11 pointer list: the entry must lead near the template's tables (another calibration can point
            // a list entry elsewhere: then the table moved or the list is not a table list)
            if (pat.Jumps != null && bi0.Hc11Spaces != null && bi0.TableAddrs != null)
            {
                if (bi0.TableAddrsSorted == null) bi0.TableAddrsSorted = bi0.TableAddrs.OrderBy(x => x).ToArray();
                int ix = Array.BinarySearch(bi0.TableAddrsSorted, f);
                if (ix < 0) ix = ~ix;
                long near = long.MaxValue;
                if (ix < bi0.TableAddrsSorted.Length) near = Math.Min(near, Math.Abs(bi0.TableAddrsSorted[ix] - f));
                if (ix > 0) near = Math.Min(near, Math.Abs(bi0.TableAddrsSorted[ix - 1] - f));
                if (near > 0x100) return "address " + f.ToString("X") + " is not near the template's tables";
            }
            // 68HC11: a list entry or pointer that leads into the code that was found is not a table
            if (bi.Hc11Maps != null && f >= 0 && f < bi.Bin.Buf.Length)
                foreach (Hc11CodeMap cmap in bi.Hc11Maps)
                    if (cmap.Space.Contains((int)f) && cmap.CodeBytes.Contains((int)f))
                        return "address " + f.ToString("X") + " is code";
            // Table in the template's calibration area: in the test bin it must be in (about) the same area too.
            // A pointer chain or raw value that follows the wrong path usually ends in code or in the boot block.
            if (bi0.CalHi > bi0.CalLo && tFile >= bi0.CalLo && tFile < bi0.CalHi)
            {
                long margin = Math.Max(0x2000, (bi0.CalHi - bi0.CalLo) / 8);
                if (f < bi0.CalLo - margin || f >= bi0.CalHi + margin)
                    return "address " + f.ToString("X") + " outside calibration area " + bi0.CalLo.ToString("X") + "-" + bi0.CalHi.ToString("X");
            }
            if (elems < 4) return null;                    // Too little data to compare
            // Template table filled with one or two values (ff 00 ff 00..., all zero, disabled feature): its data
            // tells nothing about another bin's table, so it is not compared
            if (DistinctValues(bi0.Bin.Buf, tFile, elemSize, elems, 3) < 3) return null;
            double sim = Similarity(bi0.Bin.Buf, tFile, bi.Bin.Buf, f, elemSize, elems, bi0.Bin.MSB);
            if (sim < opt.MinDataSimilarity && rank == 0)
            {
                // Direct reference from an instruction: the table is often tuned very differently in another
                // vehicle / OS, so different data alone is not a failure. A candidate with similar data wins.
                dissimilar = true;
                return null;
            }
            if (sim < opt.MinDataSimilarity && rank <= 1 && NeighboursMatch(bi0.Bin.Buf, tFile, bi.Bin.Buf, f, elemSize * elems))
            {
                // Pointer chain: the table is tuned differently, but the tables before / after it are where the
                // template has them (same layout): the chain found the right place
                dissimilar = true;
                return null;
            }
            if (sim < opt.MinDataSimilarity) return "data at " + f.ToString("X") + " does not look like the table (" + ((int)(sim * 100)).ToString() + " % similar)";
            return null;
        }

        // 16 bytes before and after the table: at least 12 of the 32 bytes are the same as in the template,
        // and the same bytes are not only one filler value
        private static bool NeighboursMatch(byte[] t, long tFile, byte[] b, long f, int len)
        {
            int same = 0;
            HashSet<byte> vals = new HashSet<byte>();
            for (int d = -16; d < 16; d++)
            {
                long tp = d < 0 ? tFile + d : tFile + len + d;
                long bp = d < 0 ? f + d : f + len + d;
                if (tp < 0 || bp < 0 || tp >= t.Length || bp >= b.Length) continue;
                if (t[tp] == b[bp]) { same++; vals.Add(t[tp]); }
            }
            vals.Remove(0xFF);
            return same >= 12 && vals.Count >= 2;
        }

        // Fixed bytes of the pattern that form an address of the calibration area or RAM (other than the @ bytes)
        private static bool PatternHoldsAddresses(Pat p, BinInfo bi0)
        {
            int n = p.Vals.Length;
            HashSet<int> addr = new HashSet<int>(p.APos);
            for (int k = 0; k + 4 <= n; k++)
            {
                bool fixedAll = true;
                uint v = 0;
                for (int j = 0; j < 4 && fixedAll; j++)
                {
                    int q = k + j;
                    if (addr.Contains(q) || p.Vals[q] < 0 || (p.Masks != null && p.Masks[q] != 0xFF)) fixedAll = false;
                    else v = v << 8 | (uint)p.Vals[q];
                }
                if (!fixedAll) continue;
                if (bi0.CalHi > bi0.CalLo && v >= bi0.CalLo && v < bi0.CalHi && v >= 0x1000) return true;
                if ((v & 0xFFFF0000) == 0xFFFF0000 && v != 0xFFFFFFFF) return true;
            }
            return false;
        }

        // Number of different element values in a table, counting stops at 'max'
        private static int DistinctValues(byte[] buf, long pos, int elemSize, int elems, int max)
        {
            HashSet<ulong> seen = new HashSet<ulong>();
            int es = Math.Max(1, Math.Min(8, elemSize));
            for (int e = 0; e < elems; e++)
            {
                long p = pos + (long)e * es;
                if (p < 0 || p + es > buf.Length) break;
                ulong v = 0;
                for (int k = 0; k < es; k++) v = v << 8 | buf[p + k];
                seen.Add(v);
                if (seen.Count >= max) break;
            }
            return seen.Count;
        }

        // Pointer that the seek gives with this hit number (same counting as ResolveHit / TableSeek.SeekTables)
        private static uint PtrAtHit(BinInfo bi, Pat p, bool msb, HitWindow win, int wantedHit)
        {
            byte[] buf = bi.Bin.Buf;
            int n = p.Vals.Length;
            int anchor = -1;
            int bestFreq = int.MaxValue;
            for (int k = 0; k < n; k++)
            {
                if (p.Vals[k] >= 0 && (p.Masks == null || p.Masks[k] == 0xFF) && bi.ByteFreq[p.Vals[k]] < bestFreq)
                {
                    bestFreq = bi.ByteFreq[p.Vals[k]];
                    anchor = k;
                }
            }
            if (anchor < 0) return uint.MaxValue;
            int[] positions = bi.PositionsOf((byte)p.Vals[anchor]);
            int last = buf.Length - n;
            int hit = 0;
            int next = 0;
            for (int idx = 0; idx < positions.Length; idx++)
            {
                int start = positions[idx] - anchor;
                if (start < next || start < 0) continue;
                if (start > last) break;
                bool m = true;
                for (int k = 0; k < n; k++)
                {
                    int v = p.Vals[k];
                    if (v >= 0 && (buf[start + k] & (p.Masks == null ? 0xFF : p.Masks[k])) != v) { m = false; break; }
                }
                if (!m) continue;
                uint ptr = FinalPtr(bi, start, p, msb);
                next = start + n;
                if (win.Valid(ptr, buf.Length))
                {
                    hit++;
                    if (hit == wantedHit) return ptr;
                }
            }
            return uint.MaxValue;
        }

        // Number of different addresses the pattern gives (valid hits only), up to 'cap'. 1 = the search string
        // finds only this table (the same code may be there twice, that is still one address)
        private static int DistinctAddresses(BinInfo bi, Pat p, bool msb, HitWindow win, int cap)
        {
            byte[] buf = bi.Bin.Buf;
            int n = p.Vals.Length;
            int anchor = -1;
            int bestFreq = int.MaxValue;
            for (int k = 0; k < n; k++)
            {
                if (p.Vals[k] >= 0 && (p.Masks == null || p.Masks[k] == 0xFF) && bi.ByteFreq[p.Vals[k]] < bestFreq)
                {
                    bestFreq = bi.ByteFreq[p.Vals[k]];
                    anchor = k;
                }
            }
            if (anchor < 0) return cap;
            int[] positions = bi.PositionsOf((byte)p.Vals[anchor]);
            int last = buf.Length - n;
            int next = 0;
            HashSet<uint> seen = new HashSet<uint>();
            for (int idx = 0; idx < positions.Length; idx++)
            {
                int start = positions[idx] - anchor;
                if (start < next || start < 0) continue;
                if (start > last) break;
                bool m = true;
                for (int k = 0; k < n; k++)
                {
                    int v = p.Vals[k];
                    if (v >= 0 && (buf[start + k] & (p.Masks == null ? 0xFF : p.Masks[k])) != v) { m = false; break; }
                }
                if (!m) continue;
                uint ptr = FinalPtr(bi, start, p, msb);
                next = start + n;
                if (win.Valid(ptr, buf.Length))
                {
                    seen.Add(ptr);
                    if (seen.Count >= cap) return cap;
                }
            }
            return seen.Count;
        }

        // Fraction of elements whose value is close to the template's (within 10 % of the template's value range,
        // at least +-1). Tables are often tuned between bins, so exact equality is not required.
        private static double Similarity(byte[] a, long fa, byte[] b, long fb, int elemSize, int elems, bool msb)
        {
            if (elemSize > 8) elemSize = 8;
            elems = Math.Min(elems, 512);
            if (fa < 0 || fb < 0 || fa + (long)elems * elemSize > a.Length || fb + (long)elems * elemSize > b.Length) return 0;
            ulong[] va = new ulong[elems];
            ulong[] vb = new ulong[elems];
            ulong min = ulong.MaxValue, max = 0;
            for (int k = 0; k < elems; k++)
            {
                va[k] = ReadRaw(a, fa + (long)k * elemSize, elemSize, msb);
                vb[k] = ReadRaw(b, fb + (long)k * elemSize, elemSize, msb);
                if (va[k] < min) min = va[k];
                if (va[k] > max) max = va[k];
            }
            double tol = Math.Max(1.0, (max - min) * 0.1);
            int ok = 0;
            for (int k = 0; k < elems; k++)
            {
                double d = va[k] > vb[k] ? va[k] - vb[k] : vb[k] - va[k];
                if (d <= tol) ok++;
            }
            return (double)ok / elems;
        }

        private static ulong ReadRaw(byte[] buf, long p, int size, bool msb)
        {
            ulong v = 0;
            for (int k = 0; k < size; k++)
            {
                int idx = msb ? k : size - 1 - k;
                v = (v << 8) | buf[p + idx];
            }
            return v;
        }

        // Bytes in the context that typically change between revisions: branch displacements (b/bl/bc,
        // e_b/e_bl/e_bc, se_b/se_bc) and the address bytes of other pointers
        private static bool[] VariableBytes(BinInfo bi, int from, int L)
        {
            bool[] v = new bool[L];
            byte[] buf = bi.Bin.Buf;
            HashSet<int> ptrs = bi.PointerBytePositions();
            for (int j = 0; j < L; j++)
            {
                int p = from + j;
                if (p < 0 || p >= buf.Length) continue;
                if (ptrs.Contains(p)) v[j] = true;
            }
            for (int p = Math.Max(0, from - 3); p < from + L && p + 1 < buf.Length; p++)
            {
                byte op = buf[p];
                int first = 0, cnt = 0;
                if ((p & 3) == 0 && op >= 0x48 && op <= 0x4B) { first = 1; cnt = 3; }         // b / bl
                else if ((p & 3) == 0 && op >= 0x40 && op <= 0x43) { first = 2; cnt = 2; }    // bc
                else if ((p & 1) == 0 && (op == 0x78 || op == 0x79)) { first = 1; cnt = 3; }  // e_b / e_bl
                else if ((p & 1) == 0 && op == 0x7A) { first = 2; cnt = 2; }                  // e_bc
                else if ((p & 1) == 0 && op >= 0xE0 && op <= 0xE9) { first = 1; cnt = 1; }    // se_bc / se_b / se_bl
                for (int k = first; k < first + cnt; k++)
                {
                    int j = p + k - from;
                    if (j >= 0 && j < L) v[j] = true;
                }
            }
            return v;
        }

        // TableData -> Entry (flash file address inside the bin, or RAM)
        private static bool Classify(TableData td, int binIdx, int bufLen, SeekGenOptions opt, out Entry en, out string why)
        {
            en = null;
            why = "";
            uint addr;
            if (!ParseAddr(td, out addr))
            {
                why = "cannot parse Address '" + td.Address + "'";
                return false;
            }
            long fileAddr = (long)addr - opt.AddressBase;
            bool ram = false;
            if (fileAddr < 0 || fileAddr >= bufLen)
            {
                bool inRamWindow = (opt.RamLo == 0 && opt.RamHi == 0) || (addr >= opt.RamLo && addr < opt.RamHi);
                if (!opt.IncludeRam || !inRamWindow)
                {
                    why = "Address " + addr.ToString("X") + " is outside bin";
                    return false;
                }
                ram = true;
            }
            en = new Entry();
            en.BinIdx = binIdx;
            en.Addr = addr;
            en.Td = td;
            en.Ram = ram;
            return true;
        }

        private static bool ParseAddr(TableData td, out uint a)
        {
            a = 0;
            if (td == null || string.IsNullOrEmpty(td.Address)) return false;
            string s = td.Address.Trim();
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) s = s.Substring(2);
            return HexToUint(s, out a);
        }

        public static void SaveTableSeekFile(string fName, List<TableSeek> seeks)
        {
            XmlSerializer ser = new XmlSerializer(typeof(List<TableSeek>));
            using (StreamWriter w = new StreamWriter(fName))
            {
                ser.Serialize(w, seeks);
            }
        }

        private static TableSeek BuildSeek(List<BinInfo> infos, List<Entry> all, SeekGenOptions opt, out string why)
        {
            why = "";
            List<Entry> entries = all.GroupBy(e => e.BinIdx).Select(g => g.First()).ToList();
            // Flash and RAM are not mixed in one seek: keep the kind most bins have
            bool ramKind = entries.Count(e => e.Ram) * 2 > entries.Count;
            entries = entries.Where(e => e.Ram == ramKind).ToList();
            if (entries.Count < opt.MinBins)
            {
                why = "known in " + entries.Count.ToString() + " bin(s), MinBins is " + opt.MinBins.ToString();
                return null;
            }

            // C4BE / C4LE: the address is one 32 bit value in the bin. SPLIT: lis / e_lis + low part in the next instruction
            List<string> kinds = new List<string>();
            kinds.Add("C4BE");
            if (opt.TryLittleEndian) kinds.Add("C4LE");
            if (opt.TrySplitPointers) kinds.Add("SPLIT");
            if (opt.UseBaseRegisters) kinds.Add("SDA");

            bool pointerSeen = false;
            foreach (string kind in kinds)
            {
                bool seen;
                Cand c = FindPattern(infos, entries, kind, opt, out seen);
                if (seen) pointerSeen = true;
                if (c == null) continue;
                TableSeek ts = new TableSeek();
                ts.ImportTableData(entries[0].Td);
                ts.SearchStr = c.Pattern;
                ts.UseHit = c.Hit.ToString();
                ts.MSB = kind != "C4LE";
                ts.SignedOffset = c.Signed;
                if (c.BaseReg >= 0) ts.BaseReg = "r" + c.BaseReg.ToString();
                if (ramKind)
                {
                    // RAM address is used as such, no file offset
                    ts.Ram = true;
                    ts.Offset = 0;
                    ts.RamRange = opt.RamLo.ToString("X8") + "-" + opt.RamHi.ToString("X8");
                    if (string.IsNullOrEmpty(ts.Category)) ts.Category = "RAM";
                }
                else
                {
                    ts.Offset = opt.AddressOffset - opt.AddressBase;
                }
                ts.OriginFile = "generated";
                return ts;
            }
            long want = ramKind ? entries[0].Addr : entries[0].Addr - opt.AddressOffset;
            if (pointerSeen)
                why = "pointer found in every bin but no pattern resolves to the table with the same hit number in every bin (MaxHit " + opt.MaxHit.ToString() + ")";
            else
                why = "pointer not found in every bin (searched 32 bit values" + (opt.TrySplitPointers ? ", lis/e_lis pairs" : "") + (opt.UseBaseRegisters ? ", d(rN)" : "") + " for " + ((uint)want).ToString("X8") + (ramKind ? ", RAM" : "") + ")";
            return null;
        }

        // 32 bytes before and after an instruction: mostly 32 bit values that look like addresses (00 0x xx xx,
        // 00 FF xx xx) or the same word repeated. Code seldom looks like that, pointer lists and tables do
        private static bool LooksLikeData(byte[] buf, int from, int to)
        {
            int ptrLike = 0, repeated = 0, words = 0;
            for (int side = 0; side < 2; side++)
            {
                uint prev = 0; bool first = true;
                for (int k = 0; k < 8; k++)
                {
                    int q = side == 0 ? from - 4 * (k + 1) : to + 4 * k;
                    if (q < 0 || q + 4 > buf.Length) break;
                    uint v = (uint)(buf[q] << 24 | buf[q + 1] << 16 | buf[q + 2] << 8 | buf[q + 3]);
                    words++;
                    if (buf[q] == 0 && v != 0 && (v < buf.Length || (v >> 16) == 0xFF)) ptrLike++;
                    if (!first && v == prev) repeated++;
                    prev = v; first = false;
                }
            }
            return words >= 8 && (ptrLike * 2 >= words || repeated * 2 >= words);
        }

        private static List<Occ> GetOccurrences(BinInfo bi, string kind, uint ptr, SeekGenOptions opt)
        {
            List<Occ> res = new List<Occ>();
            if (kind == "SPLIT" || kind == "SDA" || kind == "M68K" || kind == "M68KW" || kind.StartsWith("HC11:"))
            {
                List<SplitPtrOcc> l;
                Dictionary<uint, List<SplitPtrOcc>> idx;
                if (kind.StartsWith("HC11:"))
                {
                    int si = int.Parse(kind.Substring(5));
                    idx = bi.Hc11ByPtr != null && si < bi.Hc11ByPtr.Count ? bi.Hc11ByPtr[si] : null;
                }
                else
                    idx = kind == "SPLIT" ? bi.SplitByPtr : (kind == "SDA" ? bi.SdaByPtr : (kind == "M68KW" ? bi.M68kWByPtr : bi.M68kByPtr));
                if (idx != null && idx.TryGetValue(ptr, out l))
                {
                    foreach (SplitPtrOcc o in l)
                    {
                        Occ x = new Occ();
                        x.Start = o.Start;
                        x.Off = o.Off;
                        x.Geo = o.Geo;
                        x.Signed = o.Signed;
                        x.Back = o.Back;
                        x.InCode = bi.InsnStarts != null && o.Back > 0 && bi.InsnStarts.Contains(o.Start - o.Back);
                        res.Add(x);
                    }
                    // 68k: the instruction index decodes at every even position, so the same bytes can also show up
                    // inside data or in the middle of another instruction. When some references are on real
                    // instruction boundaries (subroutines decoded from their start), only those are used
                    if (bi.InsnStarts != null && (kind == "M68K" || kind == "M68KW") && res.Exists(x => x.InCode))
                        res = res.Where(x => x.InCode).ToList();
                    // None on a decoded boundary: drop the ones inside data (pointer lists, repeated words), where
                    // the bytes only look like an instruction
                    else if (bi.InsnStarts != null && (kind == "M68K" || kind == "M68KW"))
                        res = res.Where(x => !LooksLikeData(bi.Bin.Buf, x.Start - x.Back, x.Start + x.Off.Max() + 1)).ToList();
                    if (res.Count > opt.MaxOccurrences) res = res.Take(opt.MaxOccurrences).ToList();
                }
                return res;
            }
            foreach (int p in FindLiteral(bi.Bin.Buf, PtrBytes(ptr, kind == "C4BE"), opt.MaxOccurrences))
            {
                Occ x = new Occ();
                x.Start = p;
                x.Off = C4Off;
                x.Geo = "C4";
                res.Add(x);
            }
            return res;
        }

        private static Cand FindPattern(List<BinInfo> infos, List<Entry> entries, string kind, SeekGenOptions opt, out bool pointerSeen)
        {
            pointerSeen = false;
            bool msb = kind != "C4LE";
            int n = entries.Count;
            int pre = opt.MaxPre, post = opt.MaxPost;
            List<Occ>[] occ = new List<Occ>[n];
            uint[] targets = new uint[n];
            for (int e = 0; e < n; e++)
            {
                long ptr = entries[e].Ram ? (long)entries[e].Addr : (long)entries[e].Addr - opt.AddressOffset;
                if (ptr < 0 || ptr > uint.MaxValue) return null;
                targets[e] = (uint)ptr;
                occ[e] = GetOccurrences(infos[entries[e].BinIdx], kind, (uint)ptr, opt);
                if (occ[e].Count == 0) return null;     // Pointer must exist in every bin
            }
            pointerSeen = true;

            HitWindow win = new HitWindow();
            win.Ram = entries[0].Ram;
            win.Off = opt.AddressOffset - opt.AddressBase;
            win.Lo = opt.RamLo;
            win.Hi = opt.RamHi;
            BinInfo bi0 = infos[entries[0].BinIdx];
            Cand best = null;
            int tried = 0;
            foreach (Occ o0 in occ[0])
            {
                if (++tried > opt.MaxStartOccurrences) break;
                int span = o0.Off[o0.Off.Length - 1] + 1;       // Bytes from the first to the last address byte
                int L = pre + span + post;
                bool[] isAddr = new bool[L];
                foreach (int x in o0.Off) isAddr[pre + x] = true;

                int[] ref0 = Context(bi0.Bin.Buf, o0.Start, pre, L);
                bool[] agree = new bool[L];
                for (int j = 0; j < L; j++) agree[j] = ref0[j] >= 0;

                // The other bins must have the same kind of instruction pair. Keep the bytes that are the same everywhere.
                bool allBins = true;
                for (int e = 1; e < n && allBins; e++)
                {
                    byte[] buf = infos[entries[e].BinIdx].Bin.Buf;
                    int[] bestCtx = null;
                    int bestScore = -1;
                    foreach (Occ q in occ[e])
                    {
                        if (q.Geo != o0.Geo || q.Signed != o0.Signed) continue;
                        int[] c = Context(buf, q.Start, pre, L);
                        int sc = 0;
                        for (int j = 0; j < L; j++)
                            if (!isAddr[j] && c[j] >= 0 && c[j] == ref0[j]) sc++;
                        if (sc > bestScore) { bestScore = sc; bestCtx = c; }
                    }
                    if (bestCtx == null) { allBins = false; break; }
                    for (int j = 0; j < L; j++)
                        if (!isAddr[j] && (bestCtx[j] < 0 || bestCtx[j] != ref0[j])) agree[j] = false;
                }
                if (!allBins) continue;

                // Shortest windows first
                for (int total = span; total <= span + pre + post; total++)
                {
                    for (int a = Math.Max(0, total - span - post); a <= Math.Min(pre, total - span); a++)
                    {
                        int b = total - span - a;
                        int from = pre - a;
                        int to = pre + span + b;        // exclusive
                        if (!isAddr[from] && !agree[from]) continue;    // No wildcards at the ends
                        if (!isAddr[to - 1] && !agree[to - 1]) continue;
                        // d(r2) / d(r13): the instruction (opcode and base register byte) must be part of the pattern,
                        // otherwise any 2 bytes would be decoded as a displacement
                        if (o0.Off.Length == 2 && (from > pre - 2 || !agree[pre - 2] || !agree[pre - 1])) continue;

                        int fixedCnt = 0;
                        bool useful = false;
                        int[] vals = new int[to - from];
                        StringBuilder sb = new StringBuilder();
                        for (int j = from; j < to; j++)
                        {
                            string tok;
                            if (isAddr[j]) { tok = "@"; vals[j - from] = -1; }
                            else if (agree[j])
                            {
                                tok = ref0[j].ToString("X2");
                                vals[j - from] = ref0[j];
                                fixedCnt++;
                                if (ref0[j] != 0x00 && ref0[j] != 0xFF) useful = true;
                            }
                            else { tok = "*"; vals[j - from] = -1; }
                            if (sb.Length > 0) sb.Append(' ');
                            sb.Append(tok);
                        }
                        if (fixedCnt < opt.MinFixedBytes || !useful) continue;

                        Pat pat = new Pat();
                        pat.Vals = vals;
                        pat.Signed = o0.Signed && o0.Off.Length == 4;
                        pat.BaseReg = GeoBaseReg(o0.Geo);
                        pat.APos = new int[o0.Off.Length];
                        for (int k = 0; k < o0.Off.Length; k++) pat.APos[k] = pre + o0.Off[k] - from;

                        int hit0 = ResolveHit(bi0, pat, msb, win, targets[0], opt.MaxHit);
                        if (hit0 < 0) continue;
                        if (best != null && hit0 >= best.Hit) continue;     // Not better than what we have

                        bool ok = true;
                        for (int e = 1; e < n && ok; e++)
                        {
                            int h = ResolveHit(infos[entries[e].BinIdx], pat, msb, win, targets[e], opt.MaxHit);
                            if (h != hit0) ok = false;      // Must resolve to same hit number in every bin
                        }
                        if (!ok) continue;

                        best = new Cand();
                        best.Pattern = sb.ToString();
                        best.Hit = hit0;
                        best.Len = to - from;
                        best.Signed = pat.Signed;
                        best.BaseReg = pat.BaseReg;
                        if (hit0 == 1) return best;
                    }
                }
            }
            return best;
        }

        private static int[] Context(byte[] buf, int p, int pre, int L)
        {
            int[] c = new int[L];
            for (int j = 0; j < L; j++)
            {
                int pos = p - pre + j;
                c[j] = (pos >= 0 && pos < buf.Length) ? buf[pos] : -1;
            }
            return c;
        }

        private static byte[] PtrBytes(uint v, bool msb)
        {
            if (msb) return new byte[] { (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v };
            return new byte[] { (byte)v, (byte)(v >> 8), (byte)(v >> 16), (byte)(v >> 24) };
        }

        private static List<int> FindLiteral(byte[] buf, byte[] lit, int max)
        {
            List<int> res = new List<int>();
            int i = 0;
            int last = buf.Length - lit.Length;
            while (i <= last && res.Count < max)
            {
                int a = Array.IndexOf(buf, lit[0], i);
                if (a < 0 || a > last) break;
                bool m = true;
                for (int k = 1; k < lit.Length; k++)
                    if (buf[a + k] != lit[k]) { m = false; break; }
                if (m) res.Add(a);
                i = a + 1;
            }
            return res;
        }

        // Mimics TableSeek.SeekTables hit counting: matches are non-overlapping, only matches whose
        // address is inside the file count as hits. Returns 1-based hit number of the match that
        // resolves to target address, or -1.
        private static int ResolveHit(BinInfo bi, Pat p, bool msb, HitWindow win, uint target, int maxHit)
        {
            byte[] buf = bi.Bin.Buf;
            int n = p.Vals.Length;
            int anchor = -1;
            int bestFreq = int.MaxValue;
            for (int k = 0; k < n; k++)
            {
                if (p.Vals[k] >= 0 && (p.Masks == null || p.Masks[k] == 0xFF) && bi.ByteFreq[p.Vals[k]] < bestFreq)
                {
                    bestFreq = bi.ByteFreq[p.Vals[k]];
                    anchor = k;
                }
            }
            if (anchor < 0) return -1;
            int[] positions = bi.PositionsOf((byte)p.Vals[anchor]);     // Only the places of the rarest byte of the pattern are checked
            int last = buf.Length - n;
            int hit = 0;
            int next = 0;       // Matches do not overlap
            for (int idx = 0; idx < positions.Length; idx++)
            {
                int start = positions[idx] - anchor;
                if (start < next || start < 0) continue;
                if (start > last) break;
                bool m = true;
                for (int k = 0; k < n; k++)
                {
                    int v = p.Vals[k];
                    if (v >= 0 && (buf[start + k] & (p.Masks == null ? 0xFF : p.Masks[k])) != v) { m = false; break; }
                }
                if (!m) continue;

                uint ptr = FinalPtr(bi, start, p, msb);
                next = start + n;
                if (win.Valid(ptr, buf.Length))
                {
                    hit++;
                    if (ptr == target) return hit;
                    if (hit >= maxHit) return -1;
                }
            }
            return -1;
        }

        // Same address decoding as TableSeek.SearchAddrBySearchString
        // Pointer after the +D jumps, same as TableSeek.SeekTables: the jump is done only while value + previous
        // offset (first: TableSeek.Offset) is inside the bin, then the 32 bit value at value + n is read
        // Pass 3 trusts the table address from the same pointer chain in a matched subroutine without a data check
        // up to this chain length (Plan.Cost: +D0 +D0 +D62 = 158)
        private const int MaxTrustedChainCost = 192;

        // Pointer chain from a base in a bin: read the 32 bit pointer at base + jump for each jump (big endian)
        private static uint FollowChain(byte[] buf, uint ptr, int[] jumps)
        {
            foreach (int j in jumps)
            {
                long loc = (long)ptr + j;
                if (loc < 0 || loc + 4 > buf.Length) return uint.MaxValue;
                int q = (int)loc;
                ptr = (uint)(buf[q] << 24 | buf[q + 1] << 16 | buf[q + 2] << 8 | buf[q + 3]);
            }
            return ptr;
        }

        private static uint FinalPtr(BinInfo bi, int start, Pat p, bool msb)
        {
            uint ptr = DecodePtr(bi, start, p, msb);
            if (p.Jumps == null || p.Jumps.Length == 0 || ptr == uint.MaxValue) return ptr;
            byte[] buf = bi.Bin.Buf;
            long off = p.TsOffset;
            foreach (int j in p.Jumps)
            {
                if ((long)ptr + off >= buf.Length) break;
                off = j;
                long loc = (long)ptr + j;
                if (loc < 0 || loc + (p.Plain16 ? 2 : 4) > buf.Length) return uint.MaxValue;
                int q = (int)loc;
                if (p.Plain16)
                {
                    ptr = (uint)(buf[q] << 8 | buf[q + 1]);      // 68HC11 list entry: 16 bit CPU address (TableSeek +W)
                    continue;
                }
                ptr = msb ? (uint)(buf[q] << 24 | buf[q + 1] << 16 | buf[q + 2] << 8 | buf[q + 3])
                          : (uint)(buf[q + 3] << 24 | buf[q + 2] << 16 | buf[q + 1] << 8 | buf[q]);
            }
            return ptr;
        }

        // "R13" -> 13 (d(rN) occurrences), -1 for other pointer kinds
        private static int GeoBaseReg(string geo)
        {
            int r;
            if (geo != null && geo.Length > 1 && geo[0] == 'R' && int.TryParse(geo.Substring(1), out r)) return r;
            return -1;
        }

        // 68k RAM variables: abs.w operands (sign extended) and abs.l operands, both cut to 24 bits (CPU32 address bus),
        // so ($B486).w, ($FFFFB486).l and the table list's $00FFB486 are the same address
        private static Dictionary<uint, List<SplitPtrOcc>> BuildM68kWordIndex(byte[] buf, long dataLo, long dataHi)
        {
            Dictionary<uint, List<SplitPtrOcc>> idx = new Dictionary<uint, List<SplitPtrOcc>>();
            for (int p = 0; p + 4 <= buf.Length; p += 2)
            {
                if (p >= dataLo && p < dataHi) continue;
                Insn ins = M68kDecoder.Decode(buf, p);
                if (ins == null) continue;
                foreach (InsnOperand o in ins.Operands)
                {
                    if (o.Kind != OperandKind.AbsWord || o.Size != 2) continue;
                    uint v = unchecked((uint)(int)(short)(buf[o.Pos] << 8 | buf[o.Pos + 1])) & 0xFFFFFF;
                    SplitPtrOcc s = new SplitPtrOcc();
                    s.Ptr = v;
                    s.Start = o.Pos;
                    s.Off = new int[] { 0, 1 };
                    s.Back = o.Pos - ins.Pos;
                    s.Geo = "M68KW:" + ins.Mnem + ":" + s.Back.ToString();
                    List<SplitPtrOcc> l;
                    if (!idx.TryGetValue(v, out l)) { l = new List<SplitPtrOcc>(); idx[v] = l; }
                    l.Add(s);
                }
            }
            return idx;
        }

        // 32 bit values at even positions -> positions (pointer table lookups without scanning the bin)
        private static Dictionary<uint, List<int>> BuildRawIndex(byte[] buf)
        {
            Dictionary<uint, List<int>> idx = new Dictionary<uint, List<int>>(buf.Length / 4);
            for (int p = 0; p + 4 <= buf.Length; p += 2)
            {
                uint v = (uint)(buf[p] << 24 | buf[p + 1] << 16 | buf[p + 2] << 8 | buf[p + 3]);
                if (v == 0 || v == 0xFFFFFFFF) continue;
                List<int> l;
                if (!idx.TryGetValue(v, out l)) { l = new List<int>(1); idx[v] = l; }
                if (l.Count < 16) l.Add(p);
            }
            return idx;
        }

        // 68k: every 32 bit address operand (abs.l, #imm.l, full index base displacement) of instructions decoded at
        // every even position, indexed by the address
        private static Dictionary<uint, List<SplitPtrOcc>> BuildM68kIndex(byte[] buf)
        {
            return BuildM68kIndex(buf, 0, 0);
        }

        // dataLo..dataHi: calibration area (the template's tables). Instructions are not decoded there: data that
        // happens to look like an instruction with an address operand would be taken for a code lookup.
        // Checked against IDA on P59: the decoder finds 6362 of IDA's 6363 code references, the only false
        // ones (21) were inside the calibration area.
        private static Dictionary<uint, List<SplitPtrOcc>> BuildM68kIndex(byte[] buf, long dataLo, long dataHi)
        {
            Dictionary<uint, List<SplitPtrOcc>> idx = new Dictionary<uint, List<SplitPtrOcc>>();
            for (int p = 0; p + 6 <= buf.Length; p += 2)
            {
                if (p >= dataLo && p < dataHi) continue;
                Insn ins = M68kDecoder.Decode(buf, p);
                if (ins == null) continue;
                foreach (InsnOperand o in ins.Operands)
                {
                    if (o.Size != 4 || (o.Kind != OperandKind.AbsLong && o.Kind != OperandKind.ImmLong && o.Kind != OperandKind.BaseDisp32)) continue;
                    uint v = (uint)(buf[o.Pos] << 24 | buf[o.Pos + 1] << 16 | buf[o.Pos + 2] << 8 | buf[o.Pos + 3]);
                    SplitPtrOcc s = new SplitPtrOcc();
                    s.Ptr = v;
                    s.Start = o.Pos;
                    s.Off = new int[] { 0, 1, 2, 3 };
                    s.Back = o.Pos - ins.Pos;
                    s.Geo = "M68K:" + ins.Mnem + ":" + s.Back.ToString();
                    List<SplitPtrOcc> l;
                    if (!idx.TryGetValue(v, out l)) { l = new List<SplitPtrOcc>(); idx[v] = l; }
                    l.Add(s);
                    // $FFFFxxxx (RAM / registers) also by its 24 bit address, as in the table lists (CPU32)
                    if ((v & 0xFF000000) == 0xFF000000)
                    {
                        uint v24 = v & 0xFFFFFF;
                        if (!idx.TryGetValue(v24, out l)) { l = new List<SplitPtrOcc>(); idx[v24] = l; }
                        l.Add(s);
                    }
                }
            }
            return idx;
        }

        private static uint DecodePtr(BinInfo bi, int start, Pat p, bool msb)
        {
            byte[] buf = bi.Bin.Buf;
            int[] q = p.APos;
            if (q.Length == 2 && p.Plain16)
                return (uint)(msb ? (buf[start + q[0]] << 8 | buf[start + q[1]]) : (buf[start + q[1]] << 8 | buf[start + q[0]]));
            if (q.Length == 2 && p.AbsWord)
            {
                // 68k absolute short, sign extended (TableSeek.AbsWord)
                int w = msb ? (short)(buf[start + q[0]] << 8 | buf[start + q[1]]) : (short)(buf[start + q[1]] << 8 | buf[start + q[0]]);
                return unchecked((uint)w) & p.AddrMask;
            }
            if (q.Length == 2)
            {
                // d(r2) / d(r13): base register of this bin + signed 16 bit displacement (TableSeek.BaseReg)
                uint bv;
                if (p.BaseReg < 0 || bi.Bases == null || !bi.Bases.TryGetValue(p.BaseReg, out bv)) return uint.MaxValue;
                int d16 = msb ? (short)(buf[start + q[0]] << 8 | buf[start + q[1]]) : (short)(buf[start + q[1]] << 8 | buf[start + q[0]]);
                return unchecked(bv + (uint)d16);
            }
            if (q.Length == 3)
            {
                // VLE: hi byte and signed 16 bit displacement
                int hi = buf[start + q[0]];
                int disp = msb ? (short)(buf[start + q[1]] << 8 | buf[start + q[2]]) : (short)(buf[start + q[2]] << 8 | buf[start + q[1]]);
                return unchecked((uint)((hi << 16) + disp));
            }
            uint ptr;
            if (msb)
                ptr = (uint)(buf[start + q[0]] << 24 | buf[start + q[1]] << 16 | buf[start + q[2]] << 8 | buf[start + q[3]]);
            else
                ptr = (uint)(buf[start + q[3]] << 24 | buf[start + q[2]] << 16 | buf[start + q[1]] << 8 | buf[start + q[0]]);
            if (p.Signed)
            {
                ushort w = (ushort)(buf[start + q[2]] << 8 | buf[start + q[3]]);
                if (w > 0x8000) ptr -= 0x10000;
            }
            return ptr & p.AddrMask;
        }
    }


    public enum PpcCodeMode { Blank, Data, Standard, VLE }

    // One continuous area of code written in a single PowerPC instruction set
    public class PpcRegion
    {
        public uint Start;          // First byte (window aligned)
        public uint End;            // Exclusive
        public PpcCodeMode Mode;    // Standard (Book E, 32-bit opcodes) or VLE
        public int Hits;            // Strong signatures found inside the region
        public uint FirstHit;       // Address of the first strong signature
        public uint LastHit;        // Address of the last strong signature
        public uint Length { get { return End - Start; } }
    }

    // Result of splitting a PowerPC bin into standard PPC and VLE areas (e200 cores run both)
    public class PpcMixedModeResult
    {
        public List<PpcRegion> Regions = new List<PpcRegion>();     // Code areas only, ascending
        public long StdBytes;                   // Total size of standard PPC areas
        public long VleBytes;                   // Total size of VLE areas
        public bool IsMixed;                    // Both instruction sets present in significant amount
        public uint VleBreakpoint = uint.MaxValue;  // Start of the biggest VLE area = where VLE is mostly used
        public uint LastStdHit = uint.MaxValue;     // Last standard PPC signature before the breakpoint
        public uint FirstVleHit = uint.MaxValue;    // First VLE signature of the breakpoint area
    }

    public class CpuGuess
    {
        public string Name;
        public double Score;        // Higher = more likely (average log10 enrichment over random data)
        public double Confidence;   // 0..1, how far the best guess is from the second best
        public string Evidence;
        public PpcMixedModeResult Mixed;    // Only set for the PowerPC mixed mode guess of a single bin
        public AddressSpaceResult Space;    // Only set for PowerPC guesses of a single bin: where the CPU sees the bin
    }

    public static class CpuDetector
    {
        private class Sig
        {
            public byte[] Val;
            public byte[] Mask;
            public int Nibbles;     // Number of fixed nibbles, used for random-data probability
            public string Text;
        }

        private class Arch
        {
            public string Name;
            public int Align;
            public int[][] Pairs;       // Index pairs of signatures that must appear in balance in real code (prologue/epilogue, push/pop)
            public List<Sig> Sigs = new List<Sig>();
            public Arch(string name, int align, params string[] sigs)
            {
                Name = name;
                Align = align;
                foreach (string s in sigs) Sigs.Add(ParseSig(s));
            }
        }

        private static Sig ParseSig(string s)
        {
            string[] parts = s.Split(' ');
            Sig sig = new Sig();
            sig.Text = s;
            sig.Val = new byte[parts.Length];
            sig.Mask = new byte[parts.Length];
            for (int k = 0; k < parts.Length; k++)
            {
                int v = 0, m = 0;
                for (int c = 0; c < 2; c++)
                {
                    v <<= 4; m <<= 4;
                    if (parts[k][c] != '?')
                    {
                        v |= Convert.ToInt32(parts[k][c].ToString(), 16);
                        m |= 0xF;
                        sig.Nibbles++;
                    }
                }
                sig.Val[k] = (byte)v;
                sig.Mask[k] = (byte)m;
            }
            return sig;
        }

        private static readonly List<Arch> Archs = new List<Arch>
        {
            new Arch("PowerPC (BE, 32-bit opcodes)", 4,
                "4E 80 00 20",      // blr
                "7C 08 02 A6",      // mflr r0
                "7C 08 03 A6",      // mtlr r0
                "94 21 FF ??",      // stwu r1,-n(r1)
                "4E 80 04 20",      // bctr
                "38 21 ?? ??",      // addi r1,r1,n
                "80 01 ?? ??",      // lwz r0,d(r1)
                "90 01 ?? ??") { Pairs = new int[][] { new int[] { 1, 2 } } },     // stw r0,d(r1); pair mflr/mtlr
            new Arch("PowerPC VLE (BE, 16/32-bit opcodes)", 2,
                "00 04",            // se_blr
                "00 80",            // se_mflr r0
                "00 90") { Pairs = new int[][] { new int[] { 1, 2 } } },           // se_mtlr r0; pair mflr/mtlr
            new Arch("Motorola 68k / CPU32 / ColdFire (BE)", 2,
                "4E 75",            // rts
                "4E 73",            // rte
                "4E 56 ?? ??",      // link a6
                "4E 5E",            // unlk a6
                "4E B9 ?? ?? ?? ??",// jsr abs.l
                "48 E7 ?? ??",      // movem.l regs,-(sp)
                "4C DF ?? ??",      // movem.l (sp)+,regs
                "4E 71") { Pairs = new int[][] { new int[] { 2, 3 }, new int[] { 5, 6 } } },           // nop; pairs link/unlk, movem save/restore
            new Arch("Renesas SuperH SH-2/SH-4 (BE)", 2,
                "00 0B",            // rts
                "00 0B 00 09",      // rts + nop in delay slot
                "00 09",            // nop
                "4F 22",            // sts.l pr,@-r15
                "4F 26",            // lds.l @r15+,pr
                "00 2B",            // rte
                "4? 0B") { Pairs = new int[][] { new int[] { 3, 4 } } },           // jsr @Rn; pair sts.l/lds.l pr
            new Arch("ARM (A32, LE)", 4,
                "1E FF 2F E1",      // bx lr
                "?? ?? 2D E9",      // push {..}
                "?? ?? BD E8",      // pop {..}
                "04 E0 2D E5",      // push {lr}
                "04 E0 9D E4") { Pairs = new int[][] { new int[] { 1, 2 }, new int[] { 3, 4 } } },     // pop {lr}; pairs push/pop
            new Arch("ARM Thumb / Thumb-2 (LE)", 2,
                "70 47",            // bx lr
                "?? B5",            // push {..,lr}
                "?? BD",            // pop {..,pc}
                "00 BF") { Pairs = new int[][] { new int[] { 1, 2 } } },           // nop; pair push/pop
            new Arch("Infineon TriCore (LE)", 2,
                "00 90",            // ret
                "6D ??",            // call
                "1D ??",            // j
                "91 ??",            // movh.a
                "D9 ??"),           // lea
            new Arch("Infineon / ST C166 / C167 / ST10 (LE)", 2,
                "DB 00",            // rets (far return, the common one in C167 code)
                "DA 0? ?? ??",      // calls seg,addr
                "FA 0? ?? ??",      // jmps seg,addr
                "EA ?0 ?? ??",      // jmpa cc,addr
                "F2 F?",            // mov reg,mem
                "F6 F?",            // mov mem,reg
                "E6 F? ?? ??",      // mov reg,#data16
                "EC ??",            // push reg
                "FC ??") { Pairs = new int[][] { new int[] { 7, 8 } } },   // pair push/pop
            new Arch("Motorola 68HC11 (8-bit)", 1,
                "39",               // rts
                "3B",               // rti
                "BD ?? ??",         // jsr ext
                "7E ?? ??")         // jmp ext
        };

        public static List<CpuGuess> Identify(byte[] buf)
        {
            // 68HC11: 32 / 64 kB address spaces, each with its own vector table at the end
            List<Hc11Space> hc = Hc11CodeMap.DetectSpaces(buf);
            if (hc != null)
                return new List<CpuGuess> { new CpuGuess { Name = "Motorola 68HC11 (8-bit)", Score = 10, Confidence = 0.95,
                    Evidence = hc.Count.ToString() + " address space" + (hc.Count > 1 ? "s" : "") + " with valid vector tables (" + string.Join(", ", hc.Select(s => "file " + s.FileStart.ToString("X5") + " = CPU " + s.CpuBase.ToString("X4")).ToArray()) + ")" } };
            return IdentifyByStatistics(buf);
        }

        private static List<CpuGuess> IdentifyByStatistics(byte[] buf)
        {
            const int Block = 256;
            const int MaxBlocks = 8192;     // Sample at most 2 MB of non-blank data
            List<int> live = new List<int>();
            for (int b = 0; b < buf.Length; b += Block)
            {
                int end = Math.Min(b + Block, buf.Length);
                byte f = buf[b];
                bool uniform = true;
                for (int i = b + 1; i < end; i++)
                {
                    if (buf[i] != f) { uniform = false; break; }
                }
                if (!uniform) live.Add(b);
            }
            if (live.Count > MaxBlocks)
            {
                List<int> sampled = new List<int>();
                double step = (double)live.Count / MaxBlocks;
                for (int i = 0; i < MaxBlocks; i++) sampled.Add(live[(int)(i * step)]);
                live = sampled;
            }

            List<CpuGuess> guesses = new List<CpuGuess>();
            foreach (Arch arch in Archs)
            {
                long[] counts = new long[arch.Sigs.Count];
                long positions = 0;
                foreach (int b in live)
                {
                    int end = Math.Min(b + Block, buf.Length);
                    for (int pos = b; pos < end; pos += arch.Align)
                    {
                        positions++;
                        for (int s = 0; s < arch.Sigs.Count; s++)
                        {
                            Sig sig = arch.Sigs[s];
                            int len = sig.Val.Length;
                            if (pos + len > buf.Length) continue;
                            bool m = true;
                            for (int k = 0; k < len; k++)
                            {
                                if ((buf[pos + k] & sig.Mask[k]) != sig.Val[k]) { m = false; break; }
                            }
                            if (m) counts[s]++;
                        }
                    }
                }

                double total = 0;
                int strong = 0;
                StringBuilder ev = new StringBuilder();
                for (int s = 0; s < arch.Sigs.Count; s++)
                {
                    double expected = positions * Math.Pow(16, -arch.Sigs[s].Nibbles);
                    double enrich = (counts[s] + 1.0) / (expected + 1.0);
                    double sc = Math.Log10(enrich);
                    if (sc < 0) sc = 0;
                    if (sc > 2.5) sc = 2.5;     // One very common pattern must not dominate
                    if (sc >= 1.0) strong++;
                    total += sc;
                    if (counts[s] > 0)
                    {
                        if (ev.Length > 0) ev.Append(", ");
                        ev.Append(arch.Sigs[s].Text + " x" + counts[s]);
                    }
                }
                CpuGuess g = new CpuGuess();
                g.Name = arch.Name;
                // Mean enrichment, scaled by how many different signatures are really present
                // and by how balanced the prologue/epilogue pairs are (data does not balance, code does)
                double coverage = (double)strong / arch.Sigs.Count;
                double balance = 0.5;       // Neutral for architectures without pairs
                if (arch.Pairs != null && arch.Pairs.Length > 0)
                {
                    double bsum = 0;
                    foreach (int[] pr in arch.Pairs)
                    {
                        long ca = counts[pr[0]], cb = counts[pr[1]];
                        bsum += (ca > 0 && cb > 0) ? (double)Math.Min(ca, cb) / Math.Max(ca, cb) : 0;
                    }
                    balance = Math.Max(0.05, bsum / arch.Pairs.Length);     // Unbalanced pairs = probably data, not code
                }
                g.Score = (total / arch.Sigs.Count) * coverage * balance;
                g.Evidence = ev.ToString();
                guesses.Add(g);
            }

            guesses.Add(Mcs96Guess(buf));
            ApplyHeaderBonus(buf, guesses);
            AddMixedModeGuess(buf, guesses);

            guesses.Sort((x, y) => y.Score.CompareTo(x.Score));
            SetConfidence(guesses);
            AddAddressSpaceInfo(buf, guesses);
            MarkUnknown(guesses);
            return guesses;
        }

        // Intel MCS-96 family (80C196, Ford EEC-IV/V 8061/8065). The instructions are byte oriented, so single opcode
        // statistics do not tell it from other data. Calls and jumps have a 16 bit relative target instead: in real code
        // the byte before a call target is the RET (F0) of the previous function much more often than by chance.
        // Not tested with real Ford bins yet.
        private const string Mcs96Name = "Intel MCS-96 family (80C196, Ford 8061/8065)";

        private static CpuGuess Mcs96Guess(byte[] buf)
        {
            CpuGuess g = new CpuGuess();
            g.Name = Mcs96Name;
            int n = buf.Length;
            if (n < 4096) return g;

            long[] freq = new long[256];
            for (int i = 0; i < n; i++) freq[buf[i]]++;
            long used = n - freq[0xFF] - freq[0x00];
            if (used < 4096) return g;
            double retRate = Math.Max((double)freq[0xF0] / used, 0.0005);

            long total = 0, afterRet = 0;
            for (int i = 0; i + 3 <= n - 1; i++)
            {
                byte op = buf[i];
                if (op != 0xEF && op != 0xE7) continue;                     // LCALL / LJMP rel16
                long t = i + 3 + (short)(buf[i + 1] | (buf[i + 2] << 8));
                if (t <= 0 || t >= n) continue;
                total++;
                if (buf[t - 1] == 0xF0) afterRet++;
            }
            if (total < 200) return g;

            double enrich = ((double)afterRet / total) / retRate;
            double sc = Math.Log10(Math.Max(enrich, 1.0));
            if (sc > 2.5) sc = 2.5;
            double ratio = 0;
            if (freq[0xF2] > 0 && freq[0xF3] > 0)
                ratio = (double)Math.Min(freq[0xF2], freq[0xF3]) / Math.Max(freq[0xF2], freq[0xF3]);     // PUSHF / POPF come in pairs
            g.Score = sc * (0.6 + 0.4 * ratio);
            g.Evidence = "LCALL/LJMP x" + total.ToString() + " (" + (100.0 * afterRet / total).ToString("0") + " % of targets follow a RET)"
                + ", PUSHF x" + freq[0xF2].ToString() + ", POPF x" + freq[0xF3].ToString();
            return g;
        }

        private static void AddAddressSpaceInfo(byte[] buf, List<CpuGuess> sorted)
        {
            if (sorted.Count == 0 || !sorted[0].Name.StartsWith("PowerPC")) return;
            AddressSpaceResult sp = AddressSpaceDetector.FromCode(buf);
            if (!sp.Found || !sp.Confident) return;
            sorted[0].Space = sp;
            string line = DescribeSpace(sp);
            sorted[0].Evidence = string.IsNullOrEmpty(sorted[0].Evidence) ? line : line + ", " + sorted[0].Evidence;
        }

        // "CPU sees the bin from 0x00800000 ...; TableSeek Offset = -8388608 (-0x800000)". No commas, the dialog splits lines on ", "
        public static string DescribeSpace(AddressSpaceResult sp)
        {
            if (sp == null || !sp.Found) return "";
            long off = -sp.CpuBase;
            string offStr = off == 0 ? "0" : off.ToString() + " (" + (off < 0 ? "-0x" + (-off).ToString("X") : "0x" + off.ToString("X")) + ")";
            return "CPU sees the bin from 0x" + sp.CpuBase.ToString("X8") + " (" + sp.Votes.ToString() + " of " + sp.Total.ToString() + " lis/e_lis pointers inside the bin); TableSeek Offset = " + offStr;
        }

        // Combine several bins of the same platform: averages scores
        public static List<CpuGuess> IdentifyMany(List<byte[]> bufs)
        {
            Dictionary<string, CpuGuess> sum = new Dictionary<string, CpuGuess>();
            foreach (byte[] buf in bufs)
            {
                foreach (CpuGuess g in Identify(buf))
                {
                    CpuGuess s;
                    if (!sum.TryGetValue(g.Name, out s))
                    {
                        s = new CpuGuess();
                        s.Name = g.Name;
                        s.Evidence = g.Evidence;
                        sum[g.Name] = s;
                    }
                    s.Score += g.Score / bufs.Count;
                }
            }
            List<CpuGuess> res = sum.Values.ToList();
            res.Sort((x, y) => y.Score.CompareTo(x.Score));
            SetConfidence(res);
            MarkUnknown(res);
            return res;
        }

        // Confidence = how far the best guess is from the runner up. The mixed mode guess is made of the
        // two PowerPC guesses, so it is compared to the best guess of another CPU family instead.
        private static void SetConfidence(List<CpuGuess> sorted)
        {
            if (sorted.Count < 2 || sorted[0].Score <= 0) return;
            CpuGuess top = sorted[0];
            bool skipPpc = top.Name == MixedName;
            double second = 0;
            for (int i = 1; i < sorted.Count; i++)
            {
                if (skipPpc && sorted[i].Name.StartsWith("PowerPC")) continue;
                second = sorted[i].Score;
                break;
            }
            top.Confidence = Math.Max(0, Math.Min(1, (top.Score - second) / top.Score));
        }

        private const string MixedName = "PowerPC mixed mode (Book E + VLE)";

        // e200 cores (MPC55xx/56xx/57xx) run standard Book E code and VLE code side by side. Many bins boot
        // in standard mode and have the main application in VLE (or the other way around). Both instruction
        // sets have prologue/epilogue instructions that cannot be mistaken for the other set, so we count
        // those per window and join windows of the same kind to areas.
        //   Standard PPC (4 byte aligned): blr, mflr r0, mtlr r0, stwu r1,-N(r1)
        //   VLE (2 byte aligned): e_stwu rS,N(r1), e_lmw/e_stmw rS,N(r1)   (D8 form, opcode 6, invalid in standard PPC)
        public static PpcMixedModeResult AnalyzeRegions(byte[] buf)
        {
            return AnalyzeRegions(buf, 0x1000, 2, 16, 0x4000);
        }

        public static PpcMixedModeResult AnalyzeRegions(byte[] buf, int window, int minHits, int maxGapWindows, int minMixedBytes)
        {
            PpcMixedModeResult res = new PpcMixedModeResult();
            window = window & ~3;
            if (buf == null || buf.Length < 8 || window < 16) return res;

            int nWin = (buf.Length + window - 1) / window;
            PpcCodeMode[] mode = new PpcCodeMode[nWin];
            int[] hits = new int[nWin];
            int[] first = new int[nWin];
            int[] last = new int[nWin];

            for (int w = 0; w < nWin; w++)
            {
                int start = w * window;
                int end = Math.Min(start + window, buf.Length);
                int stdCnt = 0, vleCnt = 0;
                int stdFirst = -1, stdLast = -1, vleFirst = -1, vleLast = -1;

                int fillFF = 0, fill00 = 0;
                for (int i = start; i < end; i++)
                {
                    if (buf[i] == 0xFF) fillFF++;
                    else if (buf[i] == 0x00) fill00++;
                }

                int lastPos = Math.Min(end, buf.Length - 3);
                for (int i = start; i < lastPos; i += 2)
                {
                    byte a = buf[i];
                    byte b = buf[i + 1];
                    byte c = buf[i + 2];
                    byte d = buf[i + 3];
                    // VLE: D8 form (opcode 6) with RA=r1: e_stwu (06), e_lmw (08), e_stmw (09)
                    if (a >= 0x18 && a <= 0x1B && (b & 0x1F) == 0x01 && (c == 0x06 || c == 0x08 || c == 0x09))
                    {
                        vleCnt++;
                        if (vleFirst < 0) vleFirst = i;
                        vleLast = i;
                    }
                    if ((i & 3) == 0)
                    {
                        bool std = (a == 0x4E && b == 0x80 && c == 0x00 && d == 0x20)                   // blr
                                || (a == 0x7C && b == 0x08 && (c == 0x02 || c == 0x03) && d == 0xA6)    // mflr r0 / mtlr r0
                                || (a == 0x94 && b == 0x21 && c == 0xFF);                               // stwu r1,-N(r1)
                        if (std)
                        {
                            stdCnt++;
                            if (stdFirst < 0) stdFirst = i;
                            stdLast = i;
                        }
                    }
                }

                if (stdCnt >= minHits && stdCnt > vleCnt * 4)
                {
                    mode[w] = PpcCodeMode.Standard; hits[w] = stdCnt; first[w] = stdFirst; last[w] = stdLast;
                }
                else if (vleCnt >= minHits && vleCnt > stdCnt * 4)
                {
                    mode[w] = PpcCodeMode.VLE; hits[w] = vleCnt; first[w] = vleFirst; last[w] = vleLast;
                }
                else if (Math.Max(fillFF, fill00) * 100 >= 95 * (end - start))
                    mode[w] = PpcCodeMode.Blank;
                else
                    mode[w] = PpcCodeMode.Data;
            }

            // Join windows of the same instruction set. Short gaps of data/blank windows inside an area are bridged.
            PpcRegion cur = null;
            int curLastWin = -1;
            for (int w = 0; w < nWin; w++)
            {
                if (mode[w] != PpcCodeMode.Standard && mode[w] != PpcCodeMode.VLE) continue;
                if (cur != null && cur.Mode == mode[w] && (w - curLastWin - 1) <= maxGapWindows)
                {
                    cur.End = (uint)Math.Min((long)(w + 1) * window, buf.Length);
                }
                else
                {
                    if (cur != null) res.Regions.Add(cur);
                    cur = new PpcRegion();
                    cur.Mode = mode[w];
                    cur.Start = (uint)(w * window);
                    cur.End = (uint)Math.Min((long)(w + 1) * window, buf.Length);
                    cur.FirstHit = uint.MaxValue;
                }
                cur.Hits += hits[w];
                if ((uint)first[w] < cur.FirstHit) cur.FirstHit = (uint)first[w];
                if ((uint)last[w] > cur.LastHit || cur.LastHit == 0) cur.LastHit = (uint)last[w];
                curLastWin = w;
            }
            if (cur != null) res.Regions.Add(cur);

            PpcRegion bigVle = null;
            foreach (PpcRegion r in res.Regions)
            {
                if (r.Mode == PpcCodeMode.Standard) res.StdBytes += r.Length;
                else
                {
                    res.VleBytes += r.Length;
                    if (bigVle == null || r.Length > bigVle.Length) bigVle = r;
                }
            }
            res.IsMixed = res.StdBytes >= minMixedBytes && res.VleBytes >= minMixedBytes;
            if (bigVle != null)
            {
                res.VleBreakpoint = bigVle.Start;
                res.FirstVleHit = bigVle.FirstHit;
                foreach (PpcRegion r in res.Regions)
                {
                    if (r.Mode == PpcCodeMode.Standard && r.Start < bigVle.Start)
                    {
                        if (res.LastStdHit == uint.MaxValue || r.LastHit > res.LastStdHit) res.LastStdHit = r.LastHit;
                    }
                }
            }
            return res;
        }

        // "VLE mostly used from 0x178000; last standard PPC code at 0x1737D8". No commas, the dialog splits lines on ", "
        public static string DescribeBreakpoint(PpcMixedModeResult mm)
        {
            if (mm == null || mm.VleBreakpoint == uint.MaxValue) return "";
            string s = "VLE mostly used from 0x" + mm.VleBreakpoint.ToString("X6");
            if (mm.LastStdHit != uint.MaxValue)
                s += "; last standard PPC code at 0x" + mm.LastStdHit.ToString("X6");
            return s;
        }

        // One line per area, for example "Standard PPC 100000-174000 (7986 hits)"
        public static List<string> DescribeRegions(PpcMixedModeResult mm)
        {
            List<string> lines = new List<string>();
            if (mm == null) return lines;
            foreach (PpcRegion r in mm.Regions)
            {
                lines.Add((r.Mode == PpcCodeMode.VLE ? "VLE          " : "Standard PPC ") + r.Start.ToString("X6") + "-" + r.End.ToString("X6") + " (" + r.Hits.ToString() + " hits)");
            }
            return lines;
        }

        // Areas of one instruction set as a TableSeek.Range string, for example "000000-00D000,100000-174000"
        public static string RangeString(PpcMixedModeResult mm, PpcCodeMode wanted)
        {
            List<string> parts = new List<string>();
            if (mm != null)
            {
                foreach (PpcRegion r in mm.Regions)
                    if (r.Mode == wanted) parts.Add(r.Start.ToString("X") + "-" + r.End.ToString("X"));
            }
            return string.Join(",", parts.ToArray());
        }

        private static void AddMixedModeGuess(byte[] buf, List<CpuGuess> guesses)
        {
            PpcMixedModeResult mm = AnalyzeRegions(buf);
            if (!mm.IsMixed) return;

            double best = 0;
            foreach (CpuGuess g in guesses)
                if (g.Name.StartsWith("PowerPC") && g.Score > best) best = g.Score;

            CpuGuess m = new CpuGuess();
            m.Name = MixedName;
            m.Score = best + 1.0;       // Strong signatures of both instruction sets in separate areas outweigh the single mode scores
            m.Mixed = mm;
            List<string> ev = new List<string>();
            ev.Add(DescribeBreakpoint(mm));
            ev.AddRange(DescribeRegions(mm));
            ev.Add("TableSeek Range for VLE: " + RangeString(mm, PpcCodeMode.VLE));
            ev.Add("TableSeek Range for standard PPC: " + RangeString(mm, PpcCodeMode.Standard));
            m.Evidence = string.Join(", ", ev.ToArray());
            guesses.Add(m);
        }

        // If nothing scores clearly above random data, say so instead of presenting a weak winner
        private static void MarkUnknown(List<CpuGuess> guesses)
        {
            const double MinScore = 0.3;
            if (guesses.Count == 0 || guesses[0].Score >= MinScore) return;
            CpuGuess u = new CpuGuess();
            u.Name = "Unknown (no known architecture pattern found)";
            u.Score = 0;
            u.Confidence = 0;
            u.Evidence = "best weak match was " + guesses[0].Name + " (score " + guesses[0].Score.ToString("0.00") + ")";
            guesses[0].Confidence = 0;
            guesses.Insert(0, u);
        }

        public static string FormatReport(List<CpuGuess> guesses, int top)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < guesses.Count && i < top; i++)
            {
                sb.AppendLine((i + 1).ToString() + ". " + guesses[i].Name + "  score " + guesses[i].Score.ToString("0.00")
                    + (i == 0 ? "  confidence " + guesses[i].Confidence.ToString("0%") : "")
                    + (string.IsNullOrEmpty(guesses[i].Evidence) ? "" : "  [" + guesses[i].Evidence + "]"));
            }
            return sb.ToString();
        }

        private static void ApplyHeaderBonus(byte[] buf, List<CpuGuess> guesses)
        {
            // MPC55xx/56xx boot header (RCHW): 0x005A or 0x015A at one of the fixed boot offsets.
            // The VLE bit tells in which mode the core boots: 0x015A = VLE, 0x005A = standard Book E.
            // Only the matching PowerPC guess gets the bonus, the other mode is decided by the area analysis.
            int[] bamOffsets = { 0x0, 0x4000, 0x10000, 0x20000, 0x40000 };
            foreach (int o in bamOffsets)
            {
                if (o + 1 < buf.Length && buf[o + 1] == 0x5A && (buf[o] == 0x00 || buf[o] == 0x01))
                {
                    bool bootVle = buf[o] == 0x01;
                    foreach (CpuGuess g in guesses)
                    {
                        if (g.Name.StartsWith("PowerPC") && g.Name.StartsWith("PowerPC VLE") == bootVle) g.Score += 2.0;
                    }
                    break;
                }
            }
            // Cortex-M vector table: initial SP in SRAM, odd reset vector
            if (buf.Length > 8)
            {
                uint sp = BitConverter.ToUInt32(buf, 0);
                uint rst = BitConverter.ToUInt32(buf, 4);
                if (sp >= 0x20000000 && sp < 0x30000000 && (rst & 1) == 1 && rst < 0x10000000)
                {
                    foreach (CpuGuess g in guesses)
                        if (g.Name.StartsWith("ARM Thumb")) g.Score += 2.0;
                }
            }
        }
    }
}
