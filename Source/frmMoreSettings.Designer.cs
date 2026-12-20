
namespace UniversalPatcher
{
    partial class frmMoreSettings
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMoreSettings));
            this.numTunerTableMinEquivalency = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.numKeypressWait = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.numTunerMinEqOther = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMultitableChars = new System.Windows.Forms.TextBox();
            this.chkDisableAutoCS = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.chkRequireValidVerForStock = new System.Windows.Forms.CheckBox();
            this.chkAutoOpenImportedFile = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.chkDisplayMetric = new System.Windows.Forms.CheckBox();
            this.chkDisplayImperial = new System.Windows.Forms.CheckBox();
            this.chkDisplayUndefined = new System.Windows.Forms.CheckBox();
            this.labelUnitSystem = new System.Windows.Forms.Label();
            this.comboUnitSystem = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numSplashTime = new System.Windows.Forms.NumericUpDown();
            this.chkXdfUseTableName = new System.Windows.Forms.CheckBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtFlashParams = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnBrowseApp = new System.Windows.Forms.Button();
            this.txtFlashApp = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtExternalLogger = new System.Windows.Forms.TextBox();
            this.chkUseIntegratedLogger = new System.Windows.Forms.CheckBox();
            this.chkConfirmExit = new System.Windows.Forms.CheckBox();
            this.chkUseTunerMain = new System.Windows.Forms.CheckBox();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.chkeShowCellInfo = new System.Windows.Forms.CheckBox();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.btnColorMid2 = new System.Windows.Forms.Button();
            this.btnColorMid1 = new System.Windows.Forms.Button();
            this.btnColorMax = new System.Windows.Forms.Button();
            this.btnColorMin = new System.Windows.Forms.Button();
            this.chkXySwapWideTables = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.numTunerTableMinEquivalency)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeypressWait)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTunerMinEqOther)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSplashTime)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.SuspendLayout();
            // 
            // numTunerTableMinEquivalency
            // 
            this.numTunerTableMinEquivalency.Location = new System.Drawing.Point(250, 23);
            this.numTunerTableMinEquivalency.Name = "numTunerTableMinEquivalency";
            this.numTunerTableMinEquivalency.Size = new System.Drawing.Size(44, 20);
            this.numTunerTableMinEquivalency.TabIndex = 0;
            this.numTunerTableMinEquivalency.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Minimum equivalency in table names (%)";
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Location = new System.Drawing.Point(528, 450);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(213, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "x 100ms wait between keypress and search";
            // 
            // numKeypressWait
            // 
            this.numKeypressWait.Location = new System.Drawing.Point(249, 16);
            this.numKeypressWait.Name = "numKeypressWait";
            this.numKeypressWait.Size = new System.Drawing.Size(44, 20);
            this.numKeypressWait.TabIndex = 5;
            this.numKeypressWait.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(238, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Minimum equivalency in other table properties (%)";
            // 
            // numTunerMinEqOther
            // 
            this.numTunerMinEqOther.Location = new System.Drawing.Point(250, 47);
            this.numTunerMinEqOther.Name = "numTunerMinEqOther";
            this.numTunerMinEqOther.Size = new System.Drawing.Size(44, 20);
            this.numTunerMinEqOther.TabIndex = 6;
            this.numTunerMinEqOther.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.numTunerTableMinEquivalency);
            this.groupBox1.Controls.Add(this.numTunerMinEqOther);
            this.groupBox1.Location = new System.Drawing.Point(8, 65);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(304, 83);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Matching table search";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.numKeypressWait);
            this.groupBox2.Location = new System.Drawing.Point(9, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(303, 47);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "List filtering";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Multitable chars (space separated)";
            // 
            // txtMultitableChars
            // 
            this.txtMultitableChars.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMultitableChars.Location = new System.Drawing.Point(195, 131);
            this.txtMultitableChars.Name = "txtMultitableChars";
            this.txtMultitableChars.Size = new System.Drawing.Size(113, 23);
            this.txtMultitableChars.TabIndex = 11;
            // 
            // chkDisableAutoCS
            // 
            this.chkDisableAutoCS.AutoSize = true;
            this.chkDisableAutoCS.Location = new System.Drawing.Point(9, 42);
            this.chkDisableAutoCS.Name = "chkDisableAutoCS";
            this.chkDisableAutoCS.Size = new System.Drawing.Size(150, 17);
            this.chkDisableAutoCS.TabIndex = 12;
            this.chkDisableAutoCS.Text = "Disable auto checksum fix";
            this.chkDisableAutoCS.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.chkRequireValidVerForStock);
            this.groupBox3.Location = new System.Drawing.Point(9, 154);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(303, 51);
            this.groupBox3.TabIndex = 13;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Stock CVN Check";
            // 
            // chkRequireValidVerForStock
            // 
            this.chkRequireValidVerForStock.AutoSize = true;
            this.chkRequireValidVerForStock.Checked = true;
            this.chkRequireValidVerForStock.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRequireValidVerForStock.Location = new System.Drawing.Point(10, 19);
            this.chkRequireValidVerForStock.Name = "chkRequireValidVerForStock";
            this.chkRequireValidVerForStock.Size = new System.Drawing.Size(243, 17);
            this.chkRequireValidVerForStock.TabIndex = 0;
            this.chkRequireValidVerForStock.Text = "Mark modified if \"version\" have no valid chars";
            this.chkRequireValidVerForStock.UseVisualStyleBackColor = true;
            // 
            // chkAutoOpenImportedFile
            // 
            this.chkAutoOpenImportedFile.AutoSize = true;
            this.chkAutoOpenImportedFile.Location = new System.Drawing.Point(195, 19);
            this.chkAutoOpenImportedFile.Name = "chkAutoOpenImportedFile";
            this.chkAutoOpenImportedFile.Size = new System.Drawing.Size(134, 17);
            this.chkAutoOpenImportedFile.TabIndex = 14;
            this.chkAutoOpenImportedFile.Text = "Auto open imported file";
            this.chkAutoOpenImportedFile.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.chkDisplayMetric);
            this.groupBox4.Controls.Add(this.chkDisplayImperial);
            this.groupBox4.Controls.Add(this.chkDisplayUndefined);
            this.groupBox4.Controls.Add(this.labelUnitSystem);
            this.groupBox4.Controls.Add(this.comboUnitSystem);
            this.groupBox4.Location = new System.Drawing.Point(9, 211);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(303, 67);
            this.groupBox4.TabIndex = 15;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Display units";
            // 
            // chkDisplayMetric
            // 
            this.chkDisplayMetric.AutoSize = true;
            this.chkDisplayMetric.Location = new System.Drawing.Point(172, 19);
            this.chkDisplayMetric.Name = "chkDisplayMetric";
            this.chkDisplayMetric.Size = new System.Drawing.Size(55, 17);
            this.chkDisplayMetric.TabIndex = 2;
            this.chkDisplayMetric.Text = "Metric";
            this.chkDisplayMetric.UseVisualStyleBackColor = true;
            // 
            // chkDisplayImperial
            // 
            this.chkDisplayImperial.AutoSize = true;
            this.chkDisplayImperial.Location = new System.Drawing.Point(94, 18);
            this.chkDisplayImperial.Name = "chkDisplayImperial";
            this.chkDisplayImperial.Size = new System.Drawing.Size(62, 17);
            this.chkDisplayImperial.TabIndex = 1;
            this.chkDisplayImperial.Text = "Imperial";
            this.chkDisplayImperial.UseVisualStyleBackColor = true;
            // 
            // chkDisplayUndefined
            // 
            this.chkDisplayUndefined.AutoSize = true;
            this.chkDisplayUndefined.Location = new System.Drawing.Point(13, 18);
            this.chkDisplayUndefined.Name = "chkDisplayUndefined";
            this.chkDisplayUndefined.Size = new System.Drawing.Size(75, 17);
            this.chkDisplayUndefined.TabIndex = 0;
            this.chkDisplayUndefined.Text = "Undefined";
            this.chkDisplayUndefined.UseVisualStyleBackColor = true;
            // 
            // labelUnitSystem
            // 
            this.labelUnitSystem.AutoSize = true;
            this.labelUnitSystem.Location = new System.Drawing.Point(10, 43);
            this.labelUnitSystem.Name = "labelUnitSystem";
            this.labelUnitSystem.Size = new System.Drawing.Size(95, 13);
            this.labelUnitSystem.TabIndex = 3;
            this.labelUnitSystem.Text = "Convert values to:";
            // 
            // comboUnitSystem
            // 
            this.comboUnitSystem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboUnitSystem.FormattingEnabled = true;
            this.comboUnitSystem.Location = new System.Drawing.Point(115, 40);
            this.comboUnitSystem.Name = "comboUnitSystem";
            this.comboUnitSystem.Size = new System.Drawing.Size(150, 21);
            this.comboUnitSystem.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 109);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Splash screen showtime (s)";
            // 
            // numSplashTime
            // 
            this.numSplashTime.Location = new System.Drawing.Point(195, 107);
            this.numSplashTime.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numSplashTime.Name = "numSplashTime";
            this.numSplashTime.Size = new System.Drawing.Size(50, 20);
            this.numSplashTime.TabIndex = 17;
            // 
            // chkXdfUseTableName
            // 
            this.chkXdfUseTableName.AutoSize = true;
            this.chkXdfUseTableName.Location = new System.Drawing.Point(195, 42);
            this.chkXdfUseTableName.Name = "chkXdfUseTableName";
            this.chkXdfUseTableName.Size = new System.Drawing.Size(228, 17);
            this.chkXdfUseTableName.TabIndex = 18;
            this.chkXdfUseTableName.Text = "XDF import: Link using tablename, not guid";
            this.chkXdfUseTableName.UseVisualStyleBackColor = true;
            this.chkXdfUseTableName.CheckedChanged += new System.EventHandler(this.chkXdfUseTableName_CheckedChanged);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtFlashParams);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.btnBrowseApp);
            this.groupBox5.Controls.Add(this.txtFlashApp);
            this.groupBox5.Controls.Add(this.label6);
            this.groupBox5.Location = new System.Drawing.Point(318, 12);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(285, 105);
            this.groupBox5.TabIndex = 19;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Flash program";
            // 
            // txtFlashParams
            // 
            this.txtFlashParams.Location = new System.Drawing.Point(5, 75);
            this.txtFlashParams.Name = "txtFlashParams";
            this.txtFlashParams.Size = new System.Drawing.Size(246, 20);
            this.txtFlashParams.TabIndex = 4;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 59);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 13);
            this.label7.TabIndex = 3;
            this.label7.Text = "Parameters:";
            // 
            // btnBrowseApp
            // 
            this.btnBrowseApp.Location = new System.Drawing.Point(255, 35);
            this.btnBrowseApp.Name = "btnBrowseApp";
            this.btnBrowseApp.Size = new System.Drawing.Size(29, 20);
            this.btnBrowseApp.TabIndex = 2;
            this.btnBrowseApp.Text = "...";
            this.btnBrowseApp.UseVisualStyleBackColor = true;
            this.btnBrowseApp.Click += new System.EventHandler(this.btnBrowseApp_Click);
            // 
            // txtFlashApp
            // 
            this.txtFlashApp.Location = new System.Drawing.Point(6, 36);
            this.txtFlashApp.Name = "txtFlashApp";
            this.txtFlashApp.Size = new System.Drawing.Size(246, 20);
            this.txtFlashApp.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 18);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Application:";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.label8);
            this.groupBox6.Controls.Add(this.txtExternalLogger);
            this.groupBox6.Controls.Add(this.chkUseIntegratedLogger);
            this.groupBox6.Location = new System.Drawing.Point(318, 124);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(284, 92);
            this.groupBox6.TabIndex = 20;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Logging program";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 40);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(103, 13);
            this.label8.TabIndex = 2;
            this.label8.Text = "External Application:";
            // 
            // txtExternalLogger
            // 
            this.txtExternalLogger.Location = new System.Drawing.Point(5, 56);
            this.txtExternalLogger.Name = "txtExternalLogger";
            this.txtExternalLogger.Size = new System.Drawing.Size(244, 20);
            this.txtExternalLogger.TabIndex = 1;
            // 
            // chkUseIntegratedLogger
            // 
            this.chkUseIntegratedLogger.AutoSize = true;
            this.chkUseIntegratedLogger.Checked = true;
            this.chkUseIntegratedLogger.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUseIntegratedLogger.Location = new System.Drawing.Point(6, 19);
            this.chkUseIntegratedLogger.Name = "chkUseIntegratedLogger";
            this.chkUseIntegratedLogger.Size = new System.Drawing.Size(157, 17);
            this.chkUseIntegratedLogger.TabIndex = 0;
            this.chkUseIntegratedLogger.Text = "Use integrated PCM Logger";
            this.chkUseIntegratedLogger.UseVisualStyleBackColor = true;
            // 
            // chkConfirmExit
            // 
            this.chkConfirmExit.AutoSize = true;
            this.chkConfirmExit.Location = new System.Drawing.Point(9, 64);
            this.chkConfirmExit.Name = "chkConfirmExit";
            this.chkConfirmExit.Size = new System.Drawing.Size(121, 17);
            this.chkConfirmExit.TabIndex = 21;
            this.chkConfirmExit.Text = "Confirm program exit";
            this.chkConfirmExit.UseVisualStyleBackColor = true;
            // 
            // chkUseTunerMain
            // 
            this.chkUseTunerMain.AutoSize = true;
            this.chkUseTunerMain.Location = new System.Drawing.Point(195, 64);
            this.chkUseTunerMain.Name = "chkUseTunerMain";
            this.chkUseTunerMain.Size = new System.Drawing.Size(150, 17);
            this.chkUseTunerMain.TabIndex = 22;
            this.chkUseTunerMain.Text = "Use Session tabs in Tuner";
            this.chkUseTunerMain.UseVisualStyleBackColor = true;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.chkXySwapWideTables);
            this.groupBox7.Controls.Add(this.chkeShowCellInfo);
            this.groupBox7.Controls.Add(this.chkUseTunerMain);
            this.groupBox7.Controls.Add(this.chkDisableAutoCS);
            this.groupBox7.Controls.Add(this.chkConfirmExit);
            this.groupBox7.Controls.Add(this.chkAutoOpenImportedFile);
            this.groupBox7.Controls.Add(this.txtMultitableChars);
            this.groupBox7.Controls.Add(this.label2);
            this.groupBox7.Controls.Add(this.chkXdfUseTableName);
            this.groupBox7.Controls.Add(this.label5);
            this.groupBox7.Controls.Add(this.numSplashTime);
            this.groupBox7.Location = new System.Drawing.Point(9, 284);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(594, 160);
            this.groupBox7.TabIndex = 23;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Misc";
            // 
            // chkeShowCellInfo
            // 
            this.chkeShowCellInfo.AutoSize = true;
            this.chkeShowCellInfo.Location = new System.Drawing.Point(9, 19);
            this.chkeShowCellInfo.Name = "chkeShowCellInfo";
            this.chkeShowCellInfo.Size = new System.Drawing.Size(170, 17);
            this.chkeShowCellInfo.TabIndex = 1;
            this.chkeShowCellInfo.Text = "Show cell info on mouse move";
            this.chkeShowCellInfo.UseVisualStyleBackColor = true;
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.btnColorMid2);
            this.groupBox8.Controls.Add(this.btnColorMid1);
            this.groupBox8.Controls.Add(this.btnColorMax);
            this.groupBox8.Controls.Add(this.btnColorMin);
            this.groupBox8.Location = new System.Drawing.Point(318, 219);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(284, 59);
            this.groupBox8.TabIndex = 35;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Table conditional formatting";
            // 
            // btnColorMid2
            // 
            this.btnColorMid2.Location = new System.Drawing.Point(86, 19);
            this.btnColorMid2.Name = "btnColorMid2";
            this.btnColorMid2.Size = new System.Drawing.Size(34, 26);
            this.btnColorMid2.TabIndex = 6;
            this.btnColorMid2.UseVisualStyleBackColor = true;
            this.btnColorMid2.Click += new System.EventHandler(this.btnColorMid2_Click);
            // 
            // btnColorMid1
            // 
            this.btnColorMid1.Location = new System.Drawing.Point(46, 19);
            this.btnColorMid1.Name = "btnColorMid1";
            this.btnColorMid1.Size = new System.Drawing.Size(34, 26);
            this.btnColorMid1.TabIndex = 5;
            this.btnColorMid1.UseVisualStyleBackColor = true;
            this.btnColorMid1.Click += new System.EventHandler(this.btnColorMid_Click);
            // 
            // btnColorMax
            // 
            this.btnColorMax.Location = new System.Drawing.Point(126, 19);
            this.btnColorMax.Name = "btnColorMax";
            this.btnColorMax.Size = new System.Drawing.Size(34, 26);
            this.btnColorMax.TabIndex = 3;
            this.btnColorMax.UseVisualStyleBackColor = true;
            this.btnColorMax.Click += new System.EventHandler(this.btnColorMax_Click);
            // 
            // btnColorMin
            // 
            this.btnColorMin.Location = new System.Drawing.Point(6, 19);
            this.btnColorMin.Name = "btnColorMin";
            this.btnColorMin.Size = new System.Drawing.Size(34, 26);
            this.btnColorMin.TabIndex = 1;
            this.btnColorMin.UseVisualStyleBackColor = true;
            this.btnColorMin.Click += new System.EventHandler(this.btnColorMin_Click);
            // 
            // chkXySwapWideTables
            // 
            this.chkXySwapWideTables.AutoSize = true;
            this.chkXySwapWideTables.Location = new System.Drawing.Point(9, 87);
            this.chkXySwapWideTables.Name = "chkXySwapWideTables";
            this.chkXySwapWideTables.Size = new System.Drawing.Size(124, 17);
            this.chkXySwapWideTables.TabIndex = 23;
            this.chkXySwapWideTables.Text = "XY swap wide tables";
            this.chkXySwapWideTables.UseVisualStyleBackColor = true;
            this.chkXySwapWideTables.CheckedChanged += new System.EventHandler(this.chkXySwapWideTables_CheckedChanged);
            // 
            // frmMoreSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 478);
            this.Controls.Add(this.groupBox8);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnOK);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMoreSettings";
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.frmTunerSettings_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTunerTableMinEquivalency)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeypressWait)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTunerMinEqOther)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSplashTime)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.NumericUpDown numTunerTableMinEquivalency;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numKeypressWait;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numTunerMinEqOther;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMultitableChars;
        private System.Windows.Forms.CheckBox chkDisableAutoCS;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox chkRequireValidVerForStock;
        private System.Windows.Forms.CheckBox chkAutoOpenImportedFile;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox chkDisplayMetric;
        private System.Windows.Forms.CheckBox chkDisplayImperial;
        private System.Windows.Forms.CheckBox chkDisplayUndefined;
        private System.Windows.Forms.Label labelUnitSystem;
        private System.Windows.Forms.ComboBox comboUnitSystem;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numSplashTime;
        private System.Windows.Forms.CheckBox chkXdfUseTableName;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtFlashParams;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnBrowseApp;
        private System.Windows.Forms.TextBox txtFlashApp;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtExternalLogger;
        private System.Windows.Forms.CheckBox chkUseIntegratedLogger;
        private System.Windows.Forms.CheckBox chkConfirmExit;
        private System.Windows.Forms.CheckBox chkUseTunerMain;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.CheckBox chkeShowCellInfo;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.Button btnColorMid1;
        private System.Windows.Forms.Button btnColorMax;
        private System.Windows.Forms.Button btnColorMin;
        private System.Windows.Forms.Button btnColorMid2;
        private System.Windows.Forms.CheckBox chkXySwapWideTables;
    }
}