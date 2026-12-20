
namespace UniversalPatcher
{
    partial class frmLogger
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogger));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.timerShowData = new System.Windows.Forms.Timer(this.components);
            this.comboSerialPort = new System.Windows.Forms.ComboBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabLog = new System.Windows.Forms.TabPage();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabLiveLogging = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.btnBrowseProfiles = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.treeProfiles = new System.Windows.Forms.TreeView();
            this.tabPlayback = new System.Windows.Forms.TabPage();
            this.groupLogFiles = new System.Windows.Forms.GroupBox();
            this.radioShowAllLogFiles = new System.Windows.Forms.RadioButton();
            this.radioShowCsvLogFiles = new System.Windows.Forms.RadioButton();
            this.radioShowUPXLogFiles = new System.Windows.Forms.RadioButton();
            this.treeLogFiles = new System.Windows.Forms.TreeView();
            this.btnBrowseLogs = new System.Windows.Forms.Button();
            this.groupPlayback = new System.Windows.Forms.GroupBox();
            this.labelTimeStamp = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.numPlaybackSpeed = new System.Windows.Forms.NumericUpDown();
            this.hScrollPlayback = new System.Windows.Forms.HScrollBar();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.dataGridLogData = new System.Windows.Forms.DataGridView();
            this.contextMenuLogDataGrid = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.removeToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.tabSettings = new System.Windows.Forms.TabPage();
            this.groupPCM = new System.Windows.Forms.GroupBox();
            this.btnDeviceTree = new System.Windows.Forms.Button();
            this.comboCanDevices = new System.Windows.Forms.ComboBox();
            this.txtPcmAddress = new System.Windows.Forms.TextBox();
            this.btnQueryCanDevices = new System.Windows.Forms.Button();
            this.groupCanParams = new System.Windows.Forms.GroupBox();
            this.btnConnectFlags = new System.Windows.Forms.Button();
            this.txtConnectFlag = new System.Windows.Forms.TextBox();
            this.label66 = new System.Windows.Forms.Label();
            this.chkWakeUp = new System.Windows.Forms.CheckBox();
            this.chkStartPeriodic = new System.Windows.Forms.CheckBox();
            this.groupProtocol = new System.Windows.Forms.GroupBox();
            this.radioLSCan = new System.Windows.Forms.RadioButton();
            this.radioHSCAN = new System.Windows.Forms.RadioButton();
            this.radioVPW = new System.Windows.Forms.RadioButton();
            this.groupHWSettings = new System.Windows.Forms.GroupBox();
            this.categories = new System.Windows.Forms.GroupBox();
            this.j2534RadioButton = new System.Windows.Forms.RadioButton();
            this.serialRadioButton = new System.Windows.Forms.RadioButton();
            this.j2534OptionsGroupBox = new System.Windows.Forms.GroupBox();
            this.j2534DeviceList = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.serialOptionsGroupBox = new System.Windows.Forms.GroupBox();
            this.radioTCPIP = new System.Windows.Forms.RadioButton();
            this.radioFTDI = new System.Windows.Forms.RadioButton();
            this.radioRS232 = new System.Windows.Forms.RadioButton();
            this.comboBaudRate = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.comboSerialDeviceType = new System.Windows.Forms.ComboBox();
            this.labelSerialport = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupAdvanced = new System.Windows.Forms.GroupBox();
            this.groupCsvExport = new System.Windows.Forms.GroupBox();
            this.txtDecimalSeparator = new System.Windows.Forms.TextBox();
            this.label37 = new System.Windows.Forms.Label();
            this.btnDateTimeHelp = new System.Windows.Forms.Button();
            this.txtTstampFormat = new System.Windows.Forms.TextBox();
            this.label36 = new System.Windows.Forms.Label();
            this.txtLogSeparator = new System.Windows.Forms.TextBox();
            this.labelSeparator = new System.Windows.Forms.Label();
            this.txtLogFolder = new System.Windows.Forms.TextBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.btnWbInitCmds = new System.Windows.Forms.Button();
            this.btnWBApply = new System.Windows.Forms.Button();
            this.btnWbMoreSettings = new System.Windows.Forms.Button();
            this.txtWBCanId = new System.Windows.Forms.TextBox();
            this.label59 = new System.Windows.Forms.Label();
            this.comboWBport = new System.Windows.Forms.ComboBox();
            this.comboWBType = new System.Windows.Forms.ComboBox();
            this.label45 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.btnBrowsLogFolder = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label64 = new System.Windows.Forms.Label();
            this.numRestartLoggingAfter = new System.Windows.Forms.NumericUpDown();
            this.chkRestartLogging = new System.Windows.Forms.CheckBox();
            this.numAnalyzerNumMessages = new System.Windows.Forms.NumericUpDown();
            this.label62 = new System.Windows.Forms.Label();
            this.chkWriteLog = new System.Windows.Forms.CheckBox();
            this.chkJ2534ServerCreateDebugLog = new System.Windows.Forms.CheckBox();
            this.btnAllSettings = new System.Windows.Forms.Button();
            this.comboStartLoggingKey = new System.Windows.Forms.ComboBox();
            this.label58 = new System.Windows.Forms.Label();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.numRetryDelay = new System.Windows.Forms.NumericUpDown();
            this.numRetryTimes = new System.Windows.Forms.NumericUpDown();
            this.label35 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.chkTestPidCompatibility = new System.Windows.Forms.CheckBox();
            this.btnStartIdleTraffic = new System.Windows.Forms.Button();
            this.numIdleTrafficInterval = new System.Windows.Forms.NumericUpDown();
            this.label21 = new System.Windows.Forms.Label();
            this.btnTimeouts = new System.Windows.Forms.Button();
            this.chkAutoDisconnect = new System.Windows.Forms.CheckBox();
            this.chkJ2534ServerVisible = new System.Windows.Forms.CheckBox();
            this.chkStartJ2534Process = new System.Windows.Forms.CheckBox();
            this.chkVPWFilters = new System.Windows.Forms.CheckBox();
            this.chkReverseSlotNumbers = new System.Windows.Forms.CheckBox();
            this.labelResponseMode = new System.Windows.Forms.Label();
            this.comboResponseMode = new System.Windows.Forms.ComboBox();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btnProfileRefresh = new System.Windows.Forms.Button();
            this.groupDetectSupportedPids = new System.Windows.Forms.GroupBox();
            this.btnFilterByBin = new System.Windows.Forms.Button();
            this.label63 = new System.Windows.Forms.Label();
            this.btnTestPids = new System.Windows.Forms.Button();
            this.comboFilterByOS = new System.Windows.Forms.ComboBox();
            this.btnPidProfileImportDbc = new System.Windows.Forms.Button();
            this.chkContinuousPidTest = new System.Windows.Forms.CheckBox();
            this.btnTestMasterlistPids = new System.Windows.Forms.Button();
            this.btnTestEnabledPids = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnProfileLoad = new System.Windows.Forms.Button();
            this.comboProfileFilename = new System.Windows.Forms.ComboBox();
            this.label57 = new System.Windows.Forms.Label();
            this.label56 = new System.Windows.Forms.Label();
            this.comboProfileCategory = new System.Windows.Forms.ComboBox();
            this.btnSaveProfile = new System.Windows.Forms.Button();
            this.label41 = new System.Windows.Forms.Label();
            this.comboProfilePlatform = new System.Windows.Forms.ComboBox();
            this.dataGridProfile = new System.Windows.Forms.DataGridView();
            this.contextMenuProfile = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.btnQueryPid = new System.Windows.Forms.Button();
            this.label55 = new System.Windows.Forms.Label();
            this.txtParamSearch = new System.Windows.Forms.TextBox();
            this.chkFilterParamsByOS = new System.Windows.Forms.CheckBox();
            this.dataGridSelectedPids = new System.Windows.Forms.DataGridView();
            this.contextMenuEnabledPids = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.removeToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.label46 = new System.Windows.Forms.Label();
            this.tabPidEditor = new System.Windows.Forms.TabPage();
            this.splitContainerProfile2 = new System.Windows.Forms.SplitContainer();
            this.chkPidEditorProfileOnly = new System.Windows.Forms.CheckBox();
            this.chkPidEditorShowCustom = new System.Windows.Forms.CheckBox();
            this.chkPidEditorShowMaster = new System.Windows.Forms.CheckBox();
            this.txtPidEditorFilter = new System.Windows.Forms.TextBox();
            this.label54 = new System.Windows.Forms.Label();
            this.dataGridViewPidEditor = new System.Windows.Forms.DataGridView();
            this.contextMenuPidEditor = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.loadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importPCMHammerFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.addToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.removeToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.duplicateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.massUpdateSelectedPIDsToAllProfilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.massUpdateALLPIDsToAllProfilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnPidEditorImportDBC = new System.Windows.Forms.Button();
            this.comboPidEditorDatatype = new System.Windows.Forms.ComboBox();
            this.label61 = new System.Windows.Forms.Label();
            this.chkPideditorCustom = new System.Windows.Forms.CheckBox();
            this.btnDuplicatePid = new System.Windows.Forms.Button();
            this.btnAddNewPid = new System.Windows.Forms.Button();
            this.comboPidEditorType = new System.Windows.Forms.ComboBox();
            this.label60 = new System.Windows.Forms.Label();
            this.txtPidId = new System.Windows.Forms.TextBox();
            this.txtPidname = new System.Windows.Forms.TextBox();
            this.labelPidEditorId = new System.Windows.Forms.Label();
            this.label40 = new System.Windows.Forms.Label();
            this.groupConversion = new System.Windows.Forms.GroupBox();
            this.txtConversionFormat = new System.Windows.Forms.TextBox();
            this.label53 = new System.Windows.Forms.Label();
            this.txtConversionExpression = new System.Windows.Forms.TextBox();
            this.label52 = new System.Windows.Forms.Label();
            this.txtConversionUnits = new System.Windows.Forms.TextBox();
            this.label51 = new System.Windows.Forms.Label();
            this.txtConversionFalseValue = new System.Windows.Forms.TextBox();
            this.txtConversionTrueValue = new System.Windows.Forms.TextBox();
            this.label50 = new System.Windows.Forms.Label();
            this.label49 = new System.Windows.Forms.Label();
            this.chkConversionBitMapped = new System.Windows.Forms.CheckBox();
            this.label48 = new System.Windows.Forms.Label();
            this.numConversionBitIndex = new System.Windows.Forms.NumericUpDown();
            this.dataGridViewPidEditorConversions = new System.Windows.Forms.DataGridView();
            this.contextMenuPidEditorConversions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.removeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.label47 = new System.Windows.Forms.Label();
            this.labelProfilePids = new System.Windows.Forms.Label();
            this.dataGridViewPidEditorPids = new System.Windows.Forms.DataGridView();
            this.contextMenuPidEditorPids = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabAnalyzer = new System.Windows.Forms.TabPage();
            this.labelPassivePidValues = new System.Windows.Forms.Label();
            this.splitAnalyzer = new System.Windows.Forms.SplitContainer();
            this.dataGridAnalyzer = new System.Windows.Forms.DataGridView();
            this.contextMenuAnalyzer = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showSignalBitsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchSignalFromDBCFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataGridPassivePidValues = new System.Windows.Forms.DataGridView();
            this.chkCombinePids = new System.Windows.Forms.CheckBox();
            this.btnStartStopAnalyzer = new System.Windows.Forms.Button();
            this.btnSaveAnalyzerMsgs = new System.Windows.Forms.Button();
            this.btnAnalyzerSaveCsv = new System.Windows.Forms.Button();
            this.btnClearAnalyzerGrid = new System.Windows.Forms.Button();
            this.chkHideHeartBeat = new System.Windows.Forms.CheckBox();
            this.tabDTC = new System.Windows.Forms.TabPage();
            this.groupDTC = new System.Windows.Forms.GroupBox();
            this.btnDtcDeviceTree = new System.Windows.Forms.Button();
            this.btnTestModulePids = new System.Windows.Forms.Button();
            this.txtPidRange = new System.Windows.Forms.TextBox();
            this.label42 = new System.Windows.Forms.Label();
            this.btnGetFreezeFrames = new System.Windows.Forms.Button();
            this.btnQueryModules = new System.Windows.Forms.Button();
            this.btnQueryDevices = new System.Windows.Forms.Button();
            this.txtDtcCustomModule = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtDtcCustomMode = new System.Windows.Forms.TextBox();
            this.btnDtcCustom = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.btnHistoryDTC = new System.Windows.Forms.Button();
            this.btnGetVINCode = new System.Windows.Forms.Button();
            this.btnCurrentDTC = new System.Windows.Forms.Button();
            this.comboModule = new System.Windows.Forms.ComboBox();
            this.chkDtcAllModules = new System.Windows.Forms.CheckBox();
            this.btnClearCodes = new System.Windows.Forms.Button();
            this.dataGridDtcCodes = new System.Windows.Forms.DataGridView();
            this.Module = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Conversion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Scaling = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuDtc = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.saveCSVToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadCSVToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabConsole = new System.Windows.Forms.TabPage();
            this.groupBox12 = new System.Windows.Forms.GroupBox();
            this.btnReloadResponseFile = new System.Windows.Forms.Button();
            this.btnSelectSimuFile = new System.Windows.Forms.Button();
            this.chkSimulatorActive = new System.Windows.Forms.CheckBox();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.label65 = new System.Windows.Forms.Label();
            this.numFloodByteCount = new System.Windows.Forms.NumericUpDown();
            this.chkFlood4x = new System.Windows.Forms.CheckBox();
            this.txtFloodByte = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkFloodActive = new System.Windows.Forms.CheckBox();
            this.vScrollBarVpwConsole = new System.Windows.Forms.VScrollBar();
            this.richVPWmessages = new System.Windows.Forms.RichTextBox();
            this.txtSendBus = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.chkVpwDevTimestamps = new System.Windows.Forms.CheckBox();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.chkVpwBuffered = new System.Windows.Forms.CheckBox();
            this.chkVpwToFile = new System.Windows.Forms.CheckBox();
            this.chkVpwToScreen = new System.Windows.Forms.CheckBox();
            this.btnStopScript = new System.Windows.Forms.Button();
            this.btnConsoleLoadScript = new System.Windows.Forms.Button();
            this.numConsoleScriptDelay = new System.Windows.Forms.NumericUpDown();
            this.chkConsole4x = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.chkConsoleTimestamps = new System.Windows.Forms.CheckBox();
            this.tabJ2534 = new System.Windows.Forms.TabPage();
            this.splitContainerJconsole = new System.Windows.Forms.SplitContainer();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.chkJConsole4x = new System.Windows.Forms.CheckBox();
            this.labelJconsoleConnected = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.comboJ2534DLL = new System.Windows.Forms.ComboBox();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.btnJconsoleConfigs2 = new System.Windows.Forms.Button();
            this.btnJ2534ConnectFlags2 = new System.Windows.Forms.Button();
            this.txtJ2534ConnectFlags2 = new System.Windows.Forms.TextBox();
            this.chkUsePrimaryChannel = new System.Windows.Forms.CheckBox();
            this.btnJconsoleEditFilters2 = new System.Windows.Forms.Button();
            this.btnJconsoleApplyFilters2 = new System.Windows.Forms.Button();
            this.btnJconsoleSecProtoDisconnect = new System.Windows.Forms.Button();
            this.btnJConsoleReset2 = new System.Windows.Forms.Button();
            this.labelJconsoleFilters2 = new System.Windows.Forms.Label();
            this.txtJConsoleConfigs2 = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.btnJConsoleConnectSecondProtocol = new System.Windows.Forms.Button();
            this.numJ2534PeriodicMsgInterval2 = new System.Windows.Forms.NumericUpDown();
            this.label24 = new System.Windows.Forms.Label();
            this.txtJ2534PeriodicMsg2 = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.btnJ2534SettingsLoad2 = new System.Windows.Forms.Button();
            this.btnJ2534SettingsSaveAs2 = new System.Windows.Forms.Button();
            this.txtJ2534InitBytes2 = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.comboJ2534Init2 = new System.Windows.Forms.ComboBox();
            this.txtJ2534SetPins2 = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.comboJ2534Baudrate2 = new System.Windows.Forms.ComboBox();
            this.comboJ2534Protocol2 = new System.Windows.Forms.ComboBox();
            this.label33 = new System.Windows.Forms.Label();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.chkJconsoleDevTimestamps = new System.Windows.Forms.CheckBox();
            this.chkJconsoleUsebuffer = new System.Windows.Forms.CheckBox();
            this.chkJConsoleTimestamps = new System.Windows.Forms.CheckBox();
            this.chkJConsoleToFile = new System.Windows.Forms.CheckBox();
            this.chkJconsoleToScreen = new System.Windows.Forms.CheckBox();
            this.groupJ2534Options = new System.Windows.Forms.GroupBox();
            this.btnJconsoleConfigs = new System.Windows.Forms.Button();
            this.btnJ2534ConnectFlags = new System.Windows.Forms.Button();
            this.txtJ2534ConnectFlags = new System.Windows.Forms.TextBox();
            this.btnLoadProtocols = new System.Windows.Forms.Button();
            this.btnJconsoleEditFilters = new System.Windows.Forms.Button();
            this.btnSaveProtocols = new System.Windows.Forms.Button();
            this.btnCanFilters = new System.Windows.Forms.Button();
            this.btnJconsoleApplyFilters = new System.Windows.Forms.Button();
            this.btnJConsoleReset = new System.Windows.Forms.Button();
            this.labelJconsoleFilters = new System.Windows.Forms.Label();
            this.txtJConsoleConfigs = new System.Windows.Forms.TextBox();
            this.btnJConsoleConnect = new System.Windows.Forms.Button();
            this.label28 = new System.Windows.Forms.Label();
            this.numJ2534PeriodicMsgInterval = new System.Windows.Forms.NumericUpDown();
            this.label19 = new System.Windows.Forms.Label();
            this.txtJ2534PeriodicMsg = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.btnJ2534SettingsLoad = new System.Windows.Forms.Button();
            this.btnJ2534SettingsSaveAs = new System.Windows.Forms.Button();
            this.txtJ2534InitBytes = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.comboJ2534Init = new System.Windows.Forms.ComboBox();
            this.txtJ2534SetPins = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.comboJ2534Baudrate = new System.Windows.Forms.ComboBox();
            this.comboJ2534Protocol = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.chkShowJconsoleSettings = new System.Windows.Forms.CheckBox();
            this.richJConsole = new System.Windows.Forms.RichTextBox();
            this.vScrollBarJConsole = new System.Windows.Forms.VScrollBar();
            this.txtJConsoleSend = new System.Windows.Forms.TextBox();
            this.btnJConsoleUploadScript = new System.Windows.Forms.Button();
            this.btnJconsoleStopScript = new System.Windows.Forms.Button();
            this.numJConsoleScriptDelay = new System.Windows.Forms.NumericUpDown();
            this.label20 = new System.Windows.Forms.Label();
            this.groupJConsoleProto = new System.Windows.Forms.GroupBox();
            this.radioJConsoleProto2 = new System.Windows.Forms.RadioButton();
            this.radioJConsoleProto1 = new System.Windows.Forms.RadioButton();
            this.tabAlgo = new System.Windows.Forms.TabPage();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.radioFindNgc4 = new System.Windows.Forms.RadioButton();
            this.radioFindSbec = new System.Windows.Forms.RadioButton();
            this.chkEecvSecondKey = new System.Windows.Forms.CheckBox();
            this.radioEecv = new System.Windows.Forms.RadioButton();
            this.txtAlgoRange = new System.Windows.Forms.TextBox();
            this.label38 = new System.Windows.Forms.Label();
            this.radioFindAlgo = new System.Windows.Forms.RadioButton();
            this.btnAlgoTest = new System.Windows.Forms.Button();
            this.txtAlgo = new System.Windows.Forms.TextBox();
            this.labelAlgo = new System.Windows.Forms.Label();
            this.radioFindAllKeys = new System.Windows.Forms.RadioButton();
            this.txtSeed = new System.Windows.Forms.TextBox();
            this.radioFindKey = new System.Windows.Forms.RadioButton();
            this.labelSeed = new System.Windows.Forms.Label();
            this.txtAlgoTest = new System.Windows.Forms.TextBox();
            this.tabDevices = new System.Windows.Forms.TabPage();
            this.dataGridCANDevices = new System.Windows.Forms.DataGridView();
            this.imageListButtons = new System.Windows.Forms.ImageList(this.components);
            this.labelProgress = new System.Windows.Forms.Label();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnStartStop = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.RichTextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newProfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadProfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveProfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveProfileAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showOldPIDProfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.playbackUPXLogfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportLogDataToCSVToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveVPWConsoleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveJConsoleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.touristToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.basicToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.advancedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.actionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.connectDisconnectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.filterSupportedPidsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparatorAction = new System.Windows.Forms.ToolStripSeparator();
            this.clearJConsoleDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearVPWConsoleDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.parseBinfileToScriptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseLogfileToBinToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.customizableParserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseLogfileToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseCANLogfileToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseCANMode36LogfileToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseCAN23LogfileToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseCAN78LogfileToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseKline23LogfileToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseVPWConsoleLogToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customizableParserToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.parseVPWLogToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseCANLogToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseCAN36LogToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseCAN23LogToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseCAN78LogToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseKline23LogToBinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.queryCANDevicesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.queryCANDevicesMainConnectionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dashboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.graphicsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.graphicsLogfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.histogramLiveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.histogramLogfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sendControlCommandsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.serialportServerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.patcherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tunerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.launcherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.creditsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.homepageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparatorHelp = new System.Windows.Forms.ToolStripSeparator();
            this.createDebugLogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.labelConnected = new System.Windows.Forms.Label();
            this.timerSearchParams = new System.Windows.Forms.Timer(this.components);
            this.timerKeepBusQuiet = new System.Windows.Forms.Timer(this.components);
            this.timerWaitCANQuery = new System.Windows.Forms.Timer(this.components);
            this.timerPlayback = new System.Windows.Forms.Timer(this.components);
            this.timerDeviceStatus = new System.Windows.Forms.Timer(this.components);
            this.timerShowLogTxt = new System.Windows.Forms.Timer(this.components);
            this.timerJconsoleShowLogText = new System.Windows.Forms.Timer(this.components);
            this.labelProtocol = new System.Windows.Forms.Label();
            this.labelAFR = new System.Windows.Forms.Label();
            this.timerAnalyzerCombined = new System.Windows.Forms.Timer(this.components);
            this.timerAnalyzer = new System.Windows.Forms.Timer(this.components);
            this.contextMenuConnectFlags = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuConfigs = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuConnectFlags2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuConfigs2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuConnectFlagsMain = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.rbLog = new System.Windows.Forms.RadioButton();
            this.groupTabButtons = new System.Windows.Forms.GroupBox();
            this.rbDevices = new System.Windows.Forms.RadioButton();
            this.rbAlgo = new System.Windows.Forms.RadioButton();
            this.rbJ2534 = new System.Windows.Forms.RadioButton();
            this.rbConsole = new System.Windows.Forms.RadioButton();
            this.rbDTC = new System.Windows.Forms.RadioButton();
            this.rbAnalyzer = new System.Windows.Forms.RadioButton();
            this.rbPidEditor = new System.Windows.Forms.RadioButton();
            this.rbProfile = new System.Windows.Forms.RadioButton();
            this.rbSettings = new System.Windows.Forms.RadioButton();
            this.btnAldlImport = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabLiveLogging.SuspendLayout();
            this.tabPlayback.SuspendLayout();
            this.groupLogFiles.SuspendLayout();
            this.groupPlayback.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPlaybackSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridLogData)).BeginInit();
            this.contextMenuLogDataGrid.SuspendLayout();
            this.tabSettings.SuspendLayout();
            this.groupPCM.SuspendLayout();
            this.groupCanParams.SuspendLayout();
            this.groupProtocol.SuspendLayout();
            this.groupHWSettings.SuspendLayout();
            this.categories.SuspendLayout();
            this.j2534OptionsGroupBox.SuspendLayout();
            this.serialOptionsGroupBox.SuspendLayout();
            this.groupAdvanced.SuspendLayout();
            this.groupCsvExport.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRestartLoggingAfter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAnalyzerNumMessages)).BeginInit();
            this.groupBox10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryDelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryTimes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIdleTrafficInterval)).BeginInit();
            this.tabProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupDetectSupportedPids.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridProfile)).BeginInit();
            this.contextMenuProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSelectedPids)).BeginInit();
            this.contextMenuEnabledPids.SuspendLayout();
            this.tabPidEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerProfile2)).BeginInit();
            this.splitContainerProfile2.Panel1.SuspendLayout();
            this.splitContainerProfile2.Panel2.SuspendLayout();
            this.splitContainerProfile2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPidEditor)).BeginInit();
            this.contextMenuPidEditor.SuspendLayout();
            this.groupConversion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConversionBitIndex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPidEditorConversions)).BeginInit();
            this.contextMenuPidEditorConversions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPidEditorPids)).BeginInit();
            this.contextMenuPidEditorPids.SuspendLayout();
            this.tabAnalyzer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitAnalyzer)).BeginInit();
            this.splitAnalyzer.Panel1.SuspendLayout();
            this.splitAnalyzer.Panel2.SuspendLayout();
            this.splitAnalyzer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAnalyzer)).BeginInit();
            this.contextMenuAnalyzer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPassivePidValues)).BeginInit();
            this.tabDTC.SuspendLayout();
            this.groupDTC.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridDtcCodes)).BeginInit();
            this.contextMenuDtc.SuspendLayout();
            this.tabConsole.SuspendLayout();
            this.groupBox12.SuspendLayout();
            this.groupBox11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFloodByteCount)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConsoleScriptDelay)).BeginInit();
            this.tabJ2534.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerJconsole)).BeginInit();
            this.splitContainerJconsole.Panel1.SuspendLayout();
            this.splitContainerJconsole.Panel2.SuspendLayout();
            this.splitContainerJconsole.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numJ2534PeriodicMsgInterval2)).BeginInit();
            this.groupBox8.SuspendLayout();
            this.groupJ2534Options.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numJ2534PeriodicMsgInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numJConsoleScriptDelay)).BeginInit();
            this.groupJConsoleProto.SuspendLayout();
            this.tabAlgo.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.tabDevices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCANDevices)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.groupTabButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerShowData
            // 
            this.timerShowData.Interval = 300;
            this.timerShowData.Tick += new System.EventHandler(this.timerShowData_Tick);
            // 
            // comboSerialPort
            // 
            this.comboSerialPort.FormattingEnabled = true;
            this.comboSerialPort.Location = new System.Drawing.Point(80, 54);
            this.comboSerialPort.Name = "comboSerialPort";
            this.comboSerialPort.Size = new System.Drawing.Size(255, 21);
            this.comboSerialPort.TabIndex = 2;
            this.comboSerialPort.SelectedIndexChanged += new System.EventHandler(this.comboSerialPort_SelectedIndexChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabLog);
            this.tabControl1.Controls.Add(this.tabSettings);
            this.tabControl1.Controls.Add(this.tabProfile);
            this.tabControl1.Controls.Add(this.tabPidEditor);
            this.tabControl1.Controls.Add(this.tabAnalyzer);
            this.tabControl1.Controls.Add(this.tabDTC);
            this.tabControl1.Controls.Add(this.tabConsole);
            this.tabControl1.Controls.Add(this.tabJ2534);
            this.tabControl1.Controls.Add(this.tabAlgo);
            this.tabControl1.Controls.Add(this.tabDevices);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1082, 497);
            this.tabControl1.TabIndex = 3;
            // 
            // tabLog
            // 
            this.tabLog.Controls.Add(this.splitContainer3);
            this.tabLog.ImageKey = "tab_log_32.png";
            this.tabLog.Location = new System.Drawing.Point(4, 22);
            this.tabLog.Name = "tabLog";
            this.tabLog.Padding = new System.Windows.Forms.Padding(3);
            this.tabLog.Size = new System.Drawing.Size(1074, 471);
            this.tabLog.TabIndex = 0;
            this.tabLog.Text = "Log";
            this.tabLog.UseVisualStyleBackColor = true;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(3, 3);
            this.splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.tabControl2);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.dataGridLogData);
            this.splitContainer3.Size = new System.Drawing.Size(1068, 465);
            this.splitContainer3.SplitterDistance = 690;
            this.splitContainer3.TabIndex = 39;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabLiveLogging);
            this.tabControl2.Controls.Add(this.tabPlayback);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Location = new System.Drawing.Point(0, 0);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(690, 465);
            this.tabControl2.TabIndex = 38;
            // 
            // tabLiveLogging
            // 
            this.tabLiveLogging.Controls.Add(this.label3);
            this.tabLiveLogging.Controls.Add(this.btnBrowseProfiles);
            this.tabLiveLogging.Controls.Add(this.treeProfiles);
            this.tabLiveLogging.Location = new System.Drawing.Point(4, 22);
            this.tabLiveLogging.Name = "tabLiveLogging";
            this.tabLiveLogging.Padding = new System.Windows.Forms.Padding(3);
            this.tabLiveLogging.Size = new System.Drawing.Size(682, 439);
            this.tabLiveLogging.TabIndex = 0;
            this.tabLiveLogging.Text = "Live";
            this.tabLiveLogging.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(0, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 13);
            this.label3.TabIndex = 30;
            this.label3.Text = "Profile:";
            // 
            // btnBrowseProfiles
            // 
            this.btnBrowseProfiles.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseProfiles.ImageKey = "explorer.ico";
            this.btnBrowseProfiles.ImageList = this.imageList1;
            this.btnBrowseProfiles.Location = new System.Drawing.Point(649, 3);
            this.btnBrowseProfiles.Name = "btnBrowseProfiles";
            this.btnBrowseProfiles.Size = new System.Drawing.Size(30, 22);
            this.btnBrowseProfiles.TabIndex = 36;
            this.btnBrowseProfiles.UseVisualStyleBackColor = true;
            this.btnBrowseProfiles.Click += new System.EventHandler(this.btnBrowseProfiles_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "category.ico");
            this.imageList1.Images.SetKeyName(1, "explorer.ico");
            this.imageList1.Images.SetKeyName(2, "Modify.ico");
            this.imageList1.Images.SetKeyName(3, "speedo.ico");
            // 
            // treeProfiles
            // 
            this.treeProfiles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.treeProfiles.HideSelection = false;
            this.treeProfiles.ImageIndex = 0;
            this.treeProfiles.ImageList = this.imageList1;
            this.treeProfiles.Location = new System.Drawing.Point(0, 31);
            this.treeProfiles.Name = "treeProfiles";
            this.treeProfiles.SelectedImageIndex = 0;
            this.treeProfiles.Size = new System.Drawing.Size(682, 408);
            this.treeProfiles.TabIndex = 32;
            // 
            // tabPlayback
            // 
            this.tabPlayback.Controls.Add(this.groupLogFiles);
            this.tabPlayback.Controls.Add(this.groupPlayback);
            this.tabPlayback.Location = new System.Drawing.Point(4, 22);
            this.tabPlayback.Name = "tabPlayback";
            this.tabPlayback.Padding = new System.Windows.Forms.Padding(3);
            this.tabPlayback.Size = new System.Drawing.Size(682, 439);
            this.tabPlayback.TabIndex = 1;
            this.tabPlayback.Text = "Playback";
            this.tabPlayback.UseVisualStyleBackColor = true;
            // 
            // groupLogFiles
            // 
            this.groupLogFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupLogFiles.Controls.Add(this.radioShowAllLogFiles);
            this.groupLogFiles.Controls.Add(this.radioShowCsvLogFiles);
            this.groupLogFiles.Controls.Add(this.radioShowUPXLogFiles);
            this.groupLogFiles.Controls.Add(this.treeLogFiles);
            this.groupLogFiles.Controls.Add(this.btnBrowseLogs);
            this.groupLogFiles.Location = new System.Drawing.Point(0, 0);
            this.groupLogFiles.Name = "groupLogFiles";
            this.groupLogFiles.Size = new System.Drawing.Size(676, 350);
            this.groupLogFiles.TabIndex = 37;
            this.groupLogFiles.TabStop = false;
            this.groupLogFiles.Text = "Logfiles";
            // 
            // radioShowAllLogFiles
            // 
            this.radioShowAllLogFiles.AutoSize = true;
            this.radioShowAllLogFiles.Location = new System.Drawing.Point(158, 10);
            this.radioShowAllLogFiles.Name = "radioShowAllLogFiles";
            this.radioShowAllLogFiles.Size = new System.Drawing.Size(36, 17);
            this.radioShowAllLogFiles.TabIndex = 38;
            this.radioShowAllLogFiles.TabStop = true;
            this.radioShowAllLogFiles.Text = "All";
            this.radioShowAllLogFiles.UseVisualStyleBackColor = true;
            this.radioShowAllLogFiles.CheckedChanged += new System.EventHandler(this.radioShowAllLogFiles_CheckedChanged);
            // 
            // radioShowCsvLogFiles
            // 
            this.radioShowCsvLogFiles.AutoSize = true;
            this.radioShowCsvLogFiles.Location = new System.Drawing.Point(106, 10);
            this.radioShowCsvLogFiles.Name = "radioShowCsvLogFiles";
            this.radioShowCsvLogFiles.Size = new System.Drawing.Size(46, 17);
            this.radioShowCsvLogFiles.TabIndex = 37;
            this.radioShowCsvLogFiles.TabStop = true;
            this.radioShowCsvLogFiles.Text = "CSV";
            this.radioShowCsvLogFiles.UseVisualStyleBackColor = true;
            this.radioShowCsvLogFiles.CheckedChanged += new System.EventHandler(this.radioShowCsvLogFiles_CheckedChanged);
            // 
            // radioShowUPXLogFiles
            // 
            this.radioShowUPXLogFiles.AutoSize = true;
            this.radioShowUPXLogFiles.Checked = true;
            this.radioShowUPXLogFiles.Location = new System.Drawing.Point(53, 10);
            this.radioShowUPXLogFiles.Name = "radioShowUPXLogFiles";
            this.radioShowUPXLogFiles.Size = new System.Drawing.Size(47, 17);
            this.radioShowUPXLogFiles.TabIndex = 36;
            this.radioShowUPXLogFiles.TabStop = true;
            this.radioShowUPXLogFiles.Text = "UPX";
            this.radioShowUPXLogFiles.UseVisualStyleBackColor = true;
            this.radioShowUPXLogFiles.CheckedChanged += new System.EventHandler(this.radioShowUPXLogFiles_CheckedChanged);
            // 
            // treeLogFiles
            // 
            this.treeLogFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.treeLogFiles.HideSelection = false;
            this.treeLogFiles.ImageIndex = 0;
            this.treeLogFiles.ImageList = this.imageList1;
            this.treeLogFiles.Location = new System.Drawing.Point(1, 32);
            this.treeLogFiles.Name = "treeLogFiles";
            this.treeLogFiles.SelectedImageIndex = 0;
            this.treeLogFiles.Size = new System.Drawing.Size(675, 312);
            this.treeLogFiles.TabIndex = 34;
            this.treeLogFiles.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeLogFiles_AfterSelect_1);
            // 
            // btnBrowseLogs
            // 
            this.btnBrowseLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseLogs.ImageKey = "explorer.ico";
            this.btnBrowseLogs.ImageList = this.imageList1;
            this.btnBrowseLogs.Location = new System.Drawing.Point(643, 7);
            this.btnBrowseLogs.Name = "btnBrowseLogs";
            this.btnBrowseLogs.Size = new System.Drawing.Size(30, 22);
            this.btnBrowseLogs.TabIndex = 35;
            this.btnBrowseLogs.UseVisualStyleBackColor = true;
            this.btnBrowseLogs.Click += new System.EventHandler(this.btnBrowseLogs_Click);
            // 
            // groupPlayback
            // 
            this.groupPlayback.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupPlayback.Controls.Add(this.labelTimeStamp);
            this.groupPlayback.Controls.Add(this.label39);
            this.groupPlayback.Controls.Add(this.numPlaybackSpeed);
            this.groupPlayback.Controls.Add(this.hScrollPlayback);
            this.groupPlayback.Controls.Add(this.btnPlay);
            this.groupPlayback.Controls.Add(this.btnPause);
            this.groupPlayback.Location = new System.Drawing.Point(1, 356);
            this.groupPlayback.Name = "groupPlayback";
            this.groupPlayback.Size = new System.Drawing.Size(675, 83);
            this.groupPlayback.TabIndex = 31;
            this.groupPlayback.TabStop = false;
            this.groupPlayback.Text = "Playback";
            // 
            // labelTimeStamp
            // 
            this.labelTimeStamp.AutoSize = true;
            this.labelTimeStamp.Location = new System.Drawing.Point(269, 28);
            this.labelTimeStamp.Name = "labelTimeStamp";
            this.labelTimeStamp.Size = new System.Drawing.Size(10, 13);
            this.labelTimeStamp.TabIndex = 5;
            this.labelTimeStamp.Text = "-";
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(129, 26);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(41, 13);
            this.label39.TabIndex = 4;
            this.label39.Text = "Speed:";
            // 
            // numPlaybackSpeed
            // 
            this.numPlaybackSpeed.DecimalPlaces = 2;
            this.numPlaybackSpeed.Location = new System.Drawing.Point(176, 24);
            this.numPlaybackSpeed.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numPlaybackSpeed.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numPlaybackSpeed.Name = "numPlaybackSpeed";
            this.numPlaybackSpeed.Size = new System.Drawing.Size(72, 20);
            this.numPlaybackSpeed.TabIndex = 3;
            this.numPlaybackSpeed.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPlaybackSpeed.ValueChanged += new System.EventHandler(this.numPlaybackSpeed_ValueChanged);
            // 
            // hScrollPlayback
            // 
            this.hScrollPlayback.Location = new System.Drawing.Point(6, 50);
            this.hScrollPlayback.Name = "hScrollPlayback";
            this.hScrollPlayback.Size = new System.Drawing.Size(404, 24);
            this.hScrollPlayback.TabIndex = 2;
            this.hScrollPlayback.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hScrollPlayback_Scroll);
            // 
            // btnPlay
            // 
            this.btnPlay.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlay.Location = new System.Drawing.Point(54, 21);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(40, 26);
            this.btnPlay.TabIndex = 1;
            this.btnPlay.Text = ">";
            this.btnPlay.UseVisualStyleBackColor = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnPause
            // 
            this.btnPause.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.Location = new System.Drawing.Point(8, 21);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(40, 26);
            this.btnPause.TabIndex = 0;
            this.btnPause.Text = "| |";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // dataGridLogData
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridLogData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridLogData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridLogData.ContextMenuStrip = this.contextMenuLogDataGrid;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridLogData.DefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridLogData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridLogData.Location = new System.Drawing.Point(0, 0);
            this.dataGridLogData.Name = "dataGridLogData";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridLogData.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridLogData.Size = new System.Drawing.Size(374, 465);
            this.dataGridLogData.TabIndex = 8;
            this.dataGridLogData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridLogData_CellContentClick);
            // 
            // contextMenuLogDataGrid
            // 
            this.contextMenuLogDataGrid.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.removeToolStripMenuItem4});
            this.contextMenuLogDataGrid.Name = "contextMenuLogDataGrid";
            this.contextMenuLogDataGrid.Size = new System.Drawing.Size(118, 26);
            // 
            // removeToolStripMenuItem4
            // 
            this.removeToolStripMenuItem4.Name = "removeToolStripMenuItem4";
            this.removeToolStripMenuItem4.Size = new System.Drawing.Size(117, 22);
            this.removeToolStripMenuItem4.Text = "Remove";
            this.removeToolStripMenuItem4.Click += new System.EventHandler(this.removeToolStripMenuItem4_Click);
            // 
            // tabSettings
            // 
            this.tabSettings.Controls.Add(this.groupPCM);
            this.tabSettings.Controls.Add(this.groupCanParams);
            this.tabSettings.Controls.Add(this.groupProtocol);
            this.tabSettings.Controls.Add(this.groupHWSettings);
            this.tabSettings.Controls.Add(this.groupAdvanced);
            this.tabSettings.ImageKey = "tab_settings_32.png";
            this.tabSettings.Location = new System.Drawing.Point(4, 22);
            this.tabSettings.Name = "tabSettings";
            this.tabSettings.Size = new System.Drawing.Size(1074, 471);
            this.tabSettings.TabIndex = 3;
            this.tabSettings.Text = "Settings";
            this.tabSettings.UseVisualStyleBackColor = true;
            this.tabSettings.Click += new System.EventHandler(this.tabSettings_Click);
            // 
            // groupPCM
            // 
            this.groupPCM.Controls.Add(this.btnDeviceTree);
            this.groupPCM.Controls.Add(this.comboCanDevices);
            this.groupPCM.Controls.Add(this.txtPcmAddress);
            this.groupPCM.Controls.Add(this.btnQueryCanDevices);
            this.groupPCM.Location = new System.Drawing.Point(14, 383);
            this.groupPCM.Name = "groupPCM";
            this.groupPCM.Size = new System.Drawing.Size(355, 74);
            this.groupPCM.TabIndex = 39;
            this.groupPCM.TabStop = false;
            this.groupPCM.Text = "PCM";
            // 
            // btnDeviceTree
            // 
            this.btnDeviceTree.Enabled = false;
            this.btnDeviceTree.Location = new System.Drawing.Point(77, 19);
            this.btnDeviceTree.Name = "btnDeviceTree";
            this.btnDeviceTree.Size = new System.Drawing.Size(35, 20);
            this.btnDeviceTree.TabIndex = 11;
            this.btnDeviceTree.Text = "...";
            this.btnDeviceTree.UseVisualStyleBackColor = true;
            this.btnDeviceTree.Click += new System.EventHandler(this.btnDeviceTree_Click);
            // 
            // comboCanDevices
            // 
            this.comboCanDevices.Enabled = false;
            this.comboCanDevices.FormattingEnabled = true;
            this.comboCanDevices.Location = new System.Drawing.Point(5, 45);
            this.comboCanDevices.Name = "comboCanDevices";
            this.comboCanDevices.Size = new System.Drawing.Size(223, 21);
            this.comboCanDevices.TabIndex = 10;
            this.comboCanDevices.SelectedIndexChanged += new System.EventHandler(this.comboCanDevices_SelectedIndexChanged);
            // 
            // txtPcmAddress
            // 
            this.txtPcmAddress.Location = new System.Drawing.Point(6, 19);
            this.txtPcmAddress.Name = "txtPcmAddress";
            this.txtPcmAddress.Size = new System.Drawing.Size(65, 20);
            this.txtPcmAddress.TabIndex = 3;
            // 
            // btnQueryCanDevices
            // 
            this.btnQueryCanDevices.Location = new System.Drawing.Point(234, 43);
            this.btnQueryCanDevices.Name = "btnQueryCanDevices";
            this.btnQueryCanDevices.Size = new System.Drawing.Size(101, 23);
            this.btnQueryCanDevices.TabIndex = 9;
            this.btnQueryCanDevices.Text = "Query devices...";
            this.btnQueryCanDevices.UseVisualStyleBackColor = true;
            this.btnQueryCanDevices.Click += new System.EventHandler(this.btnQueryCanDevices_Click);
            // 
            // groupCanParams
            // 
            this.groupCanParams.Controls.Add(this.btnConnectFlags);
            this.groupCanParams.Controls.Add(this.txtConnectFlag);
            this.groupCanParams.Controls.Add(this.label66);
            this.groupCanParams.Controls.Add(this.chkWakeUp);
            this.groupCanParams.Controls.Add(this.chkStartPeriodic);
            this.groupCanParams.Location = new System.Drawing.Point(14, 307);
            this.groupCanParams.Name = "groupCanParams";
            this.groupCanParams.Size = new System.Drawing.Size(355, 69);
            this.groupCanParams.TabIndex = 38;
            this.groupCanParams.TabStop = false;
            this.groupCanParams.Text = "CAN parameters";
            // 
            // btnConnectFlags
            // 
            this.btnConnectFlags.Location = new System.Drawing.Point(249, 41);
            this.btnConnectFlags.Name = "btnConnectFlags";
            this.btnConnectFlags.Size = new System.Drawing.Size(23, 22);
            this.btnConnectFlags.TabIndex = 9;
            this.btnConnectFlags.Text = ">";
            this.btnConnectFlags.UseVisualStyleBackColor = true;
            this.btnConnectFlags.Click += new System.EventHandler(this.btnConnectFlags_Click);
            // 
            // txtConnectFlag
            // 
            this.txtConnectFlag.Location = new System.Drawing.Point(81, 42);
            this.txtConnectFlag.Name = "txtConnectFlag";
            this.txtConnectFlag.Size = new System.Drawing.Size(162, 20);
            this.txtConnectFlag.TabIndex = 8;
            // 
            // label66
            // 
            this.label66.AutoSize = true;
            this.label66.Location = new System.Drawing.Point(5, 45);
            this.label66.Name = "label66";
            this.label66.Size = new System.Drawing.Size(67, 13);
            this.label66.TabIndex = 7;
            this.label66.Text = "Connectflag:";
            // 
            // chkWakeUp
            // 
            this.chkWakeUp.AutoSize = true;
            this.chkWakeUp.Enabled = false;
            this.chkWakeUp.Location = new System.Drawing.Point(147, 19);
            this.chkWakeUp.Name = "chkWakeUp";
            this.chkWakeUp.Size = new System.Drawing.Size(96, 17);
            this.chkWakeUp.TabIndex = 6;
            this.chkWakeUp.Text = "Wake up PCM";
            this.chkWakeUp.UseVisualStyleBackColor = true;
            // 
            // chkStartPeriodic
            // 
            this.chkStartPeriodic.AutoSize = true;
            this.chkStartPeriodic.Location = new System.Drawing.Point(8, 19);
            this.chkStartPeriodic.Name = "chkStartPeriodic";
            this.chkStartPeriodic.Size = new System.Drawing.Size(133, 17);
            this.chkStartPeriodic.TabIndex = 5;
            this.chkStartPeriodic.Text = "Start periodic message";
            this.chkStartPeriodic.UseVisualStyleBackColor = true;
            // 
            // groupProtocol
            // 
            this.groupProtocol.Controls.Add(this.radioLSCan);
            this.groupProtocol.Controls.Add(this.radioHSCAN);
            this.groupProtocol.Controls.Add(this.radioVPW);
            this.groupProtocol.Location = new System.Drawing.Point(10, 252);
            this.groupProtocol.Name = "groupProtocol";
            this.groupProtocol.Size = new System.Drawing.Size(359, 49);
            this.groupProtocol.TabIndex = 36;
            this.groupProtocol.TabStop = false;
            this.groupProtocol.Text = "Protocol";
            // 
            // radioLSCan
            // 
            this.radioLSCan.AutoSize = true;
            this.radioLSCan.Location = new System.Drawing.Point(250, 17);
            this.radioLSCan.Name = "radioLSCan";
            this.radioLSCan.Size = new System.Drawing.Size(89, 17);
            this.radioLSCan.TabIndex = 4;
            this.radioLSCan.TabStop = true;
            this.radioLSCan.Text = "LS-CAN pin 1";
            this.radioLSCan.UseVisualStyleBackColor = true;
            this.radioLSCan.CheckedChanged += new System.EventHandler(this.radioLSCan_CheckedChanged);
            // 
            // radioHSCAN
            // 
            this.radioHSCAN.AutoSize = true;
            this.radioHSCAN.Location = new System.Drawing.Point(106, 17);
            this.radioHSCAN.Name = "radioHSCAN";
            this.radioHSCAN.Size = new System.Drawing.Size(109, 17);
            this.radioHSCAN.TabIndex = 1;
            this.radioHSCAN.TabStop = true;
            this.radioHSCAN.Text = "HS-CAN pin 6+14";
            this.radioHSCAN.UseVisualStyleBackColor = true;
            this.radioHSCAN.CheckedChanged += new System.EventHandler(this.radioCAN_CheckedChanged);
            // 
            // radioVPW
            // 
            this.radioVPW.AutoSize = true;
            this.radioVPW.Checked = true;
            this.radioVPW.Location = new System.Drawing.Point(12, 17);
            this.radioVPW.Name = "radioVPW";
            this.radioVPW.Size = new System.Drawing.Size(50, 17);
            this.radioVPW.TabIndex = 0;
            this.radioVPW.TabStop = true;
            this.radioVPW.Text = "VPW";
            this.radioVPW.UseVisualStyleBackColor = true;
            this.radioVPW.CheckedChanged += new System.EventHandler(this.radioVPW_CheckedChanged);
            // 
            // groupHWSettings
            // 
            this.groupHWSettings.Controls.Add(this.categories);
            this.groupHWSettings.Controls.Add(this.j2534OptionsGroupBox);
            this.groupHWSettings.Controls.Add(this.serialOptionsGroupBox);
            this.groupHWSettings.Location = new System.Drawing.Point(8, 3);
            this.groupHWSettings.Name = "groupHWSettings";
            this.groupHWSettings.Size = new System.Drawing.Size(361, 243);
            this.groupHWSettings.TabIndex = 22;
            this.groupHWSettings.TabStop = false;
            // 
            // categories
            // 
            this.categories.Controls.Add(this.j2534RadioButton);
            this.categories.Controls.Add(this.serialRadioButton);
            this.categories.Location = new System.Drawing.Point(6, 19);
            this.categories.Name = "categories";
            this.categories.Size = new System.Drawing.Size(174, 71);
            this.categories.TabIndex = 18;
            this.categories.TabStop = false;
            this.categories.Text = "Device &Category";
            // 
            // j2534RadioButton
            // 
            this.j2534RadioButton.AutoSize = true;
            this.j2534RadioButton.Location = new System.Drawing.Point(7, 46);
            this.j2534RadioButton.Name = "j2534RadioButton";
            this.j2534RadioButton.Size = new System.Drawing.Size(91, 17);
            this.j2534RadioButton.TabIndex = 1;
            this.j2534RadioButton.Text = "&J2534 Device";
            this.j2534RadioButton.UseVisualStyleBackColor = true;
            this.j2534RadioButton.CheckedChanged += new System.EventHandler(this.j2534RadioButton_CheckedChanged);
            // 
            // serialRadioButton
            // 
            this.serialRadioButton.AutoSize = true;
            this.serialRadioButton.Checked = true;
            this.serialRadioButton.Location = new System.Drawing.Point(7, 20);
            this.serialRadioButton.Name = "serialRadioButton";
            this.serialRadioButton.Size = new System.Drawing.Size(110, 17);
            this.serialRadioButton.TabIndex = 0;
            this.serialRadioButton.TabStop = true;
            this.serialRadioButton.Text = "&Serial Port Device";
            this.serialRadioButton.UseVisualStyleBackColor = true;
            this.serialRadioButton.CheckedChanged += new System.EventHandler(this.serialRadioButton_CheckedChanged);
            // 
            // j2534OptionsGroupBox
            // 
            this.j2534OptionsGroupBox.Controls.Add(this.j2534DeviceList);
            this.j2534OptionsGroupBox.Controls.Add(this.label5);
            this.j2534OptionsGroupBox.Enabled = false;
            this.j2534OptionsGroupBox.Location = new System.Drawing.Point(189, 19);
            this.j2534OptionsGroupBox.Name = "j2534OptionsGroupBox";
            this.j2534OptionsGroupBox.Size = new System.Drawing.Size(165, 72);
            this.j2534OptionsGroupBox.TabIndex = 19;
            this.j2534OptionsGroupBox.TabStop = false;
            this.j2534OptionsGroupBox.Text = "J2534 Device Options";
            // 
            // j2534DeviceList
            // 
            this.j2534DeviceList.FormattingEnabled = true;
            this.j2534DeviceList.Location = new System.Drawing.Point(7, 37);
            this.j2534DeviceList.Name = "j2534DeviceList";
            this.j2534DeviceList.Size = new System.Drawing.Size(146, 21);
            this.j2534DeviceList.TabIndex = 1;
            this.j2534DeviceList.SelectedIndexChanged += new System.EventHandler(this.j2534DeviceList_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 21);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "&Device Type";
            // 
            // serialOptionsGroupBox
            // 
            this.serialOptionsGroupBox.Controls.Add(this.radioTCPIP);
            this.serialOptionsGroupBox.Controls.Add(this.radioFTDI);
            this.serialOptionsGroupBox.Controls.Add(this.radioRS232);
            this.serialOptionsGroupBox.Controls.Add(this.comboBaudRate);
            this.serialOptionsGroupBox.Controls.Add(this.label7);
            this.serialOptionsGroupBox.Controls.Add(this.comboSerialDeviceType);
            this.serialOptionsGroupBox.Controls.Add(this.labelSerialport);
            this.serialOptionsGroupBox.Controls.Add(this.comboSerialPort);
            this.serialOptionsGroupBox.Controls.Add(this.label4);
            this.serialOptionsGroupBox.Location = new System.Drawing.Point(6, 96);
            this.serialOptionsGroupBox.Name = "serialOptionsGroupBox";
            this.serialOptionsGroupBox.Size = new System.Drawing.Size(348, 133);
            this.serialOptionsGroupBox.TabIndex = 20;
            this.serialOptionsGroupBox.TabStop = false;
            this.serialOptionsGroupBox.Text = "Serialport options";
            // 
            // radioTCPIP
            // 
            this.radioTCPIP.AutoSize = true;
            this.radioTCPIP.Location = new System.Drawing.Point(146, 25);
            this.radioTCPIP.Name = "radioTCPIP";
            this.radioTCPIP.Size = new System.Drawing.Size(61, 17);
            this.radioTCPIP.TabIndex = 23;
            this.radioTCPIP.TabStop = true;
            this.radioTCPIP.Text = "TCP/IP";
            this.radioTCPIP.UseVisualStyleBackColor = true;
            this.radioTCPIP.CheckedChanged += new System.EventHandler(this.radioTCPIP_CheckedChanged);
            // 
            // radioFTDI
            // 
            this.radioFTDI.AutoSize = true;
            this.radioFTDI.Location = new System.Drawing.Point(80, 25);
            this.radioFTDI.Name = "radioFTDI";
            this.radioFTDI.Size = new System.Drawing.Size(49, 17);
            this.radioFTDI.TabIndex = 22;
            this.radioFTDI.TabStop = true;
            this.radioFTDI.Text = "FTDI";
            this.radioFTDI.UseVisualStyleBackColor = true;
            this.radioFTDI.CheckedChanged += new System.EventHandler(this.radioFTDI_CheckedChanged);
            // 
            // radioRS232
            // 
            this.radioRS232.AutoSize = true;
            this.radioRS232.Location = new System.Drawing.Point(7, 25);
            this.radioRS232.Name = "radioRS232";
            this.radioRS232.Size = new System.Drawing.Size(51, 17);
            this.radioRS232.TabIndex = 21;
            this.radioRS232.TabStop = true;
            this.radioRS232.Text = "Serial";
            this.radioRS232.UseVisualStyleBackColor = true;
            this.radioRS232.CheckedChanged += new System.EventHandler(this.radioRS232_CheckedChanged);
            // 
            // comboBaudRate
            // 
            this.comboBaudRate.FormattingEnabled = true;
            this.comboBaudRate.Location = new System.Drawing.Point(80, 106);
            this.comboBaudRate.Name = "comboBaudRate";
            this.comboBaudRate.Size = new System.Drawing.Size(256, 21);
            this.comboBaudRate.TabIndex = 20;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 109);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 13);
            this.label7.TabIndex = 19;
            this.label7.Text = "Baudrate:";
            // 
            // comboSerialDeviceType
            // 
            this.comboSerialDeviceType.FormattingEnabled = true;
            this.comboSerialDeviceType.Location = new System.Drawing.Point(81, 80);
            this.comboSerialDeviceType.Name = "comboSerialDeviceType";
            this.comboSerialDeviceType.Size = new System.Drawing.Size(255, 21);
            this.comboSerialDeviceType.TabIndex = 17;
            this.comboSerialDeviceType.SelectedIndexChanged += new System.EventHandler(this.comboSerialDeviceType_SelectedIndexChanged);
            // 
            // labelSerialport
            // 
            this.labelSerialport.AutoSize = true;
            this.labelSerialport.Location = new System.Drawing.Point(8, 57);
            this.labelSerialport.Name = "labelSerialport";
            this.labelSerialport.Size = new System.Drawing.Size(29, 13);
            this.labelSerialport.TabIndex = 3;
            this.labelSerialport.Text = "Port:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 83);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 13);
            this.label4.TabIndex = 16;
            this.label4.Text = "Device Type";
            // 
            // groupAdvanced
            // 
            this.groupAdvanced.Controls.Add(this.groupCsvExport);
            this.groupAdvanced.Controls.Add(this.txtLogFolder);
            this.groupAdvanced.Controls.Add(this.groupBox6);
            this.groupAdvanced.Controls.Add(this.btnBrowsLogFolder);
            this.groupAdvanced.Controls.Add(this.label2);
            this.groupAdvanced.Controls.Add(this.label64);
            this.groupAdvanced.Controls.Add(this.numRestartLoggingAfter);
            this.groupAdvanced.Controls.Add(this.chkRestartLogging);
            this.groupAdvanced.Controls.Add(this.numAnalyzerNumMessages);
            this.groupAdvanced.Controls.Add(this.label62);
            this.groupAdvanced.Controls.Add(this.chkWriteLog);
            this.groupAdvanced.Controls.Add(this.chkJ2534ServerCreateDebugLog);
            this.groupAdvanced.Controls.Add(this.btnAllSettings);
            this.groupAdvanced.Controls.Add(this.comboStartLoggingKey);
            this.groupAdvanced.Controls.Add(this.label58);
            this.groupAdvanced.Controls.Add(this.groupBox10);
            this.groupAdvanced.Controls.Add(this.chkTestPidCompatibility);
            this.groupAdvanced.Controls.Add(this.btnStartIdleTraffic);
            this.groupAdvanced.Controls.Add(this.numIdleTrafficInterval);
            this.groupAdvanced.Controls.Add(this.label21);
            this.groupAdvanced.Controls.Add(this.btnTimeouts);
            this.groupAdvanced.Controls.Add(this.chkAutoDisconnect);
            this.groupAdvanced.Controls.Add(this.chkJ2534ServerVisible);
            this.groupAdvanced.Controls.Add(this.chkStartJ2534Process);
            this.groupAdvanced.Controls.Add(this.chkVPWFilters);
            this.groupAdvanced.Controls.Add(this.chkReverseSlotNumbers);
            this.groupAdvanced.Controls.Add(this.labelResponseMode);
            this.groupAdvanced.Controls.Add(this.comboResponseMode);
            this.groupAdvanced.Location = new System.Drawing.Point(375, 4);
            this.groupAdvanced.Name = "groupAdvanced";
            this.groupAdvanced.Size = new System.Drawing.Size(690, 473);
            this.groupAdvanced.TabIndex = 34;
            this.groupAdvanced.TabStop = false;
            this.groupAdvanced.Text = "Advanced settings";
            this.groupAdvanced.Enter += new System.EventHandler(this.groupAdvanced_Enter);
            // 
            // groupCsvExport
            // 
            this.groupCsvExport.Controls.Add(this.txtDecimalSeparator);
            this.groupCsvExport.Controls.Add(this.label37);
            this.groupCsvExport.Controls.Add(this.btnDateTimeHelp);
            this.groupCsvExport.Controls.Add(this.txtTstampFormat);
            this.groupCsvExport.Controls.Add(this.label36);
            this.groupCsvExport.Controls.Add(this.txtLogSeparator);
            this.groupCsvExport.Controls.Add(this.labelSeparator);
            this.groupCsvExport.Location = new System.Drawing.Point(9, 379);
            this.groupCsvExport.Name = "groupCsvExport";
            this.groupCsvExport.Size = new System.Drawing.Size(313, 82);
            this.groupCsvExport.TabIndex = 15;
            this.groupCsvExport.TabStop = false;
            this.groupCsvExport.Text = "CSV export";
            // 
            // txtDecimalSeparator
            // 
            this.txtDecimalSeparator.Location = new System.Drawing.Point(57, 19);
            this.txtDecimalSeparator.Name = "txtDecimalSeparator";
            this.txtDecimalSeparator.Size = new System.Drawing.Size(30, 20);
            this.txtDecimalSeparator.TabIndex = 31;
            this.txtDecimalSeparator.Text = ".";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(6, 22);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(48, 13);
            this.label37.TabIndex = 18;
            this.label37.Text = "Decimal:";
            // 
            // btnDateTimeHelp
            // 
            this.btnDateTimeHelp.Location = new System.Drawing.Point(201, 52);
            this.btnDateTimeHelp.Name = "btnDateTimeHelp";
            this.btnDateTimeHelp.Size = new System.Drawing.Size(30, 21);
            this.btnDateTimeHelp.TabIndex = 17;
            this.btnDateTimeHelp.Text = "?";
            this.btnDateTimeHelp.UseVisualStyleBackColor = true;
            this.btnDateTimeHelp.Click += new System.EventHandler(this.btnDateTimeHelp_Click);
            // 
            // txtTstampFormat
            // 
            this.txtTstampFormat.Location = new System.Drawing.Point(103, 54);
            this.txtTstampFormat.Name = "txtTstampFormat";
            this.txtTstampFormat.Size = new System.Drawing.Size(90, 20);
            this.txtTstampFormat.TabIndex = 16;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(4, 58);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(93, 13);
            this.label36.TabIndex = 15;
            this.label36.Text = "Timestamp format:";
            // 
            // txtLogSeparator
            // 
            this.txtLogSeparator.Location = new System.Drawing.Point(144, 19);
            this.txtLogSeparator.Name = "txtLogSeparator";
            this.txtLogSeparator.Size = new System.Drawing.Size(30, 20);
            this.txtLogSeparator.TabIndex = 14;
            this.txtLogSeparator.Text = ",";
            this.txtLogSeparator.TextChanged += new System.EventHandler(this.txtLogSeparator_TextChanged);
            // 
            // labelSeparator
            // 
            this.labelSeparator.AutoSize = true;
            this.labelSeparator.Location = new System.Drawing.Point(93, 22);
            this.labelSeparator.Name = "labelSeparator";
            this.labelSeparator.Size = new System.Drawing.Size(45, 13);
            this.labelSeparator.TabIndex = 13;
            this.labelSeparator.Text = "Column:";
            // 
            // txtLogFolder
            // 
            this.txtLogFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLogFolder.Location = new System.Drawing.Point(9, 154);
            this.txtLogFolder.Name = "txtLogFolder";
            this.txtLogFolder.Size = new System.Drawing.Size(313, 20);
            this.txtLogFolder.TabIndex = 10;
            this.txtLogFolder.TextChanged += new System.EventHandler(this.txtLogFolder_TextChanged);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.btnWbInitCmds);
            this.groupBox6.Controls.Add(this.btnWBApply);
            this.groupBox6.Controls.Add(this.btnWbMoreSettings);
            this.groupBox6.Controls.Add(this.txtWBCanId);
            this.groupBox6.Controls.Add(this.label59);
            this.groupBox6.Controls.Add(this.comboWBport);
            this.groupBox6.Controls.Add(this.comboWBType);
            this.groupBox6.Controls.Add(this.label45);
            this.groupBox6.Controls.Add(this.label44);
            this.groupBox6.Location = new System.Drawing.Point(340, 11);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(335, 126);
            this.groupBox6.TabIndex = 37;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Serial WB";
            // 
            // btnWbInitCmds
            // 
            this.btnWbInitCmds.Location = new System.Drawing.Point(20, 98);
            this.btnWbInitCmds.Name = "btnWbInitCmds";
            this.btnWbInitCmds.Size = new System.Drawing.Size(81, 21);
            this.btnWbInitCmds.TabIndex = 9;
            this.btnWbInitCmds.Text = "Init cmds";
            this.btnWbInitCmds.UseVisualStyleBackColor = true;
            this.btnWbInitCmds.Click += new System.EventHandler(this.btnWbInitCmds_Click);
            // 
            // btnWBApply
            // 
            this.btnWBApply.Location = new System.Drawing.Point(251, 98);
            this.btnWBApply.Name = "btnWBApply";
            this.btnWBApply.Size = new System.Drawing.Size(81, 21);
            this.btnWBApply.TabIndex = 8;
            this.btnWBApply.Text = "Apply";
            this.btnWBApply.UseVisualStyleBackColor = true;
            this.btnWBApply.Click += new System.EventHandler(this.btnWBApply_Click);
            // 
            // btnWbMoreSettings
            // 
            this.btnWbMoreSettings.Location = new System.Drawing.Point(164, 97);
            this.btnWbMoreSettings.Name = "btnWbMoreSettings";
            this.btnWbMoreSettings.Size = new System.Drawing.Size(81, 21);
            this.btnWbMoreSettings.TabIndex = 7;
            this.btnWbMoreSettings.Text = "More settings";
            this.btnWbMoreSettings.UseVisualStyleBackColor = true;
            this.btnWbMoreSettings.Click += new System.EventHandler(this.btnWbMoreSettings_Click);
            // 
            // txtWBCanId
            // 
            this.txtWBCanId.Enabled = false;
            this.txtWBCanId.Location = new System.Drawing.Point(84, 68);
            this.txtWBCanId.Name = "txtWBCanId";
            this.txtWBCanId.Size = new System.Drawing.Size(66, 20);
            this.txtWBCanId.TabIndex = 6;
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.Location = new System.Drawing.Point(16, 71);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(43, 13);
            this.label59.TabIndex = 5;
            this.label59.Text = "CAN id:";
            // 
            // comboWBport
            // 
            this.comboWBport.FormattingEnabled = true;
            this.comboWBport.Location = new System.Drawing.Point(85, 41);
            this.comboWBport.Name = "comboWBport";
            this.comboWBport.Size = new System.Drawing.Size(244, 21);
            this.comboWBport.TabIndex = 4;
            // 
            // comboWBType
            // 
            this.comboWBType.FormattingEnabled = true;
            this.comboWBType.Location = new System.Drawing.Point(85, 17);
            this.comboWBType.Name = "comboWBType";
            this.comboWBType.Size = new System.Drawing.Size(244, 21);
            this.comboWBType.TabIndex = 3;
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Location = new System.Drawing.Point(16, 44);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(29, 13);
            this.label45.TabIndex = 1;
            this.label45.Text = "Port:";
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Location = new System.Drawing.Point(16, 20);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(34, 13);
            this.label44.TabIndex = 0;
            this.label44.Text = "Type:";
            // 
            // btnBrowsLogFolder
            // 
            this.btnBrowsLogFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowsLogFolder.Location = new System.Drawing.Point(289, 128);
            this.btnBrowsLogFolder.Name = "btnBrowsLogFolder";
            this.btnBrowsLogFolder.Size = new System.Drawing.Size(33, 23);
            this.btnBrowsLogFolder.TabIndex = 12;
            this.btnBrowsLogFolder.Text = "...";
            this.btnBrowsLogFolder.UseVisualStyleBackColor = true;
            this.btnBrowsLogFolder.Click += new System.EventHandler(this.btnBrowsLogFolder_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Logfolder:";
            // 
            // label64
            // 
            this.label64.AutoSize = true;
            this.label64.Location = new System.Drawing.Point(187, 96);
            this.label64.Name = "label64";
            this.label64.Size = new System.Drawing.Size(133, 13);
            this.label64.TabIndex = 53;
            this.label64.Text = "seconds, if connection lost";
            // 
            // numRestartLoggingAfter
            // 
            this.numRestartLoggingAfter.Location = new System.Drawing.Point(132, 94);
            this.numRestartLoggingAfter.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numRestartLoggingAfter.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRestartLoggingAfter.Name = "numRestartLoggingAfter";
            this.numRestartLoggingAfter.Size = new System.Drawing.Size(49, 20);
            this.numRestartLoggingAfter.TabIndex = 52;
            this.numRestartLoggingAfter.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // chkRestartLogging
            // 
            this.chkRestartLogging.AutoSize = true;
            this.chkRestartLogging.Location = new System.Drawing.Point(9, 95);
            this.chkRestartLogging.Name = "chkRestartLogging";
            this.chkRestartLogging.Size = new System.Drawing.Size(121, 17);
            this.chkRestartLogging.TabIndex = 51;
            this.chkRestartLogging.Text = "Restart logging after";
            this.chkRestartLogging.UseVisualStyleBackColor = true;
            // 
            // numAnalyzerNumMessages
            // 
            this.numAnalyzerNumMessages.Location = new System.Drawing.Point(262, 268);
            this.numAnalyzerNumMessages.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numAnalyzerNumMessages.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numAnalyzerNumMessages.Name = "numAnalyzerNumMessages";
            this.numAnalyzerNumMessages.Size = new System.Drawing.Size(60, 20);
            this.numAnalyzerNumMessages.TabIndex = 12;
            this.numAnalyzerNumMessages.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numAnalyzerNumMessages.ValueChanged += new System.EventHandler(this.numAnalyzerNumMessages_ValueChanged);
            // 
            // label62
            // 
            this.label62.AutoSize = true;
            this.label62.Location = new System.Drawing.Point(6, 273);
            this.label62.Name = "label62";
            this.label62.Size = new System.Drawing.Size(165, 13);
            this.label62.TabIndex = 11;
            this.label62.Text = "Analyzer/idle: Messages/request:";
            // 
            // chkWriteLog
            // 
            this.chkWriteLog.AutoSize = true;
            this.chkWriteLog.Checked = true;
            this.chkWriteLog.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkWriteLog.Location = new System.Drawing.Point(9, 118);
            this.chkWriteLog.Name = "chkWriteLog";
            this.chkWriteLog.Size = new System.Drawing.Size(68, 17);
            this.chkWriteLog.TabIndex = 9;
            this.chkWriteLog.Text = "Write log";
            this.chkWriteLog.UseVisualStyleBackColor = true;
            // 
            // chkJ2534ServerCreateDebugLog
            // 
            this.chkJ2534ServerCreateDebugLog.AutoSize = true;
            this.chkJ2534ServerCreateDebugLog.Location = new System.Drawing.Point(221, 54);
            this.chkJ2534ServerCreateDebugLog.Name = "chkJ2534ServerCreateDebugLog";
            this.chkJ2534ServerCreateDebugLog.Size = new System.Drawing.Size(101, 17);
            this.chkJ2534ServerCreateDebugLog.TabIndex = 50;
            this.chkJ2534ServerCreateDebugLog.Text = "Write debug log";
            this.chkJ2534ServerCreateDebugLog.UseVisualStyleBackColor = true;
            this.chkJ2534ServerCreateDebugLog.CheckedChanged += new System.EventHandler(this.chkJ2534ServerCreateDebugLog_CheckedChanged);
            // 
            // btnAllSettings
            // 
            this.btnAllSettings.Location = new System.Drawing.Point(247, 294);
            this.btnAllSettings.Name = "btnAllSettings";
            this.btnAllSettings.Size = new System.Drawing.Size(75, 23);
            this.btnAllSettings.TabIndex = 49;
            this.btnAllSettings.Text = "All settings";
            this.btnAllSettings.UseVisualStyleBackColor = true;
            this.btnAllSettings.Click += new System.EventHandler(this.btnAllSettings_Click);
            // 
            // comboStartLoggingKey
            // 
            this.comboStartLoggingKey.FormattingEnabled = true;
            this.comboStartLoggingKey.Location = new System.Drawing.Point(155, 179);
            this.comboStartLoggingKey.Name = "comboStartLoggingKey";
            this.comboStartLoggingKey.Size = new System.Drawing.Size(167, 21);
            this.comboStartLoggingKey.TabIndex = 48;
            this.comboStartLoggingKey.SelectedIndexChanged += new System.EventHandler(this.comboStartLoggingKey_SelectedIndexChanged);
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.Location = new System.Drawing.Point(6, 182);
            this.label58.Name = "label58";
            this.label58.Size = new System.Drawing.Size(136, 13);
            this.label58.TabIndex = 47;
            this.label58.Text = "Start/stop logging with key:";
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.numRetryDelay);
            this.groupBox10.Controls.Add(this.numRetryTimes);
            this.groupBox10.Controls.Add(this.label35);
            this.groupBox10.Controls.Add(this.label34);
            this.groupBox10.Location = new System.Drawing.Point(9, 323);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(313, 50);
            this.groupBox10.TabIndex = 35;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "Write retry";
            // 
            // numRetryDelay
            // 
            this.numRetryDelay.Location = new System.Drawing.Point(234, 17);
            this.numRetryDelay.Name = "numRetryDelay";
            this.numRetryDelay.Size = new System.Drawing.Size(74, 20);
            this.numRetryDelay.TabIndex = 3;
            this.numRetryDelay.ValueChanged += new System.EventHandler(this.numRetryDelay_ValueChanged);
            // 
            // numRetryTimes
            // 
            this.numRetryTimes.Location = new System.Drawing.Point(78, 17);
            this.numRetryTimes.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numRetryTimes.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRetryTimes.Name = "numRetryTimes";
            this.numRetryTimes.Size = new System.Drawing.Size(46, 20);
            this.numRetryTimes.TabIndex = 2;
            this.numRetryTimes.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRetryTimes.ValueChanged += new System.EventHandler(this.numRetryTimes_ValueChanged);
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(143, 19);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(85, 13);
            this.label35.TabIndex = 1;
            this.label35.Text = "Retry delay (ms):";
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(10, 19);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(62, 13);
            this.label34.TabIndex = 0;
            this.label34.Text = "Retry times:";
            // 
            // chkTestPidCompatibility
            // 
            this.chkTestPidCompatibility.AutoSize = true;
            this.chkTestPidCompatibility.Location = new System.Drawing.Point(9, 57);
            this.chkTestPidCompatibility.Name = "chkTestPidCompatibility";
            this.chkTestPidCompatibility.Size = new System.Drawing.Size(124, 17);
            this.chkTestPidCompatibility.TabIndex = 46;
            this.chkTestPidCompatibility.Text = "Test pid compatibility";
            this.chkTestPidCompatibility.UseVisualStyleBackColor = true;
            // 
            // btnStartIdleTraffic
            // 
            this.btnStartIdleTraffic.Location = new System.Drawing.Point(221, 236);
            this.btnStartIdleTraffic.Name = "btnStartIdleTraffic";
            this.btnStartIdleTraffic.Size = new System.Drawing.Size(101, 26);
            this.btnStartIdleTraffic.TabIndex = 45;
            this.btnStartIdleTraffic.Text = "Start idle traffic";
            this.btnStartIdleTraffic.UseVisualStyleBackColor = true;
            this.btnStartIdleTraffic.Click += new System.EventHandler(this.btnStartIdleTraffic_Click);
            // 
            // numIdleTrafficInterval
            // 
            this.numIdleTrafficInterval.Location = new System.Drawing.Point(155, 238);
            this.numIdleTrafficInterval.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numIdleTrafficInterval.Name = "numIdleTrafficInterval";
            this.numIdleTrafficInterval.Size = new System.Drawing.Size(60, 20);
            this.numIdleTrafficInterval.TabIndex = 44;
            this.numIdleTrafficInterval.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(6, 240);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(115, 13);
            this.label21.TabIndex = 43;
            this.label21.Text = "Idle traffic interval (ms):";
            // 
            // btnTimeouts
            // 
            this.btnTimeouts.Location = new System.Drawing.Point(155, 294);
            this.btnTimeouts.Name = "btnTimeouts";
            this.btnTimeouts.Size = new System.Drawing.Size(75, 23);
            this.btnTimeouts.TabIndex = 40;
            this.btnTimeouts.Text = "Timeouts";
            this.btnTimeouts.UseVisualStyleBackColor = true;
            this.btnTimeouts.Click += new System.EventHandler(this.btnTimeouts_Click);
            // 
            // chkAutoDisconnect
            // 
            this.chkAutoDisconnect.AutoSize = true;
            this.chkAutoDisconnect.Location = new System.Drawing.Point(9, 77);
            this.chkAutoDisconnect.Name = "chkAutoDisconnect";
            this.chkAutoDisconnect.Size = new System.Drawing.Size(213, 17);
            this.chkAutoDisconnect.TabIndex = 39;
            this.chkAutoDisconnect.Text = "Auto disconnect if device disconnected";
            this.chkAutoDisconnect.UseVisualStyleBackColor = true;
            // 
            // chkJ2534ServerVisible
            // 
            this.chkJ2534ServerVisible.AutoSize = true;
            this.chkJ2534ServerVisible.Checked = true;
            this.chkJ2534ServerVisible.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkJ2534ServerVisible.Location = new System.Drawing.Point(221, 37);
            this.chkJ2534ServerVisible.Name = "chkJ2534ServerVisible";
            this.chkJ2534ServerVisible.Size = new System.Drawing.Size(56, 17);
            this.chkJ2534ServerVisible.TabIndex = 38;
            this.chkJ2534ServerVisible.Text = "Visible";
            this.chkJ2534ServerVisible.UseVisualStyleBackColor = true;
            this.chkJ2534ServerVisible.CheckedChanged += new System.EventHandler(this.chkJ2534ServerVisible_CheckedChanged);
            // 
            // chkStartJ2534Process
            // 
            this.chkStartJ2534Process.AutoSize = true;
            this.chkStartJ2534Process.Checked = true;
            this.chkStartJ2534Process.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkStartJ2534Process.Location = new System.Drawing.Point(187, 19);
            this.chkStartJ2534Process.Name = "chkStartJ2534Process";
            this.chkStartJ2534Process.Size = new System.Drawing.Size(117, 17);
            this.chkStartJ2534Process.TabIndex = 37;
            this.chkStartJ2534Process.Text = "Start j2534 process";
            this.chkStartJ2534Process.UseVisualStyleBackColor = true;
            this.chkStartJ2534Process.CheckedChanged += new System.EventHandler(this.chkForkJ2534_CheckedChanged);
            // 
            // chkVPWFilters
            // 
            this.chkVPWFilters.AutoSize = true;
            this.chkVPWFilters.Location = new System.Drawing.Point(9, 39);
            this.chkVPWFilters.Name = "chkVPWFilters";
            this.chkVPWFilters.Size = new System.Drawing.Size(103, 17);
            this.chkVPWFilters.TabIndex = 35;
            this.chkVPWFilters.Text = "Use VPW Filters";
            this.chkVPWFilters.UseVisualStyleBackColor = true;
            this.chkVPWFilters.CheckedChanged += new System.EventHandler(this.chkBusFilters_CheckedChanged);
            // 
            // chkReverseSlotNumbers
            // 
            this.chkReverseSlotNumbers.AutoSize = true;
            this.chkReverseSlotNumbers.Checked = true;
            this.chkReverseSlotNumbers.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkReverseSlotNumbers.Location = new System.Drawing.Point(9, 19);
            this.chkReverseSlotNumbers.Name = "chkReverseSlotNumbers";
            this.chkReverseSlotNumbers.Size = new System.Drawing.Size(149, 17);
            this.chkReverseSlotNumbers.TabIndex = 27;
            this.chkReverseSlotNumbers.Text = "Slot numbers start from FE";
            this.chkReverseSlotNumbers.UseVisualStyleBackColor = true;
            // 
            // labelResponseMode
            // 
            this.labelResponseMode.AutoSize = true;
            this.labelResponseMode.Location = new System.Drawing.Point(6, 209);
            this.labelResponseMode.Name = "labelResponseMode";
            this.labelResponseMode.Size = new System.Drawing.Size(88, 13);
            this.labelResponseMode.TabIndex = 24;
            this.labelResponseMode.Text = "Response Mode:";
            // 
            // comboResponseMode
            // 
            this.comboResponseMode.FormattingEnabled = true;
            this.comboResponseMode.Location = new System.Drawing.Point(155, 206);
            this.comboResponseMode.Name = "comboResponseMode";
            this.comboResponseMode.Size = new System.Drawing.Size(167, 21);
            this.comboResponseMode.TabIndex = 23;
            this.comboResponseMode.SelectedIndexChanged += new System.EventHandler(this.comboResponseMode_SelectedIndexChanged);
            // 
            // tabProfile
            // 
            this.tabProfile.Controls.Add(this.splitContainer1);
            this.tabProfile.ImageKey = "tab_profile_32.png";
            this.tabProfile.Location = new System.Drawing.Point(4, 22);
            this.tabProfile.Name = "tabProfile";
            this.tabProfile.Size = new System.Drawing.Size(1074, 471);
            this.tabProfile.TabIndex = 2;
            this.tabProfile.Text = "Profile";
            this.tabProfile.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.btnAldlImport);
            this.splitContainer1.Panel1.Controls.Add(this.btnProfileRefresh);
            this.splitContainer1.Panel1.Controls.Add(this.groupDetectSupportedPids);
            this.splitContainer1.Panel1.Controls.Add(this.btnPidProfileImportDbc);
            this.splitContainer1.Panel1.Controls.Add(this.chkContinuousPidTest);
            this.splitContainer1.Panel1.Controls.Add(this.btnTestMasterlistPids);
            this.splitContainer1.Panel1.Controls.Add(this.btnTestEnabledPids);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox2);
            this.splitContainer1.Panel1.Controls.Add(this.dataGridProfile);
            this.splitContainer1.Panel1.Controls.Add(this.btnQueryPid);
            this.splitContainer1.Panel1.Controls.Add(this.label55);
            this.splitContainer1.Panel1.Controls.Add(this.txtParamSearch);
            this.splitContainer1.Panel1.Controls.Add(this.chkFilterParamsByOS);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dataGridSelectedPids);
            this.splitContainer1.Panel2.Controls.Add(this.label46);
            this.splitContainer1.Size = new System.Drawing.Size(1074, 471);
            this.splitContainer1.SplitterDistance = 688;
            this.splitContainer1.TabIndex = 41;
            // 
            // btnProfileRefresh
            // 
            this.btnProfileRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProfileRefresh.Location = new System.Drawing.Point(535, 26);
            this.btnProfileRefresh.Name = "btnProfileRefresh";
            this.btnProfileRefresh.Size = new System.Drawing.Size(141, 23);
            this.btnProfileRefresh.TabIndex = 47;
            this.btnProfileRefresh.Text = "Refresh pids";
            this.btnProfileRefresh.UseVisualStyleBackColor = true;
            this.btnProfileRefresh.Click += new System.EventHandler(this.btnProfileRefresh_Click);
            // 
            // groupDetectSupportedPids
            // 
            this.groupDetectSupportedPids.Controls.Add(this.btnFilterByBin);
            this.groupDetectSupportedPids.Controls.Add(this.label63);
            this.groupDetectSupportedPids.Controls.Add(this.btnTestPids);
            this.groupDetectSupportedPids.Controls.Add(this.comboFilterByOS);
            this.groupDetectSupportedPids.Location = new System.Drawing.Point(165, 7);
            this.groupDetectSupportedPids.Name = "groupDetectSupportedPids";
            this.groupDetectSupportedPids.Size = new System.Drawing.Size(292, 51);
            this.groupDetectSupportedPids.TabIndex = 46;
            this.groupDetectSupportedPids.TabStop = false;
            this.groupDetectSupportedPids.Text = "Detect compatible pids";
            // 
            // btnFilterByBin
            // 
            this.btnFilterByBin.Location = new System.Drawing.Point(6, 19);
            this.btnFilterByBin.Name = "btnFilterByBin";
            this.btnFilterByBin.Size = new System.Drawing.Size(65, 26);
            this.btnFilterByBin.TabIndex = 40;
            this.btnFilterByBin.Text = "By BIN";
            this.btnFilterByBin.UseVisualStyleBackColor = true;
            this.btnFilterByBin.Click += new System.EventHandler(this.btnFilterByBin_Click);
            // 
            // label63
            // 
            this.label63.AutoSize = true;
            this.label63.Location = new System.Drawing.Point(148, 27);
            this.label63.Name = "label63";
            this.label63.Size = new System.Drawing.Size(40, 13);
            this.label63.TabIndex = 45;
            this.label63.Text = "By OS:";
            // 
            // btnTestPids
            // 
            this.btnTestPids.Location = new System.Drawing.Point(77, 19);
            this.btnTestPids.Name = "btnTestPids";
            this.btnTestPids.Size = new System.Drawing.Size(65, 26);
            this.btnTestPids.TabIndex = 5;
            this.btnTestPids.Text = "By query";
            this.btnTestPids.UseVisualStyleBackColor = true;
            this.btnTestPids.Click += new System.EventHandler(this.btnTestPids_Click);
            // 
            // comboFilterByOS
            // 
            this.comboFilterByOS.FormattingEnabled = true;
            this.comboFilterByOS.Location = new System.Drawing.Point(194, 24);
            this.comboFilterByOS.Name = "comboFilterByOS";
            this.comboFilterByOS.Size = new System.Drawing.Size(92, 21);
            this.comboFilterByOS.TabIndex = 4;
            // 
            // btnPidProfileImportDbc
            // 
            this.btnPidProfileImportDbc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPidProfileImportDbc.Location = new System.Drawing.Point(535, 393);
            this.btnPidProfileImportDbc.Name = "btnPidProfileImportDbc";
            this.btnPidProfileImportDbc.Size = new System.Drawing.Size(142, 23);
            this.btnPidProfileImportDbc.TabIndex = 44;
            this.btnPidProfileImportDbc.Text = "Import DBC ->";
            this.btnPidProfileImportDbc.UseVisualStyleBackColor = true;
            this.btnPidProfileImportDbc.Click += new System.EventHandler(this.btnPidProfileImportBdc_Click);
            // 
            // chkContinuousPidTest
            // 
            this.chkContinuousPidTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkContinuousPidTest.AutoSize = true;
            this.chkContinuousPidTest.Location = new System.Drawing.Point(535, 370);
            this.chkContinuousPidTest.Name = "chkContinuousPidTest";
            this.chkContinuousPidTest.Size = new System.Drawing.Size(113, 17);
            this.chkContinuousPidTest.TabIndex = 43;
            this.chkContinuousPidTest.Text = "Continuous testing";
            this.chkContinuousPidTest.UseVisualStyleBackColor = true;
            this.chkContinuousPidTest.CheckedChanged += new System.EventHandler(this.chkProfileTestPidsTimer_CheckedChanged);
            // 
            // btnTestMasterlistPids
            // 
            this.btnTestMasterlistPids.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTestMasterlistPids.Location = new System.Drawing.Point(535, 283);
            this.btnTestMasterlistPids.Name = "btnTestMasterlistPids";
            this.btnTestMasterlistPids.Size = new System.Drawing.Size(142, 23);
            this.btnTestMasterlistPids.TabIndex = 42;
            this.btnTestMasterlistPids.Text = "<- Test selected";
            this.btnTestMasterlistPids.UseVisualStyleBackColor = true;
            this.btnTestMasterlistPids.Click += new System.EventHandler(this.btnPidEditorTestMasterlistPids_Click);
            // 
            // btnTestEnabledPids
            // 
            this.btnTestEnabledPids.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTestEnabledPids.Location = new System.Drawing.Point(535, 341);
            this.btnTestEnabledPids.Name = "btnTestEnabledPids";
            this.btnTestEnabledPids.Size = new System.Drawing.Size(142, 23);
            this.btnTestEnabledPids.TabIndex = 41;
            this.btnTestEnabledPids.Text = "Test all enabled ->";
            this.btnTestEnabledPids.UseVisualStyleBackColor = true;
            this.btnTestEnabledPids.Click += new System.EventHandler(this.btnTestEnabledPids_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.btnProfileLoad);
            this.groupBox2.Controls.Add(this.comboProfileFilename);
            this.groupBox2.Controls.Add(this.label57);
            this.groupBox2.Controls.Add(this.label56);
            this.groupBox2.Controls.Add(this.comboProfileCategory);
            this.groupBox2.Controls.Add(this.btnSaveProfile);
            this.groupBox2.Controls.Add(this.label41);
            this.groupBox2.Controls.Add(this.comboProfilePlatform);
            this.groupBox2.Location = new System.Drawing.Point(531, 64);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(153, 213);
            this.groupBox2.TabIndex = 41;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Profile file";
            // 
            // btnProfileLoad
            // 
            this.btnProfileLoad.Location = new System.Drawing.Point(4, 155);
            this.btnProfileLoad.Name = "btnProfileLoad";
            this.btnProfileLoad.Size = new System.Drawing.Size(142, 23);
            this.btnProfileLoad.TabIndex = 8;
            this.btnProfileLoad.Text = "Load";
            this.btnProfileLoad.UseVisualStyleBackColor = true;
            this.btnProfileLoad.Click += new System.EventHandler(this.btnProfileLoad_Click);
            // 
            // comboProfileFilename
            // 
            this.comboProfileFilename.FormattingEnabled = true;
            this.comboProfileFilename.Location = new System.Drawing.Point(4, 128);
            this.comboProfileFilename.Name = "comboProfileFilename";
            this.comboProfileFilename.Size = new System.Drawing.Size(142, 21);
            this.comboProfileFilename.TabIndex = 7;
            this.comboProfileFilename.SelectedIndexChanged += new System.EventHandler(this.comboProfileFilename_SelectedIndexChanged);
            // 
            // label57
            // 
            this.label57.AutoSize = true;
            this.label57.Location = new System.Drawing.Point(6, 108);
            this.label57.Name = "label57";
            this.label57.Size = new System.Drawing.Size(52, 13);
            this.label57.TabIndex = 6;
            this.label57.Text = "Filename:";
            // 
            // label56
            // 
            this.label56.AutoSize = true;
            this.label56.Location = new System.Drawing.Point(6, 64);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(52, 13);
            this.label56.TabIndex = 5;
            this.label56.Text = "Category:";
            // 
            // comboProfileCategory
            // 
            this.comboProfileCategory.FormattingEnabled = true;
            this.comboProfileCategory.Location = new System.Drawing.Point(4, 82);
            this.comboProfileCategory.Name = "comboProfileCategory";
            this.comboProfileCategory.Size = new System.Drawing.Size(142, 21);
            this.comboProfileCategory.TabIndex = 4;
            this.comboProfileCategory.SelectedIndexChanged += new System.EventHandler(this.comboProfileCategory_SelectedIndexChanged);
            // 
            // btnSaveProfile
            // 
            this.btnSaveProfile.Location = new System.Drawing.Point(4, 184);
            this.btnSaveProfile.Name = "btnSaveProfile";
            this.btnSaveProfile.Size = new System.Drawing.Size(142, 23);
            this.btnSaveProfile.TabIndex = 2;
            this.btnSaveProfile.Text = "Save";
            this.btnSaveProfile.UseVisualStyleBackColor = true;
            this.btnSaveProfile.Click += new System.EventHandler(this.btnSaveProfile_Click);
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Location = new System.Drawing.Point(6, 24);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(48, 13);
            this.label41.TabIndex = 1;
            this.label41.Text = "Platform:";
            // 
            // comboProfilePlatform
            // 
            this.comboProfilePlatform.FormattingEnabled = true;
            this.comboProfilePlatform.Location = new System.Drawing.Point(4, 40);
            this.comboProfilePlatform.Name = "comboProfilePlatform";
            this.comboProfilePlatform.Size = new System.Drawing.Size(142, 21);
            this.comboProfilePlatform.TabIndex = 0;
            this.comboProfilePlatform.SelectedIndexChanged += new System.EventHandler(this.comboProfilePlatform_SelectedIndexChanged);
            // 
            // dataGridProfile
            // 
            this.dataGridProfile.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridProfile.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            this.dataGridProfile.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridProfile.ContextMenuStrip = this.contextMenuProfile;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridProfile.DefaultCellStyle = dataGridViewCellStyle17;
            this.dataGridProfile.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dataGridProfile.Location = new System.Drawing.Point(0, 64);
            this.dataGridProfile.Name = "dataGridProfile";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridProfile.RowHeadersDefaultCellStyle = dataGridViewCellStyle18;
            this.dataGridProfile.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridProfile.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridProfile.Size = new System.Drawing.Size(525, 407);
            this.dataGridProfile.TabIndex = 1;
            // 
            // contextMenuProfile
            // 
            this.contextMenuProfile.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addToolStripMenuItem3});
            this.contextMenuProfile.Name = "contextMenuProfile";
            this.contextMenuProfile.Size = new System.Drawing.Size(97, 26);
            // 
            // addToolStripMenuItem3
            // 
            this.addToolStripMenuItem3.Name = "addToolStripMenuItem3";
            this.addToolStripMenuItem3.Size = new System.Drawing.Size(96, 22);
            this.addToolStripMenuItem3.Text = "Add";
            this.addToolStripMenuItem3.Click += new System.EventHandler(this.addToolStripMenuItem3_Click);
            // 
            // btnQueryPid
            // 
            this.btnQueryPid.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQueryPid.Location = new System.Drawing.Point(535, 312);
            this.btnQueryPid.Name = "btnQueryPid";
            this.btnQueryPid.Size = new System.Drawing.Size(142, 23);
            this.btnQueryPid.TabIndex = 4;
            this.btnQueryPid.Text = "Test selected ->";
            this.btnQueryPid.UseVisualStyleBackColor = true;
            this.btnQueryPid.Click += new System.EventHandler(this.btnQueryPid_Click);
            // 
            // label55
            // 
            this.label55.AutoSize = true;
            this.label55.Location = new System.Drawing.Point(5, 34);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(32, 13);
            this.label55.TabIndex = 39;
            this.label55.Text = "Filter:";
            // 
            // txtParamSearch
            // 
            this.txtParamSearch.Location = new System.Drawing.Point(40, 31);
            this.txtParamSearch.Name = "txtParamSearch";
            this.txtParamSearch.Size = new System.Drawing.Size(119, 20);
            this.txtParamSearch.TabIndex = 3;
            this.txtParamSearch.TextChanged += new System.EventHandler(this.txtParamSearch_TextChanged);
            // 
            // chkFilterParamsByOS
            // 
            this.chkFilterParamsByOS.AutoSize = true;
            this.chkFilterParamsByOS.Checked = true;
            this.chkFilterParamsByOS.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFilterParamsByOS.Location = new System.Drawing.Point(8, 7);
            this.chkFilterParamsByOS.Name = "chkFilterParamsByOS";
            this.chkFilterParamsByOS.Size = new System.Drawing.Size(151, 17);
            this.chkFilterParamsByOS.TabIndex = 36;
            this.chkFilterParamsByOS.Text = "Show only compatible pids";
            this.chkFilterParamsByOS.UseVisualStyleBackColor = true;
            this.chkFilterParamsByOS.CheckedChanged += new System.EventHandler(this.chkFilterParamsByOS_CheckedChanged);
            // 
            // dataGridSelectedPids
            // 
            this.dataGridSelectedPids.AllowUserToAddRows = false;
            this.dataGridSelectedPids.AllowUserToDeleteRows = false;
            this.dataGridSelectedPids.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridSelectedPids.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridSelectedPids.ContextMenuStrip = this.contextMenuEnabledPids;
            this.dataGridSelectedPids.Location = new System.Drawing.Point(2, 31);
            this.dataGridSelectedPids.Name = "dataGridSelectedPids";
            this.dataGridSelectedPids.Size = new System.Drawing.Size(376, 437);
            this.dataGridSelectedPids.TabIndex = 40;
            // 
            // contextMenuEnabledPids
            // 
            this.contextMenuEnabledPids.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.removeToolStripMenuItem3});
            this.contextMenuEnabledPids.Name = "contextMenuEnabledPids";
            this.contextMenuEnabledPids.Size = new System.Drawing.Size(118, 26);
            // 
            // removeToolStripMenuItem3
            // 
            this.removeToolStripMenuItem3.Name = "removeToolStripMenuItem3";
            this.removeToolStripMenuItem3.Size = new System.Drawing.Size(117, 22);
            this.removeToolStripMenuItem3.Text = "Remove";
            this.removeToolStripMenuItem3.Click += new System.EventHandler(this.removeToolStripMenuItem3_Click);
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Location = new System.Drawing.Point(12, 10);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(75, 13);
            this.label46.TabIndex = 38;
            this.label46.Text = "Enabled PIDs:";
            // 
            // tabPidEditor
            // 
            this.tabPidEditor.Controls.Add(this.splitContainerProfile2);
            this.tabPidEditor.ImageKey = "tab_pideditor_32.png";
            this.tabPidEditor.Location = new System.Drawing.Point(4, 22);
            this.tabPidEditor.Name = "tabPidEditor";
            this.tabPidEditor.Size = new System.Drawing.Size(1074, 471);
            this.tabPidEditor.TabIndex = 10;
            this.tabPidEditor.Text = "PID Editor";
            this.tabPidEditor.UseVisualStyleBackColor = true;
            // 
            // splitContainerProfile2
            // 
            this.splitContainerProfile2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerProfile2.Location = new System.Drawing.Point(0, 0);
            this.splitContainerProfile2.Name = "splitContainerProfile2";
            // 
            // splitContainerProfile2.Panel1
            // 
            this.splitContainerProfile2.Panel1.Controls.Add(this.chkPidEditorProfileOnly);
            this.splitContainerProfile2.Panel1.Controls.Add(this.chkPidEditorShowCustom);
            this.splitContainerProfile2.Panel1.Controls.Add(this.chkPidEditorShowMaster);
            this.splitContainerProfile2.Panel1.Controls.Add(this.txtPidEditorFilter);
            this.splitContainerProfile2.Panel1.Controls.Add(this.label54);
            this.splitContainerProfile2.Panel1.Controls.Add(this.dataGridViewPidEditor);
            // 
            // splitContainerProfile2.Panel2
            // 
            this.splitContainerProfile2.Panel2.Controls.Add(this.btnPidEditorImportDBC);
            this.splitContainerProfile2.Panel2.Controls.Add(this.comboPidEditorDatatype);
            this.splitContainerProfile2.Panel2.Controls.Add(this.label61);
            this.splitContainerProfile2.Panel2.Controls.Add(this.chkPideditorCustom);
            this.splitContainerProfile2.Panel2.Controls.Add(this.btnDuplicatePid);
            this.splitContainerProfile2.Panel2.Controls.Add(this.btnAddNewPid);
            this.splitContainerProfile2.Panel2.Controls.Add(this.comboPidEditorType);
            this.splitContainerProfile2.Panel2.Controls.Add(this.label60);
            this.splitContainerProfile2.Panel2.Controls.Add(this.txtPidId);
            this.splitContainerProfile2.Panel2.Controls.Add(this.txtPidname);
            this.splitContainerProfile2.Panel2.Controls.Add(this.labelPidEditorId);
            this.splitContainerProfile2.Panel2.Controls.Add(this.label40);
            this.splitContainerProfile2.Panel2.Controls.Add(this.groupConversion);
            this.splitContainerProfile2.Panel2.Controls.Add(this.dataGridViewPidEditorConversions);
            this.splitContainerProfile2.Panel2.Controls.Add(this.label47);
            this.splitContainerProfile2.Panel2.Controls.Add(this.labelProfilePids);
            this.splitContainerProfile2.Panel2.Controls.Add(this.dataGridViewPidEditorPids);
            this.splitContainerProfile2.Size = new System.Drawing.Size(1074, 471);
            this.splitContainerProfile2.SplitterDistance = 551;
            this.splitContainerProfile2.TabIndex = 1;
            // 
            // chkPidEditorProfileOnly
            // 
            this.chkPidEditorProfileOnly.AutoSize = true;
            this.chkPidEditorProfileOnly.Location = new System.Drawing.Point(345, 8);
            this.chkPidEditorProfileOnly.Name = "chkPidEditorProfileOnly";
            this.chkPidEditorProfileOnly.Size = new System.Drawing.Size(114, 17);
            this.chkPidEditorProfileOnly.TabIndex = 14;
            this.chkPidEditorProfileOnly.Text = "Only profile\'s PIDs ";
            this.chkPidEditorProfileOnly.UseVisualStyleBackColor = true;
            this.chkPidEditorProfileOnly.CheckedChanged += new System.EventHandler(this.chkPidEditorProfileOnly_CheckedChanged);
            // 
            // chkPidEditorShowCustom
            // 
            this.chkPidEditorShowCustom.AutoSize = true;
            this.chkPidEditorShowCustom.Checked = true;
            this.chkPidEditorShowCustom.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPidEditorShowCustom.Location = new System.Drawing.Point(252, 7);
            this.chkPidEditorShowCustom.Name = "chkPidEditorShowCustom";
            this.chkPidEditorShowCustom.Size = new System.Drawing.Size(87, 17);
            this.chkPidEditorShowCustom.TabIndex = 13;
            this.chkPidEditorShowCustom.Text = "Custom PIDs";
            this.chkPidEditorShowCustom.UseVisualStyleBackColor = true;
            this.chkPidEditorShowCustom.CheckedChanged += new System.EventHandler(this.chkPidEditorShowCustom_CheckedChanged);
            // 
            // chkPidEditorShowMaster
            // 
            this.chkPidEditorShowMaster.AutoSize = true;
            this.chkPidEditorShowMaster.Checked = true;
            this.chkPidEditorShowMaster.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPidEditorShowMaster.Location = new System.Drawing.Point(150, 8);
            this.chkPidEditorShowMaster.Name = "chkPidEditorShowMaster";
            this.chkPidEditorShowMaster.Size = new System.Drawing.Size(96, 17);
            this.chkPidEditorShowMaster.TabIndex = 12;
            this.chkPidEditorShowMaster.Text = "Masterlist PIDs";
            this.chkPidEditorShowMaster.UseVisualStyleBackColor = true;
            this.chkPidEditorShowMaster.CheckedChanged += new System.EventHandler(this.chkPidEditorShowMaster_CheckedChanged);
            // 
            // txtPidEditorFilter
            // 
            this.txtPidEditorFilter.Location = new System.Drawing.Point(44, 6);
            this.txtPidEditorFilter.Name = "txtPidEditorFilter";
            this.txtPidEditorFilter.Size = new System.Drawing.Size(100, 20);
            this.txtPidEditorFilter.TabIndex = 11;
            this.txtPidEditorFilter.TextChanged += new System.EventHandler(this.txtPidEditorFilter_TextChanged);
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.Location = new System.Drawing.Point(6, 8);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(32, 13);
            this.label54.TabIndex = 10;
            this.label54.Text = "Filter:";
            // 
            // dataGridViewPidEditor
            // 
            this.dataGridViewPidEditor.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewPidEditor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPidEditor.ContextMenuStrip = this.contextMenuPidEditor;
            this.dataGridViewPidEditor.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dataGridViewPidEditor.Location = new System.Drawing.Point(0, 32);
            this.dataGridViewPidEditor.Name = "dataGridViewPidEditor";
            this.dataGridViewPidEditor.Size = new System.Drawing.Size(551, 439);
            this.dataGridViewPidEditor.TabIndex = 0;
            // 
            // contextMenuPidEditor
            // 
            this.contextMenuPidEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.importPCMHammerFilesToolStripMenuItem,
            this.toolStripSeparator4,
            this.addToolStripMenuItem2,
            this.removeToolStripMenuItem2,
            this.duplicateToolStripMenuItem,
            this.toolStripSeparator5,
            this.massUpdateSelectedPIDsToAllProfilesToolStripMenuItem,
            this.massUpdateALLPIDsToAllProfilesToolStripMenuItem});
            this.contextMenuPidEditor.Name = "contextMenuStripPidEditor";
            this.contextMenuPidEditor.Size = new System.Drawing.Size(285, 214);
            // 
            // loadToolStripMenuItem
            // 
            this.loadToolStripMenuItem.Name = "loadToolStripMenuItem";
            this.loadToolStripMenuItem.Size = new System.Drawing.Size(284, 22);
            this.loadToolStripMenuItem.Text = "Load";
            this.loadToolStripMenuItem.Click += new System.EventHandler(this.loadToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(284, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(284, 22);
            this.saveAsToolStripMenuItem.Text = "Save As...";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // importPCMHammerFilesToolStripMenuItem
            // 
            this.importPCMHammerFilesToolStripMenuItem.Enabled = false;
            this.importPCMHammerFilesToolStripMenuItem.Name = "importPCMHammerFilesToolStripMenuItem";
            this.importPCMHammerFilesToolStripMenuItem.Size = new System.Drawing.Size(284, 22);
            this.importPCMHammerFilesToolStripMenuItem.Text = "Import PCM Hammer files";
            this.importPCMHammerFilesToolStripMenuItem.Click += new System.EventHandler(this.importPCMHammerFilesToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(281, 6);
            // 
            // addToolStripMenuItem2
            // 
            this.addToolStripMenuItem2.Name = "addToolStripMenuItem2";
            this.addToolStripMenuItem2.Size = new System.Drawing.Size(284, 22);
            this.addToolStripMenuItem2.Text = "Add";
            this.addToolStripMenuItem2.Click += new System.EventHandler(this.addToolStripMenuItem2_Click);
            // 
            // removeToolStripMenuItem2
            // 
            this.removeToolStripMenuItem2.Name = "removeToolStripMenuItem2";
            this.removeToolStripMenuItem2.Size = new System.Drawing.Size(284, 22);
            this.removeToolStripMenuItem2.Text = "Remove";
            this.removeToolStripMenuItem2.Click += new System.EventHandler(this.removeToolStripMenuItem2_Click);
            // 
            // duplicateToolStripMenuItem
            // 
            this.duplicateToolStripMenuItem.Name = "duplicateToolStripMenuItem";
            this.duplicateToolStripMenuItem.Size = new System.Drawing.Size(284, 22);
            this.duplicateToolStripMenuItem.Text = "Duplicate";
            this.duplicateToolStripMenuItem.Click += new System.EventHandler(this.duplicateToolStripMenuItem_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(281, 6);
            // 
            // massUpdateSelectedPIDsToAllProfilesToolStripMenuItem
            // 
            this.massUpdateSelectedPIDsToAllProfilesToolStripMenuItem.Name = "massUpdateSelectedPIDsToAllProfilesToolStripMenuItem";
            this.massUpdateSelectedPIDsToAllProfilesToolStripMenuItem.Size = new System.Drawing.Size(284, 22);
            this.massUpdateSelectedPIDsToAllProfilesToolStripMenuItem.Text = "Mass update selected PIDs to all profiles";
            this.massUpdateSelectedPIDsToAllProfilesToolStripMenuItem.Click += new System.EventHandler(this.massUpdateSelectedPIDsToAllProfilesToolStripMenuItem_Click);
            // 
            // massUpdateALLPIDsToAllProfilesToolStripMenuItem
            // 
            this.massUpdateALLPIDsToAllProfilesToolStripMenuItem.Name = "massUpdateALLPIDsToAllProfilesToolStripMenuItem";
            this.massUpdateALLPIDsToAllProfilesToolStripMenuItem.Size = new System.Drawing.Size(284, 22);
            this.massUpdateALLPIDsToAllProfilesToolStripMenuItem.Text = "Mass update ALL PIDs to all profiles";
            this.massUpdateALLPIDsToAllProfilesToolStripMenuItem.Click += new System.EventHandler(this.massUpdateALLPIDsToAllProfilesToolStripMenuItem_Click);
            // 
            // btnPidEditorImportDBC
            // 
            this.btnPidEditorImportDBC.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPidEditorImportDBC.Location = new System.Drawing.Point(414, 427);
            this.btnPidEditorImportDBC.Name = "btnPidEditorImportDBC";
            this.btnPidEditorImportDBC.Size = new System.Drawing.Size(99, 23);
            this.btnPidEditorImportDBC.TabIndex = 21;
            this.btnPidEditorImportDBC.Text = "Import from DBC";
            this.btnPidEditorImportDBC.UseVisualStyleBackColor = true;
            this.btnPidEditorImportDBC.Click += new System.EventHandler(this.btnPidEditorImportDBC_Click);
            // 
            // comboPidEditorDatatype
            // 
            this.comboPidEditorDatatype.FormattingEnabled = true;
            this.comboPidEditorDatatype.Location = new System.Drawing.Point(83, 62);
            this.comboPidEditorDatatype.Name = "comboPidEditorDatatype";
            this.comboPidEditorDatatype.Size = new System.Drawing.Size(132, 21);
            this.comboPidEditorDatatype.TabIndex = 20;
            this.comboPidEditorDatatype.SelectedIndexChanged += new System.EventHandler(this.comboPidEditorDatatype_SelectedIndexChanged);
            // 
            // label61
            // 
            this.label61.AutoSize = true;
            this.label61.Location = new System.Drawing.Point(3, 66);
            this.label61.Name = "label61";
            this.label61.Size = new System.Drawing.Size(53, 13);
            this.label61.TabIndex = 19;
            this.label61.Text = "Datatype:";
            // 
            // chkPideditorCustom
            // 
            this.chkPideditorCustom.AutoSize = true;
            this.chkPideditorCustom.Location = new System.Drawing.Point(232, 9);
            this.chkPideditorCustom.Name = "chkPideditorCustom";
            this.chkPideditorCustom.Size = new System.Drawing.Size(160, 17);
            this.chkPideditorCustom.TabIndex = 18;
            this.chkPideditorCustom.Text = "Custom (Save only to profile)";
            this.chkPideditorCustom.UseVisualStyleBackColor = true;
            this.chkPideditorCustom.CheckedChanged += new System.EventHandler(this.chkPideditorCustom_CheckedChanged);
            // 
            // btnDuplicatePid
            // 
            this.btnDuplicatePid.Location = new System.Drawing.Point(83, 427);
            this.btnDuplicatePid.Name = "btnDuplicatePid";
            this.btnDuplicatePid.Size = new System.Drawing.Size(75, 23);
            this.btnDuplicatePid.TabIndex = 17;
            this.btnDuplicatePid.Text = "Duplicate";
            this.btnDuplicatePid.UseVisualStyleBackColor = true;
            this.btnDuplicatePid.Click += new System.EventHandler(this.btnDuplicatePid_Click);
            // 
            // btnAddNewPid
            // 
            this.btnAddNewPid.Location = new System.Drawing.Point(2, 427);
            this.btnAddNewPid.Name = "btnAddNewPid";
            this.btnAddNewPid.Size = new System.Drawing.Size(75, 23);
            this.btnAddNewPid.TabIndex = 16;
            this.btnAddNewPid.Text = "Add new";
            this.btnAddNewPid.UseVisualStyleBackColor = true;
            this.btnAddNewPid.Click += new System.EventHandler(this.btnAddNewPid_Click);
            // 
            // comboPidEditorType
            // 
            this.comboPidEditorType.FormattingEnabled = true;
            this.comboPidEditorType.Location = new System.Drawing.Point(83, 5);
            this.comboPidEditorType.Name = "comboPidEditorType";
            this.comboPidEditorType.Size = new System.Drawing.Size(133, 21);
            this.comboPidEditorType.TabIndex = 15;
            this.comboPidEditorType.SelectedIndexChanged += new System.EventHandler(this.comboPidEditorType_SelectedIndexChanged);
            // 
            // label60
            // 
            this.label60.AutoSize = true;
            this.label60.Location = new System.Drawing.Point(3, 9);
            this.label60.Name = "label60";
            this.label60.Size = new System.Drawing.Size(34, 13);
            this.label60.TabIndex = 14;
            this.label60.Text = "Type:";
            // 
            // txtPidId
            // 
            this.txtPidId.Location = new System.Drawing.Point(291, 32);
            this.txtPidId.Name = "txtPidId";
            this.txtPidId.Size = new System.Drawing.Size(133, 20);
            this.txtPidId.TabIndex = 13;
            this.txtPidId.TextChanged += new System.EventHandler(this.txtPidId_TextChanged);
            // 
            // txtPidname
            // 
            this.txtPidname.Location = new System.Drawing.Point(83, 32);
            this.txtPidname.Name = "txtPidname";
            this.txtPidname.Size = new System.Drawing.Size(133, 20);
            this.txtPidname.TabIndex = 12;
            this.txtPidname.TextChanged += new System.EventHandler(this.txtPidname_TextChanged);
            // 
            // labelPidEditorId
            // 
            this.labelPidEditorId.AutoSize = true;
            this.labelPidEditorId.Location = new System.Drawing.Point(229, 35);
            this.labelPidEditorId.Name = "labelPidEditorId";
            this.labelPidEditorId.Size = new System.Drawing.Size(19, 13);
            this.labelPidEditorId.TabIndex = 11;
            this.labelPidEditorId.Text = "Id:";
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Location = new System.Drawing.Point(3, 35);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(38, 13);
            this.label40.TabIndex = 10;
            this.label40.Text = "Name:";
            // 
            // groupConversion
            // 
            this.groupConversion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupConversion.Controls.Add(this.txtConversionFormat);
            this.groupConversion.Controls.Add(this.label53);
            this.groupConversion.Controls.Add(this.txtConversionExpression);
            this.groupConversion.Controls.Add(this.label52);
            this.groupConversion.Controls.Add(this.txtConversionUnits);
            this.groupConversion.Controls.Add(this.label51);
            this.groupConversion.Controls.Add(this.txtConversionFalseValue);
            this.groupConversion.Controls.Add(this.txtConversionTrueValue);
            this.groupConversion.Controls.Add(this.label50);
            this.groupConversion.Controls.Add(this.label49);
            this.groupConversion.Controls.Add(this.chkConversionBitMapped);
            this.groupConversion.Controls.Add(this.label48);
            this.groupConversion.Controls.Add(this.numConversionBitIndex);
            this.groupConversion.Location = new System.Drawing.Point(6, 217);
            this.groupConversion.Name = "groupConversion";
            this.groupConversion.Size = new System.Drawing.Size(510, 85);
            this.groupConversion.TabIndex = 9;
            this.groupConversion.TabStop = false;
            this.groupConversion.Text = "Conversion";
            // 
            // txtConversionFormat
            // 
            this.txtConversionFormat.Location = new System.Drawing.Point(169, 47);
            this.txtConversionFormat.Name = "txtConversionFormat";
            this.txtConversionFormat.Size = new System.Drawing.Size(60, 20);
            this.txtConversionFormat.TabIndex = 18;
            this.txtConversionFormat.TextChanged += new System.EventHandler(this.txtConversionFormat_TextChanged);
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Location = new System.Drawing.Point(121, 50);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(42, 13);
            this.label53.TabIndex = 17;
            this.label53.Text = "Format:";
            // 
            // txtConversionExpression
            // 
            this.txtConversionExpression.Location = new System.Drawing.Point(306, 47);
            this.txtConversionExpression.Name = "txtConversionExpression";
            this.txtConversionExpression.Size = new System.Drawing.Size(138, 20);
            this.txtConversionExpression.TabIndex = 16;
            this.txtConversionExpression.TextChanged += new System.EventHandler(this.txtConversionExpression_TextChanged);
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.Location = new System.Drawing.Point(239, 50);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(61, 13);
            this.label52.TabIndex = 15;
            this.label52.Text = "Expression:";
            // 
            // txtConversionUnits
            // 
            this.txtConversionUnits.Location = new System.Drawing.Point(55, 47);
            this.txtConversionUnits.Name = "txtConversionUnits";
            this.txtConversionUnits.Size = new System.Drawing.Size(60, 20);
            this.txtConversionUnits.TabIndex = 14;
            this.txtConversionUnits.TextChanged += new System.EventHandler(this.txtConversionUnits_TextChanged);
            // 
            // label51
            // 
            this.label51.AutoSize = true;
            this.label51.Location = new System.Drawing.Point(3, 50);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(34, 13);
            this.label51.TabIndex = 13;
            this.label51.Text = "Units:";
            // 
            // txtConversionFalseValue
            // 
            this.txtConversionFalseValue.Enabled = false;
            this.txtConversionFalseValue.Location = new System.Drawing.Point(385, 17);
            this.txtConversionFalseValue.Name = "txtConversionFalseValue";
            this.txtConversionFalseValue.Size = new System.Drawing.Size(60, 20);
            this.txtConversionFalseValue.TabIndex = 12;
            this.txtConversionFalseValue.TextChanged += new System.EventHandler(this.txtConversionFalseValue_TextChanged);
            // 
            // txtConversionTrueValue
            // 
            this.txtConversionTrueValue.Enabled = false;
            this.txtConversionTrueValue.Location = new System.Drawing.Point(249, 17);
            this.txtConversionTrueValue.Name = "txtConversionTrueValue";
            this.txtConversionTrueValue.Size = new System.Drawing.Size(60, 20);
            this.txtConversionTrueValue.TabIndex = 11;
            this.txtConversionTrueValue.TextChanged += new System.EventHandler(this.txtConversionTrueValue_TextChanged);
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.Location = new System.Drawing.Point(315, 20);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(64, 13);
            this.label50.TabIndex = 10;
            this.label50.Text = "False value:";
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.Location = new System.Drawing.Point(182, 20);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(61, 13);
            this.label49.TabIndex = 9;
            this.label49.Text = "True value:";
            // 
            // chkConversionBitMapped
            // 
            this.chkConversionBitMapped.AutoSize = true;
            this.chkConversionBitMapped.Location = new System.Drawing.Point(6, 19);
            this.chkConversionBitMapped.Name = "chkConversionBitMapped";
            this.chkConversionBitMapped.Size = new System.Drawing.Size(76, 17);
            this.chkConversionBitMapped.TabIndex = 6;
            this.chkConversionBitMapped.Text = "Bitmapped";
            this.chkConversionBitMapped.UseVisualStyleBackColor = true;
            this.chkConversionBitMapped.CheckedChanged += new System.EventHandler(this.chkConversionBitMapped_CheckedChanged);
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Location = new System.Drawing.Point(88, 20);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(47, 13);
            this.label48.TabIndex = 8;
            this.label48.Text = "Bit index";
            // 
            // numConversionBitIndex
            // 
            this.numConversionBitIndex.Enabled = false;
            this.numConversionBitIndex.Location = new System.Drawing.Point(141, 18);
            this.numConversionBitIndex.Maximum = new decimal(new int[] {
            32,
            0,
            0,
            0});
            this.numConversionBitIndex.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.numConversionBitIndex.Name = "numConversionBitIndex";
            this.numConversionBitIndex.Size = new System.Drawing.Size(35, 20);
            this.numConversionBitIndex.TabIndex = 7;
            this.numConversionBitIndex.ValueChanged += new System.EventHandler(this.numConversionBitIndex_ValueChanged);
            // 
            // dataGridViewPidEditorConversions
            // 
            this.dataGridViewPidEditorConversions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewPidEditorConversions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPidEditorConversions.ContextMenuStrip = this.contextMenuPidEditorConversions;
            this.dataGridViewPidEditorConversions.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dataGridViewPidEditorConversions.Location = new System.Drawing.Point(4, 111);
            this.dataGridViewPidEditorConversions.Name = "dataGridViewPidEditorConversions";
            this.dataGridViewPidEditorConversions.Size = new System.Drawing.Size(512, 100);
            this.dataGridViewPidEditorConversions.TabIndex = 5;
            this.dataGridViewPidEditorConversions.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPidEditorConversions_CellContentClick);
            // 
            // contextMenuPidEditorConversions
            // 
            this.contextMenuPidEditorConversions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addToolStripMenuItem1,
            this.removeToolStripMenuItem1});
            this.contextMenuPidEditorConversions.Name = "contextMenuPidEditorConversions";
            this.contextMenuPidEditorConversions.Size = new System.Drawing.Size(118, 48);
            // 
            // addToolStripMenuItem1
            // 
            this.addToolStripMenuItem1.Name = "addToolStripMenuItem1";
            this.addToolStripMenuItem1.Size = new System.Drawing.Size(117, 22);
            this.addToolStripMenuItem1.Text = "Add";
            this.addToolStripMenuItem1.Click += new System.EventHandler(this.addToolStripMenuItem1_Click);
            // 
            // removeToolStripMenuItem1
            // 
            this.removeToolStripMenuItem1.Name = "removeToolStripMenuItem1";
            this.removeToolStripMenuItem1.Size = new System.Drawing.Size(117, 22);
            this.removeToolStripMenuItem1.Text = "Remove";
            this.removeToolStripMenuItem1.Click += new System.EventHandler(this.removeToolStripMenuItem1_Click);
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Location = new System.Drawing.Point(3, 95);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(68, 13);
            this.label47.TabIndex = 4;
            this.label47.Text = "Conversions:";
            // 
            // labelProfilePids
            // 
            this.labelProfilePids.AutoSize = true;
            this.labelProfilePids.Location = new System.Drawing.Point(3, 305);
            this.labelProfilePids.Name = "labelProfilePids";
            this.labelProfilePids.Size = new System.Drawing.Size(30, 13);
            this.labelProfilePids.TabIndex = 1;
            this.labelProfilePids.Text = "Pids:";
            this.labelProfilePids.Visible = false;
            // 
            // dataGridViewPidEditorPids
            // 
            this.dataGridViewPidEditorPids.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewPidEditorPids.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPidEditorPids.ContextMenuStrip = this.contextMenuPidEditorPids;
            this.dataGridViewPidEditorPids.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dataGridViewPidEditorPids.Location = new System.Drawing.Point(2, 321);
            this.dataGridViewPidEditorPids.Name = "dataGridViewPidEditorPids";
            this.dataGridViewPidEditorPids.Size = new System.Drawing.Size(512, 100);
            this.dataGridViewPidEditorPids.TabIndex = 0;
            this.dataGridViewPidEditorPids.Visible = false;
            // 
            // contextMenuPidEditorPids
            // 
            this.contextMenuPidEditorPids.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addToolStripMenuItem,
            this.removeToolStripMenuItem});
            this.contextMenuPidEditorPids.Name = "contextMenuStripPidPids";
            this.contextMenuPidEditorPids.Size = new System.Drawing.Size(118, 48);
            // 
            // addToolStripMenuItem
            // 
            this.addToolStripMenuItem.Name = "addToolStripMenuItem";
            this.addToolStripMenuItem.Size = new System.Drawing.Size(117, 22);
            this.addToolStripMenuItem.Text = "Add";
            this.addToolStripMenuItem.Click += new System.EventHandler(this.addToolStripMenuItem_Click);
            // 
            // removeToolStripMenuItem
            // 
            this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            this.removeToolStripMenuItem.Size = new System.Drawing.Size(117, 22);
            this.removeToolStripMenuItem.Text = "Remove";
            this.removeToolStripMenuItem.Click += new System.EventHandler(this.removeToolStripMenuItem_Click);
            // 
            // tabAnalyzer
            // 
            this.tabAnalyzer.Controls.Add(this.labelPassivePidValues);
            this.tabAnalyzer.Controls.Add(this.splitAnalyzer);
            this.tabAnalyzer.Controls.Add(this.chkCombinePids);
            this.tabAnalyzer.Controls.Add(this.btnStartStopAnalyzer);
            this.tabAnalyzer.Controls.Add(this.btnSaveAnalyzerMsgs);
            this.tabAnalyzer.Controls.Add(this.btnAnalyzerSaveCsv);
            this.tabAnalyzer.Controls.Add(this.btnClearAnalyzerGrid);
            this.tabAnalyzer.Controls.Add(this.chkHideHeartBeat);
            this.tabAnalyzer.ImageKey = "tab_analyzer_32.png";
            this.tabAnalyzer.Location = new System.Drawing.Point(4, 22);
            this.tabAnalyzer.Name = "tabAnalyzer";
            this.tabAnalyzer.Size = new System.Drawing.Size(1074, 471);
            this.tabAnalyzer.TabIndex = 4;
            this.tabAnalyzer.Text = "Analyzer";
            this.tabAnalyzer.UseVisualStyleBackColor = true;
            // 
            // labelPassivePidValues
            // 
            this.labelPassivePidValues.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPassivePidValues.AutoSize = true;
            this.labelPassivePidValues.Location = new System.Drawing.Point(712, 16);
            this.labelPassivePidValues.Name = "labelPassivePidValues";
            this.labelPassivePidValues.Size = new System.Drawing.Size(98, 13);
            this.labelPassivePidValues.TabIndex = 1;
            this.labelPassivePidValues.Text = "Passive pid values:";
            this.labelPassivePidValues.Visible = false;
            // 
            // splitAnalyzer
            // 
            this.splitAnalyzer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitAnalyzer.Location = new System.Drawing.Point(-1, 32);
            this.splitAnalyzer.Name = "splitAnalyzer";
            // 
            // splitAnalyzer.Panel1
            // 
            this.splitAnalyzer.Panel1.Controls.Add(this.dataGridAnalyzer);
            // 
            // splitAnalyzer.Panel2
            // 
            this.splitAnalyzer.Panel2.Controls.Add(this.dataGridPassivePidValues);
            this.splitAnalyzer.Size = new System.Drawing.Size(1075, 436);
            this.splitAnalyzer.SplitterDistance = 487;
            this.splitAnalyzer.TabIndex = 14;
            // 
            // dataGridAnalyzer
            // 
            this.dataGridAnalyzer.AllowUserToAddRows = false;
            this.dataGridAnalyzer.AllowUserToDeleteRows = false;
            this.dataGridAnalyzer.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridAnalyzer.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridAnalyzer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridAnalyzer.ContextMenuStrip = this.contextMenuAnalyzer;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridAnalyzer.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridAnalyzer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridAnalyzer.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dataGridAnalyzer.Location = new System.Drawing.Point(0, 0);
            this.dataGridAnalyzer.Name = "dataGridAnalyzer";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridAnalyzer.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridAnalyzer.Size = new System.Drawing.Size(487, 436);
            this.dataGridAnalyzer.TabIndex = 3;
            // 
            // contextMenuAnalyzer
            // 
            this.contextMenuAnalyzer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showSignalBitsToolStripMenuItem,
            this.searchSignalFromDBCFilesToolStripMenuItem});
            this.contextMenuAnalyzer.Name = "contextMenuAnalyzer";
            this.contextMenuAnalyzer.Size = new System.Drawing.Size(245, 48);
            // 
            // showSignalBitsToolStripMenuItem
            // 
            this.showSignalBitsToolStripMenuItem.Name = "showSignalBitsToolStripMenuItem";
            this.showSignalBitsToolStripMenuItem.Size = new System.Drawing.Size(244, 22);
            this.showSignalBitsToolStripMenuItem.Text = "Show Signal bits";
            this.showSignalBitsToolStripMenuItem.Click += new System.EventHandler(this.showSignalBitsToolStripMenuItem_Click);
            // 
            // searchSignalFromDBCFilesToolStripMenuItem
            // 
            this.searchSignalFromDBCFilesToolStripMenuItem.Name = "searchSignalFromDBCFilesToolStripMenuItem";
            this.searchSignalFromDBCFilesToolStripMenuItem.Size = new System.Drawing.Size(244, 22);
            this.searchSignalFromDBCFilesToolStripMenuItem.Text = "Search signal(s) from DBC files...";
            this.searchSignalFromDBCFilesToolStripMenuItem.Click += new System.EventHandler(this.searchSignalFromDBCFilesToolStripMenuItem_Click);
            // 
            // dataGridPassivePidValues
            // 
            this.dataGridPassivePidValues.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridPassivePidValues.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridPassivePidValues.Location = new System.Drawing.Point(0, 0);
            this.dataGridPassivePidValues.Name = "dataGridPassivePidValues";
            this.dataGridPassivePidValues.Size = new System.Drawing.Size(583, 436);
            this.dataGridPassivePidValues.TabIndex = 0;
            // 
            // chkCombinePids
            // 
            this.chkCombinePids.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkCombinePids.AutoSize = true;
            this.chkCombinePids.Enabled = false;
            this.chkCombinePids.Location = new System.Drawing.Point(828, 8);
            this.chkCombinePids.Name = "chkCombinePids";
            this.chkCombinePids.Size = new System.Drawing.Size(108, 17);
            this.chkCombinePids.TabIndex = 9;
            this.chkCombinePids.Text = "Combine CAN ids";
            this.chkCombinePids.UseVisualStyleBackColor = true;
            this.chkCombinePids.CheckedChanged += new System.EventHandler(this.chkCombinePids_CheckedChanged);
            // 
            // btnStartStopAnalyzer
            // 
            this.btnStartStopAnalyzer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStartStopAnalyzer.Location = new System.Drawing.Point(939, 3);
            this.btnStartStopAnalyzer.Name = "btnStartStopAnalyzer";
            this.btnStartStopAnalyzer.Size = new System.Drawing.Size(127, 23);
            this.btnStartStopAnalyzer.TabIndex = 8;
            this.btnStartStopAnalyzer.Text = "Start Analyzer";
            this.btnStartStopAnalyzer.UseVisualStyleBackColor = true;
            this.btnStartStopAnalyzer.Click += new System.EventHandler(this.btnStartStopAnalyzer_Click);
            // 
            // btnSaveAnalyzerMsgs
            // 
            this.btnSaveAnalyzerMsgs.Location = new System.Drawing.Point(279, 3);
            this.btnSaveAnalyzerMsgs.Name = "btnSaveAnalyzerMsgs";
            this.btnSaveAnalyzerMsgs.Size = new System.Drawing.Size(106, 22);
            this.btnSaveAnalyzerMsgs.TabIndex = 7;
            this.btnSaveAnalyzerMsgs.Text = "Save messages";
            this.btnSaveAnalyzerMsgs.UseVisualStyleBackColor = true;
            this.btnSaveAnalyzerMsgs.Click += new System.EventHandler(this.btnSaveAnalyzerMsgs_Click);
            // 
            // btnAnalyzerSaveCsv
            // 
            this.btnAnalyzerSaveCsv.Location = new System.Drawing.Point(198, 2);
            this.btnAnalyzerSaveCsv.Name = "btnAnalyzerSaveCsv";
            this.btnAnalyzerSaveCsv.Size = new System.Drawing.Size(75, 23);
            this.btnAnalyzerSaveCsv.TabIndex = 6;
            this.btnAnalyzerSaveCsv.Text = "Save CSV";
            this.btnAnalyzerSaveCsv.UseVisualStyleBackColor = true;
            this.btnAnalyzerSaveCsv.Click += new System.EventHandler(this.btnAnalyzerSaveCsv_Click);
            // 
            // btnClearAnalyzerGrid
            // 
            this.btnClearAnalyzerGrid.Location = new System.Drawing.Point(117, 3);
            this.btnClearAnalyzerGrid.Name = "btnClearAnalyzerGrid";
            this.btnClearAnalyzerGrid.Size = new System.Drawing.Size(75, 21);
            this.btnClearAnalyzerGrid.TabIndex = 5;
            this.btnClearAnalyzerGrid.Text = "Clear";
            this.btnClearAnalyzerGrid.UseVisualStyleBackColor = true;
            this.btnClearAnalyzerGrid.Click += new System.EventHandler(this.btnClearAnalyzerGrid_Click);
            // 
            // chkHideHeartBeat
            // 
            this.chkHideHeartBeat.AutoSize = true;
            this.chkHideHeartBeat.Checked = true;
            this.chkHideHeartBeat.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHideHeartBeat.Location = new System.Drawing.Point(8, 8);
            this.chkHideHeartBeat.Name = "chkHideHeartBeat";
            this.chkHideHeartBeat.Size = new System.Drawing.Size(98, 17);
            this.chkHideHeartBeat.TabIndex = 4;
            this.chkHideHeartBeat.Text = "Hide Heartbeat";
            this.chkHideHeartBeat.UseVisualStyleBackColor = true;
            // 
            // tabDTC
            // 
            this.tabDTC.Controls.Add(this.groupDTC);
            this.tabDTC.Controls.Add(this.dataGridDtcCodes);
            this.tabDTC.ImageKey = "tab_dtc_32.png";
            this.tabDTC.Location = new System.Drawing.Point(4, 22);
            this.tabDTC.Name = "tabDTC";
            this.tabDTC.Size = new System.Drawing.Size(1074, 471);
            this.tabDTC.TabIndex = 5;
            this.tabDTC.Text = "DTC";
            this.tabDTC.UseVisualStyleBackColor = true;
            // 
            // groupDTC
            // 
            this.groupDTC.Controls.Add(this.btnDtcDeviceTree);
            this.groupDTC.Controls.Add(this.btnTestModulePids);
            this.groupDTC.Controls.Add(this.txtPidRange);
            this.groupDTC.Controls.Add(this.label42);
            this.groupDTC.Controls.Add(this.btnGetFreezeFrames);
            this.groupDTC.Controls.Add(this.btnQueryModules);
            this.groupDTC.Controls.Add(this.btnQueryDevices);
            this.groupDTC.Controls.Add(this.txtDtcCustomModule);
            this.groupDTC.Controls.Add(this.label10);
            this.groupDTC.Controls.Add(this.txtDtcCustomMode);
            this.groupDTC.Controls.Add(this.btnDtcCustom);
            this.groupDTC.Controls.Add(this.label6);
            this.groupDTC.Controls.Add(this.btnHistoryDTC);
            this.groupDTC.Controls.Add(this.btnGetVINCode);
            this.groupDTC.Controls.Add(this.btnCurrentDTC);
            this.groupDTC.Controls.Add(this.comboModule);
            this.groupDTC.Controls.Add(this.chkDtcAllModules);
            this.groupDTC.Controls.Add(this.btnClearCodes);
            this.groupDTC.Location = new System.Drawing.Point(3, 3);
            this.groupDTC.Name = "groupDTC";
            this.groupDTC.Size = new System.Drawing.Size(199, 475);
            this.groupDTC.TabIndex = 9;
            this.groupDTC.TabStop = false;
            // 
            // btnDtcDeviceTree
            // 
            this.btnDtcDeviceTree.Location = new System.Drawing.Point(154, 34);
            this.btnDtcDeviceTree.Name = "btnDtcDeviceTree";
            this.btnDtcDeviceTree.Size = new System.Drawing.Size(39, 21);
            this.btnDtcDeviceTree.TabIndex = 21;
            this.btnDtcDeviceTree.Text = "...";
            this.btnDtcDeviceTree.UseVisualStyleBackColor = true;
            this.btnDtcDeviceTree.Click += new System.EventHandler(this.btnDtcDeviceTree_Click);
            // 
            // btnTestModulePids
            // 
            this.btnTestModulePids.Location = new System.Drawing.Point(9, 440);
            this.btnTestModulePids.Name = "btnTestModulePids";
            this.btnTestModulePids.Size = new System.Drawing.Size(184, 29);
            this.btnTestModulePids.TabIndex = 20;
            this.btnTestModulePids.Text = "Query pids";
            this.btnTestModulePids.UseVisualStyleBackColor = true;
            this.btnTestModulePids.Click += new System.EventHandler(this.btnTestModulePids_Click);
            // 
            // txtPidRange
            // 
            this.txtPidRange.Location = new System.Drawing.Point(77, 409);
            this.txtPidRange.Name = "txtPidRange";
            this.txtPidRange.Size = new System.Drawing.Size(116, 20);
            this.txtPidRange.TabIndex = 19;
            this.txtPidRange.Text = "01-0F";
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Location = new System.Drawing.Point(17, 412);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(55, 13);
            this.label42.TabIndex = 18;
            this.label42.Text = "Pid range:";
            // 
            // btnGetFreezeFrames
            // 
            this.btnGetFreezeFrames.Location = new System.Drawing.Point(9, 271);
            this.btnGetFreezeFrames.Name = "btnGetFreezeFrames";
            this.btnGetFreezeFrames.Size = new System.Drawing.Size(184, 29);
            this.btnGetFreezeFrames.TabIndex = 17;
            this.btnGetFreezeFrames.Text = "Query Freeze frames";
            this.btnGetFreezeFrames.UseVisualStyleBackColor = true;
            this.btnGetFreezeFrames.Click += new System.EventHandler(this.btnGetFreezeFrames_Click);
            // 
            // btnQueryModules
            // 
            this.btnQueryModules.Location = new System.Drawing.Point(9, 236);
            this.btnQueryModules.Name = "btnQueryModules";
            this.btnQueryModules.Size = new System.Drawing.Size(184, 29);
            this.btnQueryModules.TabIndex = 16;
            this.btnQueryModules.Text = "Query modules";
            this.btnQueryModules.UseVisualStyleBackColor = true;
            this.btnQueryModules.Click += new System.EventHandler(this.btnQueryModules_Click);
            // 
            // btnQueryDevices
            // 
            this.btnQueryDevices.Location = new System.Drawing.Point(9, 201);
            this.btnQueryDevices.Name = "btnQueryDevices";
            this.btnQueryDevices.Size = new System.Drawing.Size(184, 29);
            this.btnQueryDevices.TabIndex = 15;
            this.btnQueryDevices.Text = "Query devices on bus";
            this.btnQueryDevices.UseVisualStyleBackColor = true;
            this.btnQueryDevices.Click += new System.EventHandler(this.btnQueryDevices_Click);
            // 
            // txtDtcCustomModule
            // 
            this.txtDtcCustomModule.Location = new System.Drawing.Point(154, 332);
            this.txtDtcCustomModule.Name = "txtDtcCustomModule";
            this.txtDtcCustomModule.Size = new System.Drawing.Size(39, 20);
            this.txtDtcCustomModule.TabIndex = 14;
            this.txtDtcCustomModule.Text = "10";
            this.txtDtcCustomModule.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(23, 332);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(82, 13);
            this.label10.TabIndex = 13;
            this.label10.Text = "Custom module:";
            // 
            // txtDtcCustomMode
            // 
            this.txtDtcCustomMode.Location = new System.Drawing.Point(154, 308);
            this.txtDtcCustomMode.Name = "txtDtcCustomMode";
            this.txtDtcCustomMode.Size = new System.Drawing.Size(39, 20);
            this.txtDtcCustomMode.TabIndex = 12;
            this.txtDtcCustomMode.Text = "10";
            this.txtDtcCustomMode.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnDtcCustom
            // 
            this.btnDtcCustom.Location = new System.Drawing.Point(9, 358);
            this.btnDtcCustom.Name = "btnDtcCustom";
            this.btnDtcCustom.Size = new System.Drawing.Size(184, 29);
            this.btnDtcCustom.TabIndex = 11;
            this.btnDtcCustom.Text = "Get custom DTC codes";
            this.btnDtcCustom.UseVisualStyleBackColor = true;
            this.btnDtcCustom.Click += new System.EventHandler(this.btnDtcCustom_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(23, 311);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Custom dtc:";
            // 
            // btnHistoryDTC
            // 
            this.btnHistoryDTC.Location = new System.Drawing.Point(9, 96);
            this.btnHistoryDTC.Name = "btnHistoryDTC";
            this.btnHistoryDTC.Size = new System.Drawing.Size(184, 29);
            this.btnHistoryDTC.TabIndex = 1;
            this.btnHistoryDTC.Text = "Get History DTC codes";
            this.btnHistoryDTC.UseVisualStyleBackColor = true;
            this.btnHistoryDTC.Click += new System.EventHandler(this.btnHistoryDTC_Click);
            // 
            // btnGetVINCode
            // 
            this.btnGetVINCode.Location = new System.Drawing.Point(9, 166);
            this.btnGetVINCode.Name = "btnGetVINCode";
            this.btnGetVINCode.Size = new System.Drawing.Size(184, 29);
            this.btnGetVINCode.TabIndex = 8;
            this.btnGetVINCode.Text = "Get VIN Code";
            this.btnGetVINCode.UseVisualStyleBackColor = true;
            this.btnGetVINCode.Click += new System.EventHandler(this.btnGetVINCode_Click);
            // 
            // btnCurrentDTC
            // 
            this.btnCurrentDTC.Location = new System.Drawing.Point(9, 61);
            this.btnCurrentDTC.Name = "btnCurrentDTC";
            this.btnCurrentDTC.Size = new System.Drawing.Size(184, 29);
            this.btnCurrentDTC.TabIndex = 0;
            this.btnCurrentDTC.Text = "Get current DTC codes";
            this.btnCurrentDTC.UseVisualStyleBackColor = true;
            this.btnCurrentDTC.Click += new System.EventHandler(this.btnCurrentDTC_Click);
            // 
            // comboModule
            // 
            this.comboModule.FormattingEnabled = true;
            this.comboModule.Location = new System.Drawing.Point(9, 34);
            this.comboModule.Name = "comboModule";
            this.comboModule.Size = new System.Drawing.Size(139, 21);
            this.comboModule.TabIndex = 2;
            // 
            // chkDtcAllModules
            // 
            this.chkDtcAllModules.AutoSize = true;
            this.chkDtcAllModules.Location = new System.Drawing.Point(88, 11);
            this.chkDtcAllModules.Name = "chkDtcAllModules";
            this.chkDtcAllModules.Size = new System.Drawing.Size(79, 17);
            this.chkDtcAllModules.TabIndex = 6;
            this.chkDtcAllModules.Text = "All modules";
            this.chkDtcAllModules.UseVisualStyleBackColor = true;
            this.chkDtcAllModules.CheckedChanged += new System.EventHandler(this.chkDtcAllModules_CheckedChanged);
            // 
            // btnClearCodes
            // 
            this.btnClearCodes.Location = new System.Drawing.Point(9, 131);
            this.btnClearCodes.Name = "btnClearCodes";
            this.btnClearCodes.Size = new System.Drawing.Size(184, 29);
            this.btnClearCodes.TabIndex = 5;
            this.btnClearCodes.Text = "Clear DTC codes";
            this.btnClearCodes.UseVisualStyleBackColor = true;
            this.btnClearCodes.Click += new System.EventHandler(this.btnClearCodes_Click);
            // 
            // dataGridDtcCodes
            // 
            this.dataGridDtcCodes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridDtcCodes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridDtcCodes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridDtcCodes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Module,
            this.Code,
            this.Description,
            this.Status,
            this.Conversion,
            this.Scaling});
            this.dataGridDtcCodes.ContextMenuStrip = this.contextMenuDtc;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridDtcCodes.DefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridDtcCodes.Location = new System.Drawing.Point(208, 0);
            this.dataGridDtcCodes.Name = "dataGridDtcCodes";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridDtcCodes.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridDtcCodes.Size = new System.Drawing.Size(862, 469);
            this.dataGridDtcCodes.TabIndex = 7;
            // 
            // Module
            // 
            this.Module.HeaderText = "Module";
            this.Module.Name = "Module";
            // 
            // Code
            // 
            this.Code.HeaderText = "Code";
            this.Code.Name = "Code";
            // 
            // Description
            // 
            this.Description.HeaderText = "Description";
            this.Description.Name = "Description";
            this.Description.Width = 300;
            // 
            // Status
            // 
            this.Status.HeaderText = "Status";
            this.Status.Name = "Status";
            this.Status.Width = 300;
            // 
            // Conversion
            // 
            this.Conversion.HeaderText = "Conversion";
            this.Conversion.Name = "Conversion";
            // 
            // Scaling
            // 
            this.Scaling.HeaderText = "Scaling";
            this.Scaling.Name = "Scaling";
            // 
            // contextMenuDtc
            // 
            this.contextMenuDtc.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveCSVToolStripMenuItem,
            this.loadCSVToolStripMenuItem});
            this.contextMenuDtc.Name = "contextMenuDtc";
            this.contextMenuDtc.Size = new System.Drawing.Size(125, 48);
            // 
            // saveCSVToolStripMenuItem
            // 
            this.saveCSVToolStripMenuItem.Name = "saveCSVToolStripMenuItem";
            this.saveCSVToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.saveCSVToolStripMenuItem.Text = "Save CSV";
            this.saveCSVToolStripMenuItem.Click += new System.EventHandler(this.saveCSVToolStripMenuItem_Click);
            // 
            // loadCSVToolStripMenuItem
            // 
            this.loadCSVToolStripMenuItem.Name = "loadCSVToolStripMenuItem";
            this.loadCSVToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.loadCSVToolStripMenuItem.Text = "Load CSV";
            this.loadCSVToolStripMenuItem.Click += new System.EventHandler(this.loadCSVToolStripMenuItem_Click);
            // 
            // tabConsole
            // 
            this.tabConsole.Controls.Add(this.groupBox12);
            this.tabConsole.Controls.Add(this.groupBox11);
            this.tabConsole.Controls.Add(this.vScrollBarVpwConsole);
            this.tabConsole.Controls.Add(this.richVPWmessages);
            this.tabConsole.Controls.Add(this.txtSendBus);
            this.tabConsole.Controls.Add(this.groupBox3);
            this.tabConsole.ImageKey = "tab_console_32.png";
            this.tabConsole.Location = new System.Drawing.Point(4, 22);
            this.tabConsole.Name = "tabConsole";
            this.tabConsole.Size = new System.Drawing.Size(1074, 471);
            this.tabConsole.TabIndex = 6;
            this.tabConsole.Text = "Console";
            this.tabConsole.UseVisualStyleBackColor = true;
            // 
            // groupBox12
            // 
            this.groupBox12.Controls.Add(this.btnReloadResponseFile);
            this.groupBox12.Controls.Add(this.btnSelectSimuFile);
            this.groupBox12.Controls.Add(this.chkSimulatorActive);
            this.groupBox12.Location = new System.Drawing.Point(5, 272);
            this.groupBox12.Name = "groupBox12";
            this.groupBox12.Size = new System.Drawing.Size(141, 99);
            this.groupBox12.TabIndex = 39;
            this.groupBox12.TabStop = false;
            this.groupBox12.Text = "Simulator";
            // 
            // btnReloadResponseFile
            // 
            this.btnReloadResponseFile.Enabled = false;
            this.btnReloadResponseFile.Location = new System.Drawing.Point(4, 70);
            this.btnReloadResponseFile.Name = "btnReloadResponseFile";
            this.btnReloadResponseFile.Size = new System.Drawing.Size(90, 23);
            this.btnReloadResponseFile.TabIndex = 2;
            this.btnReloadResponseFile.Text = "Reload";
            this.btnReloadResponseFile.UseVisualStyleBackColor = true;
            this.btnReloadResponseFile.Click += new System.EventHandler(this.btnReloadResponseFile_Click);
            // 
            // btnSelectSimuFile
            // 
            this.btnSelectSimuFile.Location = new System.Drawing.Point(4, 42);
            this.btnSelectSimuFile.Name = "btnSelectSimuFile";
            this.btnSelectSimuFile.Size = new System.Drawing.Size(90, 23);
            this.btnSelectSimuFile.TabIndex = 1;
            this.btnSelectSimuFile.Text = "Response file";
            this.btnSelectSimuFile.UseVisualStyleBackColor = true;
            this.btnSelectSimuFile.Click += new System.EventHandler(this.btnSelectSimuFile_Click);
            // 
            // chkSimulatorActive
            // 
            this.chkSimulatorActive.AutoSize = true;
            this.chkSimulatorActive.Location = new System.Drawing.Point(4, 19);
            this.chkSimulatorActive.Name = "chkSimulatorActive";
            this.chkSimulatorActive.Size = new System.Drawing.Size(56, 17);
            this.chkSimulatorActive.TabIndex = 0;
            this.chkSimulatorActive.Text = "Active";
            this.chkSimulatorActive.UseVisualStyleBackColor = true;
            this.chkSimulatorActive.CheckedChanged += new System.EventHandler(this.chkSimulatorActive_CheckedChanged);
            // 
            // groupBox11
            // 
            this.groupBox11.Controls.Add(this.label65);
            this.groupBox11.Controls.Add(this.numFloodByteCount);
            this.groupBox11.Controls.Add(this.chkFlood4x);
            this.groupBox11.Controls.Add(this.txtFloodByte);
            this.groupBox11.Controls.Add(this.label1);
            this.groupBox11.Controls.Add(this.chkFloodActive);
            this.groupBox11.Location = new System.Drawing.Point(5, 371);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Size = new System.Drawing.Size(142, 102);
            this.groupBox11.TabIndex = 38;
            this.groupBox11.TabStop = false;
            this.groupBox11.Text = "Flood test";
            // 
            // label65
            // 
            this.label65.AutoSize = true;
            this.label65.Location = new System.Drawing.Point(9, 52);
            this.label65.Name = "label65";
            this.label65.Size = new System.Drawing.Size(36, 13);
            this.label65.TabIndex = 5;
            this.label65.Text = "Bytes:";
            // 
            // numFloodByteCount
            // 
            this.numFloodByteCount.Location = new System.Drawing.Point(73, 47);
            this.numFloodByteCount.Maximum = new decimal(new int[] {
            2090,
            0,
            0,
            0});
            this.numFloodByteCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numFloodByteCount.Name = "numFloodByteCount";
            this.numFloodByteCount.Size = new System.Drawing.Size(60, 20);
            this.numFloodByteCount.TabIndex = 4;
            this.numFloodByteCount.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            // 
            // chkFlood4x
            // 
            this.chkFlood4x.AutoSize = true;
            this.chkFlood4x.Checked = true;
            this.chkFlood4x.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFlood4x.Location = new System.Drawing.Point(73, 21);
            this.chkFlood4x.Name = "chkFlood4x";
            this.chkFlood4x.Size = new System.Drawing.Size(39, 17);
            this.chkFlood4x.TabIndex = 3;
            this.chkFlood4x.Text = "4X";
            this.chkFlood4x.UseVisualStyleBackColor = true;
            // 
            // txtFloodByte
            // 
            this.txtFloodByte.Location = new System.Drawing.Point(73, 72);
            this.txtFloodByte.Name = "txtFloodByte";
            this.txtFloodByte.Size = new System.Drawing.Size(60, 20);
            this.txtFloodByte.TabIndex = 2;
            this.txtFloodByte.Text = "55";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Byte:";
            // 
            // chkFloodActive
            // 
            this.chkFloodActive.AutoSize = true;
            this.chkFloodActive.Location = new System.Drawing.Point(11, 21);
            this.chkFloodActive.Name = "chkFloodActive";
            this.chkFloodActive.Size = new System.Drawing.Size(56, 17);
            this.chkFloodActive.TabIndex = 0;
            this.chkFloodActive.Text = "Active";
            this.chkFloodActive.UseVisualStyleBackColor = true;
            this.chkFloodActive.CheckedChanged += new System.EventHandler(this.chkFloodActive_CheckedChanged);
            // 
            // vScrollBarVpwConsole
            // 
            this.vScrollBarVpwConsole.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vScrollBarVpwConsole.LargeChange = 1;
            this.vScrollBarVpwConsole.Location = new System.Drawing.Point(1048, 3);
            this.vScrollBarVpwConsole.Name = "vScrollBarVpwConsole";
            this.vScrollBarVpwConsole.Size = new System.Drawing.Size(21, 438);
            this.vScrollBarVpwConsole.TabIndex = 37;
            this.vScrollBarVpwConsole.Scroll += new System.Windows.Forms.ScrollEventHandler(this.vScrollBarVpwConsole_Scroll);
            // 
            // richVPWmessages
            // 
            this.richVPWmessages.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richVPWmessages.DetectUrls = false;
            this.richVPWmessages.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richVPWmessages.HideSelection = false;
            this.richVPWmessages.Location = new System.Drawing.Point(154, 3);
            this.richVPWmessages.Name = "richVPWmessages";
            this.richVPWmessages.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.richVPWmessages.Size = new System.Drawing.Size(891, 438);
            this.richVPWmessages.TabIndex = 2;
            this.richVPWmessages.Text = "";
            this.richVPWmessages.WordWrap = false;
            // 
            // txtSendBus
            // 
            this.txtSendBus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSendBus.Location = new System.Drawing.Point(154, 444);
            this.txtSendBus.Name = "txtSendBus";
            this.txtSendBus.Size = new System.Drawing.Size(915, 20);
            this.txtSendBus.TabIndex = 1;
            this.txtSendBus.TextChanged += new System.EventHandler(this.txtSendBus_TextChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.chkVpwDevTimestamps);
            this.groupBox3.Controls.Add(this.groupBox9);
            this.groupBox3.Controls.Add(this.btnStopScript);
            this.groupBox3.Controls.Add(this.btnConsoleLoadScript);
            this.groupBox3.Controls.Add(this.numConsoleScriptDelay);
            this.groupBox3.Controls.Add(this.chkConsole4x);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.chkConsoleTimestamps);
            this.groupBox3.Location = new System.Drawing.Point(3, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(145, 265);
            this.groupBox3.TabIndex = 35;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "VPW Console";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // chkVpwDevTimestamps
            // 
            this.chkVpwDevTimestamps.AutoSize = true;
            this.chkVpwDevTimestamps.Location = new System.Drawing.Point(6, 38);
            this.chkVpwDevTimestamps.Name = "chkVpwDevTimestamps";
            this.chkVpwDevTimestamps.Size = new System.Drawing.Size(115, 17);
            this.chkVpwDevTimestamps.TabIndex = 55;
            this.chkVpwDevTimestamps.Text = "Device timestamps";
            this.chkVpwDevTimestamps.UseVisualStyleBackColor = true;
            this.chkVpwDevTimestamps.CheckedChanged += new System.EventHandler(this.chkVpwDevTimestamps_CheckedChanged);
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.chkVpwBuffered);
            this.groupBox9.Controls.Add(this.chkVpwToFile);
            this.groupBox9.Controls.Add(this.chkVpwToScreen);
            this.groupBox9.Location = new System.Drawing.Point(7, 191);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new System.Drawing.Size(128, 62);
            this.groupBox9.TabIndex = 54;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Destination";
            // 
            // chkVpwBuffered
            // 
            this.chkVpwBuffered.AutoSize = true;
            this.chkVpwBuffered.Location = new System.Drawing.Point(11, 36);
            this.chkVpwBuffered.Name = "chkVpwBuffered";
            this.chkVpwBuffered.Size = new System.Drawing.Size(66, 17);
            this.chkVpwBuffered.TabIndex = 2;
            this.chkVpwBuffered.Text = "Buffered";
            this.chkVpwBuffered.UseVisualStyleBackColor = true;
            this.chkVpwBuffered.CheckedChanged += new System.EventHandler(this.chkVpwBuffered_CheckedChanged);
            // 
            // chkVpwToFile
            // 
            this.chkVpwToFile.AutoSize = true;
            this.chkVpwToFile.Location = new System.Drawing.Point(76, 16);
            this.chkVpwToFile.Name = "chkVpwToFile";
            this.chkVpwToFile.Size = new System.Drawing.Size(42, 17);
            this.chkVpwToFile.TabIndex = 1;
            this.chkVpwToFile.Text = "File";
            this.chkVpwToFile.UseVisualStyleBackColor = true;
            this.chkVpwToFile.CheckedChanged += new System.EventHandler(this.chkVpwToFile_CheckedChanged);
            // 
            // chkVpwToScreen
            // 
            this.chkVpwToScreen.AutoSize = true;
            this.chkVpwToScreen.Location = new System.Drawing.Point(11, 16);
            this.chkVpwToScreen.Name = "chkVpwToScreen";
            this.chkVpwToScreen.Size = new System.Drawing.Size(60, 17);
            this.chkVpwToScreen.TabIndex = 0;
            this.chkVpwToScreen.Text = "Screen";
            this.chkVpwToScreen.UseVisualStyleBackColor = true;
            this.chkVpwToScreen.CheckedChanged += new System.EventHandler(this.chkVpwToScreen_CheckedChanged);
            // 
            // btnStopScript
            // 
            this.btnStopScript.Enabled = false;
            this.btnStopScript.Location = new System.Drawing.Point(6, 153);
            this.btnStopScript.Name = "btnStopScript";
            this.btnStopScript.Size = new System.Drawing.Size(90, 23);
            this.btnStopScript.TabIndex = 47;
            this.btnStopScript.Text = "Stop Script";
            this.btnStopScript.UseVisualStyleBackColor = true;
            this.btnStopScript.Click += new System.EventHandler(this.btnStopScript_Click_1);
            // 
            // btnConsoleLoadScript
            // 
            this.btnConsoleLoadScript.Location = new System.Drawing.Point(6, 123);
            this.btnConsoleLoadScript.Name = "btnConsoleLoadScript";
            this.btnConsoleLoadScript.Size = new System.Drawing.Size(90, 24);
            this.btnConsoleLoadScript.TabIndex = 0;
            this.btnConsoleLoadScript.Text = "Upload script";
            this.btnConsoleLoadScript.UseVisualStyleBackColor = true;
            this.btnConsoleLoadScript.Click += new System.EventHandler(this.btnConsoleLoadScript_Click);
            // 
            // numConsoleScriptDelay
            // 
            this.numConsoleScriptDelay.Location = new System.Drawing.Point(6, 98);
            this.numConsoleScriptDelay.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numConsoleScriptDelay.Name = "numConsoleScriptDelay";
            this.numConsoleScriptDelay.Size = new System.Drawing.Size(51, 20);
            this.numConsoleScriptDelay.TabIndex = 40;
            this.numConsoleScriptDelay.ValueChanged += new System.EventHandler(this.numConsoleScriptDelay_ValueChanged);
            // 
            // chkConsole4x
            // 
            this.chkConsole4x.AutoSize = true;
            this.chkConsole4x.Checked = true;
            this.chkConsole4x.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkConsole4x.Location = new System.Drawing.Point(6, 59);
            this.chkConsole4x.Name = "chkConsole4x";
            this.chkConsole4x.Size = new System.Drawing.Size(73, 17);
            this.chkConsole4x.TabIndex = 42;
            this.chkConsole4x.Text = "Enable 4x";
            this.chkConsole4x.UseVisualStyleBackColor = true;
            this.chkConsole4x.CheckedChanged += new System.EventHandler(this.chkConsole4x_CheckedChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(4, 82);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(84, 13);
            this.label9.TabIndex = 41;
            this.label9.Text = "Script delay (ms)";
            // 
            // chkConsoleTimestamps
            // 
            this.chkConsoleTimestamps.AutoSize = true;
            this.chkConsoleTimestamps.Location = new System.Drawing.Point(6, 19);
            this.chkConsoleTimestamps.Name = "chkConsoleTimestamps";
            this.chkConsoleTimestamps.Size = new System.Drawing.Size(82, 17);
            this.chkConsoleTimestamps.TabIndex = 38;
            this.chkConsoleTimestamps.Text = "Timestamps";
            this.chkConsoleTimestamps.UseVisualStyleBackColor = true;
            this.chkConsoleTimestamps.CheckedChanged += new System.EventHandler(this.chkConsoleTimestamps_CheckedChanged);
            // 
            // tabJ2534
            // 
            this.tabJ2534.Controls.Add(this.splitContainerJconsole);
            this.tabJ2534.ImageKey = "tab_console_32.png";
            this.tabJ2534.Location = new System.Drawing.Point(4, 22);
            this.tabJ2534.Margin = new System.Windows.Forms.Padding(2);
            this.tabJ2534.Name = "tabJ2534";
            this.tabJ2534.Size = new System.Drawing.Size(1074, 471);
            this.tabJ2534.TabIndex = 7;
            this.tabJ2534.Text = "J2534";
            this.tabJ2534.UseVisualStyleBackColor = true;
            // 
            // splitContainerJconsole
            // 
            this.splitContainerJconsole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerJconsole.Location = new System.Drawing.Point(0, 0);
            this.splitContainerJconsole.Name = "splitContainerJconsole";
            // 
            // splitContainerJconsole.Panel1
            // 
            this.splitContainerJconsole.Panel1.Controls.Add(this.groupBox4);
            this.splitContainerJconsole.Panel1.Controls.Add(this.groupBox7);
            this.splitContainerJconsole.Panel1.Controls.Add(this.groupBox8);
            this.splitContainerJconsole.Panel1.Controls.Add(this.groupJ2534Options);
            // 
            // splitContainerJconsole.Panel2
            // 
            this.splitContainerJconsole.Panel2.Controls.Add(this.chkShowJconsoleSettings);
            this.splitContainerJconsole.Panel2.Controls.Add(this.richJConsole);
            this.splitContainerJconsole.Panel2.Controls.Add(this.vScrollBarJConsole);
            this.splitContainerJconsole.Panel2.Controls.Add(this.txtJConsoleSend);
            this.splitContainerJconsole.Panel2.Controls.Add(this.btnJConsoleUploadScript);
            this.splitContainerJconsole.Panel2.Controls.Add(this.btnJconsoleStopScript);
            this.splitContainerJconsole.Panel2.Controls.Add(this.numJConsoleScriptDelay);
            this.splitContainerJconsole.Panel2.Controls.Add(this.label20);
            this.splitContainerJconsole.Panel2.Controls.Add(this.groupJConsoleProto);
            this.splitContainerJconsole.Size = new System.Drawing.Size(1074, 471);
            this.splitContainerJconsole.SplitterDistance = 510;
            this.splitContainerJconsole.TabIndex = 55;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.chkJConsole4x);
            this.groupBox4.Controls.Add(this.labelJconsoleConnected);
            this.groupBox4.Controls.Add(this.label14);
            this.groupBox4.Controls.Add(this.comboJ2534DLL);
            this.groupBox4.Location = new System.Drawing.Point(9, 11);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(302, 84);
            this.groupBox4.TabIndex = 51;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "J-Console";
            // 
            // chkJConsole4x
            // 
            this.chkJConsole4x.AutoSize = true;
            this.chkJConsole4x.Checked = true;
            this.chkJConsole4x.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkJConsole4x.Location = new System.Drawing.Point(9, 46);
            this.chkJConsole4x.Name = "chkJConsole4x";
            this.chkJConsole4x.Size = new System.Drawing.Size(73, 17);
            this.chkJConsole4x.TabIndex = 42;
            this.chkJConsole4x.Text = "Enable 4x";
            this.chkJConsole4x.UseVisualStyleBackColor = true;
            this.chkJConsole4x.CheckedChanged += new System.EventHandler(this.chkJConsole4x_CheckedChanged);
            // 
            // labelJconsoleConnected
            // 
            this.labelJconsoleConnected.AutoSize = true;
            this.labelJconsoleConnected.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelJconsoleConnected.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelJconsoleConnected.Location = new System.Drawing.Point(160, 46);
            this.labelJconsoleConnected.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelJconsoleConnected.Name = "labelJconsoleConnected";
            this.labelJconsoleConnected.Size = new System.Drawing.Size(109, 22);
            this.labelJconsoleConnected.TabIndex = 45;
            this.labelJconsoleConnected.Text = "Disconnected";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(6, 25);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(68, 13);
            this.label14.TabIndex = 51;
            this.label14.Text = "&Device Type";
            // 
            // comboJ2534DLL
            // 
            this.comboJ2534DLL.FormattingEnabled = true;
            this.comboJ2534DLL.Location = new System.Drawing.Point(80, 19);
            this.comboJ2534DLL.Name = "comboJ2534DLL";
            this.comboJ2534DLL.Size = new System.Drawing.Size(189, 21);
            this.comboJ2534DLL.TabIndex = 52;
            this.comboJ2534DLL.SelectedIndexChanged += new System.EventHandler(this.comboJ2534DLL_SelectedIndexChanged);
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.btnJconsoleConfigs2);
            this.groupBox7.Controls.Add(this.btnJ2534ConnectFlags2);
            this.groupBox7.Controls.Add(this.txtJ2534ConnectFlags2);
            this.groupBox7.Controls.Add(this.chkUsePrimaryChannel);
            this.groupBox7.Controls.Add(this.btnJconsoleEditFilters2);
            this.groupBox7.Controls.Add(this.btnJconsoleApplyFilters2);
            this.groupBox7.Controls.Add(this.btnJconsoleSecProtoDisconnect);
            this.groupBox7.Controls.Add(this.btnJConsoleReset2);
            this.groupBox7.Controls.Add(this.labelJconsoleFilters2);
            this.groupBox7.Controls.Add(this.txtJConsoleConfigs2);
            this.groupBox7.Controls.Add(this.label23);
            this.groupBox7.Controls.Add(this.btnJConsoleConnectSecondProtocol);
            this.groupBox7.Controls.Add(this.numJ2534PeriodicMsgInterval2);
            this.groupBox7.Controls.Add(this.label24);
            this.groupBox7.Controls.Add(this.txtJ2534PeriodicMsg2);
            this.groupBox7.Controls.Add(this.label25);
            this.groupBox7.Controls.Add(this.btnJ2534SettingsLoad2);
            this.groupBox7.Controls.Add(this.btnJ2534SettingsSaveAs2);
            this.groupBox7.Controls.Add(this.txtJ2534InitBytes2);
            this.groupBox7.Controls.Add(this.label26);
            this.groupBox7.Controls.Add(this.label27);
            this.groupBox7.Controls.Add(this.comboJ2534Init2);
            this.groupBox7.Controls.Add(this.txtJ2534SetPins2);
            this.groupBox7.Controls.Add(this.label30);
            this.groupBox7.Controls.Add(this.label31);
            this.groupBox7.Controls.Add(this.label32);
            this.groupBox7.Controls.Add(this.comboJ2534Baudrate2);
            this.groupBox7.Controls.Add(this.comboJ2534Protocol2);
            this.groupBox7.Controls.Add(this.label33);
            this.groupBox7.Location = new System.Drawing.Point(238, 99);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(207, 376);
            this.groupBox7.TabIndex = 52;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Protocol 2";
            // 
            // btnJconsoleConfigs2
            // 
            this.btnJconsoleConfigs2.Location = new System.Drawing.Point(10, 260);
            this.btnJconsoleConfigs2.Name = "btnJconsoleConfigs2";
            this.btnJconsoleConfigs2.Size = new System.Drawing.Size(38, 20);
            this.btnJconsoleConfigs2.TabIndex = 79;
            this.btnJconsoleConfigs2.Text = "Edit";
            this.btnJconsoleConfigs2.UseVisualStyleBackColor = true;
            this.btnJconsoleConfigs2.Click += new System.EventHandler(this.btnJconsoleConfigs2_Click);
            // 
            // btnJ2534ConnectFlags2
            // 
            this.btnJ2534ConnectFlags2.Location = new System.Drawing.Point(182, 66);
            this.btnJ2534ConnectFlags2.Name = "btnJ2534ConnectFlags2";
            this.btnJ2534ConnectFlags2.Size = new System.Drawing.Size(20, 20);
            this.btnJ2534ConnectFlags2.TabIndex = 79;
            this.btnJ2534ConnectFlags2.Text = ">";
            this.btnJ2534ConnectFlags2.UseVisualStyleBackColor = true;
            this.btnJ2534ConnectFlags2.Click += new System.EventHandler(this.btnJ2534ConnectFlags2_Click);
            // 
            // txtJ2534ConnectFlags2
            // 
            this.txtJ2534ConnectFlags2.Location = new System.Drawing.Point(84, 65);
            this.txtJ2534ConnectFlags2.Name = "txtJ2534ConnectFlags2";
            this.txtJ2534ConnectFlags2.Size = new System.Drawing.Size(92, 20);
            this.txtJ2534ConnectFlags2.TabIndex = 79;
            // 
            // chkUsePrimaryChannel
            // 
            this.chkUsePrimaryChannel.AutoSize = true;
            this.chkUsePrimaryChannel.Location = new System.Drawing.Point(6, 349);
            this.chkUsePrimaryChannel.Name = "chkUsePrimaryChannel";
            this.chkUsePrimaryChannel.Size = new System.Drawing.Size(136, 17);
            this.chkUsePrimaryChannel.TabIndex = 78;
            this.chkUsePrimaryChannel.Text = "Use protocol 1 channel";
            this.chkUsePrimaryChannel.UseVisualStyleBackColor = true;
            // 
            // btnJconsoleEditFilters2
            // 
            this.btnJconsoleEditFilters2.Location = new System.Drawing.Point(83, 214);
            this.btnJconsoleEditFilters2.Name = "btnJconsoleEditFilters2";
            this.btnJconsoleEditFilters2.Size = new System.Drawing.Size(62, 21);
            this.btnJconsoleEditFilters2.TabIndex = 77;
            this.btnJconsoleEditFilters2.Text = "Edit";
            this.btnJconsoleEditFilters2.UseVisualStyleBackColor = true;
            this.btnJconsoleEditFilters2.Click += new System.EventHandler(this.btnJconsoleEDitFilters2_Click);
            // 
            // btnJconsoleApplyFilters2
            // 
            this.btnJconsoleApplyFilters2.Location = new System.Drawing.Point(151, 214);
            this.btnJconsoleApplyFilters2.Name = "btnJconsoleApplyFilters2";
            this.btnJconsoleApplyFilters2.Size = new System.Drawing.Size(51, 21);
            this.btnJconsoleApplyFilters2.TabIndex = 76;
            this.btnJconsoleApplyFilters2.Text = "Apply";
            this.btnJconsoleApplyFilters2.UseVisualStyleBackColor = true;
            this.btnJconsoleApplyFilters2.Click += new System.EventHandler(this.btnJconsoleConfigFilters2_Click);
            // 
            // btnJconsoleSecProtoDisconnect
            // 
            this.btnJconsoleSecProtoDisconnect.Location = new System.Drawing.Point(75, 315);
            this.btnJconsoleSecProtoDisconnect.Name = "btnJconsoleSecProtoDisconnect";
            this.btnJconsoleSecProtoDisconnect.Size = new System.Drawing.Size(73, 23);
            this.btnJconsoleSecProtoDisconnect.TabIndex = 75;
            this.btnJconsoleSecProtoDisconnect.Text = "Disconnect";
            this.btnJconsoleSecProtoDisconnect.UseVisualStyleBackColor = true;
            this.btnJconsoleSecProtoDisconnect.Click += new System.EventHandler(this.btnJconsoleSecProtoDisconnect_Click);
            // 
            // btnJConsoleReset2
            // 
            this.btnJConsoleReset2.Location = new System.Drawing.Point(140, 292);
            this.btnJConsoleReset2.Name = "btnJConsoleReset2";
            this.btnJConsoleReset2.Size = new System.Drawing.Size(64, 21);
            this.btnJConsoleReset2.TabIndex = 74;
            this.btnJConsoleReset2.Text = "Reset";
            this.btnJConsoleReset2.UseVisualStyleBackColor = true;
            this.btnJConsoleReset2.Click += new System.EventHandler(this.btnJConsoleReset2_Click);
            // 
            // labelJconsoleFilters2
            // 
            this.labelJconsoleFilters2.AutoSize = true;
            this.labelJconsoleFilters2.Location = new System.Drawing.Point(7, 214);
            this.labelJconsoleFilters2.Name = "labelJconsoleFilters2";
            this.labelJconsoleFilters2.Size = new System.Drawing.Size(37, 13);
            this.labelJconsoleFilters2.TabIndex = 72;
            this.labelJconsoleFilters2.Text = "Filters:";
            // 
            // txtJConsoleConfigs2
            // 
            this.txtJConsoleConfigs2.Location = new System.Drawing.Point(85, 241);
            this.txtJConsoleConfigs2.Multiline = true;
            this.txtJConsoleConfigs2.Name = "txtJConsoleConfigs2";
            this.txtJConsoleConfigs2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtJConsoleConfigs2.Size = new System.Drawing.Size(116, 45);
            this.txtJConsoleConfigs2.TabIndex = 66;
            this.txtJConsoleConfigs2.WordWrap = false;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(8, 244);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(45, 13);
            this.label23.TabIndex = 65;
            this.label23.Text = "Configs:";
            // 
            // btnJConsoleConnectSecondProtocol
            // 
            this.btnJConsoleConnectSecondProtocol.Enabled = false;
            this.btnJConsoleConnectSecondProtocol.Location = new System.Drawing.Point(6, 316);
            this.btnJConsoleConnectSecondProtocol.Name = "btnJConsoleConnectSecondProtocol";
            this.btnJConsoleConnectSecondProtocol.Size = new System.Drawing.Size(67, 23);
            this.btnJConsoleConnectSecondProtocol.TabIndex = 55;
            this.btnJConsoleConnectSecondProtocol.Text = "Connect";
            this.btnJConsoleConnectSecondProtocol.UseVisualStyleBackColor = true;
            this.btnJConsoleConnectSecondProtocol.Click += new System.EventHandler(this.btnJConsoleConnectSecondProtocol_Click);
            // 
            // numJ2534PeriodicMsgInterval2
            // 
            this.numJ2534PeriodicMsgInterval2.Location = new System.Drawing.Point(85, 190);
            this.numJ2534PeriodicMsgInterval2.Margin = new System.Windows.Forms.Padding(2);
            this.numJ2534PeriodicMsgInterval2.Maximum = new decimal(new int[] {
            65000,
            0,
            0,
            0});
            this.numJ2534PeriodicMsgInterval2.Name = "numJ2534PeriodicMsgInterval2";
            this.numJ2534PeriodicMsgInterval2.Size = new System.Drawing.Size(118, 20);
            this.numJ2534PeriodicMsgInterval2.TabIndex = 64;
            this.numJ2534PeriodicMsgInterval2.Value = new decimal(new int[] {
            3000,
            0,
            0,
            0});
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(8, 189);
            this.label24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(67, 13);
            this.label24.TabIndex = 63;
            this.label24.Text = "Interval: (ms)";
            // 
            // txtJ2534PeriodicMsg2
            // 
            this.txtJ2534PeriodicMsg2.Location = new System.Drawing.Point(85, 163);
            this.txtJ2534PeriodicMsg2.Margin = new System.Windows.Forms.Padding(2);
            this.txtJ2534PeriodicMsg2.Name = "txtJ2534PeriodicMsg2";
            this.txtJ2534PeriodicMsg2.Size = new System.Drawing.Size(118, 20);
            this.txtJ2534PeriodicMsg2.TabIndex = 62;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(8, 166);
            this.label25.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(70, 13);
            this.label25.TabIndex = 61;
            this.label25.Text = "Periodic msg:";
            this.label25.Click += new System.EventHandler(this.label25_Click);
            // 
            // btnJ2534SettingsLoad2
            // 
            this.btnJ2534SettingsLoad2.Location = new System.Drawing.Point(74, 292);
            this.btnJ2534SettingsLoad2.Margin = new System.Windows.Forms.Padding(2);
            this.btnJ2534SettingsLoad2.Name = "btnJ2534SettingsLoad2";
            this.btnJ2534SettingsLoad2.Size = new System.Drawing.Size(63, 21);
            this.btnJ2534SettingsLoad2.TabIndex = 60;
            this.btnJ2534SettingsLoad2.Text = "Load...";
            this.btnJ2534SettingsLoad2.UseVisualStyleBackColor = true;
            this.btnJ2534SettingsLoad2.Click += new System.EventHandler(this.btnJ2534SettingsLoad2_Click);
            // 
            // btnJ2534SettingsSaveAs2
            // 
            this.btnJ2534SettingsSaveAs2.Location = new System.Drawing.Point(5, 292);
            this.btnJ2534SettingsSaveAs2.Margin = new System.Windows.Forms.Padding(2);
            this.btnJ2534SettingsSaveAs2.Name = "btnJ2534SettingsSaveAs2";
            this.btnJ2534SettingsSaveAs2.Size = new System.Drawing.Size(67, 21);
            this.btnJ2534SettingsSaveAs2.TabIndex = 59;
            this.btnJ2534SettingsSaveAs2.Text = "Save as...";
            this.btnJ2534SettingsSaveAs2.UseVisualStyleBackColor = true;
            this.btnJ2534SettingsSaveAs2.Click += new System.EventHandler(this.btnJ2534SettingsSaveAs2_Click);
            // 
            // txtJ2534InitBytes2
            // 
            this.txtJ2534InitBytes2.Location = new System.Drawing.Point(84, 139);
            this.txtJ2534InitBytes2.Name = "txtJ2534InitBytes2";
            this.txtJ2534InitBytes2.Size = new System.Drawing.Size(118, 20);
            this.txtJ2534InitBytes2.TabIndex = 58;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(8, 141);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(52, 13);
            this.label26.TabIndex = 57;
            this.label26.Text = "Init bytes:";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(8, 117);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(24, 13);
            this.label27.TabIndex = 56;
            this.label27.Text = "Init:";
            // 
            // comboJ2534Init2
            // 
            this.comboJ2534Init2.FormattingEnabled = true;
            this.comboJ2534Init2.Location = new System.Drawing.Point(84, 114);
            this.comboJ2534Init2.Name = "comboJ2534Init2";
            this.comboJ2534Init2.Size = new System.Drawing.Size(118, 21);
            this.comboJ2534Init2.TabIndex = 55;
            this.comboJ2534Init2.SelectedIndexChanged += new System.EventHandler(this.comboJ2534Init2_SelectedIndexChanged);
            // 
            // txtJ2534SetPins2
            // 
            this.txtJ2534SetPins2.Location = new System.Drawing.Point(84, 90);
            this.txtJ2534SetPins2.Name = "txtJ2534SetPins2";
            this.txtJ2534SetPins2.Size = new System.Drawing.Size(118, 20);
            this.txtJ2534SetPins2.TabIndex = 54;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(8, 92);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(48, 13);
            this.label30.TabIndex = 53;
            this.label30.Text = "Set pins:";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(8, 68);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(72, 13);
            this.label31.TabIndex = 49;
            this.label31.Text = "Connectflags:";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(8, 18);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(49, 13);
            this.label32.TabIndex = 46;
            this.label32.Text = "Protocol:";
            // 
            // comboJ2534Baudrate2
            // 
            this.comboJ2534Baudrate2.FormattingEnabled = true;
            this.comboJ2534Baudrate2.Location = new System.Drawing.Point(84, 40);
            this.comboJ2534Baudrate2.Name = "comboJ2534Baudrate2";
            this.comboJ2534Baudrate2.Size = new System.Drawing.Size(118, 21);
            this.comboJ2534Baudrate2.TabIndex = 48;
            // 
            // comboJ2534Protocol2
            // 
            this.comboJ2534Protocol2.FormattingEnabled = true;
            this.comboJ2534Protocol2.Location = new System.Drawing.Point(84, 15);
            this.comboJ2534Protocol2.Name = "comboJ2534Protocol2";
            this.comboJ2534Protocol2.Size = new System.Drawing.Size(118, 21);
            this.comboJ2534Protocol2.TabIndex = 45;
            this.comboJ2534Protocol2.SelectedIndexChanged += new System.EventHandler(this.comboJ2534Protocol2_SelectedIndexChanged);
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(8, 43);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(53, 13);
            this.label33.TabIndex = 47;
            this.label33.Text = "Baudrate:";
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.chkJconsoleDevTimestamps);
            this.groupBox8.Controls.Add(this.chkJconsoleUsebuffer);
            this.groupBox8.Controls.Add(this.chkJConsoleTimestamps);
            this.groupBox8.Controls.Add(this.chkJConsoleToFile);
            this.groupBox8.Controls.Add(this.chkJconsoleToScreen);
            this.groupBox8.Location = new System.Drawing.Point(317, 11);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(128, 84);
            this.groupBox8.TabIndex = 53;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Destination";
            // 
            // chkJconsoleDevTimestamps
            // 
            this.chkJconsoleDevTimestamps.AutoSize = true;
            this.chkJconsoleDevTimestamps.Location = new System.Drawing.Point(11, 65);
            this.chkJconsoleDevTimestamps.Name = "chkJconsoleDevTimestamps";
            this.chkJconsoleDevTimestamps.Size = new System.Drawing.Size(115, 17);
            this.chkJconsoleDevTimestamps.TabIndex = 39;
            this.chkJconsoleDevTimestamps.Text = "Device timestamps";
            this.chkJconsoleDevTimestamps.UseVisualStyleBackColor = true;
            this.chkJconsoleDevTimestamps.CheckedChanged += new System.EventHandler(this.chkJconsoleDevTimestamps_CheckedChanged);
            // 
            // chkJconsoleUsebuffer
            // 
            this.chkJconsoleUsebuffer.AutoSize = true;
            this.chkJconsoleUsebuffer.Location = new System.Drawing.Point(11, 32);
            this.chkJconsoleUsebuffer.Name = "chkJconsoleUsebuffer";
            this.chkJconsoleUsebuffer.Size = new System.Drawing.Size(66, 17);
            this.chkJconsoleUsebuffer.TabIndex = 2;
            this.chkJconsoleUsebuffer.Text = "Buffered";
            this.chkJconsoleUsebuffer.UseVisualStyleBackColor = true;
            this.chkJconsoleUsebuffer.CheckedChanged += new System.EventHandler(this.chkJconsoleUsebuffer_CheckedChanged);
            // 
            // chkJConsoleTimestamps
            // 
            this.chkJConsoleTimestamps.AutoSize = true;
            this.chkJConsoleTimestamps.Location = new System.Drawing.Point(11, 49);
            this.chkJConsoleTimestamps.Name = "chkJConsoleTimestamps";
            this.chkJConsoleTimestamps.Size = new System.Drawing.Size(82, 17);
            this.chkJConsoleTimestamps.TabIndex = 38;
            this.chkJConsoleTimestamps.Text = "Timestamps";
            this.chkJConsoleTimestamps.UseVisualStyleBackColor = true;
            this.chkJConsoleTimestamps.CheckedChanged += new System.EventHandler(this.chkJConsoleTimestamps_CheckedChanged);
            // 
            // chkJConsoleToFile
            // 
            this.chkJConsoleToFile.AutoSize = true;
            this.chkJConsoleToFile.Location = new System.Drawing.Point(76, 16);
            this.chkJConsoleToFile.Name = "chkJConsoleToFile";
            this.chkJConsoleToFile.Size = new System.Drawing.Size(42, 17);
            this.chkJConsoleToFile.TabIndex = 1;
            this.chkJConsoleToFile.Text = "File";
            this.chkJConsoleToFile.UseVisualStyleBackColor = true;
            this.chkJConsoleToFile.CheckedChanged += new System.EventHandler(this.chkJConsoleToFile_CheckedChanged);
            // 
            // chkJconsoleToScreen
            // 
            this.chkJconsoleToScreen.AutoSize = true;
            this.chkJconsoleToScreen.Checked = true;
            this.chkJconsoleToScreen.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkJconsoleToScreen.Location = new System.Drawing.Point(11, 16);
            this.chkJconsoleToScreen.Name = "chkJconsoleToScreen";
            this.chkJconsoleToScreen.Size = new System.Drawing.Size(60, 17);
            this.chkJconsoleToScreen.TabIndex = 0;
            this.chkJconsoleToScreen.Text = "Screen";
            this.chkJconsoleToScreen.UseVisualStyleBackColor = true;
            this.chkJconsoleToScreen.CheckedChanged += new System.EventHandler(this.chkJconsoleToScreen_CheckedChanged);
            // 
            // groupJ2534Options
            // 
            this.groupJ2534Options.Controls.Add(this.btnJconsoleConfigs);
            this.groupJ2534Options.Controls.Add(this.btnJ2534ConnectFlags);
            this.groupJ2534Options.Controls.Add(this.txtJ2534ConnectFlags);
            this.groupJ2534Options.Controls.Add(this.btnLoadProtocols);
            this.groupJ2534Options.Controls.Add(this.btnJconsoleEditFilters);
            this.groupJ2534Options.Controls.Add(this.btnSaveProtocols);
            this.groupJ2534Options.Controls.Add(this.btnCanFilters);
            this.groupJ2534Options.Controls.Add(this.btnJconsoleApplyFilters);
            this.groupJ2534Options.Controls.Add(this.btnJConsoleReset);
            this.groupJ2534Options.Controls.Add(this.labelJconsoleFilters);
            this.groupJ2534Options.Controls.Add(this.txtJConsoleConfigs);
            this.groupJ2534Options.Controls.Add(this.btnJConsoleConnect);
            this.groupJ2534Options.Controls.Add(this.label28);
            this.groupJ2534Options.Controls.Add(this.numJ2534PeriodicMsgInterval);
            this.groupJ2534Options.Controls.Add(this.label19);
            this.groupJ2534Options.Controls.Add(this.txtJ2534PeriodicMsg);
            this.groupJ2534Options.Controls.Add(this.label18);
            this.groupJ2534Options.Controls.Add(this.btnJ2534SettingsLoad);
            this.groupJ2534Options.Controls.Add(this.btnJ2534SettingsSaveAs);
            this.groupJ2534Options.Controls.Add(this.txtJ2534InitBytes);
            this.groupJ2534Options.Controls.Add(this.label17);
            this.groupJ2534Options.Controls.Add(this.label16);
            this.groupJ2534Options.Controls.Add(this.comboJ2534Init);
            this.groupJ2534Options.Controls.Add(this.txtJ2534SetPins);
            this.groupJ2534Options.Controls.Add(this.label15);
            this.groupJ2534Options.Controls.Add(this.label13);
            this.groupJ2534Options.Controls.Add(this.label11);
            this.groupJ2534Options.Controls.Add(this.comboJ2534Baudrate);
            this.groupJ2534Options.Controls.Add(this.comboJ2534Protocol);
            this.groupJ2534Options.Controls.Add(this.label12);
            this.groupJ2534Options.Location = new System.Drawing.Point(9, 101);
            this.groupJ2534Options.Name = "groupJ2534Options";
            this.groupJ2534Options.Size = new System.Drawing.Size(222, 376);
            this.groupJ2534Options.TabIndex = 50;
            this.groupJ2534Options.TabStop = false;
            this.groupJ2534Options.Text = "Protocol 1";
            // 
            // btnJconsoleConfigs
            // 
            this.btnJconsoleConfigs.Location = new System.Drawing.Point(11, 260);
            this.btnJconsoleConfigs.Name = "btnJconsoleConfigs";
            this.btnJconsoleConfigs.Size = new System.Drawing.Size(43, 20);
            this.btnJconsoleConfigs.TabIndex = 78;
            this.btnJconsoleConfigs.Text = "Edit";
            this.btnJconsoleConfigs.UseVisualStyleBackColor = true;
            this.btnJconsoleConfigs.Click += new System.EventHandler(this.btnJconsoleConfigs_Click);
            // 
            // btnJ2534ConnectFlags
            // 
            this.btnJ2534ConnectFlags.Location = new System.Drawing.Point(191, 67);
            this.btnJ2534ConnectFlags.Name = "btnJ2534ConnectFlags";
            this.btnJ2534ConnectFlags.Size = new System.Drawing.Size(20, 20);
            this.btnJ2534ConnectFlags.TabIndex = 77;
            this.btnJ2534ConnectFlags.Text = ">";
            this.btnJ2534ConnectFlags.UseVisualStyleBackColor = true;
            this.btnJ2534ConnectFlags.Click += new System.EventHandler(this.btnJ2534ConnectFlags_Click);
            // 
            // txtJ2534ConnectFlags
            // 
            this.txtJ2534ConnectFlags.Location = new System.Drawing.Point(84, 66);
            this.txtJ2534ConnectFlags.Name = "txtJ2534ConnectFlags";
            this.txtJ2534ConnectFlags.Size = new System.Drawing.Size(104, 20);
            this.txtJ2534ConnectFlags.TabIndex = 76;
            // 
            // btnLoadProtocols
            // 
            this.btnLoadProtocols.Location = new System.Drawing.Point(96, 345);
            this.btnLoadProtocols.Name = "btnLoadProtocols";
            this.btnLoadProtocols.Size = new System.Drawing.Size(73, 23);
            this.btnLoadProtocols.TabIndex = 55;
            this.btnLoadProtocols.Text = "Load both";
            this.btnLoadProtocols.UseVisualStyleBackColor = true;
            this.btnLoadProtocols.Click += new System.EventHandler(this.btnLoadProtocols_Click);
            // 
            // btnJconsoleEditFilters
            // 
            this.btnJconsoleEditFilters.Location = new System.Drawing.Point(85, 216);
            this.btnJconsoleEditFilters.Name = "btnJconsoleEditFilters";
            this.btnJconsoleEditFilters.Size = new System.Drawing.Size(62, 21);
            this.btnJconsoleEditFilters.TabIndex = 75;
            this.btnJconsoleEditFilters.Text = "Edit";
            this.btnJconsoleEditFilters.UseVisualStyleBackColor = true;
            this.btnJconsoleEditFilters.Click += new System.EventHandler(this.btnJconsoleEditFilters_Click);
            // 
            // btnSaveProtocols
            // 
            this.btnSaveProtocols.Location = new System.Drawing.Point(6, 345);
            this.btnSaveProtocols.Name = "btnSaveProtocols";
            this.btnSaveProtocols.Size = new System.Drawing.Size(84, 23);
            this.btnSaveProtocols.TabIndex = 54;
            this.btnSaveProtocols.Text = "Save both";
            this.btnSaveProtocols.UseVisualStyleBackColor = true;
            this.btnSaveProtocols.Click += new System.EventHandler(this.btnSaveProtocols_Click);
            // 
            // btnCanFilters
            // 
            this.btnCanFilters.Location = new System.Drawing.Point(147, 318);
            this.btnCanFilters.Name = "btnCanFilters";
            this.btnCanFilters.Size = new System.Drawing.Size(64, 21);
            this.btnCanFilters.TabIndex = 74;
            this.btnCanFilters.Text = "Filters";
            this.btnCanFilters.UseVisualStyleBackColor = true;
            this.btnCanFilters.Click += new System.EventHandler(this.btnCanFilters_Click);
            // 
            // btnJconsoleApplyFilters
            // 
            this.btnJconsoleApplyFilters.Location = new System.Drawing.Point(147, 216);
            this.btnJconsoleApplyFilters.Name = "btnJconsoleApplyFilters";
            this.btnJconsoleApplyFilters.Size = new System.Drawing.Size(62, 21);
            this.btnJconsoleApplyFilters.TabIndex = 73;
            this.btnJconsoleApplyFilters.Text = "Apply";
            this.btnJconsoleApplyFilters.UseVisualStyleBackColor = true;
            this.btnJconsoleApplyFilters.Click += new System.EventHandler(this.btnJconsoleConfigFilters_Click);
            // 
            // btnJConsoleReset
            // 
            this.btnJConsoleReset.Location = new System.Drawing.Point(147, 292);
            this.btnJConsoleReset.Name = "btnJConsoleReset";
            this.btnJConsoleReset.Size = new System.Drawing.Size(64, 21);
            this.btnJConsoleReset.TabIndex = 72;
            this.btnJConsoleReset.Text = "Reset";
            this.btnJConsoleReset.UseVisualStyleBackColor = true;
            this.btnJConsoleReset.Click += new System.EventHandler(this.btnJConsoleReset_Click);
            // 
            // labelJconsoleFilters
            // 
            this.labelJconsoleFilters.AutoSize = true;
            this.labelJconsoleFilters.Location = new System.Drawing.Point(7, 218);
            this.labelJconsoleFilters.Name = "labelJconsoleFilters";
            this.labelJconsoleFilters.Size = new System.Drawing.Size(37, 13);
            this.labelJconsoleFilters.TabIndex = 70;
            this.labelJconsoleFilters.Text = "Filters:";
            // 
            // txtJConsoleConfigs
            // 
            this.txtJConsoleConfigs.Location = new System.Drawing.Point(85, 243);
            this.txtJConsoleConfigs.Multiline = true;
            this.txtJConsoleConfigs.Name = "txtJConsoleConfigs";
            this.txtJConsoleConfigs.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtJConsoleConfigs.Size = new System.Drawing.Size(124, 43);
            this.txtJConsoleConfigs.TabIndex = 66;
            this.txtJConsoleConfigs.WordWrap = false;
            // 
            // btnJConsoleConnect
            // 
            this.btnJConsoleConnect.Location = new System.Drawing.Point(6, 318);
            this.btnJConsoleConnect.Name = "btnJConsoleConnect";
            this.btnJConsoleConnect.Size = new System.Drawing.Size(125, 21);
            this.btnJConsoleConnect.TabIndex = 21;
            this.btnJConsoleConnect.Text = "Connect/ Disconnect";
            this.btnJConsoleConnect.UseVisualStyleBackColor = true;
            this.btnJConsoleConnect.Click += new System.EventHandler(this.btnJConsoleConnect_Click);
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(8, 244);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(45, 13);
            this.label28.TabIndex = 65;
            this.label28.Text = "Configs:";
            // 
            // numJ2534PeriodicMsgInterval
            // 
            this.numJ2534PeriodicMsgInterval.Location = new System.Drawing.Point(84, 190);
            this.numJ2534PeriodicMsgInterval.Margin = new System.Windows.Forms.Padding(2);
            this.numJ2534PeriodicMsgInterval.Maximum = new decimal(new int[] {
            65000,
            0,
            0,
            0});
            this.numJ2534PeriodicMsgInterval.Name = "numJ2534PeriodicMsgInterval";
            this.numJ2534PeriodicMsgInterval.Size = new System.Drawing.Size(127, 20);
            this.numJ2534PeriodicMsgInterval.TabIndex = 64;
            this.numJ2534PeriodicMsgInterval.Value = new decimal(new int[] {
            3000,
            0,
            0,
            0});
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(8, 192);
            this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(67, 13);
            this.label19.TabIndex = 63;
            this.label19.Text = "Interval: (ms)";
            // 
            // txtJ2534PeriodicMsg
            // 
            this.txtJ2534PeriodicMsg.Location = new System.Drawing.Point(84, 164);
            this.txtJ2534PeriodicMsg.Margin = new System.Windows.Forms.Padding(2);
            this.txtJ2534PeriodicMsg.Name = "txtJ2534PeriodicMsg";
            this.txtJ2534PeriodicMsg.Size = new System.Drawing.Size(127, 20);
            this.txtJ2534PeriodicMsg.TabIndex = 62;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(8, 166);
            this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(70, 13);
            this.label18.TabIndex = 61;
            this.label18.Text = "Periodic msg:";
            // 
            // btnJ2534SettingsLoad
            // 
            this.btnJ2534SettingsLoad.Location = new System.Drawing.Point(79, 292);
            this.btnJ2534SettingsLoad.Margin = new System.Windows.Forms.Padding(2);
            this.btnJ2534SettingsLoad.Name = "btnJ2534SettingsLoad";
            this.btnJ2534SettingsLoad.Size = new System.Drawing.Size(64, 21);
            this.btnJ2534SettingsLoad.TabIndex = 60;
            this.btnJ2534SettingsLoad.Text = "Load...";
            this.btnJ2534SettingsLoad.UseVisualStyleBackColor = true;
            this.btnJ2534SettingsLoad.Click += new System.EventHandler(this.btnJ2534SettingsLoad_Click);
            // 
            // btnJ2534SettingsSaveAs
            // 
            this.btnJ2534SettingsSaveAs.Location = new System.Drawing.Point(7, 292);
            this.btnJ2534SettingsSaveAs.Margin = new System.Windows.Forms.Padding(2);
            this.btnJ2534SettingsSaveAs.Name = "btnJ2534SettingsSaveAs";
            this.btnJ2534SettingsSaveAs.Size = new System.Drawing.Size(67, 21);
            this.btnJ2534SettingsSaveAs.TabIndex = 59;
            this.btnJ2534SettingsSaveAs.Text = "Save as...";
            this.btnJ2534SettingsSaveAs.UseVisualStyleBackColor = true;
            this.btnJ2534SettingsSaveAs.Click += new System.EventHandler(this.btnJ2534SettingsSaveAs_Click);
            // 
            // txtJ2534InitBytes
            // 
            this.txtJ2534InitBytes.Location = new System.Drawing.Point(84, 139);
            this.txtJ2534InitBytes.Name = "txtJ2534InitBytes";
            this.txtJ2534InitBytes.Size = new System.Drawing.Size(127, 20);
            this.txtJ2534InitBytes.TabIndex = 58;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(8, 141);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(52, 13);
            this.label17.TabIndex = 57;
            this.label17.Text = "Init bytes:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(8, 117);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(24, 13);
            this.label16.TabIndex = 56;
            this.label16.Text = "Init:";
            // 
            // comboJ2534Init
            // 
            this.comboJ2534Init.FormattingEnabled = true;
            this.comboJ2534Init.Location = new System.Drawing.Point(84, 114);
            this.comboJ2534Init.Name = "comboJ2534Init";
            this.comboJ2534Init.Size = new System.Drawing.Size(127, 21);
            this.comboJ2534Init.TabIndex = 55;
            this.comboJ2534Init.SelectedIndexChanged += new System.EventHandler(this.comboJ2534Init_SelectedIndexChanged);
            // 
            // txtJ2534SetPins
            // 
            this.txtJ2534SetPins.Location = new System.Drawing.Point(84, 90);
            this.txtJ2534SetPins.Name = "txtJ2534SetPins";
            this.txtJ2534SetPins.Size = new System.Drawing.Size(127, 20);
            this.txtJ2534SetPins.TabIndex = 54;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(8, 92);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(48, 13);
            this.label15.TabIndex = 53;
            this.label15.Text = "Set pins:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(8, 68);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(72, 13);
            this.label13.TabIndex = 49;
            this.label13.Text = "Connectflags:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(8, 18);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(49, 13);
            this.label11.TabIndex = 46;
            this.label11.Text = "Protocol:";
            // 
            // comboJ2534Baudrate
            // 
            this.comboJ2534Baudrate.FormattingEnabled = true;
            this.comboJ2534Baudrate.Location = new System.Drawing.Point(84, 40);
            this.comboJ2534Baudrate.Name = "comboJ2534Baudrate";
            this.comboJ2534Baudrate.Size = new System.Drawing.Size(127, 21);
            this.comboJ2534Baudrate.TabIndex = 48;
            // 
            // comboJ2534Protocol
            // 
            this.comboJ2534Protocol.FormattingEnabled = true;
            this.comboJ2534Protocol.Location = new System.Drawing.Point(84, 15);
            this.comboJ2534Protocol.Name = "comboJ2534Protocol";
            this.comboJ2534Protocol.Size = new System.Drawing.Size(127, 21);
            this.comboJ2534Protocol.TabIndex = 45;
            this.comboJ2534Protocol.SelectedIndexChanged += new System.EventHandler(this.comboJ2534Protocol_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(8, 43);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(53, 13);
            this.label12.TabIndex = 47;
            this.label12.Text = "Baudrate:";
            // 
            // chkShowJconsoleSettings
            // 
            this.chkShowJconsoleSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkShowJconsoleSettings.AutoSize = true;
            this.chkShowJconsoleSettings.Checked = true;
            this.chkShowJconsoleSettings.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowJconsoleSettings.Location = new System.Drawing.Point(10, 452);
            this.chkShowJconsoleSettings.Name = "chkShowJconsoleSettings";
            this.chkShowJconsoleSettings.Size = new System.Drawing.Size(92, 17);
            this.chkShowJconsoleSettings.TabIndex = 55;
            this.chkShowJconsoleSettings.Text = "Show settings";
            this.chkShowJconsoleSettings.UseVisualStyleBackColor = true;
            this.chkShowJconsoleSettings.CheckedChanged += new System.EventHandler(this.chkShowJconsoleSettings_CheckedChanged);
            // 
            // richJConsole
            // 
            this.richJConsole.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richJConsole.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richJConsole.HideSelection = false;
            this.richJConsole.Location = new System.Drawing.Point(3, 3);
            this.richJConsole.Name = "richJConsole";
            this.richJConsole.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.richJConsole.Size = new System.Drawing.Size(535, 392);
            this.richJConsole.TabIndex = 3;
            this.richJConsole.Text = "";
            this.richJConsole.WordWrap = false;
            // 
            // vScrollBarJConsole
            // 
            this.vScrollBarJConsole.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vScrollBarJConsole.LargeChange = 1;
            this.vScrollBarJConsole.Location = new System.Drawing.Point(541, 3);
            this.vScrollBarJConsole.Name = "vScrollBarJConsole";
            this.vScrollBarJConsole.Size = new System.Drawing.Size(19, 392);
            this.vScrollBarJConsole.TabIndex = 54;
            this.vScrollBarJConsole.Scroll += new System.Windows.Forms.ScrollEventHandler(this.vScrollBarJConsole_Scroll);
            // 
            // txtJConsoleSend
            // 
            this.txtJConsoleSend.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtJConsoleSend.Location = new System.Drawing.Point(2, 399);
            this.txtJConsoleSend.Margin = new System.Windows.Forms.Padding(2);
            this.txtJConsoleSend.Name = "txtJConsoleSend";
            this.txtJConsoleSend.Size = new System.Drawing.Size(535, 20);
            this.txtJConsoleSend.TabIndex = 0;
            this.txtJConsoleSend.TextChanged += new System.EventHandler(this.txtJConsoleSend_TextChanged);
            // 
            // btnJConsoleUploadScript
            // 
            this.btnJConsoleUploadScript.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnJConsoleUploadScript.Location = new System.Drawing.Point(10, 423);
            this.btnJConsoleUploadScript.Name = "btnJConsoleUploadScript";
            this.btnJConsoleUploadScript.Size = new System.Drawing.Size(82, 24);
            this.btnJConsoleUploadScript.TabIndex = 0;
            this.btnJConsoleUploadScript.Text = "Upload script";
            this.btnJConsoleUploadScript.UseVisualStyleBackColor = true;
            this.btnJConsoleUploadScript.Click += new System.EventHandler(this.btnJConsoleUploadScript_Click);
            // 
            // btnJconsoleStopScript
            // 
            this.btnJconsoleStopScript.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnJconsoleStopScript.Enabled = false;
            this.btnJconsoleStopScript.Location = new System.Drawing.Point(98, 424);
            this.btnJconsoleStopScript.Name = "btnJconsoleStopScript";
            this.btnJconsoleStopScript.Size = new System.Drawing.Size(81, 23);
            this.btnJconsoleStopScript.TabIndex = 46;
            this.btnJconsoleStopScript.Text = "Stop Script";
            this.btnJconsoleStopScript.UseVisualStyleBackColor = true;
            this.btnJconsoleStopScript.Click += new System.EventHandler(this.btnStopJScript_Click);
            // 
            // numJConsoleScriptDelay
            // 
            this.numJConsoleScriptDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numJConsoleScriptDelay.Location = new System.Drawing.Point(316, 435);
            this.numJConsoleScriptDelay.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numJConsoleScriptDelay.Name = "numJConsoleScriptDelay";
            this.numJConsoleScriptDelay.Size = new System.Drawing.Size(51, 20);
            this.numJConsoleScriptDelay.TabIndex = 40;
            this.numJConsoleScriptDelay.ValueChanged += new System.EventHandler(this.numJConsoleScriptDelay_ValueChanged);
            // 
            // label20
            // 
            this.label20.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(226, 437);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(84, 13);
            this.label20.TabIndex = 41;
            this.label20.Text = "Script delay (ms)";
            // 
            // groupJConsoleProto
            // 
            this.groupJConsoleProto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupJConsoleProto.Controls.Add(this.radioJConsoleProto2);
            this.groupJConsoleProto.Controls.Add(this.radioJConsoleProto1);
            this.groupJConsoleProto.Enabled = false;
            this.groupJConsoleProto.Location = new System.Drawing.Point(384, 423);
            this.groupJConsoleProto.Name = "groupJConsoleProto";
            this.groupJConsoleProto.Size = new System.Drawing.Size(94, 43);
            this.groupJConsoleProto.TabIndex = 47;
            this.groupJConsoleProto.TabStop = false;
            // 
            // radioJConsoleProto2
            // 
            this.radioJConsoleProto2.AutoSize = true;
            this.radioJConsoleProto2.Location = new System.Drawing.Point(6, 24);
            this.radioJConsoleProto2.Name = "radioJConsoleProto2";
            this.radioJConsoleProto2.Size = new System.Drawing.Size(73, 17);
            this.radioJConsoleProto2.TabIndex = 1;
            this.radioJConsoleProto2.TabStop = true;
            this.radioJConsoleProto2.Text = "Protocol 2";
            this.radioJConsoleProto2.UseVisualStyleBackColor = true;
            this.radioJConsoleProto2.CheckedChanged += new System.EventHandler(this.radioJConsoleProto2_CheckedChanged);
            // 
            // radioJConsoleProto1
            // 
            this.radioJConsoleProto1.AutoSize = true;
            this.radioJConsoleProto1.Checked = true;
            this.radioJConsoleProto1.Location = new System.Drawing.Point(6, 7);
            this.radioJConsoleProto1.Name = "radioJConsoleProto1";
            this.radioJConsoleProto1.Size = new System.Drawing.Size(73, 17);
            this.radioJConsoleProto1.TabIndex = 0;
            this.radioJConsoleProto1.TabStop = true;
            this.radioJConsoleProto1.Text = "Protocol 1";
            this.radioJConsoleProto1.UseVisualStyleBackColor = true;
            this.radioJConsoleProto1.CheckedChanged += new System.EventHandler(this.radioJConsoleProto1_CheckedChanged);
            // 
            // tabAlgo
            // 
            this.tabAlgo.Controls.Add(this.groupBox5);
            this.tabAlgo.Controls.Add(this.txtAlgoTest);
            this.tabAlgo.ImageKey = "tab_algotest_32.png";
            this.tabAlgo.Location = new System.Drawing.Point(4, 22);
            this.tabAlgo.Name = "tabAlgo";
            this.tabAlgo.Size = new System.Drawing.Size(1074, 471);
            this.tabAlgo.TabIndex = 8;
            this.tabAlgo.Text = "Algo";
            this.tabAlgo.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.radioFindNgc4);
            this.groupBox5.Controls.Add(this.radioFindSbec);
            this.groupBox5.Controls.Add(this.chkEecvSecondKey);
            this.groupBox5.Controls.Add(this.radioEecv);
            this.groupBox5.Controls.Add(this.txtAlgoRange);
            this.groupBox5.Controls.Add(this.label38);
            this.groupBox5.Controls.Add(this.radioFindAlgo);
            this.groupBox5.Controls.Add(this.btnAlgoTest);
            this.groupBox5.Controls.Add(this.txtAlgo);
            this.groupBox5.Controls.Add(this.labelAlgo);
            this.groupBox5.Controls.Add(this.radioFindAllKeys);
            this.groupBox5.Controls.Add(this.txtSeed);
            this.groupBox5.Controls.Add(this.radioFindKey);
            this.groupBox5.Controls.Add(this.labelSeed);
            this.groupBox5.Location = new System.Drawing.Point(3, 3);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(167, 357);
            this.groupBox5.TabIndex = 9;
            this.groupBox5.TabStop = false;
            this.groupBox5.Enter += new System.EventHandler(this.groupBox5_Enter);
            // 
            // radioFindNgc4
            // 
            this.radioFindNgc4.AutoSize = true;
            this.radioFindNgc4.Location = new System.Drawing.Point(6, 159);
            this.radioFindNgc4.Name = "radioFindNgc4";
            this.radioFindNgc4.Size = new System.Drawing.Size(97, 17);
            this.radioFindNgc4.TabIndex = 11;
            this.radioFindNgc4.TabStop = true;
            this.radioFindNgc4.Text = "Find NGC4 key";
            this.radioFindNgc4.UseVisualStyleBackColor = true;
            this.radioFindNgc4.Visible = false;
            // 
            // radioFindSbec
            // 
            this.radioFindSbec.AutoSize = true;
            this.radioFindSbec.Location = new System.Drawing.Point(6, 136);
            this.radioFindSbec.Name = "radioFindSbec";
            this.radioFindSbec.Size = new System.Drawing.Size(91, 17);
            this.radioFindSbec.TabIndex = 10;
            this.radioFindSbec.TabStop = true;
            this.radioFindSbec.Text = "Find sbec key";
            this.radioFindSbec.UseVisualStyleBackColor = true;
            this.radioFindSbec.Visible = false;
            // 
            // chkEecvSecondKey
            // 
            this.chkEecvSecondKey.AutoSize = true;
            this.chkEecvSecondKey.Enabled = false;
            this.chkEecvSecondKey.Location = new System.Drawing.Point(28, 113);
            this.chkEecvSecondKey.Name = "chkEecvSecondKey";
            this.chkEecvSecondKey.Size = new System.Drawing.Size(64, 17);
            this.chkEecvSecondKey.TabIndex = 9;
            this.chkEecvSecondKey.Text = "2nd key";
            this.chkEecvSecondKey.UseVisualStyleBackColor = true;
            // 
            // radioEecv
            // 
            this.radioEecv.AutoSize = true;
            this.radioEecv.Location = new System.Drawing.Point(6, 88);
            this.radioEecv.Name = "radioEecv";
            this.radioEecv.Size = new System.Drawing.Size(99, 17);
            this.radioEecv.TabIndex = 8;
            this.radioEecv.TabStop = true;
            this.radioEecv.Text = "Find EEC-V key";
            this.radioEecv.UseVisualStyleBackColor = true;
            this.radioEecv.CheckedChanged += new System.EventHandler(this.radioEecv_CheckedChanged);
            // 
            // txtAlgoRange
            // 
            this.txtAlgoRange.Enabled = false;
            this.txtAlgoRange.Location = new System.Drawing.Point(77, 242);
            this.txtAlgoRange.Name = "txtAlgoRange";
            this.txtAlgoRange.Size = new System.Drawing.Size(84, 20);
            this.txtAlgoRange.TabIndex = 7;
            this.txtAlgoRange.Text = "0-300";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(10, 244);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(61, 13);
            this.label38.TabIndex = 6;
            this.label38.Text = "Algo range:";
            // 
            // radioFindAlgo
            // 
            this.radioFindAlgo.AutoSize = true;
            this.radioFindAlgo.Location = new System.Drawing.Point(6, 65);
            this.radioFindAlgo.Name = "radioFindAlgo";
            this.radioFindAlgo.Size = new System.Drawing.Size(68, 17);
            this.radioFindAlgo.TabIndex = 2;
            this.radioFindAlgo.Text = "Find algo";
            this.radioFindAlgo.UseVisualStyleBackColor = true;
            this.radioFindAlgo.CheckedChanged += new System.EventHandler(this.radioFindAlgo_CheckedChanged);
            // 
            // btnAlgoTest
            // 
            this.btnAlgoTest.Location = new System.Drawing.Point(77, 319);
            this.btnAlgoTest.Name = "btnAlgoTest";
            this.btnAlgoTest.Size = new System.Drawing.Size(82, 24);
            this.btnAlgoTest.TabIndex = 5;
            this.btnAlgoTest.Text = "Go";
            this.btnAlgoTest.UseVisualStyleBackColor = true;
            this.btnAlgoTest.Click += new System.EventHandler(this.btnAlgoTest_Click);
            // 
            // txtAlgo
            // 
            this.txtAlgo.Location = new System.Drawing.Point(77, 294);
            this.txtAlgo.Name = "txtAlgo";
            this.txtAlgo.Size = new System.Drawing.Size(82, 20);
            this.txtAlgo.TabIndex = 2;
            // 
            // labelAlgo
            // 
            this.labelAlgo.AutoSize = true;
            this.labelAlgo.Location = new System.Drawing.Point(9, 297);
            this.labelAlgo.Name = "labelAlgo";
            this.labelAlgo.Size = new System.Drawing.Size(31, 13);
            this.labelAlgo.TabIndex = 0;
            this.labelAlgo.Text = "Algo:";
            // 
            // radioFindAllKeys
            // 
            this.radioFindAllKeys.AutoSize = true;
            this.radioFindAllKeys.Location = new System.Drawing.Point(6, 42);
            this.radioFindAllKeys.Name = "radioFindAllKeys";
            this.radioFindAllKeys.Size = new System.Drawing.Size(83, 17);
            this.radioFindAllKeys.TabIndex = 1;
            this.radioFindAllKeys.Text = "Find all keys";
            this.radioFindAllKeys.UseVisualStyleBackColor = true;
            this.radioFindAllKeys.CheckedChanged += new System.EventHandler(this.radioFindAllKeys_CheckedChanged);
            // 
            // txtSeed
            // 
            this.txtSeed.Location = new System.Drawing.Point(77, 268);
            this.txtSeed.Name = "txtSeed";
            this.txtSeed.Size = new System.Drawing.Size(82, 20);
            this.txtSeed.TabIndex = 3;
            // 
            // radioFindKey
            // 
            this.radioFindKey.AutoSize = true;
            this.radioFindKey.Checked = true;
            this.radioFindKey.Location = new System.Drawing.Point(6, 19);
            this.radioFindKey.Name = "radioFindKey";
            this.radioFindKey.Size = new System.Drawing.Size(66, 17);
            this.radioFindKey.TabIndex = 0;
            this.radioFindKey.TabStop = true;
            this.radioFindKey.Text = "Find Key";
            this.radioFindKey.UseVisualStyleBackColor = true;
            this.radioFindKey.CheckedChanged += new System.EventHandler(this.radioFindKey_CheckedChanged);
            // 
            // labelSeed
            // 
            this.labelSeed.AutoSize = true;
            this.labelSeed.Location = new System.Drawing.Point(10, 271);
            this.labelSeed.Name = "labelSeed";
            this.labelSeed.Size = new System.Drawing.Size(35, 13);
            this.labelSeed.TabIndex = 1;
            this.labelSeed.Text = "Seed:";
            // 
            // txtAlgoTest
            // 
            this.txtAlgoTest.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAlgoTest.HideSelection = false;
            this.txtAlgoTest.Location = new System.Drawing.Point(176, 3);
            this.txtAlgoTest.Multiline = true;
            this.txtAlgoTest.Name = "txtAlgoTest";
            this.txtAlgoTest.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAlgoTest.Size = new System.Drawing.Size(895, 468);
            this.txtAlgoTest.TabIndex = 4;
            // 
            // tabDevices
            // 
            this.tabDevices.Controls.Add(this.dataGridCANDevices);
            this.tabDevices.ImageKey = "tab_devices_32.png";
            this.tabDevices.Location = new System.Drawing.Point(4, 22);
            this.tabDevices.Name = "tabDevices";
            this.tabDevices.Size = new System.Drawing.Size(1074, 471);
            this.tabDevices.TabIndex = 9;
            this.tabDevices.Text = "Devices";
            this.tabDevices.UseVisualStyleBackColor = true;
            // 
            // dataGridCANDevices
            // 
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridCANDevices.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dataGridCANDevices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridCANDevices.DefaultCellStyle = dataGridViewCellStyle11;
            this.dataGridCANDevices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridCANDevices.Location = new System.Drawing.Point(0, 0);
            this.dataGridCANDevices.Name = "dataGridCANDevices";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridCANDevices.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dataGridCANDevices.Size = new System.Drawing.Size(1074, 471);
            this.dataGridCANDevices.TabIndex = 0;
            // 
            // imageListButtons
            // 
            this.imageListButtons.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListButtons.ImageStream")));
            this.imageListButtons.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListButtons.Images.SetKeyName(0, "connect_busy_32.png");
            this.imageListButtons.Images.SetKeyName(1, "connect_connected_32.png");
            this.imageListButtons.Images.SetKeyName(2, "connect_disconnected_32.png");
            this.imageListButtons.Images.SetKeyName(3, "log_start_32.png");
            this.imageListButtons.Images.SetKeyName(4, "log_stop_32.png");
            this.imageListButtons.Images.SetKeyName(5, "tab_algo_32.png");
            this.imageListButtons.Images.SetKeyName(6, "tab_algo_selected_32.png");
            this.imageListButtons.Images.SetKeyName(7, "tab_analyzer_32.png");
            this.imageListButtons.Images.SetKeyName(8, "tab_analyzer_selected_32.png");
            this.imageListButtons.Images.SetKeyName(9, "tab_console_32.png");
            this.imageListButtons.Images.SetKeyName(10, "tab_console_selected_32.png");
            this.imageListButtons.Images.SetKeyName(11, "tab_devices_32.png");
            this.imageListButtons.Images.SetKeyName(12, "tab_devices_selected_32.png");
            this.imageListButtons.Images.SetKeyName(13, "tab_dtc_32.png");
            this.imageListButtons.Images.SetKeyName(14, "tab_dtc_selected_32.png");
            this.imageListButtons.Images.SetKeyName(15, "tab_j2534_32.png");
            this.imageListButtons.Images.SetKeyName(16, "tab_j2534_selected_32.png");
            this.imageListButtons.Images.SetKeyName(17, "tab_log_32.png");
            this.imageListButtons.Images.SetKeyName(18, "tab_log_selected_32.png");
            this.imageListButtons.Images.SetKeyName(19, "tab_pideditor_32.png");
            this.imageListButtons.Images.SetKeyName(20, "tab_pideditor_selected_32.png");
            this.imageListButtons.Images.SetKeyName(21, "tab_profile_32.png");
            this.imageListButtons.Images.SetKeyName(22, "tab_profile_selected_32.png");
            this.imageListButtons.Images.SetKeyName(23, "tab_settings_32.png");
            this.imageListButtons.Images.SetKeyName(24, "tab_settings_selected_32.png");
            // 
            // labelProgress
            // 
            this.labelProgress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelProgress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelProgress.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProgress.Location = new System.Drawing.Point(228, 24);
            this.labelProgress.Name = "labelProgress";
            this.labelProgress.Size = new System.Drawing.Size(371, 42);
            this.labelProgress.TabIndex = 22;
            this.labelProgress.Text = "idle";
            // 
            // btnConnect
            // 
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConnect.ImageKey = "connect_disconnected_32.png";
            this.btnConnect.ImageList = this.imageListButtons;
            this.btnConnect.Location = new System.Drawing.Point(3, 24);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(108, 42);
            this.btnConnect.TabIndex = 23;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnStartStop
            // 
            this.btnStartStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartStop.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStartStop.ImageKey = "log_start_32.png";
            this.btnStartStop.ImageList = this.imageListButtons;
            this.btnStartStop.Location = new System.Drawing.Point(117, 24);
            this.btnStartStop.Name = "btnStartStop";
            this.btnStartStop.Size = new System.Drawing.Size(105, 42);
            this.btnStartStop.TabIndex = 5;
            this.btnStartStop.Text = "Start";
            this.btnStartStop.UseVisualStyleBackColor = true;
            this.btnStartStop.Click += new System.EventHandler(this.btnStartStop_Click);
            // 
            // txtResult
            // 
            this.txtResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtResult.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResult.HideSelection = false;
            this.txtResult.Location = new System.Drawing.Point(0, 0);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(1082, 134);
            this.txtResult.TabIndex = 6;
            this.txtResult.Text = "";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.settingsToolStripMenuItem,
            this.actionToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1088, 24);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newProfileToolStripMenuItem,
            this.loadProfileToolStripMenuItem,
            this.saveProfileToolStripMenuItem,
            this.saveProfileAsToolStripMenuItem,
            this.showOldPIDProfileToolStripMenuItem,
            this.toolStripSeparator1,
            this.playbackUPXLogfileToolStripMenuItem,
            this.exportLogDataToCSVToolStripMenuItem,
            this.saveVPWConsoleToolStripMenuItem,
            this.saveJConsoleToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // newProfileToolStripMenuItem
            // 
            this.newProfileToolStripMenuItem.Name = "newProfileToolStripMenuItem";
            this.newProfileToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.newProfileToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.newProfileToolStripMenuItem.Text = "New profile";
            this.newProfileToolStripMenuItem.Click += new System.EventHandler(this.newProfileToolStripMenuItem_Click);
            // 
            // loadProfileToolStripMenuItem
            // 
            this.loadProfileToolStripMenuItem.Name = "loadProfileToolStripMenuItem";
            this.loadProfileToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.loadProfileToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.loadProfileToolStripMenuItem.Text = "Load profile...";
            this.loadProfileToolStripMenuItem.Click += new System.EventHandler(this.loadProfileToolStripMenuItem_Click);
            // 
            // saveProfileToolStripMenuItem
            // 
            this.saveProfileToolStripMenuItem.Name = "saveProfileToolStripMenuItem";
            this.saveProfileToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveProfileToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.saveProfileToolStripMenuItem.Text = "Save profile";
            this.saveProfileToolStripMenuItem.Click += new System.EventHandler(this.saveProfileToolStripMenuItem_Click);
            // 
            // saveProfileAsToolStripMenuItem
            // 
            this.saveProfileAsToolStripMenuItem.Name = "saveProfileAsToolStripMenuItem";
            this.saveProfileAsToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.saveProfileAsToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.saveProfileAsToolStripMenuItem.Text = "Save profile as...";
            this.saveProfileAsToolStripMenuItem.Click += new System.EventHandler(this.saveProfileAsToolStripMenuItem_Click);
            // 
            // showOldPIDProfileToolStripMenuItem
            // 
            this.showOldPIDProfileToolStripMenuItem.Name = "showOldPIDProfileToolStripMenuItem";
            this.showOldPIDProfileToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.showOldPIDProfileToolStripMenuItem.Text = "Import old PID profile...";
            this.showOldPIDProfileToolStripMenuItem.Click += new System.EventHandler(this.showOldPIDProfileToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(227, 6);
            // 
            // playbackUPXLogfileToolStripMenuItem
            // 
            this.playbackUPXLogfileToolStripMenuItem.Name = "playbackUPXLogfileToolStripMenuItem";
            this.playbackUPXLogfileToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.playbackUPXLogfileToolStripMenuItem.Text = "Playback logfile...";
            this.playbackUPXLogfileToolStripMenuItem.Click += new System.EventHandler(this.playbackUPXLogfileToolStripMenuItem_Click);
            // 
            // exportLogDataToCSVToolStripMenuItem
            // 
            this.exportLogDataToCSVToolStripMenuItem.Name = "exportLogDataToCSVToolStripMenuItem";
            this.exportLogDataToCSVToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.exportLogDataToCSVToolStripMenuItem.Text = "Export log data to CSV...";
            this.exportLogDataToCSVToolStripMenuItem.Click += new System.EventHandler(this.exportLogDataToCSVToolStripMenuItem_Click);
            // 
            // saveVPWConsoleToolStripMenuItem
            // 
            this.saveVPWConsoleToolStripMenuItem.Name = "saveVPWConsoleToolStripMenuItem";
            this.saveVPWConsoleToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.saveVPWConsoleToolStripMenuItem.Text = "Save Console...";
            this.saveVPWConsoleToolStripMenuItem.Click += new System.EventHandler(this.saveVPWConsoleToolStripMenuItem_Click);
            // 
            // saveJConsoleToolStripMenuItem
            // 
            this.saveJConsoleToolStripMenuItem.Name = "saveJConsoleToolStripMenuItem";
            this.saveJConsoleToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.saveJConsoleToolStripMenuItem.Text = "Save J-Console...";
            this.saveJConsoleToolStripMenuItem.Click += new System.EventHandler(this.saveJConsoleToolStripMenuItem_Click);
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.modeToolStripMenuItem});
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.settingsToolStripMenuItem.Text = "&Settings";
            // 
            // modeToolStripMenuItem
            // 
            this.modeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.touristToolStripMenuItem,
            this.basicToolStripMenuItem,
            this.advancedToolStripMenuItem});
            this.modeToolStripMenuItem.Name = "modeToolStripMenuItem";
            this.modeToolStripMenuItem.Size = new System.Drawing.Size(105, 22);
            this.modeToolStripMenuItem.Text = "Mode";
            // 
            // touristToolStripMenuItem
            // 
            this.touristToolStripMenuItem.Name = "touristToolStripMenuItem";
            this.touristToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.touristToolStripMenuItem.Text = "Tourist";
            this.touristToolStripMenuItem.Click += new System.EventHandler(this.touristToolStripMenuItem_Click);
            // 
            // basicToolStripMenuItem
            // 
            this.basicToolStripMenuItem.Name = "basicToolStripMenuItem";
            this.basicToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.basicToolStripMenuItem.Text = "Basic";
            this.basicToolStripMenuItem.Click += new System.EventHandler(this.basicToolStripMenuItem_Click);
            // 
            // advancedToolStripMenuItem
            // 
            this.advancedToolStripMenuItem.Name = "advancedToolStripMenuItem";
            this.advancedToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.advancedToolStripMenuItem.Text = "Advanced";
            this.advancedToolStripMenuItem.Click += new System.EventHandler(this.advancedToolStripMenuItem_Click);
            // 
            // actionToolStripMenuItem
            // 
            this.actionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.connectDisconnectToolStripMenuItem,
            this.filterSupportedPidsToolStripMenuItem,
            this.toolStripSeparatorAction,
            this.clearJConsoleDataToolStripMenuItem,
            this.clearVPWConsoleDataToolStripMenuItem,
            this.toolStripSeparator6,
            this.parseBinfileToScriptToolStripMenuItem,
            this.parseLogfileToBinToolStripMenuItem1,
            this.parseVPWConsoleLogToBinToolStripMenuItem,
            this.toolStripSeparator7,
            this.queryCANDevicesToolStripMenuItem,
            this.queryCANDevicesMainConnectionToolStripMenuItem});
            this.actionToolStripMenuItem.Name = "actionToolStripMenuItem";
            this.actionToolStripMenuItem.Size = new System.Drawing.Size(54, 20);
            this.actionToolStripMenuItem.Text = "Action";
            // 
            // connectDisconnectToolStripMenuItem
            // 
            this.connectDisconnectToolStripMenuItem.Name = "connectDisconnectToolStripMenuItem";
            this.connectDisconnectToolStripMenuItem.Size = new System.Drawing.Size(264, 22);
            this.connectDisconnectToolStripMenuItem.Text = "Connect/Disconnect";
            this.connectDisconnectToolStripMenuItem.Click += new System.EventHandler(this.connectDisconnectToolStripMenuItem_Click);
            // 
            // filterSupportedPidsToolStripMenuItem
            // 
            this.filterSupportedPidsToolStripMenuItem.Name = "filterSupportedPidsToolStripMenuItem";
            this.filterSupportedPidsToolStripMenuItem.Size = new System.Drawing.Size(264, 22);
            this.filterSupportedPidsToolStripMenuItem.Text = "Filter PIDs by BIN file...";
            this.filterSupportedPidsToolStripMenuItem.Click += new System.EventHandler(this.filterSupportedPidsToolStripMenuItem_Click);
            // 
            // toolStripSeparatorAction
            // 
            this.toolStripSeparatorAction.Name = "toolStripSeparatorAction";
            this.toolStripSeparatorAction.Size = new System.Drawing.Size(261, 6);
            // 
            // clearJConsoleDataToolStripMenuItem
            // 
            this.clearJConsoleDataToolStripMenuItem.Name = "clearJConsoleDataToolStripMenuItem";
            this.clearJConsoleDataToolStripMenuItem.Size = new System.Drawing.Size(264, 22);
            this.clearJConsoleDataToolStripMenuItem.Text = "Clear J-Console data";
            this.clearJConsoleDataToolStripMenuItem.Click += new System.EventHandler(this.clearJConsoleDataToolStripMenuItem_Click);
            // 
            // clearVPWConsoleDataToolStripMenuItem
            // 
            this.clearVPWConsoleDataToolStripMenuItem.Name = "clearVPWConsoleDataToolStripMenuItem";
            this.clearVPWConsoleDataToolStripMenuItem.Size = new System.Drawing.Size(264, 22);
            this.clearVPWConsoleDataToolStripMenuItem.Text = "Clear VPW-Console data";
            this.clearVPWConsoleDataToolStripMenuItem.Click += new System.EventHandler(this.clearVPWConsoleDataToolStripMenuItem_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(261, 6);
            // 
            // parseBinfileToScriptToolStripMenuItem
            // 
            this.parseBinfileToScriptToolStripMenuItem.Name = "parseBinfileToScriptToolStripMenuItem";
            this.parseBinfileToScriptToolStripMenuItem.Size = new System.Drawing.Size(264, 22);
            this.parseBinfileToScriptToolStripMenuItem.Text = "Parse binfile to script...";
            this.parseBinfileToScriptToolStripMenuItem.Click += new System.EventHandler(this.parseBinfileToScriptToolStripMenuItem_Click);
            // 
            // parseLogfileToBinToolStripMenuItem1
            // 
            this.parseLogfileToBinToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.customizableParserToolStripMenuItem,
            this.parseLogfileToBinToolStripMenuItem,
            this.parseCANLogfileToBinToolStripMenuItem,
            this.parseCANMode36LogfileToBinToolStripMenuItem,
            this.parseCAN23LogfileToBinToolStripMenuItem,
            this.parseCAN78LogfileToBinToolStripMenuItem,
            this.parseKline23LogfileToBinToolStripMenuItem});
            this.parseLogfileToBinToolStripMenuItem1.Name = "parseLogfileToBinToolStripMenuItem1";
            this.parseLogfileToBinToolStripMenuItem1.Size = new System.Drawing.Size(264, 22);
            this.parseLogfileToBinToolStripMenuItem1.Text = "Parse logfile to bin";
            this.parseLogfileToBinToolStripMenuItem1.Click += new System.EventHandler(this.parseLogfileToBinToolStripMenuItem1_Click);
            // 
            // customizableParserToolStripMenuItem
            // 
            this.customizableParserToolStripMenuItem.Name = "customizableParserToolStripMenuItem";
            this.customizableParserToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.customizableParserToolStripMenuItem.Text = "Customizable parser";
            this.customizableParserToolStripMenuItem.Click += new System.EventHandler(this.customizableParserToolStripMenuItem_Click);
            // 
            // parseLogfileToBinToolStripMenuItem
            // 
            this.parseLogfileToBinToolStripMenuItem.Name = "parseLogfileToBinToolStripMenuItem";
            this.parseLogfileToBinToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.parseLogfileToBinToolStripMenuItem.Text = "Parse VPW logfile to bin";
            this.parseLogfileToBinToolStripMenuItem.Click += new System.EventHandler(this.parseLogfileToBinToolStripMenuItem_Click);
            // 
            // parseCANLogfileToBinToolStripMenuItem
            // 
            this.parseCANLogfileToBinToolStripMenuItem.Name = "parseCANLogfileToBinToolStripMenuItem";
            this.parseCANLogfileToBinToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.parseCANLogfileToBinToolStripMenuItem.Text = "Parse CAN logfile to bin";
            this.parseCANLogfileToBinToolStripMenuItem.Click += new System.EventHandler(this.parseCANLogfileToBinToolStripMenuItem_Click);
            // 
            // parseCANMode36LogfileToBinToolStripMenuItem
            // 
            this.parseCANMode36LogfileToBinToolStripMenuItem.Name = "parseCANMode36LogfileToBinToolStripMenuItem";
            this.parseCANMode36LogfileToBinToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.parseCANMode36LogfileToBinToolStripMenuItem.Text = "Parse CAN36 logfile to bin";
            this.parseCANMode36LogfileToBinToolStripMenuItem.Click += new System.EventHandler(this.parseCANMode36LogfileToBinToolStripMenuItem_Click);
            // 
            // parseCAN23LogfileToBinToolStripMenuItem
            // 
            this.parseCAN23LogfileToBinToolStripMenuItem.Name = "parseCAN23LogfileToBinToolStripMenuItem";
            this.parseCAN23LogfileToBinToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.parseCAN23LogfileToBinToolStripMenuItem.Text = "Parse CAN23 logfile to bin";
            this.parseCAN23LogfileToBinToolStripMenuItem.Click += new System.EventHandler(this.parseCAN23LogfileToBinToolStripMenuItem_Click);
            // 
            // parseCAN78LogfileToBinToolStripMenuItem
            // 
            this.parseCAN78LogfileToBinToolStripMenuItem.Name = "parseCAN78LogfileToBinToolStripMenuItem";
            this.parseCAN78LogfileToBinToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.parseCAN78LogfileToBinToolStripMenuItem.Text = "Parse CAN78 logfile to bin";
            this.parseCAN78LogfileToBinToolStripMenuItem.Click += new System.EventHandler(this.parseCAN78LogfileToBinToolStripMenuItem_Click);
            // 
            // parseKline23LogfileToBinToolStripMenuItem
            // 
            this.parseKline23LogfileToBinToolStripMenuItem.Name = "parseKline23LogfileToBinToolStripMenuItem";
            this.parseKline23LogfileToBinToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.parseKline23LogfileToBinToolStripMenuItem.Text = "Parse kline23 logfile to bin";
            this.parseKline23LogfileToBinToolStripMenuItem.Click += new System.EventHandler(this.parseKline23LogfileToBinToolStripMenuItem_Click);
            // 
            // parseVPWConsoleLogToBinToolStripMenuItem
            // 
            this.parseVPWConsoleLogToBinToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.customizableParserToolStripMenuItem1,
            this.parseVPWLogToBinToolStripMenuItem,
            this.parseCANLogToBinToolStripMenuItem,
            this.parseCAN36LogToBinToolStripMenuItem,
            this.parseCAN23LogToBinToolStripMenuItem,
            this.parseCAN78LogToBinToolStripMenuItem,
            this.parseKline23LogToBinToolStripMenuItem});
            this.parseVPWConsoleLogToBinToolStripMenuItem.Name = "parseVPWConsoleLogToBinToolStripMenuItem";
            this.parseVPWConsoleLogToBinToolStripMenuItem.Size = new System.Drawing.Size(264, 22);
            this.parseVPWConsoleLogToBinToolStripMenuItem.Text = "Parse console log to bin";
            // 
            // customizableParserToolStripMenuItem1
            // 
            this.customizableParserToolStripMenuItem1.Name = "customizableParserToolStripMenuItem1";
            this.customizableParserToolStripMenuItem1.Size = new System.Drawing.Size(196, 22);
            this.customizableParserToolStripMenuItem1.Text = "Customizable parser";
            this.customizableParserToolStripMenuItem1.Click += new System.EventHandler(this.customizableParserToolStripMenuItem1_Click);
            // 
            // parseVPWLogToBinToolStripMenuItem
            // 
            this.parseVPWLogToBinToolStripMenuItem.Name = "parseVPWLogToBinToolStripMenuItem";
            this.parseVPWLogToBinToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.parseVPWLogToBinToolStripMenuItem.Text = "Parse VPW log to bin";
            this.parseVPWLogToBinToolStripMenuItem.Click += new System.EventHandler(this.parseVPWLogToBinToolStripMenuItem_Click);
            // 
            // parseCANLogToBinToolStripMenuItem
            // 
            this.parseCANLogToBinToolStripMenuItem.Name = "parseCANLogToBinToolStripMenuItem";
            this.parseCANLogToBinToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.parseCANLogToBinToolStripMenuItem.Text = "Parse CAN log to bin";
            this.parseCANLogToBinToolStripMenuItem.Click += new System.EventHandler(this.parseCANLogToBinToolStripMenuItem_Click);
            // 
            // parseCAN36LogToBinToolStripMenuItem
            // 
            this.parseCAN36LogToBinToolStripMenuItem.Name = "parseCAN36LogToBinToolStripMenuItem";
            this.parseCAN36LogToBinToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.parseCAN36LogToBinToolStripMenuItem.Text = "Parse CAN36 log to bin";
            this.parseCAN36LogToBinToolStripMenuItem.Click += new System.EventHandler(this.parseCAN36LogToBinToolStripMenuItem_Click);
            // 
            // parseCAN23LogToBinToolStripMenuItem
            // 
            this.parseCAN23LogToBinToolStripMenuItem.Name = "parseCAN23LogToBinToolStripMenuItem";
            this.parseCAN23LogToBinToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.parseCAN23LogToBinToolStripMenuItem.Text = "Parse CAN23 log to bin";
            this.parseCAN23LogToBinToolStripMenuItem.Click += new System.EventHandler(this.parseCAN23LogToBinToolStripMenuItem_Click);
            // 
            // parseCAN78LogToBinToolStripMenuItem
            // 
            this.parseCAN78LogToBinToolStripMenuItem.Name = "parseCAN78LogToBinToolStripMenuItem";
            this.parseCAN78LogToBinToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.parseCAN78LogToBinToolStripMenuItem.Text = "Parse CAN78 log to bin";
            this.parseCAN78LogToBinToolStripMenuItem.Click += new System.EventHandler(this.parseCAN78LogToBinToolStripMenuItem_Click);
            // 
            // parseKline23LogToBinToolStripMenuItem
            // 
            this.parseKline23LogToBinToolStripMenuItem.Name = "parseKline23LogToBinToolStripMenuItem";
            this.parseKline23LogToBinToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.parseKline23LogToBinToolStripMenuItem.Text = "Parse kline23 log to bin";
            this.parseKline23LogToBinToolStripMenuItem.Click += new System.EventHandler(this.parseKline23LogToBinToolStripMenuItem_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(261, 6);
            // 
            // queryCANDevicesToolStripMenuItem
            // 
            this.queryCANDevicesToolStripMenuItem.Name = "queryCANDevicesToolStripMenuItem";
            this.queryCANDevicesToolStripMenuItem.Size = new System.Drawing.Size(264, 22);
            this.queryCANDevicesToolStripMenuItem.Text = "Query all devices (J-Console)";
            this.queryCANDevicesToolStripMenuItem.Click += new System.EventHandler(this.queryCANDevicesToolStripMenuItem_Click);
            // 
            // queryCANDevicesMainConnectionToolStripMenuItem
            // 
            this.queryCANDevicesMainConnectionToolStripMenuItem.Enabled = false;
            this.queryCANDevicesMainConnectionToolStripMenuItem.Name = "queryCANDevicesMainConnectionToolStripMenuItem";
            this.queryCANDevicesMainConnectionToolStripMenuItem.Size = new System.Drawing.Size(264, 22);
            this.queryCANDevicesMainConnectionToolStripMenuItem.Text = "Query all devices (main connection)";
            this.queryCANDevicesMainConnectionToolStripMenuItem.Click += new System.EventHandler(this.queryCANDevicesMainConnectionToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dashboardToolStripMenuItem,
            this.graphicsToolStripMenuItem,
            this.graphicsLogfileToolStripMenuItem,
            this.histogramLiveToolStripMenuItem,
            this.histogramLogfileToolStripMenuItem,
            this.sendControlCommandsToolStripMenuItem,
            this.serialportServerToolStripMenuItem,
            this.toolStripSeparator2,
            this.patcherToolStripMenuItem,
            this.tunerToolStripMenuItem,
            this.launcherToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.toolsToolStripMenuItem.Text = "Tools";
            // 
            // dashboardToolStripMenuItem
            // 
            this.dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            this.dashboardToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.dashboardToolStripMenuItem.Text = "Dashboard";
            this.dashboardToolStripMenuItem.Click += new System.EventHandler(this.dashboardToolStripMenuItem_Click);
            // 
            // graphicsToolStripMenuItem
            // 
            this.graphicsToolStripMenuItem.Name = "graphicsToolStripMenuItem";
            this.graphicsToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.graphicsToolStripMenuItem.Text = "Graphics live";
            this.graphicsToolStripMenuItem.Click += new System.EventHandler(this.graphicsToolStripMenuItem_Click);
            // 
            // graphicsLogfileToolStripMenuItem
            // 
            this.graphicsLogfileToolStripMenuItem.Name = "graphicsLogfileToolStripMenuItem";
            this.graphicsLogfileToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.graphicsLogfileToolStripMenuItem.Text = "Graphics logfile";
            this.graphicsLogfileToolStripMenuItem.Click += new System.EventHandler(this.graphicsLogfileToolStripMenuItem_Click);
            // 
            // histogramLiveToolStripMenuItem
            // 
            this.histogramLiveToolStripMenuItem.Name = "histogramLiveToolStripMenuItem";
            this.histogramLiveToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.histogramLiveToolStripMenuItem.Text = "Histogram live";
            this.histogramLiveToolStripMenuItem.Click += new System.EventHandler(this.histogramLiveToolStripMenuItem_Click);
            // 
            // histogramLogfileToolStripMenuItem
            // 
            this.histogramLogfileToolStripMenuItem.Name = "histogramLogfileToolStripMenuItem";
            this.histogramLogfileToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.histogramLogfileToolStripMenuItem.Text = "Histogram logfile";
            this.histogramLogfileToolStripMenuItem.Click += new System.EventHandler(this.histogramLogfileToolStripMenuItem_Click);
            // 
            // sendControlCommandsToolStripMenuItem
            // 
            this.sendControlCommandsToolStripMenuItem.Name = "sendControlCommandsToolStripMenuItem";
            this.sendControlCommandsToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.sendControlCommandsToolStripMenuItem.Text = "Send control commands";
            this.sendControlCommandsToolStripMenuItem.Click += new System.EventHandler(this.sendControlCommandsToolStripMenuItem_Click);
            // 
            // serialportServerToolStripMenuItem
            // 
            this.serialportServerToolStripMenuItem.Name = "serialportServerToolStripMenuItem";
            this.serialportServerToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.serialportServerToolStripMenuItem.Text = "Serial port server";
            this.serialportServerToolStripMenuItem.Click += new System.EventHandler(this.serialportServerToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(201, 6);
            // 
            // patcherToolStripMenuItem
            // 
            this.patcherToolStripMenuItem.Name = "patcherToolStripMenuItem";
            this.patcherToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.patcherToolStripMenuItem.Text = "Patcher";
            this.patcherToolStripMenuItem.Click += new System.EventHandler(this.patcherToolStripMenuItem_Click);
            // 
            // tunerToolStripMenuItem
            // 
            this.tunerToolStripMenuItem.Name = "tunerToolStripMenuItem";
            this.tunerToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.tunerToolStripMenuItem.Text = "Tuner";
            this.tunerToolStripMenuItem.Click += new System.EventHandler(this.tunerToolStripMenuItem_Click);
            // 
            // launcherToolStripMenuItem
            // 
            this.launcherToolStripMenuItem.Name = "launcherToolStripMenuItem";
            this.launcherToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.launcherToolStripMenuItem.Text = "Launcher";
            this.launcherToolStripMenuItem.Click += new System.EventHandler(this.launcherToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem,
            this.creditsToolStripMenuItem,
            this.homepageToolStripMenuItem,
            this.toolStripSeparatorHelp,
            this.createDebugLogToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // creditsToolStripMenuItem
            // 
            this.creditsToolStripMenuItem.Name = "creditsToolStripMenuItem";
            this.creditsToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.creditsToolStripMenuItem.Text = "Credits";
            this.creditsToolStripMenuItem.Click += new System.EventHandler(this.creditsToolStripMenuItem_Click);
            // 
            // homepageToolStripMenuItem
            // 
            this.homepageToolStripMenuItem.Name = "homepageToolStripMenuItem";
            this.homepageToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.homepageToolStripMenuItem.Text = "Homepage";
            this.homepageToolStripMenuItem.Click += new System.EventHandler(this.homepageToolStripMenuItem_Click);
            // 
            // toolStripSeparatorHelp
            // 
            this.toolStripSeparatorHelp.Name = "toolStripSeparatorHelp";
            this.toolStripSeparatorHelp.Size = new System.Drawing.Size(171, 6);
            // 
            // createDebugLogToolStripMenuItem
            // 
            this.createDebugLogToolStripMenuItem.Name = "createDebugLogToolStripMenuItem";
            this.createDebugLogToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.createDebugLogToolStripMenuItem.Text = "Create debug log...";
            this.createDebugLogToolStripMenuItem.Click += new System.EventHandler(this.createDebugLogToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(189, 6);
            // 
            // splitContainer2
            // 
            this.splitContainer2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer2.Location = new System.Drawing.Point(3, 72);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.tabControl1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.txtResult);
            this.splitContainer2.Size = new System.Drawing.Size(1082, 635);
            this.splitContainer2.SplitterDistance = 497;
            this.splitContainer2.TabIndex = 5;
            // 
            // labelConnected
            // 
            this.labelConnected.AutoSize = true;
            this.labelConnected.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelConnected.Location = new System.Drawing.Point(424, 3);
            this.labelConnected.Name = "labelConnected";
            this.labelConnected.Size = new System.Drawing.Size(75, 15);
            this.labelConnected.TabIndex = 24;
            this.labelConnected.Text = "Disconnected";
            // 
            // timerSearchParams
            // 
            this.timerSearchParams.Tick += new System.EventHandler(this.timerSearchParams_Tick);
            // 
            // timerKeepBusQuiet
            // 
            this.timerKeepBusQuiet.Interval = 2000;
            this.timerKeepBusQuiet.Tick += new System.EventHandler(this.timerKeepBusQuiet_Tick);
            // 
            // timerWaitCANQuery
            // 
            this.timerWaitCANQuery.Tick += new System.EventHandler(this.timerWaitCANQuery_Tick);
            // 
            // timerPlayback
            // 
            this.timerPlayback.Tick += new System.EventHandler(this.timerPlayback_Tick);
            // 
            // timerDeviceStatus
            // 
            this.timerDeviceStatus.Interval = 3000;
            this.timerDeviceStatus.Tick += new System.EventHandler(this.timerDeviceStatus_Tick);
            // 
            // timerShowLogTxt
            // 
            this.timerShowLogTxt.Enabled = true;
            this.timerShowLogTxt.Interval = 250;
            this.timerShowLogTxt.Tick += new System.EventHandler(this.timerShowLogTxt_Tick);
            // 
            // timerJconsoleShowLogText
            // 
            this.timerJconsoleShowLogText.Enabled = true;
            this.timerJconsoleShowLogText.Interval = 250;
            this.timerJconsoleShowLogText.Tick += new System.EventHandler(this.timerJconsoleShowLogText_Tick);
            // 
            // labelProtocol
            // 
            this.labelProtocol.AutoSize = true;
            this.labelProtocol.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelProtocol.Location = new System.Drawing.Point(358, 3);
            this.labelProtocol.Name = "labelProtocol";
            this.labelProtocol.Size = new System.Drawing.Size(34, 15);
            this.labelProtocol.TabIndex = 25;
            this.labelProtocol.Text = "VPW";
            // 
            // labelAFR
            // 
            this.labelAFR.AutoSize = true;
            this.labelAFR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelAFR.Location = new System.Drawing.Point(718, 3);
            this.labelAFR.Name = "labelAFR";
            this.labelAFR.Size = new System.Drawing.Size(30, 15);
            this.labelAFR.TabIndex = 26;
            this.labelAFR.Text = "AFR";
            // 
            // timerAnalyzerCombined
            // 
            this.timerAnalyzerCombined.Interval = 300;
            this.timerAnalyzerCombined.Tick += new System.EventHandler(this.timerAnalyzerCombined_Tick);
            // 
            // timerAnalyzer
            // 
            this.timerAnalyzer.Interval = 300;
            this.timerAnalyzer.Tick += new System.EventHandler(this.timerAnalyzer_Tick);
            // 
            // contextMenuConnectFlags
            // 
            this.contextMenuConnectFlags.Name = "contextMenuConnectFlags";
            this.contextMenuConnectFlags.Size = new System.Drawing.Size(61, 4);
            this.contextMenuConnectFlags.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuConnectFlags_Opening);
            // 
            // contextMenuConfigs
            // 
            this.contextMenuConfigs.Name = "contextMenuConfigs";
            this.contextMenuConfigs.Size = new System.Drawing.Size(61, 4);
            // 
            // contextMenuConnectFlags2
            // 
            this.contextMenuConnectFlags2.Name = "contextMenuConnectFlags2";
            this.contextMenuConnectFlags2.Size = new System.Drawing.Size(61, 4);
            // 
            // contextMenuConfigs2
            // 
            this.contextMenuConfigs2.Name = "contextMenuConfigs2";
            this.contextMenuConfigs2.Size = new System.Drawing.Size(61, 4);
            // 
            // contextMenuConnectFlagsMain
            // 
            this.contextMenuConnectFlagsMain.Name = "contextMenuConnectFlagsMain";
            this.contextMenuConnectFlagsMain.Size = new System.Drawing.Size(61, 4);
            // 
            // rbLog
            // 
            this.rbLog.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbLog.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbLog.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbLog.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbLog.ImageKey = "tab_log_32.png";
            this.rbLog.ImageList = this.imageListButtons;
            this.rbLog.Location = new System.Drawing.Point(6, 6);
            this.rbLog.Name = "rbLog";
            this.rbLog.Size = new System.Drawing.Size(44, 42);
            this.rbLog.TabIndex = 30;
            this.rbLog.TabStop = true;
            this.rbLog.Text = "Log";
            this.rbLog.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbLog.UseVisualStyleBackColor = true;
            // 
            // groupTabButtons
            // 
            this.groupTabButtons.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupTabButtons.Controls.Add(this.rbDevices);
            this.groupTabButtons.Controls.Add(this.rbAlgo);
            this.groupTabButtons.Controls.Add(this.rbJ2534);
            this.groupTabButtons.Controls.Add(this.rbConsole);
            this.groupTabButtons.Controls.Add(this.rbDTC);
            this.groupTabButtons.Controls.Add(this.rbAnalyzer);
            this.groupTabButtons.Controls.Add(this.rbPidEditor);
            this.groupTabButtons.Controls.Add(this.rbProfile);
            this.groupTabButtons.Controls.Add(this.rbSettings);
            this.groupTabButtons.Controls.Add(this.rbLog);
            this.groupTabButtons.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupTabButtons.ForeColor = System.Drawing.SystemColors.Control;
            this.groupTabButtons.Location = new System.Drawing.Point(605, 19);
            this.groupTabButtons.Name = "groupTabButtons";
            this.groupTabButtons.Size = new System.Drawing.Size(480, 54);
            this.groupTabButtons.TabIndex = 31;
            this.groupTabButtons.TabStop = false;
            // 
            // rbDevices
            // 
            this.rbDevices.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbDevices.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbDevices.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbDevices.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbDevices.ImageKey = "tab_log_32.png";
            this.rbDevices.ImageList = this.imageListButtons;
            this.rbDevices.Location = new System.Drawing.Point(421, 6);
            this.rbDevices.Name = "rbDevices";
            this.rbDevices.Size = new System.Drawing.Size(58, 42);
            this.rbDevices.TabIndex = 39;
            this.rbDevices.TabStop = true;
            this.rbDevices.Text = "Devices";
            this.rbDevices.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbDevices.UseVisualStyleBackColor = true;
            // 
            // rbAlgo
            // 
            this.rbAlgo.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbAlgo.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbAlgo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbAlgo.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbAlgo.ImageKey = "tab_log_32.png";
            this.rbAlgo.ImageList = this.imageListButtons;
            this.rbAlgo.Location = new System.Drawing.Point(376, 6);
            this.rbAlgo.Name = "rbAlgo";
            this.rbAlgo.Size = new System.Drawing.Size(44, 42);
            this.rbAlgo.TabIndex = 38;
            this.rbAlgo.TabStop = true;
            this.rbAlgo.Text = "Algo";
            this.rbAlgo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbAlgo.UseVisualStyleBackColor = true;
            // 
            // rbJ2534
            // 
            this.rbJ2534.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbJ2534.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbJ2534.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbJ2534.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbJ2534.ImageKey = "tab_log_32.png";
            this.rbJ2534.ImageList = this.imageListButtons;
            this.rbJ2534.Location = new System.Drawing.Point(332, 6);
            this.rbJ2534.Name = "rbJ2534";
            this.rbJ2534.Size = new System.Drawing.Size(44, 42);
            this.rbJ2534.TabIndex = 37;
            this.rbJ2534.TabStop = true;
            this.rbJ2534.Text = "J2534";
            this.rbJ2534.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbJ2534.UseVisualStyleBackColor = true;
            // 
            // rbConsole
            // 
            this.rbConsole.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbConsole.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbConsole.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbConsole.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbConsole.ImageKey = "tab_log_32.png";
            this.rbConsole.ImageList = this.imageListButtons;
            this.rbConsole.Location = new System.Drawing.Point(288, 6);
            this.rbConsole.Name = "rbConsole";
            this.rbConsole.Size = new System.Drawing.Size(50, 42);
            this.rbConsole.TabIndex = 36;
            this.rbConsole.TabStop = true;
            this.rbConsole.Text = "Console";
            this.rbConsole.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbConsole.UseVisualStyleBackColor = true;
            // 
            // rbDTC
            // 
            this.rbDTC.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbDTC.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbDTC.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbDTC.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbDTC.ImageKey = "tab_log_32.png";
            this.rbDTC.ImageList = this.imageListButtons;
            this.rbDTC.Location = new System.Drawing.Point(244, 6);
            this.rbDTC.Name = "rbDTC";
            this.rbDTC.Size = new System.Drawing.Size(44, 42);
            this.rbDTC.TabIndex = 35;
            this.rbDTC.TabStop = true;
            this.rbDTC.Text = "DTC";
            this.rbDTC.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbDTC.UseVisualStyleBackColor = true;
            // 
            // rbAnalyzer
            // 
            this.rbAnalyzer.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbAnalyzer.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbAnalyzer.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbAnalyzer.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbAnalyzer.ImageKey = "tab_log_32.png";
            this.rbAnalyzer.ImageList = this.imageListButtons;
            this.rbAnalyzer.Location = new System.Drawing.Point(191, 6);
            this.rbAnalyzer.Name = "rbAnalyzer";
            this.rbAnalyzer.Size = new System.Drawing.Size(53, 42);
            this.rbAnalyzer.TabIndex = 34;
            this.rbAnalyzer.TabStop = true;
            this.rbAnalyzer.Text = "Analyzer";
            this.rbAnalyzer.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbAnalyzer.UseVisualStyleBackColor = true;
            // 
            // rbPidEditor
            // 
            this.rbPidEditor.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbPidEditor.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbPidEditor.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbPidEditor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbPidEditor.ImageKey = "tab_log_32.png";
            this.rbPidEditor.ImageList = this.imageListButtons;
            this.rbPidEditor.Location = new System.Drawing.Point(137, 6);
            this.rbPidEditor.Name = "rbPidEditor";
            this.rbPidEditor.Size = new System.Drawing.Size(58, 42);
            this.rbPidEditor.TabIndex = 33;
            this.rbPidEditor.TabStop = true;
            this.rbPidEditor.Text = "PidEditor";
            this.rbPidEditor.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbPidEditor.UseVisualStyleBackColor = true;
            // 
            // rbProfile
            // 
            this.rbProfile.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbProfile.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbProfile.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbProfile.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbProfile.ImageKey = "tab_profile_32.png";
            this.rbProfile.ImageList = this.imageListButtons;
            this.rbProfile.Location = new System.Drawing.Point(97, 6);
            this.rbProfile.Name = "rbProfile";
            this.rbProfile.Size = new System.Drawing.Size(40, 42);
            this.rbProfile.TabIndex = 32;
            this.rbProfile.TabStop = true;
            this.rbProfile.Text = "Profile";
            this.rbProfile.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbProfile.UseVisualStyleBackColor = true;
            // 
            // rbSettings
            // 
            this.rbSettings.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbSettings.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSettings.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbSettings.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbSettings.ImageKey = "tab_settings_32.png";
            this.rbSettings.ImageList = this.imageListButtons;
            this.rbSettings.Location = new System.Drawing.Point(50, 6);
            this.rbSettings.Name = "rbSettings";
            this.rbSettings.Size = new System.Drawing.Size(47, 42);
            this.rbSettings.TabIndex = 31;
            this.rbSettings.TabStop = true;
            this.rbSettings.Text = "Settings";
            this.rbSettings.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbSettings.UseVisualStyleBackColor = true;
            // 
            // btnAldlImport
            // 
            this.btnAldlImport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAldlImport.Location = new System.Drawing.Point(535, 422);
            this.btnAldlImport.Name = "btnAldlImport";
            this.btnAldlImport.Size = new System.Drawing.Size(142, 23);
            this.btnAldlImport.TabIndex = 48;
            this.btnAldlImport.Text = "Import ALDL ->";
            this.btnAldlImport.UseVisualStyleBackColor = true;
            this.btnAldlImport.Click += new System.EventHandler(this.btnAldlImport_Click);
            // 
            // frmLogger
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1088, 708);
            this.Controls.Add(this.groupTabButtons);
            this.Controls.Add(this.labelProgress);
            this.Controls.Add(this.labelAFR);
            this.Controls.Add(this.labelProtocol);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.labelConnected);
            this.Controls.Add(this.splitContainer2);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.btnStartStop);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmLogger";
            this.Text = "Logger";
            this.Load += new System.EventHandler(this.frmLogger_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabLog.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabLiveLogging.ResumeLayout(false);
            this.tabLiveLogging.PerformLayout();
            this.tabPlayback.ResumeLayout(false);
            this.groupLogFiles.ResumeLayout(false);
            this.groupLogFiles.PerformLayout();
            this.groupPlayback.ResumeLayout(false);
            this.groupPlayback.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPlaybackSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridLogData)).EndInit();
            this.contextMenuLogDataGrid.ResumeLayout(false);
            this.tabSettings.ResumeLayout(false);
            this.groupPCM.ResumeLayout(false);
            this.groupPCM.PerformLayout();
            this.groupCanParams.ResumeLayout(false);
            this.groupCanParams.PerformLayout();
            this.groupProtocol.ResumeLayout(false);
            this.groupProtocol.PerformLayout();
            this.groupHWSettings.ResumeLayout(false);
            this.categories.ResumeLayout(false);
            this.categories.PerformLayout();
            this.j2534OptionsGroupBox.ResumeLayout(false);
            this.j2534OptionsGroupBox.PerformLayout();
            this.serialOptionsGroupBox.ResumeLayout(false);
            this.serialOptionsGroupBox.PerformLayout();
            this.groupAdvanced.ResumeLayout(false);
            this.groupAdvanced.PerformLayout();
            this.groupCsvExport.ResumeLayout(false);
            this.groupCsvExport.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRestartLoggingAfter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAnalyzerNumMessages)).EndInit();
            this.groupBox10.ResumeLayout(false);
            this.groupBox10.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryDelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryTimes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIdleTrafficInterval)).EndInit();
            this.tabProfile.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupDetectSupportedPids.ResumeLayout(false);
            this.groupDetectSupportedPids.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridProfile)).EndInit();
            this.contextMenuProfile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSelectedPids)).EndInit();
            this.contextMenuEnabledPids.ResumeLayout(false);
            this.tabPidEditor.ResumeLayout(false);
            this.splitContainerProfile2.Panel1.ResumeLayout(false);
            this.splitContainerProfile2.Panel1.PerformLayout();
            this.splitContainerProfile2.Panel2.ResumeLayout(false);
            this.splitContainerProfile2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerProfile2)).EndInit();
            this.splitContainerProfile2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPidEditor)).EndInit();
            this.contextMenuPidEditor.ResumeLayout(false);
            this.groupConversion.ResumeLayout(false);
            this.groupConversion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConversionBitIndex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPidEditorConversions)).EndInit();
            this.contextMenuPidEditorConversions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPidEditorPids)).EndInit();
            this.contextMenuPidEditorPids.ResumeLayout(false);
            this.tabAnalyzer.ResumeLayout(false);
            this.tabAnalyzer.PerformLayout();
            this.splitAnalyzer.Panel1.ResumeLayout(false);
            this.splitAnalyzer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitAnalyzer)).EndInit();
            this.splitAnalyzer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAnalyzer)).EndInit();
            this.contextMenuAnalyzer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPassivePidValues)).EndInit();
            this.tabDTC.ResumeLayout(false);
            this.groupDTC.ResumeLayout(false);
            this.groupDTC.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridDtcCodes)).EndInit();
            this.contextMenuDtc.ResumeLayout(false);
            this.tabConsole.ResumeLayout(false);
            this.tabConsole.PerformLayout();
            this.groupBox12.ResumeLayout(false);
            this.groupBox12.PerformLayout();
            this.groupBox11.ResumeLayout(false);
            this.groupBox11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFloodByteCount)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConsoleScriptDelay)).EndInit();
            this.tabJ2534.ResumeLayout(false);
            this.splitContainerJconsole.Panel1.ResumeLayout(false);
            this.splitContainerJconsole.Panel2.ResumeLayout(false);
            this.splitContainerJconsole.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerJconsole)).EndInit();
            this.splitContainerJconsole.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numJ2534PeriodicMsgInterval2)).EndInit();
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            this.groupJ2534Options.ResumeLayout(false);
            this.groupJ2534Options.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numJ2534PeriodicMsgInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numJConsoleScriptDelay)).EndInit();
            this.groupJConsoleProto.ResumeLayout(false);
            this.groupJConsoleProto.PerformLayout();
            this.tabAlgo.ResumeLayout(false);
            this.tabAlgo.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.tabDevices.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCANDevices)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.groupTabButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timerShowData;
        private System.Windows.Forms.ComboBox comboSerialPort;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabLog;
        private System.Windows.Forms.TabPage tabProfile;
        private System.Windows.Forms.Label labelSerialport;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparatorHelp;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparatorAction;
        private System.Windows.Forms.ToolStripMenuItem loadProfileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveProfileToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridProfile;
        private System.Windows.Forms.Button btnStartStop;
        private System.Windows.Forms.RichTextBox txtResult;
        private System.Windows.Forms.DataGridView dataGridLogData;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.CheckBox chkWriteLog;
        private System.Windows.Forms.Button btnBrowsLogFolder;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLogFolder;
        private System.Windows.Forms.TextBox txtLogSeparator;
        private System.Windows.Forms.Label labelSeparator;
        private System.Windows.Forms.GroupBox groupCsvExport;
        private System.Windows.Forms.ComboBox comboSerialDeviceType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox j2534OptionsGroupBox;
        private System.Windows.Forms.ComboBox j2534DeviceList;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox categories;
        private System.Windows.Forms.RadioButton j2534RadioButton;
        private System.Windows.Forms.RadioButton serialRadioButton;
        private System.Windows.Forms.GroupBox serialOptionsGroupBox;
        private System.Windows.Forms.Label labelProgress;
        private System.Windows.Forms.Label labelResponseMode;
        private System.Windows.Forms.ComboBox comboResponseMode;
        private System.Windows.Forms.CheckBox chkReverseSlotNumbers;
        private System.Windows.Forms.TabPage tabSettings;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupAdvanced;
        private System.Windows.Forms.TabPage tabAnalyzer;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dataGridAnalyzer;
        private System.Windows.Forms.ToolStripMenuItem actionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem filterSupportedPidsToolStripMenuItem;
        private System.Windows.Forms.CheckBox chkHideHeartBeat;
        private System.Windows.Forms.ComboBox comboBaudRate;
        private System.Windows.Forms.TabPage tabDTC;
        private System.Windows.Forms.Button btnCurrentDTC;
        private System.Windows.Forms.Button btnHistoryDTC;
        private System.Windows.Forms.ComboBox comboModule;
        private System.Windows.Forms.Button btnClearCodes;
        private System.Windows.Forms.Button btnQueryPid;
        private System.Windows.Forms.CheckBox chkDtcAllModules;
        private System.Windows.Forms.Label labelConnected;
        private System.Windows.Forms.ToolStripMenuItem connectDisconnectToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridDtcCodes;
        private System.Windows.Forms.Button btnGetVINCode;
        private System.Windows.Forms.Button btnClearAnalyzerGrid;
        private System.Windows.Forms.Button btnAnalyzerSaveCsv;
        private System.Windows.Forms.GroupBox groupHWSettings;
        private System.Windows.Forms.CheckBox chkVPWFilters;
        private System.Windows.Forms.ToolStripMenuItem saveProfileAsToolStripMenuItem;
        private System.Windows.Forms.TextBox txtParamSearch;
        private System.Windows.Forms.Timer timerSearchParams;
        private System.Windows.Forms.ToolStripMenuItem newProfileToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupDTC;
        private System.Windows.Forms.CheckBox chkFilterParamsByOS;
        private System.Windows.Forms.TextBox txtSendBus;
        private System.Windows.Forms.RichTextBox richVPWmessages;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem creditsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem homepageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.Button btnSaveAnalyzerMsgs;
        private System.Windows.Forms.CheckBox chkConsoleTimestamps;
        private System.Windows.Forms.TabPage tabConsole;
        private System.Windows.Forms.Button btnConsoleLoadScript;
        private System.Windows.Forms.Button btnDtcCustom;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDtcCustomMode;
        private System.Windows.Forms.Button btnStartStopAnalyzer;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown numConsoleScriptDelay;
        private System.Windows.Forms.TextBox txtDtcCustomModule;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox chkConsole4x;
        private System.Windows.Forms.ComboBox comboJ2534Baudrate;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox comboJ2534Protocol;
        private System.Windows.Forms.GroupBox groupJ2534Options;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox comboJ2534DLL;
        private System.Windows.Forms.TextBox txtJ2534SetPins;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox comboJ2534Init;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtJ2534InitBytes;
        private System.Windows.Forms.Button btnJ2534SettingsLoad;
        private System.Windows.Forms.Button btnJ2534SettingsSaveAs;
        private System.Windows.Forms.NumericUpDown numJ2534PeriodicMsgInterval;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtJ2534PeriodicMsg;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TabPage tabJ2534;
        private System.Windows.Forms.RichTextBox richJConsole;
        private System.Windows.Forms.TextBox txtJConsoleSend;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnJConsoleUploadScript;
        private System.Windows.Forms.NumericUpDown numJConsoleScriptDelay;
        private System.Windows.Forms.CheckBox chkJConsole4x;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.CheckBox chkJConsoleTimestamps;
        private System.Windows.Forms.Button btnJConsoleConnect;
        private System.Windows.Forms.Label labelJconsoleConnected;
        private System.Windows.Forms.Button btnJconsoleStopScript;
        private System.Windows.Forms.Button btnStopScript;
        private System.Windows.Forms.TabPage tabAlgo;
        private System.Windows.Forms.Button btnAlgoTest;
        private System.Windows.Forms.TextBox txtAlgoTest;
        private System.Windows.Forms.TextBox txtSeed;
        private System.Windows.Forms.TextBox txtAlgo;
        private System.Windows.Forms.Label labelSeed;
        private System.Windows.Forms.Label labelAlgo;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.RadioButton radioFindAlgo;
        private System.Windows.Forms.RadioButton radioFindAllKeys;
        private System.Windows.Forms.RadioButton radioFindKey;
        private System.Windows.Forms.TextBox txtJConsoleConfigs;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.ToolStripMenuItem parseBinfileToScriptToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupJConsoleProto;
        private System.Windows.Forms.RadioButton radioJConsoleProto2;
        private System.Windows.Forms.RadioButton radioJConsoleProto1;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.TextBox txtJConsoleConfigs2;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Button btnJConsoleConnectSecondProtocol;
        private System.Windows.Forms.NumericUpDown numJ2534PeriodicMsgInterval2;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtJ2534PeriodicMsg2;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Button btnJ2534SettingsLoad2;
        private System.Windows.Forms.Button btnJ2534SettingsSaveAs2;
        private System.Windows.Forms.TextBox txtJ2534InitBytes2;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.ComboBox comboJ2534Init2;
        private System.Windows.Forms.TextBox txtJ2534SetPins2;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.ComboBox comboJ2534Baudrate2;
        private System.Windows.Forms.ComboBox comboJ2534Protocol2;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label labelJconsoleFilters2;
        private System.Windows.Forms.Label labelJconsoleFilters;
        private System.Windows.Forms.Button btnJConsoleReset;
        private System.Windows.Forms.Button btnJConsoleReset2;
        private System.Windows.Forms.Button btnJconsoleSecProtoDisconnect;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.CheckBox chkJConsoleToFile;
        private System.Windows.Forms.CheckBox chkJconsoleToScreen;
        private System.Windows.Forms.Button btnJconsoleApplyFilters;
        private System.Windows.Forms.Button btnJconsoleApplyFilters2;
        private System.Windows.Forms.TextBox txtTstampFormat;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Button btnDateTimeHelp;
        private System.Windows.Forms.TextBox txtDecimalSeparator;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.TextBox txtAlgoRange;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.ToolStripMenuItem queryCANDevicesToolStripMenuItem;
        private System.Windows.Forms.Timer timerKeepBusQuiet;
        private System.Windows.Forms.Timer timerWaitCANQuery;
        private System.Windows.Forms.TabPage tabDevices;
        private System.Windows.Forms.DataGridView dataGridCANDevices;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.GroupBox groupPlayback;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.NumericUpDown numPlaybackSpeed;
        private System.Windows.Forms.HScrollBar hScrollPlayback;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Timer timerPlayback;
        private System.Windows.Forms.GroupBox groupBox9;
        private System.Windows.Forms.CheckBox chkVpwToFile;
        private System.Windows.Forms.CheckBox chkVpwToScreen;
        private System.Windows.Forms.Button btnQueryDevices;
        private System.Windows.Forms.Button btnQueryModules;
        private System.Windows.Forms.Button btnGetFreezeFrames;
        private System.Windows.Forms.DataGridViewTextBoxColumn Module;
        private System.Windows.Forms.DataGridViewTextBoxColumn Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn Description;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Conversion;
        private System.Windows.Forms.DataGridViewTextBoxColumn Scaling;
        private System.Windows.Forms.CheckBox chkStartJ2534Process;
        private System.Windows.Forms.CheckBox chkJ2534ServerVisible;
        private System.Windows.Forms.ContextMenuStrip contextMenuDtc;
        private System.Windows.Forms.ToolStripMenuItem saveCSVToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadCSVToolStripMenuItem;
        private System.Windows.Forms.Timer timerDeviceStatus;
        private System.Windows.Forms.CheckBox chkAutoDisconnect;
        private System.Windows.Forms.Button btnTimeouts;
        private System.Windows.Forms.Button btnCanFilters;
        private System.Windows.Forms.Button btnJconsoleEditFilters;
        private System.Windows.Forms.Button btnJconsoleEditFilters2;
        private System.Windows.Forms.CheckBox chkUsePrimaryChannel;
        private System.Windows.Forms.Button btnLoadProtocols;
        private System.Windows.Forms.Button btnSaveProtocols;
        private System.Windows.Forms.Timer timerShowLogTxt;
        private System.Windows.Forms.Timer timerJconsoleShowLogText;
        private System.Windows.Forms.VScrollBar vScrollBarJConsole;
        private System.Windows.Forms.ToolStripMenuItem saveVPWConsoleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveJConsoleToolStripMenuItem;
        private System.Windows.Forms.CheckBox chkVpwBuffered;
        private System.Windows.Forms.CheckBox chkJconsoleUsebuffer;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.NumericUpDown numRetryDelay;
        private System.Windows.Forms.NumericUpDown numRetryTimes;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.RadioButton radioEecv;
        private System.Windows.Forms.CheckBox chkEecvSecondKey;
        private System.Windows.Forms.GroupBox groupProtocol;
        private System.Windows.Forms.RadioButton radioHSCAN;
        private System.Windows.Forms.ComboBox comboFilterByOS;
        private System.Windows.Forms.Button btnTestPids;
        private System.Windows.Forms.Button btnTestModulePids;
        private System.Windows.Forms.TextBox txtPidRange;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.TextBox txtPcmAddress;
        private System.Windows.Forms.Label labelProtocol;
        private System.Windows.Forms.CheckBox chkVpwDevTimestamps;
        private System.Windows.Forms.CheckBox chkJconsoleDevTimestamps;
        private System.Windows.Forms.Button btnStartIdleTraffic;
        private System.Windows.Forms.NumericUpDown numIdleTrafficInterval;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.ToolStripMenuItem clearVPWConsoleDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearJConsoleDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parseLogfileToBinToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem parseLogfileToBinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parseCANLogfileToBinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parseCANMode36LogfileToBinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parseCAN23LogfileToBinToolStripMenuItem;
        private System.Windows.Forms.Label labelTimeStamp;
        private System.Windows.Forms.RadioButton radioFindNgc4;
        private System.Windows.Forms.RadioButton radioFindSbec;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem graphicsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem histogramLiveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem histogramLogfileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendControlCommandsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem graphicsLogfileToolStripMenuItem;
        private System.Windows.Forms.VScrollBar vScrollBarVpwConsole;
        public System.Windows.Forms.RadioButton radioVPW;
        private System.Windows.Forms.ToolStripMenuItem parseCAN78LogfileToBinToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.ComboBox comboWBport;
        private System.Windows.Forms.ComboBox comboWBType;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.ToolStripMenuItem parseKline23LogfileToBinToolStripMenuItem;
        private System.Windows.Forms.CheckBox chkTestPidCompatibility;
        private System.Windows.Forms.ToolStripMenuItem patcherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tunerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem launcherToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem createDebugLogToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dashboardToolStripMenuItem;
        private System.Windows.Forms.TabPage tabPidEditor;
        private System.Windows.Forms.SplitContainer splitContainerProfile2;
        private System.Windows.Forms.Label labelProfilePids;
        private System.Windows.Forms.DataGridView dataGridViewPidEditorPids;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.ContextMenuStrip contextMenuPidEditorPids;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridViewPidEditor;
        private System.Windows.Forms.ContextMenuStrip contextMenuPidEditor;
        private System.Windows.Forms.ToolStripMenuItem loadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importPCMHammerFilesToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuPidEditorConversions;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem1;
        private System.Windows.Forms.DataGridView dataGridViewPidEditorConversions;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem showOldPIDProfileToolStripMenuItem;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.NumericUpDown numConversionBitIndex;
        private System.Windows.Forms.CheckBox chkConversionBitMapped;
        private System.Windows.Forms.GroupBox groupConversion;
        private System.Windows.Forms.TextBox txtConversionUnits;
        private System.Windows.Forms.Label label51;
        private System.Windows.Forms.TextBox txtConversionFalseValue;
        private System.Windows.Forms.TextBox txtConversionTrueValue;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.TextBox txtConversionExpression;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.TextBox txtConversionFormat;
        private System.Windows.Forms.Label label53;
        private System.Windows.Forms.TextBox txtPidEditorFilter;
        private System.Windows.Forms.Label label54;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.DataGridView dataGridSelectedPids;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TreeView treeProfiles;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btnTestEnabledPids;
        private System.Windows.Forms.Button btnFilterByBin;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox comboProfileCategory;
        private System.Windows.Forms.Button btnSaveProfile;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.ComboBox comboProfilePlatform;
        private System.Windows.Forms.Label label56;
        private System.Windows.Forms.Label label57;
        private System.Windows.Forms.ComboBox comboProfileFilename;
        private System.Windows.Forms.Button btnProfileLoad;
        private System.Windows.Forms.ComboBox comboStartLoggingKey;
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.ContextMenuStrip contextMenuProfile;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem3;
        private System.Windows.Forms.ContextMenuStrip contextMenuEnabledPids;
        private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem3;
        private System.Windows.Forms.ContextMenuStrip contextMenuLogDataGrid;
        private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem4;
        private System.Windows.Forms.TextBox txtPidId;
        private System.Windows.Forms.TextBox txtPidname;
        private System.Windows.Forms.Label labelPidEditorId;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.ComboBox comboPidEditorType;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.Button btnAddNewPid;
        private System.Windows.Forms.ToolStripMenuItem duplicateToolStripMenuItem;
        private System.Windows.Forms.Button btnDuplicatePid;
        private System.Windows.Forms.ToolStripMenuItem modeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem touristToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem basicToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem advancedToolStripMenuItem;
        private System.Windows.Forms.CheckBox chkPideditorCustom;
        private System.Windows.Forms.CheckBox chkPidEditorShowCustom;
        private System.Windows.Forms.CheckBox chkPidEditorShowMaster;
        private System.Windows.Forms.CheckBox chkPidEditorProfileOnly;
        private System.Windows.Forms.Button btnTestMasterlistPids;
        private System.Windows.Forms.CheckBox chkContinuousPidTest;
        private System.Windows.Forms.Button btnAllSettings;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem massUpdateSelectedPIDsToAllProfilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem massUpdateALLPIDsToAllProfilesToolStripMenuItem;
        private System.Windows.Forms.ComboBox comboPidEditorDatatype;
        private System.Windows.Forms.Label label61;
        private System.Windows.Forms.Button btnPidEditorImportDBC;
        private System.Windows.Forms.Button btnPidProfileImportDbc;
        private System.Windows.Forms.CheckBox chkCombinePids;
        private System.Windows.Forms.Timer timerAnalyzerCombined;
        private System.Windows.Forms.CheckBox chkJ2534ServerCreateDebugLog;
        private System.Windows.Forms.NumericUpDown numAnalyzerNumMessages;
        private System.Windows.Forms.Label label62;
        private System.Windows.Forms.SplitContainer splitAnalyzer;
        private System.Windows.Forms.DataGridView dataGridPassivePidValues;
        private System.Windows.Forms.Label labelPassivePidValues;
        private System.Windows.Forms.ContextMenuStrip contextMenuAnalyzer;
        private System.Windows.Forms.ToolStripMenuItem showSignalBitsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem searchSignalFromDBCFilesToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupDetectSupportedPids;
        private System.Windows.Forms.Label label63;
        private System.Windows.Forms.Label label64;
        private System.Windows.Forms.NumericUpDown numRestartLoggingAfter;
        private System.Windows.Forms.CheckBox chkRestartLogging;
        private System.Windows.Forms.Timer timerAnalyzer;
        private System.Windows.Forms.TextBox txtWBCanId;
        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.Label labelAFR;
        private System.Windows.Forms.Button btnWbMoreSettings;
        private System.Windows.Forms.Button btnProfileRefresh;
        private System.Windows.Forms.RadioButton radioTCPIP;
        private System.Windows.Forms.RadioButton radioFTDI;
        private System.Windows.Forms.RadioButton radioRS232;
        private System.Windows.Forms.ToolStripMenuItem serialportServerToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox11;
        private System.Windows.Forms.TextBox txtFloodByte;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkFloodActive;
        private System.Windows.Forms.CheckBox chkFlood4x;
        private System.Windows.Forms.Label label65;
        private System.Windows.Forms.NumericUpDown numFloodByteCount;
        private System.Windows.Forms.RadioButton radioLSCan;
        private System.Windows.Forms.CheckBox chkStartPeriodic;
        private System.Windows.Forms.CheckBox chkWakeUp;
        private System.Windows.Forms.ToolStripMenuItem queryCANDevicesMainConnectionToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupCanParams;
        private System.Windows.Forms.Label label66;
        private System.Windows.Forms.Button btnWBApply;
        private System.Windows.Forms.Button btnWbInitCmds;
        private System.Windows.Forms.Button btnQueryCanDevices;
        private System.Windows.Forms.ComboBox comboCanDevices;
        private System.Windows.Forms.GroupBox groupPCM;
        private System.Windows.Forms.Button btnDeviceTree;
        private System.Windows.Forms.Button btnDtcDeviceTree;
        private System.Windows.Forms.Button btnJ2534ConnectFlags;
        private System.Windows.Forms.TextBox txtJ2534ConnectFlags;
        private System.Windows.Forms.ContextMenuStrip contextMenuConnectFlags;
        private System.Windows.Forms.Button btnJconsoleConfigs;
        private System.Windows.Forms.ContextMenuStrip contextMenuConfigs;
        private System.Windows.Forms.ContextMenuStrip contextMenuConnectFlags2;
        private System.Windows.Forms.ContextMenuStrip contextMenuConfigs2;
        private System.Windows.Forms.Button btnJ2534ConnectFlags2;
        private System.Windows.Forms.TextBox txtJ2534ConnectFlags2;
        private System.Windows.Forms.Button btnJconsoleConfigs2;
        private System.Windows.Forms.Button btnConnectFlags;
        private System.Windows.Forms.TextBox txtConnectFlag;
        private System.Windows.Forms.ContextMenuStrip contextMenuConnectFlagsMain;
        private System.Windows.Forms.GroupBox groupBox12;
        private System.Windows.Forms.Button btnSelectSimuFile;
        private System.Windows.Forms.CheckBox chkSimulatorActive;
        private System.Windows.Forms.Button btnReloadResponseFile;
        private System.Windows.Forms.ToolStripMenuItem customizableParserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parseVPWConsoleLogToBinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem customizableParserToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem parseVPWLogToBinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parseCANLogToBinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parseCAN36LogToBinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parseCAN23LogToBinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parseCAN78LogToBinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parseKline23LogToBinToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.SplitContainer splitContainerJconsole;
        private System.Windows.Forms.CheckBox chkShowJconsoleSettings;
        private System.Windows.Forms.ToolStripMenuItem playbackUPXLogfileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportLogDataToCSVToolStripMenuItem;
        private System.Windows.Forms.TreeView treeLogFiles;
        private System.Windows.Forms.Button btnBrowseLogs;
        private System.Windows.Forms.Button btnBrowseProfiles;
        private System.Windows.Forms.GroupBox groupLogFiles;
        private System.Windows.Forms.RadioButton radioShowAllLogFiles;
        private System.Windows.Forms.RadioButton radioShowCsvLogFiles;
        private System.Windows.Forms.RadioButton radioShowUPXLogFiles;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabLiveLogging;
        private System.Windows.Forms.TabPage tabPlayback;
        private System.Windows.Forms.ImageList imageListButtons;
        private System.Windows.Forms.RadioButton rbLog;
        private System.Windows.Forms.GroupBox groupTabButtons;
        private System.Windows.Forms.RadioButton rbProfile;
        private System.Windows.Forms.RadioButton rbSettings;
        private System.Windows.Forms.RadioButton rbDevices;
        private System.Windows.Forms.RadioButton rbJ2534;
        private System.Windows.Forms.RadioButton rbConsole;
        private System.Windows.Forms.RadioButton rbDTC;
        private System.Windows.Forms.RadioButton rbAnalyzer;
        private System.Windows.Forms.RadioButton rbPidEditor;
        private System.Windows.Forms.RadioButton rbAlgo;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.Button btnAldlImport;
    }
}

