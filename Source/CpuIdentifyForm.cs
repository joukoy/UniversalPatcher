// CpuIdentifyForm.cs
// Result dialog for CpuDetector. Replaces MessageBox.Show(CpuDetector.FormatReport(...)).
//
// Usage:
//   var guesses = CpuDetector.IdentifyMany(bufs);      // or CpuDetector.Identify(buf)
//   CpuIdentifyForm.ShowResult(this, guesses);
//   CpuIdentifyForm.ShowResult(this, guesses, buf, fileName);   // single bin: base registers + IDA setup export
//
// For PowerPC bins that have both standard PPC and VLE code the headline is followed by a line telling
// where VLE is mostly used, and the evidence box lists the areas of each instruction set.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace UniversalPatcher
{
    public class CpuIdentifyForm : Form
    {
        private List<CpuGuess> guesses;
        private byte[] buf;         // Single bin: base register report and IDA setup export
        private string fileName;
        private Label lblTop;
        private Label lblSub;
        private ListView list;
        private TextBox txtEvidence;

        public static void ShowResult(IWin32Window owner, List<CpuGuess> guesses)
        {
            ShowResult(owner, guesses, null, null);
        }

        public static void ShowResult(IWin32Window owner, List<CpuGuess> guesses, byte[] buf, string fileName)
        {
            using (CpuIdentifyForm f = new CpuIdentifyForm(guesses, buf, fileName))
            {
                if (owner != null) f.ShowDialog(owner);
                else f.ShowDialog();
            }
        }

        public CpuIdentifyForm(List<CpuGuess> guesses) : this(guesses, null, null)
        {
        }

        public CpuIdentifyForm(List<CpuGuess> guesses, byte[] buf, string fileName)
        {
            this.guesses = guesses;
            this.buf = buf;
            this.fileName = fileName;

            Text = "CPU identification";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(760, 520);
            MinimumSize = new Size(560, 400);
            ShowInTaskbar = false;
            MinimizeBox = false;

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 5;
            layout.Padding = new Padding(10);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            Controls.Add(layout);

            lblTop = new Label();
            lblTop.Dock = DockStyle.Fill;
            lblTop.TextAlign = ContentAlignment.MiddleLeft;
            lblTop.Font = new Font(Font.FontFamily, 12f, FontStyle.Bold);
            layout.Controls.Add(lblTop, 0, 0);

            lblSub = new Label();
            lblSub.Dock = DockStyle.Fill;
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            lblSub.ForeColor = SystemColors.ControlDarkDark;
            layout.Controls.Add(lblSub, 0, 1);

            list = new ListView();
            list.Dock = DockStyle.Fill;
            list.View = View.Details;
            list.FullRowSelect = true;
            list.GridLines = true;
            list.HideSelection = false;
            list.MultiSelect = false;
            list.Columns.Add("#", 35, HorizontalAlignment.Right);
            list.Columns.Add("CPU / instruction set", 360, HorizontalAlignment.Left);
            list.Columns.Add("Score", 70, HorizontalAlignment.Right);
            list.Columns.Add("Confidence", 90, HorizontalAlignment.Right);
            list.SelectedIndexChanged += List_SelectedIndexChanged;
            layout.Controls.Add(list, 0, 2);

            txtEvidence = new TextBox();
            txtEvidence.Dock = DockStyle.Fill;
            txtEvidence.Multiline = true;
            txtEvidence.ReadOnly = true;
            txtEvidence.ScrollBars = ScrollBars.Vertical;
            txtEvidence.Font = new Font(FontFamily.GenericMonospace, 9f);
            txtEvidence.BackColor = SystemColors.Window;
            layout.Controls.Add(txtEvidence, 0, 3);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            layout.Controls.Add(buttons, 0, 4);

            Button btnOk = new Button();
            btnOk.Text = "OK";
            btnOk.Width = 90;
            btnOk.DialogResult = DialogResult.OK;
            buttons.Controls.Add(btnOk);

            Button btnCopy = new Button();
            btnCopy.Text = "Copy report";
            btnCopy.Width = 100;
            btnCopy.Click += BtnCopy_Click;
            buttons.Controls.Add(btnCopy);

            if (buf != null)
            {
                Button btnIda = new Button();
                btnIda.Text = "IDA setup...";
                btnIda.Width = 100;
                btnIda.Click += BtnIda_Click;
                buttons.Controls.Add(btnIda);

                Button btnRegs = new Button();
                btnRegs.Text = "Base registers";
                btnRegs.Width = 110;
                btnRegs.Click += BtnRegs_Click;
                buttons.Controls.Add(btnRegs);
            }

            AcceptButton = btnOk;
            CancelButton = btnOk;

            FillList();
        }

        private void FillList()
        {
            for (int i = 0; i < guesses.Count; i++)
            {
                CpuGuess g = guesses[i];
                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(g.Name);
                item.SubItems.Add(g.Score.ToString("0.00"));
                item.SubItems.Add(g.Confidence > 0 ? g.Confidence.ToString("0%") : "");
                if (i == 0) item.Font = new Font(list.Font, FontStyle.Bold);
                else if (g.Score < 0.05) item.ForeColor = SystemColors.GrayText;
                list.Items.Add(item);
            }

            if (guesses.Count == 0)
            {
                lblTop.Text = "No result";
                return;
            }

            CpuGuess top = guesses[0];
            if (top.Name.StartsWith("Unknown"))
            {
                lblTop.Text = "No known CPU pattern found";
                lblTop.ForeColor = Color.DarkRed;
            }
            else
            {
                lblTop.Text = "Most likely: " + top.Name + (top.Confidence > 0 ? "   (confidence " + top.Confidence.ToString("0%") + ")" : "");
                lblTop.ForeColor = top.Confidence >= 0.5 ? Color.DarkGreen : Color.DarkOrange;
            }
            List<string> sub = new List<string>();
            if (top.Mixed != null)
            {
                // Share of VLE in the code areas, and where VLE takes over
                long codeBytes = top.Mixed.StdBytes + top.Mixed.VleBytes;
                int vlePercent = codeBytes > 0 ? (int)(top.Mixed.VleBytes * 100 / codeBytes) : 0;
                sub.Add(CpuDetector.DescribeBreakpoint(top.Mixed) + " (VLE " + vlePercent.ToString() + " % of the code area)");
            }
            if (top.Space != null)
                sub.Add("CPU sees the bin from 0x" + top.Space.CpuBase.ToString("X8"));
            lblSub.Text = string.Join("   |   ", sub.ToArray());
            list.Items[0].Selected = true;
        }

        private void List_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (list.SelectedIndices.Count == 0) return;
            CpuGuess g = guesses[list.SelectedIndices[0]];
            if (string.IsNullOrEmpty(g.Evidence))
            {
                txtEvidence.Text = "(no signatures matched)";
                return;
            }
            // One matched signature (or code area) per line
            txtEvidence.Text = g.Evidence.Replace(", ", Environment.NewLine);
        }

        // CPU base of the best PowerPC guess, 0 if not known
        private long CpuBase()
        {
            foreach (CpuGuess g in guesses)
                if (g.Space != null && g.Space.Found) return g.Space.CpuBase;
            return 0;
        }

        private void BtnRegs_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                txtEvidence.Text = BaseRegisterScanner.Report(buf, CpuBase());
            }
            catch (Exception ex)
            {
                txtEvidence.Text = "Error: " + ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // Help file (bin facts for disassembly) + IDAPython script for the initial setup
        private void BtnIda_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Title = "Save IDA setup script (the help file is saved next to it)";
                    sfd.Filter = "IDAPython script (*.py)|*.py";
                    string bn = string.IsNullOrEmpty(fileName) ? "bin" : Path.GetFileNameWithoutExtension(fileName);
                    sfd.FileName = bn + "-ida-setup.py";
                    if (!string.IsNullOrEmpty(fileName)) sfd.InitialDirectory = Path.GetDirectoryName(fileName);
                    if (sfd.ShowDialog(this) != DialogResult.OK) return;
                    Cursor = Cursors.WaitCursor;
                    string help = Path.Combine(Path.GetDirectoryName(sfd.FileName), Path.GetFileNameWithoutExtension(sfd.FileName) + ".txt");
                    IdaSetupExport.Write(buf, fileName, guesses, sfd.FileName, help);
                    txtEvidence.Text = "Saved:" + Environment.NewLine + sfd.FileName + Environment.NewLine + help + Environment.NewLine + Environment.NewLine +
                        File.ReadAllText(help);
                }
            }
            catch (Exception ex)
            {
                txtEvidence.Text = "Error: " + ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                foreach (CpuGuess g in guesses)
                {
                    sb.AppendLine(g.Name + "  score " + g.Score.ToString("0.00") + (g.Confidence > 0 ? "  confidence " + g.Confidence.ToString("0%") : ""));
                    if (!string.IsNullOrEmpty(g.Evidence))
                        sb.AppendLine("    " + g.Evidence.Replace(", ", Environment.NewLine + "    "));
                }
                Clipboard.SetText(sb.ToString());
            }
            catch { }
        }
    }

    // Help file + IDAPython setup script for disassembling a bin: CPU, where the CPU sees the bin (load address),
    // standard / VLE code areas, base register values. The script works with IDA 6.x and 7.x+ API names.
    public static class IdaSetupExport
    {
        public static void Write(byte[] buf, string binFile, List<CpuGuess> guesses, string pyFile, string helpFile)
        {
            CpuGuess top = guesses != null && guesses.Count > 0 ? guesses[0] : null;
            bool isPpc = top != null && top.Name.Contains("PowerPC");
            long cpuBase = 0;
            if (guesses != null)
                foreach (CpuGuess g in guesses)
                    if (g.Space != null && g.Space.Found) { cpuBase = g.Space.CpuBase; break; }
            long ea = cpuBase;
            long eaMax = cpuBase + buf.Length;
            PpcMixedModeResult mm = guesses == null ? null : guesses.Where(g => g.Mixed != null).Select(g => g.Mixed).FirstOrDefault();
            List<PpcRegion> code = mm != null ? mm.Regions : new List<PpcRegion>();
            if (code.Count > 0)
            {
                ea = cpuBase + code.Min(r => (long)r.Start);
                eaMax = cpuBase + code.Max(r => (long)r.End);
            }
            List<BaseRegInfo> regs = isPpc ? BaseRegisterScanner.Analyze(buf, true) : new List<BaseRegInfo>();

            // Help file
            StringBuilder h = new StringBuilder();
            h.AppendLine("Disassembly help for " + (binFile ?? "bin") + "   (UniversalPatcher " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + ")");
            h.AppendLine("File size:          0x" + buf.Length.ToString("X") + " (" + buf.Length.ToString() + " bytes)");
            h.AppendLine("CPU:                " + (top != null ? top.Name + (top.Confidence > 0 ? " (confidence " + top.Confidence.ToString("0%") + ")" : "") : "unknown"));
            h.AppendLine("Load address:       0x" + cpuBase.ToString("X8") + "   (CPU address of file offset 0)");
            h.AppendLine("ea / ea_max:        0x" + ea.ToString("X8") + " - 0x" + eaMax.ToString("X8") + "   (code area as IDA sees it, ea_max exclusive)");
            if (code.Count > 0)
            {
                h.AppendLine();
                h.AppendLine("Code areas (file offset / IDA address):");
                foreach (PpcRegion r in code)
                    h.AppendLine("  " + r.Mode.ToString().PadRight(9) + r.Start.ToString("X8") + "-" + r.End.ToString("X8") + "   " +
                        ((long)r.Start + cpuBase).ToString("X8") + "-" + ((long)r.End + cpuBase).ToString("X8"));
                if (mm.IsMixed) h.AppendLine("  " + CpuDetector.DescribeBreakpoint(mm));
            }
            if (isPpc)
            {
                h.AppendLine();
                h.AppendLine(BaseRegisterScanner.Report(buf, cpuBase).TrimEnd());
            }
            h.AppendLine();
            h.AppendLine("IDA setup:");
            if (isPpc)
            {
                h.AppendLine("  1. Open the bin, 'Binary file', processor 'PowerPC big-endian [ppc]'");
                h.AppendLine("  2. Loading segment 0, loading offset 0x" + cpuBase.ToString("X") + " (= load address above)");
                h.AppendLine("  3. File > Script file: " + Path.GetFileName(pyFile));
                h.AppendLine("     It marks the VLE areas, creates code in ea..ea_max and turns d(rN) displacements into");
                h.AppendLine("     offsets from the base registers, so RAM variables get cross references.");
            }
            else
            {
                h.AppendLine("  Open the bin as 'Binary file', processor " + (top != null && top.Name.StartsWith("Motorola 68k") ? "'Motorola 68330 [68330]' (CPU32)" : "for the CPU above") + ", loading offset 0x" + cpuBase.ToString("X"));
            }
            h.AppendLine();
            h.AppendLine("The script also creates RAM segments around the base registers that point outside the bin");
            h.AppendLine("(reg +-32 kB, 64 kB aligned), like the RAM/XRAM segments in the i6l scripts.");
            h.AppendLine();
            h.AppendLine("ea / ea_max: first address the script processes and the end (exclusive), as IDA addresses");
            h.AppendLine("(load address + file offset). Whole bin: load address .. load address + file size.");
            h.AppendLine("Code only: start / end of the code areas listed above. Data areas outside it are not");
            h.AppendLine("turned into code.");
            File.WriteAllText(helpFile, h.ToString());

            // Script
            StringBuilder s = new StringBuilder();
            s.AppendLine("# IDA setup for " + Path.GetFileName(binFile ?? "bin") + ", generated by UniversalPatcher " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            s.AppendLine("# Load the bin as binary file, processor PowerPC big-endian, loading offset = CPU_BASE, then run this script.");
            s.AppendLine("# Works with IDA 6.x and 7.x+ API names.");
            s.AppendLine("import idc, idaapi, idautils");
            s.AppendLine();
            s.AppendLine("CPU_BASE = 0x" + cpuBase.ToString("X8") + "   # IDA address of file offset 0");
            s.AppendLine("EA       = 0x" + ea.ToString("X8") + "   # first address to process");
            s.AppendLine("EA_MAX   = 0x" + eaMax.ToString("X8") + "   # end, exclusive");
            s.AppendLine("# Code areas (IDA addresses): (start, end, is_vle)");
            s.AppendLine("CODE = [");
            foreach (PpcRegion r in code)
                s.AppendLine("    (0x" + ((long)r.Start + cpuBase).ToString("X8") + ", 0x" + ((long)r.End + cpuBase).ToString("X8") + ", " + (r.Mode.ToString().ToUpper().Contains("VLE") ? "True" : "False") + "),");
            s.AppendLine("]");
            s.AppendLine("# Base registers: address = reg + signed 16 bit displacement. Check the help file for OTHER VALUES FOUND.");
            s.AppendLine("BASE_REGS = {");
            foreach (BaseRegInfo bi in regs)
                if (bi.Pos >= 0 && (bi.Reg == 2 || bi.Reg == 13 || bi.StartupBlock))
                    s.AppendLine("    " + bi.Reg.ToString() + ": 0x" + bi.Value.ToString("X8") + ",   # set at 0x" + ((long)bi.Pos + cpuBase).ToString("X8") + (bi.Ambiguous ? "  CHECK: other values found" : ""));
            s.AppendLine("}");
            // RAM segments around the base registers that point outside the bin (d(rN) reaches reg +-32 kB),
            // so the offsets get cross references. Same idea as the RAM/XRAM segments of the i6l scripts
            List<long[]> segs = new List<long[]>();
            foreach (BaseRegInfo bi in regs)
            {
                if (bi.Pos < 0 || !(bi.Reg == 2 || bi.Reg == 13 || bi.StartupBlock)) continue;
                long v = bi.Value;
                if (v >= cpuBase && v < cpuBase + buf.Length) continue;      // Inside the bin (r2 in flash)
                long st = Math.Max(0, (v - 0x8000) & ~0xFFFFL);
                long en = (v + 0x8000 + 0xFFFF) & ~0xFFFFL;
                segs.Add(new long[] { st, en });
            }
            segs.Sort((x, y) => x[0].CompareTo(y[0]));
            List<long[]> merged = new List<long[]>();
            foreach (long[] sg in segs)
            {
                if (merged.Count > 0 && sg[0] <= merged[merged.Count - 1][1]) merged[merged.Count - 1][1] = Math.Max(merged[merged.Count - 1][1], sg[1]);
                else merged.Add(new long[] { sg[0], sg[1] });
            }
            s.AppendLine("# RAM segments (start, end, name): base register areas outside the bin");
            s.AppendLine("SEGMENTS = [");
            for (int i = 0; i < merged.Count; i++)
                s.AppendLine("    (0x" + merged[i][0].ToString("X8") + ", 0x" + merged[i][1].ToString("X8") + ", 'RAM" + (merged.Count > 1 ? "_" + (i + 1).ToString() : "") + "'),");
            s.AppendLine("]");
            s.Append(IdaScriptBody);
            File.WriteAllText(pyFile, s.ToString());
        }

        private const string IdaScriptBody = @"
IDA7 = hasattr(idc, 'split_sreg_range')

def set_vle(start, end, on):
    # IDA PowerPC: VLE is selected with the 'vle' segment register
    if IDA7:
        idc.split_sreg_range(start, 'vle', 1 if on else 0, idc.SR_user)
        idc.split_sreg_range(end, 'vle', 0, idc.SR_user)
    else:
        idc.SetRegEx(start, 'vle', 1 if on else 0, idc.SR_user)
        idc.SetRegEx(end, 'vle', 0, idc.SR_user)

def make_code(ea):
    return idc.create_insn(ea) if IDA7 else idc.MakeCode(ea)

def decode(ea):
    if IDA7:
        insn = idaapi.insn_t()
        return insn if idaapi.decode_insn(insn, ea) > 0 else None
    return idautils.DecodeInstruction(ea)

def op_offset(ea, n, base):
    # 0x82 = REF_OFF32 | REFINFO_NOBASE, same as the E41 / E99 Reg Offset scripts
    if IDA7:
        idc.op_offset(ea, n, 0x82, -1, base, 0)
    else:
        idc.OpOffEx(ea, n, 0x82, -1, base, 0)

def is_code(ea):
    return idc.is_code(idc.get_full_flags(ea)) if IDA7 else idc.isCode(idc.GetFlags(ea))

def next_head(ea, maxea):
    return idc.next_head(ea, maxea) if IDA7 else idc.NextHead(ea, maxea)

def add_seg(start, end, name):
    if IDA7:
        if idaapi.getseg(start) is None:
            idc.add_segm_ex(start, end, 0, 1, idaapi.saRelPara, idaapi.scPub, idc.ADDSEG_NOSREG)
        idc.set_segm_name(start, name)
        idc.set_segm_class(start, 'DATA')
    else:
        if idc.SegStart(start) == idc.BADADDR:
            idc.SegCreate(start, end, 0, 1, idc.saRelPara, idc.scPub)
        idc.SegRename(start, name)
        idc.SegClass(start, 'DATA')

# 0. RAM segments
for (start, end, name) in SEGMENTS:
    add_seg(start, end, name)

# 1. VLE areas
for (start, end, vle) in CODE:
    if vle:
        set_vle(start, end, True)

# 2. Code in ea..ea_max (only inside the code areas when they are known)
areas = [(s, e) for (s, e, v) in CODE] or [(EA, EA_MAX)]
for (start, end) in areas:
    ea = max(start, EA)
    while ea < min(end, EA_MAX):
        n = make_code(ea)
        ea += n if n and n > 0 else 2
if IDA7:
    idaapi.auto_wait()
else:
    idc.Wait()

# 3. d(rN) and addi rX,rN,imm: displacement -> offset from the base register value
cnt = 0
ea = EA
while ea != idc.BADADDR and ea < EA_MAX:
    if is_code(ea):
        insn = decode(ea)
        if insn is not None:
            ops = insn.ops if IDA7 else insn.Operands
            for n in range(3):
                op = ops[n]
                if op.type == idc.o_displ and op.reg in BASE_REGS:
                    op_offset(ea, n, BASE_REGS[op.reg]); cnt += 1
                elif n > 0 and op.type == idc.o_imm and ops[n - 1].type == idc.o_reg and ops[n - 1].reg in BASE_REGS:
                    op_offset(ea, n, BASE_REGS[ops[n - 1].reg]); cnt += 1
    ea = next_head(ea, EA_MAX)
print('Base register offsets: %d' % cnt)
";
    }
}
