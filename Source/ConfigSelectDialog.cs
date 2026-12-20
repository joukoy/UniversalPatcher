using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversalPatcher
{
    public static class ConfigSelectDialog
    {
        /// <summary>Returns false if cancelled. Either list may be empty (= nothing selected).
        /// User can add own definition files with "Add..." buttons.</summary>
        public static bool Show(string title, string binName,
            List<string> tunerFiles, List<string> tunerPre,
            List<string> seekFiles, List<string> seekPre,
            out List<string> selTuner, out List<string> selSeek, out bool skipDuplicates)
        {
            selTuner = new List<string>();
            selSeek = new List<string>();
            skipDuplicates = true;
            using (Form f = new Form())
            {
                f.Text = title;
                f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.Sizable;
                f.MinimizeBox = false;
                f.MaximizeBox = false;
                f.ShowIcon = false;
                f.ShowInTaskbar = false;
                f.ClientSize = new Size(560, 500);
                f.MinimumSize = new Size(420, 400);

                TableLayoutPanel tlp = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 7,
                    Padding = new Padding(10)
                };
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));       //Header
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));       //Tuner label + buttons
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50));    //Tuner list
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));       //Seek label + buttons
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50));    //Seek list
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));       //Skip duplicates
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));       //OK / Cancel

                Label lbl = new Label
                {
                    Text = "Select definition files to load for " + binName,
                    AutoSize = true,
                    Font = new Font(f.Font, FontStyle.Bold),
                    Margin = new Padding(0, 0, 0, 8)
                };

                ToolTip tip = new ToolTip();
                CheckedListBox clbT = MakeList(tunerFiles, tunerPre, tip);
                CheckedListBox clbS = MakeList(seekFiles, seekPre, tip);

                string tunerDir = TunerPaths.Root;
                string seekDir = XmlPaths.Root;

                tlp.Controls.Add(lbl, 0, 0);
                tlp.Controls.Add(MakeHeader("Tuner configs (upx/xml):", clbT, tunerDir, "Select Tuner config files", tip), 0, 1);
                tlp.Controls.Add(clbT, 0, 2);
                tlp.Controls.Add(MakeHeader("TableSeek files:", clbS, seekDir, "Select TableSeek files", tip), 0, 3);
                tlp.Controls.Add(clbS, 0, 4);

                CheckBox chk = new CheckBox
                {
                    Text = "Skip duplicate tables (same table name already loaded)",
                    AutoSize = true,
                    Checked = true,
                    Margin = new Padding(0, 8, 0, 4)
                };
                tlp.Controls.Add(chk, 0, 5);

                FlowLayoutPanel flowOk = new FlowLayoutPanel
                {
                    FlowDirection = FlowDirection.RightToLeft,
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    Margin = new Padding(0)
                };
                Button cancel = new Button { Text = "Cancel", Width = 80, DialogResult = DialogResult.Cancel };
                Button ok = new Button { Text = "OK", Width = 80, DialogResult = DialogResult.OK };
                flowOk.Controls.Add(cancel);
                flowOk.Controls.Add(ok);
                tlp.Controls.Add(flowOk, 0, 6);

                f.Controls.Add(tlp);
                f.AcceptButton = ok;
                f.CancelButton = cancel;
                if (f.ShowDialog() != DialogResult.OK)
                    return false;

                foreach (object o in clbT.CheckedItems) selTuner.Add(((Item)o).Path);
                foreach (object o in clbS.CheckedItems) selSeek.Add(((Item)o).Path);
                skipDuplicates = chk.Checked;
                return true;
            }
        }

        /// <summary>Label on the left, "Add..." / "All" / "None" buttons on the right</summary>
        private static Control MakeHeader(string text, CheckedListBox clb, string initialDir, string dlgTitle, ToolTip tip)
        {
            TableLayoutPanel row = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                Dock = DockStyle.Fill,
                AutoSize = true,
                Margin = new Padding(0, 6, 0, 2)
            };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            Label l = new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 0, 0) };
            Button add = new Button { Text = "Add...", Width = 70, Margin = new Padding(3, 0, 0, 0) };
            Button all = new Button { Text = "All", Width = 45, Margin = new Padding(3, 0, 0, 0) };
            Button none = new Button { Text = "None", Width = 45, Margin = new Padding(3, 0, 0, 0) };
            tip.SetToolTip(add, "Add your own definition file(s) to the list");

            add.Click += (s, e) => AddUserFiles(clb, initialDir, dlgTitle);
            all.Click += (s, e) => { for (int i = 0; i < clb.Items.Count; i++) clb.SetItemChecked(i, true); };
            none.Click += (s, e) => { for (int i = 0; i < clb.Items.Count; i++) clb.SetItemChecked(i, false); };

            row.Controls.Add(l, 0, 0);
            row.Controls.Add(add, 1, 0);
            row.Controls.Add(all, 2, 0);
            row.Controls.Add(none, 3, 0);
            return row;
        }

        internal static void AddUserFiles(CheckedListBox clb, string initialDir, string dlgTitle)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = dlgTitle;
                ofd.Filter = "Definition files (*.upx;*.xml)|*.upx;*.xml|All files (*.*)|*.*";
                ofd.Multiselect = true;
                ofd.CheckFileExists = true;
                if (Directory.Exists(initialDir))
                    ofd.InitialDirectory = initialDir;
                if (ofd.ShowDialog() != DialogResult.OK)
                    return;
                foreach (string file in ofd.FileNames)
                {
                    int idx = -1;
                    for (int i = 0; i < clb.Items.Count; i++)
                    {
                        if (string.Equals(((Item)clb.Items[i]).Path, file, StringComparison.OrdinalIgnoreCase))
                        {
                            idx = i;
                            break;
                        }
                    }
                    if (idx < 0)
                        idx = clb.Items.Add(new Item(file, true));
                    clb.SetItemChecked(idx, true);      //User selected => load it
                    clb.SelectedIndex = idx;
                }
            }
        }

        internal static CheckedListBox MakeList(List<string> files, List<string> pre, ToolTip tip)
        {
            CheckedListBox clb = new CheckedListBox
            {
                Dock = DockStyle.Fill,
                CheckOnClick = true,
                IntegralHeight = false,
                HorizontalScrollbar = true,
                Margin = new Padding(0)
            };
            foreach (string file in files)
            {
                bool check = pre != null && pre.Exists(p => string.Equals(p, file, StringComparison.OrdinalIgnoreCase));
                clb.Items.Add(new Item(file, false), check);
            }
            //Full path as tooltip for the item under mouse
            int lastIdx = -1;
            clb.MouseMove += (s, e) =>
            {
                int i = clb.IndexFromPoint(e.Location);
                if (i == lastIdx)
                    return;
                lastIdx = i;
                tip.SetToolTip(clb, i >= 0 ? ((Item)clb.Items[i]).Path : "");
            };
            return clb;
        }

        internal class Item
        {
            public string Path;
            public bool UserAdded;
            public Item(string path, bool userAdded) { Path = path; UserAdded = userAdded; }
            public override string ToString()
            {
                string name = System.IO.Path.GetFileName(Path);
                if (UserAdded)
                    return name + "   [" + System.IO.Path.GetDirectoryName(Path) + "]";
                return name;
            }
        }
    }
}
