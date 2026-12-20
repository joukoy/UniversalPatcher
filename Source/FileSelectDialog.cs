using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversalPatcher
{
    public static class FileSelectDialog
    {
        /// <summary>Returns the selected full paths, or null if cancelled. "Add..." lets user add own files.</summary>
        public static List<string> Show(string title, string prompt, List<string> files, List<string> preselected)
        {
            using (Form f = new Form())
            {
                f.Text = title;
                f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.Sizable;
                f.MinimizeBox = false;
                f.MaximizeBox = false;
                f.ShowIcon = false;
                f.ShowInTaskbar = false;
                f.ClientSize = new Size(500, 340);
                f.MinimumSize = new Size(380, 260);

                ToolTip tip = new ToolTip();
                Label lbl = new Label { Text = prompt, Dock = DockStyle.Top, Height = 34, Padding = new Padding(0, 0, 0, 4) };
                CheckedListBox clb = ConfigSelectDialog.MakeList(files, preselected, tip);

                Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = 36 };
                Button add = new Button { Text = "Add...", Width = 75, Left = 0, Top = 8 };
                Button ok = new Button { Text = "OK", Width = 75, Top = 8, DialogResult = DialogResult.OK, Anchor = AnchorStyles.Top | AnchorStyles.Right };
                Button cancel = new Button { Text = "Cancel", Width = 75, Top = 8, DialogResult = DialogResult.Cancel, Anchor = AnchorStyles.Top | AnchorStyles.Right };
                bottom.Controls.AddRange(new Control[] { add, ok, cancel });
                bottom.Resize += (s, e) =>
                {
                    cancel.Left = bottom.Width - cancel.Width;
                    ok.Left = cancel.Left - ok.Width - 6;
                };
                tip.SetToolTip(add, "Add your own file(s) to the list");
                add.Click += (s, e) => ConfigSelectDialog.AddUserFiles(clb, XmlPaths.Root, title);

                Panel content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
                content.Controls.Add(clb);
                content.Controls.Add(bottom);
                content.Controls.Add(lbl);
                clb.BringToFront();
                f.Controls.Add(content);
                f.AcceptButton = ok;
                f.CancelButton = cancel;

                if (f.ShowDialog() != DialogResult.OK)
                    return null;

                List<string> result = new List<string>();
                foreach (object o in clb.CheckedItems)
                    result.Add(((ConfigSelectDialog.Item)o).Path);
                return result;
            }
        }

        /// <summary>One file from a list (radio style). Returns the full path, or null if cancelled.
        /// "Browse..." adds a file from disk.</summary>
        public static string ShowSingle(string title, string prompt, List<string> files, string preselected)
        {
            using (Form f = new Form())
            {
                f.Text = title;
                f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.Sizable;
                f.MinimizeBox = false;
                f.MaximizeBox = false;
                f.ShowIcon = false;
                f.ShowInTaskbar = false;
                f.ClientSize = new Size(560, 300);
                f.MinimumSize = new Size(380, 220);

                Label lbl = new Label { Text = prompt, Dock = DockStyle.Top, Height = 34, Padding = new Padding(0, 0, 0, 4) };
                ListBox lb = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false, HorizontalScrollbar = true };
                List<string> paths = new List<string>();
                foreach (string s in files)
                {
                    if (paths.Exists(x => string.Equals(x, s, StringComparison.OrdinalIgnoreCase))) continue;
                    paths.Add(s);
                    lb.Items.Add(Path.GetFileName(s) + "   (" + Path.GetDirectoryName(s) + ")");
                }
                int pre = paths.FindIndex(x => string.Equals(x, preselected, StringComparison.OrdinalIgnoreCase));
                if (lb.Items.Count > 0) lb.SelectedIndex = pre >= 0 ? pre : 0;

                Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = 36 };
                Button browse = new Button { Text = "Browse...", Width = 75, Left = 0, Top = 8 };
                Button ok = new Button { Text = "OK", Width = 75, Top = 8, DialogResult = DialogResult.OK, Anchor = AnchorStyles.Top | AnchorStyles.Right };
                Button cancel = new Button { Text = "Cancel", Width = 75, Top = 8, DialogResult = DialogResult.Cancel, Anchor = AnchorStyles.Top | AnchorStyles.Right };
                bottom.Controls.AddRange(new Control[] { browse, ok, cancel });
                bottom.Resize += (s, e) =>
                {
                    cancel.Left = bottom.Width - cancel.Width;
                    ok.Left = cancel.Left - ok.Width - 6;
                };
                browse.Click += (s, e) =>
                {
                    using (OpenFileDialog ofd = new OpenFileDialog())
                    {
                        ofd.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
                        if (paths.Count > 0) ofd.InitialDirectory = Path.GetDirectoryName(paths[lb.SelectedIndex >= 0 ? lb.SelectedIndex : 0]);
                        if (ofd.ShowDialog() == DialogResult.OK)
                        {
                            paths.Add(ofd.FileName);
                            lb.Items.Add(Path.GetFileName(ofd.FileName) + "   (" + Path.GetDirectoryName(ofd.FileName) + ")");
                            lb.SelectedIndex = lb.Items.Count - 1;
                        }
                    }
                };
                lb.DoubleClick += (s, e) => { if (lb.SelectedIndex >= 0) { f.DialogResult = DialogResult.OK; f.Close(); } };

                Panel content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
                content.Controls.Add(lb);
                content.Controls.Add(bottom);
                content.Controls.Add(lbl);
                lb.BringToFront();
                f.Controls.Add(content);
                f.AcceptButton = ok;
                f.CancelButton = cancel;

                if (f.ShowDialog() != DialogResult.OK || lb.SelectedIndex < 0)
                    return null;
                return paths[lb.SelectedIndex];
            }
        }
    }
}
