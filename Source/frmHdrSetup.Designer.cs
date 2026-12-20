
namespace UniversalPatcher
{
    partial class frmHdrSetup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHdrSetup));
            this.label1 = new System.Windows.Forms.Label();
            this.txtOriginal = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtModified = new System.Windows.Forms.TextBox();
            this.groupReverse = new System.Windows.Forms.GroupBox();
            this.btnReverseApply = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.numReverseGroupSize = new System.Windows.Forms.NumericUpDown();
            this.radioReverseGroups = new System.Windows.Forms.RadioButton();
            this.radioReverseAll = new System.Windows.Forms.RadioButton();
            this.groupGenerate = new System.Windows.Forms.GroupBox();
            this.numGenerateCount = new System.Windows.Forms.NumericUpDown();
            this.radioGenerateCount = new System.Windows.Forms.RadioButton();
            this.radioGenerateMax = new System.Windows.Forms.RadioButton();
            this.btnApply = new System.Windows.Forms.Button();
            this.numStep = new System.Windows.Forms.NumericUpDown();
            this.numMax = new System.Windows.Forms.NumericUpDown();
            this.numMin = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnUseTable = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtPrefix = new System.Windows.Forms.TextBox();
            this.txtSuffix = new System.Windows.Forms.TextBox();
            this.groupReverse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReverseGroupSize)).BeginInit();
            this.groupGenerate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGenerateCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMin)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Original:";
            // 
            // txtOriginal
            // 
            this.txtOriginal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOriginal.Location = new System.Drawing.Point(84, 46);
            this.txtOriginal.Name = "txtOriginal";
            this.txtOriginal.ReadOnly = true;
            this.txtOriginal.Size = new System.Drawing.Size(497, 20);
            this.txtOriginal.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Modified:";
            // 
            // txtModified
            // 
            this.txtModified.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtModified.Location = new System.Drawing.Point(84, 76);
            this.txtModified.Name = "txtModified";
            this.txtModified.Size = new System.Drawing.Size(497, 20);
            this.txtModified.TabIndex = 3;
            // 
            // groupReverse
            // 
            this.groupReverse.Controls.Add(this.btnReverseApply);
            this.groupReverse.Controls.Add(this.label3);
            this.groupReverse.Controls.Add(this.numReverseGroupSize);
            this.groupReverse.Controls.Add(this.radioReverseGroups);
            this.groupReverse.Controls.Add(this.radioReverseAll);
            this.groupReverse.Location = new System.Drawing.Point(397, 102);
            this.groupReverse.Name = "groupReverse";
            this.groupReverse.Size = new System.Drawing.Size(183, 119);
            this.groupReverse.TabIndex = 4;
            this.groupReverse.TabStop = false;
            this.groupReverse.Text = "Reverse";
            // 
            // btnReverseApply
            // 
            this.btnReverseApply.Location = new System.Drawing.Point(8, 86);
            this.btnReverseApply.Name = "btnReverseApply";
            this.btnReverseApply.Size = new System.Drawing.Size(75, 23);
            this.btnReverseApply.TabIndex = 4;
            this.btnReverseApply.Text = "Apply";
            this.btnReverseApply.UseVisualStyleBackColor = true;
            this.btnReverseApply.Click += new System.EventHandler(this.btnReverseApply_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(132, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "items";
            // 
            // numReverseGroupSize
            // 
            this.numReverseGroupSize.Location = new System.Drawing.Point(87, 42);
            this.numReverseGroupSize.Name = "numReverseGroupSize";
            this.numReverseGroupSize.Size = new System.Drawing.Size(39, 20);
            this.numReverseGroupSize.TabIndex = 2;
            this.numReverseGroupSize.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // radioReverseGroups
            // 
            this.radioReverseGroups.AutoSize = true;
            this.radioReverseGroups.Location = new System.Drawing.Point(7, 42);
            this.radioReverseGroups.Name = "radioReverseGroups";
            this.radioReverseGroups.Size = new System.Drawing.Size(74, 17);
            this.radioReverseGroups.TabIndex = 1;
            this.radioReverseGroups.TabStop = true;
            this.radioReverseGroups.Text = "Groups of:";
            this.radioReverseGroups.UseVisualStyleBackColor = true;
            // 
            // radioReverseAll
            // 
            this.radioReverseAll.AutoSize = true;
            this.radioReverseAll.Checked = true;
            this.radioReverseAll.Location = new System.Drawing.Point(8, 19);
            this.radioReverseAll.Name = "radioReverseAll";
            this.radioReverseAll.Size = new System.Drawing.Size(36, 17);
            this.radioReverseAll.TabIndex = 0;
            this.radioReverseAll.TabStop = true;
            this.radioReverseAll.Text = "All";
            this.radioReverseAll.UseVisualStyleBackColor = true;
            // 
            // groupGenerate
            // 
            this.groupGenerate.Controls.Add(this.txtSuffix);
            this.groupGenerate.Controls.Add(this.txtPrefix);
            this.groupGenerate.Controls.Add(this.label7);
            this.groupGenerate.Controls.Add(this.label5);
            this.groupGenerate.Controls.Add(this.numGenerateCount);
            this.groupGenerate.Controls.Add(this.radioGenerateCount);
            this.groupGenerate.Controls.Add(this.radioGenerateMax);
            this.groupGenerate.Controls.Add(this.btnApply);
            this.groupGenerate.Controls.Add(this.numStep);
            this.groupGenerate.Controls.Add(this.numMax);
            this.groupGenerate.Controls.Add(this.numMin);
            this.groupGenerate.Controls.Add(this.label4);
            this.groupGenerate.Controls.Add(this.label6);
            this.groupGenerate.Location = new System.Drawing.Point(6, 102);
            this.groupGenerate.Name = "groupGenerate";
            this.groupGenerate.Size = new System.Drawing.Size(385, 119);
            this.groupGenerate.TabIndex = 5;
            this.groupGenerate.TabStop = false;
            this.groupGenerate.Text = "Generate";
            // 
            // numGenerateCount
            // 
            this.numGenerateCount.Enabled = false;
            this.numGenerateCount.Location = new System.Drawing.Point(97, 92);
            this.numGenerateCount.Name = "numGenerateCount";
            this.numGenerateCount.Size = new System.Drawing.Size(91, 20);
            this.numGenerateCount.TabIndex = 17;
            // 
            // radioGenerateCount
            // 
            this.radioGenerateCount.AutoSize = true;
            this.radioGenerateCount.Location = new System.Drawing.Point(13, 92);
            this.radioGenerateCount.Name = "radioGenerateCount";
            this.radioGenerateCount.Size = new System.Drawing.Size(56, 17);
            this.radioGenerateCount.TabIndex = 16;
            this.radioGenerateCount.TabStop = true;
            this.radioGenerateCount.Text = "Count:";
            this.radioGenerateCount.UseVisualStyleBackColor = true;
            this.radioGenerateCount.CheckedChanged += new System.EventHandler(this.radioGenerateCount_CheckedChanged);
            // 
            // radioGenerateMax
            // 
            this.radioGenerateMax.AutoSize = true;
            this.radioGenerateMax.Checked = true;
            this.radioGenerateMax.Location = new System.Drawing.Point(13, 66);
            this.radioGenerateMax.Name = "radioGenerateMax";
            this.radioGenerateMax.Size = new System.Drawing.Size(48, 17);
            this.radioGenerateMax.TabIndex = 15;
            this.radioGenerateMax.TabStop = true;
            this.radioGenerateMax.Text = "Max:";
            this.radioGenerateMax.UseVisualStyleBackColor = true;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(304, 86);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 23);
            this.btnApply.TabIndex = 14;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // numStep
            // 
            this.numStep.DecimalPlaces = 3;
            this.numStep.Location = new System.Drawing.Point(98, 40);
            this.numStep.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.numStep.Minimum = new decimal(new int[] {
            1000000000,
            0,
            0,
            -2147483648});
            this.numStep.Name = "numStep";
            this.numStep.Size = new System.Drawing.Size(89, 20);
            this.numStep.TabIndex = 13;
            // 
            // numMax
            // 
            this.numMax.DecimalPlaces = 3;
            this.numMax.Location = new System.Drawing.Point(98, 66);
            this.numMax.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.numMax.Minimum = new decimal(new int[] {
            1000000000,
            0,
            0,
            -2147483648});
            this.numMax.Name = "numMax";
            this.numMax.Size = new System.Drawing.Size(89, 20);
            this.numMax.TabIndex = 12;
            // 
            // numMin
            // 
            this.numMin.DecimalPlaces = 3;
            this.numMin.Location = new System.Drawing.Point(98, 14);
            this.numMin.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.numMin.Minimum = new decimal(new int[] {
            1000000000,
            0,
            0,
            -2147483648});
            this.numMin.Name = "numMin";
            this.numMin.Size = new System.Drawing.Size(90, 20);
            this.numMin.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 42);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Step:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(27, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "Min:";
            // 
            // btnUseTable
            // 
            this.btnUseTable.Location = new System.Drawing.Point(13, 13);
            this.btnUseTable.Name = "btnUseTable";
            this.btnUseTable.Size = new System.Drawing.Size(75, 23);
            this.btnUseTable.TabIndex = 8;
            this.btnUseTable.Text = "Use table...";
            this.btnUseTable.UseVisualStyleBackColor = true;
            this.btnUseTable.Click += new System.EventHandler(this.btnUseTable_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(94, 12);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 10;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(200, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 13);
            this.label5.TabIndex = 18;
            this.label5.Text = "Prefix:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(201, 42);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(36, 13);
            this.label7.TabIndex = 19;
            this.label7.Text = "Suffix:";
            // 
            // txtPrefix
            // 
            this.txtPrefix.Location = new System.Drawing.Point(258, 14);
            this.txtPrefix.Name = "txtPrefix";
            this.txtPrefix.Size = new System.Drawing.Size(121, 20);
            this.txtPrefix.TabIndex = 20;
            // 
            // txtSuffix
            // 
            this.txtSuffix.Location = new System.Drawing.Point(258, 40);
            this.txtSuffix.Name = "txtSuffix";
            this.txtSuffix.Size = new System.Drawing.Size(120, 20);
            this.txtSuffix.TabIndex = 21;
            // 
            // frmHdrSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(587, 229);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnUseTable);
            this.Controls.Add(this.groupGenerate);
            this.Controls.Add(this.groupReverse);
            this.Controls.Add(this.txtModified);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtOriginal);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmHdrSetup";
            this.Text = "Headers";
            this.Load += new System.EventHandler(this.frmHdrSetup_Load);
            this.groupReverse.ResumeLayout(false);
            this.groupReverse.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReverseGroupSize)).EndInit();
            this.groupGenerate.ResumeLayout(false);
            this.groupGenerate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGenerateCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupReverse;
        private System.Windows.Forms.RadioButton radioReverseAll;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numReverseGroupSize;
        private System.Windows.Forms.RadioButton radioReverseGroups;
        private System.Windows.Forms.Button btnReverseApply;
        private System.Windows.Forms.GroupBox groupGenerate;
        private System.Windows.Forms.RadioButton radioGenerateCount;
        private System.Windows.Forms.RadioButton radioGenerateMax;
        private System.Windows.Forms.Button btnApply;
        public System.Windows.Forms.NumericUpDown numStep;
        public System.Windows.Forms.NumericUpDown numMax;
        public System.Windows.Forms.NumericUpDown numMin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numGenerateCount;
        public System.Windows.Forms.TextBox txtOriginal;
        public System.Windows.Forms.TextBox txtModified;
        private System.Windows.Forms.Button btnUseTable;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.TextBox txtSuffix;
        private System.Windows.Forms.TextBox txtPrefix;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
    }
}