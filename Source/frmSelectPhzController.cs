using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace UniversalPatcher
{
    /// <summary>Asks which controller of a multi-controller .phz to open.</summary>
    public class frmSelectPhzController : Form
    {
        private ListView listControllers;
        private Button btnOK;
        private Button btnCancel;

        public int SelectedId { get; private set; } = -1;

        public frmSelectPhzController(PhzFile phz)
        {
            Text = "Select controller - " + Path.GetFileName(phz.FileName);
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(520, 240);
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;

            listControllers = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                MultiSelect = false,
                HideSelection = false,
                Location = new Point(8, 8),
                Size = new Size(504, 190),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            listControllers.Columns.Add("ID", 50);
            listControllers.Columns.Add("Type", 80);
            listControllers.Columns.Add("Module", 100);
            listControllers.Columns.Add("OSID", 110);
            listControllers.Columns.Add("Size", 130);
            foreach (PhzFile.Controller c in phz.MainControllers)
            {
                ListViewItem item = new ListViewItem(c.Id.ToString(CultureInfo.InvariantCulture));
                item.SubItems.Add(c.Type ?? "");
                item.SubItems.Add(c.ModuleType ?? "");
                item.SubItems.Add(c.Osid ?? "");
                item.SubItems.Add(c.Size.ToString("N0", CultureInfo.InvariantCulture));
                item.Tag = c.Id;
                listControllers.Items.Add(item);
            }
            if (listControllers.Items.Count > 0)
                listControllers.Items[0].Selected = true;
            listControllers.DoubleClick += (s, e) => Accept();

            btnOK = new Button { Text = "Open", Location = new Point(356, 206), Size = new Size(75, 26),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            btnOK.Click += (s, e) => Accept();
            btnCancel = new Button { Text = "Cancel", Location = new Point(437, 206), Size = new Size(75, 26),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right, DialogResult = DialogResult.Cancel };

            Controls.Add(listControllers);
            Controls.Add(btnOK);
            Controls.Add(btnCancel);
            AcceptButton = btnOK;
            CancelButton = btnCancel;
        }

        private void Accept()
        {
            if (listControllers.SelectedItems.Count == 0)
                return;
            SelectedId = (int)listControllers.SelectedItems[0].Tag;
            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>Handler for <see cref="PhzFile.SelectControllerHandler"/>: the chosen id, or -1 if cancelled.</summary>
        public static int Select(PhzFile phz)
        {
            using (frmSelectPhzController frm = new frmSelectPhzController(phz))
            {
                return frm.ShowDialog() == DialogResult.OK ? frm.SelectedId : -1;
            }
        }
    }
}
