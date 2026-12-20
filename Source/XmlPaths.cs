using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using static Helpers;

/// <summary>
/// Locates files in the XML folder by name, regardless of which subfolder they are in.
///
/// Layout:
///   XML\Platforms\&lt;family&gt;\   segment configs, -platform.xml, TableSeek-*.xml, SegmentSeek-*.xml
///   XML\Common\                 shared databases (autodetect, OBD2Codes, PidDescriptions...)
///   XML\Reference\              stockcvn.xml, Reference-CVN.xml, addresses-*.xml
///   XML\TunerColumns\           Columns-*.xml
///   XML\                        anything else (user files, lastfolders.xml) - still works as before
///
/// Lookup is case-insensitive (also helps Mono/Linux, where e.g. "tableseek-e38.xml" != "TableSeek-e38.xml").
///
/// If the same name exists in several folders, the copy is chosen in this order:
///   1. the file's preferred folder (Common for autodetect.xml etc, Reference for stockcvn.xml, TunerColumns for Columns-*.xml)
///   2. folder of the related file (nearFile, e.g. the segment config => Platforms\&lt;family&gt;)
///   3. Common, Platforms, Reference, TunerColumns
///   4. other subfolders, alphabetically
///   5. XML root (last: when an old installation is updated by unzipping the new package over it,
///      the stale root copies must not shadow the new files)
/// </summary>
public static class XmlPaths
{
    public static string Root { get { return Path.Combine(Application.StartupPath, "XML"); } }
    public static string PlatformsDir { get { return Path.Combine(Root, "Platforms"); } }
    public static string CommonDir { get { return Path.Combine(Root, "Common"); } }
    public static string ReferenceDir { get { return Path.Combine(Root, "Reference"); } }
    public static string TunerColumnsDir { get { return Path.Combine(Root, "TunerColumns"); } }
    public static string ObsoleteDir { get { return Path.Combine(Root, "_obsolete"); } }

    //Default folder for files that do not exist yet (= where they will be created)
    private static readonly HashSet<string> CommonNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "autodetect.xml", "CANModules.xml", "devicenames.xml", "DtcSearch.xml", "functionnames.xml",
        "OBD2Codes.xml", "PidDescriptions.xml", "pidlist.xml", "PidSearch.xml", "units.xml", "UnitSystems.xml", "XdfPlugins.xml",
        "filetypes.xml", "realtimecontrol.xml", "ExtraOffsetButtons.xml", "2byte-keys.txt",
        "wbinit.txt", "wbinit.txt.example"
    };
    private static readonly HashSet<string> ReferenceNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "stockcvn.xml", "Reference-CVN.xml"
    };

    //Search order of known subfolders after the preferred folder (see class summary)
    private static readonly string[] FolderOrder = new string[] { "Common", "Platforms", "Reference", "TunerColumns" };

    //File name => best copy (without nearFile)
    private static Dictionary<string, string> index = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    //File name => all copies, best first. Only names with more than one copy
    private static Dictionary<string, List<string>> copies = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
    private static List<string> rootDuplicates = new List<string>();
    private static DateTime lastRebuild = DateTime.MinValue;
    private static readonly object locker = new object();

    /// <summary>Files in XML root which are shadowed by a file with the same name in a subfolder</summary>
    public static List<string> RootDuplicates { get { lock (locker) { return new List<string>(rootDuplicates); } } }

    /// <summary>Scan XML folder tree. Called at startup and automatically when a file is not found.</summary>
    public static void Rebuild()
    {
        lock (locker)
        {
            Dictionary<string, List<string>> all = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            Action<string> add = f =>
            {
                string name = Path.GetFileName(f);
                List<string> l;
                if (!all.TryGetValue(name, out l))
                {
                    l = new List<string>();
                    all.Add(name, l);
                }
                l.Add(f);
            };
            if (Directory.Exists(Root))
            {
                foreach (string dir in Directory.GetDirectories(Root))
                {
                    string dName = Path.GetFileName(dir);
                    if (dName.StartsWith("_") || dName.StartsWith("."))     //_obsolete, _archive, .git ...
                        continue;
                    foreach (string f in Directory.GetFiles(dir, "*.*", SearchOption.AllDirectories))
                        add(f);
                }
                foreach (string f in Directory.GetFiles(Root))
                    add(f);
            }

            Dictionary<string, string> newIndex = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, List<string>> newCopies = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            List<string> dups = new List<string>();
            foreach (KeyValuePair<string, List<string>> kv in all)
            {
                List<string> sorted = SortCopies(kv.Key, kv.Value, null);
                newIndex.Add(kv.Key, sorted[0]);
                if (sorted.Count > 1)
                {
                    newCopies.Add(kv.Key, sorted);
                    Debug.WriteLine("XmlPaths: " + kv.Key + " in " + sorted.Count + " folders, using " + sorted[0]);
                    //Root copy shadowed by a subfolder copy = leftover from older installation
                    foreach (string f in sorted.Skip(1))
                        if (IsInRoot(f))
                            dups.Add(f);
                }
            }
            index = newIndex;
            copies = newCopies;
            rootDuplicates = dups;
            lastRebuild = DateTime.Now;
        }
    }

    /// <summary>
    /// Full path of an XML-folder file. Returns the existing file if found anywhere in the XML tree,
    /// otherwise the path where the file should be created.
    /// </summary>
    /// <param name="fileName">File name ("e38.xml"), relative path ("Platforms\E38\e38.xml") or full path</param>
    /// <param name="nearFile">Optional: a related file (e.g. segment config). New files are created in its folder.</param>
    public static string Get(string fileName, string nearFile = null)
    {
        if (string.IsNullOrEmpty(fileName))
            return fileName;
        fileName = fileName.Trim().Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
        if (Path.IsPathRooted(fileName))
            return fileName;
        if (fileName.IndexOf(Path.DirectorySeparatorChar) >= 0)
        {
            string rel = Path.Combine(Root, fileName);
            if (File.Exists(rel))
                return rel;
            fileName = Path.GetFileName(fileName);
        }

        string found = Lookup(fileName, nearFile);
        if (found != null)
            return found;

        //Not in index: maybe created after last scan (by another program / user)
        if ((DateTime.Now - lastRebuild).TotalSeconds > 2)
        {
            Rebuild();
            found = Lookup(fileName, nearFile);
            if (found != null)
                return found;
        }
        string folder = DefaultFolder(fileName, nearFile);
        try
        {
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);      //Caller may write the file (Common, Reference...)
        }
        catch { }
        return Path.Combine(folder, fileName);
    }

    /// <summary>All indexed files matching a wildcard pattern, e.g. "TableSeek-*.xml"</summary>
    public static List<string> FindFiles(string pattern)
    {
        Rebuild();
        string regex = "^" + System.Text.RegularExpressions.Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$";
        System.Text.RegularExpressions.Regex re = new System.Text.RegularExpressions.Regex(regex, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        lock (locker)
        {
            return index.Where(kv => re.IsMatch(kv.Key)).Select(kv => kv.Value).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        }
    }

    /// <summary>Preferred folder of a file by its name (Common, Reference, TunerColumns), or null if it has none</summary>
    public static string PreferredFolder(string fileName)
    {
        string name = Path.GetFileName(fileName);
        if (CommonNames.Contains(name))
            return CommonDir;
        if (ReferenceNames.Contains(name) || name.StartsWith("addresses-", StringComparison.OrdinalIgnoreCase))
            return ReferenceDir;
        if (name.StartsWith("Columns-", StringComparison.OrdinalIgnoreCase))
            return TunerColumnsDir;
        return null;
    }

    /// <summary>Folder where a not-yet-existing file is created</summary>
    public static string DefaultFolder(string fileName, string nearFile = null)
    {
        string pref = PreferredFolder(fileName);
        if (pref != null)
            return pref;
        if (!string.IsNullOrEmpty(nearFile) && Path.IsPathRooted(nearFile))
        {
            string dir = Path.GetDirectoryName(nearFile);
            if (Directory.Exists(dir))
                return dir;
        }
        return Root;
    }

    /// <summary>All copies of a file name in the XML tree, best first (see class summary for the order)</summary>
    public static List<string> AllCopies(string fileName, string nearFile = null)
    {
        string name = Path.GetFileName(fileName);
        lock (locker)
        {
            List<string> l;
            if (copies.TryGetValue(name, out l))
                return SortCopies(name, l, nearFile);
            string p;
            if (index.TryGetValue(name, out p))
                return new List<string> { p };
        }
        return new List<string>();
    }

    private static string Lookup(string fileName, string nearFile = null)
    {
        lock (locker)
        {
            List<string> l;
            if (copies.TryGetValue(fileName, out l))
            {
                //Several copies: nearFile may change the order
                foreach (string c in SortCopies(fileName, l, nearFile))
                    if (File.Exists(c))
                        return c;
                return null;
            }
            string p;
            if (index.TryGetValue(fileName, out p) && File.Exists(p))
                return p;
        }
        return null;
    }

    private static List<string> SortCopies(string fileName, List<string> files, string nearFile)
    {
        if (files.Count < 2)
            return new List<string>(files);
        string pref = PreferredFolder(fileName);
        string near = null;
        if (!string.IsNullOrEmpty(nearFile) && Path.IsPathRooted(nearFile))
            near = Path.GetDirectoryName(nearFile);
        return files.OrderBy(f => Rank(f, pref, near)).ThenBy(f => f, StringComparer.OrdinalIgnoreCase).ToList();
    }

    //Smaller = better. See class summary.
    private static int Rank(string path, string preferredDir, string nearDir)
    {
        string dir = Path.GetDirectoryName(path);
        if (preferredDir != null && SameDir(dir, preferredDir))
            return 0;
        if (nearDir != null && SameDir(dir, nearDir))
            return 1;
        string top = TopFolder(path);
        if (top.Length == 0)
            return 1000;        //XML root: last
        for (int i = 0; i < FolderOrder.Length; i++)
            if (string.Equals(FolderOrder[i], top, StringComparison.OrdinalIgnoreCase))
                return 10 + i;
        return 100;             //Other subfolders, alphabetically (ThenBy)
    }

    private static bool SameDir(string a, string b)
    {
        return string.Equals(Path.GetFullPath(a).TrimEnd(Path.DirectorySeparatorChar), Path.GetFullPath(b).TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase);
    }

    //First folder under XML root ("Common", "Platforms"...), or "" for files directly in XML root
    private static string TopFolder(string path)
    {
        string root = Path.GetFullPath(Root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        string full = Path.GetFullPath(path);
        if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            return "";
        string rel = full.Substring(root.Length);
        int sep = rel.IndexOf(Path.DirectorySeparatorChar);
        return sep < 0 ? "" : rel.Substring(0, sep);
    }

    private static bool IsInRoot(string path)
    {
        return TopFolder(path).Length == 0;
    }

    /// <summary>
    /// Root files shadowed by subfolder files are leftovers from an older installation.
    /// Move them to XML\_obsolete (never deleted). Mode: 0 = ask, 1 = always, 2 = never.
    /// </summary>
    public static void CleanupRootDuplicates(int mode, Action<int> saveMode)
    {
        List<string> dups = RootDuplicates;
        if (dups.Count == 0 || mode == 2)
            return;
        if (mode == 0)
        {
            string msg = "XML folder has " + dups.Count + " old file(s) which are replaced by files in subfolders:" + Environment.NewLine +
                string.Join(", ", dups.Take(10).Select(Path.GetFileName)) + (dups.Count > 10 ? ", ..." : "") + Environment.NewLine + Environment.NewLine +
                "Move them to XML\\_obsolete?" + Environment.NewLine + Environment.NewLine +
                "Yes = move now,  No = not now,  Cancel = never ask again";
            DialogResult dr = MessageBox.Show(msg, "XML folder cleanup", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (dr == DialogResult.Cancel)
            {
                saveMode(2);
                return;
            }
            if (dr != DialogResult.Yes)
                return;
        }
        string target = Path.Combine(ObsoleteDir, DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(target);
        int moved = 0;
        foreach (string f in dups)
        {
            try
            {
                File.Move(f, Path.Combine(target, Path.GetFileName(f)));
                moved++;
            }
            catch (Exception ex)
            {
                LoggerBold("Cannot move " + f + ": " + ex.Message);
            }
        }
        Logger("Moved " + moved + " obsolete XML file(s) to " + target);
        Rebuild();
    }
}
