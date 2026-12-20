
namespace UniversalPatcher
{
    partial class frmHeaderSetup
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHeaderSetup));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabColumns = new System.Windows.Forms.TabPage();
            this.tabRows = new System.Windows.Forms.TabPage();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.groupDisplayMode = new System.Windows.Forms.GroupBox();
            this.radioDisplayEditor = new System.Windows.Forms.RadioButton();
            this.radioDisplayGrid = new System.Windows.Forms.RadioButton();
            this.tabControl1.SuspendLayout();
            this.groupDisplayMode.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabColumns);
            this.tabControl1.Controls.Add(this.tabRows);
            this.tabControl1.Location = new System.Drawing.Point(1, 1);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(592, 283);
            this.tabControl1.TabIndex = 0;
            // 
            // tabColumns
            // 
            this.tabColumns.Location = new System.Drawing.Point(4, 22);
            this.tabColumns.Name = "tabColumns";
            this.tabColumns.Padding = new System.Windows.Forms.Padding(3);
            this.tabColumns.Size = new System.Drawing.Size(584, 257);
            this.tabColumns.TabIndex = 0;
            this.tabColumns.Text = "Columns";
            this.tabColumns.UseVisualStyleBackColor = true;
            // 
            // tabRows
            // 
            this.tabRows.Location = new System.Drawing.Point(4, 22);
            this.tabRows.Name = "tabRows";
            this.tabRows.Padding = new System.Windows.Forms.Padding(3);
            this.tabRows.Size = new System.Drawing.Size(584, 257);
            this.tabRows.TabIndex = 1;
            this.tabRows.Text = "Rows";
            this.tabRows.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancel.Location = new System.Drawing.Point(12, 290);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Location = new System.Drawing.Point(494, 290);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(86, 23);
            this.btnOK.TabIndex = 8;
            this.btnOK.Text = "Apply && close";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click_1);
            // 
            // groupDisplayMode
            // 
            this.groupDisplayMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupDisplayMode.Controls.Add(this.radioDisplayGrid);
            this.groupDisplayMode.Controls.Add(this.radioDisplayEditor);
            this.groupDisplayMode.Location = new System.Drawing.Point(129, 286);
            this.groupDisplayMode.Name = "groupDisplayMode";
            this.groupDisplayMode.Size = new System.Drawing.Size(116, 35);
            this.groupDisplayMode.TabIndex = 10;
            this.groupDisplayMode.TabStop = false;
            this.groupDisplayMode.Text = "Show";
            // 
            // radioDisplayEditor
            // 
            this.radioDisplayEditor.AutoSize = true;
            this.radioDisplayEditor.Checked = true;
            this.radioDisplayEditor.Location = new System.Drawing.Point(6, 12);
            this.radioDisplayEditor.Name = "radioDisplayEditor";
            this.radioDisplayEditor.Size = new System.Drawing.Size(52, 17);
            this.radioDisplayEditor.TabIndex = 0;
            this.radioDisplayEditor.TabStop = true;
            this.radioDisplayEditor.Text = "Editor";
            this.radioDisplayEditor.UseVisualStyleBackColor = true;
            // 
            // radioDisplayGrid
            // 
            this.radioDisplayGrid.AutoSize = true;
            this.radioDisplayGrid.Location = new System.Drawing.Point(64, 12);
            this.radioDisplayGrid.Name = "radioDisplayGrid";
            this.radioDisplayGrid.Size = new System.Drawing.Size(44, 17);
            this.radioDisplayGrid.TabIndex = 1;
            this.radioDisplayGrid.Text = "Grid";
            this.radioDisplayGrid.UseVisualStyleBackColor = true;
            this.radioDisplayGrid.CheckedChanged += new System.EventHandler(this.radioDisplayGrid_CheckedChanged);
            // 
            // frmHeaderSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 325);
            this.Controls.Add(this.groupDisplayMode);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmHeaderSetup";
            this.Text = "Header Setup";
            this.Load += new System.EventHandler(this.frmHeaderSetup_Load);
            this.tabControl1.ResumeLayout(false);
            this.groupDisplayMode.ResumeLayout(false);
            this.groupDisplayMode.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabColumns;
        private System.Windows.Forms.TabPage tabRows;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.GroupBox groupDisplayMode;
        private System.Windows.Forms.RadioButton radioDisplayGrid;
        private System.Windows.Forms.RadioButton radioDisplayEditor;
    }
}