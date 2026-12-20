using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;
using static UniversalPatcher.ExtensionMethods;
using static Upatcher;
using static Helpers;
using static UniversalPatcher.TreeParts;
using System.Threading.Tasks;
using System.Reflection;
using Ionic.Zip;

namespace UniversalPatcher
{
    public partial class FrmTuner : Form
    {
        public FrmTuner(PcmFile PCM1, bool loadTableList = true)
        {
            InitializeComponent();
            //FrmTunerTheme.Apply(this);
            DrawingControl.SetDoubleBuffered(dataGridView1);
            //Placeholder: submenu arrow and DropDownOpening need at least one item. Real list built in DropDownOpening
            recentFilesToolStripMenuItem.DropDownItems.Add(new ToolStripMenuItem("(empty)") { Enabled = false });
            closeLoadedBINToolStripMenuItem.DropDownItems.Add(new ToolStripMenuItem("(empty)") { Enabled = false });
            AddAiMenu();

            PCM = PCM1;
            //tableDataList = PCM.tableDatas;
            if (PCM == null || PCM1.fsize == 0)
            {
                PCM = new PcmFile();
            }
            else
            {
                AddtoCurrentFileMenu(PCM);
                if (loadTableList)
                    LoadConfigforPCM(ref PCM);
                SelectPCM();
            }
        }

        public FrmTuner(PcmFile PCM1, frmHistogram frmH)
        {
            hstForm = frmH;
            InitializeComponent();
            DrawingControl.SetDoubleBuffered(dataGridView1);
            recentFilesToolStripMenuItem.DropDownItems.Add(new ToolStripMenuItem("(empty)") { Enabled = false });
            closeLoadedBINToolStripMenuItem.DropDownItems.Add(new ToolStripMenuItem("(empty)") { Enabled = false });
            AddAiMenu();

            PCM = PCM1;
            //tableDataList = PCM.tableDatas;
            if (PCM == null || PCM1.fsize == 0)
            {
                PCM = new PcmFile();
            }
            else
            {
                AddtoCurrentFileMenu(PCM);
                LoadConfigforPCM(ref PCM);
                SelectPCM();
            }
        }

        public enum DispMode
        {
            None,
            Tree,
            List
        }

        private class Rename
        {
            public Rename(int indx,string newName)
            {
                this.Indx = indx;
                this.Newname = newName;
            }
            public int Indx { get; set; }
            public string Newname { get; set; }
        }

        public class NaviSetting
        {
            public Guid TableSelection { get; set; }
            public string Filter { get; set; }
            public string FilterBy { get; set; }
            public List<string> NavPath { get; set; }
            public string Tab { get; set; }
        }
        public class SessionPcm
        {
            public SessionPcm()
            {
                NaviSettings = new List<NaviSetting>();
                TdListNames = new List<string>();
                TdListFiles = new List<string>();
            }
            public List<NaviSetting> NaviSettings { get; set; }
            public string BinFile { get; set; }
            public int TunImage { get; set; }       //File with several images: .tun 0 = ECM, 1 = TCM; plugin format: its image
            public int NaviCurrent { get; set; }
            public int CurrentTdList { get; set; }
            public List<string> TdListNames { get; set; }
            public List<string> TdListFiles { get; set; }
        }
        public class ExtraOffset
        {
            public ExtraOffset() { }
            public ExtraOffset(Guid tableguid, int offset, decimal hitpercent)
            {
                this.Offset = offset;
                this.Hitpercent = hitpercent;
                this.DisplayValue = offset.ToString() + ": " + hitpercent.ToString("0.00") + "%";
                this.TableGuid = tableguid;
            }
            public int Offset { get; set; }
            public decimal Hitpercent { get; set; }
            public string DisplayValue { get; set; }
            public Guid TableGuid { get; set; }
        }

        public class SessionSettings
        {
            public SessionSettings()
            {
                Pcms = new List<SessionPcm>();
                Extraoffsets = new List<ExtraOffset>();
            }
            public string SessionName { get; set; }
            public bool MapSession { get; set; }
            public string SortBy { get; set; }
            public int SortIndex { get; set; }
            public SortOrder StrSortOrder { get; set; }
            public string CurrentBin { get; set; }
            public List<SessionPcm> Pcms { get; set; }
            public List<ColumnOrder> columns { get; set; }
            public List<ExtraOffset> Extraoffsets { get; set; }
            public bool ShowHexWindow { get; set; }
            public int HexWindowWidth { get; set; }

        }

        private class TableLink
        {
            public TableLink() { }
            public TableLink(string filename, string tablename, int startindex, int length) 
            {
                FileName = filename;
                TableName = tablename;
                StartIndex = startindex;
                EndIndex = startindex + length;
            }
            public string FileName { get; set; }
            public string TableName { get; set; }
            public int StartIndex { get; set; }
            public int EndIndex { get; set; }
        }
        public class PcmPeekBytes
        {
            public PcmPeekBytes(PcmFile pcm, TableData td, bool primary)
            {
                tInfo = new TableInfo(pcm, td);
                if (td.Dimensions() == 1)
                {
                    MinMaxText = tInfo.Parse1dTablePeekValue();

                }
                else
                {
                    tInfo.ParseTable(true, false, false);
                }
                this.Primary = primary;
            }
            private bool Primary { get; set; }
            public TableInfo tInfo { get; set; }
            public string Header 
            { 
                get
                {
                    if (Primary) return "";
                    return tInfo.pcm.FileName + ": [" + tInfo.td.TableName + "]" + Environment.NewLine;
                }
            }
            public string ValueHeader 
            {  
                get
                {
                    if (tInfo.td.Dimensions() == 1) return "Current value: ";
                    return "Current values: " + tInfo.GetMinMaxString() + Environment.NewLine;
                }
            }
            public string MinMaxText { get; internal set; }
        }
        public class MyBindingList<T> : BindingList<T>
        {
            public void AddRange(IEnumerable<T> items)
            {
                RaiseListChangedEvents = false;

                foreach (var item in items)
                    Add(item);

                RaiseListChangedEvents = true;
                ResetBindings();
            }
        }
        private class OriginItem
        {
            public string Origin;
            public string File;      // "" = kaikki
            public string Text;
            public override string ToString() { return Text; }
        }

        public PcmFile PCM;
        public List<PcmFile> LoadedPcms = new List<PcmFile>();
        public List<string> FileLetters = new List<string>();
        private string sortBy = "TableName";
        private int sortIndex = 0;
        private bool columnsModified = false;
        //private BindingSource bindingsource = new BindingSource();
        private BindingSource categoryBindingSource = new BindingSource();
        private MyBindingList<TableData> filteredTableDatas = new MyBindingList<TableData>();
        private SortOrder strSortOrder = SortOrder.Ascending;
        private int keyDelayCounter = 0;
        private SplitContainer splitTree;
        private SplitContainer splitTreeInfo;
        private TreeViewMS treeDimensions;
        private TreeViewMS treeMulti;
        private TreeViewMS treeValueType;
        private TreeViewMS treeCategory;
        private TreeViewMS treeSegments;
        private Label labelTreeTableTip;
        private string[] GalleryArray;
        private TabPage currentTab;
        private int iconSize;
        public string currentBin = "A";
        private bool ExtraOffsetFirstTry = true;
        private frmTableVisDouble2 ftvd;
        public int CompareSelection = 0;
        public int CompareType = 0;
        public bool ShowAsHex = false;
        public bool SwapXy = false;
        private DispMode DisplayMode = DispMode.None;
        private bool Navigating = false;
        private ToolTip NaviTip = new ToolTip();
        private string sessionname;
        private frmHistogram hstForm;
        public bool histogramTableSelectionEnabled;
        private FileTraceListener DebugFileListener;
        public static List<ColumnOrder> columnorder;
        private string[] TunerModeColumns = new string[] { "id", "TableName", "Category", "Units", "Columns", "Rows", "TableDescription" };
        private List<PcmPeekBytes> peekpcms = new List<PcmPeekBytes>();
        private List<TableLink> tablelinks = new List<TableLink>();
        private decimal hitPercent = 0;
        //private SessionSettings sessionsettings;
        private List<ExtraOffset> extraoffsets = new List<ExtraOffset>();
        private string SelectedOrigin = "";
        public string selectedCompareBin;
        public String SessionName
        {
            get { return sessionname; }
            set
            {
                sessionname = value;
                if (TunerMain != null && myTab != null)
                {
                    myTab.Text = sessionname;
                }
            }
        }
        private bool mapSession = false;
        public frmTunerMain TunerMain;
        public TabPage myTab;
        private TableData CurrentTd 
        { 
            get
            {
                TableData retVal = null;
                try
                {
                    if (DisplayMode == DispMode.Tree)
                    {
                        TreeViewMS tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                        foreach (TreeNode tn in tv.SelectedNodes)
                        {
                            Tnode tnode = (Tnode)tn.Tag;
                            if (tnode.NodeType == NType.Table)
                                return tnode.Td;
                        }
                    }
                    else
                    {
                        return (TableData)dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].DataBoundItem;
                    }
                }
                catch { }
                return retVal;

            }
        }
        private void frmTuner_Load(object sender, EventArgs e)
        {

            dataGridView1.DataSource = filteredTableDatas;
            extraoffsets = new List<ExtraOffset>();
            uPLogger.UpLogUpdated += UPLogger_UpLogUpdated;
            splitContainerListTree.Panel2Collapsed = true;
            splitContainerListTree.Dock = DockStyle.Fill;
            this.KeyDown += FrmTuner_KeyDown;
            //selectedCompareBin = "";
            SetWorkingMode();
            disableConfigAutoloadToolStripMenuItem.Checked = AppSettings.disableTunerAutoloadSettings;
            chkShowCategorySubfolder.Checked = AppSettings.TableExplorerUseCategorySubfolder;
            chkAutoMulti1d.Checked = AppSettings.TunerAutomulti1d;
            numIconSize.Value = AppSettings.TableExplorerIconSize;
            numNaviMaxTablesPerNode.Value = AppSettings.NavigatorMaxTablesPerNode;
            numNaviMaxTablesTotal.Value = AppSettings.NavigatorMaxTablesTotal;
            chkShowTableCount.Checked = AppSettings.TunerShowTableCount;
            radioTreeMode.Checked = AppSettings.TunerTreeMode;
            radioListMode.Checked = !AppSettings.TunerTreeMode;
            autoresizeToolStripMenuItem.Checked = AppSettings.TunerAutoresizeColumns;
            autosaveColumnsToolStripMenuItem.Checked = AppSettings.TunerAutoSaveColumns;
            enableExtraoffsetButtonsToolStripMenuItem.Checked = AppSettings.TunerEnableExtraOffsetButtons;
            chkShowTreeHover.Checked = AppSettings.TunerTreeUseMouseHover;
            SelectDispMode();
            LoadColumnPresetFiles();

            if (AppSettings.MainWindowPersistence && hstForm != null)
            {
                if (AppSettings.TunerWindowSize.Width > 0 || AppSettings.TunerWindowSize.Height > 0)
                {
                    this.WindowState = AppSettings.TunerWindowState;
                    if (this.WindowState == FormWindowState.Minimized)
                    {
                        this.WindowState = FormWindowState.Normal;
                    }
                    this.Location = AppSettings.TunerWindowLocation;
                    this.Size = AppSettings.TunerWindowSize;
                }
                if (AppSettings.TunerLogWindowSize.Width > 0 || AppSettings.TunerLogWindowSize.Height > 0)
                {
                    this.splitContainerListView.SplitterDistance = AppSettings.TunerLogWindowSize.Width;
                    this.splitContainer1.SplitterDistance = AppSettings.TunerLogWindowSize.Height;
                }
                if (AppSettings.TunerListModeTreeWidth > 0)
                    splitContainerListMode.SplitterDistance = AppSettings.TunerListModeTreeWidth;

            }

            if (frmpatcher == null)
                patcherToolStripMenuItem.Visible = true;
            else
                patcherToolStripMenuItem.Visible = false;


            comboFilterBy.Text = "TableName";
            if (PCM != null && PCM.tableDatas.Count > 0)
            {
                filteredTableDatas.AddRange(PCM.tableDatas);
            }
            dataGridView1.AllowUserToAddRows = false;

            this.AllowDrop = true;
            this.DragEnter += FrmTuner_DragEnter;
            this.DragDrop += FrmTuner_DragDrop;

            dataGridView1.EditingControlShowing += new DataGridViewEditingControlShowingEventHandler(dataGridView1_EditingControlShowing);
            dataGridView1.CellEndEdit += DataGridView1_CellEndEdit;
            dataGridView1.KeyUp += DataGridView1_KeyUp;
            dataGridView1.UserAddedRow += DataGridView1_UserAddedRow;
            dataGridView1.CellValidating += DataGridView1_CellValidating;
            dataGridTrashBin.DataError += DataGridTrashBin_DataError;
            revToolStripMenuItem.MouseHover += RevToolStripMenuItem_MouseHover;
            fwdToolStripMenuItem.MouseHover += RevToolStripMenuItem_MouseHover;
            revToolStripMenuItem.MouseDown += NaviMenuItem_MouseDown; 
            fwdToolStripMenuItem.MouseDown += NaviMenuItem_MouseDown;
            txtFilter.TextChanged += txFilter_TextChanged;
            if (hstForm != null)
            {
                splitContainerListMode.SplitterDistance = 200;
                this.splitContainer1.SplitterDistance = (int)(0.7 * splitContainer1.Width);
                histogramTableSelectionEnabled = true;
            }
            this.chkShowTreeHover.CheckedChanged += new System.EventHandler(this.chkShowTreeHover_CheckedChanged);

            txtDescription.MouseDoubleClick += TxtDescription_MouseDoubleClick;
            txtDescription.MouseMove += TxtDescription_MouseMove;
            txtDescription.MouseLeave += TxtDescription_MouseLeave;

            treemodeToolStripMenuItem.Click += (sender1, e1) => RestorePath_Click(sender1,e1,DispMode.Tree);
            listmodeToolStripMenuItem.Click += (sender1, e1) => RestorePath_Click(sender1,e1,DispMode.List);

            radioListMode.MouseDown += RadioListMode_MouseDown;
            radioTreeMode.MouseDown += RadioTreeMode_MouseDown;
        }

        private void DataGridTrashBin_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            
        }

        private void RadioTreeMode_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Right)
                {
                    this.radioTreeMode.CheckedChanged -= new System.EventHandler(this.radioTreeMode_CheckedChanged);
                    List<TableData> tds = GetSelectedTableTds();
                    TreeViewMS tv = treeView1;
                    List<string> path = TreeParts.GetCurrentNodePath(tv);
                    path.Insert(0,tds[0].TableName);
                    radioTreeMode.Checked = true;
                    SelectTreemode();
                    tabControl1.SelectedTab = tabMultiTree;
                    tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                    AppSettings.TunerTreeMode = true;
                    AppSettings.Save();
                    FilterTables(false);
                    TreeParts.RestoreNodePath(tv, path, PCM);
                    this.radioTreeMode.CheckedChanged += new System.EventHandler(this.radioTreeMode_CheckedChanged);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner line " + line + ": " + ex.Message);
            }
        }

        private void RadioListMode_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Right)
                {
                    this.radioTreeMode.CheckedChanged -= new System.EventHandler(this.radioTreeMode_CheckedChanged);
                    List<TableData> tds = GetSelectedTableTds();
                    TreeViewMS tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                    List<string> path = TreeParts.GetCurrentNodePath(tv);
                    radioListMode.Checked = true;
                    SelectListMode();
                    AppSettings.TunerTreeMode = false;
                    AppSettings.Save();
                    FilterTables(false);
                    TreeParts.RestoreNodePath(treeView1, path, PCM);
                    if (tds.Count > 0)
                    {
                        for (int r = 0; r < dataGridView1.Rows.Count; r++)
                        {
                            TableData td = (TableData)dataGridView1.Rows[r].DataBoundItem;
                            if (td.guid == tds[0].guid)
                            {
                                dataGridView1.Rows[r].Cells[0].Selected = true;
                                dataGridView1.CurrentCell = dataGridView1.Rows[r].Cells[0];
                                break;
                            }
                        }
                    }
                    this.radioTreeMode.CheckedChanged += new System.EventHandler(this.radioTreeMode_CheckedChanged);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner line " + line + ": " + ex.Message);
            }
        }

        private void TxtDescription_MouseLeave(object sender, EventArgs e)
        {
            txtDescription.Cursor = Cursors.IBeam;
        }
        
        private void TxtDescription_MouseMove(object sender, MouseEventArgs e)
        {
            int charIndex = txtDescription.GetCharIndexFromPosition(e.Location);

            // Guard: verify the char's actual position is near the mouse
            Point charPos = txtDescription.GetPositionFromCharIndex(charIndex);
            bool nearChar = Math.Abs(charPos.X - e.X) < 10 && Math.Abs(charPos.Y - e.Y) < 20;

            bool overLink = nearChar && tablelinks.Any(link => charIndex >= link.StartIndex && charIndex <= link.EndIndex);

            txtDescription.Cursor = overLink ? Cursors.Hand : Cursors.IBeam;
        }

        private class AhoCorasick
        {
            private readonly Dictionary<long, int> edges = new Dictionary<long, int>();
            private readonly List<int> fail = new List<int> { 0 };
            private readonly List<int> outLink = new List<int> { 0 };      //Nearest fail-ancestor with output
            private readonly List<List<int>> outputs = new List<List<int>> { null };
            private readonly List<int> parent = new List<int> { 0 };
            private readonly List<char> chr = new List<char> { '\0' };
            private readonly List<int> depth = new List<int> { 0 };

            private static long Key(int node, char c) { return ((long)node << 16) | c; }

            public void Add(string word, int id)
            {
                int node = 0;
                foreach (char c in word)
                {
                    int next;
                    if (!edges.TryGetValue(Key(node, c), out next))
                    {
                        next = fail.Count;
                        edges[Key(node, c)] = next;
                        fail.Add(0);
                        outLink.Add(0);
                        outputs.Add(null);
                        parent.Add(node);
                        chr.Add(c);
                        depth.Add(depth[node] + 1);
                    }
                    node = next;
                }
                if (outputs[node] == null)
                    outputs[node] = new List<int>();
                outputs[node].Add(id);
            }

            public void Build()
            {
                //Process nodes in depth order so fail[parent] is always ready
                int[] order = Enumerable.Range(1, fail.Count - 1).OrderBy(v => depth[v]).ToArray();
                foreach (int v in order)
                {
                    int p = parent[v];
                    char c = chr[v];
                    int f = 0;
                    if (p != 0)
                    {
                        f = fail[p];
                        while (true)
                        {
                            int t;
                            if (edges.TryGetValue(Key(f, c), out t)) { f = t; break; }
                            if (f == 0) break;
                            f = fail[f];
                        }
                    }
                    fail[v] = f;
                    outLink[v] = outputs[f] != null ? f : outLink[f];
                }
            }

            //Returns ids of all words found in text (may contain duplicates)
            public void Search(string text, List<int> hits)
            {
                int state = 0;
                foreach (char c in text)
                {
                    while (true)
                    {
                        int t;
                        if (edges.TryGetValue(Key(state, c), out t)) { state = t; break; }
                        if (state == 0) break;
                        state = fail[state];
                    }
                    int node = outputs[state] != null ? state : outLink[state];
                    while (node != 0)
                    {
                        hits.AddRange(outputs[node]);
                        node = outLink[node];
                    }
                }
            }
        }
        //Run in background after tablelist load and check if description includes tablenames
        private void FindTableLinks(PcmFile pcm)
        {
            Logger("Searching table references in background...");
            List<TableData> tds = pcm.tableDatas.ToList();   //Snapshot on UI thread
            Task.Factory.StartNew(() =>
            {
                try
                {
                    Stopwatch timer = Stopwatch.StartNew();

                    //names[i] = canonical table name, all its searchable forms go to the automaton
                    List<string> names = new List<string>();
                    AhoCorasick ac = new AhoCorasick();
                    HashSet<string> seen = new HashSet<string>();
                    int counter = 0;
                    foreach (TableData td in tds)
                    {
                        string n = td.TableName;
                        if (string.IsNullOrEmpty(n) || !seen.Add(n))
                            continue;
                        int id = names.Count;
                        names.Add(n);
                        ac.Add(n, id);
                        int idx = n.IndexOf(" - ", StringComparison.Ordinal);
                        if (idx > 0)
                        {
                            string head = "{" + n.Substring(0, idx) + "}";
                            string tail = n.Substring(idx + 3);
                            ac.Add(head + " \"" + tail + "\"", id);
                            ac.Add(head + " " + tail, id);
                        }
                    }
                    ac.Build();

                    List<int> hits = new List<int>();
                    foreach (TableData xTd in tds)
                    {
                        string text = (xTd.TableDescription ?? "") + "\0" + (xTd.ExtraDescription ?? "");
                        if (text.Length < 2)
                            continue;
                        hits.Clear();
                        ac.Search(text, hits);
                        if (hits.Count == 0)
                            continue;
                        hits.Sort();               //Same order as names list
                        int prev = -1;
                        foreach (int id in hits)
                        {
                            if (id == prev)
                                continue;
                            prev = id;
                            if (!xTd.LinkTables.Contains(names[id]))
                            {
                                xTd.LinkTables.Add(names[id]);
                                counter++;
                            }
                        }
                    }
                    timer.Stop();
                    string msg = "Table reference search done for: " + Path.GetFileName(pcm.FileName) +
                        " (" + timer.Elapsed.TotalMilliseconds.ToString("#,##0") + " ms, found " + counter.ToString() + " links)";
                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        this.BeginInvoke((MethodInvoker)delegate () { Logger(msg); });
                    }
                }
                catch (Exception ex)
                {
                    var st = new StackTrace(ex, true);
                    var frame = st.GetFrame(st.FrameCount - 1);
                    var line = frame.GetFileLineNumber();
                    Debug.WriteLine("Error, frmTuner line " + line + ": " + ex.Message);
                }
            });
        }
        private void TxtDescription_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Clicks == 1 && e.Button == MouseButtons.Left)
            {
                int position = txtDescription.GetCharIndexFromPosition(new Point(e.X, e.Y));
                foreach(TableLink tl in tablelinks)
                {
                    if (position >= tl.StartIndex && position <= tl.EndIndex)
                    {
                        foreach(PcmFile xPCM in LoadedPcms)
                        {
                            if (xPCM.FileName == tl.FileName)
                            {
                                foreach (TableData td in xPCM.tableDatas)
                                {
                                    if (td.TableName == tl.TableName) // || td.ExtraTableName == tl.TableName)
                                    {
                                        List<TableData> tds = new List<TableData>();
                                        tds.Add(td);
                                        OpenTableEditor(tds, true);
                                        return;
                                    }
                                }
                            }
                        }

                    }
                }
            }
        }

        private void FrmTuner_KeyDown(object sender, KeyEventArgs e)
        {
            foreach (ExtraOffsetKeymap map in ExtraOffsetKeymaps)
            {
                if (e.KeyCode == map.KeyCode)
                {
                    if (map.Function != ExtraOffsetFunction.EnableButtons && AppSettings.TunerEnableExtraOffsetButtons == false)
                    {
                        return;
                    }
                    switch (map.Function)
                    {
                        case ExtraOffsetFunction.FindPrevious:
                            FindExtraOffset(false);
                            break;
                        case ExtraOffsetFunction.FindNext:
                            FindExtraOffset(true);
                            break;
                        case ExtraOffsetFunction.OffsetPlus:
                            numExtraOffset.Value += 1;
                            break;
                        case ExtraOffsetFunction.OffsetMinus:
                            numExtraOffset.Value -= 1;
                            break;
                        case ExtraOffsetFunction.CopyFromTest:
                            numExtraOffset.Value = numExtraOffsetTest.Value;
                            break;
                        case ExtraOffsetFunction.CopyToTest:
                            numExtraOffsetTest.Value = numExtraOffset.Value;
                            break;
                        case ExtraOffsetFunction.TestOffsetMinus:
                            numExtraOffsetTest.Value -= 1;
                            break;
                        case ExtraOffsetFunction.TestOffsetPlus:
                            numExtraOffsetTest.Value += 1;
                            break;
                        case ExtraOffsetFunction.NextTable:
                            TestOffset(1);
                            break;
                        case ExtraOffsetFunction.PreviousTable:
                            TestOffset(-1);
                            break;
                        case ExtraOffsetFunction.TestOffset:
                            TestOffset(0);
                            break;
                        case ExtraOffsetFunction.Apply:
                            ApplyExtraOffset();
                            break;
                        case ExtraOffsetFunction.Cancel:
                            numExtraOffsetTest.Value = 0;
                            break;
                        case ExtraOffsetFunction.DisableButtons:
                            enableExtraoffsetButtonsToolStripMenuItem.Checked = false;
                            AppSettings.TunerEnableExtraOffsetButtons = false;
                            AppSettings.Save();
                            break;
                        case ExtraOffsetFunction.EnableButtons:
                            enableExtraoffsetButtonsToolStripMenuItem.Checked = true;
                            AppSettings.TunerEnableExtraOffsetButtons = true;
                            AppSettings.Save();
                            break;
                        case ExtraOffsetFunction.OpenTable:
                            OpenTableEditor();
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        private bool IsSessionModified()
        {
            bool modified = false;
            try
            {
                if (currentFileToolStripMenuItem.DropDownItems.Count == 0)
                {
                    return false;
                }
                if (string.IsNullOrEmpty(SessionName))
                {
                    return true;
                }
                string originalSesname = SessionName;
                string tmpsession = SessionName + "-tmp-" + DateTime.Now.ToString("HH-MM-dd-HH-ss-ffff");
                string tmpFolder = Path.Combine(Application.StartupPath, "TunerSessions", tmpsession);
                string sesFodler = Path.Combine(Application.StartupPath, "TunerSessions", SessionName);
                SaveSession(tmpsession, false);
                SessionName = originalSesname; //Return original session name
                DirectoryInfo d = new DirectoryInfo(sesFodler);
                FileInfo[] Files = d.GetFiles("*.*", SearchOption.AllDirectories);
                DirectoryInfo d2 = new DirectoryInfo(tmpFolder);
                FileInfo[] tmpFiles = d2.GetFiles("*.*", SearchOption.AllDirectories);

                if (Files.Length != tmpFiles.Length)
                {
                    modified = true;
                }
                else
                {
                    for (int f = 0; f < Files.Length; f++)
                    {
                        if (Files[f].Length != tmpFiles[f].Length)
                        {
                            modified = true;
                            break;
                        }
                        byte[] content1 = File.ReadAllBytes(Files[f].FullName);
                        byte[] content2 = File.ReadAllBytes(tmpFiles[f].FullName);
                        if (!content1.SequenceEqual(content2))
                        {
                            modified = true;
                            break;
                        }
                    }
                }
                foreach (FileInfo f in tmpFiles)
                {
                    File.Delete(f.FullName);
                }
                Directory.Delete(tmpFolder);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner line " + line + ": " + ex.Message);
            }
            return modified;
        }
        private void frmTuner_FormClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (AppSettings.ConfirmProgramExit)
            {

                if (IsSessionModified())
                {
                    string title;
                    if (string.IsNullOrEmpty(SessionName))
                        title = "Save session?";
                    else
                        title = "Save session: " + SessionName + " ?";
                    DialogResult result = MessageBox.Show("Save session before closing?\nCancel=Don't close", title, MessageBoxButtons.YesNoCancel);
                    if (result == DialogResult.Cancel)
                    {
                        e.Cancel = true;
                        return;
                    }
                    else if (result == DialogResult.Yes)
                    {
                        SaveSession(SessionName, true);
                    }
                }
                else if (currentFileToolStripMenuItem.DropDownItems.Count > 0)
                {
                    if (MessageBox.Show("Close Tuner?", "Exit now?", MessageBoxButtons.YesNo) == DialogResult.No)
                    {
                        e.Cancel = true;
                        return;
                    }
                }
            }
            if (AppSettings.MainWindowPersistence && hstForm != null)
            {
                AppSettings.TunerWindowState = this.WindowState;
                if (this.WindowState == FormWindowState.Normal)
                {
                    AppSettings.TunerWindowLocation = this.Location;
                    AppSettings.TunerWindowSize = this.Size;
                }
                else
                {
                    AppSettings.TunerWindowLocation = this.RestoreBounds.Location;
                    AppSettings.TunerWindowSize = this.RestoreBounds.Size;
                }
                Size logSize = new Size();
                logSize.Width = this.splitContainerListView.SplitterDistance;
                logSize.Height = this.splitContainer1.SplitterDistance;
                AppSettings.TunerLogWindowSize = logSize;
                AppSettings.TunerListModeTreeWidth = splitContainerListMode.SplitterDistance;
            }
            AppSettings.Save();
            if (PCM.BufModified())
            {
                DialogResult res = MessageBox.Show("File modified.\n\rSave modifications before closing?", "Save changes?", MessageBoxButtons.YesNoCancel);
                if (res == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
                if (res == DialogResult.Yes)
                {
                    Logger("Saving to file: " + PCM.FileName);
                    PCM.SaveBin(PCM.FileName);
                    Logger("File saved");
                }
            }
        }

        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress += new KeyPressEventHandler(Control_KeyPress);
        }

        private void Control_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dataGridView1.SelectedCells.Count == 0)
            {
                return;
            }
            int col = dataGridView1.SelectedCells[0].ColumnIndex;
            if (dataGridView1.Columns[col].Name == "ExtraOffset") 
            {
                if (e.KeyChar == (char)Keys.Space)
                {
                    dataGridView1.EndEdit();
                    TableData selTd = (TableData)dataGridView1.CurrentRow.DataBoundItem;
                    ShowTableDescription(PCM, selTd);
                    numExtraOffset.Value = selTd.extraoffset;
                    e.Handled = true;
                }
            }
        }

        private void UPLogger_UpLogUpdated(object sender, UPLogger.UPLogString e)
        {
            uPLogger.DisplayText(e.LogText, e.Bold, txtResult);
        }
        
        private void SortItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem sortItem = (ToolStripMenuItem)sender;
            sortItem.Checked = true;
            sortBy = sortItem.Name;
            foreach (ToolStripMenuItem mi in sortByToolStripMenuItem.DropDownItems)
            {
                if (mi.Name != sortItem.Name)
                    mi.Checked = false;
            }
            SortTables();
        }

        private void FrmTuner_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            List<string> fileList = new List<string>();
            foreach (string file in files)
                fileList.Add(file);
            OpenNewBinFile(false, fileList);
        }

        private void FrmTuner_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }
        public void SelectPCM()
        {
            try
            {
                this.Text = "Tuner " + PCM.FileName + PCM.ImageLabel;
                if (!string.IsNullOrEmpty(PCM.tunerFile))
                {
                    this.Text += " [" + PCM.tunerFile + "]";
                }
                PCM.SelectTableDatas(0, PCM.FileName);
                if (TunerMain != null)
                {
                    TunerMain.Text = this.Text;
                }
                RebuildTablelistMenu();
                if (PCM.Segments.Count > 0 && PCM.Segments[0].CS1Address.StartsWith("GM-V6"))
                    tinyTunerDBV6OnlyToolStripMenuItem.Enabled = true;
                else
                    tinyTunerDBV6OnlyToolStripMenuItem.Enabled = false;
                foreach (ToolStripMenuItem mi in currentFileToolStripMenuItem.DropDownItems)
                    mi.Checked = false;
                foreach (ToolStripMenuItem mi in findDifferencesToolStripMenuItem.DropDownItems)
                    mi.Enabled = true;
                foreach (ToolStripMenuItem mi in findDifferencesHEXToolStripMenuItem.DropDownItems)
                    mi.Enabled = true;

                //Find menu items by Tag: several open PcmFiles can share a file name (ECM + TCM of one .tun)
                foreach (ToolStripMenuItem fmi in addSegmentOffsetNodeToolStripMenuItem.DropDownItems)
                {
                    if (fmi.Tag == PCM)
                        fmi.Enabled = false;
                    else
                        fmi.Enabled = true;
                }
                ToolStripMenuItem cmpItem = FindTaggedMenuItem(findDifferencesToolStripMenuItem, PCM);
                if (cmpItem != null)
                    cmpItem.Enabled = false;
                ToolStripMenuItem cmpHexItem = FindTaggedMenuItem(findDifferencesHEXToolStripMenuItem, PCM);
                if (cmpHexItem != null)
                    cmpHexItem.Enabled = false;

                ToolStripMenuItem mitem = FindTaggedMenuItem(currentFileToolStripMenuItem, PCM);
                mitem.Checked = true;
                string tmpFL = currentBin;
                currentBin = GetFileLetter(mitem.Text);
                if (currentBin == selectedCompareBin)
                    selectedCompareBin = tmpFL;
                RefreshListModeTree();
                Navigate(0);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner line " + line + ": " + ex.Message);
            }
        }

        private void RefreshListModeTree()
        {
            treeView1.AfterSelect -= TreeView1_AfterSelect;
            FilterTables(false);
            treeView1.SelectedNodes.Clear();
            treeView1.Nodes.Clear();
            AddNodes(treeView1.Nodes, PCM, PCM.tableDatas, true);
            if (PCM.SelectedNode.ContainsKey(treeView1.Name))
            {
                List<string> path = PCM.SelectedNode[treeView1.Name];
                RestoreNodePath(treeView1, path, PCM);
            }
            treeView1.AfterSelect += TreeView1_AfterSelect;

        }

        public void LoadConfigforPCM(ref PcmFile newPCM)
        {
            try
            {
                if (!AppSettings.disableTunerAutoloadSettings)
                {
                    newPCM.AutoLoadTunerConfig();
                    if (newPCM.tunerFile == null || newPCM.tunerFile.Length == 0)
                    {
                        //ImportTableSeek(ref newPCM);
                        if (newPCM.Segments.Count > 0 && newPCM.Segments[0].CS1Address.StartsWith("GM-V6"))
                            ImportTinyTunerDB(ref newPCM);
                    }
                    ImportDTC(ref newPCM);
                    FindTableLinks(newPCM);
                    filteredTableDatas.Clear();
                    filteredTableDatas.AddRange(newPCM.tableDatas);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner line " + line + ": " + ex.Message);
            }
        }

        public void OpenTableEditor(List<TableData> tableTds = null, bool newWindow = false)
        {
            try
            {
                if (PCM.buf == null || PCM.buf.Length == 0)
                {
                    Logger("No file loaded");
                    return;
                }
                if (tableTds == null)
                    tableTds = new List<TableData>();
                if (tableTds.Count == 0)
                {
                    tableTds = GetSelectedTableTds();
                }
                if (tableTds == null || tableTds.Count == 0 || tableTds[0] == null)
                    return;
                TableData td = tableTds[0];
                if (!string.IsNullOrEmpty(td.Values) && td.Values.StartsWith("Patch:"))
                {
                    if (MessageBox.Show(td.TableDescription, "Apply patch?", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        ApplyTdPatch(td, ref PCM);
                    }
                    return;
                }
                else if (!string.IsNullOrEmpty(td.Values) && td.Values.StartsWith("TablePatch:"))
                {
                    if (MessageBox.Show(td.TableDescription, "Apply patch?", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        ApplyTdTablePatch(ref PCM, td);
                    }
                    return;
                }

                if (td.addrInt == uint.MaxValue)
                {
                    Logger("Table: " + td.TableName + ", No address defined!");
                    foreach (var x in splitTree.Panel2.Controls.OfType<Form>())
                    {
                            x.Close();
                    }
                    return;
                }

                if (!string.IsNullOrEmpty(td.OS) && !td.OS.Contains(PCM.OS) && !td.CompatibleOS.Contains("," + PCM.OS + ","))
                {
                    LoggerBold("WARNING! OS Mismatch, File OS: " + PCM.OS + ", config OS: " + td.OS);                
                }

                frmTableEditor frmT;
                if (DisplayMode == DispMode.Tree && !newWindow && splitTree.Panel2.Controls.Count > 0 && splitTree.Panel2.Controls[0].Name =="frmTableEditor")
                {
                    frmT = (frmTableEditor)splitTree.Panel2.Controls[0];
                    frmT.SaveOnExit();
                }
                else
                {
                    ClearPanel2(false,false);
                    frmT = new frmTableEditor(this);
                    if (DisplayMode == DispMode.Tree && !newWindow)
                    {
                        frmT.Dock = DockStyle.Fill;
                        frmT.FormBorderStyle = FormBorderStyle.None;
                        frmT.TopLevel = false;
                        splitTree.Panel2.Controls.Add(frmT);
                    }
                }
                if (DisplayMode == DispMode.List)
                {
                    frmT.tunerFilteredTables = filteredTableDatas.ToList();
                }
                else
                {
                    TreeViewMS tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                    Tnode tnode;
                    if (tv.SelectedNode.Parent == null)
                    {
                        tnode = (Tnode)tv.SelectedNode.Tag;
                    }
                    else
                    {
                        tnode = (Tnode)tv.SelectedNode.Parent.Tag;
                    }
                    frmT.tunerFilteredTables = tnode.filteredTds;
                }
                frmT.disableMultiTable = disableMultitableToolStripMenuItem.Checked;
                frmT.CleanUp();
                frmT.PrepareTable(PCM, td, tableTds, currentBin);
                foreach (ToolStripMenuItem mi in currentFileToolStripMenuItem.DropDownItems)
                {
                    PcmFile cmpPCM = (PcmFile)mi.Tag;
                    if (PCM.FileName != cmpPCM.FileName)
                    {
                        Logger("Adding file: " + Path.GetFileName(cmpPCM.FileName) + " to compare menu... ", false);
                        {
                            TableData xTd = null;
                            for (int y = 0; y < tableTds.Count; y++)
                            {
                                TableData tmpTd = tableTds[y];
                                xTd = FindTableData(tmpTd, cmpPCM.tableDatas);
                                if (xTd != null)
                                    break;
                            }
                            if (xTd == null)
                            {
                                LoggerBold("Table not found");
                            }
                            else
                            {
                                frmT.AddCompareFiletoMenu(cmpPCM,  mi.Text , selectedCompareBin);
                                if (PCM.configFile != cmpPCM.configFile)
                                {
                                    LoggerBold(Environment.NewLine + "Warning: file type different, results undefined!");
                                }
                                else
                                {
                                    Logger("[OK]");
                                }
                            }
                        }
                    }
                }
                frmT.Show();
                frmT.LoadTable();
                if (DisplayMode == DispMode.List)
                {
                    dataGridView1.Update();
                    dataGridView1.Refresh();
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        public void LoggerBold(string LogText, Boolean NewLine = true)
        {
            txtResult.SelectionFont = new Font(txtResult.Font, FontStyle.Bold);
            txtResult.AppendText(LogText);
            txtResult.SelectionFont = new Font(txtResult.Font, FontStyle.Regular);
            if (NewLine)
                txtResult.AppendText(Environment.NewLine);
        }

        public void Logger(string LogText, Boolean NewLine = true)
        {
            txtResult.AppendText(LogText);
            if (NewLine)
                txtResult.AppendText(Environment.NewLine);
            Application.DoEvents();
        }

        private void SaveBin()
        {
            try
            {
                if (PCM == null || PCM.buf == null | PCM.buf.Length == 0)
                {
                    Logger("Nothing to save");
                    return;
                }
                string fileName = SelectSaveFile(BinFilter, PCM.FileName);
                if (fileName.Length == 0)
                    return;

                Logger("Saving to file: " + fileName);
                ClearPanel2(false,true);
                PcmFile newPCM = PCM.ShallowCopy();
                newPCM.SaveBin(fileName);
                AddtoCurrentFileMenu(newPCM);
                PCM.ReloadBinFile();
                PCM = newPCM;
                SelectPCM();
                Logger("Done.");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void btnSaveBin_Click(object sender, EventArgs e)
        {
            SaveBin();
        }

        public void RefreshFast()
        {
            this.Invoke((MethodInvoker)delegate ()
            {
                dataGridView1.Update();
                dataGridView1.Refresh();
            });
        }

        private void RefreshCategories()
        {
            //Don't fire events when adding data to combobox!
            this.comboTableCategory.SelectedIndexChanged -= new System.EventHandler(this.comboTableCategory_SelectedIndexChanged);
            string selectedCat = comboTableCategory.Text;
            comboTableCategory.DataSource = null;
            categoryBindingSource.DataSource = null;
            categoryBindingSource.DataSource = PCM.tableCategories.OrderBy(x => x);
            comboTableCategory.DataSource = categoryBindingSource;
            comboTableCategory.Refresh();
            if (comboTableCategory.Items.Contains(selectedCat))
                comboTableCategory.Text = selectedCat;
            this.comboTableCategory.SelectedIndexChanged += new System.EventHandler(this.comboTableCategory_SelectedIndexChanged);
        }

        private void UpdateOriginList()
        {
            originToolStripMenuItem.DropDownItems.Clear();
            ToolStripMenuItem aitm = new ToolStripMenuItem("All");
            OriginItem oiAll = new OriginItem { Origin = "", File = "", Text = "All" };
            aitm.Tag = oiAll;
            originToolStripMenuItem.DropDownItems.Add(aitm);

            var files = PCM.tableDatas
                  .Where(t => !string.IsNullOrEmpty(t.OriginFile))
                  .GroupBy(t => t.OriginFile)
                  .Select(g => new { File = g.Key, Origin = g.First().Origin, Count = g.Count() })
                  .OrderBy(x => x.Origin).ThenBy(x => x.File)
                  .ToList();
            aitm.Click += Origin_Click;
            if (!string.IsNullOrEmpty(SelectedOrigin) && !files.Any(f => f.File == SelectedOrigin))
            {
                SelectedOrigin = "";        //File not loaded anymore => show all
                SetOriginText();
            }
            if (files.Count > 0)
                originToolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
            bool haveselected = false;
            if (string.IsNullOrEmpty(SelectedOrigin))
            {
                aitm.Checked = true;
                haveselected = true;
            }
            foreach (var f in files)
            {
                string origin = string.IsNullOrEmpty(f.Origin) ? "xml" : f.Origin;
                string txt = origin + ": " + f.File + "  (" + f.Count.ToString() + ")";
                ToolStripMenuItem mitm = new ToolStripMenuItem(txt);
                mitm.Tag = new OriginItem
                {
                    Origin = f.Origin,
                    File = f.File,
                    Text = txt
                };
                mitm.Click += Origin_Click;
                originToolStripMenuItem.DropDownItems.Add(mitm);
                if (SelectedOrigin == f.File)
                {
                    mitm.Checked = true;
                    haveselected = true;
                }
            }
            if (!haveselected)
            {
                aitm.Checked = true;
            }
        }

        private void SetOriginText()
        {
            if (string.IsNullOrEmpty(SelectedOrigin))
            {
                btnOriginFilter.Text = "All";
                List<TableData> tds = GetSelectedTableTds();
                if (tds.Count > 0)
                {
                    string origTxt = " [" + (string.IsNullOrEmpty(tds[0].Origin) ? "xml" : tds[0].Origin) +
                        (string.IsNullOrEmpty(tds[0].OriginFile) ? "" : ":" + tds[0].OriginFile + "]");

                    btnOriginFilter.Text += origTxt;
                }
            }
            else
            {
                btnOriginFilter.Text = SelectedOrigin;
            }

        }

        private void Origin_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem mitm = (ToolStripMenuItem)sender;
            OriginItem oi = (OriginItem)mitm.Tag;
            SelectedOrigin = oi.File;
            foreach (ToolStripItem ti in originToolStripMenuItem.DropDownItems)
            {
                ToolStripMenuItem itm = ti as ToolStripMenuItem;    //Skip separator
                if (itm != null)
                    itm.Checked = false;
            }
            mitm.Checked = true;
            SetOriginText();
            FilterTables(true);
        }

        public void RefreshTablelist(bool RestorePath)
        {
            try
            {
                this.dataGridView1.SelectionChanged -= new System.EventHandler(this.DataGridView1_SelectionChanged);

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                Guid selectedGuid = Guid.Empty;
                int selectedCol = 0;
                if (DisplayMode == DispMode.List && dataGridView1.CurrentRow != null)
                {
                    selectedGuid = ((TableData)dataGridView1.CurrentRow.DataBoundItem).guid;
                    selectedCol = dataGridView1.CurrentCell.ColumnIndex;
                }
                RefreshCategories();
                Application.DoEvents();
                List<string> currentPath = TreeParts.GetCurrentNodePath(treeView1);
                UpdateOriginList();
                FilterTables(RestorePath);
                treeView1.SelectedNodes.Clear();
                treeView1.Nodes.Clear();
                DrawingControl.SuspendDrawing(treeView1);
                TreeParts.AddNodes(treeView1.Nodes, PCM, filteredTableDatas.ToList(), true);
                if (RestorePath)
                {
                    TreeParts.RestoreNodePath(treeView1, currentPath, PCM);
                }
                if (selectedGuid != Guid.Empty)
                {
                    for (int r = 0; r< dataGridView1.Rows.Count; r++)
                    {
                        if (((TableData)dataGridView1.Rows[r].DataBoundItem).guid == selectedGuid)
                        {
                            Debug.WriteLine("Selecting cell: " + r.ToString() + ", " + selectedCol.ToString());
                            dataGridView1.CurrentCell = dataGridView1.Rows[r].Cells[selectedCol];
                            break;
                        }
                    }
                }
                DrawingControl.ResumeDrawing(treeView1);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner line " + line + ": " + ex.Message);
            }
        }

        private void ImportTableSeek(ref PcmFile PCM)
        {
            Logger("Importing tableseek...", false);
            Application.DoEvents();
            PCM.ImportSeekTables();
            Logger(" [OK]");
        }

        private void FillFilterby()
        {
            comboFilterBy.Items.Clear();
            TableData tdTmp = new TableData();
            comboFilterBy.Items.Add("All");
            foreach (ColumnOrder co in columnorder)
            {
                if (co.Visible || co.Column == "Address")
                {
                    ToolStripMenuItem sortItem = new ToolStripMenuItem(co.Column);
                    sortItem.Name = co.Column;
                    if (sortBy == co.Column)
                        sortItem.Checked = true;
                    sortByToolStripMenuItem.DropDownItems.Add(sortItem);
                    sortItem.Click += SortItem_Click;
                    comboFilterBy.Items.Add(co.Column);
                }
            }
        }
        private void ReorderColumns()
        {
            try
            {
                for (int c=0;c<columnorder.Count;c++)
                {
                    //if (dataGridView1.Columns.Count > c)
                    if (dataGridView1.Columns.Contains(columnorder[c].Column) && dataGridView1.Columns.Count > c)
                    {
                        dataGridView1.Columns[columnorder[c].Column].DisplayIndex = c;
                        dataGridView1.Columns[columnorder[c].Column].Visible = columnorder[c].Visible;
                        if (AppSettings.WorkingMode > 0 || AppSettings.TunerAutoresizeColumns)
                        {
                            dataGridView1.Columns[columnorder[c].Column].Width = columnorder[c].Width;
                        }
                    }
                }

                if (sortIndex < dataGridView1.Columns.Count)
                {
                    dataGridView1.Columns[sortIndex].HeaderCell.SortGlyphDirection = strSortOrder;
                }
                Debug.WriteLine("Reorder done");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner (reorder columns) , line " + line + ": " + ex.Message);
            }

        }
        private void SortTables()
        {
            try
            {
                int pos = dataGridView1.FirstDisplayedScrollingColumnIndex;
                this.dataGridView1.SelectionChanged -= new System.EventHandler(this.DataGridView1_SelectionChanged);
                DrawingControl.SuspendDrawing(dataGridView1);
                List<TableData> results = filteredTableDatas.ToList();
                if (strSortOrder == SortOrder.Ascending)
                    results = results.OrderBy(x => typeof(TableData).GetProperty(sortBy).GetValue(x, null)).ToList();
                else
                    results = results.OrderByDescending(x => typeof(TableData).GetProperty(sortBy).GetValue(x, null)).ToList();

                filteredTableDatas.Clear();
                filteredTableDatas.AddRange(results);
                dataGridView1.Invalidate();
                this.dataGridView1.SelectionChanged += new System.EventHandler(this.DataGridView1_SelectionChanged);
                DrawingControl.ResumeDrawing(dataGridView1);
                dataGridView1.Columns[sortIndex].HeaderCell.SortGlyphDirection = strSortOrder;
                FilterTree(true);
                dataGridView1.FirstDisplayedScrollingColumnIndex = pos;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner, line " + line + ": " + ex.Message);
            }
        }
        private void FilterTables(bool RestorePath)
        {
            try
            {
                if (PCM.tableDatas.Count == 0)
                {
                    filteredTableDatas.Clear();
                    dataGridView1.Invalidate();
                    if (tabControl1.SelectedTab.Controls.Count > 0)
                    {
                        TreeViewMS tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                        tv.Nodes.Clear();
                        ClearPanel2(false, true);
                    }
                    return;
                }
                this.dataGridView1.SelectionChanged -= new System.EventHandler(this.DataGridView1_SelectionChanged);
                DrawingControl.SuspendDrawing(dataGridView1);

                //if (PCM == null || PCM.fsize == 0) return;
                if (PCM == null || PCM.tableDatas == null)
                    return;
                //Save settings before reordering
                SaveGridLayout();
                List<TableData> compareList = PCM.tableDatas;
                if (DisplayMode == DispMode.List && !treeView1.Nodes["All"].IsSelected && !treeView1.Nodes["Patches"].IsSelected && treeView1.SelectedNodes.Count > 0)
                {
                    List<TableData> newTDList = new List<TableData>();
                    foreach (TreeNode tn in treeView1.SelectedNodes)
                    {
                        TreeParts.Tnode tnode = (TreeParts.Tnode)tn.Tag;
                        newTDList.AddRange(tnode.filteredTds);
                    }
                    compareList = newTDList;
                }
                if (!string.IsNullOrEmpty(SelectedOrigin))
                {
                    compareList = compareList.Where(X => X.OriginFile == SelectedOrigin).ToList();
                }
                Debug.WriteLine("Total table count: " + compareList.Count.ToString());
                if (showOnlyMappedTablesToolStripMenuItem.Checked)
                {
                    compareList = compareList.Where(X => X.ExtraOffset != "0" ).ToList();
                    Debug.WriteLine("Tables with Extra offset: " + compareList.Count.ToString());
                }
                if (!AppSettings.TunerShowUnitsUndefined || !AppSettings.TunerShowUnitsMetric || !AppSettings.TunerShowUnitsImperial)
                {
                    List<TableData> newTDList = new List<TableData>();
                    if (AppSettings.TunerShowUnitsUndefined)
                    {
                        newTDList.AddRange(compareList.Where(x => x.DispUnits == DisplayUnits.Undefined).ToArray());
                    }
                    if (AppSettings.TunerShowUnitsImperial)
                    {
                        newTDList.AddRange(compareList.Where(x => x.DispUnits == DisplayUnits.Imperial).ToArray());
                    }
                    if (AppSettings.TunerShowUnitsMetric)
                    {
                        newTDList.AddRange(compareList.Where(x => x.DispUnits == DisplayUnits.Metric).ToArray());
                    }
                    compareList = newTDList;
                }

                if (strSortOrder == SortOrder.Ascending)
                    compareList = compareList.OrderBy(x => typeof(TableData).GetProperty(sortBy).GetValue(x, null)).ToList();
                else
                    compareList = compareList.OrderByDescending(x => typeof(TableData).GetProperty(sortBy).GetValue(x, null)).ToList();

                IEnumerable<TableData> results = compareList;

                if (txtFilter.Text.Length > 0)
                {
                    string newStr = txtFilter.Text.Replace("OR", "|");
                    if (newStr.StartsWith("%difference:"))
                    {
                        string[] dparts = newStr.Split(':');
                        if (dparts.Length == 3)
                        {
                            PcmFile cmpPcm1 = null;
                            PcmFile cmpPcm2 = null;
                            for (int m = 0; m < currentFileToolStripMenuItem.DropDownItems.Count; m++)
                            {
                                ToolStripItem ti = currentFileToolStripMenuItem.DropDownItems[m];
                                if (ti.Text.StartsWith(dparts[1]))
                                {
                                    cmpPcm1 = (PcmFile)ti.Tag;
                                }
                                if (ti.Text.StartsWith(dparts[2]))
                                {
                                    cmpPcm2 = (PcmFile)ti.Tag;
                                }
                            }
                            if (cmpPcm1 == null)
                            {
                                Debug.WriteLine("Bin " + dparts[1] + " missing");
                                return;
                            }
                            if (cmpPcm2 == null)
                            {
                                Debug.WriteLine("Bin " + dparts[2] + " missing");
                                return;
                            }
                            List<TableData> newTDList = new List<TableData>();
                            for (int t=0;t< compareList.Count();t++)
                            {
                                TableData cmpTd2 = FindTableData(compareList[t], cmpPcm2.tableDatas);
                                if (!CompareTables(compareList[t],cmpTd2,cmpPcm1,cmpPcm2))
                                {
                                    newTDList.Add(compareList[t]);
                                }
                            }
                            compareList = newTDList;
                            results = compareList;
                        }
                    }
                    else if (newStr.Contains("|"))
                    {
                        string[] orStr = newStr.Split('|');
                        List<TableData> newTDList = new List<TableData>();
                        TableData tdTmp = new TableData();
                        if (comboFilterBy.Text == "All")
                        {
                            foreach (var prop in tdTmp.GetType().GetProperties())
                            {
                                foreach (string orS in orStr)
                                {
                                    List<TableData> tmpRes = FilterTdList(results, orS.Trim(), prop.Name, caseSensitiveFilteringToolStripMenuItem.Checked);
                                    foreach (TableData td in tmpRes)
                                    {
                                        bool isInList = false;
                                        foreach (TableData nTd in newTDList)
                                        {
                                            if (td.guid == nTd.guid)
                                            {
                                                isInList = true;
                                                break;
                                            }
                                        }
                                        if (!isInList)
                                            newTDList.Add(td);
                                    }
                                }
                            }
                        }
                        else
                        {
                            foreach (string orS in orStr)
                            {
                                List<TableData> tmpRes = FilterTdList(results, orS.Trim(), comboFilterBy.Text, caseSensitiveFilteringToolStripMenuItem.Checked);
                                foreach (TableData td in tmpRes)
                                    newTDList.Add(td);
                            }
                        }
                        results = newTDList;
                    }
                    else
                    {
                        newStr = txtFilter.Text.Replace("AND", "&");
                        string[] andStr = newStr.Split('&');
                        if (comboFilterBy.Text == "All")
                        {
                            List<TableData> newTDList = new List<TableData>();
                            TableData tdTmp = new TableData();
                            foreach (var prop in tdTmp.GetType().GetProperties())
                            {
                                Debug.WriteLine(prop.Name);
                                List<TableData> tmpRes = results.ToList();
                                foreach (string sStr in andStr)
                                {
                                    tmpRes = FilterTdList(tmpRes, sStr, prop.Name, caseSensitiveFilteringToolStripMenuItem.Checked);
                                }
                                foreach (TableData td in tmpRes)
                                {
                                    bool isInList = false;
                                    foreach (TableData nTd in newTDList)
                                    {
                                        if (td.guid == nTd.guid)
                                        {
                                            isInList = true;
                                            break;
                                        }
                                    }
                                    if (!isInList)
                                        newTDList.Add(td);
                                }
                            }
                            results = newTDList;
                        }
                        else
                        {
                            foreach (string sStr in andStr)
                            {
                                results = FilterTdList(results, sStr, comboFilterBy.Text, caseSensitiveFilteringToolStripMenuItem.Checked);
                            }
                        }
                    }
                }

                if (!showTablesWithEmptyAddressToolStripMenuItem.Checked)
                {
                    Debug.WriteLine("Filtering tables with empty address");
                    results = results.Where(t => t.addrInt < uint.MaxValue);
                    Debug.WriteLine("OK");
                }

                string cat = comboTableCategory.Text;
                if (cat != "_All" && cat != "")
                {
                    Debug.WriteLine("Filtering tablesby category");
                    if (cat.StartsWith("Seg-"))
                    {
                        string seg = cat.Substring(4, cat.Length - 4);
                        int segNr = 0;
                        for (int s = 0; s < PCM.segmentinfos.Length; s++)
                            if (PCM.segmentinfos[s].Name == seg)
                                segNr = s;
                        uint addrStart = PCM.segmentAddressDatas[segNr].SegmentBlocks[0].Start;
                        uint addrEnd = PCM.segmentAddressDatas[segNr].SegmentBlocks[PCM.segmentAddressDatas[segNr].SegmentBlocks.Count - 1].End;
                        results = results.Where(t => t.addrInt >= addrStart && t.addrInt <= addrEnd);
                    }
                    else
                    {
                        results = results.Where(t => t.Category.ToLower() == comboTableCategory.Text.ToLower());
                    }
                    Debug.WriteLine("OK");
                }
                filteredTableDatas.Clear();
                filteredTableDatas.AddRange(results);
                if (DisplayMode == DispMode.Tree)
                {
                    FilterTree(RestorePath);
                }
                else 
                {
                    dataGridView1.DataSource = filteredTableDatas;
                    dataGridView1.Invalidate();
                    if (RestorePath && PCM.LastListmodeTable != Guid.Empty)
                    {
                        for (int r = 0; r < dataGridView1.Rows.Count; r++)
                        {
                            TableData rTd = (TableData)dataGridView1.Rows[r].DataBoundItem;
                            if (rTd.guid == PCM.LastListmodeTable)
                            {
                                dataGridView1.CurrentCell = dataGridView1.Rows[r].Cells[0];
                                break;
                            }
                        }
                    }
                    ReorderColumns();
                }
                txtDescription.Text = "";
                this.dataGridView1.SelectionChanged += new System.EventHandler(this.DataGridView1_SelectionChanged);
                Debug.WriteLine("Enable drawings");
                DrawingControl.ResumeDrawing(dataGridView1);
                Debug.WriteLine("OK");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();

                Debug.WriteLine("frmTuner, line: " + line + ", " + ex.Message);
            }

        }

        private void DataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //Debug.WriteLine("End edit");
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Category" || dataGridView1.Columns[e.ColumnIndex].Name == "ExtraCatefories")
            {
                Debug.WriteLine("Refresh cats");
                RefreshCategories();
            }
            this.Refresh();
        }

        private void FilterTree(bool RestorePath)
        {
            try
            {
                Debug.WriteLine("Filter tree, RestorePath: " + RestorePath.ToString());
                if (DisplayMode != DispMode.Tree)
                {
                    return;
                }
                if (tabControl1.SelectedTab == null)
                    tabControl1.SelectedTab = tabMultiTree;
                DrawingControl.SuspendDrawing(treeView1);
                if (tabControl1.SelectedTab == tabDimensions)
                    LoadDimensions();
                else if (tabControl1.SelectedTab == tabValueType)
                    LoadValueTypes();
                else if (tabControl1.SelectedTab == tabCategory)
                    LoadCategories();
                else if (tabControl1.SelectedTab == tabSegments)
                    LoadSegments();
                else if (tabControl1.SelectedTab == tabMultiTree)
                    LoadMultiTree();
                DrawingControl.ResumeDrawing(treeView1);
                if (tabControl1.SelectedTab.Controls[0].GetType() != typeof(TreeViewMS))
                {
                    Debug.WriteLine("control 0 is not TreeViewMS (" + tabControl1.SelectedTab.Controls[0].GetType().ToString() + ")");
                    return;
                }
                TreeViewMS tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                if (PCM.SelectedNode.ContainsKey(tv.Name) && RestorePath && !Navigating)
                {
                    Debug.WriteLine("FilterTree, restoring path");
                    List<string> path = PCM.SelectedNode[tv.Name];
                    if (path != null && tabControl1.SelectedTab != tabSettings && tabControl1.SelectedTab != tabFileInfo && tabControl1.SelectedTab != tabPatches)
                    {
                        RestoreNodePath(tv, path, PCM);
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();

                Debug.WriteLine("frmTuner, line: " + line + ", " + ex.Message);
            }
        }
        private void comboTableCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            Debug.WriteLine("comboTableCategory_SelectedIndexChanged");
            RefreshTablelist(true);
        }

        private void ImportTinyTunerDB(ref PcmFile _PCM)
        {
            TinyTuner tt = new TinyTuner();
            Logger("Reading TinyTuner DB...", false);
            Logger(tt.ReadTinyDBtoTableData(_PCM, _PCM.tableDatas));

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void loadXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PCM.LoadTableList();
            FindTableLinks(PCM);
            comboTableCategory.Text = "_All";
            RebuildTablelistMenu();     //List may be renamed after loaded file
            RefreshTablelist(false);
        }

        private void saveXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.EndEdit();
            PCM.SaveTableList("");
        }

        private void saveBINToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Logger("Saving to file: " + PCM.FileName);
            ClearPanel2(false,true);
            PCM.SaveBin(PCM.FileName);
            Logger("Done.");
        }

        private void ImportDTC(ref PcmFile _PCM)
        {
            try
            {
                Logger("Importing DTC codes...", false);
                TableData tdTmp = new TableData();
                tdTmp.ImportDTC(_PCM, ref _PCM.tableDatas,true);
                tdTmp.ImportDTC(_PCM, ref _PCM.tableDatas, false);
                Logger(" [OK]");
                //FilterTables(true);
                RefreshTablelist(true);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner importDTC, line " + line + ": " + ex.Message);
            }
        }

        private void clearTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PCM.tableDatas.Count > 0 && MessageBox.Show(this, "Clear all " + PCM.tableDatas.Count.ToString() + " tables from tablelist \"" + PCM.CurrentTableListDisplayName + "\"?",
                "Clear tablelist", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            PCM.ClearTableList();
            RefreshTablelist(false);
        }

        private void EnableTreeModeAxisMenus(TableData selTd)
        {
            if (selTd.ColumnHeaders.ToLower().StartsWith("table:") || selTd.ColumnHeaders.ToLower().StartsWith("guid:"))
            {
                xAxisToolStripMenuItem.Enabled = true;
            }
            else
            {
                xAxisToolStripMenuItem.Enabled = false;
            }
            if (selTd.RowHeaders.ToLower().StartsWith("table:") || selTd.RowHeaders.ToLower().StartsWith("guid:"))
            {
                yAxisToolStripMenuItem.Enabled = true;
            }
            else
            {
                yAxisToolStripMenuItem.Enabled = false;
            }
            if (selTd.Math.ToLower().Contains("table:"))
            {
                mathToolStripMenuItem.Enabled = true;
            }
            else
            {
                mathToolStripMenuItem.Enabled = false;
            }
        }

        private void EnableAxisTableMenus(TableData selTd)
        {
            if (selTd.ColumnHeaders.ToLower().StartsWith("table:") || selTd.ColumnHeaders.ToLower().StartsWith("guid:"))
            {
                editXaxisTableToolStripMenuItem.Enabled = true;
                openXaxisTableToolStripMenuItem.Enabled = true;
            }
            else
            {
                editXaxisTableToolStripMenuItem.Enabled = false;
                openXaxisTableToolStripMenuItem.Enabled = false;
            }

            if (selTd.RowHeaders.ToLower().StartsWith("table:") || selTd.RowHeaders.ToLower().StartsWith("guid:"))
            {
                editYaxisTableToolStripMenuItem.Enabled = true;
                openYaxisTableToolStripMenuItem.Enabled = true;
            }
            else
            {
                editYaxisTableToolStripMenuItem.Enabled = false;
                openYaxisTableToolStripMenuItem.Enabled = false;
            }
            if (selTd.Math.ToLower().Contains("table:"))
            {
                editMathtableToolStripMenuItem.Enabled = true;
                openMathtableToolStripMenuItem.Enabled = true;
            }
            else
            {
                editMathtableToolStripMenuItem.Enabled = false;
                openMathtableToolStripMenuItem.Enabled = false;
            }

        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Left)
                {
                    SaveCurrentPath(treeView1);
                }
                if (AppSettings.WorkingMode > 0 && dataGridView1.SelectedCells.Count > 0 && e.Button == MouseButtons.Right)
                {
                    TableData sTd = (TableData)dataGridView1.CurrentRow.DataBoundItem;
                    contextMenuStrip1.Show(Cursor.Position.X, Cursor.Position.Y);
                    EnableAxisTableMenus(sTd);
                }
            }
            catch { }
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridView g = sender as DataGridView;
            if (g != null)
            {
                Point p = g.PointToClient(MousePosition);
                DataGridView.HitTestInfo hti = g.HitTest(p.X, p.Y);
                if (hti.Type != DataGridViewHitTestType.ColumnHeader && hti.Type != DataGridViewHitTestType.RowHeader)
                    OpenTableEditor();
            }
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //Copy to clipboard
                CopyToClipboard();

                //Clear selected cells
                foreach (DataGridViewCell dgvCell in dataGridView1.SelectedCells)
                    dgvCell.Value = string.Empty;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Perform paste Operation
            PasteClipboardValue();
        }

        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = dataGridView1.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            try
            {
                //Show Error if no cell is selected
                if (dataGridView1.SelectedCells.Count == 0)
                {
                    MessageBox.Show("Please select a cell", "Paste",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Get the starting Cell
                DataGridViewCell startCell = GetStartCell(dataGridView1);
                //Get the clipboard value in a dictionary
                Dictionary<int, Dictionary<int, string>> cbValue =
                        ClipBoardValues(Clipboard.GetText());

                int iRowIndex = startCell.RowIndex;
                foreach (int rowKey in cbValue.Keys)
                {
                    int iColIndex = startCell.ColumnIndex;
                    foreach (int cellKey in cbValue[rowKey].Keys)
                    {
                        //Check if the index is within the limit
                        if (iColIndex <= dataGridView1.Columns.Count - 1
                        && iRowIndex <= dataGridView1.Rows.Count - 1)
                        {
                            DataGridViewCell cell = dataGridView1[iColIndex, iRowIndex];

                            //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                            /*if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                                (!chkPasteToSelectedCells.Checked))*/
                            cell.Value = cbValue[rowKey][cellKey];
                        }
                        iColIndex++;
                    }
                    iRowIndex++;
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private DataGridViewCell GetStartCell(DataGridView dgView)
        {
            //get the smallest row,column index
            if (dgView.SelectedCells.Count == 0)
                return null;

            int rowIndex = dgView.Rows.Count - 1;
            int colIndex = dgView.Columns.Count - 1;

            foreach (DataGridViewCell dgvCell in dgView.SelectedCells)
            {
                if (dgvCell.RowIndex < rowIndex)
                    rowIndex = dgvCell.RowIndex;
                if (dgvCell.ColumnIndex < colIndex)
                    colIndex = dgvCell.ColumnIndex;
            }

            return dgView[colIndex, rowIndex];
        }

        private Dictionary<int, Dictionary<int, string>> ClipBoardValues(string clipboardValue)
        {
            Dictionary<int, Dictionary<int, string>>
            copyValues = new Dictionary<int, Dictionary<int, string>>();

            String[] lines = clipboardValue.Split('\n');

            for (int i = 0; i <= lines.Length - 1; i++)
            {
                copyValues[i] = new Dictionary<int, string>();
                String[] lineContent = lines[i].Split('\t');

                //if an empty cell value copied, then set the dictionary with an empty string
                //else Set value to dictionary
                if (lineContent.Length == 0)
                    copyValues[i][0] = string.Empty;
                else
                {
                    for (int j = 0; j <= lineContent.Length - 1; j++)
                        copyValues[i][j] = lineContent[j];
                }
            }
            return copyValues;
        }

        private void editTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<TableData> tableTds = GetSelectedTableTds();
            OpenTableEditor(tableTds, true);
        }

        private void ExportCSV()
        {
            try
            {
                string FileName = SelectSaveFile(CsvFilter);
                if (FileName.Length == 0)
                    return;
                Logger("Writing to file: " + Path.GetFileName(FileName), false);
                using (StreamWriter writetext = new StreamWriter(FileName))
                {
                    string row = "";
                    for (int i = 0; i < dataGridView1.Columns.Count; i++)
                    {
                        if (i > 0)
                            row += ";";
                        row += dataGridView1.Columns[i].HeaderText;
                    }
                    writetext.WriteLine(row);
                    for (int r = 0; r < (dataGridView1.Rows.Count - 1); r++)
                    {
                        row = "";
                        for (int i = 0; i < dataGridView1.Columns.Count; i++)
                        {
                            if (i > 0)
                                row += ";";
                            if (dataGridView1.Rows[r].Cells[i].Value != null)
                                row += dataGridView1.Rows[r].Cells[i].Value.ToString();
                        }
                        writetext.WriteLine(row);
                    }
                }
                Logger(" [OK]");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void ImportxperimentalCSV()
        {
            try
            {
                for (int i = 0; i < PCM.tableDatas.Count; i++)
                    PCM.tableDatas[i].addrInt = uint.MaxValue;
                string fileName = SelectFile("Select CSV File", CsvFilter);
                if (fileName.Length == 0)
                    return;
                Logger("Loading file: " + fileName, false);
                //string osNew = Path.GetFileName(FileName).Replace("Addresses-", "").Replace(".csv","");
                string osNew = "12587603";
                StreamReader sr = new StreamReader(fileName);
                string csvLine;
                while ((csvLine = sr.ReadLine()) != null)
                {
                    string[] cParts = csvLine.Split(',');
                    if (cParts.Length > 2)
                    {
                        string cat = cParts[0];
                        string name = cParts[1];
                        string addr = cParts[2];
                        bool found = false;
                        for (int i = 0; i < PCM.tableDatas.Count; i++)
                        {
                            if (PCM.tableDatas[i].Category == cat && PCM.tableDatas[i].TableName.ToLower() == name.ToLower())
                            {
                                PCM.tableDatas[i].Address = addr;
                                PCM.tableDatas[i].OS = osNew;
                                Debug.WriteLine(PCM.tableDatas[i].TableName);
                                //PCM.tableDatas[i].AddrInt = Convert.ToUInt32(addr, 16);
                                found = true;
                                break;
                            }
                        }
                        if (!found)
                        {
                            Debug.WriteLine(name + ": not found");
                            for (int i = 0; i < PCM.tableDatas.Count; i++)
                            {
                                if (cat.ToLower() == "protected" && PCM.tableDatas[i].TableName.ToLower() == name.ToLower())
                                {
                                    PCM.tableDatas[i].Address = addr;
                                    PCM.tableDatas[i].OS = osNew;
                                    //PCM.tableDatas[i].AddrInt = Convert.ToUInt32(addr, 16);
                                    found = true;
                                    Debug.WriteLine(name + ": PROTECTED");
                                    break;
                                }
                            }
                        }
                    }
                }
                //Fix table names:
                for (int i = 0; i < PCM.tableDatas.Count; i++)
                {
                    PCM.tableDatas[i].OS = osNew;
                    if (PCM.tableDatas[i].TableName.ToLower().StartsWith("ka_") || PCM.tableDatas[i].TableName.ToLower().StartsWith("ke_") || PCM.tableDatas[i].TableName.ToLower().StartsWith("kv_"))
                        PCM.tableDatas[i].TableName = PCM.tableDatas[i].TableName.Substring(3);
                }
                Logger(" [OK]");
                RefreshTablelist(false);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void txFilter_TextChanged(object sender, EventArgs e)
        {
            keyDelayCounter = 0;
            timerFilter.Enabled = true;
        }

        private void showTablesWithEmptyAddressToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (showTablesWithEmptyAddressToolStripMenuItem.Checked)
                showTablesWithEmptyAddressToolStripMenuItem.Checked = false;
            else
                showTablesWithEmptyAddressToolStripMenuItem.Checked = true;
            RefreshTablelist(true);
        }

        private void ShowFileInfo(PcmFile pcm, RichTextBox txtBox)
        {
            txtBox.SelectionFont = new Font(txtBox.Font, FontStyle.Bold);
            txtBox.AppendText(pcm.FileName + Environment.NewLine);
            txtBox.SelectionFont = new Font(txtBox.Font, FontStyle.Regular);
            for (int i = 0; i < pcm.Segments.Count; i++)
            {
                SegmentConfig S = pcm.Segments[i];
                if (S.Hidden)
                    continue;
                txtBox.AppendText(" " + pcm.segmentinfos[i].Name.PadRight(11));
                if (pcm.segmentinfos[i].PN.Length > 1)
                {
                    if (pcm.segmentinfos[i].Stock == "[stock]")
                        txtBox.AppendText(" PN: " + pcm.segmentinfos[i].PN.PadLeft(9));
                    else
                        txtBox.AppendText(" PN: " + pcm.segmentinfos[i].PN.PadLeft(9));
                }
                if (pcm.segmentinfos[i].Ver.Length > 1)
                    txtBox.AppendText(", Ver: " + pcm.segmentinfos[i].Ver.PadLeft(4));
                else
                    txtBox.AppendText(" ".PadLeft(11));
                if (pcm.segmentinfos[i].SegNr.Length > 0)
                    txtBox.AppendText(", Nr: " + pcm.segmentinfos[i].SegNr.PadLeft(3));
                else
                    txtBox.AppendText(" ".PadLeft(9));
                txtBox.AppendText("[" + pcm.segmentinfos[i].Address + "]");

                txtBox.AppendText(", Size: " + pcm.segmentinfos[i].Size.ToString());
                if (pcm.segmentinfos[i].ExtraInfo != null && pcm.segmentinfos[i].ExtraInfo.Length > 0)
                    txtBox.AppendText(Environment.NewLine + pcm.segmentinfos[i].ExtraInfo);
                txtBox.AppendText(Environment.NewLine);
            }
        }

        private void ImportXperimentalCsv2()
        {
            try
            {
                string FileName = SelectFile("Select CSV File", CsvFilter);
                if (FileName.Length == 0)
                    return;

                Logger("Loading file: " + FileName, false);
                StreamReader sr = new StreamReader(FileName);
                string csvLine;
                while ((csvLine = sr.ReadLine()) != null)
                {
                    string[] cParts = csvLine.Split(';');
                    if (cParts.Length > 2)
                    {
                        string cat = cParts[0];
                        string name = cParts[1];
                        string addr = cParts[2];
                        if (name.ToLower().StartsWith("ka_") || name.ToLower().StartsWith("ke_") || name.ToLower().StartsWith("kv_"))
                            name = name.Substring(3);

                        uint lastmask = uint.MaxValue;
                        uint addrInt = Convert.ToUInt32(addr, 16);
                        for (int i = 0; i < PCM.tableDatas.Count; i++)
                        {
                            if (PCM.tableDatas[i].Category == cat && PCM.tableDatas[i].TableName.ToLower().StartsWith(name.ToLower()))
                            {
                                if (name == "K_DYNA_AIR_COEFFICIENT")
                                {
                                    //PCM.tableDatas[i].Address = addrInt.ToString("X8");
                                    PCM.tableDatas[i].addrInt = addrInt;
                                    Debug.WriteLine(PCM.tableDatas[i].TableName + ": " + addrInt.ToString("X"));
                                    addrInt += 2;
                                }
                                else
                                {
                                    uint mask = Convert.ToUInt32(PCM.tableDatas[i].BitMask, 16);
                                    if (lastmask == uint.MaxValue)
                                        lastmask = mask;
                                    if (mask > lastmask)
                                    {
                                        addrInt++;
                                    }
                                    lastmask = mask;
                                    //PCM.tableDatas[i].Address = addrInt.ToString("X8");
                                    PCM.tableDatas[i].addrInt = addrInt;
                                    Debug.WriteLine(PCM.tableDatas[i].TableName + ": " + addrInt.ToString("X") + " mask: " + mask.ToString("X"));
                                }
                            }
                        }
                    }
                }
                Logger(" [OK]");
                RefreshTablelist(false);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void DataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (!e.Exception.Message.Contains("DataGridViewComboBoxCell"))
                Debug.WriteLine(e.Exception);
        }

        private void comboFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            Debug.WriteLine("comboFilterBy_SelectedIndexChanged");
            if (!string.IsNullOrEmpty(txtFilter.Text))
                RefreshTablelist(true);
            //FilterTables(true);
        }

        private void disableMultitableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            disableMultitableToolStripMenuItem.Checked = !disableMultitableToolStripMenuItem.Checked;
        }

        private void saveBinAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveBin();
        }

        private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                sortBy = dataGridView1.Columns[e.ColumnIndex].Name;
                sortIndex = e.ColumnIndex;
                strSortOrder = GetSortOrder(sortIndex);
                SortTables();
                //(dataGridView1.FirstDisplayedScrollingColumnIndex = e.ColumnIndex;
            }
        }

        private SortOrder GetSortOrder(int columnIndex)
        {
            try
            {
                if (dataGridView1.Columns[columnIndex].HeaderCell.SortGlyphDirection == SortOrder.Descending
                    || dataGridView1.Columns[columnIndex].HeaderCell.SortGlyphDirection == SortOrder.None)
                {
                    dataGridView1.Columns[columnIndex].HeaderCell.SortGlyphDirection = SortOrder.Ascending;
                    return SortOrder.Ascending;
                }
                else
                {
                    dataGridView1.Columns[columnIndex].HeaderCell.SortGlyphDirection = SortOrder.Descending;
                    return SortOrder.Descending;
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner , line " + line + ": " + ex.Message);
            }
            return SortOrder.Ascending;
        }
        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Debug.WriteLine("Databindingcomplete");
            UseComboBoxForEnums(dataGridView1);
            foreach (DataGridViewColumn c in dataGridView1.Columns)
            {
                c.DefaultCellStyle.DataSourceNullValue = string.Empty;
            }
        }

        private void unitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditXML fe = new frmEditXML();
            fe.Show();
            fe.LoadUnits();
        }

        //Settings -> Displayed units: metric/imperial display conversion (UnitConversion.cs)
        private void displayedUnitsToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            UpdateUnitSystemMenu();
        }

        private void UpdateUnitSystemMenu()
        {
            UnitSystemSelection sel = AppSettings.TunerUnitSystem;
            unitsNativeToolStripMenuItem.Checked = sel == UnitSystemSelection.Native;
            unitsMetricToolStripMenuItem.Checked = sel == UnitSystemSelection.Metric;
            unitsImperialToolStripMenuItem.Checked = sel == UnitSystemSelection.Imperial;
        }

        private void SetUnitSystem(UnitSystemSelection sel)
        {
            if (AppSettings.TunerUnitSystem == sel)
                return;
            AppSettings.TunerUnitSystem = sel;
            AppSettings.Save();
            UnitConverter.ClearCache();
            UpdateUnitSystemMenu();
            Logger("Displayed units: " + sel.ToString());
            try
            {
                //Reopen the table shown in tree mode, so it uses the new units
                if (DisplayMode == DispMode.Tree && splitTree.Panel2.Controls.Count > 0 && splitTree.Panel2.Controls[0].Name == "frmTableEditor")
                    OpenTableEditor();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        private void unitsNativeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetUnitSystem(UnitSystemSelection.Native);
        }

        private void unitsMetricToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetUnitSystem(UnitSystemSelection.Metric);
        }

        private void unitsImperialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetUnitSystem(UnitSystemSelection.Imperial);
        }

        private void editUnitConversionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditXML fe = new frmEditXML();
            fe.Show();
            fe.LoadUnitSystems();
        }

        private void DataGridView1_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            if (dataGridView1.CurrentCell != null && CurrentTd != null)
            {
                TableData rTd = CurrentTd;
                AddToRedoLog(rTd, PCM.tableDatas,"TableData",rTd.TableName, "", ReDo.RedoAction.Add, "", "", dataGridView1.CurrentCell.RowIndex);
            }
        }

        private void DataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            var oldValue = dataGridView1[e.ColumnIndex, e.RowIndex].Value;
            var newValue = e.FormattedValue;
            if (CurrentTd != null && CurrentTd.GetType() == typeof(TableData))
            {
                TableData rTd = CurrentTd;
                string prop = dataGridView1.Columns[e.ColumnIndex].HeaderText;
                AddToRedoLog(rTd, PCM.tableDatas, "TableData", rTd.TableName, prop, ReDo.RedoAction.Edit, oldValue, newValue);
            }
        }

        private void RemoveTableConfig(PcmFile PCM, TableData rTd)
        {
            int pos = PCM.GetTableConfigPosition(rTd);
            AddToRedoLog(rTd, PCM.tableDatas, "TableData", rTd.TableName, "", ReDo.RedoAction.Delete, "", "", pos);
            PCM.tableDataTrashBin.Add(rTd);
            filteredTableDatas.Remove(rTd);
            PCM.tableDatas.Remove(rTd);
        }

        private void DataGridView1_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            try
            {
                if (AppSettings.WorkingMode != 2)
                {
                    e.Cancel = true;
                    return;
                }
                List<TableData> rTds = new List<TableData>();
                for (int r = 0; r < dataGridView1.SelectedRows.Count; r++)
                {
                    TableData rTd = (TableData)dataGridView1.SelectedRows[r].DataBoundItem;
                    rTds.Add(rTd);
                }
                foreach (TableData rTd in rTds)
                {
                    RemoveTableConfig(PCM, rTd);
                }
                dataGridView1.Invalidate();
                
                //dataGridView1.Update();
                //dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void ShowPeekText()
        {
            try
            {
                decimal hitCount = 0;
                if (peekpcms.Count > 1 && peekpcms[0].tInfo.Rows > 0)
                {
                    //Check matching bytes 
                    for (int r = 0; r < peekpcms[0].tInfo.Rows; r++)
                    {
                        for (int c = 0; c < peekpcms[0].tInfo.Columns; c++)
                        {
                            bool match = true;
                            for (int pcmId = 1; pcmId < peekpcms.Count; pcmId++)
                            {
                                if (peekpcms[pcmId].tInfo.Rows == 0 ||peekpcms[0].tInfo.Rows != peekpcms[pcmId].tInfo.Rows || peekpcms[0].tInfo.Columns != peekpcms[pcmId].tInfo.Columns)
                                {
                                    match = false;
                                    break;
                                }
                                if (!peekpcms[0].tInfo.tableCellArray[r, c].lastRawBytes.SequenceEqual(peekpcms[pcmId].tInfo.tableCellArray[r, c].lastRawBytes))
                                {
                                    match = false;
                                    //Debug.WriteLine("Raw value don't match: " + peekpcms[0].PeekBytes[p].RawValue.ToHex() + " <> " + peekpcms[x].PeekBytes[p].RawValue.ToHex());
                                    break;
                                }
                            }
                            if (match)
                            {
                                hitCount++;
                                for (int pcm = 0; pcm < peekpcms.Count; pcm++)
                                {
                                    peekpcms[pcm].tInfo.tableCellArray[r, c].Match = true;
                                }
                            }
                        }
                    }
                }
                //Show text
                for (int pcm = 0; pcm < peekpcms.Count; pcm++)
                {
                    if (!string.IsNullOrEmpty(peekpcms[pcm].Header))
                    {
                        txtDescription.AppendText(peekpcms[pcm].Header);
                    }
                    Color currentColor = Color.Blue;
                    if (!string.IsNullOrEmpty(peekpcms[pcm].ValueHeader))
                    {
                        txtDescription.SelectionColor = Color.Blue;
                        txtDescription.AppendText(peekpcms[pcm].ValueHeader);
                    }
                    if (peekpcms[pcm].tInfo.Rows < 2 && peekpcms[pcm].tInfo.Columns < 2)
                    {
                        if (peekpcms[pcm].tInfo.tableCellArray[0, 0].Match)
                        {
                            txtDescription.SelectionColor = Color.Green;
                            txtDescription.AppendText(peekpcms[pcm].tInfo.tableCellArray[0, 0].ValueText);
                            txtDescription.SelectionColor = Color.Blue;
                            txtDescription.AppendText(peekpcms[pcm].MinMaxText + Environment.NewLine);
                        }
                        else
                        {
                            txtDescription.SelectionColor = Color.Blue;
                            txtDescription.AppendText(peekpcms[pcm].tInfo.tableCellArray[0, 0].ValueText + peekpcms[pcm].MinMaxText + Environment.NewLine);
                        }
                    }
                    else
                    {
                        StringBuilder sb = new StringBuilder();
                        txtDescription.SelectionColor = Color.Blue;
                        for (int r = 0; r < peekpcms[pcm].tInfo.Rows; r++)
                        {
                            for (int c = 0; c < peekpcms[pcm].tInfo.Columns; c++)
                            {
                                TableCell tc = peekpcms[pcm].tInfo.tableCellArray[r, c];
                                Color newColor = tc.Match ? Color.Green : Color.Blue;
                                if (newColor != currentColor)
                                {
                                    txtDescription.SelectionColor = newColor;
                                    txtDescription.AppendText(sb.ToString());
                                    sb.Clear();
                                    currentColor = newColor;
                                }
                                sb.Append("[" + Convert.ToDouble(tc.lastValue).ToString("#0.0")+"]");
                            }
                            sb.Append(Environment.NewLine);
                        }
                        txtDescription.SelectionColor = currentColor;
                        txtDescription.AppendText(sb.ToString());

                    }
                    txtDescription.AppendText(Environment.NewLine);
                }

                if (peekpcms.Count > 1 && peekpcms[0].tInfo.Rows > 0)
                {
                    hitPercent = hitCount / (peekpcms[0].tInfo.Rows * peekpcms[0].tInfo.Columns) * 100;
                    if (hitPercent == 100)
                    {
                        labelMatch.BackColor = Color.Red;
                    }
                    else if (hitPercent > 90)
                    {
                        labelMatch.BackColor = Color.Blue;
                    }
                    else if (hitPercent > 0)
                    {
                        labelMatch.BackColor = Color.Yellow;
                    }
                    else
                    {
                        labelMatch.BackColor = this.BackColor;
                    }
                    labelMatch.Text = "Match: " + hitPercent.ToString("0.#") + " %";
                    labelMatch.Visible = true;
                }
                else
                {
                    labelMatch.Visible = false;
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void ShowTableDescriptionSimple(TableData shTd, PcmFile peekPCM, bool ShowMinMax, Color color)
        {
            txtDescription.SuspendLayout();
            peekpcms.Clear();
            //txtDescription.Text = "";
            peekpcms.Add(new PcmPeekBytes(peekPCM,shTd,true));
            txtDescription.SelectionColor = color;
            txtDescription.SelectionFont = new Font(txtDescription.Font, FontStyle.Bold);
            txtDescription.SelectionFont = new Font(txtDescription.Font, FontStyle.Regular);
            ShowPeekText();
            txtDescription.ResumeLayout();
            SetOriginText();
        }

        private void PeekTableValuesWithCompare(TableData shTd)
        {
            try
            {
                peekpcms.Clear();
                peekpcms.Add(new PcmPeekBytes(PCM, shTd, true));
                foreach (PcmFile peekPCM in LoadedPcms)
                {
                    if (peekPCM.FileName != PCM.FileName)
                    {
                        TableData compTd = FindTableData(shTd, peekPCM.tableDatas);
                        if (compTd != null)
                        {
                            PcmPeekBytes peek = new PcmPeekBytes(peekPCM, compTd, false);
                            peekpcms.Add(peek);
                        }
                    }
                }
                ShowPeekText();
                if (ftvd != null && ftvd.Visible)
                {
                    foreach (PcmFile peekPCM in LoadedPcms)
                    {
                        if (peekPCM.FileName != PCM.FileName)
                        {
                            TableData compTd = FindTableData(shTd, peekPCM.tableDatas);
                            if (compTd != null)
                            {
                                this.Invoke((MethodInvoker)delegate ()
                                {
                                    ftvd.vis1.ChangeTd(PCM, shTd);
                                    ftvd.vis2.ChangeTd(peekPCM, compTd);
                                    ftvd.ShowTables(0);
                                });
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private int GetSelectionCount()
        {
            List<int> selectedRows = new List<int>();
            foreach (DataGridViewCell dgc in dataGridView1.SelectedCells)
            {
                if (!selectedRows.Contains(dgc.RowIndex))
                {
                    selectedRows.Add(dgc.RowIndex);
                }
            }
            //string message = "Selected " + selectedRows.Count.ToString() + " tables";
            return selectedRows.Count;
        }
        private void PeekMapTableValues(TableData mapTd, PcmFile mapPCM, bool ShowMinMax, Color color)
        {
            try
            {
                if (mapTd.addrInt >= mapPCM.fsize)
                {
                    Debug.WriteLine("No address defined");
                    return;
                }
                if (mapTd.OutputType == OutDataType.Bitmap)
                {
                    Debug.WriteLine("Bitmap peek not implemented");
                    return;
                }
                txtDescription2.Clear();
                txtDescription2.SelectionColor = Color.Black;
                txtDescription2.SelectionFont = new Font(txtDescription.Font, FontStyle.Bold);
                txtDescription2.AppendText(mapTd.TableName + Environment.NewLine);
                txtDescription2.SelectionFont = new Font(txtDescription.Font, FontStyle.Regular);
                txtDescription2.SelectionColor = color;

                DisplayConversion peekConv = UnitConverter.For(mapTd);     //Metric/imperial display units
                string minMax = " [";
                if (mapTd.Min > double.MinValue)
                    minMax += " Min: " + mapTd.DisplayMin().ToString();
                if (mapTd.Max < double.MaxValue)
                    minMax += " Max: " + mapTd.DisplayMax().ToString();
                if (minMax == " [")
                    minMax = "";
                else
                    minMax += "] ";
                if (!ShowMinMax)
                {
                    minMax = "";
                }
                if (mapTd.Dimensions() == 1)
                {
                    double curVal = GetValue(mapPCM.buf, mapTd.StartAddress(), mapTd, 0, mapPCM);
                    UInt64 rawVal = (UInt64)GetRawValue(mapPCM.buf, mapTd.StartAddress(), mapTd, 0, mapPCM.platformConfig.MSB);
                    string valTxt = (peekConv != null ? Math.Round(peekConv.ToDisplay(curVal), 6) : curVal).ToString();
                    string unitTxt = " " + mapTd.DisplayUnitText();
                    string maskTxt = "";
                    TableValueType vt = mapTd.ValueType();
                    if (vt == TableValueType.bitmask)
                    {
                        unitTxt = "";
                        UInt64 maskVal = Convert.ToUInt64(mapTd.BitMask.Replace("0x", ""), 16);
                        if ((rawVal & maskVal) == maskVal)
                            valTxt = "Set";
                        else
                            valTxt = "Unset";
                        string maskBits = Convert.ToString((Int64)maskVal, 2);
                        int bit = -1;
                        for (int i = 0; 1 <= maskBits.Length; i++)
                        {
                            if (((maskVal & (UInt64)(1 << i)) != 0))
                            {
                                bit = i + 1;
                                break;
                            }
                        }
                        if (bit > -1)
                        {
                            string rawBinVal = Convert.ToString((Int64)rawVal, 2);
                            rawBinVal = rawBinVal.PadLeft(GetBits(mapTd.DataType), '0');
                            maskTxt = " [" + rawBinVal + "], bit $" + bit.ToString();
                        }
                    }
                    else if (vt == TableValueType.boolean)
                    {
                        unitTxt = ", Unset/Set";
                        if (curVal > 0)
                            valTxt = "Set, " + valTxt;
                        else
                            valTxt = "Unset, " + valTxt;
                    }
                    else if (vt == TableValueType.selection)
                    {
                        Dictionary<double, string> possibleVals = ParseEnumHeaders(mapTd.Values);
                        if (possibleVals.ContainsKey(curVal))
                            unitTxt = " (" + possibleVals[curVal] + ")";
                        else
                            unitTxt = " (Out of range)";
                    }
                    string formatStr = "X" + (GetElementSize(mapTd.DataType) * 2).ToString();
                    string rawTxt = "";
                    switch (mapTd.DataType)
                    {
                        case InDataType.FLOAT32:
                            rawTxt = ((Int32)rawVal).ToString(formatStr);
                            break;
                        case InDataType.FLOAT64:
                            rawTxt = ((Int64)rawVal).ToString(formatStr);
                            break;
                        case InDataType.INT64:
                            rawTxt = ((Int64)rawVal).ToString(formatStr);
                            break;
                        case InDataType.INT32:
                            rawTxt = ((Int32)rawVal).ToString(formatStr);
                            break;
                        case InDataType.UINT64:
                            rawTxt = ((UInt64)rawVal).ToString(formatStr);
                            break;
                        case InDataType.UINT32:
                            rawTxt = ((UInt32)rawVal).ToString(formatStr);
                            break;
                        case InDataType.SWORD:
                            rawTxt = ((Int16)rawVal).ToString(formatStr);
                            break;
                        case InDataType.UWORD:
                            rawTxt = ((UInt16)rawVal).ToString(formatStr);
                            break;
                        case InDataType.SBYTE:
                            rawTxt = ((sbyte)rawVal).ToString(formatStr);
                            break;
                        case InDataType.UBYTE:
                            rawTxt = ((byte)rawVal).ToString(formatStr);
                            break;
                        default:
                            rawTxt = ((Int32)rawVal).ToString(formatStr);
                            break;
                    }

                    txtDescription2.AppendText("Current value: " + valTxt + unitTxt + " [" + rawTxt + "]" + minMax + maskTxt);
                    txtDescription2.AppendText(Environment.NewLine);
                }
                else //Not 1D
                {
                    //string tblData = "Current values: " + minMax + Environment.NewLine;
                    StringBuilder tblData = new StringBuilder("Current values: " + minMax + Environment.NewLine);
                    uint addr = mapTd.StartAddress();
                    double firstVal = GetValue(mapPCM.buf, addr, mapTd, 0, mapPCM);
                    for (int r = 0; r < mapTd.Rows; r++)
                    {
                        for (int c = 0; c < mapTd.Columns; c++)
                        {
                            double curVal = GetValue(mapPCM.buf, mapTd.CellAddress(r, c), mapTd, 0, mapPCM);
                            double shownVal = peekConv != null ? peekConv.ToDisplay(curVal) : curVal;
                            tblData.Append("[" + shownVal.ToString("#0.0") + "]");
                            if (!ShowMinMax)
                            {
                                if (curVal > mapTd.Max || curVal < mapTd.Min)
                                {
                                    Debug.WriteLine("Value out of range: " + curVal.ToString());
                                    return;
                                }
                            }
                        }
                        tblData.Append(Environment.NewLine);
                    }
                    txtDescription2.AppendText(tblData.ToString());
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void FillComboExtraOffsets(TableData eTd)
        {
            List<ExtraOffset> eOffsets = extraoffsets.Where(X=>X.TableGuid == eTd.guid).OrderByDescending(X => X.Hitpercent).ToList();

            if (eOffsets == null)
            {
                comboExtraOffsetResults.DataSource = null;
            }
            else
            {
                this.comboExtraOffsetResults.SelectedIndexChanged -= new System.EventHandler(this.comboExtraOffsetResults_SelectedIndexChanged);
                comboExtraOffsetResults.DataSource = eOffsets;
                comboExtraOffsetResults.ValueMember = "Offset";
                comboExtraOffsetResults.DisplayMember = "DisplayValue";
                comboExtraOffsetResults.Text = "";
                this.comboExtraOffsetResults.SelectedIndexChanged += new System.EventHandler(this.comboExtraOffsetResults_SelectedIndexChanged);
            }

        }
        public void ShowTableDescription(PcmFile PCM, TableData shTd, bool primary = true)
        {
            try
            {
                if (PCM.buf == null || PCM.buf.Length == 0 || shTd == null)
                    return;
                if (primary)
                {
                    txtDescription.Text = "";
                    if (PCM.FileName == this.PCM.FileName && splitContainerListTree.Panel2Collapsed == false)
                    {
                        foreach (PcmFile mapPcm in LoadedPcms)
                        {
                            if (mapPcm.FileName != this.PCM.FileName)
                            {
                                TableData mapTd = FindTableData(shTd, mapPcm.tableDatas);
                                if (mapTd != null)
                                {
                                    PeekMapTableValues(mapTd, mapPcm, true, Color.Blue);
                                }
                                break;
                            }
                        }
                    }
                }

                txtDescription.SelectionColor = Color.Black;
                txtDescription.SelectionFont = new Font(txtDescription.Font, FontStyle.Bold);
                txtDescription.AppendText(shTd.TableName);
                txtDescription.SelectionFont = new Font(txtDescription.Font, FontStyle.Regular);
                if (primary)
                {
                    FillComboExtraOffsets(shTd);
                    if (DisplayMode == DispMode.List)
                    {
                        txtDescription.AppendText(" (" + GetSelectionCount().ToString() + " tables selected)");
                    }
                    txtDescription.AppendText(Environment.NewLine);
                    int startpoint = txtDescription.Text.Length;
                    if (!string.IsNullOrEmpty(shTd.TableDescription))
                    {
                        txtDescription.AppendText(shTd.TableDescription + Environment.NewLine);
                    }
                    if (!string.IsNullOrEmpty(shTd.ExtraDescription))
                    {
                        txtDescription.AppendText(shTd.ExtraDescription + Environment.NewLine);
                    }
                    tablelinks.Clear();
                    foreach (string tbName in shTd.LinkTables)
                    {
                        int index = txtDescription.Text.IndexOf(tbName, startpoint);
                        int startpoint2 = startpoint;
                        int len = tbName.Length;
                        while (true)
                        {
                            if (index < 0)
                            {
                                int idx = tbName.IndexOf(" - ");
                                if (idx > 0)
                                {
                                    string tmpname = "{" + tbName.Substring(0, idx) + "} \"" + tbName.Substring(idx + 3) + "\"";
                                    index = txtDescription.Text.IndexOf(tmpname, startpoint2);
                                    len = tmpname.Length;
                                    if (index < 0)
                                    {
                                        tmpname = "{" + tbName.Substring(0, idx) + "} " + tbName.Substring(idx + 3);
                                        index = txtDescription.Text.IndexOf(tmpname, startpoint2);
                                        len = tmpname.Length;
                                    }
                                }
                            }
                            if (index > -1)
                            {
                                txtDescription.SelectionStart = index;
                                txtDescription.SelectionLength = len;
                                txtDescription.SelectionColor = Color.Blue;
                                txtDescription.SelectionFont = new Font(txtDescription.Font, FontStyle.Underline);
                                TableLink tl = new TableLink(PCM.FileName, tbName, index, len);
                                tablelinks.Add(tl);
                            }
                            else
                            {
                                break;
                            }
                            startpoint2 = index + 1;
                            index = txtDescription.Text.IndexOf(tbName, startpoint2);
                        }
                    }
                }
                txtDescription.SuspendLayout();
                PeekTableValuesWithCompare(shTd);
                txtDescription.ResumeLayout();
                SetOriginText();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("Datagridviev selection changed");
                TreeViewMS tv = treeView1;
                if (DisplayMode == DispMode.Tree)
                {
                    tv = treeMulti;
                }
                if (tv!= null && tv.SelectedNode != null)
                {
                    if (tv.SelectedNode.Name == "Patches")
                        return;
                    if (tv.SelectedNode.Parent != null && tv.SelectedNode.Parent.Name == "Patches")
                        return;
                }
                if (dataGridView1.CurrentRow != null)
                {
                    TableData selTd = (TableData)dataGridView1.CurrentRow.DataBoundItem;
                    ShowTableDescription(PCM, selTd);
                    numExtraOffset.Value = selTd.extraoffset;
                    ExtraOffsetFirstTry = true;
                    if (histogramTableSelectionEnabled)
                    {
                        hstForm.SetupTable(PCM, selTd);
                    }
                    PCM.LastListmodeTable = selTd.guid;
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }
        private void ExportXMLgeneratorCSV()
        {
            try
            {
                string fName = SelectSaveFile(CsvFilter);
                if (fName.Length == 0) return;

                Logger("Generating CSV...");

                string csvData = "Category;Tablename;Size;" + PCM.tableDatas[0].OS + ";" + Environment.NewLine;
                for (int row = 0; row < PCM.tableDatas.Count; row++)
                {
                    int tbSize = PCM.tableDatas[row].Rows * PCM.tableDatas[row].Columns * GetElementSize(PCM.tableDatas[row].DataType);
                    csvData += PCM.tableDatas[row].Category + ";";
                    csvData += PCM.tableDatas[row].TableName + ";";
                    csvData += tbSize.ToString() + ";";
                    //csvData += PCM.tableDatas[row].OS + ";";
                    csvData += PCM.tableDatas[row].Address;
                    csvData += Environment.NewLine;
                }
                Logger("Writing to file: " + fName, false);
                File.WriteAllText(fName, csvData);
                Logger(" [OK]");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }
        struct OsAddrStruct
        {
            public string tableName;
            public string category;
            public string OS;
            public string addr;
        }

        private void ImportXMLGeneratorCsv()
        {
            try
            {
                List<OsAddrStruct> osAddrList = new List<OsAddrStruct>();
                List<string> osList = new List<string>();

                LoggerBold("Supply CSV file in format: Category;Tablename;Size;OS1Address1;OS2Address2;...");
                LoggerBold("OS versions in header, for example: Category;Tablename;Size;12587603;12582405;12587656;");
                string fName = SelectFile("Select CSV file for XML generator", CsvFilter);
                if (fName.Length == 0) return;
                Logger("Using file: " + PCM.tunerFile + " as template");
                Logger("Reading file: " + fName, false);

                StreamReader sr = new StreamReader(fName);
                string csvLine;
                if ((csvLine = sr.ReadLine()) == null)
                    throw new Exception("Empty file");

                string[] hdrParts = csvLine.Split(';');
                if (hdrParts.Length < 4)
                    throw new Exception("Header too sort");

                for (int h = 4; h < hdrParts.Length; h++)
                    if (hdrParts[h].Length > 2)
                        osList.Add(hdrParts[h]);

                while ((csvLine = sr.ReadLine()) != null)
                {
                    string[] lParts = csvLine.Split(';');
                    if (lParts.Length > 4)
                    {
                        for (int x = 4; x < lParts.Length; x++)
                        {
                            OsAddrStruct oa;
                            oa.tableName = lParts[1];
                            oa.category = lParts[0];
                            oa.OS = osList[x - 4];
                            oa.addr = lParts[x];
                            osAddrList.Add(oa);
                        }
                    }
                }
                Logger(" [OK]");
                for (int o = 0; o < osList.Count; o++)
                {
                    List<TableData> newTds = new List<TableData>();
                    for (int x = 0; x < osAddrList.Count; x++)
                    {
                        if (osAddrList[x].OS == osList[o])
                        {
                            for (int t = 0; t < PCM.tableDatas.Count; t++)
                            {
                                if (PCM.tableDatas[t].TableName == osAddrList[x].tableName && PCM.tableDatas[t].Category == osAddrList[x].category)
                                {
                                    TableData newTd = PCM.tableDatas[t].ShallowCopy(true);
                                    newTd.OS = osList[o];
                                    newTd.Address = osAddrList[x].addr;
                                    newTds.Add(newTd);
                                    Debug.WriteLine(PCM.tableDatas[t].TableName + ", addr:" + osAddrList[x].addr);
                                }
                            }
                        }
                    }
                    fName = TunerPaths.Get(osList[o] + "-export" + TunerPaths.Ext, PCM);
                    Logger("Saving file " + fName + "...", false);
                    using (FileStream stream = new FileStream(fName, FileMode.Create))
                    {
                        System.Xml.Serialization.XmlSerializer writer = new System.Xml.Serialization.XmlSerializer(typeof(List<TableData>));
                        writer.Serialize(stream, newTds);
                        stream.Close();
                    }
                    Logger(" [OK]");

                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void saveXMLAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.EndEdit();
            string defName = TunerPaths.Get(PCM.OS + TunerPaths.Ext, PCM);
            string fName = SelectSaveFile(TablelistFilter, defName);
            if (string.IsNullOrEmpty(fName))
                return;
            PCM.SaveTableList(fName);
        }

 
        private void DataGridView1_ColumnDisplayIndexChanged(object sender, DataGridViewColumnEventArgs e)
        {
            //Debug.WriteLine("Displayindex: " + e.Column.HeaderText);
            columnsModified = true;
        }
        private void DataGridView1_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
        {
            columnsModified = true;
            Debug.WriteLine("Columnwidth: " + e.Column.HeaderText);
        }

        private void DataGridView1_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                var info = dataGridView1.HitTest(e.X, e.Y);
                if (e.Button == MouseButtons.Left && info.RowIndex == -1)
                {
                    this.dataGridView1.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.DataGridView1_ColumnDisplayIndexChanged);
                    this.dataGridView1.ColumnWidthChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.DataGridView1_ColumnWidthChanged);
                    Debug.WriteLine("Enabling event");
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void DataGridView1_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                //Debug.WriteLine("Disabling event");
                this.dataGridView1.ColumnDisplayIndexChanged -= new System.Windows.Forms.DataGridViewColumnEventHandler(this.DataGridView1_ColumnDisplayIndexChanged);
                this.dataGridView1.ColumnWidthChanged -= new System.Windows.Forms.DataGridViewColumnEventHandler(this.DataGridView1_ColumnWidthChanged);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private List<ColumnOrder> GetColumnOrder()
        {
            List<ColumnOrder> cols = new List<ColumnOrder>();
            for (int c = 0; c < dataGridView1.Columns.Count; c++)
            {
                for (int d = 0; d < dataGridView1.Columns.Count; d++)
                {
                    if (dataGridView1.Columns[d].DisplayIndex == c)
                    {
                        ColumnOrder co = new ColumnOrder();
                        co.Column = dataGridView1.Columns[d].HeaderText;
                        co.Visible = dataGridView1.Columns[d].Visible;
                        co.Width = dataGridView1.Columns[d].Width;
                        cols.Add(co);
                        break;
                    }
                }
            }
            return cols;
        }
        private void SaveGridLayout()
        {
            try
            {
                if (!columnsModified) return;

                if (dataGridView1.Columns.Count < 2) return;
                columnorder = GetColumnOrder();
                if (AppSettings.TunerAutoSaveColumns)
                {
                    SaveColumnsPreset(columnorder, ColumnsFile);
                }

                columnsModified = false;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }
        private void resetTunerModeColumnsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            columnorder.Clear();
            TableData tdCol = new TableData();
            foreach (var prop in tdCol.GetType().GetProperties())
            {
                BrowsableAttribute browsable = (BrowsableAttribute)Attribute.GetCustomAttribute(prop, typeof(BrowsableAttribute));
                if (browsable != null && !browsable.Browsable)
                    continue;

                ColumnOrder co = new ColumnOrder();
                co.Column = prop.Name;
                co.Width = prop.Name.Length * 9;
                co.Visible = TunerModeColumns.Contains(prop.Name);
                columnorder.Add(co);
            }
            ReorderColumns();
        }

        private void OpenNewBinFile(bool asCompare, List<string> fileList = null)
        {
            try
            {
                //string newFile = SelectFile();
                if (fileList == null)
                    fileList = SelectMultipleFiles();
                foreach (string newFile in fileList)
                {
                    if (newFile.Length == 0) return;
                    PcmFile newPCM = new PcmFile(newFile, true, PCM.configFileFullName);
                    AddtoCurrentFileMenu(newPCM, false);
                    LoadConfigforPCM(ref newPCM);
                    OpenOtherTunImages(newFile, newPCM);
                    if (!asCompare)
                    {
                        PCM = newPCM;
                        SelectPCM();
                    }
                }
                if (AppSettings.WorkingMode == 0)
                {
                    Application.DoEvents();
                    dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }
        private void loadBINToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stopwatch timer = new Stopwatch();
            timer.Start();
            OpenNewBinFile(false);
            RefreshTablelist(false);
            timer.Stop();
            Debug.WriteLine("Open new file time Taken: " + timer.Elapsed.TotalMilliseconds.ToString("#,##0.00 'milliseconds'"));
            if (tabControl1.SelectedTab == tabCategory && treeCategory != null && treeCategory.Nodes != null && treeCategory.Nodes.Count > 0)
            {
                tabCategory.Focus();
                treeCategory.Nodes[0].Expand();
            }
        }

        private string GetFileLetter(string menuTxt)
        {
            string retVal = "";

            int pos = menuTxt.IndexOf(':');
            if (pos > -1)
                retVal = menuTxt.Substring(0, pos);
            return retVal;
        }

        /// <summary>File with several images (.tun LBZ/LMM: ECM + Allison TCM; plugin formats: memory regions or modules):
        /// open the other images as their own files. firstPcm (image 1) stays the active PCM: caller selects it.</summary>
        private void OpenOtherTunImages(string fileName, PcmFile firstPcm)
        {
            if (firstPcm == null || firstPcm.ImageCount < 2)
                return;
            for (int i = 1; i < firstPcm.ImageCount; i++)
            {
                Logger("Opening " + firstPcm.ImageName(i) + " image from " + Path.GetFileName(fileName));
                PcmFile imgPcm = new PcmFile(fileName, true, "", i);
                AddtoCurrentFileMenu(imgPcm, false);
                LoadConfigforPCM(ref imgPcm);
            }
        }

        private static ToolStripMenuItem FindTaggedMenuItem(ToolStripMenuItem parent, PcmFile pcm)
        {
            foreach (ToolStripItem ti in parent.DropDownItems)
            {
                ToolStripMenuItem mi = ti as ToolStripMenuItem;
                if (mi != null && mi.Tag == pcm)
                    return mi;
            }
            return null;
        }

        public void AddtoCurrentFileMenu(PcmFile newPCM, bool setdefault = true)
        {
            try
            {
                if (setdefault)
                    foreach (ToolStripMenuItem mi in currentFileToolStripMenuItem.DropDownItems)
                        mi.Checked = false;

                //Use first free letter: files may have been closed, so count of files is not unique
                int lastFile = 0;
                while (FileLetters.Contains(Base26Encode(lastFile)))
                    lastFile++;
                string fLetter = Base26Encode(lastFile);
                AddRecentBinFile(newPCM.FileName);
                LoadedPcms.Add(newPCM);
                FileLetters.Add(fLetter);
                if (LoadedPcms.Count > 1 && string.IsNullOrEmpty(selectedCompareBin) )
                {
                    selectedCompareBin = FileLetters[1];
                }
                ToolStripMenuItem menuitem = new ToolStripMenuItem(newPCM.FileName);
                menuitem.Text = fLetter + ": " + newPCM.FileName + newPCM.ImageLabel;
                menuitem.Name = newPCM.FileName;
                menuitem.Tag = newPCM;
                if (lastFile < 9)
                    menuitem.ShortcutKeyDisplayString = "Ctrl+" + (lastFile + 1).ToString();
                if (setdefault)
                    menuitem.Checked = true;
                currentFileToolStripMenuItem.DropDownItems.Add(menuitem);
                menuitem.Click += Menuitem_Click;

                ToolStripMenuItem cmpMenuitem = new ToolStripMenuItem(menuitem.Name + newPCM.ImageLabel);
                cmpMenuitem.Name = menuitem.Name;
                cmpMenuitem.Tag = newPCM;
                findDifferencesToolStripMenuItem.DropDownItems.Add(cmpMenuitem);
                cmpMenuitem.Click += compareMenuitem_Click;

                ToolStripMenuItem cmpHexMenuitem = new ToolStripMenuItem(menuitem.Name + newPCM.ImageLabel);
                cmpHexMenuitem.Name = menuitem.Name;
                cmpHexMenuitem.Tag = newPCM;
                findDifferencesHEXToolStripMenuItem.DropDownItems.Add(cmpHexMenuitem);
                cmpHexMenuitem.Click += CmpHexMenuitem_Click;


                ToolStripMenuItem offsetMenuItem = new ToolStripMenuItem(newPCM.FileName + newPCM.ImageLabel);
                offsetMenuItem.Name = newPCM.FileName;
                offsetMenuItem.Tag = newPCM;
                addSegmentOffsetNodeToolStripMenuItem.DropDownItems.Add(offsetMenuItem);
                offsetMenuItem.Click += Fmi_Click;

                ToolStripMenuItem mirrorMenuItem = new ToolStripMenuItem(newPCM.FileName + newPCM.ImageLabel);
                mirrorMenuItem.Name = newPCM.FileName;
                mirrorMenuItem.Tag = newPCM;
                mirrorSegmentsFromCompareToolStripMenuItem.DropDownItems.Add(mirrorMenuItem);
                mirrorMenuItem.Click += MirrorMenuItem_Click;

                ToolStripMenuItem searchExtraMenuItem = new ToolStripMenuItem(newPCM.FileName + newPCM.ImageLabel);
                searchExtraMenuItem.Name = newPCM.FileName;
                searchExtraMenuItem.Tag = newPCM;
                searchTablesextraoffsetToolStripMenuItem.DropDownItems.Add(searchExtraMenuItem);
                searchExtraMenuItem.Click += SearchExtraMenuItem_Click;

                UpdateFileInfoTab();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void SearchExtraMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedCells.Count == 0) return;
                ToolStripMenuItem mi = (ToolStripMenuItem)sender;
                PcmFile refPcm = (PcmFile)mi.Tag;
                uint min = uint.MaxValue;
                uint max = uint.MinValue;
                List<TableData> refTds = new List<TableData>();
                List<TableData> selectedTds = new List<TableData>();
                List<int> selectedRows = new List<int>();
                for (int c=0;c< dataGridView1.SelectedCells.Count;c++)
                {
                    int row = dataGridView1.SelectedCells[c].RowIndex;
                    if (!selectedRows.Contains(row))
                    {
                        selectedRows.Add(row);
                    }
                }
                foreach (int row in selectedRows)
                {
                    TableData td = (TableData)dataGridView1.Rows[row].DataBoundItem;
                    TableData refTd = FindTableData(td, refPcm.tableDatas);
                    if (refTd != null)
                    {
                        if (refTd.StartAddress() < min) min = refTd.StartAddress();
                        if (refTd.EndAddress() > max) max = refTd.EndAddress();
                        refTds.Add(refTd);
                        selectedTds.Add(td);
                    }
                    else
                    {
                        LoggerBold("Table " + td.TableName + " not found from file " + refPcm.FileName);
                    }
                }
                uint size = max - min + 1;
                int extra = 0;
                for (int a=0;a<(PCM.buf.Length - size); a++)
                {
                    bool match = true;
                    for (int b = 0; b < size; b++)
                    {
                        if (refPcm.buf[min + b] != PCM.buf[a+b])
                        {
                            match = false;
                            break;
                        }
                    }
                    if (match)
                    {
                        extra = (int)(a - min);
                        Logger("Found match, extraoffset: " + extra.ToString());
                        foreach(TableData td in selectedTds)
                        {
                                Logger("Adding extraoffset for table " + td.TableName);
                                td.extraoffset = extra;
                        }
                        return;
                    }
                }
                Logger("Match not found");

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void MirrorMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem fmi = (ToolStripMenuItem)sender;
            PcmFile cmpPcm = (PcmFile)fmi.Tag;
            if (cmpPcm == null)
            {
                return;
            }
            TreeParts.SegmentPCM = cmpPcm;
            mirrorSegmentsFromCompareToolStripMenuItem.Checked = true;
            RefreshTablelist(true);
            //AddSegments(treeView1.Nodes, cmpPcm, cmpPcm.tableDatas, true, true);
        }

        private void CmpHexMenuitem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menuitem = (ToolStripMenuItem)sender;
            PcmFile cmpWithPcm = (PcmFile)menuitem.Tag;
            FindTableDifferencesHEX(cmpWithPcm);
        }

        //Recent files: AppSettings.RecentBinFiles, newest first
        private void AddRecentBinFile(string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName) || !File.Exists(fileName))
                    return;
                if (AppSettings.RecentBinFiles == null)
                    AppSettings.RecentBinFiles = new List<string>();
                int max = AppSettings.RecentBinFilesMax > 0 ? AppSettings.RecentBinFilesMax : 5;
                string full = Path.GetFullPath(fileName);
                AppSettings.RecentBinFiles.RemoveAll(x => string.Equals(x, full, StringComparison.OrdinalIgnoreCase));
                AppSettings.RecentBinFiles.Insert(0, full);
                while (AppSettings.RecentBinFiles.Count > max)
                    AppSettings.RecentBinFiles.RemoveAt(AppSettings.RecentBinFiles.Count - 1);
                AppSettings.Save();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("AddRecentBinFile: " + ex.Message);
            }
        }

        private void recentFilesToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            recentFilesToolStripMenuItem.DropDownItems.Clear();
            if (AppSettings.RecentBinFiles == null || AppSettings.RecentBinFiles.Count == 0)
            {
                recentFilesToolStripMenuItem.DropDownItems.Add(new ToolStripMenuItem("(empty)") { Enabled = false });
                return;
            }
            for (int i = 0; i < AppSettings.RecentBinFiles.Count; i++)
            {
                string fName = AppSettings.RecentBinFiles[i];
                ToolStripMenuItem mi = new ToolStripMenuItem((i + 1).ToString() + ": " + Path.GetFileName(fName));
                mi.ToolTipText = fName;
                mi.Tag = fName;
                mi.Enabled = File.Exists(fName);
                mi.Click += RecentFile_Click;
                recentFilesToolStripMenuItem.DropDownItems.Add(mi);
            }
            recentFilesToolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
            ToolStripMenuItem miClear = new ToolStripMenuItem("Clear list");
            miClear.Click += (s, ev) =>
            {
                AppSettings.RecentBinFiles.Clear();
                AppSettings.Save();
            };
            recentFilesToolStripMenuItem.DropDownItems.Add(miClear);
        }

        private void RecentFile_Click(object sender, EventArgs e)
        {
            string fName = (string)((ToolStripMenuItem)sender).Tag;
            if (!File.Exists(fName))
            {
                LoggerBold("File not found: " + fName);
                AppSettings.RecentBinFiles.Remove(fName);
                AppSettings.Save();
                return;
            }
            //Already open: just select it
            foreach (ToolStripItem ti in currentFileToolStripMenuItem.DropDownItems)
            {
                ToolStripMenuItem mi = ti as ToolStripMenuItem;
                PcmFile p = (mi == null) ? null : mi.Tag as PcmFile;
                if (p != null && string.Equals(Path.GetFullPath(p.FileName), fName, StringComparison.OrdinalIgnoreCase))
                {
                    PCM = p;
                    SelectPCM();
                    AddRecentBinFile(fName);
                    return;
                }
            }
            OpenNewBinFile(false, new List<string> { fName });
            RefreshTablelist(false);
        }

        private void Menuitem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menuitem = (ToolStripMenuItem)sender;
            bool isChecked = menuitem.Checked;
            //            foreach (ToolStripMenuItem mi in currentFileToolStripMenuItem.DropDownItems)
            //                mi.Checked = false;
            menuitem.Checked = !isChecked;
            PCM = (PcmFile)menuitem.Tag;
            SelectPCM();
        }

        private void compareMenuitem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menuitem = (ToolStripMenuItem)sender;
            PcmFile cmpWithPcm = (PcmFile)menuitem.Tag;
            FindTableDifferences(cmpWithPcm);
        }

        private TableData CompareTableHEX(TableData td1, PcmFile pcm1, PcmFile pcm2)
        {
            try
            {
                TableData td2 = td1.ShallowCopy(false);
                int tbSize = td1.Rows * td1.Columns * GetElementSize(td1.DataType);
                TableData cmpTd = td1;
                if (pcm1.OS != pcm2.OS && !td1.CompatibleOS.Contains("," + pcm2.OS + ","))
                {
                    //Not 100% compatible file, find table by name & category
                    cmpTd = FindTableData(td1, pcm2.tableDatas);
                    if (cmpTd == null)
                    {
                        //Logger("Table not found: " + td1.TableName + "[" + pcm2.FileName + "]");
                        return null;    //Don't add to list if not in both files
                    }
                    td2 = cmpTd;
                    int tb2size = td2.Rows * td2.Columns * GetElementSize(td2.DataType);
                    if (tbSize != tb2size)
                        return null;
                }
                if ((td1.addrInt + tbSize) > pcm1.fsize || (td2.addrInt + tbSize) > pcm2.fsize)
                {
                    LoggerBold("Table address out of range: " + td1.TableName);
                    return null;
                }

                if (td1.BitMask != null && td1.BitMask.Length > 0)
                {
                    //Check only bit
                    double orgVal = GetValue(pcm1.buf, td1.addrInt, td1, (int)(td1.Offset + td1.extraoffset), pcm1);
                    double compVal = GetValue(pcm2.buf, td2.addrInt, td2, (int)(td2.Offset + td2.extraoffset), pcm2);
                    if (orgVal == compVal)
                        return null;
                    else
                        return cmpTd;
                }
                byte[] buff1 = new byte[tbSize];
                byte[] buff2 = new byte[tbSize];
                Array.Copy(pcm1.buf, td1.StartAddress(), buff1, 0, tbSize);
                Array.Copy(pcm2.buf, td2.StartAddress(), buff2, 0, tbSize);
                if (buff1.SequenceEqual(buff2))
                    return null;
                else
                    return cmpTd;   //Found table with different data
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner compareTableHEX, line " + line + ": " + ex.Message);
            }
            return null;
        }

        private void FindTableDifferences(PcmFile cmpWithPcm)
        {
            try
            {
                Logger("Finding tables with different data");
                cmpWithPcm.SelectTableDatas(0, "");
                List<TableData> diffTableDatas = new List<TableData>();
                List<TableData> cmpTableDatas = new List<TableData>();
                for (int t1 = 0; t1 < PCM.tableDatas.Count; t1++)
                {
                    if (PCM.tableDatas[t1].addrInt < PCM.fsize)
                    {
                        TableData cmpId;
                        if (PCM.OS == cmpWithPcm.OS)
                            cmpId = PCM.tableDatas[t1];
                        else
                            cmpId = FindTableData(PCM.tableDatas[t1], cmpWithPcm.tableDatas);
                        if (cmpId != null)
                        {
                            if (!CompareTables(PCM.tableDatas[t1], cmpId, PCM, cmpWithPcm))
                            {
                                diffTableDatas.Add(PCM.tableDatas[t1]);
                                cmpTableDatas.Add(cmpId);
                            }
                        }
                    }
                }
                Logger(" [OK]");
                frmHexDiff fhd = new frmHexDiff(PCM, cmpWithPcm, diffTableDatas, cmpTableDatas, this);
                fhd.Show();
                fhd.FindDifferences(false);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }


        private void FindTableDifferencesHEX(PcmFile cmpWithPcm)
        {
            try
            {
                Logger("Finding tables with different data");
                if (PCM.configFile != cmpWithPcm.configFile)
                    LoggerBold("WARNING! OS mismatch!");
                else
                {
                    //Check undefined areas, too
                    int udCount = 0;
                    byte[] buf = new byte[PCM.buf.Length];
                    for (int b = 0; b < buf.Length; b++)
                        buf[b] = 0;
                    for (int t1 = 0; t1 < PCM.tableDatas.Count; t1++)
                    {
                        TableData tData = PCM.tableDatas[t1];
                        uint start = tData.StartAddress();
                        uint end = tData.EndAddress();
                        for (uint b = start; b < end; b++)
                            buf[b] = 1;
                    }
                    for (int s = 0; s < PCM.Segments.Count; s++)
                    {
                        if (PCM.Segments[s].Missing)
                            continue;
                        for (int sb = 0; sb < PCM.segmentAddressDatas[s].SegmentBlocks.Count; sb++)
                        {
                            uint b = PCM.segmentAddressDatas[s].SegmentBlocks[sb].Start;
                            for (; b < PCM.segmentAddressDatas[s].SegmentBlocks[sb].End; b++)
                            {
                                if (buf[b] == 0)    //undefined area
                                {
                                    TableData undefTd = new TableData();
                                    undefTd.addrInt = b;
                                    undefTd.Columns = 1;
                                    undefTd.DataType = InDataType.UBYTE;
                                    undefTd.OS = PCM.OS;
                                    undefTd.OutputType = OutDataType.Hex;
                                    undefTd.TableName = "Undefined " + udCount.ToString();
                                    for (; b < PCM.segmentAddressDatas[s].SegmentBlocks[sb].End; b++)
                                    {
                                        if (buf[b] == 1)
                                        {
                                            if (b - undefTd.addrInt > 1)
                                            {
                                                undefTd.Rows = (ushort)(b - undefTd.addrInt - 1);
                                                PCM.tableDatas.Add(undefTd);
                                                cmpWithPcm.tableDatas.Add(undefTd);
                                                udCount++;
                                            }
                                            break;
                                        }
                                    }
                                    if (b == PCM.segmentAddressDatas[s].SegmentBlocks[sb].End && undefTd.Rows > 0)
                                    {
                                        PCM.tableDatas.Add(undefTd);
                                        cmpWithPcm.tableDatas.Add(undefTd);
                                        udCount++;
                                    }
                                }
                            }
                        }
                    }

                }
                cmpWithPcm.SelectTableDatas(0, "");
                List<TableData> diffTableDatas = new List<TableData>();
                List<TableData> cmpTableDatas = new List<TableData>();
                for (int t1 = 0; t1 < PCM.tableDatas.Count; t1++)
                {
                    if (PCM.tableDatas[t1].addrInt < PCM.fsize)
                    {
                        TableData cmpTd = CompareTableHEX(PCM.tableDatas[t1], PCM, cmpWithPcm);
                        if (cmpTd != null)
                        {
                            diffTableDatas.Add(PCM.tableDatas[t1]);
                            cmpTableDatas.Add(cmpTd);
                        }
                    }
                }
                Logger(" [OK]");
                if (diffTableDatas.Count == 0)
                {
                    Logger("All tables are identical");
                    return;
                }
                frmHexDiff fhd = new frmHexDiff(PCM, cmpWithPcm, diffTableDatas, cmpTableDatas, this);
                fhd.Show();
                fhd.FindDifferences(true);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        //Tablelist menu: static items (New/Rename/Clear/Delete + separator) have Tag == null,
        //one item per tablelist after them, Tag = list index
        private void RebuildTablelistMenu()
        {
            for (int m = tableListToolStripMenuItem.DropDownItems.Count - 1; m >= 0; m--)
            {
                if (tableListToolStripMenuItem.DropDownItems[m].Tag != null)
                    tableListToolStripMenuItem.DropDownItems.RemoveAt(m);
            }
            for (int i = 0; i < PCM.altTableDatas.Count; i++)
            {
                ToolStripMenuItem miNew = new ToolStripMenuItem(PCM.GetTableListDisplayName(i));
                miNew.Name = PCM.altTableDatas[i].Name;
                miNew.ToolTipText = PCM.altTableDatas[i].Name;
                miNew.Tag = i;
                miNew.Checked = (i == PCM.currentTableDatasList);
                tableListToolStripMenuItem.DropDownItems.Add(miNew);
                miNew.Click += tablelistSelect_Click;
            }
            deleteTablelistToolStripMenuItem.Enabled = (PCM.altTableDatas.Count > 1);
        }

        private void tablelistSelect_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem mItem = (ToolStripMenuItem)sender;
            PCM.SelectTableDatas((int)mItem.Tag, mItem.Name);
            RebuildTablelistMenu();
            //FilterTables(false);
            RefreshTablelist(false);
            Navigate(0);
        }


        private void cSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExportCSV();
        }

        private void dTCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ImportDTC(ref PCM);
            RefreshTablelist(false);
        }

        private void tableSeekToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ImportTableSeek(ref PCM);
            RefreshTablelist(false);
        }

        private void ImportXDF()
        {
            XDF xdf = new XDF();
            xdf.ImportXdf(PCM, PCM.tableDatas);
            Debug.WriteLine("Categories: " + PCM.tableCategories.Count);
            //LoggerBold("Note: Only basic XDF conversions are supported, check Math and SavingMath values");
            RefreshTablelist(false);
            comboTableCategory.Text = "_All";
        }
        private void xDFToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ImportXDF();
            RefreshTablelist(false);
        }

        private void tinyTunerDBV6OnlyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ImportTinyTunerDB(ref PCM);
            RefreshTablelist(false);
        }


        private void cSVexperimentalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ImportxperimentalCSV();
        }

        private void cSV2ExperimentalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ImportXperimentalCsv2();
        }

        //Dialog for new tablelist: name + optional copy from current list / load from file
        private bool AskNewTableList(string defaultName, out string listName, out bool copyCurrent, out bool loadFile)
        {
            listName = defaultName;
            copyCurrent = false;
            loadFile = false;
            using (Form frm = new Form())
            {
                frm.Text = "New tablelist";
                frm.FormBorderStyle = FormBorderStyle.FixedDialog;
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.MinimizeBox = false;
                frm.MaximizeBox = false;
                frm.ShowInTaskbar = false;
                frm.ClientSize = new Size(380, 135);

                Label lbl = new Label { Text = "Name:", Location = new Point(10, 15), AutoSize = true };
                TextBox txt = new TextBox { Text = defaultName, Location = new Point(70, 12), Width = 300 };
                CheckBox chkCopy = new CheckBox { Text = "Copy tables from current list (" + PCM.CurrentTableListDisplayName + ")", Location = new Point(70, 42), AutoSize = true };
                CheckBox chkLoad = new CheckBox { Text = "Load tables from file...", Location = new Point(70, 66), AutoSize = true };
                Button btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(214, 100), Width = 75 };
                Button btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(295, 100), Width = 75 };
                frm.Controls.AddRange(new Control[] { lbl, txt, chkCopy, chkLoad, btnOk, btnCancel });
                frm.AcceptButton = btnOk;
                frm.CancelButton = btnCancel;
                txt.SelectAll();

                if (frm.ShowDialog(this) != DialogResult.OK)
                    return false;
                if (!string.IsNullOrWhiteSpace(txt.Text))
                    listName = txt.Text.Trim();
                copyCurrent = chkCopy.Checked;
                loadFile = chkLoad.Checked;
                return true;
            }
        }

        private void AddNewTableList(string ListName)
        {
            string listName = ListName;
            bool copyCurrent = false;
            bool loadFile = false;
            if (string.IsNullOrEmpty(ListName))
            {
                if (!AskNewTableList("List" + PCM.altTableDatas.Count.ToString(), out listName, out copyCurrent, out loadFile))
                    return;
            }
            int prevList = PCM.currentTableDatasList;
            PCM.SelectTableDatas(PCM.altTableDatas.Count, listName);    //Creates and selects new list
            if (copyCurrent)
                PCM.CopyTableDatasFrom(prevList);
            if (loadFile)
            {
                PCM.LoadTableList("", copyCurrent);     //Skip tables already copied from previous list
                FindTableLinks(PCM);
                comboTableCategory.Text = "_All";
            }
            else if (copyCurrent)
            {
                FindTableLinks(PCM);
            }
            RebuildTablelistMenu();
            //FilterTables(true);
            RefreshTablelist(true);
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewTableList("");
        }

        private void deleteTablelistToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PCM.altTableDatas.Count < 2)
                return;
            string name = PCM.CurrentTableListDisplayName;
            if (MessageBox.Show(this, "Delete tablelist \"" + name + "\" (" + PCM.tableDatas.Count.ToString() + " tables)?\nUnsaved changes in this list are lost.",
                "Delete tablelist", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            if (PCM.DeleteTableDatas(PCM.currentTableDatasList))
            {
                Logger("Tablelist deleted: " + name);
                RebuildTablelistMenu();
                RefreshTablelist(true);
                Navigate(0);
            }
        }

        private void insertRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentTd != null)
                {
                    TableData newTd = CurrentTd.ShallowCopy(true);
                    newTd.OS = PCM.OS;
                    frmTdEditor fte = new frmTdEditor(newTd,PCM.tableDatas);
                    fte.LoadTd();
                    if (fte.ShowDialog() == DialogResult.OK)
                    {
                        for (int id = 0; id < PCM.tableDatas.Count; id++)
                        {
                            if (PCM.tableDatas[id].guid == CurrentTd.guid)
                            {
                                PCM.tableDatas.Insert(id, newTd);
                                AddToRedoLog(newTd, PCM.tableDatas, "TableData", newTd.TableName, "", ReDo.RedoAction.Add, "", "", id);
                                dataGridView1.Invalidate();
                                break;
                            }
                        }
                    }
                    fte.Dispose();
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void editRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                TableData td = CurrentTd;
                frmTdEditor fte = new frmTdEditor(CurrentTd, PCM.tableDatas);
                fte.LoadTd();
                if (fte.ShowDialog() == DialogResult.OK)
                {
                    dataGridView1.Update();
                    this.Refresh();
                }
                fte.Dispose();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void deleteRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                List<TableData> rTds = new List<TableData>();
                for (int c=0;c<dataGridView1.SelectedCells.Count;c++)
                {
                    int r = dataGridView1.SelectedCells[c].RowIndex;
                    TableData rTd = (TableData)dataGridView1.Rows[r].DataBoundItem;
                    if (!rTds.Contains(rTd))
                    {
                        rTds.Add(rTd);
                    }
                }
                foreach(TableData rTd in rTds)
                {
                    RemoveTableConfig(PCM, rTd);
                }
                dataGridView1.Invalidate();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void duplicateTableConfigToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentTd != null)
                {
                    TableData newTd = CurrentTd.ShallowCopy(true);
                    int c = dataGridView1.CurrentCell.ColumnIndex;
                    int r = dataGridView1.CurrentCell.RowIndex;
                    for (int id = 0; id < PCM.tableDatas.Count; id++)
                    {
                        if (PCM.tableDatas[id].guid == CurrentTd.guid)
                        {
                            PCM.tableDatas.Insert(id, newTd);
                            AddToRedoLog(newTd, PCM.tableDatas, "TableData", newTd.TableName, "", ReDo.RedoAction.Add, "", "", id);
                            dataGridView1.Invalidate();
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void searchAndCompareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmMassCompare fmc = new frmMassCompare();
                fmc.PCM = PCM;
                fmc.td = CurrentTd;
                fmc.Text = "Search and Compare: " + fmc.td.TableName;
                fmc.Show();
                fmc.SelectCmpFiles();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }


        private void xMlgeneratorImportCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ImportXMLGeneratorCsv();
        }

        private void xMLGeneratorExportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExportXMLgeneratorCSV();
        }

        private void loadTablelistxmlTableseekImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PCM.LoadTableList();
            ImportDTC(ref PCM);
            ImportTableSeek(ref PCM);
            FindTableLinks(PCM);
            comboTableCategory.Text = "_All";
            RebuildTablelistMenu();     //List may be renamed after loaded file
            RefreshTablelist(false);
        }

        private void openMultipleBINToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmFileSelection frmF = new frmFileSelection();
                frmF.btnOK.Text = "Open files";
                frmF.LoadFiles(GetLastFolder(BinFilter));
                if (frmF.ShowDialog(this) == DialogResult.OK)
                {
                    SetLastFolder(BinFilter, frmF.txtFolder.Text);
                    for (int i = 0; i < frmF.listFiles.CheckedItems.Count; i++)
                    {
                        string newFile = frmF.listFiles.CheckedItems[i].Tag.ToString();
                        Logger("Opening file: " + newFile);
                        PcmFile newPCM = new PcmFile(newFile, true, PCM.configFileFullName);
                        AddtoCurrentFileMenu(newPCM);
                        PCM = newPCM;
                        LoadConfigforPCM(ref PCM);
                        OpenOtherTunImages(newFile, PCM);
                    }
                    SelectPCM();
                    RefreshTablelist(true);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void disableConfigAutoloadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            disableConfigAutoloadToolStripMenuItem.Checked = !disableConfigAutoloadToolStripMenuItem.Checked;

            AppSettings.disableTunerAutoloadSettings = disableConfigAutoloadToolStripMenuItem.Checked;
            AppSettings.Save();

        }

        #region BIN switching shortcuts

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            try
            {
                Keys key = keyData & Keys.KeyCode;
                Keys mods = keyData & Keys.Modifiers;
                if (key == Keys.Tab && (mods == Keys.Control || mods == (Keys.Control | Keys.Shift)))
                {
                    //Ctrl+Tab = next BIN, Ctrl+Shift+Tab = previous BIN
                    if (SwitchBinRelative(mods == Keys.Control ? 1 : -1))
                        return true;
                }
                else if (mods == Keys.Control)
                {
                    int n = -1;
                    if (key >= Keys.D1 && key <= Keys.D9)
                        n = key - Keys.D1;
                    else if (key >= Keys.NumPad1 && key <= Keys.NumPad9)
                        n = key - Keys.NumPad1;
                    if (n >= 0 && SwitchToBinLetter(Base26Encode(n)))
                        return true;    //Ctrl+1 = A, Ctrl+2 = B ...
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ProcessCmdKey: " + ex.Message);
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private bool SwitchBinRelative(int step)
        {
            if (LoadedPcms.Count < 2)
                return false;
            int idx = LoadedPcms.IndexOf(PCM);
            if (idx < 0)
                idx = 0;
            idx = (idx + step + LoadedPcms.Count) % LoadedPcms.Count;
            SwitchToBin(LoadedPcms[idx]);
            return true;
        }

        private bool SwitchToBinLetter(string letter)
        {
            int idx = FileLetters.IndexOf(letter);
            if (idx < 0 || idx >= LoadedPcms.Count)
                return false;
            if (LoadedPcms[idx] != PCM)
                SwitchToBin(LoadedPcms[idx]);
            return true;
        }

        private void SwitchToBin(PcmFile newPcm)
        {
            if (newPcm == null || newPcm == PCM)
                return;
            if (dataGridView1.IsCurrentCellInEditMode)
                dataGridView1.EndEdit();
            PCM = newPcm;
            SelectPCM();
        }

        #endregion

        #region Close BIN

        private void closeBINToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PCM == null || !LoadedPcms.Contains(PCM))
                return;
            CloseBin(PCM);
        }

        private void closeAllBINsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<PcmFile> toClose = new List<PcmFile>(LoadedPcms);
            //Close others first, current last: avoids reselecting a file that will be closed anyway
            if (PCM != null && toClose.Remove(PCM))
                toClose.Add(PCM);
            foreach (PcmFile p in toClose)
            {
                if (!CloseBin(p))
                    break;  //User cancelled
            }
        }

        private void closeLoadedBINToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            closeLoadedBINToolStripMenuItem.DropDownItems.Clear();
            for (int i = 0; i < LoadedPcms.Count; i++)
            {
                PcmFile p = LoadedPcms[i];
                string txt = FileLetters[i] + ": " + p.FileName;
                if (p.BufModified())
                    txt += " *";
                ToolStripMenuItem mi = new ToolStripMenuItem(txt);
                mi.Tag = p;
                mi.Checked = (p == PCM);
                mi.Click += CloseLoadedBinItem_Click;
                closeLoadedBINToolStripMenuItem.DropDownItems.Add(mi);
            }
            if (closeLoadedBINToolStripMenuItem.DropDownItems.Count == 0)
                closeLoadedBINToolStripMenuItem.DropDownItems.Add(new ToolStripMenuItem("(empty)") { Enabled = false });
            AddAiMenu();
        }

        private void CloseLoadedBinItem_Click(object sender, EventArgs e)
        {
            PcmFile p = ((ToolStripMenuItem)sender).Tag as PcmFile;
            if (p != null)
                CloseBin(p);
        }

        private static void RemoveTaggedMenuItem(ToolStripMenuItem parent, PcmFile pcm)
        {
            for (int i = parent.DropDownItems.Count - 1; i >= 0; i--)
            {
                if (parent.DropDownItems[i].Tag == pcm)
                    parent.DropDownItems.RemoveAt(i);
            }
        }

        /// <summary>
        /// Close BIN file loaded in Tuner. Returns false if user cancelled.
        /// </summary>
        public bool CloseBin(PcmFile closePcm)
        {
            try
            {
                int idx = LoadedPcms.IndexOf(closePcm);
                if (idx < 0)
                    return true;
                string fLetter = FileLetters[idx];

                if (closePcm.BufModified())
                {
                    DialogResult res = MessageBox.Show("File modified:\n" + closePcm.FileName + "\n\nSave modifications before closing?",
                        "Save changes?", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (res == DialogResult.Cancel)
                        return false;
                    if (res == DialogResult.Yes)
                    {
                        Logger("Saving to file: " + closePcm.FileName);
                        closePcm.SaveBin(closePcm.FileName);
                        Logger("File saved");
                    }
                }

                bool wasCurrent = (closePcm == PCM);
                if (wasCurrent)
                    ClearPanel2(true, true);

                LoadedPcms.RemoveAt(idx);
                FileLetters.RemoveAt(idx);

                RemoveTaggedMenuItem(currentFileToolStripMenuItem, closePcm);
                RemoveTaggedMenuItem(findDifferencesToolStripMenuItem, closePcm);
                RemoveTaggedMenuItem(findDifferencesHEXToolStripMenuItem, closePcm);
                RemoveTaggedMenuItem(addSegmentOffsetNodeToolStripMenuItem, closePcm);
                RemoveTaggedMenuItem(mirrorSegmentsFromCompareToolStripMenuItem, closePcm);
                RemoveTaggedMenuItem(searchTablesextraoffsetToolStripMenuItem, closePcm);

                TabPage infoTab = tabControlFileInfo.TabPages["tab" + fLetter];
                if (infoTab != null)
                {
                    tabControlFileInfo.TabPages.Remove(infoTab);
                    infoTab.Dispose();
                }

                if (TreeParts.SegmentPCM == closePcm)
                    TreeParts.SegmentPCM = null;
                peekpcms.Clear();

                if (selectedCompareBin == fLetter)
                    selectedCompareBin = null;

                Logger("Closed file: " + closePcm.FileName);

                if (LoadedPcms.Count == 0)
                {
                    PCM = new PcmFile();
                    currentBin = "A";
                    selectedCompareBin = null;
                    ClearTunerView();
                }
                else if (wasCurrent)
                {
                    currentBin = "";    //Closed letter must not be swapped to compare bin in SelectPCM
                    PCM = LoadedPcms[Math.Min(idx, LoadedPcms.Count - 1)];
                    SelectPCM();
                    RefreshTablelist(false);
                }

                //Make sure compare bin points to a loaded file other than current
                if (LoadedPcms.Count > 1 && (string.IsNullOrEmpty(selectedCompareBin) || !FileLetters.Contains(selectedCompareBin) || selectedCompareBin == currentBin))
                    selectedCompareBin = FileLetters.FirstOrDefault(x => x != currentBin);
                else if (LoadedPcms.Count < 2)
                    selectedCompareBin = null;

                return true;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(st.FrameCount - 1);
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
                return true;
            }
        }

        private void ClearTunerView()
        {
            this.Text = "Tuner";
            if (TunerMain != null)
                TunerMain.Text = this.Text;
            filteredTableDatas.Clear();
            dataGridView1.Invalidate();
            treeView1.SelectedNodes.Clear();
            treeView1.Nodes.Clear();
            foreach (TreeViewMS tv in new TreeViewMS[] { treeDimensions, treeMulti, treeValueType, treeCategory, treeSegments })
            {
                if (tv != null)
                {
                    tv.SelectedNodes.Clear();
                    tv.Nodes.Clear();
                }
            }
            txtDescription.Text = "";
        }

        #endregion

        private void saveAllBINFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (PcmFile pcmFile in LoadedPcms)
            {
                Logger("Saving file:" + pcmFile.FileName);
                pcmFile.SaveBin(pcmFile.FileName);
            }
            Logger("OK");
        }


        private void searchAndCompareAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmMassCompare fmc = new frmMassCompare();
                fmc.PCM = PCM;
                fmc.compareAll = true;
                //int id = Convert.ToInt32(dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells["id"].Value);
                fmc.td = CurrentTd;
                fmc.Text = "Search and Compare: " + fmc.td.TableName;
                fmc.Show();
                fmc.SelectCmpFiles();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void CompareSelectedTables()
        {
            try
            {
                List<TableData> tds = GetSelectedTableTds();
                if (tds.Count != 2)
                {
                    Logger("Select 2 tables!");
                    return;
                }

                TableData td1 = tds[0];
                TableData td2 = tds[1];
                if (td1.Rows != td2.Rows || td1.Columns != td2.Columns)
                {
                    Logger("Select 2 tables with equal size!");
                    return;
                }
                Logger("Comparing....");
                frmTableEditor frmT = new frmTableEditor(this);
                frmT.disableMultiTable = true;
                PcmFile pcm1 = PCM.ShallowCopy();
                pcm1.FileName = td1.TableName;
                PcmFile pcm2 = PCM.ShallowCopy();
                pcm2.FileName = td2.TableName;
                List<TableData> tds2 = new List<TableData>();
                tds2.Add(td1);
                frmT.PrepareTable(pcm1, td1, tds2, "A");
                frmT.AddCompareFiletoMenu(pcm2, "B: " + td2.TableName, "B");
                frmT.Show();
                frmT.radioSideBySide.Checked = true;
                frmT.LoadTable();

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }
        private void compareSelectedTablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CompareSelectedTables();
        }

        private void massModifyTableListsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string folder = TunerPaths.Root;
                List<string> tunerFiles = TunerPaths.GetTunerFiles(folder, SearchOption.AllDirectories);
                frmMassModifyTableData fmm = new frmMassModifyTableData();
                fmm.Show();
                fmm.LoadData(tunerFiles);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void massModifyTableListsSelectFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmFileSelection frmF = new frmFileSelection();
                frmF.btnOK.Text = "Open files";
                frmF.filter = TunerPaths.Ext + ";" + TunerPaths.LegacyExt;
                frmF.LoadFiles(TunerPaths.Root);
                List<string> tunerFiles = new List<string>();
                if (frmF.ShowDialog(this) == DialogResult.OK)
                {
                    for (int i = 0; i < frmF.listFiles.CheckedItems.Count; i++)
                    {
                        string newFile = frmF.listFiles.CheckedItems[i].Tag.ToString();
                        tunerFiles.Add(newFile);
                    }
                }
                frmF.Dispose();
                frmMassModifyTableData fmm = new frmMassModifyTableData();
                fmm.Show();
                fmm.LoadData(tunerFiles);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void moreSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMoreSettings frmTS = new frmMoreSettings();
            frmTS.ShowDialog();
            //FilterTables(true);
            RefreshTablelist(true);
        }

        private void timerFilter_Tick(object sender, EventArgs e)
        {
            keyDelayCounter++;
            if (keyDelayCounter > AppSettings.keyPressWait100ms)
            {
                timerFilter.Enabled = false;
                Debug.WriteLine("Filter timer");
                keyDelayCounter = 0;
                Navigating = true;
                //FilterTables(true);
                RefreshTablelist(true);
                Navigating = false;
            }
        }

        private void caseSensitiveFilteringToolStripMenuItem_Click(object sender, EventArgs e)
        {
            caseSensitiveFilteringToolStripMenuItem.Checked = !caseSensitiveFilteringToolStripMenuItem.Checked;
            FilterTables(true);
        }


        private void copySelectedTablesToToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<TableData> tableTds = GetSelectedTableTds();
            frmMassCopyTables fls = new frmMassCopyTables();
            fls.PCM = PCM;
            fls.tableTds = tableTds;
            fls.Show();
            fls.StartTableCopy();
        }

        private void OpenPatchSelector()
        {
            frmPatchSelector frmPS = new frmPatchSelector();
            frmPS.basefile = PCM;
            frmPS.tunerForm = this;
            frmPS.Show();
            Application.DoEvents();
            frmPS.LoadPatches();
        }

        public void ApplyPatch(string fileName)
        {
            try
            {
                Logger("Loading file: " + fileName);
                PatchList = LoadPatchFile(fileName);
                ApplyXMLPatch(ref PCM);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void applyPatchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenPatchSelector();
        }

        private List<TableData> GetSelectedTableTds()
        {
            List<TableData> tableTds = new List<TableData>();
            try
            {
                if (DisplayMode == DispMode.Tree)
                {
                    if (tabControl1.SelectedTab.Controls.Count > 0 && tabControl1.SelectedTab.Controls[0].GetType() == typeof(TreeViewMS))
                    {
                        TreeViewMS tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                        foreach (TreeNode tn in tv.SelectedNodes)
                        {
                            Tnode tnode = (Tnode)tn.Tag;
                            if (tnode.NodeType == NType.Table)
                                tableTds.Add(tnode.Td);
                        }
                        if (tableTds.Count == 0 && CurrentTd != null)
                            tableTds.Add(CurrentTd);
                    }
                }
                else
                {
                    for (int i = 0; i < dataGridView1.SelectedCells.Count; i++)
                    {
                        int row = dataGridView1.SelectedCells[i].RowIndex;
                        TableData xTd = (TableData)dataGridView1.Rows[row].DataBoundItem;
                        if (!tableTds.Contains(xTd))
                        {
                            tableTds.Add(xTd);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner, line " + line + ": " + ex.Message);
            }
            return tableTds;
        }

        private void GenerateTablePatch(bool createNew)
        {
            try
            {
                List<TableData> tableTds = GetSelectedTableTds();
                if (tableTds.Count == 0)
                {
                    Logger("No tables selected");
                    return;
                }
                string Description = "";
                List<XmlPatch> newPatch;
                string patchFname;
                if (createNew)
                {
                    string defName = Path.Combine(Application.StartupPath, "Patches", "newpatch.xmlpatch");
                    patchFname = SelectSaveFile(XmlPatchFilter, defName);
                    if (string.IsNullOrEmpty(patchFname))
                        return;
                    frmData frmD = new frmData();
                    frmD.Text = "Patch Description";
                    if (frmD.ShowDialog() == DialogResult.OK)
                        Description = frmD.txtData.Text;
                    frmD.Dispose();
                    newPatch = new List<XmlPatch>();
                }
                else
                {
                    patchFname = SelectFile("Select patch", XmlPatchFilter);
                    if (patchFname.Length == 0)
                        return;
                    newPatch = LoadPatchFile(patchFname);
                    if (newPatch.Count > 0)
                        Description = newPatch[0].Description;
                }
                for (int i = 0; i < tableTds.Count; i++)
                {
                    TableData pTd = tableTds[i];
                    XmlPatch xpatch = new XmlPatch();
                    xpatch.CompatibleOS = "Table:" + pTd.TableName + ",columns:" + pTd.Columns.ToString() + ",rows:" + pTd.Rows.ToString();
                    xpatch.XmlFile = PCM.configFile;
                    xpatch.Segment = PCM.GetSegmentName(pTd.addrInt);
                    xpatch.Description = Description;
                    for (int cell = 0; cell < pTd.Elements(); cell++)
                    {
                        xpatch.Data += GetValue(PCM.buf, pTd.CellAddress(cell), pTd, 0, PCM).ToString().Replace(",", ".") + " ";
                    }
                    newPatch.Add(xpatch);
                }
                Logger("Saving to file: " + Path.GetFileName(patchFname), false);

                using (FileStream stream = new FileStream(patchFname, FileMode.Create))
                {
                    System.Xml.Serialization.XmlSerializer writer = new System.Xml.Serialization.XmlSerializer(typeof(List<XmlPatch>));
                    writer.Serialize(stream, newPatch);
                    stream.Close();
                }
                Logger(" [OK]");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void GenerateTablePatchTableData()
        {
            try
            {
                List<TableData> tableTds = GetSelectedTableTds();
                if (tableTds.Count == 0)
                {
                    Logger("No tables selected");
                    return;
                }
                Logger("Creating patches...");
                for (int i = 0; i < tableTds.Count; i++)
                {
                    TableData srcTd = tableTds[i];
                    TableData patchTd = new TableData();
                    patchTd.addrInt = 0;
                    patchTd.DataType = InDataType.UBYTE;
                    patchTd.TableDescription = srcTd.TableDescription;
                    patchTd.TableName = "Patch: " + srcTd.TableName;
                    patchTd.Category = "Patch";
                    patchTd.AddCategory(srcTd.ExtraCategories);
                    patchTd.OS = srcTd.OS;
                    patchTd.CompatibleOS = "Table:" + srcTd.TableName + ",columns:" + srcTd.Columns.ToString() + ",rows:" + srcTd.Rows.ToString();
                    patchTd.Values = "TablePatch: ";
                    for (int cell = 0; cell < srcTd.Elements(); cell++)
                    {
                        patchTd.Values += GetValue(PCM.buf, srcTd.CellAddress(cell), srcTd, 0, PCM).ToString().Replace(",", ".") + " ";
                    }
                    PCM.tableDatas.Add(patchTd);
                }
                FilterTables(true);
                Logger(" [OK]");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void createPatchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GenerateTablePatch(true);
        }

        private void SetWorkingMode()
        {
            int workingMode = AppSettings.WorkingMode;
            string colsFile = null;

            //Settings menu is always available (Mode is there, user must not get stuck in Tourist mode).
            //Show all items first, cases below hide what they don't need
            settingsToolStripMenuItem.Visible = true;
            foreach (ToolStripItem ti in settingsToolStripMenuItem.DropDownItems)
                ti.Visible = true;
            toolStripSeparatorFileSession.Visible = (workingMode != 0);     //Session hidden in Tourist mode

            switch(workingMode)
            {
                case 0: //Tourist
                    touristToolStripMenuItem.Checked = true;
                    advancedToolStripMenuItem.Checked = false;
                    basicToolStripMenuItem.Checked = false;
                    //Tourist: Settings shows only Mode and shortcuts
                    foreach (ToolStripItem ti in settingsToolStripMenuItem.DropDownItems)
                        ti.Visible = (ti == modeToolStripMenuItem || ti == createProgramShortcutsToolStripMenuItem);
                    utilitiesToolStripMenuItem.Visible = false;

                    tableListToolStripMenuItem.Visible = false;
                    findDifferencesHEXToolStripMenuItem.Visible = false;
                    findDifferencesToolStripMenuItem.Visible = false;
                    applyPatchToolStripMenuItem.Visible = false;

                    saveAllBINFilesToolStripMenuItem.Visible = false;
                    openMultipleBINToolStripMenuItem.Visible = false;
                    reloadFileFromDiskToolStripMenuItem.Visible = false;
                    openCompareBINToolStripMenuItem.Visible = false;

                    cSVexperimentalToolStripMenuItem.Visible = false;
                    cSV2ExperimentalToolStripMenuItem.Visible = false;
                    xMLGeneratorExportToolStripMenuItem.Visible = false;
                    xMlgeneratorImportCSVToolStripMenuItem.Visible = false;
                    insertRowToolStripMenuItem.Enabled = false;
                    deleteRowToolStripMenuItem.Enabled = false;
                    editRowToolStripMenuItem.Enabled = false;
                    duplicateTableConfigToolStripMenuItem.Enabled = false;

                    dTCToolStripMenuItem.Visible = false;
                    tableSeekToolStripMenuItem.Visible = false;
                    tinyTunerDBV6OnlyToolStripMenuItem.Visible = false;
                    xMLGeneratorExportToolStripMenuItem.Visible = false;
                    xMlgeneratorImportCSVToolStripMenuItem.Visible = false;
                    cSVexperimentalToolStripMenuItem.Visible = false;
                    cSV2ExperimentalToolStripMenuItem.Visible = false;
                    massModifyTableListsToolStripMenuItem.Visible = false;
                    massModifyTableListsSelectFilesToolStripMenuItem.Visible = false;
                    swapSegmentsToolStripMenuItem.Visible = false;

                    showTablesWithEmptyAddressToolStripMenuItem.Visible = false;
                    showTablesWithEmptyAddressToolStripMenuItem.Checked = false;
                    unitsToolStripMenuItem.Visible = false;
                    resetTunerModeColumnsToolStripMenuItem.Visible = false;
                    groupExtraOffset.Visible = false;
                    btnFlash.Visible = false;
                    mapExtraOffsetButtonsToolStripMenuItem.Visible = false;
                    sessionToolStripMenuItem.Visible = false;
                    btnOriginFilter.Visible = false;
                    SelectedOrigin = "";        //No hidden filtering in tourist mode
                    if (string.IsNullOrEmpty(AppSettings.TunerColumnsTourist))
                    {
                        colsFile = Path.Combine(Application.StartupPath, "XML","TunerColumns", "Columns-Tourist.xml");
                    }
                    else
                    {
                        colsFile = AppSettings.TunerColumnsTourist;
                    }
                    break;
                case 1: //Basic
                    basicToolStripMenuItem.Checked = true;
                    touristToolStripMenuItem.Checked = false;
                    advancedToolStripMenuItem.Checked = false;

                    settingsToolStripMenuItem.Visible = true;
                    utilitiesToolStripMenuItem.Visible = true;
                    tableListToolStripMenuItem.Visible = true;
                    findDifferencesHEXToolStripMenuItem.Visible = true;
                    findDifferencesToolStripMenuItem.Visible = true;
                    applyPatchToolStripMenuItem.Visible = true;
                    swapSegmentsToolStripMenuItem.Visible = true;

                    saveAllBINFilesToolStripMenuItem.Visible = true;
                    openMultipleBINToolStripMenuItem.Visible = true;
                    reloadFileFromDiskToolStripMenuItem.Visible = true;
                    openCompareBINToolStripMenuItem.Visible = true;

                    cSVexperimentalToolStripMenuItem.Visible = false;
                    cSV2ExperimentalToolStripMenuItem.Visible = false;
                    xMLGeneratorExportToolStripMenuItem.Visible = false;
                    xMlgeneratorImportCSVToolStripMenuItem.Visible = false;
                    insertRowToolStripMenuItem.Enabled = false;
                    deleteRowToolStripMenuItem.Enabled = false;
                    editRowToolStripMenuItem.Enabled = false;
                    duplicateTableConfigToolStripMenuItem.Enabled = false;

                    dTCToolStripMenuItem.Visible = false;
                    tableSeekToolStripMenuItem.Visible = false;
                    tinyTunerDBV6OnlyToolStripMenuItem.Visible = false;
                    xMLGeneratorExportToolStripMenuItem.Visible = false;
                    xMlgeneratorImportCSVToolStripMenuItem.Visible = false;
                    cSVexperimentalToolStripMenuItem.Visible = false;
                    cSV2ExperimentalToolStripMenuItem.Visible = false;
                    massModifyTableListsToolStripMenuItem.Visible = false;
                    massModifyTableListsSelectFilesToolStripMenuItem.Visible = false;
                    swapSegmentsToolStripMenuItem.Visible = false;

                    showTablesWithEmptyAddressToolStripMenuItem.Visible = false;
                    showTablesWithEmptyAddressToolStripMenuItem.Checked = false;
                    unitsToolStripMenuItem.Visible = false;
                    resetTunerModeColumnsToolStripMenuItem.Visible = true;
                    groupExtraOffset.Visible = false;
                    btnFlash.Visible = false;
                    sessionToolStripMenuItem.Visible = false;
                    mapExtraOffsetButtonsToolStripMenuItem.Visible = false;
                    btnOriginFilter.Visible = true;
                    if (string.IsNullOrEmpty(AppSettings.TunerColumnsBasic))
                    {
                        colsFile = Path.Combine(Application.StartupPath, "XML", "TunerColumns", "Columns-Basic.xml");
                    }
                    else
                    {
                        colsFile = AppSettings.TunerColumnsBasic;
                    }
                    break;
                case 2: //Advanced
                    basicToolStripMenuItem.Checked = false;
                    touristToolStripMenuItem.Checked = false;
                    advancedToolStripMenuItem.Checked = true;
                    settingsToolStripMenuItem.Visible = true;

                    utilitiesToolStripMenuItem.Visible = true;
                    tableListToolStripMenuItem.Visible = true;
                    findDifferencesHEXToolStripMenuItem.Visible = true;
                    findDifferencesToolStripMenuItem.Visible = true;
                    applyPatchToolStripMenuItem.Visible = true;
                    swapSegmentsToolStripMenuItem.Visible = true;

                    saveAllBINFilesToolStripMenuItem.Visible = true;
                    openMultipleBINToolStripMenuItem.Visible = true;
                    reloadFileFromDiskToolStripMenuItem.Visible = true;
                    openCompareBINToolStripMenuItem.Visible = true;

                    advancedToolStripMenuItem.Checked = true;
                    cSVexperimentalToolStripMenuItem.Visible = true;
                    cSV2ExperimentalToolStripMenuItem.Visible = true;
                    xMLGeneratorExportToolStripMenuItem.Visible = true;
                    xMlgeneratorImportCSVToolStripMenuItem.Visible = true;
                    insertRowToolStripMenuItem.Enabled = true;
                    deleteRowToolStripMenuItem.Enabled = true;
                    editRowToolStripMenuItem.Enabled = true;
                    duplicateTableConfigToolStripMenuItem.Enabled = true;

                    dTCToolStripMenuItem.Visible = true;
                    tableSeekToolStripMenuItem.Visible = true;
                    tinyTunerDBV6OnlyToolStripMenuItem.Visible = true;
                    xMLGeneratorExportToolStripMenuItem.Visible = true;
                    xMlgeneratorImportCSVToolStripMenuItem.Visible = true;
                    cSVexperimentalToolStripMenuItem.Visible = true;
                    cSV2ExperimentalToolStripMenuItem.Visible = true;
                    massModifyTableListsToolStripMenuItem.Visible = true;
                    massModifyTableListsSelectFilesToolStripMenuItem.Visible = true;

                    showTablesWithEmptyAddressToolStripMenuItem.Visible = true;
                    showTablesWithEmptyAddressToolStripMenuItem.Checked = true;
                    unitsToolStripMenuItem.Visible = true;
                    resetTunerModeColumnsToolStripMenuItem.Visible = false;
                    groupExtraOffset.Visible = true;
                    btnFlash.Visible = true;
                    sessionToolStripMenuItem.Visible = true;
                    mapExtraOffsetButtonsToolStripMenuItem.Visible = true;
                    btnOriginFilter.Visible = true;
                    if (string.IsNullOrEmpty(AppSettings.TunerColumnsAdvanced))
                    {
                        colsFile = Path.Combine(Application.StartupPath, "XML", "TunerColumns", "Columns-Advanced.xml");
                    }
                    else
                    {
                        colsFile = AppSettings.TunerColumnsAdvanced;
                    }
                    break;
            }
            LoadColumnsPreset(colsFile);
            ReorderColumns();
        }

        private void LoadColumnsPreset(string colsFile)
        {
            ColumnsFile = colsFile;
            if (!string.IsNullOrEmpty(colsFile) && File.Exists(colsFile))
            {
                Debug.WriteLine("Loading column preset: " + colsFile);
                System.Xml.Serialization.XmlSerializer reader = new System.Xml.Serialization.XmlSerializer(typeof(List<ColumnOrder>));
                System.IO.StreamReader file = new System.IO.StreamReader(colsFile);
                columnorder = (List<ColumnOrder>)reader.Deserialize(file);
                file.Close();
                TableData tdCol = new TableData();
                foreach (var prop in tdCol.GetType().GetProperties())
                {
                    BrowsableAttribute browsable = (BrowsableAttribute)Attribute.GetCustomAttribute(prop, typeof(BrowsableAttribute));
                    if (browsable != null && !browsable.Browsable)
                        continue;
                    ColumnOrder co = columnorder.Where(X => X.Column == prop.Name).FirstOrDefault();
                    if (co == null)
                    {
                        co = new ColumnOrder();
                        co.Column = prop.Name;
                        co.Width = prop.Name.Length * 9;
                        co.Visible = false;
                        columnorder.Add(co);
                    }
                }
            }
            else
            {
                columnorder = new List<ColumnOrder>();
                TableData tdCol = new TableData();
                foreach (var prop in tdCol.GetType().GetProperties())
                {
                    BrowsableAttribute browsable = (BrowsableAttribute)Attribute.GetCustomAttribute(prop, typeof(BrowsableAttribute));
                    if (browsable != null && !browsable.Browsable)
                        continue;
                    ColumnOrder co = new ColumnOrder();
                    co.Column = prop.Name;
                    co.Width = prop.Name.Length * 9;
                    if (AppSettings.WorkingMode == 2) //Advanced
                        co.Visible = true;
                    else
                        co.Visible = TunerModeColumns.Contains(co.Column);
                    columnorder.Add(co);
                }
            }
            FillFilterby();
        }
        private void SelectTreemode()
        {
            if (DisplayMode == DispMode.Tree)
                return;
            DisplayMode = DispMode.Tree;
            dataGridView1.Visible = false;
            treeView1.Visible = false;
                //treeView1.SelectedNodes.Clear();
            if (splitTree == null)
            {
                splitTree = new SplitContainer();
                splitTree.Dock = DockStyle.Fill;
                splitTreeInfo = new SplitContainer();
                splitTreeInfo.Dock = DockStyle.Fill;
                splitTree.Panel1.Controls.Add(splitTreeInfo);
                splitTreeInfo.Orientation = Orientation.Horizontal;
                splitTree.Orientation = Orientation.Vertical;
                splitTreeInfo.Panel1.Controls.Add(tabControl1);
                splitContainerListView.Panel1.Controls.Add(splitTree);
                splitTreeInfo.SplitterDistance = splitTreeInfo.Height - 35;
                if (AppSettings.TunerTreeUseMouseHover)
                {
                    //tabControl1.Dock = DockStyle.None;
                    //tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                    //Application.DoEvents();
                    labelTreeTableTip = new Label();
                    splitTreeInfo.Panel2.Controls.Add(labelTreeTableTip);
                    labelTreeTableTip.Dock = DockStyle.Fill;
                    labelTreeTableTip.BorderStyle = BorderStyle.Fixed3D;
                    //labelTreeTableTip.Height = 35;
                    //labelTreeTableTip.Font = new Font("Arial", 8);
                    //tabControl1.Height = splitTree.Height - 35;
                }
                else
                {
                    splitTreeInfo.Panel2Collapsed = true;
                    tabControl1.Dock = DockStyle.Fill;
                }
                tabControl1.Dock = DockStyle.Fill;
                //tabControl1.Top = 0;
                //tabControl1.Left = 0;
                //tabControl1.Width = splitTree.Panel1.Width;
                tabDimensions.Enter += TabDimensions_Enter;
                tabValueType.Enter += TabValueType_Enter;
                tabPatches.Enter += TabPatches_Enter;
                tabCategory.Enter += TabCategory_Enter;
                tabSegments.Enter += TabSegments_Enter;
                tabSettings.Enter += TabSettings_Enter;
                tabSettings.Leave += TabSettings_Leave;
                tabFileInfo.Enter += TabFileInfo_Enter;
                tabMultiTree.Enter += TabMultiTree_Enter;
            }
            splitTree.Visible = true;
            splitContainerListMode.Visible = false;
            tabControl1.Visible = true;
            //currentTab = "Dimensions";
            //LoadDimensions();
            btnCollapse.Visible = true;
            btnExpand.Visible = true;
            //numIconSize.Visible = true;
            //labelIconSize.Visible = true;
            cutToolStripMenuItem.Enabled = false;
            copyToolStripMenuItem.Enabled = false;
            pasteToolStripMenuItem.Enabled = false;
            selectToolStripMenuItem.Enabled = true;
            //labelBy.Visible = false;
            //comboFilterBy.Visible = false;
            //comboFilterBy.Text = "TableName";
            labelCategory.Visible = false;
            comboTableCategory.Visible = false;
            comboTableCategory.Text = "_All";
            btnExecute.Visible = false;
            txtMath.Visible = false;
            FilterTables(true);
        }


        private void TabMultiTree_Enter(object sender, EventArgs e)
        {
            if (currentTab == tabMultiTree)
                return;
            currentTab = tabMultiTree;
            Debug.WriteLine("TabMultiTree_Enter");
            FilterTree(true);
        }

        private void LoadMultiTree()
        {
            try
            {

                Cursor.Current = Cursors.WaitCursor;
                Application.DoEvents();
                if (tabMultiTree.Controls.Contains(treeMulti))
                {
                    treeMulti.SelectedNodes.Clear();
                    treeMulti.Nodes.Clear();
                }
                else
                {
                    treeMulti = new TreeViewMS();
                    treeMulti.Name = "TreeMulti";
                    SetIconSize();
                    treeMulti.ImageList = imageList1;
                    treeMulti.CheckBoxes = false;
                    treeMulti.Dock = DockStyle.Fill;
                    treeMulti.HideSelection = false;
                    tabMultiTree.Controls.Add(treeMulti);
                    treeMulti.AfterSelect += Tree_AfterSelect;
                    treeMulti.NodeMouseClick += Tree_NodeMouseClick;
                    treeMulti.AfterExpand += TreeMulti_AfterExpand;
                    treeMulti.NodeMouseHover += Tree_NodeMouseHover;
                }
                AddNodes(treeMulti.Nodes, PCM,filteredTableDatas.ToList(), true);
                Cursor.Current = Cursors.Default;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner, line " + line + ": " + ex.Message);
            }

        }


        private void Tree_NodeMouseHover(object sender, TreeNodeMouseHoverEventArgs e)
        {
            //TreeNode selNode = (TreeNode)treeView1.GetNodeAt(treeView1.PointToClient(Cursor.Position));
            if (labelTreeTableTip == null)
            {
                return;
            }
            TreeNode selNode = (TreeNode)e.Node;
            if (selNode != null)
            {
                Tnode tnode1 = (Tnode)selNode.Tag;
                if (tnode1.NodeType == NType.Table)
                {
                    labelTreeTableTip.Text = tnode1.Td.TableName.Trim() +" - " + tnode1.Td.TableDescription.Trim();
                }
            }
        }

        private void TreeMulti_AfterExpand(object sender, TreeViewEventArgs e)
        {
            foreach (TreeNode node in e.Node.Nodes)
            {
                if (AppSettings.TableExplorerUseCategorySubfolder && e.Node.Parent == null)
                {
                    {
                        Tnode tnode1 = (Tnode)node.Tag;
                        if (!IncludesCollection(node, NType.Category, false))
                            AddCategories(node.Nodes, tnode1.filteredTds, false);
                    }
                }
                else
                {
                    AddTablesToTree(node);
                }
            }
        }

        private void Tree_AfterExpand(object sender, TreeViewEventArgs e)
        {
            if (AppSettings.TableExplorerUseCategorySubfolder && e.Node.Parent == null )
            {
                Tnode tnode1 = (Tnode)e.Node.Tag;
                if (!IncludesCollection(e.Node, NType.Category, false))
                    AddCategories(e.Node.Nodes, tnode1.filteredTds, false);
            }
            AddTablesToTree(e.Node);
            foreach(TreeNode node in e.Node.Nodes)
            {
                AddTablesToTree(node);
            }
        }

        private void UpdateFileInfoTab()
        {
            try
            {
                if (currentTab != tabFileInfo)
                    return;
                tabControlFileInfo.Dock = DockStyle.Fill;
                for (int l=0;l<LoadedPcms.Count;l++)
                {
                    string tabName = "tab" + FileLetters[l];
                    if (tabControlFileInfo.TabPages[tabName] == null)
                    {
                        TabPage newTab = new TabPage(FileLetters[l]);
                        newTab.Name = tabName;
                        tabControlFileInfo.TabPages.Add(newTab);
                        PcmFile infoPcm = LoadedPcms[l];
                        RichTextBox rBox = new RichTextBox();
                        tabControlFileInfo.TabPages[tabName].Controls.Add(rBox);
                        rBox.Font = new Font("Consolas", 8);
                        rBox.Dock = DockStyle.Fill;
                        ShowFileInfo(infoPcm, rBox);
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void TabFileInfo_Enter(object sender, EventArgs e)
        {
            if (currentTab == tabFileInfo)
                return;
            currentTab = tabFileInfo;
            UpdateFileInfoTab();
        }

        private void SelectListMode()
        {
            if (DisplayMode == DispMode.List)
                return;
            RefreshListModeTree();
            DisplayMode = DispMode.List;
            ClearPanel2(false,true);
            if (splitTree != null)
                splitTree.Visible = false;
            splitContainerListMode.Visible = true;
            if (hstForm != null || AppSettings.TunerListModeTreeWidth == 0 || AppSettings.TunerListModeTreeWidth > this.Width/2)
            {
                splitContainerListMode.SplitterDistance = 200;
            }
            else if (AppSettings.TunerListModeTreeWidth > 0)
            {
                splitContainerListMode.SplitterDistance = AppSettings.TunerListModeTreeWidth;
            }
                
            dataGridView1.Visible = true;
            dataGridView1.Invalidate();
            treeView1.Visible = true;
            treeView1.Dock = DockStyle.Fill;
            //treeView1.SelectedNodes.Clear();
            //treeView1.Nodes.Clear();
            if (treeView1.Nodes.Count == 0)
            {
                AddNodes(treeView1.Nodes, PCM, PCM.tableDatas, true);
                treeView1.AfterSelect += TreeView1_AfterSelect;
                treeView1.AfterExpand += TreeView1_AfterExpand;
                treeView1.NodeMouseClick += TreeView1_NodeMouseClick;
            }
            btnCollapse.Visible = false;
            btnExpand.Visible = false;
            //numIconSize.Visible = false;
            //labelIconSize.Visible = false;
            cutToolStripMenuItem.Enabled = true;
            copyToolStripMenuItem.Enabled = true;
            pasteToolStripMenuItem.Enabled = true;
            selectToolStripMenuItem.Enabled = false;

            labelBy.Visible = true;
            comboFilterBy.Visible = true;
            labelCategory.Visible = true;
            comboTableCategory.Visible = true;
            btnExecute.Visible = true;
            txtMath.Visible = true;
        }


        private void TreeView1_AfterExpand(object sender, TreeViewEventArgs e)
        {
            Tnode tnode1 = (Tnode)e.Node.Tag;
            if (e.Node.Name == "All")
            {
                TreeParts.AddTablesToTree(e.Node);
            }
            if (e.Node.Name != "All")
            { 
                TreeParts.AddChildNodes(e.Node, PCM);
                foreach (TreeNode node in e.Node.Nodes)
                {
                    TreeParts.AddChildNodes(node, PCM);
                }
            }            
        }

        private void TreeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Right && treeView1.SelectedNode.Parent.Name == "Patches")
                {
                    contextMenuStripPatch.Show(Cursor.Position.X, Cursor.Position.Y);
                }
                ContextMenuStrip cxMenu = new ContextMenuStrip();
                MenuItem mi = new MenuItem("Expand all");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner, line " + line + ": " + ex.Message);
            }
        }

        private void ShowPatch(Patch Patch)
        {
            try
            {
                ClearPanel2(false,true);
                dataGridView1.Visible = true;
                dataGridView1.DataSource = Patch.patches;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner showPatch, line " + line + ": " + ex.Message);
            }
        }

        private void FilterByTreeview1()
        {
            try
            {
                //if (!treeView1.Nodes["All"].IsSelected && !treeView1.Nodes["Patches"].IsSelected && treeView1.SelectedNodes.Count > 0)
                if (!treeView1.Nodes["Patches"].IsSelected && treeView1.SelectedNodes.Count > 0)
                {
                    Debug.WriteLine("Filtering by tree");
                    DrawingControl.SuspendDrawing(dataGridView1);
                    this.dataGridView1.SelectionChanged -= new System.EventHandler(this.DataGridView1_SelectionChanged);
                    List<TableData> newTDList = new List<TableData>();
                    foreach (TreeNode tn in treeView1.SelectedNodes)
                    {
                        TreeParts.Tnode tnode = (TreeParts.Tnode)tn.Tag;
                        newTDList.AddRange(tnode.filteredTds);
                    }
                    filteredTableDatas.Clear();
                    filteredTableDatas.AddRange(newTDList);
                    dataGridView1.DataSource = filteredTableDatas;
                    dataGridView1.Invalidate();
                    this.dataGridView1.SelectionChanged += new System.EventHandler(this.DataGridView1_SelectionChanged);
                    DrawingControl.ResumeDrawing(dataGridView1);
                    Debug.WriteLine("OK");
                    Debug.WriteLine("Total table count, filtered by selected tree node: " + newTDList.Count.ToString());
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner, line " + line + ": " + ex.Message);
            }

        }
        private void TreeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                Debug.WriteLine("Treeview1 afterselect");
                TreeParts.Tnode tnode = (TreeParts.Tnode)e.Node.Tag;
                if (e.Node.Name == "Patches")
                {
                    TreeParts.AddPatchNodes(e.Node, PCM);
                    treeView1.ContextMenuStrip = contextMenuStripPatch;
                    return;
                }
                if (tnode.NodeType == TreeParts.NType.Patch)
                {
                    ShowPatch(tnode.Patch);
                    treeView1.ContextMenuStrip = contextMenuStripPatch;
                    return;
                }
                treeView1.ContextMenuStrip = contextMenuStripListTree;
                if (e.Action == TreeViewAction.ByKeyboard || e.Action == TreeViewAction.ByMouse)
                {
                    SaveCurrentPath(treeView1);
                    FilterByTreeview1();
                }
                else
                {
                    FilterByTreeview1();
                }
                ShowTableDescription(PCM, tnode.Td);
                if (e.Node.Name != "All" && e.Node.Parent != null)
                    TreeParts.AddChildNodes(e.Node, PCM);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner TreeView1_AfterSelect, line " + line + ": " + ex.Message);
            }
        }

        private void Tree_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Right)
                {
                    contextMenuStripTree.Show(Cursor.Position.X, Cursor.Position.Y);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void FindCheckedNodes(TreeNode tn, ref List<int> tableIds)
        {
            if (tn.Nodes.Count > 0)
            {
                foreach (TreeNode tnChild in tn.Nodes)
                    FindCheckedNodes(tnChild, ref tableIds);
            }
            else
            {
                if (tn.Checked)
                    tableIds.Add((int)tn.Tag);
            }
        }

        private void Tree_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Nodes.Count > 0)
            {
                if (e.Node.Checked)
                {
                    foreach (TreeNode tn in e.Node.Nodes)
                        tn.Checked = true;
                }
                else
                {
                    foreach (TreeNode tn in e.Node.Nodes)
                        tn.Checked = false;
                }
            }
        }

        private bool AutoMultiTable()
        {
            try
            {
                if (!chkAutoMulti1d.Checked)
                    return false;
                TreeViewMS tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                if (tv.SelectedNode == null)
                    return false;
                //if (tv.SelectedNode.Tag != null)
                  //  return;
                List<TableData> tableTds = new List<TableData>();
                foreach (TreeNode tn in tv.SelectedNode.Nodes)
                {
                    Tnode tnode = (Tnode)tn.Tag;
                    TableData sTd = tnode.Td;
                    if (sTd != null && sTd.Dimensions() == 1 && !sTd.TableName.Contains("[") && !sTd.TableName.Contains("."))
                        tableTds.Add(sTd);
                }
                if (tableTds.Count > 0)
                {
                    //ClearPanel2();
                    OpenTableEditor(tableTds);
                    return true;
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
            return false;
        }

        private void SaveCurrentPath(TreeViewMS tv)
        {
            try
            {
                if (Navigating)
                {
                    Debug.WriteLine("Navigating, saving disabled");
                    //return;
                }
                List<string> path = GetCurrentNodePath(tv);
                if (path == null || path.Count ==0 )
                {
                    Debug.WriteLine("Empty path, not saving");
                    return;
                }
                TabPage tab = tabControl1.SelectedTab;
                Tnode tnode = (Tnode)tv.SelectedNode.Tag;
                TableData td = null;
                if (DisplayMode == DispMode.List)
                {
                    tab = null;
                    if (filteredTableDatas.Count > 0 && dataGridView1.Rows.Count > 0) 
                    {
                        if (dataGridView1.CurrentRow.DataBoundItem.GetType() == typeof(TableData))
                        {
                            td = (TableData)dataGridView1.CurrentRow.DataBoundItem;
                            path.Insert(0, td.TableName);
                        }
                        else if (dataGridView1.CurrentRow.DataBoundItem.GetType() == typeof(XmlPatch))
                        {
                            XmlPatch patch = (XmlPatch)dataGridView1.CurrentRow.DataBoundItem;
                            path.Insert(0, patch.Name);
                        }
                    }
                }
                else
                {
                    td = tnode.Td;
                }
                Navi navi = new Navi(tab, path, txtFilter.Text, comboFilterBy.Text, td);
                Navi naviPrev = PCM.Navigator.LastOrDefault();
                if (naviPrev != null && naviPrev.Path != null && naviPrev.Path.Count > 0 && navi.Tab != null && navi.Tab.Name != null)
                {
                    if (navi.NodeSerial() == naviPrev.NodeSerial())
                    {
                        Debug.WriteLine("Duplicate Navi, not saving");
                        return;
                    }

                    int count = 0;
                    for (int n= PCM.Navigator.Count-1; n>= 0; n--)
                    {
                        naviPrev = PCM.Navigator[n];
                        if (navi.PathSerial() == naviPrev.PathSerial())
                        {
                            count++;
                            if (count >= AppSettings.NavigatorMaxTablesPerNode)
                            {
                                Debug.WriteLine( AppSettings.NavigatorMaxTablesPerNode.ToString() + " nodes in same path. removing oldest");
                                PCM.Navigator.RemoveAt(n);
                                break;
                            }
                        }
                        else
                        {
                            Debug.WriteLine("After " + count.ToString() + " navi's, found navi with different path. Saving");
                            break;
                        }
                    }
                }
                PCM.Navigator.Add(navi);
                Debug.WriteLine("Adding navi: " + navi.NodeSerial());
                while (PCM.Navigator.Count > AppSettings.NavigatorMaxTablesTotal)
                {
                    Debug.WriteLine("Removing items from navigator, currentcount: " + PCM.Navigator.Count);
                    PCM.Navigator.RemoveAt(0);
                }
                PCM.NaviCurrent = PCM.Navigator.Count - 1;
                if (path == null || path.Count == 0)
                {
                    return;
                }
                if (PCM.SelectedNode.ContainsKey(tv.Name))
                {
                    PCM.SelectedNode[tv.Name].Clear();
                    PCM.SelectedNode[tv.Name].AddRange(path);
                }
                else
                {
                    PCM.SelectedNode.Add(tv.Name, path);
                }
                ToolStripMenuItem mi = treemodeToolStripMenuItem;
                if (DisplayMode == DispMode.Tree)
                {
                    mi = listmodeToolStripMenuItem;
                }
                mi.Tag = PCM.NaviCurrent;
                StringBuilder pathStr = new StringBuilder();
                for (int i = 0; i < path.Count - 1; i++)
                {
                    pathStr.Append(path[i] + "=>");
                }
                pathStr.Append(path.Last());
                mi.Text = pathStr.ToString();
                mi.Visible = true;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void RestorePath_Click(object sender, EventArgs e, DispMode mode)
        {
            try
            {
                ToolStripMenuItem mi = (ToolStripMenuItem)sender;
                int pos = (int)mi.Tag;
                Navi navi = PCM.Navigator[pos].ShallowCopy();
                if (mode == DispMode.List)
                {
                    navi.Tab = null;
                }
                Navigating = true;

                TreeViewMS tv;
                if (navi.Tab == null)
                {
                    radioListMode.Checked = true;
                    tv = treeView1;
                }
                else
                {
                    radioTreeMode.Checked = true;
                    tabControl1.SelectedTab = navi.Tab;
                    tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                }
                txtFilter.TextChanged -= txFilter_TextChanged;
                txtFilter.Text = "";
                comboFilterBy.Text = navi.FilterBy;
                txtFilter.Text = navi.Filter;
                FilterTables(false);
                RestoreNodePath(tv, navi.Path, PCM);
                if (DisplayMode == DispMode.List)
                {
                    for (int r = 0; r < dataGridView1.Rows.Count; r++)
                    {
                        TableData cTd = (TableData)dataGridView1.Rows[r].DataBoundItem;
                        if (cTd.guid == navi.Td.guid)
                        {
                            dataGridView1.CurrentCell = dataGridView1.Rows[r].Cells["TableName"];
                            break;
                        }
                    }
                }
                Application.DoEvents();
                txtFilter.TextChanged += txFilter_TextChanged;
                Navigating = false;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void Tree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                //Logger(DateTime.Now.ToString() + " After Select");
                Debug.WriteLine("Tree_AfterSelect");
                if (e.Node == null || e.Node.Tag == null)
                    return;
                Tnode tnode1 = (Tnode)e.Node.Tag;
                if (e.Node.Name == "Patches")
                {
                    ClearPanel2(false,true);
                    ShowPatchSelector();
                    return;
                }
                if (tnode1.NodeType == NType.Patch)
                {
                    return;
                }
                if (tabControl1.SelectedTab.Name == "tabSettings" || tabControl1.SelectedTab.Name == "tabPatches")
                    return;
                TreeViewMS tms = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                if (e.Action == TreeViewAction.ByKeyboard || e.Action == TreeViewAction.ByMouse)
                {
                    SaveCurrentPath(tms);
                }
                if (AppSettings.TableExplorerUseCategorySubfolder && 
                    (e.Node.Parent == null || tnode1.ParentTnode == null|| tnode1.ParentTnode.Isroot))
                {
                    if (!IncludesCollection(e.Node,NType.Category,false))
                        AddCategories(e.Node.Nodes, tnode1.filteredTds,false);
                }
                AddTablesToTree(e.Node);

                if (tnode1.NodeType != NType.Table)
                {
                    if (AutoMultiTable())
                        return; 
                    //If multitable fail, we may have other tasks to do
                }
                if (!splitTree.Panel2.Controls.ContainsKey("frmTableEditor"))
                    ClearPanel2(false,true);
                List<TableData> tableTds = new List<TableData>();
                foreach (TreeNode tn in tms.SelectedNodes)
                {
                    TreeParts.Tnode tnode = (TreeParts.Tnode)tn.Tag;
                    if (tnode.NodeType == TreeParts.NType.Table)
                        tableTds.Add(((TreeParts.Tnode)tn.Tag).Td);
                }
                if (tableTds.Count > 0)
                {
                    ShowTableDescription(PCM, tableTds[0]);
                    if (AppSettings.TunerTreeUseMouseHover)
                    {
                        labelTreeTableTip.Text = tableTds[0].TableName.Trim() + " - " + tableTds[0].TableDescription.Trim();
                    }
                }
                if (histogramTableSelectionEnabled)
                {
                    hstForm.SetupTable(PCM, tableTds[0]);
                }
                if (tableTds == null || tableTds.Count == 0)
                {
                    ClearPanel2(false,true);
                }
                else
                {
                    EnableTreeModeAxisMenus(CurrentTd);
                    OpenTableEditor(tableTds);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void TabSegments_Enter(object sender, EventArgs e)
        {
            if (currentTab == tabSegments)
                return;
            Debug.WriteLine("TabSegments_Enter");
            currentTab = tabSegments;
            FilterTree(true);
        }

        private void ShowPatchSelector()
        {
            frmPatchSelector frmP = new frmPatchSelector();
            frmP.tunerForm = this;
            frmP.basefile = PCM;
            frmP.TopLevel = false;
            frmP.Dock = DockStyle.Fill;
            frmP.FormBorderStyle = FormBorderStyle.None;
            //frmP.splitContainer1.SplitterWidth = frmP.splitContainer1.Height;
            frmP.splitContainer1.Panel2Collapsed = true;
            frmP.splitContainer1.Panel2.Hide();
            splitTree.Panel2.Controls.Add(frmP);
            frmP.Show();
            Application.DoEvents();
            frmP.LoadPatches();
        }

        private void TabPatches_Enter(object sender, EventArgs e)
        {
            if (currentTab == tabPatches)
                return;
            if (PCM == null || PCM.configFileFullName == null || PCM.configFileFullName.Length == 0)
                return;
            currentTab = tabPatches;
            ClearPanel2(false,true);
            ShowPatchSelector();
        }

        private void TabValueType_Enter(object sender, EventArgs e)
        {
            if (currentTab == tabValueType)
                return;
            currentTab = tabValueType;
            Debug.WriteLine("TabValueType_Enter");
            FilterTree(true);
        }

        private void TabDimensions_Enter(object sender, EventArgs e)
        {
            if (currentTab == tabDimensions)
                return;
            currentTab = tabDimensions;
            Debug.WriteLine("TabDimensions_Enter");
            FilterTree(true);
        }

        private void TabCategory_Enter(object sender, EventArgs e)
        {
            if (currentTab == tabCategory)
                return;
            currentTab = tabCategory;
            Debug.WriteLine("TabCategory_Enter");
            FilterTree(true);
        }

        private void TabSettings_Leave(object sender, EventArgs e)
        {
            AppSettings.TableExplorerIconSize = (int)numIconSize.Value;
            AppSettings.NavigatorMaxTablesPerNode = (int)numNaviMaxTablesPerNode.Value;
            AppSettings.NavigatorMaxTablesTotal = (int)numNaviMaxTablesTotal.Value;
            while (PCM.Navigator.Count > AppSettings.NavigatorMaxTablesTotal)
            {
                Debug.WriteLine("Removing items from navigator, currentcount: " + PCM.Navigator.Count);
                PCM.Navigator.RemoveAt(PCM.Navigator.Count - 1);
            }
            AppSettings.TunerShowTableCount = chkShowTableCount.Checked;
            AppSettings.Save();
            SetIconSize();
            RefreshListModeTree();
        }

        private void TabSettings_Enter(object sender, EventArgs e)
        {
            if (currentTab == tabSettings)
                return;
            currentTab = tabSettings;
        }

        private void SetIconSize()
        {
            try
            {
                if (iconSize != (int)numIconSize.Value)
                {
                    //Size modified since last call
                    iconSize = (int)numIconSize.Value;
                    imageList1.ImageSize = new Size(iconSize, iconSize);
                    imageList1.Images.Clear();
                    string folderIcon = Path.Combine(Application.StartupPath, "Images", "FolderOpen.png");
                    imageList1.Images.Add(Image.FromFile(folderIcon));
                    string iconFolder = Path.Combine(Application.StartupPath, "Images");
                    GalleryArray = System.IO.Directory.GetFiles(iconFolder);
                    for (int i = 0; i < GalleryArray.Length; i++)
                    {
                        if (GalleryArray[i].ToLower().EndsWith(".png"))
                        {
                            //Debug.WriteLine("Icon: " + GalleryArray[i]);
                            //imageList1.Images.Add(Path.GetFileName(GalleryArray[i]), Icon.ExtractAssociatedIcon(GalleryArray[i]));
                            imageList1.Images.Add(Path.GetFileName(GalleryArray[i]), Image.FromFile(GalleryArray[i]));
                        }
                    }
                }
                if (treeDimensions != null)
                {
                    treeDimensions.ItemHeight = iconSize + 2;
                    treeDimensions.Indent = iconSize + 4;
                    treeDimensions.Font = AppSettings.TableExplorerFont.ToFont();
                }
                if (treeCategory != null)
                {
                    treeCategory.ItemHeight = iconSize + 2;
                    treeCategory.Indent = iconSize + 4;
                    treeCategory.Font = AppSettings.TableExplorerFont.ToFont();
                }
                if (treeSegments != null)
                {
                    treeSegments.ItemHeight = iconSize + 2;
                    treeSegments.Indent = iconSize + 4;
                    treeSegments.Font = AppSettings.TableExplorerFont.ToFont();
                }
                if (treeValueType != null)
                {
                    treeValueType.ItemHeight = iconSize + 2;
                    treeValueType.Indent = iconSize + 4;
                    treeValueType.Font = AppSettings.TableExplorerFont.ToFont();
                }
                if (treeMulti != null)
                {
                    treeMulti.ItemHeight = iconSize + 2;
                    treeMulti.Indent = iconSize + 4;
                    treeMulti.Font = AppSettings.TableExplorerFont.ToFont();
                }

                treeView1.ItemHeight = iconSize + 2;
                treeView1.Indent = iconSize + 4;
                treeView1.Font = AppSettings.TableExplorerFont.ToFont();
                ApplyTableListFont(AppSettings.TableExplorerFont.ToFont());
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void LoadDimensions()
        {
            try
            {
                if (tabDimensions.Controls.Contains(treeDimensions))
                {
                    treeDimensions.Nodes.Clear();
                    treeDimensions.SelectedNodes.Clear();
                }
                else
                {
                    Cursor.Current = Cursors.WaitCursor;
                    Application.DoEvents();
                    treeDimensions = new TreeViewMS();
                    treeDimensions.Name = "treeDimensions";
                    SetIconSize();
                    treeDimensions.ImageList = imageList1;
                    treeDimensions.CheckBoxes = false;
                    treeDimensions.Dock = DockStyle.Fill;
                    treeDimensions.HideSelection = false;
                    tabDimensions.Controls.Add(treeDimensions);
                    //treeDimensions.AfterCheck += Tree_AfterCheck;
                    treeDimensions.AfterSelect += Tree_AfterSelect;
                    treeDimensions.NodeMouseClick += Tree_NodeMouseClick;
                    treeDimensions.AfterExpand += Tree_AfterExpand;
                    treeDimensions.NodeMouseHover += Tree_NodeMouseHover;
                }
                AddDimensions(treeDimensions.Nodes, filteredTableDatas.ToList(),false);

                if (AppSettings.TableExplorerUseCategorySubfolder)
                {
                    Debug.WriteLine("Using subcats");
                    foreach (TreeNode node in treeDimensions.Nodes)
                    {
                        Tnode tnode = (Tnode)node.Tag;
                        if (!IncludesCollection(node, NType.Category, false))
                            AddCategories(node.Nodes, tnode.filteredTds, true);
                    }

                }
                else
                {
                    foreach (TreeNode dNode in treeDimensions.Nodes)
                    {
                        TreeParts.Tnode tnode = (TreeParts.Tnode)dNode.Tag;
                        for (int i = 0; i < tnode.filteredTds.Count; i++)
                        {
                            //if (filteredCategories[i].TableName.ToLower().Contains(txtFilter.Text.ToLower()))
                            {
                                TableData fTd = tnode.filteredTds[i];
                                string ico = fTd.ValueType().ToString() +".png";
                                Tnode tChild = new Tnode(fTd.TableName, fTd.TableName, NType.Table, ico, dNode);
                                tChild.Td = fTd;
                            }
                        }
                    }
                }
                Cursor.Current = Cursors.Default;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner, line " + line + ": " + ex.Message);
            }

        }

        private void LoadValueTypes()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                Application.DoEvents();
                if (tabValueType.Controls.Contains(treeValueType))
                {
                    treeValueType.SelectedNodes.Clear();
                    treeValueType.Nodes.Clear();
                }
                else
                {
                    treeValueType = new TreeViewMS();
                    treeValueType.Name = "treeValueType";
                    SetIconSize();
                    treeValueType.ImageList = imageList1;
                    treeValueType.CheckBoxes = false;
                    treeValueType.Dock = DockStyle.Fill;
                    treeValueType.HideSelection = false;
                    tabValueType.Controls.Add(treeValueType);
                    treeValueType.AfterSelect += Tree_AfterSelect;
                    treeValueType.AfterCheck += Tree_AfterCheck;
                    treeValueType.NodeMouseClick += Tree_NodeMouseClick;
                    treeValueType.AfterExpand += Tree_AfterExpand;
                    treeValueType.NodeMouseHover += Tree_NodeMouseHover;
                }

                AddValueTypes(treeValueType.Nodes, filteredTableDatas.ToList(),false);

                if (AppSettings.TableExplorerUseCategorySubfolder)
                {
                    Debug.WriteLine("Using subcats");
                    foreach (TreeNode node in treeValueType.Nodes)
                    {
                        Tnode tnode = (Tnode)node.Tag;
                        if (!IncludesCollection(node, NType.Category, false))
                            AddCategories(node.Nodes,tnode.filteredTds,true);
                    }
                }
                else
                {
                    foreach (TreeNode dNode in treeValueType.Nodes)
                    {
                        Tnode tnode = (Tnode)dNode.Tag;
                        for (int i = 0; i < tnode.filteredTds.Count; i++)
                        {
                            TableData fTd = tnode.filteredTds[i];
                            string ico = fTd.Dimensions().ToString() + "d.png";
                            Tnode tChild = new Tnode(fTd.TableName, fTd.TableName, NType.Table, ico, dNode);
                            tChild.Td = fTd;
                        }
                    }
                }
                Cursor.Current = Cursors.Default;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void LoadCategories()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                Application.DoEvents();
                if (tabCategory.Controls.Contains(treeCategory))
                {
                    treeCategory.SelectedNodes.Clear();
                    treeCategory.Nodes.Clear();
                }
                else
                {
                    treeCategory = new TreeViewMS();
                    treeCategory.Name = "treeCategory";
                    SetIconSize();
                    treeCategory.ImageList = imageList1;
                    treeCategory.CheckBoxes = false;
                    treeCategory.HideSelection = false;
                    treeCategory.Dock = DockStyle.Fill;
                    tabCategory.Controls.Add(treeCategory);
                    treeCategory.AfterSelect += Tree_AfterSelect;
                    treeCategory.AfterCheck += Tree_AfterCheck;
                    treeCategory.NodeMouseClick += Tree_NodeMouseClick;
                    treeCategory.AfterExpand += Tree_AfterExpand;
                    treeCategory.NodeMouseHover += Tree_NodeMouseHover;
                }
                AddCategories(treeCategory.Nodes, filteredTableDatas.ToList(), false);
                Cursor.Current = Cursors.Default;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner, line " + line + ": " + ex.Message);
            }
        }

        private void LoadSegments()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                Application.DoEvents();
                if (tabSegments.Controls.Contains(treeSegments))
                {
                    treeSegments.SelectedNodes.Clear();
                    treeSegments.Nodes.Clear();
                }
                else
                {
                    treeSegments = new TreeViewMS();
                    treeSegments.Name = "treeSegments";
                    SetIconSize();
                    treeSegments.ImageList = imageList1;
                    treeSegments.CheckBoxes = false;
                    treeSegments.HideSelection = false;
                    treeSegments.Dock = DockStyle.Fill;
                    tabSegments.Controls.Add(treeSegments);
                    treeSegments.AfterSelect += Tree_AfterSelect;
                    treeSegments.AfterCheck += Tree_AfterCheck;
                    treeSegments.NodeMouseClick += Tree_NodeMouseClick;
                    treeSegments.AfterExpand += Tree_AfterExpand;
                    treeSegments.NodeMouseHover += Tree_NodeMouseHover;
                }
                AddSegments(treeSegments.Nodes, PCM, filteredTableDatas.ToList(), false);

                if (AppSettings.TableExplorerUseCategorySubfolder)
                {
                    Debug.WriteLine("Using subcats");
                    foreach (TreeNode node in treeSegments.Nodes)
                    {
                        Tnode tnode = (Tnode)node.Tag;
                        if (!IncludesCollection(node, NType.Category, false))
                            AddCategories(node.Nodes, tnode.filteredTds, true);
                    }
                }
                else
                {
                    foreach (TreeNode dNode in treeSegments.Nodes)
                    {
                        TreeParts.Tnode tnode = (TreeParts.Tnode)dNode.Tag;
                        for (int i = 0; i < tnode.filteredTds.Count; i++)
                        {
                            TableData fTd = tnode.filteredTds[i];
                            string ico = fTd.ValueType().ToString().Replace("number", "") + fTd.Dimensions() + "d.png";
                            Tnode tChild = new Tnode(fTd.TableName, fTd.TableName, NType.Table, ico, dNode);
                            tChild.Td = fTd;
                        }
                    }
                }
                Cursor.Current = Cursors.Default;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void btnExpand_Click(object sender, EventArgs e)
        {
            try
            {
                TreeViewMS tree = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                tree.ExpandAll();
            }
            catch { };
        }

        private void btnCollapse_Click(object sender, EventArgs e)
        {
            try
            {
                TreeViewMS tree = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                tree.CollapseAll();
            }
            catch { };
        }

        private void ClearPanel2(bool force, bool clearDescription)
        {
            try
            {
                if (splitTree == null)
                    return;
                foreach (var x in splitTree.Panel2.Controls.OfType<Form>())
                {
                    if (force)
                        x.Dispose();
                    else
                        x.Close();
                }
                if (clearDescription)
                {
                    txtDescription.Text = "";
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void SelectDispMode()
        {
            try
            {
                AppSettings.TunerTreeMode = radioTreeMode.Checked;
                AppSettings.Save();
                if (radioTreeMode.Checked)
                {
                    SelectTreemode();
                }
                else
                {
                    SelectListMode();
                }
                //FilterTables(true);
                List<TableData> tds = GetSelectedTableTds();
                if (tds.Count > 0)
                {
                    ShowTableDescription(PCM,tds[0],true);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void radioTreeMode_CheckedChanged(object sender, EventArgs e)
        {
            radioListMode.Checked = !radioTreeMode.Checked;
            SelectDispMode();
        }

        private void radioListMode_CheckedChanged(object sender, EventArgs e)
        {
            //radioTreeMode.Checked = !radioListMode.Checked;
            //SelectDispMode();
        }

        private void chkShowCategorySubfolder_CheckedChanged(object sender, EventArgs e)
        {
            AppSettings.TableExplorerUseCategorySubfolder = chkShowCategorySubfolder.Checked;
            AppSettings.Save();
            FilterTree(true);
        }

        private void openInNewWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<TableData> tableTds = GetSelectedTableTds();
            OpenTableEditor(tableTds, true);
        }

        private void chkAutoMulti1d_CheckedChanged(object sender, EventArgs e)
        {
            AppSettings.TunerAutomulti1d = chkAutoMulti1d.Checked;
        }

        private void SelectDiffFile(bool hexMode)
        {
            string newFile = SelectFile();
            if (newFile.Length == 0) return;
            PcmFile cmpWithPcm = new PcmFile(newFile, true, PCM.configFileFullName);
            LoadConfigforPCM(ref cmpWithPcm);
            AddtoCurrentFileMenu(cmpWithPcm, false);
            if (hexMode)
                FindTableDifferencesHEX(cmpWithPcm);
            else
                FindTableDifferences(cmpWithPcm);

        }
        private void selectFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SelectDiffFile(false);
        }

        private void selectFileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SelectDiffFile(true);
        }

        private void compareSelectedTablesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CompareSelectedTables();
        }

        private void expandAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode tn = treeView1.SelectedNode;
            tn.ExpandAll();
        }

        private void collapseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode tn = treeView1.SelectedNode;
            tn.Collapse();
        }

        private void expand2LevelsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode tn = treeView1.SelectedNode;
            foreach (TreeNode childTn in tn.Nodes)
                TreeParts.AddChildNodes(childTn, PCM);
            tn.ExpandAll();

        }

        private void expand3LevelsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode tn = treeView1.SelectedNode;
            foreach (TreeNode childTn in tn.Nodes)
            {
                TreeParts.AddChildNodes(childTn, PCM);
                foreach (TreeNode grandChild in childTn.Nodes)
                    TreeParts.AddChildNodes(grandChild, PCM);
            }
            tn.ExpandAll();

        }

        private void reloadFileFromDiskToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PCM.ReloadBinFile();
            ClearPanel2(true,true);
        }

        private void addTablesToExistingPatchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GenerateTablePatch(false);
        }

        private void applyPatchToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PatchList = patches[Convert.ToInt32(treeView1.SelectedNode.Tag)].patches;
            ApplyXMLPatch(ref PCM);
        }

        private void swapSegmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (PCM == null)
                {
                    Logger("No file loaded");
                    return;
                }
                if (PCM.OS == null || PCM.OS == "")
                {
                    Logger("No OS segment defined");
                    return;
                }
                List<string> currentSegements = new List<string>();
                for (int s = 0; s < PCM.Segments.Count; s++)
                {
                    if (!PCM.Segments[s].Missing)
                    {
                        string seg = PCM.segmentinfos[s].Name.PadRight(15) + PCM.segmentinfos[s].PN + PCM.segmentinfos[s].Ver;
                        currentSegements.Add(seg);
                    }
                }
                frmSwapSegmentList frmSw = new frmSwapSegmentList();
                frmSw.LoadSegmentList(ref PCM);
                if (frmSw.ShowDialog(this) == DialogResult.OK)
                {
                    PCM = frmSw.PCM;
                    PCM.FixCheckSums();
                    LoggerBold(Environment.NewLine + "Swapped segments:");
                    for (int s = 0; s < PCM.Segments.Count; s++)
                    {
                        if (!PCM.Segments[s].Missing)
                        {
                            string newPN = PCM.segmentinfos[s].PN + PCM.segmentinfos[s].Ver;
                            if (!currentSegements[s].EndsWith(newPN))
                                Logger(currentSegements[s] + " => " + PCM.segmentinfos[s].PN + PCM.segmentinfos[s].Ver);
                        }
                    }
                    Logger("Segment(s) swapped and checksums fixed (you can save BIN now)");
                }
                frmSw.Dispose();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }
        
        private void openCompareBINToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenNewBinFile(true);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox1 aboutBox = new AboutBox1();
            aboutBox.Show();
        }

        private void homepageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string url = "https://universalpatcher.net/";
                System.Diagnostics.Process.Start(url);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void sGMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = SelectFile("Select SGM File", "sgm files (*.sgm)|*.sgm|All files (*.*)|*.*");
                if (fileName.Length == 0)
                    return;

                frmImportFile fif = new frmImportFile();
                fif.ImportSGM(fileName);
                if (fif.ShowDialog() == DialogResult.OK && AppSettings.AutomaticOpenImportedFile)
                {
                    List<string> fList = new List<string>();
                    fList.Add(fif.outFileName);
                    OpenNewBinFile(false, fList);
                }
                return;

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void intelHEXToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = SelectFile("Select HEX File", "hex files (*.hex)|*.hex|All files (*.*)|*.*");
                if (fileName.Length == 0)
                    return;

                Logger("Importing file: " + fileName);
                frmImportFile fif = new frmImportFile();
                fif.ImportIntel(fileName);
                if (fif.ShowDialog() == DialogResult.OK && AppSettings.AutomaticOpenImportedFile)
                {
                    List<string> fList = new List<string>();
                    fList.Add(fif.outFileName);
                    OpenNewBinFile(false, fList);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner intelHEXToolStripMenuItem_Click, line " + line + ": " + ex.Message);
            }
        }

        private void motorolaSrecordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = SelectFile("Select S19 File", "S19 files (*.s19)|*.s19|All files (*.*)|*.*");
                if (fileName.Length == 0)
                    return;
                Logger("Importing file: " + fileName);

                frmImportFile fif = new frmImportFile();
                fif.ImportMotorola(fileName);
                if (fif.ShowDialog() == DialogResult.OK && AppSettings.AutomaticOpenImportedFile)
                {
                    List<string> fList = new List<string>();
                    fList.Add(fif.outFileName);
                    OpenNewBinFile(false, fList);
                }

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner motorolaSrecordToolStripMenuItem_Click, line " + line + ": " + ex.Message);
            }
        }

        private void createPatchToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            GenerateTablePatchTableData();
        }

        private void OpenAxisTable(string header)
        {
            TableData hTd = PCM.GetTdbyHeader(header);
            List<TableData> hTds = new List<TableData>();
            hTds.Add(hTd);
            OpenTableEditor(hTds, DisplayMode == DispMode.List);
        }

        private void EditAxisTable(string header)
        {
            try
            {
                TableData newTd = CurrentTd;
                frmTdEditor fte = new frmTdEditor(newTd, PCM.tableDatas);
                fte.LoadTd();
                int c = dataGridView1.CurrentCell.ColumnIndex;
                int r = dataGridView1.CurrentCell.RowIndex;
                if (fte.ShowDialog() == DialogResult.OK)
                {
                    for (int id = 0; id < PCM.tableDatas.Count; id++)
                    {
                        if (PCM.tableDatas[id].guid == CurrentTd.guid)
                        {
                            PCM.tableDatas[id] = newTd;
                            FilterTables(true);
                            dataGridView1.ClearSelection();
                            dataGridView1.CurrentCell = dataGridView1.Rows[r].Cells[c];
                            break;
                        }
                    }
                }
                fte.Dispose();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }

        private void editXaxisTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentTd != null)
            {
                EditAxisTable(CurrentTd.ColumnHeaders);
            }
        }

        private void editYaxisTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentTd != null)
            {
                EditAxisTable(CurrentTd.RowHeaders);
            }
        }

        private void openXaxisTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentTd != null)
            {
                OpenAxisTable(CurrentTd.ColumnHeaders);
            }
        }

        private void openYaxisTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentTd != null)
            {
                OpenAxisTable(CurrentTd.RowHeaders);
            }
        }

        private void editMathtableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentTd != null)
                {

                    TableData newTd = PCM.GetConversiotableByMath(CurrentTd.Math);
                    frmTdEditor fte = new frmTdEditor(newTd, PCM.tableDatas);
                    fte.LoadTd();
                    //int c = dataGridView1.CurrentCell.ColumnIndex;
                    //int r = dataGridView1.CurrentCell.RowIndex;
                    if (fte.ShowDialog() == DialogResult.OK)
                    {
                        dataGridView1.Invalidate();
                        /*
                        for (int id = 0; id < PCM.tableDatas.Count; id++)
                        {
                            if (PCM.tableDatas[id].guid == lastSelectTd.guid)
                            {
                                PCM.tableDatas[id] = fte.td;
                                FilterTables(true);
                                dataGridView1.ClearSelection();
                                dataGridView1.CurrentCell = dataGridView1.Rows[r].Cells[c];
                                break;
                            }
                        }
                        */
                    }
                    fte.Dispose();
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void openMathtableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TableData hTd = PCM.GetConversiotableByMath(CurrentTd.Math);
            List<TableData> hTds = new List<TableData>();
            hTds.Add(hTd);
            OpenTableEditor(hTds, true);

        }

        private void btnFlash_Click(object sender, EventArgs e)
        {
            StartFlashApp(PCM, true);
        }

        private void ShowHistogram()
        {
            List<TableData> tds = GetSelectedTableTds();
            if (tds == null || tds.Count == 0)
            {
                Logger("Select table as template for histogram");
                return;
            }
            frmHistogram fh = new frmHistogram(false);
            fh.Show();
            fh.SetupTable(PCM, tds[0]);
        }
        private void histogramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowHistogram();
        }

        private void showHistogramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowHistogram();
        }

        private void loggerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StartLogger(PCM);
        }

        private void readWritePCMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StartFlashApp(null, false);
        }

        private void patcherToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmpatcher = new FrmPatcher();
            frmpatcher.Show();
            if (PCM != null && PCM.FileName != null)
                frmpatcher.OpenBaseFile(PCM.FileName);
        }

        private void touristToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AppSettings.WorkingMode = 0;
            AppSettings.Save();
            SetWorkingMode();
        }

        private void basicToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AppSettings.WorkingMode = 1;
            AppSettings.Save();
            SetWorkingMode();
        }

        private void advancedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AppSettings.WorkingMode = 2;
            AppSettings.Save();
            SetWorkingMode();
        }

        private void createProgramShortcutsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCreateShortcuts fcs = new frmCreateShortcuts();
            fcs.Show();
        }

        private void creditsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCredits fc = new frmCredits();
            fc.Show();
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            try
            {

                foreach (DataGridViewCell cell in dataGridView1.SelectedCells)
                {
                    if (txtMath.Text == "-0")
                    {
                        cell.Value = "-0";
                    }
                    else
                    {
                        string mathStr = txtMath.Text.ToLower().Replace("x", cell.Value.ToString());
                        double newvalue = parser.Parse(mathStr);
                        cell.Value = newvalue;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void TestExtraOffset(string Range, bool FilterOutOfRange, bool ColorCoding, bool OffsetBytes)
        {
            try
            {
                string[] parts = Range.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2)
                {
                    LoggerBold("Supply range in format: Start - End");
                    return;
                }
                int Start;
                int End;
                if (!int.TryParse(parts[0], out Start))
                {
                    LoggerBold("Can't convert from integer: " + parts[0]);
                    return;
                }
                if (!int.TryParse(parts[1], out End))
                {
                    LoggerBold("Can't convert to integer: " + parts[1]);
                    return;
                }
                TableData tdTmp = ((TableData)dataGridView1.CurrentRow.DataBoundItem).ShallowCopy(false);
                extraoffsets.RemoveAll(X => X.TableGuid == tdTmp.guid);
                List<byte> targetBytes = new List<byte>();
                PcmFile peekPCM = null;
                decimal BestMatch = 0;
                for (int l=0;l<LoadedPcms.Count;l++)
                {
                    peekPCM = LoadedPcms[l];
                    if (peekPCM.FileName != PCM.FileName)
                    {
                        if (tdTmp.Offset > 0)
                        {
                            for (int o=0;o<tdTmp.Offset;o++)
                            {
                                targetBytes.Add(peekPCM.buf[tdTmp.addrInt + o]);
                            }
                        }
                        break;
                    }
                    else
                    {
                        peekPCM = null;
                    }
                }

                if (peekPCM == null)
                {
                    ColorCoding = false;
                }
                txtDescription.AppendText(Environment.NewLine);
                int OrigEO = tdTmp.extraoffset;
                for (int eo = Start; eo<=End; eo++)
                {
                    tdTmp.extraoffset = OrigEO + eo;
                    uint addr = tdTmp.StartAddress();
                    Color color = Color.Blue;
                    //double val = GetValue(PCM.buf, addr, tdTmp, 0, PCM);
                    bool offRange = false;
                    if (targetBytes.Count > 0 && OffsetBytes)
                    {
                        for (int o=0; o< tdTmp.Offset;o++)
                        {
                            if (PCM.buf[tdTmp.addrInt + tdTmp.extraoffset + o] != targetBytes[o])
                            {
                                offRange = true;    //Display only matches
                                break;
                            }
                        }
                    }
                    /*
                    if (!offRange)
                    {
                        if (ColorCoding || FilterOutOfRange)
                        {
                            uint addrA = tdTmp.StartAddress();
                            uint addrB = (uint)(tdTmp.addrInt + tdTmp.Offset);
                            double maxVariation = 0;
                            for (int i = 0; i < tdTmp.Elements(); i++)
                            {
                                double valA = GetValue(PCM.buf, addrA, tdTmp, 0, PCM);
                                double valB = GetValue(peekPCM.buf, addrB, tdTmp, 0, PCM);
                                if (FilterOutOfRange && (valB > tdTmp.Max || valB < tdTmp.Min))
                                {
                                    Debug.WriteLine("Value out of range: " + valB.ToString());
                                    offRange = true;
                                    break;
                                }
                                double variation = Math.Abs((valA - valB) / valB);
                                if (variation > maxVariation)
                                {
                                    maxVariation = variation;
                                }
                                addrA += (uint)tdTmp.ElementSize();
                                addrB += (uint)tdTmp.ElementSize();
                            }
                            if (maxVariation == 0)
                            {
                                color = Color.Red;
                            }
                            else if (maxVariation <= 0.1)
                            {
                                color = Color.Green;
                            }
                            else
                            {
                                color = Color.Blue;
                            }
                        }
                    }
                    */
                    if (!offRange)
                    {
                        txtDescription.AppendText("Extra Offset: " + tdTmp.extraoffset.ToString() + " [" + addr.ToString("X") + "]" + Environment.NewLine);
                        //ShowTableDescriptionSimple(tdTmp, PCM, false, color);
                        ShowTableDescription(PCM, tdTmp, false);
                        if (hitPercent > BestMatch)
                        {
                            BestMatch = hitPercent;
                        }
                        ExtraOffset itm = new ExtraOffset(tdTmp.guid, eo, hitPercent);
                        extraoffsets.Add(itm);
                    }
                }
                if (BestMatch == 100)
                {
                    labelMatch.BackColor = Color.Red;
                }
                else if (BestMatch > 90)
                {
                    labelMatch.BackColor = Color.Blue;
                }
                else if (BestMatch > 0)
                {
                    labelMatch.BackColor = Color.Yellow;
                }
                else
                {
                    labelMatch.BackColor = this.BackColor;
                }
                labelMatch.Text = "Match: " + BestMatch.ToString("0.#") + " %";
                labelMatch.Visible = true;
                FillComboExtraOffsets(tdTmp);

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner testExtraOffset, line " + line + ": " + ex.Message);
            }
        }

        private void testExtraOffsetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmExtraOffset feo = new frmExtraOffset();
            feo.Text = "Offset range";
            feo.TextBox1.Text = "-10,10";
            feo.chkFilterOutOfRange.Visible = true;
            if (feo.ShowDialog() == DialogResult.OK)
            {
                TestExtraOffset(feo.TextBox1.Text, feo.chkFilterOutOfRange.Checked, feo.chkColorCoding.Checked, feo.chkOffsetBytes.Checked);
            }
            feo.Dispose();
        }

        private void FindExtraOffset(bool Fwd)
        {
            try
            {
                TableData tdTmp = ((TableData)dataGridView1.CurrentRow.DataBoundItem).ShallowCopy(false);

                double target = double.MaxValue;
                UInt64 Target3D = UInt64.MaxValue;
                PcmFile peekPCM = null;
                TableData compTd = null;
                for (int l=0;l<LoadedPcms.Count;l++)
                {
                    peekPCM = LoadedPcms[l];
                    if (peekPCM.FileName != PCM.FileName)
                    {
                        //compTd = FindTableData(tdTmp, peekPCM.tableDatas);
                        compTd = tdTmp.ShallowCopy(true);
                        if (compTd != null)
                        {
                            target = GetValue(peekPCM.buf, compTd.addrInt, compTd, compTd.Offset, peekPCM);
                            if (compTd.Offset == 4)
                            {
                                //Special case
                                Target3D = ReadUint32(peekPCM.buf, compTd.addrInt, peekPCM.platformConfig.MSB);
                            }
                            break;
                        }
                    }
                    else
                    {
                        peekPCM = null;
                    }
                }
                if (peekPCM == null)
                {
                    LoggerBold("Compare file not loaded");
                    return;
                }

                txtDescription.AppendText(Environment.NewLine);
                int step = 1;
                if (!Fwd)
                {
                    step = -1;
                }
                bool found = false;
                Logger("Searching... ", false);
                if (ExtraOffsetFirstTry)
                {
                    ExtraOffsetFirstTry = false;
                }
                else
                {
                    tdTmp.extraoffset += step;
                }                
                for (int eo = tdTmp.extraoffset; (tdTmp.addrInt + tdTmp.Offset + eo) < PCM.fsize && (tdTmp.addrInt + tdTmp.Offset + eo) > 0; eo += step)
                {
                    int hits = 0;
                    if (tdTmp.EndAddress() > PCM.fsize)
                    {
                        hits = 0;
                        break;
                    }
                    tdTmp.extraoffset = eo;
                    for (int r=0; r<tdTmp.Elements(); r++)
                    {
                        uint cmpAddr = (uint)(compTd.addrInt + compTd.Offset + compTd.CellOffset(r));
                        uint addr = (uint)(tdTmp.addrInt + tdTmp.Offset + eo + tdTmp.CellOffset(r));
                        if ((addr + tdTmp.ElementSize()) > PCM.fsize || addr <= 0)
                        {
                            hits=0;
                            break;
                        }
                        if (GetRawValue(peekPCM.buf, cmpAddr, compTd, 0, peekPCM.platformConfig.MSB) == GetRawValue(PCM.buf, addr, tdTmp, 0, PCM.platformConfig.MSB))
                        {
                            hits++;
                        }
                        else
                        {
                            hits = 0;
                            break;
                        }
                    }
                    if (hits == tdTmp.Elements())
                    {
                        txtDescription.AppendText("Extra Offset: " + eo.ToString() + " [" + tdTmp.StartAddress().ToString("X") + "]" + Environment.NewLine);
                        ShowTableDescriptionSimple(tdTmp, PCM, false, Color.Red);
                        dataGridView1.CurrentRow.Cells["ExtraOffset"].Value = eo;
                        numExtraOffset.Value = eo;
                        dataGridView1.EndEdit();
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    Logger(" Match not found");
                }
                else
                {
                    Logger(" [OK]");
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner testExtraOffset, line " + line + ": " + ex.Message);
            }
        }

        private void btnExtraOffsetNext_Click(object sender, EventArgs e)
        {
            FindExtraOffset(true);
        }

        private void numExtraOffset_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                TableData tdTmp = (TableData)dataGridView1.CurrentRow.DataBoundItem;
                tdTmp.extraoffset = (int)numExtraOffset.Value;
                dataGridView1.CurrentRow.Cells["ExtraOffset"].Value = tdTmp.extraoffset;
                //dataGridView1.EndEdit();
                if (clearPreviewToolStripMenuItem.Checked)
                {
                    TableData selTd = (TableData)dataGridView1.CurrentRow.DataBoundItem;
                    ShowTableDescription(PCM, selTd);
                }
                else
                {
                    txtDescription.Clear();
                    ShowTableDescriptionSimple(tdTmp, PCM, false, Color.Black);
                    if (appendFocusToolStripMenuItem.Checked)
                    {
                        txtDescription.SelectionStart = txtDescription.Text.Length;
                        txtDescription.ScrollToCaret();
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner numExtraOffset_ValueChanged, line " + line + ": " + ex.Message);
            }
        }

        private void btnExtraOffsetPrev_Click(object sender, EventArgs e)
        {
            FindExtraOffset(false);
        }

        private void appendToPreviewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            appendToPreviewToolStripMenuItem.Checked = true;
            clearPreviewToolStripMenuItem.Checked = false;
            appendFocusToolStripMenuItem.Checked = false;
        }

        private void clearPreviewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            appendToPreviewToolStripMenuItem.Checked = false;
            clearPreviewToolStripMenuItem.Checked = true;
            appendFocusToolStripMenuItem.Checked = false;

        }

        private void appendFocusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            appendToPreviewToolStripMenuItem.Checked = false;
            clearPreviewToolStripMenuItem.Checked = false;
            appendFocusToolStripMenuItem.Checked = true;
        }

        private void addressRelativeDiffToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                TableData selTd = (TableData)dataGridView1.CurrentRow.DataBoundItem;
                foreach (PcmFile peekPCM in LoadedPcms)
                {
                    if (peekPCM.FileName != PCM.FileName)
                    {
                        int seg = peekPCM.GetSegmentNumber(selTd.StartAddress());
                        int diff = (int)PCM.segmentAddressDatas[seg].SegmentBlocks[0].Start - (int)peekPCM.segmentAddressDatas[seg].SegmentBlocks[0].Start;
                        Logger("Segment address difference: " + diff.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner addressRelativeDiffToolStripMenuItem1_Click, line " + line + ": " + ex.Message);
            }
        }

        private void btnExtraOffsetTest_Click(object sender, EventArgs e)
        {
            TestOffset(0);
        }

        private void ApplyExtraOffset()
        {
            try
            {
                TableData tdTmp = (TableData)dataGridView1.CurrentRow.DataBoundItem;
                tdTmp.extraoffset = (int)numExtraOffsetTest.Value;
                dataGridView1.CurrentRow.Cells["ExtraOffset"].Value = tdTmp.extraoffset;
                ShowTableDescription(PCM, tdTmp);
                numExtraOffset.Value = tdTmp.extraoffset;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner btnExtraOffsetTestApply_Click, line " + line + ": " + ex.Message);
            }

        }
        private void btnExtraOffsetTestApply_Click(object sender, EventArgs e)
        {
            ApplyExtraOffset();
        }

        private void addNewTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                int c = 0;
                int r = 0;
                TableData newTd = new TableData();
                frmTdEditor fte = new frmTdEditor(newTd, PCM.tableDatas);
                fte.LoadTd();
                if (dataGridView1.Rows.Count > 0)
                {
                    c = dataGridView1.CurrentCell.ColumnIndex;
                    r = dataGridView1.CurrentCell.RowIndex;
                }
                if (fte.ShowDialog() == DialogResult.OK)
                {
                    PCM.tableDatas.Add(newTd);
                    FilterTables(true);
                    dataGridView1.ClearSelection();
                    dataGridView1.CurrentCell = dataGridView1.Rows[r].Cells[c];
                }
                fte.Dispose();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void showOffsetVisualizerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                TableData compTd = null;
                PcmFile peekPCM = null;
                List<TableData> tds = GetSelectedTableTds();
                if (tds.Count == 0)
                {
                    Logger("No table selected");
                    return;
                }
                TableData selTd = tds[0];
                for (int l=0;l<LoadedPcms.Count;l++)
                {
                    peekPCM = LoadedPcms[l];
                    if (peekPCM.FileName != PCM.FileName)
                    {
                        compTd = FindTableData(selTd, peekPCM.tableDatas);
                        if (compTd != null)
                        {
                            break;
                        }
                    }
                }

                if (ftvd == null || !ftvd.Visible)
                {
                    StartVisualizer(PCM, selTd, peekPCM, compTd, 0);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }
        private void StartVisualizer(PcmFile PCM1, TableData td1, PcmFile PCM2, TableData td2, uint SelectedByte)
        {
            ftvd = new frmTableVisDouble2(PCM1, PCM2,td1,td2);
            ftvd.tuner = this;
            ftvd.ShowTables(SelectedByte);
            ftvd.Show();
        }
        private void mirrorSegmentsFromCompareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            mirrorSegmentsFromCompareToolStripMenuItem.Checked = !mirrorSegmentsFromCompareToolStripMenuItem.Checked;
            if (!mirrorSegmentsFromCompareToolStripMenuItem.Checked)
            {
                TreeParts.SegmentPCM = null;
            }
            RefreshTablelist(true);
        }

        /// <summary>
        /// Table list font (AppSettings.TableExplorerFont) for list mode: dataGridView1 cells and column headers.
        /// Tree mode trees get the same font in SetIconSize().
        /// </summary>
        private void ApplyTableListFont(Font font)
        {
            if (font == null || dataGridView1 == null)
                return;
            dataGridView1.DefaultCellStyle.Font = font;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = font;
            int rowHeight = Math.Max(font.Height + 6, 18);
            dataGridView1.RowTemplate.Height = rowHeight;
            dataGridView1.SuspendLayout();
            foreach (DataGridViewRow row in dataGridView1.Rows)
                row.Height = rowHeight;
            dataGridView1.ResumeLayout();
            dataGridView1.AutoResizeColumnHeadersHeight();
        }

        /// <summary>Preview a font in the table list (trees and list mode) without saving it.</summary>
        private void PreviewTableListFont(Font font)
        {
            treeView1.Font = font;
            foreach (TreeView tv in new TreeView[] { treeDimensions, treeCategory, treeSegments, treeValueType, treeMulti })
            {
                if (tv != null)
                    tv.Font = font;
            }
            ApplyTableListFont(font);
        }

        private void SelectExplorerFont()
        {
            using (FontDialog fontDlg = new FontDialog())
            {
                fontDlg.ShowColor = false;      //Color is not stored in SerializableFont
                fontDlg.ShowApply = true;
                fontDlg.ShowEffects = true;
                fontDlg.ShowHelp = false;
                fontDlg.Font = AppSettings.TableExplorerFont.ToFont();
                fontDlg.Apply += (s, ev) => PreviewTableListFont(fontDlg.Font);
                if (fontDlg.ShowDialog() != DialogResult.Cancel)
                {
                    AppSettings.TableExplorerFont = SerializableFont.FromFont(fontDlg.Font);
                    AppSettings.Save();
                }
                SetIconSize();      //Saved font, or back to the old one after a cancelled preview
            }
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SelectExplorerFont();
        }


        private void btnExplorerFont_Click(object sender, EventArgs e)
        {
            SelectExplorerFont();
        }

        private void treeviewSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            radioTreeMode.Checked = true;
            tabControl1.SelectedTab = tabSettings;
        }

        private void Fmi_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem fmi = (ToolStripMenuItem)sender;
            PcmFile cmpPcm = (PcmFile)fmi.Tag;
            if (cmpPcm == null)
            {
                return;
            }
            AddSegments(treeView1.Nodes, cmpPcm, cmpPcm.tableDatas, true, true);

        }

        private void renameDuplicateTablenamesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<Rename> renames = new List<Rename>();
            for (int t1 = 0; t1 < PCM.tableDatas.Count; t1++)
            {
                TableData td1 = PCM.tableDatas[t1];
                string tableName = td1.TableName;
                int counter = 1;
                for (int t2 = t1 + 1; t2<PCM.tableDatas.Count; t2++)
                {
                    TableData td2 = PCM.tableDatas[t2];
                    if (td2.TableName == tableName)
                    {
                        string newName = tableName + "-" + counter.ToString("00");
                        if (td1.TableName == tableName)
                        {
                            Logger("Renaming: " + tableName + " (guid: " + td1.guid.ToString() + ") => " + newName);
                            //td1.TableName = newName;
                            renames.Add(new Rename(t1, newName));
                            counter++;
                        }
                        newName = tableName + "-" + counter.ToString("00");
                        //td2.TableName = newName;
                        renames.Add(new Rename(t2, newName));
                        Logger("Renaming: " + tableName + " (guid: " + td2.guid.ToString() + ") => " + newName);
                        counter++;
                    }
                }
            }
            if (renames.Count == 0)
            {
                Logger("No duplicates found");
            }
            else
            {
                if (MessageBox.Show("Apply new names?", "Rename tables?",MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    foreach(Rename rename in renames)
                    {
                        PCM.tableDatas[rename.Indx].TableName = rename.Newname;
                    }
                    Logger("Done");
                }
            }
        }

        private void ShowNaviTip()
        {
            if (PCM.Navigator.Count == 0)
                return;

            string message = "Navigator: " + (PCM.NaviCurrent + 1).ToString() + "/" + PCM.Navigator.Count.ToString();
            NaviTip.Show(message, this, System.Windows.Forms.Cursor.Position.X - this.Location.X, System.Windows.Forms.Cursor.Position.Y - this.Location.Y - 30, 2000);
        }

        private void Navigate(int step)
        {
            try
            {
                if (PCM.Navigator.Count > 0)
                {
                    Navigating = true;
                    Navi naviOld = PCM.Navigator[PCM.NaviCurrent];
                    PCM.NaviCurrent += step;

                    ShowNaviTip();

                    TreeViewMS tv;
                    Navi navi = PCM.Navigator[PCM.NaviCurrent];
                    if (navi.Tab == null)
                    {
                        radioListMode.Checked = true;
                        tv = treeView1;
                    }
                    else
                    {
                        radioTreeMode.Checked = true;
                        tabControl1.SelectedTab = navi.Tab;
                        tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                    }
                    txtFilter.TextChanged -= txFilter_TextChanged;
                    txtFilter.Text = "";
                    comboFilterBy.Text = navi.FilterBy;
                    txtFilter.Text = navi.Filter;
                    FilterTables(false);
                    RestoreNodePath(tv, navi.Path, PCM);
                    if (DisplayMode == DispMode.List)
                    {
                        for (int r = 0; r < dataGridView1.Rows.Count; r++)
                        {
                            TableData cTd = (TableData)dataGridView1.Rows[r].DataBoundItem;
                            if (cTd.guid == navi.Td.guid)
                            {
                                dataGridView1.CurrentCell = dataGridView1.Rows[r].Cells["TableName"];
                                break;
                            }
                        }
                    }
                    Application.DoEvents();
                    txtFilter.TextChanged += txFilter_TextChanged;
                }
                Navigating = false;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
                Navigating = false;
            }
        }

        private void revToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PCM.NaviCurrent > 0)
            {
                Navigate(-1);
            }
        }

        private void fwdToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PCM.NaviCurrent < (PCM.Navigator.Count -1))
            {
                Navigate(1);
            }

        }

        private void OpenInListMode()
        {
            try
            {
                TreeViewMS tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                List<string> path = TreeParts.GetCurrentNodePath(tv);
                TableData rTd = GetSelectedTableTds().First();
                switch (tabControl1.SelectedTab.Name)
                {
                    case "Patches":
                        path.Add("Patches");
                        break;
                    case "tabSegments":
                        path.Add("Segments");
                        break;
                    case "tabDimensions":
                        path.Add("Dimensions");
                        break;
                    case "tabValueType":
                        path.Add("ValueTypes");
                        break;
                    case "tabCategory":
                        path.Add("Categories");
                        break;
                }
                radioListMode.Checked = true;
                Navigating = true;
                RestoreNodePath(treeView1, path, PCM);
                Navigating = false;
                for (int r = 0; r < dataGridView1.Rows.Count; r++)
                {
                    TableData cTd = (TableData)dataGridView1.Rows[r].DataBoundItem;
                    if (cTd.guid == rTd.guid)
                    {
                        dataGridView1.CurrentCell = dataGridView1.Rows[r].Cells["TableName"];
                        break;
                    }
                }
                Navigating = false;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
                Navigating = false;
            }

        }

        private void openInListModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenInListMode();
        }

        private void FindAxisTable(string header)
        {
            try
            {
                Debug.WriteLine("Axis table, Navigator: " + PCM.NaviCurrent.ToString() + "/" + (PCM.Navigator.Count - 1).ToString());
                TableData hTd = PCM.GetTdbyHeader(header);
                TreeViewMS tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                List<string> path = GetCurrentNodePath(tv);
                path[0] = hTd.TableName;    //Replace last node with axis-table
                txtFilter.TextChanged -= txFilter_TextChanged;
                txtFilter.Text = hTd.TableName + " | " + CurrentTd.TableName;
                comboFilterBy.Text = "TableName";
                FilterTables(false);
                txtFilter.TextChanged += txFilter_TextChanged;
                Debug.WriteLine("Restoring node");
                StringBuilder dbgStr = new StringBuilder("Restoring " + tv.Name + ": ");
                for (int i = 0; i < path.Count; i++)
                {
                    dbgStr.Append(path[i] + ", ");
                }
                Debug.WriteLine(dbgStr.ToString());
                if (!tv.Nodes.ContainsKey(path.Last()))
                    return;
                TreeNode node = tv.Nodes[path.Last()];
                for (int i = path.Count - 2; i >= 0; i--)
                {
                    Tnode tnode1 = (Tnode)node.Tag;
                    if (tv.Name == "treeView1")
                    {
                        if (node.Name != "All" && node.Parent != null)
                            TreeParts.AddChildNodes(node, PCM);
                    }
                    else
                    {
                        if (AppSettings.TableExplorerUseCategorySubfolder &&
                            (node.Parent == null || tnode1.ParentTnode == null || tnode1.ParentTnode.Isroot))
                        {
                            if (!IncludesCollection(node, NType.Category, false))
                                AddCategories(node.Nodes, tnode1.filteredTds, false);
                        }
                        AddTablesToTree(node);
                    }
                    if (!node.Nodes.ContainsKey(path[i]))
                    {
                        Debug.WriteLine("Node " + node.Name + " not contains key: " + path[i]);
                        foreach(TreeNode child in node.Parent.Nodes)
                        {
                            Tnode tnode2 = (Tnode)child.Tag;
                            if (AppSettings.TableExplorerUseCategorySubfolder &&
                                (child.Parent == null || tnode2.ParentTnode == null || tnode2.ParentTnode.Isroot))
                            {
                                if (!IncludesCollection(child, NType.Category, false))
                                    AddCategories(child.Nodes, tnode2.filteredTds, false);
                            }
                            AddTablesToTree(child);
                            if (child.Nodes.ContainsKey(path[i]))
                            {
                                node = child;
                                Debug.WriteLine("Node " + child.Name + " contains key: " + path[i]);
                                break;
                            }
                        }
                    }
                    node = node.Nodes[path[i]];
                }
                tv.SelectedNode = node;
                Debug.WriteLine("Findaxistable Selected node: " + node.Name);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        void GotoAxisTable(string header)
        {
            try
            {
                if (CurrentTd != null)
                {

                    Navigating = true;
                    FindAxisTable(CurrentTd.ColumnHeaders);
                    Debug.WriteLine("Axis table, Navigator: " + (PCM.NaviCurrent + 1).ToString() + "/" + PCM.Navigator.Count.ToString());
                    Application.DoEvents();
                    TreeViewMS tv = (TreeViewMS)tabControl1.SelectedTab.Controls[0];
                    SaveCurrentPath(tv);
                    Navigating = false;
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
                Navigating = false;
            }
        }

        private void xAxisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentTd != null)
            {
                GotoAxisTable(CurrentTd.ColumnHeaders);
            }
        }

        private void yAxisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentTd != null)
            {
                GotoAxisTable(CurrentTd.RowHeaders);
            }
        }

        private void mathToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentTd != null)
            {

                GotoAxisTable(CurrentTd.Math);
            }
        }

        private void ShowNaviSelection()
        {
            ContextMenuStrip cms = new ContextMenuStrip();
            for (int i=0; i< PCM.Navigator.Count; i++)
            {
                ToolStripMenuItem mi = new ToolStripMenuItem(PCM.Navigator[i].PathStr());
                if (i == PCM.NaviCurrent)
                    mi.Checked = true;
                mi.Click += Mi_Click;
                mi.Tag = i;
                cms.Items.Add(mi);
            }
            cms.Show(Cursor.Position);
          
        }

        private void Mi_Click(object sender, EventArgs e)
        {
            int step = (int)((ToolStripMenuItem)sender).Tag - PCM.NaviCurrent;
            Navigate(step);
        }

        private void NaviMenuItem_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ShowNaviSelection();
                //if (PCM.NaviCurrent < PCM.NaviGator.Count - 1)
                //{
                //    ShowNaviInfo("Next: ", PCM.NaviCurrent + 1);
                //}
            }
        }

        private void RevToolStripMenuItem_MouseHover(object sender, EventArgs e)
        {
            ShowNaviTip();
        }

        private void DataGridView1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
            {
                SaveCurrentPath(treeView1);
            }
        }

        private void groupNavigator_Enter(object sender, EventArgs e)
        {

        }

        private void copyRowToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                for (int c = 0; c < dataGridView1.SelectedCells.Count; c++)
                    dataGridView1.Rows[dataGridView1.SelectedCells[c].RowIndex].Selected = true;
            }
            ClipBrd = new List<object>();
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                object obj = row.DataBoundItem;
                ClipBrd.Add(obj);
            }
        }

        private void pasteRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {

                int row = dataGridView1.SelectedCells[0].RowIndex;
                for (int i = 0; i < ClipBrd.Count; i++)
                {
                    TableData newTd = ((TableData)ClipBrd[i]).ShallowCopy(true);
                    PCM.tableDatas.Add(newTd);
                }
                RefreshTablelist(true);
                dataGridView1.CurrentCell = dataGridView1.Rows[row].Cells[0];
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

        }

        private void tabCategory_Click(object sender, EventArgs e)
        {

        }

        private void updateAddressesByOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PCM == null || string.IsNullOrEmpty(PCM.OS))
                return;
            PCM.UpdateAddressesByOS();
            RefreshTablelist(false);
        }

        private void editOSAddressPairsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentTd != null)
                {

                    frmEditPairs fep = new frmEditPairs();
                    fep.pairStr = CurrentTd.OS_Address;
                    fep.OS = PCM.OS;
                    if (fep.ShowDialog() == DialogResult.OK)
                    {
                        CurrentTd.OS_Address = fep.pairStr;
                        this.Refresh();
                    }
                    fep.Dispose();
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        public string CreateMapSession()
        {
            try
            {
                frmMapSession fms = new frmMapSession();
                if (fms.ShowDialog() != DialogResult.OK)
                {
                    return "";
                }
                SessionName = fms.txtSessionName.Text;
                mapSession = true;
                string sesPath = Path.Combine(Application.StartupPath, "TunerSessions", SessionName);
                Directory.CreateDirectory(sesPath);

                string newMapBin = Path.Combine(sesPath, Path.GetFileName(fms.txtMapPin.Text));
                Logger("Copying " + fms.txtMapPin.Text + " => " + newMapBin);
                File.Copy(fms.txtMapPin.Text, newMapBin, true);
                PcmFile mapPCM = new PcmFile(newMapBin, true, "");
                string mapOS = mapPCM.OS;
                if (string.IsNullOrEmpty(mapOS))
                {
                    mapOS = Path.GetFileNameWithoutExtension(fms.txtMapPin.Text);
                }
                string newMapDefFile = Path.Combine(sesPath, mapOS + "-map" + TunerPaths.Ext);
                string newRefDefFile;

                AddtoCurrentFileMenu(mapPCM, false);

                string newRefBin = Path.Combine(sesPath, Path.GetFileName(fms.txtRefBin.Text));
                Logger("Copying " + fms.txtRefBin.Text + " => " + newRefBin);
                File.Copy(fms.txtRefBin.Text, newRefBin, true);
                PcmFile refPCM = new PcmFile(newRefBin, true, "");
                AddtoCurrentFileMenu(refPCM, true);
                if (fms.chkUseAutoloadTables.Checked)
                {
                    LoadConfigforPCM(ref refPCM);
                    newRefDefFile = Path.Combine(sesPath, Path.GetFileNameWithoutExtension(refPCM.FileName) + TunerPaths.Ext);
                    refPCM.SaveTableList(newRefDefFile);
                }
                else
                {
                    newRefDefFile = Path.Combine(sesPath, Path.GetFileName(fms.txtRefTableList.Text));
                    Logger("Copying " + fms.txtRefTableList.Text + " => " + newRefDefFile);
                    File.Copy(fms.txtRefTableList.Text, newRefDefFile, true);
                    refPCM.LoadTableList(newRefDefFile);
                }
                Logger("Copying " + newRefDefFile + " => " + newMapDefFile);
                File.Copy(newRefDefFile, newMapDefFile, true);
                mapPCM.ClearTableList();
                mapPCM.LoadTableList(newMapDefFile);
                mapPCM.RenameTableDatas(newMapDefFile);

                PCM = refPCM;
                SelectPCM();
                SaveSession(SessionName,true);
                return SessionName;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
                return "";
            }

        }

        public string SaveSession(string SessionName, bool Verbose)
        {
            try
            {
                if (string.IsNullOrEmpty(SessionName))
                {
                    FrmAsk fa = new FrmAsk();
                    fa.Text = "Session name?";
                    fa.labelAsk.Text = "Session name:";
                    if (string.IsNullOrEmpty(this.sessionname))
                    {
                        fa.TextBox1.Text = DateTime.Now.ToString("yyyy-MM-dd-HH-mm");
                        if (PCM != null)
                        {
                            fa.TextBox1.Text += "-"+PCM.configFile + "-" + PCM.OS;
                        }
                    }
                    else
                    {
                        fa.TextBox1.Text = sessionname;
                    }
                    if (fa.ShowDialog() == DialogResult.OK)
                    {
                        SessionName = fa.TextBox1.Text;
                    }
                    else
                    {
                        return "";
                    }
                }
                if (string.IsNullOrEmpty(SessionName))
                {
                    return "";
                }
                this.SessionName = SessionName;
                string sesPath = Path.Combine(Application.StartupPath, "TunerSessions", SessionName);
                if (!Directory.Exists(sesPath))
                    Directory.CreateDirectory(sesPath);
                string fName = Path.Combine(sesPath, "Session.xml");
                SessionSettings sessionsettings = new SessionSettings();
                sessionsettings.Extraoffsets = extraoffsets;
                sessionsettings.columns = GetColumnOrder();
                sessionsettings.HexWindowWidth = AppSettings.TunerHexWindowWidth;
                sessionsettings.ShowHexWindow = AppSettings.TunerHexWindowShow;
                sessionsettings.SessionName = SessionName;
                sessionsettings.MapSession = mapSession;
                if (mapSession)
                    sessionsettings.CurrentBin = Path.GetFileName(PCM.FileName);
                else
                    sessionsettings.CurrentBin = PCM.FileName;
                sessionsettings.SortBy = sortBy;
                sessionsettings.SortIndex = sortIndex;
                sessionsettings.StrSortOrder = strSortOrder;
                int fNr = 0;
                foreach (PcmFile sPCM in LoadedPcms)
                {
                    fNr++;
                    SessionPcm sessPcm = new SessionPcm();
                    if (mapSession)
                    {
                        string newBinFile = Path.Combine(sesPath, Path.GetFileName(sPCM.FileName));
                        if (sPCM.TunFile != null || sPCM.Foreign != null)   //buf is a plain image: do not save it with .tun or plugin format extension
                        {
                            string imgName = sPCM.TunFile != null || sPCM.ImageCount > 1 ? sPCM.ImageName(sPCM.TunImageIndex) : "";
                            newBinFile = Path.Combine(sesPath, Path.GetFileNameWithoutExtension(sPCM.FileName) + (imgName.Length > 0 ? "-" + imgName : "") + ".bin");
                        }
                        if (Verbose)
                            Logger("Saving " + newBinFile);
                        File.WriteAllBytes(newBinFile, sPCM.buf);
                        sessPcm.BinFile = newBinFile;
                    }
                    else
                    {
                        sessPcm.BinFile = sPCM.FileName;
                        sessPcm.TunImage = sPCM.TunImageIndex;
                    }
                    sessPcm.NaviCurrent = sPCM.NaviCurrent;
                    sessPcm.CurrentTdList = sPCM.currentTableDatasList;
                    foreach (Navi navi in sPCM.Navigator)
                    {
                        NaviSetting ns = new NaviSetting();
                        if (navi.Td != null)
                        {
                            ns.TableSelection = navi.Td.guid;
                        }
                        ns.NavPath = navi.Path;
                        ns.Filter = navi.Filter;
                        ns.FilterBy = navi.FilterBy;
                        ns.Tab = navi.TabName;
                        sessPcm.NaviSettings.Add(ns);
                    }
                    sessionsettings.Pcms.Add(sessPcm);
                    for (int d=0;d<sPCM.altTableDatas.Count;d++)
                    {
                        if (sPCM.altTableDatas[d].tableDatas.Count > 0)
                        {
                            //string dFile = Path.Combine(sesPath, "tablelist-" + fNr.ToString() + "-" + d.ToString() + ".xml");
                            //if (mapSession && sPCM.altTableDatas[d].Name.StartsWith(sPCM.OS + "-map"))
                              //  dFile = Path.Combine(sesPath, sPCM.OS + "-map.xml");
                            string dFile = Path.Combine(sesPath, ReplaceFileNameInvalidChars(Path.GetFileNameWithoutExtension(sPCM.altTableDatas[d].Name)) + TunerPaths.Ext);
                            if (Verbose)
                                Logger("Saving file " + dFile);
                            using (FileStream stream = new FileStream(dFile, FileMode.Create))
                            {
                                System.Xml.Serialization.XmlSerializer writer = new System.Xml.Serialization.XmlSerializer(typeof(List<TableData>));
                                writer.Serialize(stream, sPCM.altTableDatas[d].tableDatas);
                                stream.Close();
                            }
                            sessPcm.TdListNames.Add(Path.GetFileName(sPCM.altTableDatas[d].Name));
                            sessPcm.TdListFiles.Add(Path.GetFileName(dFile));
                        }
                    }
                }
                if (Verbose)
                    Logger("Saving to file " + fName);
                using (FileStream stream = new FileStream(fName, FileMode.Create))
                {
                    System.Xml.Serialization.XmlSerializer writer = new System.Xml.Serialization.XmlSerializer(typeof(SessionSettings));
                    writer.Serialize(stream, sessionsettings);
                    stream.Close();
                }
                if (Verbose)
                    Logger("Done");
                return SessionName;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
                return "";
            }

        }
        public string LoadSession(string fName)
        {
            try
            {
                string sesPath = Path.Combine(Application.StartupPath, "TunerSessions");
                if (string.IsNullOrEmpty(fName))
                {
                    string defFile = Path.Combine(sesPath, "Session.xml");
                    fName = SelectFile("Select session file", TunerSessionFilter, defFile);
                    if (string.IsNullOrEmpty(fName))
                    {
                        return "";
                    }
                }
                sesPath = Path.GetDirectoryName(fName);
                fName = Path.Combine(sesPath, "Session.xml");
                Logger("Loading session file " + fName); 
                System.Xml.Serialization.XmlSerializer reader = new System.Xml.Serialization.XmlSerializer(typeof(SessionSettings));
                System.IO.StreamReader file = new System.IO.StreamReader(fName);
                SessionSettings sessionsettings = (SessionSettings)reader.Deserialize(file);
                file.Close();
                this.extraoffsets = sessionsettings.Extraoffsets;
                this.SessionName = sessionsettings.SessionName;
                this.mapSession = sessionsettings.MapSession;
                string selectedBin = "";
                foreach (SessionPcm sessPcm in sessionsettings.Pcms)
                {
                    string binfile = sessPcm.BinFile;
                    if (sessionsettings.MapSession)
                    {
                        binfile = Path.Combine(sesPath, sessPcm.BinFile);
                    }
                    PcmFile newPCM = new PcmFile(Path.Combine(sesPath, sessPcm.BinFile), true, "", sessPcm.TunImage);
                    AddtoCurrentFileMenu(newPCM, true);
                    PCM = newPCM;
                    SelectPCM();
                    PCM.ClearTableList();
                    for (int d=0;d<sessPcm.TdListNames.Count;d++)
                    {
                        string dFile = Path.Combine(sesPath, sessPcm.TdListFiles[d]);
                        if (File.Exists(dFile))
                        {
                            if (d > 0)
                            {
                                //First tablelist replace original tablelist, other added
                                AddNewTableList(sessPcm.TdListNames[d]);
                            }
                            PCM.LoadTableList(dFile);
                            comboTableCategory.Text = "_All";
                            RefreshTablelist(false);
                        }
                    }
                    FindTableLinks(PCM);
                    foreach (NaviSetting ns in sessPcm.NaviSettings)
                    {
                        TableData tdN = PCM.tableDatas.Where(X => X.guid.Equals(ns.TableSelection)).FirstOrDefault();
                        TabPage tabN = null;
                        foreach (TabPage tab in tabControl1.TabPages)
                        {
                            if (tab.Name == ns.Tab)
                            {
                                tabN = tab;
                                break;
                            }
                        }
                        //Navi navi = new Navi(tabN, ns.NavPath.Replace("||","->"), ns.Filter, ns.FilterBy, tdN);
                        Navi navi = new Navi(tabN, ns.NavPath, ns.Filter, ns.FilterBy, tdN);
                        PCM.Navigator.Add(navi);
                    }
                    PCM.NaviCurrent = sessPcm.NaviCurrent;
                    PCM.currentTableDatasList = sessPcm.CurrentTdList;
                }
                selectedBin = Path.Combine(sesPath, sessionsettings.CurrentBin);
                if (sessionsettings.columns != null && sessionsettings.columns.Count > 1)
                {
                    columnorder = sessionsettings.columns;
                    ReorderColumns();
                }
                sortBy = sessionsettings.SortBy;
                sortIndex = sessionsettings.SortIndex;
                strSortOrder = sessionsettings.StrSortOrder;                    
                foreach (PcmFile sPCM in LoadedPcms)
                {
                    if (sPCM.FileName == selectedBin)
                    {
                        PCM = sPCM;
                        SelectPCM();
                        break;
                    }

                }
                AppSettings.TunerHexWindowShow = sessionsettings.ShowHexWindow;
                AppSettings.TunerHexWindowWidth = sessionsettings.HexWindowWidth;
                Navigate(0);
                Logger("Done");
                return SessionName;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
                return "";
            }

        }
        private void renameTablelistToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmData frmD = new frmData();
            frmD.Text = "New name for tablelist: " + PCM.CurrentTableListDisplayName;
            frmD.txtData.Text = PCM.altTableDatas[PCM.currentTableDatasList].Name;
            frmD.txtData.SelectAll();
            if (frmD.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(frmD.txtData.Text))
            {
                PCM.RenameTableDatas(frmD.txtData.Text.Trim());
                RebuildTablelistMenu();
                RefreshTablelist(false);
            }
        }

        private void showOnlyMappedTablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showOnlyMappedTablesToolStripMenuItem.Checked = !showOnlyMappedTablesToolStripMenuItem.Checked;
            //FilterTables(false);
            RefreshTablelist(false);
        }

        private void saveMappedTablesAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                List<TableData> savingTds = new List<TableData>();
                foreach (TableData td in PCM.tableDatas)
                {
                    if (td.ExtraOffset != "0")
                    {
                        TableData newTd = td.ShallowCopy(true); //Dont modify original
                        newTd.addrInt = (uint)(td.addrInt + td.extraoffset);
                        newTd.extraoffset = 0;
                        savingTds.Add(newTd);
                    }
                }
                dataGridView1.EndEdit();
                string defName = TunerPaths.Get(PCM.OS + "-mapped" + TunerPaths.Ext, PCM);
                string fName = SelectSaveFile(TablelistFilter, defName);
                if (string.IsNullOrEmpty(fName))
                    return;
                Logger("Saving file " + fName + "...", false);

                using (FileStream stream = new FileStream(fName, FileMode.Create))
                {
                    System.Xml.Serialization.XmlSerializer writer = new System.Xml.Serialization.XmlSerializer(typeof(List<TableData>));
                    writer.Serialize(stream, savingTds);
                    stream.Close();
                }
                Logger(" [OK]");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void copyToTableseekToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                List<TableData> tableTds = GetSelectedTableTds().OrderBy(X=>X.addrInt).ToList();
                foreach (TableData td in tableTds)
                {
                    Logger("Adding to tableseek: " + td.TableName);
                    TableSeek ts = new TableSeek();
                    ts.ImportTableData(td);
                    tableSeeks.Add(ts);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void editTableSeekToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmEditXML frmE = new frmEditXML();
                string fName = PCM.TableSeekFile;
                List<string> cands = PCM.FindTableSeekCandidates();
                if (cands.Count > 1)
                {
                    //Several TableSeek files for this platform: edit the selected file (not the combined list in use)
                    string sel = FileSelectDialog.ShowSingle("Edit TableSeek", "Several TableSeek files found for this platform. Select the file to edit:",
                        cands, PCM.TableSeekFiles.Count > 0 ? PCM.TableSeekFiles[0] : fName);
                    if (sel == null)
                        return;
                    frmE.LoadTableSeek(sel);
                }
                else
                    frmE.EditCurrentTableSeek(fName);
                frmE.Show();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void sortColumnsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSortColumns fsc = new frmSortColumns(columnorder);
            if (fsc.ShowDialog() == DialogResult.OK)
            {
                columnorder = fsc.columns;
                ReorderColumns();
            }
        }

        private void undoRedoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRedo frmR = new frmRedo();
            frmR.ShowDialog();
            this.Refresh();
        }

        private void xDFnewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Logger("Generating xdf...");
            XDF xdf = new XDF();
            xdf.ExportXdf2(PCM, PCM.tableDatas);
        }

        private void launcherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMain fMain = new FrmMain();
            fMain.Show();

        }

        private void createDebugLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            createDebugLogToolStripMenuItem.Checked = !createDebugLogToolStripMenuItem.Checked;

            if (createDebugLogToolStripMenuItem.Checked)
            {
                string fName = SelectSaveFile(DebuglogFilter);
                DebugFileListener = new FileTraceListener(fName);
                Debug.Listeners.Add(DebugFileListener);
            }
            else
            {
                Debug.Listeners.Remove(DebugFileListener);
                DebugFileListener.CloseLog();
            }
        }

        private void swapTablenameExtratablenameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PCM == null || PCM.tableDatas == null || PCM.tableDatas.Count == 0)
            {
                return;
            }
            foreach(TableData td in PCM.tableDatas)
            {
                if (!string.IsNullOrEmpty(td.ExtraTableName))
                {
                    string tmp = td.TableName;
                    td.TableName = td.ExtraTableName;
                    td.ExtraTableName = tmp;
                }
            }
            FilterTables(true);
        }

        private void loadColumnsPresetToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void saveColumnsPresetAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveGridLayout();
            SaveColumnsPreset(columnorder, null);
            LoadColumnPresetFiles();
        }

        private void resizeNowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void autoresizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            autoresizeToolStripMenuItem.Checked = !autoresizeToolStripMenuItem.Checked;
            AppSettings.TunerAutoresizeColumns = autoresizeToolStripMenuItem.Checked;
            if (autoresizeToolStripMenuItem.Checked)
            {
                dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            AppSettings.Save();
        }
        private void LoadColumnPresetFiles()
        {
            loadColumnsPresetToolStripMenuItem.DropDownItems.Clear();
            ToolStripMenuItem mi = new ToolStripMenuItem("Select file...");
            mi.Name = "SelectFile";
            mi.Click += SelectColumnsFile_Click;
            loadColumnsPresetToolStripMenuItem.DropDownItems.Add(mi);
            string colFolder = XmlPaths.TunerColumnsDir;
            DirectoryInfo d = new DirectoryInfo(colFolder);
            FileInfo[] Files = d.GetFiles("*.xml", SearchOption.AllDirectories);
            foreach (FileInfo file in Files)
            {
                ToolStripMenuItem mitem = new ToolStripMenuItem(file.Name);
                mitem.Name = file.Name;
                mitem.Tag = file.FullName;
                loadColumnsPresetToolStripMenuItem.DropDownItems.Add(mitem);
                mitem.Click += ColumnsFile_Click; ;
            }
        }

        private void SelectColumnsFile_Click(object sender, EventArgs e)
        {
            string fName = SelectFile("Select columns preset", XmlFilter, ColumnsFile);
            if (string.IsNullOrEmpty(fName))
            {
                return;
            }
            LoadColumnsPreset(fName);
            ReorderColumns();
        }

        private void ColumnsFile_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem mitem = (ToolStripMenuItem)sender;
            LoadColumnsPreset((string)mitem.Tag);
            ReorderColumns();
        }

        private void autosaveColumnsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            autosaveColumnsToolStripMenuItem.Checked = !autosaveColumnsToolStripMenuItem.Checked;
            AppSettings.TunerAutoSaveColumns = autosaveColumnsToolStripMenuItem.Checked;
            AppSettings.Save();
        }

        private void createMapSessionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TunerMain != null)
            {
                TunerMain.AddSession(frmTunerMain.SessionType.Map);
            }
            else
            {
                CreateMapSession();
            }

        }

        private void saveSessionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveSession(SessionName, true);
        }

        private void saveSessionAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TunerMain != null)
            {
                TunerMain.AddSession(frmTunerMain.SessionType.New);
            }
            else
            {
                SaveSession("", true);
            }
        }

        private void closeSessionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TunerMain != null)
            {
                TunerMain.CloseSession(myTab);
            }
            else
            {
                this.Close();
            }

        }

        private void newSessionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TunerMain != null)
            {
                TunerMain.AddSession(frmTunerMain.SessionType.Empty);
            }
            else
            {
                SaveSession("", true);
            }

        }

        private void ArchiveSession(string CommentFile)
        {
            try
            {
                if (string.IsNullOrEmpty(SaveSession(SessionName, true)))
                {
                    Logger("Session saving canceled, no archive created");
                    return;
                }
                string archivefolder = Path.Combine(Application.StartupPath, "TunerSessions", "Archive");
                if (!Directory.Exists(archivefolder))
                {
                    Directory.CreateDirectory(archivefolder);
                }
                string sesPath = Path.Combine(Application.StartupPath, "TunerSessions", SessionName);
                int id = 0;
                string zipfileName;
                while (true)
                {
                    zipfileName = Path.Combine(archivefolder, SessionName + "-" + id.ToString("000") + ".zip");
                    if (!File.Exists(zipfileName))
                    {
                        break;
                    }
                    id++;
                }
                Logger("Creating archive: " + zipfileName);
                string redofile = Path.GetTempFileName();
                ReDo rTmp = new ReDo();
                StringBuilder sb = new StringBuilder(rTmp.CsvHeader() + Environment.NewLine);
                foreach (ReDo rdo in RedoLog)
                {
                    sb.Append(rdo.CsvLine() + Environment.NewLine);
                }
                File.WriteAllText(redofile, sb.ToString());
                using (ZipFile zip = new ZipFile())
                {
                    ZipEntry entry = zip.AddDirectory(sesPath);
                    if (!string.IsNullOrEmpty(CommentFile))
                    {
                        ZipEntry entry2 = zip.AddFile(CommentFile);
                        entry2.FileName = "Comments.txt";
                    }
                    ZipEntry entry3 = zip.AddFile(redofile);
                    entry3.FileName = "RedoLog.csv";
                    zip.Save(zipfileName);
                }
                File.Delete(redofile);
                Logger("[OK]");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }

        }
        private void archiveSessionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ArchiveSession(null);
        }

        private void restoreArchivedSessionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string archivefolder = Path.Combine(Application.StartupPath, "TunerSessions", "Archive");
                if (!Directory.Exists(archivefolder))
                {
                    Directory.CreateDirectory(archivefolder);
                }
                string fName = SelectFile("Select archive", ZipFilter, Path.Combine(archivefolder, "archive.zip"));
                if (string.IsNullOrEmpty(fName))
                {
                    return;
                }
                string sesPath = Path.Combine(Application.StartupPath, "TunerSessions", Path.GetFileNameWithoutExtension(fName));
                if (Directory.Exists(sesPath))
                {
                    DialogResult result = MessageBox.Show("Replace session files in folder " + sesPath + "?", "Replace session files?", MessageBoxButtons.YesNo);
                    if (result == DialogResult.No)
                    {
                        Logger("Restore canceled");
                        return;
                    }
                }
                using (ZipFile zip = new ZipFile(fName))
                {
                    zip.ExtractAll(sesPath, ExtractExistingFileAction.OverwriteSilently);
                }
                string sesFile = Path.Combine(sesPath, "Session.xml");
                LoadSession(sesFile);
                string redofile = Path.Combine(sesPath, "Redolog.csv");
                string commentfile = Path.Combine(sesPath, "Comments.txt");
                if (File.Exists(commentfile))
                {
                    frmData fd = new frmData();
                    fd.txtData.Multiline = true;
                    fd.txtData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                    fd.txtData.ScrollBars = ScrollBars.Both;
                    Application.DoEvents();
                    fd.Height = 400;
                    fd.Text = "Session comments";
                    fd.txtData.Text = File.ReadAllText(commentfile);
                    fd.Show();
                }
                if (File.Exists(redofile))
                {
                    System.Diagnostics.Process.Start(redofile);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void loadSessionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TunerMain != null)
            {
                TunerMain.AddSession(frmTunerMain.SessionType.Load);
            }
            else
            {
                LoadSession(null);
            }

        }
        private void archiveSessionWithCommentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmData fd = new frmData();
                fd.txtData.Multiline = true;
                fd.txtData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                Application.DoEvents();
                fd.Height = 400;
                fd.Text = "Session comments";
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    //string cFile = Path.Combine(Application.StartupPath, "TunerSessions", SessionName, "Comments.txt");
                    string cFile = Path.GetTempFileName();
                    File.WriteAllText(cFile, fd.txtData.Text);
                    ArchiveSession(cFile);
                    File.Delete(cFile);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        private void btnExtraOffsetCopyToTest_Click(object sender, EventArgs e)
        {
            numExtraOffsetTest.Value = numExtraOffset.Value;
        }

        private void btnExtraOffsetCopyFromTest_Click(object sender, EventArgs e)
        {
            numExtraOffset.Value = numExtraOffsetTest.Value;
        }

        private void TestOffset(int IndexOffset)
        {
            try
            {
                int row = dataGridView1.CurrentRow.Index + IndexOffset;
                if (row < 0)
                {
                    row = 0;
                }
                if (row >= dataGridView1.Rows.Count)
                {
                    row = dataGridView1.Rows.Count - 1;
                }

                dataGridView1.CurrentCell = dataGridView1.Rows[row].Cells[0];
                TableData tdTmp = ((TableData)dataGridView1.Rows[row].DataBoundItem).ShallowCopy(true);
                tdTmp.extraoffset = (int)numExtraOffsetTest.Value;
                ShowTableDescription(PCM, tdTmp);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner btnExtraOffsetTest_Click, line " + line + ": " + ex.Message);
            }

        }
        private void btnTestPrevTable_Click(object sender, EventArgs e)
        {
            TestOffset(-1);
        }

        private void btnTestNextTable_Click(object sender, EventArgs e)
        {
            TestOffset(1);
        }

        private void btnCancelExtraOffset_Click(object sender, EventArgs e)
        {
            numExtraOffset.Value = 0;
        }

        private void mapExtraOffsetButtonsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditXML fXml = new frmEditXML();
            fXml.LoadExtraOffsetMapping();
            fXml.Show();
        }

        private void enableExtraoffsetButtonsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            enableExtraoffsetButtonsToolStripMenuItem.Checked = !enableExtraoffsetButtonsToolStripMenuItem.Checked;
            AppSettings.TunerEnableExtraOffsetButtons = enableExtraoffsetButtonsToolStripMenuItem.Checked;
            AppSettings.Save();
        }

        private void chkShowTreeHover_CheckedChanged(object sender, EventArgs e)
        {
            AppSettings.TunerTreeUseMouseHover = chkShowTreeHover.Checked;
            AppSettings.Save();
            if (AppSettings.TunerTreeUseMouseHover)
            {
                tabControl1.Dock = DockStyle.None;
                tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                Application.DoEvents();
                labelTreeTableTip = new Label();
                splitTree.Panel1.Controls.Add(labelTreeTableTip);
                labelTreeTableTip.Dock = DockStyle.Bottom;
                labelTreeTableTip.BorderStyle = BorderStyle.Fixed3D;
                labelTreeTableTip.Height = 35;
                labelTreeTableTip.Font = new Font("Arial", 8);
                tabControl1.Height = splitTree.Height - 35;
            }
            else
            {
                tabControl1.Dock = DockStyle.Fill;
                splitTree.Panel1.Controls.Remove(labelTreeTableTip);
                labelTreeTableTip = null;
            }
        }

        private void allSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPropertyEditor fpe = new frmPropertyEditor();
            UpatcherSettings tmpSettings = AppSettings.ShallowCopy();
            fpe.LoadObject(tmpSettings, "AllSettings");
            fpe.resetToDefaultValueToolStripMenuItem.Enabled = true;
            if (fpe.ShowDialog() == DialogResult.OK)
            {
                AppSettings = tmpSettings;
                AppSettings.Save();
                Logger("Settings saved");
            }
        }

        public void SelectTableFromList(PcmFile PCM, int idx)
        {
            this.dataGridView1.SelectionChanged -= new System.EventHandler(this.DataGridView1_SelectionChanged);

            try
            {
                if (dataGridView1.Rows.Count > idx)
                {
                    dataGridView1.CurrentCell = dataGridView1.Rows[idx].Cells[0];
                    TableData pTd = (TableData)dataGridView1.Rows[idx].DataBoundItem;
                    txtDescription.Clear();
                    ShowTableDescriptionSimple(pTd, PCM, true, Color.Black);
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner line " + line + ": " + ex.Message);
            }
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.DataGridView1_SelectionChanged);
        }

        private void addSegmentOffsetNodeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {

        }

        private void numIconSize_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnCollapseTree_Click(object sender, EventArgs e)
        {
            if (DisplayMode == DispMode.Tree)
            {
                if (splitTree.Panel1Collapsed)
               
                {
                    splitTree.Panel1Collapsed = false;
                    btnCollapseTree.ImageKey = "Expand.png";
                }
                else
                {
                    splitTree.Panel1Collapsed = true;
                    btnCollapseTree.ImageKey = "Collapse.png";

                }
            }
            else
            {
                if (splitContainerListMode.Panel1Collapsed)
                {
                    splitContainerListMode.Panel1Collapsed = false;
                    btnCollapseTree.ImageKey = "Expand.png";
                }
                else
                {
                    splitContainerListMode.Panel1Collapsed = true;
                    btnCollapseTree.ImageKey = "Collapse.png";

                }
            }
        }
        public void RefreshGrid()
        {
            dataGridView1.Invalidate();
        }

        private void btnShowExtraOffsetSearch_Click(object sender, EventArgs e)
        {
            splitContainerListTree.Panel2Collapsed = !splitContainerListTree.Panel2Collapsed;
            txtDescription2.Visible = !splitContainerListTree.Panel2Collapsed;
            txtDescription2.Dock = DockStyle.Fill;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            TestExtraOffset(txtTestExtraOffset.Text, chkTestExtraOffsetFilterOutOfRange.Checked, chkTestExtraOffsetColorCoding.Checked, chkTestExtraOffsetOffsetBytes.Checked);

        }

        private void comboExtraOffsetResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            ExtraOffset itm = (ExtraOffset)comboExtraOffsetResults.SelectedItem;
            numExtraOffset.Value = itm.Offset;
        }

        private void numExtraOffsetTest_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnApplyExtraOffsetCombo_Click(object sender, EventArgs e)
        {

        }

        private void RestoreTableConfig()
        {
            List<TableData> rTds = new List<TableData>();
            foreach (DataGridViewCell dgc in dataGridTrashBin.SelectedCells)
            {
                TableData rTd = (TableData)dataGridTrashBin.Rows[dgc.RowIndex].DataBoundItem;
                if (!rTds.Contains(rTd))
                {
                    rTds.Add(rTd);
                }
            }
            foreach(TableData rTd in rTds)
            {
                int position = PCM.GetTableConfigPosition(rTd);
                AddToRedoLog(rTd, PCM.tableDatas, "TableData", rTd.TableName, "", ReDo.RedoAction.Restore, "", "", position);
                PCM.tableDatas.Add(rTd);
                PCM.tableDataTrashBin.Remove(rTd);

            }
            dataGridView1.Invalidate();
            dataGridTrashBin.Invalidate();
        }
        private void restoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RestoreTableConfig();
        }

        private void undeleteTableconfigToolStripMenuItem_Click(object sender, EventArgs e)
        {
            groupUndeleteTableConfig.Visible = true;
            groupUndeleteTableConfig.Dock = DockStyle.Fill;
            dataGridView1.Visible = false;
            dataGridTrashBin.DataSource = PCM.tableDataTrashBin;
        }

        private void btnCloseUndelete_Click(object sender, EventArgs e)
        {
            groupUndeleteTableConfig.Visible = false;
            dataGridView1.Visible = true;
        }

        private void btnRestoreTableConfig_Click(object sender, EventArgs e)
        {
            RestoreTableConfig();
        }

        private void reverseBitOrderRowHeadersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                TableData rTd = CurrentTd;
                string[] hdrs = rTd.RowHeaders.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                string hdr = "";
                for (int h = 0; h < hdrs.Length; h += 8)
                {
                    int len = Math.Min(8, hdrs.Length - h);
                    string[] hdrByte = new string[len];
                    Array.Copy(hdrs, h, hdrByte, 0, len);
                    Array.Reverse(hdrByte);
                    foreach (string str in hdrByte)
                    {
                        hdr += str + ",";
                    }
                }
                rTd.RowHeaders = hdr.Trim(',');
                Logger("RowHeaders reversed");
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                Debug.WriteLine("Error, frmTuner line " + line + ": " + ex.Message);
            }
        }


        private void btnOriginFilter_Click(object sender, EventArgs e)
        {
            Control btn = (Control)sender;
            var dd = originToolStripMenuItem.DropDown;
            dd.OwnerItem = null;
            dd.Closed -= OriginDropDown_Closed;
            dd.Closed += OriginDropDown_Closed;
            dd.Show(btn, new Point(btn.Width / 2, btn.Height));
        }

        private void OriginDropDown_Closed(object sender, ToolStripDropDownClosedEventArgs e)
        {
            originToolStripMenuItem.DropDown.OwnerItem = originToolStripMenuItem;
        }

        // Generate tableseek: the loaded bin and its tables are the template. Every template table gets a seek
        // pattern that is tested on the selected test bins. 100 % matches are saved as such, matches of at least
        // SeekGenOptions.MinMatchPct get " *xx%" in the name, the rest is listed in the log.
        private void generateTableseekToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (PCM == null || PCM.buf == null || PCM.tableDatas == null || PCM.tableDatas.Count == 0)
                {
                    LoggerBold("Load a bin and its tables first, they are the template for the tableseek");
                    return;
                }
                frmFileSelection frmF = new frmFileSelection();
                frmF.Text = "Select test BIN files (template: " + Path.GetFileName(PCM.FileName) + ")";
                frmF.btnOK.Text = "Select files";
                frmF.LoadFiles(GetLastFolder(BinFilter));
                if (frmF.ShowDialog(this) != DialogResult.OK)
                    return;
                SetLastFolder(BinFilter, frmF.txtFolder.Text);
                if (frmF.listFiles.CheckedItems.Count == 0)
                {
                    Logger("No test bins selected");
                    return;
                }
                DialogResult drTables = MessageBox.Show(this,
                    "Load tuner config (known tables) for the test bins too?" + Environment.NewLine + Environment.NewLine +
                    "Yes: tables that a test bin knows are checked against their real address" + Environment.NewLine +
                    "No: test bins are used without tables (found address + data similarity check)",
                    "Generate tableseek", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (drTables == DialogResult.Cancel)
                    return;

                Cursor.Current = Cursors.WaitCursor;
                string cnf = PCM.configFile;
                if (cnf.Contains(".")) cnf = cnf.Substring(0, cnf.IndexOf("."));
                List<SeekExampleBin> testBins = new List<SeekExampleBin>();
                //CPU of the template: test bins with another CPU are skipped
                List<CpuGuess> tGuess = CpuDetector.Identify(PCM.buf);
                string tCpu = tGuess.Count > 0 && tGuess[0].Confidence > 0.2 ? tGuess[0].Name : "";
                Logger("Template: " + Path.GetFileName(PCM.FileName) + ", OS " + PCM.OS + ", CPU " + (tCpu.Length > 0 ? tCpu : "not identified"));
                //Same OS = same code: the first bin of each OS tests the patterns, the others (and bins with the
                //template's OS) are check bins: other calibration, the seek must give the same address there
                HashSet<string> seenOs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (!string.IsNullOrEmpty(PCM.OS))
                    seenOs.Add(PCM.OS.Trim());
                int checkBins = 0, skippedCpu = 0;
                for (int i = 0; i < frmF.listFiles.CheckedItems.Count; i++)
                {
                    string newFile = frmF.listFiles.CheckedItems[i].Tag.ToString();
                    if (string.Equals(Path.GetFullPath(newFile), Path.GetFullPath(PCM.FileName), StringComparison.OrdinalIgnoreCase))
                        continue;       //Template is not a test bin
                    Application.DoEvents();     //Keep the window alive while bins are loaded
                    PcmFile pcm1 = new PcmFile(newFile, true, "");
                    string binOs = (pcm1.OS ?? "").Trim();
                    bool isCheck = binOs.Length > 0 && !seenOs.Add(binOs);
                    if (tCpu.Length > 0)
                    {
                        List<CpuGuess> g = CpuDetector.Identify(pcm1.buf);
                        if (g.Count > 0 && g[0].Confidence > 0.2 && g[0].Name != tCpu)
                        {
                            Logger("Skipping " + Path.GetFileName(newFile) + ": CPU " + g[0].Name + ", template is " + tCpu);
                            skippedCpu++;
                            continue;
                        }
                    }
                    if (isCheck)
                    {
                        checkBins++;
                        Logger("Adding check bin: " + newFile + " (OS " + binOs + (string.Equals(binOs, (PCM.OS ?? "").Trim(), StringComparison.OrdinalIgnoreCase) ? ", same as template" : ", already tested") + ")");
                    }
                    else
                        Logger("Adding test bin: " + newFile + (binOs.Length > 0 ? " (OS " + binOs + ")" : ""));
                    if (pcm1.configFile != PCM.configFile)
                        Logger("  Warning: platform " + pcm1.configFile + ", template is " + PCM.configFile);
                    List<TableData> tds = null;
                    if (drTables == DialogResult.Yes)
                    {
                        pcm1.AutoLoadTunerConfig(false);
                        tds = pcm1.tableDatas;
                        Logger("  Known tables: " + (tds == null ? 0 : tds.Count).ToString());
                    }
                    testBins.Add(new SeekExampleBin { Name = newFile, Buf = pcm1.buf, Tables = tds, ConfigFile = pcm1.configFile, MSB = pcm1.platformConfig.MSB, Os = binOs });
                }
                if (checkBins > 0)
                    Logger(checkBins.ToString() + " check bins (OS already used): they are not counted in match %, but a seek that gives another address there is rejected");
                if (skippedCpu > 0)
                    Logger("Skipped " + skippedCpu.ToString() + " bins with another CPU");
                if (testBins.Count == 0)
                {
                    Logger("No test bins (the template itself is skipped)");
                    return;
                }
                SeekExampleBin template = new SeekExampleBin { Name = PCM.FileName, Buf = PCM.buf, Tables = PCM.tableDatas, ConfigFile = PCM.configFile, MSB = PCM.platformConfig.MSB, Os = (PCM.OS ?? "").Trim() };

                Logger("Generating tableseek from " + PCM.tableDatas.Count.ToString() + " template tables, " + testBins.Count.ToString() + " test bins...");
                SeekGenOptions opt = new SeekGenOptions();
                List<TemplateSeekResult> results = null;
                List<string> info = null;
                List<TableSeek> seeks = null;
                //Generation runs in a worker thread so the window stays responsive; progress is logged every 10 %
                int pDone = 0, pTotal = 0;
                string pName = "";
                opt.Progress = (d, n, name) => { pDone = d; pTotal = n; pName = name ?? ""; };
                Exception genEx = null;
                System.Threading.Thread th = new System.Threading.Thread(() =>
                {
                    try
                    {
                        List<TemplateSeekResult> r1;
                        List<string> i1;
                        seeks = TableSeekGenerator.GenerateFromTemplate(template, testBins, opt, out r1, out i1);
                        results = r1;
                        info = i1;
                    }
                    catch (Exception ex) { genEx = ex; }
                });
                th.IsBackground = true;
                generateTableseekToolStripMenuItem.Enabled = false;
                //Progress window: step, exact %, current table, elapsed time, Cancel
                Form pf = new Form();
                pf.Text = "Generating tableseek";
                pf.FormBorderStyle = FormBorderStyle.FixedDialog;
                pf.MinimizeBox = false;
                pf.MaximizeBox = false;
                pf.ShowInTaskbar = false;
                pf.StartPosition = FormStartPosition.CenterParent;
                pf.ClientSize = new Size(460, 210);
                Label lPhase = new Label { Left = 12, Top = 10, Width = 436, Height = 18 };
                ProgressBar pBar = new ProgressBar { Left = 12, Top = 32, Width = 436, Height = 20, Minimum = 0, Maximum = 1000 };
                Label lPct = new Label { Left = 12, Top = 58, Width = 436, Height = 18 };
                Label lName = new Label { Left = 12, Top = 78, Width = 436, Height = 18, AutoEllipsis = true };
                Button bCancel = new Button { Text = "Cancel", Left = 373, Top = 104, Width = 75 };
                bool keepOpen = false, continueClicked = false;
                bCancel.Click += (s2, e2) =>
                {
                    if (!th.IsAlive) { continueClicked = true; return; }
                    opt.Cancel = true; bCancel.Enabled = false; lPhase.Text = "Cancelling...";
                };
                pf.FormClosing += (s2, e2) =>
                {
                    if (th.IsAlive) { opt.Cancel = true; e2.Cancel = true; }
                    else continueClicked = true;
                };
                //Debug: search one table alone, with a detailed log of what was found and why it was discarded
                GroupBox gTest = new GroupBox { Text = "Test one table (detailed log)", Left = 12, Top = 136, Width = 436, Height = 62 };
                ComboBox cbTable = new ComboBox { Left = 10, Top = 24, Width = 330, DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
                foreach (string tn in PCM.tableDatas.Where(x => !string.IsNullOrEmpty(x.TableName)).Select(x => x.TableName).Distinct().OrderBy(x => x))
                    cbTable.Items.Add(tn);
                Button bTest = new Button { Text = "Test", Left = 350, Top = 23, Width = 75 };
                bTest.Click += (s2, e2) =>
                {
                    string tn = cbTable.Text.Trim();
                    if (tn.Length == 0) return;
                    keepOpen = true;
                    ShowTableseekTrace(pf, template, testBins, tn);
                };
                gTest.Controls.AddRange(new Control[] { cbTable, bTest });
                pf.Controls.AddRange(new Control[] { lPhase, pBar, lPct, lName, bCancel, gTest });
                Stopwatch sw = Stopwatch.StartNew();
                string lastPhase = "";
                try
                {
                    pf.Show(this);
                    th.Start();
                    while (th.IsAlive)
                    {
                        Application.DoEvents();
                        th.Join(100);
                        string ph = opt.Phase ?? "";
                        if (ph != lastPhase)
                        {
                            if (lastPhase.Length > 0) Logger("  " + lastPhase + " done (" + sw.Elapsed.ToString(@"hh\:mm\:ss") + ")");
                            lastPhase = ph;
                        }
                        int d = pDone, n = pTotal;
                        double pct = n > 0 ? 100.0 * d / n : 0;
                        if (!opt.Cancel) lPhase.Text = ph;
                        pBar.Value = Math.Max(0, Math.Min(1000, (int)(pct * 10)));
                        lPct.Text = pct.ToString("0.0") + " %  (" + d.ToString() + " / " + n.ToString() + ")   elapsed " + sw.Elapsed.ToString(@"hh\:mm\:ss");
                        lName.Text = pName;
                    }
                    if (keepOpen && !pf.IsDisposed && (opt.Cancel || genEx != null))
                    {
                        //Test windows were used: wait until the user continues
                        lPhase.Text = "Cancelled. Continue when done with the tests.";
                        bCancel.Text = "Continue";
                        bCancel.Enabled = true;
                        while (!continueClicked && !pf.IsDisposed)
                        {
                            Application.DoEvents();
                            System.Threading.Thread.Sleep(30);
                        }
                    }
                }
                finally
                {
                    pf.Hide();
                    pf.Dispose();
                    generateTableseekToolStripMenuItem.Enabled = true;
                }
                if (genEx != null)
                    throw genEx;
                if (opt.Cancel)
                {
                    Logger("Tableseek generation cancelled");
                    return;
                }
                //Results browser: filter by status, test single tables, then save or discard
                if (!ShowTableseekResults(template, testBins, results, opt, sw.Elapsed))
                {
                    Logger("Generated tableseek discarded");
                    return;
                }
                foreach (string s in info)
                    Logger(s);

                int full = results.Count(r => r.Seek != null && !r.Conflict && r.MatchPct == 100);
                int partial = results.Count(r => r.Seek != null && !r.Conflict && r.MatchPct < 100 && r.MatchPct >= opt.MinMatchPct);
                List<TemplateSeekResult> low = results.Where(r => r.Seek != null && r.MatchPct < opt.MinMatchPct).ToList();
                List<TemplateSeekResult> none = results.Where(r => r.Seek == null).ToList();
                foreach (TemplateSeekResult r in results.Where(r => r.Seek != null && !r.Conflict && r.MatchPct < 100 && r.MatchPct >= opt.MinMatchPct))
                    Logger(r.Seek.Name + " [" + r.Kind + "]: " + r.Detail);
                foreach (TemplateSeekResult r in results.Where(r => r.Seek != null && !r.Conflict && r.MatchPct >= opt.MinMatchPct && r.Kind != null && r.Kind.Contains("last resort")))
                    Logger("  Last resort (hit count or + offset), check these first: " + r.Seek.Name + " [" + r.Kind + "]");
                foreach (TemplateSeekResult r in results.Where(r => r.Seek != null && !r.Conflict && r.MatchPct >= opt.MinMatchPct && r.Kind != null && !r.Kind.Contains("last resort") && r.Kind.Contains("data differs")))
                    Logger("  Data at the address differs from the template, check: " + r.Seek.Name + " [" + r.Kind + "]");
                List<TemplateSeekResult> conflicts = results.Where(r => r.Conflict).ToList();
                if (conflicts.Count > 0)
                {
                    Logger("Not saved, same address as another table's seek in a test bin:");
                    foreach (TemplateSeekResult r in conflicts)
                        Logger("  " + r.TableName + " [" + r.Kind + "]: " + r.Detail);
                }
                if (low.Count > 0)
                {
                    Logger("Below " + opt.MinMatchPct.ToString() + " %, not saved:");
                    foreach (TemplateSeekResult r in low)
                        Logger("  " + r.TableName + " " + r.MatchPct.ToString() + " % (" + r.Matched.ToString() + "/" + r.Tested.ToString() + "): " + r.Detail);
                }
                if (none.Count > 0)
                {
                    Logger("No pattern:");
                    foreach (TemplateSeekResult r in none)
                        Logger("  " + r.TableName + ": " + r.Detail);
                }
                LoggerBold("Tableseek: " + full.ToString() + " tables 100 %, " + partial.ToString() + " tables " + opt.MinMatchPct.ToString() + "-99 %, " + low.Count.ToString() + " below, " + none.Count.ToString() + " without pattern");
                Cursor.Current = Cursors.Default;
                if (seeks.Count == 0)
                    return;

                //Name suggestion: TableSeek-<platform>-<OS>.xml (found automatically for the platform), -v2, -v3... if taken
                string dir = "";
                try { dir = Path.GetDirectoryName(PCM.TableSeekFile); } catch { }
                if (string.IsNullOrEmpty(dir))
                    dir = Path.Combine(Application.StartupPath, "XML", "Platforms", cnf);
                string os = (PCM.OS ?? "").Trim();
                if (os.Contains(Environment.NewLine)) os = os.Substring(0, os.IndexOf(Environment.NewLine));
                foreach (char c in Path.GetInvalidFileNameChars()) os = os.Replace(c.ToString(), "");
                os = os.Replace(" ", "");
                string baseName = "TableSeek-" + cnf + (os.Length > 0 ? "-" + os : "");
                string suggest = Path.Combine(dir, baseName + (os.Length > 0 ? "" : "-v1") + ".xml");
                for (int v = 2; File.Exists(suggest) && v < 1000; v++)
                    suggest = Path.Combine(dir, baseName + "-v" + v.ToString() + ".xml");

                string seekFile = SelectSaveFile(XmlFilter, suggest);
                if (string.IsNullOrEmpty(seekFile))
                    return;
                if (File.Exists(seekFile))
                {
                    DialogResult dr = MessageBox.Show(this,
                        "File exists: " + Path.GetFileName(seekFile) + Environment.NewLine + Environment.NewLine +
                        "Yes: merge (seeks with the same table name are replaced)" + Environment.NewLine + "No: overwrite",
                        "Save tableseek", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (dr == DialogResult.Cancel)
                        return;
                    if (dr == DialogResult.Yes)
                    {
                        List<TableSeek> old;
                        using (FileStream fs = new FileStream(seekFile, FileMode.Open, FileAccess.Read))
                        {
                            XmlSerializer reader = new XmlSerializer(typeof(List<TableSeek>));
                            old = (List<TableSeek>)reader.Deserialize(fs);
                        }
                        HashSet<string> newNames = new HashSet<string>(seeks.Select(s => SeekBaseName(s.Name)), StringComparer.OrdinalIgnoreCase);
                        int kept = 0;
                        List<TableSeek> merged = new List<TableSeek>();
                        foreach (TableSeek o in old)
                        {
                            if (newNames.Contains(SeekBaseName(o.Name))) continue;
                            merged.Add(o);
                            kept++;
                        }
                        merged.AddRange(seeks);
                        Logger("Merging: " + kept.ToString() + " existing seeks kept, " + (old.Count - kept).ToString() + " replaced");
                        seeks = merged;
                    }
                }
                TableSeekGenerator.SaveTableSeekFile(seekFile, seeks);
                LoggerBold("Saved " + seeks.Count.ToString() + " seeks to " + seekFile);
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }

        //Seek name without the " *xx%" match tag of the generator
        private static string SeekStatus(TemplateSeekResult r, SeekGenOptions opt)
        {
            if (r.Seek == null) return string.IsNullOrEmpty(r.Kind) && !string.IsNullOrEmpty(r.Detail) && r.Matched == 0 && r.Tested == 0 ? "Skipped" : "No seek";
            if (r.Conflict) return "Conflict";
            if (r.MatchPct < opt.MinMatchPct) return "Below " + opt.MinMatchPct.ToString() + " %";
            string k = r.Kind ?? "";
            if (k.Contains("last resort")) return "Last resort";
            if (k.Contains("data differs")) return "Data differs";
            if (r.MatchPct < 100) return "Partial";
            if (r.AltSeek != null) return "Fallback";
            if (k.Contains("not in ")) return "Not in all bins";
            return "OK";
        }

        //Generation results: list filtered by status and name, test a table, save or discard. Returns true = save
        private bool ShowTableseekResults(SeekExampleBin template, List<SeekExampleBin> testBins, List<TemplateSeekResult> results, SeekGenOptions opt, TimeSpan elapsed)
        {
            List<TemplateSeekResult> all = results.Where(r => r != null && !string.IsNullOrEmpty(r.TableName)).ToList();
            Dictionary<TemplateSeekResult, string> status = all.ToDictionary(r => r, r => SeekStatus(r, opt));
            string[] order = { "OK", "Fallback", "Not in all bins", "Partial", "Data differs", "Last resort", "Conflict", "Below " + opt.MinMatchPct.ToString() + " %", "No seek", "Skipped" };

            using (Form f = new Form())
            {
                f.Text = "Tableseek results";
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(1000, 600);
                f.MinimumSize = new Size(700, 400);
                f.ShowInTaskbar = false;
                int saved = all.Count(r => r.Seek != null && !r.Conflict && r.MatchPct >= opt.MinMatchPct);
                Label lSum = new Label { Dock = DockStyle.Top, Height = 22, Padding = new Padding(6, 4, 0, 0),
                    Text = "Finished in " + elapsed.ToString(@"hh\:mm\:ss") + ": " + saved.ToString() + " of " + all.Count.ToString() + " tables will be saved. Double click a table to test it alone." };
                Panel top = new Panel { Dock = DockStyle.Top, Height = 30 };
                Label lShow = new Label { Text = "Show:", Left = 6, Top = 7, Width = 40 };
                ComboBox cbStatus = new ComboBox { Left = 48, Top = 3, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
                cbStatus.Items.Add("All (" + all.Count.ToString() + ")");
                cbStatus.Items.Add("Needs checking (" + all.Count(r => status[r] != "OK" && status[r] != "Skipped").ToString() + ")");
                foreach (string s in order)
                {
                    int c = all.Count(r => status[r] == s);
                    if (c > 0) cbStatus.Items.Add(s + " (" + c.ToString() + ")");
                }
                cbStatus.SelectedIndex = 1;
                Label lName = new Label { Text = "Name:", Left = 280, Top = 7, Width = 42 };
                TextBox tbName = new TextBox { Left = 324, Top = 4, Width = 220 };
                Label lCount = new Label { Left = 556, Top = 7, Width = 300 };
                top.Controls.AddRange(new Control[] { lShow, cbStatus, lName, tbName, lCount });

                ListView lv = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HideSelection = false, MultiSelect = false };
                lv.Columns.Add("Table", 260);
                lv.Columns.Add("Status", 100);
                lv.Columns.Add("Match", 90);
                lv.Columns.Add("How found", 330);
                lv.Columns.Add("Search string / reason", 600);

                Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = 40 };
                Button bTest = new Button { Text = "Test selected", Left = 8, Top = 8, Width = 110 };
                Button bSave = new Button { Text = "Save tableseek...", Width = 130, Top = 8, Anchor = AnchorStyles.Top | AnchorStyles.Right, DialogResult = DialogResult.OK };
                Button bDiscard = new Button { Text = "Discard", Width = 90, Top = 8, Anchor = AnchorStyles.Top | AnchorStyles.Right, DialogResult = DialogResult.Cancel };
                bottom.Controls.AddRange(new Control[] { bTest, bSave, bDiscard });
                bottom.Resize += (s, e) => { bDiscard.Left = bottom.Width - bDiscard.Width - 8; bSave.Left = bDiscard.Left - bSave.Width - 6; };

                Action fill = () =>
                {
                    string sel = cbStatus.SelectedIndex <= 0 ? null : cbStatus.SelectedItem.ToString();
                    if (sel != null) sel = sel.Substring(0, sel.LastIndexOf(" ("));
                    string nf = tbName.Text.Trim();
                    lv.BeginUpdate();
                    lv.Items.Clear();
                    foreach (TemplateSeekResult r in all)
                    {
                        string st = status[r];
                        if (sel == "Needs checking") { if (st == "OK" || st == "Skipped") continue; }
                        else if (sel != null && st != sel) continue;
                        if (nf.Length > 0 && r.TableName.IndexOf(nf, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        ListViewItem it = new ListViewItem(r.TableName);
                        it.SubItems.Add(st);
                        it.SubItems.Add(r.Tested > 0 ? r.MatchPct.ToString() + " % (" + r.Matched.ToString() + "/" + r.Tested.ToString() + ")" : "");
                        it.SubItems.Add(r.Kind ?? "");
                        it.SubItems.Add(r.Seek != null ? r.Seek.SearchStr + (r.Conflict ? "   [" + r.Detail + "]" : "") : (r.Detail ?? ""));
                        it.Tag = r;
                        if (st == "Conflict" || st == "No seek" || st.StartsWith("Below")) it.ForeColor = Color.Firebrick;
                        else if (st == "Last resort" || st == "Data differs" || st == "Partial") it.ForeColor = Color.DarkOrange;
                        lv.Items.Add(it);
                    }
                    lv.EndUpdate();
                    lCount.Text = lv.Items.Count.ToString() + " tables shown";
                };
                cbStatus.SelectedIndexChanged += (s, e) => fill();
                tbName.TextChanged += (s, e) => fill();
                Action test = () =>
                {
                    if (lv.SelectedItems.Count == 0) return;
                    TemplateSeekResult r = (TemplateSeekResult)lv.SelectedItems[0].Tag;
                    ShowTableseekTrace(f, template, testBins, r.TableName);
                };
                bTest.Click += (s, e) => test();
                lv.DoubleClick += (s, e) => test();

                f.Controls.Add(lv);
                f.Controls.Add(bottom);
                f.Controls.Add(top);
                f.Controls.Add(lSum);
                f.AcceptButton = null;
                f.CancelButton = bDiscard;
                fill();
                DialogResult dr = f.ShowDialog(this);
                if (dr == DialogResult.Cancel)
                    return MessageBox.Show(this, "Discard the generated tableseek?", "Tableseek", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes;
                return true;
            }
        }

        //Search one table alone (all passes except block offsets) and show the generator's detailed log of it
        private void ShowTableseekTrace(Form owner, SeekExampleBin template, List<SeekExampleBin> testBins, string tableName)
        {
            SeekGenOptions o2 = new SeekGenOptions();
            o2.OnlyTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { tableName };
            o2.TraceTable = tableName;
            System.Collections.Concurrent.ConcurrentQueue<string> q = new System.Collections.Concurrent.ConcurrentQueue<string>();
            o2.Trace = s => q.Enqueue(s);

            Form lf = new Form();
            lf.Text = "Tableseek test: " + tableName;
            lf.StartPosition = FormStartPosition.CenterParent;
            lf.Size = new Size(1100, 700);
            TextBox tb = new TextBox { Multiline = true, ScrollBars = ScrollBars.Both, WordWrap = false, Dock = DockStyle.Fill, ReadOnly = true, Font = new Font("Consolas", 9F), MaxLength = 0 };
            Panel bp = new Panel { Dock = DockStyle.Bottom, Height = 36 };
            Label lStat = new Label { Left = 8, Top = 10, Width = 700, Text = "Running..." };
            Button bSave = new Button { Text = "Save...", Width = 80, Top = 6, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            Button bCopy = new Button { Text = "Copy", Width = 80, Top = 6, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            Button bAi = new Button { Text = "Copy for AI", Width = 120, Top = 6, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            bp.Controls.AddRange(new Control[] { lStat, bAi, bCopy, bSave });
            bp.Resize += (s, e) => { bSave.Left = bp.Width - bSave.Width - 8; bCopy.Left = bSave.Left - bCopy.Width - 6; bAi.Left = bCopy.Left - bAi.Width - 6; lStat.Width = Math.Max(100, bAi.Left - 16); };
            bCopy.Click += (s, e) => { if (tb.TextLength > 0) Clipboard.SetText(tb.Text); };
            bAi.Click += (s, e) =>
            {
                if (tb.TextLength == 0) return;
                Clipboard.SetText(TableseekAiPrompt(tableName, tb.Text));
                lStat.Text = "Copied: paste it into an AI chat. Paste a SEEK: line from the answer into the test box above.";
            };

            //Test a search string by hand (for example one the AI suggested) in the template and all test bins
            Panel tp = new Panel { Dock = DockStyle.Top, Height = 34 };
            Label lS = new Label { Text = "Test search string:", Left = 6, Top = 9, Width = 110 };
            TextBox tbSeek = new TextBox { Left = 118, Top = 6, Width = 520, Font = new Font("Consolas", 9F), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Label lH = new Label { Text = "UseHit", Top = 9, Width = 42, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            TextBox tbHit = new TextBox { Text = "1", Top = 6, Width = 34, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            Label lO = new Label { Text = "Offset", Top = 9, Width = 40, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            TextBox tbOff = new TextBox { Text = "0", Top = 6, Width = 60, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            CheckBox cbAbsW = new CheckBox { Text = "AbsWord", Top = 7, Width = 72, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            CheckBox cbRam = new CheckBox { Text = "RAM", Top = 7, Width = 50, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            Button bTry = new Button { Text = "Test", Top = 5, Width = 60, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            tp.Controls.AddRange(new Control[] { lS, tbSeek, lH, tbHit, lO, tbOff, cbAbsW, cbRam, bTry });
            tp.Resize += (s, e) =>
            {
                bTry.Left = tp.Width - bTry.Width - 8;
                cbRam.Left = bTry.Left - cbRam.Width - 4;
                cbAbsW.Left = cbRam.Left - cbAbsW.Width - 2;
                tbOff.Left = cbAbsW.Left - tbOff.Width - 6;
                lO.Left = tbOff.Left - lO.Width;
                tbHit.Left = lO.Left - tbHit.Width - 6;
                lH.Left = tbHit.Left - lH.Width;
                tbSeek.Width = Math.Max(100, lH.Left - tbSeek.Left - 8);
            };
            tbSeek.TextChanged += (s, e) =>
            {
                //A pasted answer line: SEEK: <SearchStr> | UseHit=<n> | Offset=<n>
                string x = tbSeek.Text.Trim();
                if (!x.StartsWith("SEEK:", StringComparison.OrdinalIgnoreCase)) return;
                string[] parts = x.Substring(5).Split('|');
                foreach (string pp in parts.Skip(1))
                {
                    string[] kv = pp.Split('=');
                    if (kv.Length != 2) continue;
                    string k = kv[0].Trim().ToLowerInvariant(), v = kv[1].Trim();
                    if (k == "usehit") tbHit.Text = v;
                    else if (k == "offset") tbOff.Text = v;
                    else if (k == "absword") cbAbsW.Checked = v.ToLowerInvariant() == "true";
                }
                tbSeek.Text = parts[0].Trim();
            };
            bTry.Click += (s, e) =>
            {
                try
                {
                    int hit;
                    long off;
                    if (!int.TryParse(tbHit.Text.Trim(), out hit)) hit = 1;
                    string os = tbOff.Text.Trim();
                    if (os.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) off = Convert.ToInt64(os.Substring(2), 16);
                    else if (!long.TryParse(os, out off)) off = 0;
                    List<SeekExampleBin> all = new List<SeekExampleBin> { template };
                    all.AddRange(testBins);
                    List<string> r = TableSeekGenerator.TestSearchString(all, tbSeek.Text, hit, off, cbAbsW.Checked, template.MSB, cbRam.Checked);
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine().AppendLine("=== Test: " + tbSeek.Text.Trim() + "   UseHit " + hit.ToString() + ", Offset " + off.ToString() + (cbAbsW.Checked ? ", AbsWord" : "") + (cbRam.Checked ? ", RAM" : ""));
                    for (int i = 0; i < r.Count; i++) sb.AppendLine((i == 0 ? "template " : "") + r[i]);
                    tb.AppendText(sb.ToString());
                }
                catch (Exception ex) { tb.AppendText(Environment.NewLine + "Test failed: " + ex.Message + Environment.NewLine); }
            };
            bSave.Click += (s, e) =>
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                    sfd.FileName = "TableSeekTest-" + string.Join("_", tableName.Split(Path.GetInvalidFileNameChars())) + ".txt";
                    if (sfd.ShowDialog(lf) == DialogResult.OK) File.WriteAllText(sfd.FileName, tb.Text);
                }
            };
            lf.Controls.Add(tb);
            lf.Controls.Add(tp);
            lf.Controls.Add(bp);

            System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer { Interval = 200 };
            Stopwatch sw = Stopwatch.StartNew();
            bool done = false;
            tm.Tick += (s, e) =>
            {
                StringBuilder sb = new StringBuilder();
                string line;
                int n = 0;
                while (n < 3000 && q.TryDequeue(out line)) { sb.Append(line).Append(Environment.NewLine); n++; }
                if (sb.Length > 0) tb.AppendText(sb.ToString());
                if (done && q.IsEmpty)
                {
                    tm.Stop();
                    lStat.Text = "Finished in " + sw.Elapsed.TotalSeconds.ToString("0.0") + " s";
                }
                else
                    lStat.Text = "Running... " + sw.Elapsed.TotalSeconds.ToString("0") + " s";
            };
            lf.FormClosed += (s, e) => { o2.Cancel = true; tm.Stop(); tm.Dispose(); };

            System.Threading.Thread th = new System.Threading.Thread(() =>
            {
                try
                {
                    List<TemplateSeekResult> r;
                    List<string> inf;
                    TableSeekGenerator.GenerateFromTemplate(template, testBins, o2, out r, out inf);
                    q.Enqueue("");
                    q.Enqueue("=== Summary");
                    foreach (TemplateSeekResult x in r.Where(x => string.Equals(x.TableName, tableName, StringComparison.OrdinalIgnoreCase)))
                    {
                        q.Enqueue("Kind:    " + (x.Kind ?? ""));
                        q.Enqueue("Match:   " + x.MatchPct.ToString() + " % (" + x.Matched.ToString() + " / " + x.Tested.ToString() + " bins)" + (x.Conflict ? ", CONFLICT, not saved" : ""));
                        if (x.Seek != null)
                            q.Enqueue("Seek:    " + x.Seek.SearchStr + "   UseHit " + x.Seek.UseHit + ", Offset " + x.Seek.Offset.ToString());
                        if (x.AltSeek != null)
                            q.Enqueue("Fallback: " + x.AltSeek.SearchStr + "   UseHit " + x.AltSeek.UseHit + ", Offset " + x.AltSeek.Offset.ToString());
                        if (!string.IsNullOrEmpty(x.Detail)) q.Enqueue("Detail:  " + x.Detail);
                    }
                    if (r.Count == 0) q.Enqueue("Table " + tableName + " not found in the template's table list");
                    q.Enqueue("");
                    q.Enqueue("Generator info:");
                    foreach (string s in inf) q.Enqueue("  " + s);
                }
                catch (Exception ex) { q.Enqueue("ERROR: " + ex.ToString()); }
                done = true;
            });
            th.IsBackground = true;
            lf.Show(owner);
            tm.Start();
            th.Start();
        }

        //Text for an AI assistant: what a TableSeek is, the task, and the test log shortened to what matters
        private static string TableseekAiPrompt(string tableName, string log)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("I am making a TableSeek entry for UniversalPatcher (an ECU calibration editor). A TableSeek finds a table's address in other bins of the same platform by searching for code bytes.");
            sb.AppendLine("SearchStr format: hex bytes; * = any byte; VV/MM = a byte where (byte & MM) == VV; @ = address bytes (4 = 32 bit big endian address, 2 = 16 bit: sign extended abs.w on 68k, unsigned on 68HC11); +Dn after the bytes = read a 32 bit pointer at address + n (pointer tables, can repeat). UseHit = which match to use (1 = first). Offset = added to the final address.");
            sb.AppendLine("The search must give the table's address in every test bin and should be unique (all matches give the same address).");
            sb.AppendLine("Below is the seek generator's log for table \"" + tableName + "\": the test bins, the template table's data, the plans it tried, the code around each reference to the table (address, bytes, instruction, << marks the reference), the best candidate patterns with the address found in each bin, and why candidates failed.");
            sb.AppendLine("Please 1) explain why no reliable seek was found (or whether the found one can be trusted), 2) suggest up to 3 search strings, each on its own line in this format:");
            sb.AppendLine("SEEK: <SearchStr> | UseHit=<n> | Offset=<n>");
            sb.AppendLine("I will test them in all bins and send you the results.");
            sb.AppendLine();
            sb.AppendLine("=== Generator log");
            //Shorten: keep everything except candidates that were not the best so far (and their result lines) and discarded patterns
            string[] lines = log.Replace("\r", "").Split('\n');
            bool keepDetail = true;
            int kept = 0, skipped = 0;
            foreach (string l in lines)
            {
                if (l.StartsWith("  candidate ")) { keepDetail = false; skipped++; continue; }
                if (l.StartsWith("  NEW BEST ")) keepDetail = true;
                else if (l.StartsWith("      bins:") || l.StartsWith("      fail:")) { if (!keepDetail) { skipped++; continue; } }
                else if (l.StartsWith("    discarded ")) { skipped++; continue; }
                else keepDetail = true;
                if (kept >= 900) { skipped++; continue; }
                sb.AppendLine(l);
                kept++;
            }
            if (skipped > 0) sb.AppendLine("(" + skipped.ToString() + " lines of other candidates left out)");
            return sb.ToString();
        }

        //Utilities -> 68HC11: table axes from code (emulates the code from the table load to the lookup)
        private void AddHc11AxisMenu()
        {
            if (utilitiesToolStripMenuItem == null)
                return;
            ToolStripMenuItem mi = new ToolStripMenuItem("68HC11: table axes from code...");
            mi.ToolTipText = "Trace the selected tables (or all) in the code: axis breakpoints, RAM inputs, labels from learned scalings";
            mi.Click += (s, e) => TraceHc11Axes();
            utilitiesToolStripMenuItem.DropDownItems.Add(mi);
        }

        private void TraceHc11Axes()
        {
            try
            {
                if (PCM == null || PCM.buf == null)
                {
                    Logger("Open a bin first");
                    return;
                }
                List<TableData> tds = GetSelectedTableTds();
                if (tds == null || tds.Count < 2)
                    tds = PCM.tableDatas.Where(x => x.Rows * x.Columns > 1).ToList();
                if (tds.Count == 0)
                {
                    Logger("No tables with more than one cell");
                    return;
                }
                byte[] buf = PCM.buf;
                Form prog = new Form { Text = "68HC11 table axes", Width = 460, Height = 140, FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false };
                Label lbl = new Label { Left = 12, Top = 12, Width = 420, Text = "Tracing " + tds.Count + " tables..." };
                ProgressBar bar = new ProgressBar { Left = 12, Top = 36, Width = 420, Maximum = tds.Count };
                Button cancelBtn = new Button { Text = "Cancel", Left = 357, Top = 66, Width = 75 };
                bool cancel = false;
                cancelBtn.Click += (s, e) => { cancel = true; cancelBtn.Enabled = false; };
                prog.Controls.AddRange(new Control[] { lbl, bar, cancelBtn });
                List<Hc11AxisTool.Item> items = null;
                string err = null;
                System.Threading.Thread th = new System.Threading.Thread(() =>
                {
                    try
                    {
                        items = Hc11AxisTool.Trace(buf, tds, (d, n) =>
                        {
                            try { prog.BeginInvoke((Action)(() => { bar.Maximum = n; bar.Value = Math.Min(d, n); lbl.Text = "Tracing tables: " + d + " / " + n; })); } catch { }
                        }, () => cancel, out err);
                    }
                    catch (Exception ex) { err = ex.Message; }
                    try { prog.BeginInvoke((Action)(() => prog.Close())); } catch { }
                });
                th.IsBackground = true;
                prog.Shown += (s, e) => th.Start();
                prog.ShowDialog(this);
                th.Join();
                if (err != null)
                {
                    LoggerBold("68HC11 axes: " + err);
                    return;
                }
                if (items == null || items.Count == 0)
                    return;
                // RAM input scalings: learned from the current axis labels and merged with the file
                string scFile = Hc11AxisTool.ScalingFile(PCM);
                List<Hc11RamInput> scaling = Hc11AxisTool.LoadScaling(scFile);
                int learned = Hc11AxisTool.Learn(items, scaling);
                if (learned > 0 || !File.Exists(scFile))
                    Hc11AxisTool.SaveScaling(scFile, scaling);
                Hc11AxisTool.MakeLabels(items, scaling);
                ShowHc11AxisResults(items, scFile, scaling, learned);
            }
            catch (Exception ex)
            {
                LoggerBold("68HC11 axes: " + ex.Message);
            }
        }

        private void ShowHc11AxisResults(List<Hc11AxisTool.Item> items, string scFile, List<Hc11RamInput> scaling, int learned)
        {
            int traced = items.Count(x => x.Res != null && x.Res.Error == null);
            // Tables where the code gives labels that differ from the current ones (or there are none)
            Func<string, string, bool> wanted = (now, code) => code != null && (string.IsNullOrWhiteSpace(now) ||
                (!now.Trim().ToLower().StartsWith("table:") && !now.Trim().ToLower().StartsWith("guid:") && !Hc11AxisTool.Same(now, code)));
            List<Hc11AxisTool.Item> changes = new List<Hc11AxisTool.Item>();
            string head = learned > 0 ? learned + " RAM input scalings learned from the current axis labels and saved." + Environment.NewLine : "";
            Form f = new Form { Text = "68HC11 table axes: " + traced + " of " + items.Count + " tables traced", Width = 1100, Height = 750, StartPosition = FormStartPosition.CenterParent };
            TextBox txt = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false, Dock = DockStyle.Fill, Font = new System.Drawing.Font("Consolas", 9) };
            FlowLayoutPanel pnl = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 36, FlowDirection = FlowDirection.RightToLeft };
            Button closeBtn = new Button { Text = "Close", Width = 90 };
            Button applyBtn = new Button { Width = 180 };
            Button saveBtn = new Button { Text = "Save report...", Width = 110 };
            Button scBtn = new Button { Text = "Open scaling file", Width = 130 };
            Button dsBtn = new Button { Text = "ALDL datastream...", Width = 150 };
            Button adcBtn = new Button { Text = "A/D sources...", Width = 110 };
            List<Hc11Aldl.Link> aldlLinks = null;
            Action refresh = () =>
            {
                changes = items.Where(x => wanted(x.Td.RowHeaders, x.RowLabels) || wanted(x.Td.ColumnHeaders, x.ColLabels)).ToList();
                applyBtn.Text = "Apply labels (" + changes.Count + " tables)";
                applyBtn.Enabled = changes.Count > 0;
                txt.Text = head + Hc11AxisTool.Report(items, scFile, scaling).Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            };
            refresh();
            closeBtn.Click += (s, e) => f.Close();
            saveBtn.Click += (s, e) =>
            {
                using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Text|*.txt", FileName = "hc11_axes.txt" })
                    if (sfd.ShowDialog(f) == DialogResult.OK) File.WriteAllText(sfd.FileName, txt.Text);
            };
            scBtn.Click += (s, e) => { try { System.Diagnostics.Process.Start(scFile); } catch (Exception ex) { LoggerBold(ex.Message); } };
            // ALDL datastream definition: RAM names, units and scalings from the message lists in the bin
            dsBtn.Click += (s, e) =>
            {
                try
                {
                    string dsFile = AldlLibrary.Select(f, PCM.buf, Path.GetFileName(PCM.FileName), true);
                    if (dsFile != null)
                    {
                        Dictionary<int, Dictionary<int, AldlDsItem>> ds = AldlDs.Parse(dsFile);
                        List<string> log = new List<string>();
                        List<Hc11Aldl.Link> links = Hc11Aldl.Find(PCM.buf, ds, log);
                        aldlLinks = links;
                        int n = Hc11Aldl.Merge(links, scaling);
                        Hc11AxisTool.SaveScaling(scFile, scaling);
                        Hc11AxisTool.MakeLabels(items, scaling);
                        head = "Datastream " + Path.GetFileName(dsFile) + ": " + string.Join("; ", log) + ". " + n + " RAM inputs named." + Environment.NewLine + head;
                        refresh();
                    }
                }
                catch (Exception ex) { LoggerBold("Datastream: " + ex.Message); }
            };
            // RAM variables traced back to the A/D converter inputs
            adcBtn.Click += (s, e) =>
            {
                try
                {
                    Cursor.Current = Cursors.WaitCursor;
                    List<string> log = new List<string>();
                    string rep;
                    Hc11AdcTrace tr = Hc11AdcTrace.ForPcm(PCM.buf, PCM.tableDatas, scaling, aldlLinks, log, out rep);
                    Cursor.Current = Cursors.Default;
                    if (aldlLinks == null)
                        rep = "Tip: load the ALDL datastream first, it names the variables and links the two processors." + Environment.NewLine + rep;
                    Form rf = new Form { Text = "68HC11: RAM variables back to the A/D inputs", Width = 1100, Height = 750, StartPosition = FormStartPosition.CenterParent };
                    TextBox rt = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false, Dock = DockStyle.Fill, Font = new System.Drawing.Font("Consolas", 9), Text = rep.Replace("\r\n", "\n").Replace("\n", Environment.NewLine) };
                    FlowLayoutPanel rp = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 36, FlowDirection = FlowDirection.RightToLeft };
                    Button rClose = new Button { Text = "Close", Width = 90 };
                    Button rSave = new Button { Text = "Save report...", Width = 110 };
                    Button rName = new Button { Text = "Name unnamed RAM inputs", Width = 180 };
                    rClose.Click += (s2, e2) => rf.Close();
                    rSave.Click += (s2, e2) =>
                    {
                        using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Text|*.txt", FileName = "hc11_adc_sources.txt" })
                            if (sfd.ShowDialog(rf) == DialogResult.OK) File.WriteAllText(sfd.FileName, rt.Text);
                    };
                    // RAM inputs of the axes without a name get their A/D origin as the name
                    rName.Click += (s2, e2) =>
                    {
                        int n = 0;
                        foreach (Hc11RamInput ri in scaling.Where(x => string.IsNullOrEmpty(x.Name)))
                        {
                            Hc11RamOrigin v;
                            if (!tr.Vars.TryGetValue((long)ri.Space << 16 | (uint)ri.Addr, out v)) continue;
                            ri.Name = tr.Describe(v);
                            if (string.IsNullOrEmpty(ri.Source)) ri.Source = "A/D trace";
                            n++;
                        }
                        Hc11AxisTool.SaveScaling(scFile, scaling);
                        Hc11AxisTool.MakeLabels(items, scaling);
                        refresh();
                        MessageBox.Show(rf, n + " RAM inputs named from their A/D origin", "A/D sources");
                    };
                    rp.Controls.AddRange(new Control[] { rClose, rSave, rName });
                    rf.Controls.Add(rt);
                    rf.Controls.Add(rp);
                    rf.Show(f);
                }
                catch (Exception ex) { Cursor.Current = Cursors.Default; LoggerBold("A/D sources: " + ex.Message); }
            };
            applyBtn.Click += (s, e) =>
            {
                if (MessageBox.Show(f, "Write the axis labels from the code to " + changes.Count + " tables?\r\nOnly empty or numeric labels are replaced, labels taken from other tables are kept.", "68HC11 table axes", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;
                int n = 0;
                foreach (Hc11AxisTool.Item it in changes)
                {
                    if (wanted(it.Td.RowHeaders, it.RowLabels)) { it.Td.RowHeaders = it.RowLabels; n++; }
                    if (wanted(it.Td.ColumnHeaders, it.ColLabels)) { it.Td.ColumnHeaders = it.ColLabels; n++; }
                }
                Logger("68HC11 axes: " + n + " axis labels written. Save the table list to keep them.");
                refresh();
            };
            pnl.Controls.AddRange(new Control[] { closeBtn, applyBtn, saveBtn, scBtn, dsBtn, adcBtn });
            f.Controls.Add(txt);
            f.Controls.Add(pnl);
            f.Show(this);
        }

        //Table list right click menu: Copy for AI (explain / check / compare the selected tables)
        private void AddAiMenu()
        {
            if (contextMenuStrip1 == null)
                return;
            ToolStripMenuItem ai = new ToolStripMenuItem("Copy for AI");
            ToolStripMenuItem explain = new ToolStripMenuItem("Explain table");
            ToolStripMenuItem check = new ToolStripMenuItem("Check table values");
            ToolStripMenuItem compare = new ToolStripMenuItem("Compare with compare file");
            explain.ToolTipText = "Copy the selected tables with a question to the clipboard, paste into an AI chat";
            check.ToolTipText = explain.ToolTipText;
            compare.ToolTipText = "Copy the selected tables and the same tables from the compare file. Tip: Find differences first, then select all tables in the list";
            explain.Click += (s, e) => CopyTablesForAi(0);
            check.Click += (s, e) => CopyTablesForAi(1);
            compare.Click += (s, e) => CopyTablesForAi(2);
            ai.DropDownItems.Add(explain);
            ai.DropDownItems.Add(check);
            ai.DropDownItems.Add(compare);
            ai.DropDownOpening += (s, e) =>
            {
                PcmFile cmp = AiComparePcm();
                compare.Enabled = cmp != null;
                compare.Text = cmp == null ? "Compare with compare file (no compare file loaded)" : "Compare with " + Path.GetFileName(cmp.FileName);
            };
            int ind = contextMenuStrip1.Items.IndexOf(showHistogramToolStripMenuItem);
            if (ind < 0)
                contextMenuStrip1.Items.Add(ai);
            else
                contextMenuStrip1.Items.Insert(ind + 1, ai);
            AddHc11AxisMenu();
        }

        //Selected compare file, or the first other loaded file
        private PcmFile AiComparePcm()
        {
            int i = string.IsNullOrEmpty(selectedCompareBin) ? -1 : FileLetters.IndexOf(selectedCompareBin);
            if (i >= 0 && i < LoadedPcms.Count && LoadedPcms[i] != PCM && LoadedPcms[i].FileName != PCM.FileName)
                return LoadedPcms[i];
            return LoadedPcms.FirstOrDefault(x => x != PCM && x.FileName != PCM.FileName);
        }

        //mode: 0 = explain, 1 = check, 2 = compare with compare file
        private void CopyTablesForAi(int mode)
        {
            try
            {
                List<TableData> tds = GetSelectedTableTds();
                if (tds == null || tds.Count == 0)
                {
                    Logger("Select a table");
                    return;
                }
                string txt;
                if (mode == 2)
                {
                    PcmFile cmp = AiComparePcm();
                    if (cmp == null)
                    {
                        Logger("Open a compare file first");
                        return;
                    }
                    Cursor.Current = Cursors.WaitCursor;
                    txt = AiExport.ComparePrompt(tds, PCM, cmp);
                    Cursor.Current = Cursors.Default;
                }
                else
                    txt = AiExport.TablesPrompt(tds, PCM, mode == 1);
                Clipboard.SetText(txt);
                Logger("Copied " + tds.Count.ToString() + " table" + (tds.Count > 1 ? "s" : "") + " for AI (" + txt.Length.ToString() + " chars): paste into an AI chat");
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                LoggerBold("Copy for AI: " + ex.Message);
            }
        }

        private static string SeekBaseName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            int p = name.LastIndexOf(" *");
            if (p > 0 && name.EndsWith("%")) return name.Substring(0, p);
            return name;
        }

        private void detectCPUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string fName = SelectFile();
                if (string.IsNullOrEmpty(fName)) return;
                Logger("Detecting CPU type...");
                byte[] buf = File.ReadAllBytes(fName);
                List<CpuGuess> cpu = CpuDetector.Identify(buf);
                CpuIdentifyForm.ShowResult(this, cpu, buf, fName);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, frmTuner , line " + line + ": " + ex.Message);
            }
        }
    }
}

