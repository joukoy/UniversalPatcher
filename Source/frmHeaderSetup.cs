using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static Helpers;

namespace UniversalPatcher
{
    public partial class frmHeaderSetup : Form
    {
        public frmHeaderSetup()
        {
            InitializeComponent();
        }
        private TableData td;
        private  frmHdrSetup fhsCol;
        private frmHdrSetup fhsRow;
        private DataGridView dgv1;

        public string RowHeaders;
        public string ColHeaders;
        private void frmHeaderSetup_Load(object sender, EventArgs e)
        {
            foreach (TabPage tab in tabControl1.TabPages)
            {
                tab.Show();
            }
            tabControl1.SelectedIndex = 0;
        }

        public void LoadHeaders(TableData td, List<TableData> TdList)
        {
            try
            {
                this.td = td;
                fhsCol = new frmHdrSetup(td,TdList,false);
                fhsCol.TopLevel = false;
                fhsCol.FormBorderStyle = FormBorderStyle.None;
                fhsCol.txtOriginal.Text = td.ColumnHeaders;
                tabColumns.Controls.Add(fhsCol);
                fhsCol.Dock = DockStyle.Fill;
                fhsCol.Show();

                fhsRow = new frmHdrSetup(td,TdList,true);
                fhsRow.TopLevel = false;
                fhsRow.FormBorderStyle = FormBorderStyle.None;
                fhsRow.txtOriginal.Text = td.RowHeaders;
                tabRows.Controls.Add(fhsRow);
                fhsRow.Dock = DockStyle.Fill;
                fhsRow.Show();

                tabColumns.Text += " (" + td.Columns.ToString() + ")";
                tabRows.Text += " (" + td.Rows.ToString() + ")";

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmHeaderSetup, line " + line + ": " + ex.Message);
            }

        }

        private void btnOK_Click_1(object sender, EventArgs e)
        {
            if (radioDisplayGrid.Checked)
            {
                SwitchToEditor();
            }
            ColHeaders = fhsCol.txtModified.Text;
            RowHeaders = fhsRow.txtModified.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void SwitchToGrid()
        {
            try
            {
                tabControl1.Visible = false;
                dgv1 = new DataGridView();
                dgv1.Columns.Add(" ", " ");
                dgv1.Rows.Add();
                string[] values = fhsCol.txtModified.Text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length < td.Columns)
                {
                    Array.Resize(ref values, td.Columns);
                }
                for (int c = 0; c < values.Length; c++)
                {
                    dgv1.Columns.Add((c+1).ToString(), (c+1).ToString());
                    dgv1.Rows[0].Cells[c + 1].Value = values[c];
                }
                values = fhsRow.txtModified.Text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (values.Length < td.Rows)
                {
                    Array.Resize(ref values, td.Rows);
                }
                for (int i = 0; i < values.Length; i++)
                {
                    int r = dgv1.Rows.Add();
                    dgv1.Rows[r].HeaderCell.Value = r.ToString();
                    dgv1.Rows[r].Cells[0].Value = values[i];
                }
                for (int c=1;c<dgv1.Columns.Count;c++)
                {
                    for (int r=1; r<dgv1.Rows.Count;r++)
                    {
                        dgv1.Rows[r].Cells[c].ReadOnly = true;
                        dgv1.Rows[r].Cells[c].Style.BackColor = Color.Gray;
                    }
                }
                this.Controls.Add(dgv1);
                dgv1.Location = tabControl1.Location;
                dgv1.Size = tabControl1.Size;
                dgv1.Anchor = tabControl1.Anchor;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmHeaderSetup, line " + line + ": " + ex.Message);
            }
        }
        private void SwitchToEditor()
        {
            try
            {
                tabControl1.Visible = true;
                tabControl1.SelectedIndex = 0;
                string hdr = "";
                for (int c=1;c<dgv1.Columns.Count;c++)
                {
                    string val = "";
                    if (dgv1.Rows[0].Cells[c].Value != null)
                    {
                        val = dgv1.Rows[0].Cells[c].Value.ToString();
                    }
                    hdr += val + ",";
                }
                fhsCol.txtModified.Text = hdr.Trim(',');
                Application.DoEvents();
                tabControl1.SelectedIndex = 1;
                hdr = "";
                for (int r=1;r<dgv1.Rows.Count;r++)
                {
                    string val = "";
                    if (dgv1.Rows[r].Cells[0].Value != null)
                    {
                        val = dgv1.Rows[r].Cells[0].Value.ToString();
                    }
                    hdr += val + ",";
                }
                fhsRow.txtModified.Text = hdr.Trim(',');
                Application.DoEvents();
                dgv1.Dispose();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmHeaderSetup, line " + line + ": " + ex.Message);
            }
        }
        private void radioDisplayGrid_CheckedChanged(object sender, EventArgs e)
        {
            if (radioDisplayGrid.Checked)
            {
                SwitchToGrid();
            }
            else
            {
                SwitchToEditor();
            }
        }
    }
}
