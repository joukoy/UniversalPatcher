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
    public partial class frmHdrSetup : Form
    {
        public frmHdrSetup(TableData td, List<TableData> tdList, bool isRows)
        {
            this.tablelist = tdList;
            this.td = td;
            this.isRows = isRows;
            InitializeComponent();
        }

        List<TableData> tablelist;
        TableData td;
        bool isRows;
        TableLayoutPanel OrigTable;
        TableLayoutPanel ModifiedTable;
        private void frmHdrSetup_Load(object sender, EventArgs e)
        {
            try
            {
                txtModified.Text = txtOriginal.Text;
                if (isRows)
                {
                    numGenerateCount.Value = td.Rows;
                }
                else
                {
                    numGenerateCount.Value = td.Columns;
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmHdrSetup line " + line + ": " + ex.Message);
            }

        }

        private void btnReverseApply_Click(object sender, EventArgs e)
        {
            try
            {

                string[] hdrs = txtModified.Text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                string hdr = "";
                if (radioReverseGroups.Checked)
                {
                    int grpSize = (int)numReverseGroupSize.Value;
                    for (int h = 0; h < hdrs.Length; h += grpSize)
                    {
                        int len = Math.Min(grpSize, hdrs.Length - h);
                        string[] hdrByte = new string[len];
                        Array.Copy(hdrs, h, hdrByte, 0, len);
                        Array.Reverse(hdrByte);
                        foreach (string str in hdrByte)
                        {
                            hdr += str + ",";
                        }
                    }
                }
                else
                {
                    Array.Reverse(hdrs);
                    foreach (string str in hdrs)
                    {
                        hdr += str + ",";
                    }
                }
                txtModified.Text = hdr.Trim(',');
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmHdrSetup line " + line + ": " + ex.Message);
            }

        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            int counter = 0;
            for (decimal d = numMin.Value; (radioGenerateCount.Checked && counter < numGenerateCount.Value) || 
                (radioGenerateMax.Checked && d <= numMax.Value) ; d += numStep.Value)
            {
                if (!string.IsNullOrEmpty(txtPrefix.Text))
                {
                    sb.Append(txtPrefix.Text + " ");
                }
                sb.Append(d.ToString("0.#####").Replace(",", "."));
                if (!string.IsNullOrEmpty(txtSuffix.Text))
                {
                    sb.Append(" " + txtSuffix.Text);
                }
                sb.Append(",");
                counter++;
            }
            txtModified.Text = sb.ToString().Trim(',');

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnUseTable_Click(object sender, EventArgs e)
        {
            frmTableSelector fts = new frmTableSelector();
            fts.LoadList(tablelist);
            if (isRows)
            {
                fts.SetRequiredRows(td.Rows);
            }
            else
            {
                fts.SetRequiredRows(td.Columns);
            }
            if (fts.ShowDialog() == DialogResult.OK)
            {
                txtModified.Text = "table:" + fts.selectedTd.TableName;                
            }
        }



        private void radioGenerateCount_CheckedChanged(object sender, EventArgs e)
        {
            if (radioGenerateCount.Checked)
            {
                numGenerateCount.Enabled = true;
                numMax.Enabled = false;
            }
            else
            {
                numGenerateCount.Enabled = false;
                numMax.Enabled = true;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtModified.Text = txtOriginal.Text;
        }
    }
}
