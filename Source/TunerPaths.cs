using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using UniversalPatcher;
using static Helpers;
using static Upatcher;

/// <summary>
/// Tuner folder helpers. Tuner files are grouped by platform family:
///   Tuner\&lt;family&gt;\OS.upx   (.upx = default, .xml still accepted)
/// where &lt;family&gt; is the folder of the segment config under XML\Platforms (e.g. XML\Platforms\P01-P59 => Tuner\P01-P59).
/// Files directly in Tuner\ and in any other subfolder still work as before.
/// Search order: family folder, Tuner root, other subfolders. Folders starting with "_", "." or "~" are skipped (_archive).
/// </summary>
public static class TunerPaths
{
    public static string Root { get { return Path.Combine(Application.StartupPath, "Tuner"); } }

    /// <summary>Default extension for tuner (tablelist) files. Content is XML.</summary>
    public const string Ext = ".upx";
    /// <summary>Older tuner files, still loaded</summary>
    public const string LegacyExt = ".xml";
    /// <summary>Search patterns for tuner files, default first</summary>
    public static readonly string[] Patterns = new string[] { "*" + Ext, "*" + LegacyExt };

    /// <summary>True if file has tuner file extension (.upx or .xml)</summary>
    public static bool IsTunerFile(string path)
    {
        if (string.IsNullOrEmpty(path))
            return false;
        string e = Path.GetExtension(path);
        return e.Equals(Ext, StringComparison.OrdinalIgnoreCase) || e.Equals(LegacyExt, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Name without .upx/.xml extension (other extensions are kept)</summary>
    public static string BaseName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;
        string e = Path.GetExtension(name);
        if (e.Length == 0 || IsTunerFile(name))
            return name.Substring(0, name.Length - e.Length);
        return name;
    }

    /// <summary>Tuner file with given name (base name or with .upx/.xml), .upx preferred</summary>
    public static FileInfo FindIn(IEnumerable<FileInfo> files, string name)
    {
        if (files == null || string.IsNullOrEmpty(name))
            return null;
        name = Path.GetFileName(name);
        if (IsTunerFile(name) || Path.GetExtension(name).Length == 0)
        {
            string b = BaseName(name);
            FileInfo fi = files.FirstOrDefault(x => string.Equals(x.Name, b + Ext, StringComparison.OrdinalIgnoreCase));
            if (fi == null)
                fi = files.FirstOrDefault(x => string.Equals(x.Name, b + LegacyExt, StringComparison.OrdinalIgnoreCase));
            return fi;
        }
        return files.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Existing path, or same path with the other tuner extension (.upx &lt;=&gt; .xml), or null</summary>
    public static string ExistingAlt(string path)
    {
        if (string.IsNullOrEmpty(path))
            return null;
        if (File.Exists(path))
            return path;
        if (!IsTunerFile(path))
            return null;
        string alt = Path.ChangeExtension(path, Path.GetExtension(path).Equals(Ext, StringComparison.OrdinalIgnoreCase) ? LegacyExt : Ext);
        return File.Exists(alt) ? alt : null;
    }

    /// <summary>All tuner files (.upx and .xml) in folder</summary>
    public static List<string> GetTunerFiles(string folder, SearchOption option = SearchOption.TopDirectoryOnly)
    {
        List<string> result = new List<string>();
        if (!Directory.Exists(folder))
            return result;
        foreach (string pat in Patterns)
            result.AddRange(Directory.GetFiles(folder, pat, option).Where(IsTunerFile));   //"*.xml" would also match "*.xmlx"
        return result;
    }

    private static HashSet<string> askedThisSession = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Platform family of the loaded bin, or null if its segment config is not under XML\Platforms</summary>
    public static string FamilyOf(PcmFile pcm)
    {
        if (pcm == null)
            return null;
        string cfg = pcm.configFileFullName;
        if (string.IsNullOrEmpty(cfg) || !Path.IsPathRooted(cfg))
            cfg = pcm.segmentFile;
        if (string.IsNullOrEmpty(cfg) || !Path.IsPathRooted(cfg))
            return null;
        string platforms = Path.GetFullPath(XmlPaths.PlatformsDir).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        string full = Path.GetFullPath(cfg);
        if (!full.StartsWith(platforms, StringComparison.OrdinalIgnoreCase))
            return null;
        string rel = full.Substring(platforms.Length);
        int sep = rel.IndexOf(Path.DirectorySeparatorChar);
        if (sep <= 0)
            return null;
        return rel.Substring(0, sep);
    }

    /// <summary>Folder for new tuner files of this bin: Tuner\&lt;family&gt; or Tuner</summary>
    public static string FamilyFolder(PcmFile pcm)
    {
        string fam = FamilyOf(pcm);
        return string.IsNullOrEmpty(fam) ? Root : Path.Combine(Root, fam);
    }

    private static bool SkipDir(string dirName)
    {
        return dirName.StartsWith("_") || dirName.StartsWith(".") || dirName.StartsWith("~");
    }

    /// <summary>All files in Tuner tree: family folder first, then root, then other subfolders</summary>
    public static List<FileInfo> AllFiles(PcmFile pcm)
    {
        List<FileInfo> result = new List<FileInfo>();
        DirectoryInfo d = new DirectoryInfo(Root);
        if (!d.Exists)
            return result;
        string fam = FamilyOf(pcm);
        DirectoryInfo famDir = null;
        if (!string.IsNullOrEmpty(fam))
        {
            famDir = new DirectoryInfo(Path.Combine(Root, fam));
            if (famDir.Exists)
                result.AddRange(famDir.GetFiles("*.*", SearchOption.AllDirectories));
            else
                famDir = null;
        }
        result.AddRange(d.GetFiles("*.*"));
        foreach (DirectoryInfo di in d.GetDirectories().OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase))
        {
            if (SkipDir(di.Name))
                continue;
            if (famDir != null && string.Equals(di.FullName, famDir.FullName, StringComparison.OrdinalIgnoreCase))
                continue;
            result.AddRange(di.GetFiles("*.*", SearchOption.AllDirectories));
        }
        return result;
    }

    /// <summary>
    /// Existing tuner file by name (family folder preferred), or the path where it should be created
    /// (Tuner\&lt;family&gt;\name). Folder is created if needed.
    /// Name may be given with .upx, .xml or without extension: existing .upx is preferred, then .xml,
    /// new files get .upx.
    /// </summary>
    public static string Get(string fileName, PcmFile pcm = null)
    {
        if (string.IsNullOrEmpty(fileName))
            return fileName;
        if (Path.IsPathRooted(fileName))
            return fileName;
        string name = Path.GetFileName(fileName);
        FileInfo fi = FindIn(AllFiles(pcm), name);
        if (fi != null)
            return fi.FullName;
        if (IsTunerFile(name) || Path.GetExtension(name).Length == 0)
            name = BaseName(name) + Ext;
        string folder = FamilyFolder(pcm);
        try
        {
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);
        }
        catch { }
        return Path.Combine(folder, name);
    }

    /// <summary>
    /// Tuner files of this OS lying directly in Tuner root (OS.upx/.xml, OS-*, OS_*, config-def)
    /// are offered to be moved to Tuner\&lt;family&gt;. Mode: 0 = ask, 1 = always, 2 = never.
    /// </summary>
    public static void OfferMoveToFamily(PcmFile pcm, int mode, Action<int> saveMode)
    {
        try
        {
            if (pcm == null || mode == 2)
                return;
            string fam = FamilyOf(pcm);
            if (string.IsNullOrEmpty(fam) || !Directory.Exists(Root))
                return;
            string os = pcm.OS;
            if (string.IsNullOrEmpty(os) || os == "Unknown")
                return;
            List<string> files = new List<string>();
            foreach (string f in GetTunerFiles(Root))
            {
                string n = Path.GetFileNameWithoutExtension(f);
                if (n.Equals(os, StringComparison.OrdinalIgnoreCase) ||
                    n.StartsWith(os + "-", StringComparison.OrdinalIgnoreCase) ||
                    n.StartsWith(os + "_", StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrEmpty(pcm.configFile) && n.Equals(pcm.configFile + "-def", StringComparison.OrdinalIgnoreCase)))
                    files.Add(f);
            }
            if (files.Count == 0)
                return;
            string targetDir = Path.Combine(Root, fam);
            if (mode == 0)
            {
                if (askedThisSession.Contains(os))
                    return;
                askedThisSession.Add(os);
                string msg = "Tuner files for OS " + os + " are in Tuner root:" + Environment.NewLine +
                    string.Join(Environment.NewLine, files.Take(12).Select(Path.GetFileName)) + (files.Count > 12 ? Environment.NewLine + "..." : "") +
                    Environment.NewLine + Environment.NewLine + "Move them to Tuner\\" + fam + "?" + Environment.NewLine + Environment.NewLine +
                    "Yes = move,  No = not now,  Cancel = never ask again";
                DialogResult dr = MessageBox.Show(msg, "Organize Tuner folder", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Cancel)
                {
                    saveMode(2);
                    return;
                }
                if (dr != DialogResult.Yes)
                    return;
            }
            Directory.CreateDirectory(targetDir);
            int moved = 0;
            foreach (string f in files)
            {
                string target = Path.Combine(targetDir, Path.GetFileName(f));
                if (File.Exists(target))
                {
                    LoggerBold("Not moved, already exists: " + target);
                    continue;
                }
                File.Move(f, target);
                moved++;
            }
            if (moved > 0)
                Logger("Moved " + moved + " tuner file(s) to " + targetDir);
        }
        catch (Exception ex)
        {
            LoggerBold("TunerPaths: " + ex.Message);
        }
    }
}
