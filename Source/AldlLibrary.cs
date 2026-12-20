// ALDL datastream library: the .DS definition files copied to XML\ALDL with an index (title, engine usage from the
// file and from INDEX.DOC, baud rate, message id, words per message). For a loaded 68HC11 bin the message lists in
// the bin are compared with every datastream to suggest the right one
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Serialization;
using static LoggerUtils;

namespace UniversalPatcher
{
    public class AldlStreamInfo
    {
        public string Id = "";              // File name without extension (A274)
        public string File = "";            // File name in the library folder
        public string Title = "";
        public string Usage = "";           // Engine usage lines, joined with " | "
        public string Module;               // Module of the datastream (ENGINE, BCM, BOSCH ABS...); null = index built before this field
        public int Baud;
        public int MessageId = -1;          // ALDL message id ($F4), -1 = not given
        public string Words = "";           // "message:words" pairs: 0:60,1:46
        [XmlIgnore] public int Score;       // Match with the loaded bin
        [XmlIgnore] public string ScoreText = "";

        public Dictionary<int, int> WordCounts()
        {
            Dictionary<int, int> d = new Dictionary<int, int>();
            foreach (string p in Words.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] kv = p.Split(':');
                int k, v;
                if (kv.Length == 2 && int.TryParse(kv[0], out k) && int.TryParse(kv[1], out v)) d[k] = v;
            }
            return d;
        }
    }

    // Engine usage text of a datastream split into columns: first usage line, engine RPO codes (L05, LB9, LT1),
    // engine sizes, model years and the rest (car lines, VIN codes, notes)
    public class AldlUsageParts
    {
        public string First = "", Engines = "", Sizes = "", Years = "", Other = "";

        private static readonly Regex RxEngine = new Regex(@"(?<![A-Z0-9])(L(?=[A-Z0-9]?[0-9])[A-Z0-9]{2})(?![A-Z0-9])|\((L[A-Z]{2})\)", RegexOptions.IgnoreCase);
        private static readonly Regex RxSize = new Regex(@"(?<![0-9.])([1-9]\.[0-9])\s*L?(?![0-9A-Z])", RegexOptions.IgnoreCase);
        private static readonly Regex RxYear4 = new Regex(@"(?<![0-9])(19[789][0-9]|200[0-9])(?![0-9])");
        private static readonly Regex RxYearRange = new Regex(@"(?<![0-9.,])([789][0-9])\s*-\s*([789][0-9])(?![0-9.])");
        private static readonly Regex RxYear2 = new Regex(@"(?<![0-9.$/A-Z])([789][0-9])(?![0-9.A-Z/%])", RegexOptions.IgnoreCase);

        public static AldlUsageParts Parse(string usage)
        {
            AldlUsageParts p = new AldlUsageParts();
            // Headings ("BCM USAGE:", "CAR LINE") are not usage; a heading in front of the text is removed
            string[] lines = (usage ?? "").Split(new[] { " | " }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => Regex.Replace(x, @"^\s*#*\s*(([A-Z]+\s+)?USAGE|CAR\s+LINE)\s*:\s*", "", RegexOptions.IgnoreCase).Trim())
                .Where(x => x.Length > 0 && !Regex.IsMatch(x, @"^([A-Z]+\s+)?USAGE\s*:?$|^CAR\s+LINE\s*:?$", RegexOptions.IgnoreCase))
                .ToArray();
            if (lines.Length == 0) return p;
            p.First = lines[0].Trim();
            List<string> engines = new List<string>(), sizes = new List<string>(), other = new List<string>();
            SortedSet<int> years = new SortedSet<int>();
            foreach (string l0 in lines)
            {
                // VIN codes first, so "VIN = 2" is not read as a year or engine
                string l = Regex.Replace(l0, @"VIN\s*=\s*([A-Z0-9])", "VIN=$1", RegexOptions.IgnoreCase);
                string rest = RxEngine.Replace(l, m =>
                {
                    string c = (m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value).ToUpper();
                    if (!engines.Contains(c)) engines.Add(c);
                    return " ";
                });
                rest = RxSize.Replace(rest, m =>
                {
                    string c = m.Groups[1].Value + "L";
                    if (!sizes.Contains(c)) sizes.Add(c);
                    return " ";
                });
                rest = RxYear4.Replace(rest, m => { years.Add(int.Parse(m.Value)); return " "; });
                rest = RxYearRange.Replace(rest, m =>
                {
                    int a = int.Parse(m.Groups[1].Value), b = int.Parse(m.Groups[2].Value);
                    if (b < a || b - a > 15) return m.Value;
                    for (int y = a; y <= b; y++) years.Add(1900 + y);
                    return " ";
                });
                // Two digit years only on lines that look like a year list (outside "VIN=x" and car line codes)
                rest = RxYear2.Replace(rest, m => { years.Add(1900 + int.Parse(m.Groups[1].Value)); return " "; });
                rest = Regex.Replace(rest, @"\(\s*\)|\(\s*-?\s*\)", " ");
                rest = Regex.Replace(rest, @"^[\s\-,*:;.]+|[\s\-,*:;]+$", "");
                rest = Regex.Replace(rest, @"\s*,\s*(,\s*)+", ", ");
                rest = Regex.Replace(rest, @"(\s+-)+\s+", " - ");
                rest = Regex.Replace(rest, @"\s+", " ").Trim();
                if (rest.Length > 0 && !other.Contains(rest)) other.Add(rest);
            }
            p.Engines = string.Join(", ", engines.ToArray());
            p.Sizes = string.Join(", ", sizes.ToArray());
            p.Years = YearText(years);
            p.Other = string.Join(" | ", other.ToArray());
            return p;
        }

        // 1986, 1987, 1988, 1990 -> 1986-1988, 1990
        private static string YearText(SortedSet<int> years)
        {
            List<string> parts = new List<string>();
            int[] y = years.ToArray();
            for (int i = 0; i < y.Length; )
            {
                int j = i;
                while (j + 1 < y.Length && y[j + 1] == y[j] + 1) j++;
                parts.Add(j > i ? y[i] + "-" + y[j] : y[i].ToString());
                i = j + 1;
            }
            return string.Join(", ", parts.ToArray());
        }
    }

    public static class AldlLibrary
    {
        public static string Folder { get { return Path.Combine(System.Windows.Forms.Application.StartupPath, "XML", "ALDL"); } }
        public static string IndexFile { get { return Path.Combine(Folder, "AldlStreams.xml"); } }

        public static List<AldlStreamInfo> Load()
        {
            try
            {
                if (!System.IO.File.Exists(IndexFile)) return new List<AldlStreamInfo>();
                List<AldlStreamInfo> l;
                using (FileStream fs = new FileStream(IndexFile, FileMode.Open, FileAccess.Read))
                    l = (List<AldlStreamInfo>)new XmlSerializer(typeof(List<AldlStreamInfo>)).Deserialize(fs);
                if (l.Count > 0 && l.All(x => x.Module == null))
                {
                    // Index from an older version: build it again from the library folder (adds the module)
                    List<AldlStreamInfo> nl = Build(Folder, new List<string>());
                    if (nl.Count > 0) { Save(nl); l = nl; }
                }
                return l;
            }
            catch { return new List<AldlStreamInfo>(); }
        }

        public static void Save(List<AldlStreamInfo> l)
        {
            Directory.CreateDirectory(Folder);
            using (FileStream fs = new FileStream(IndexFile, FileMode.Create))
                new XmlSerializer(typeof(List<AldlStreamInfo>)).Serialize(fs, l.OrderBy(x => x.Id).ToList());
        }

        // Copies the .DS files (and INDEX.DOC) of a folder to the library and rebuilds the index. Returns the count
        public static int Import(string folder, List<string> log)
        {
            Directory.CreateDirectory(Folder);
            int n = 0;
            foreach (string f in Directory.GetFiles(folder))
            {
                string ext = Path.GetExtension(f).ToUpper();
                string name = Path.GetFileName(f);
                if (ext == ".DS" || name.ToUpper() == "INDEX.DOC")
                {
                    System.IO.File.Copy(f, Path.Combine(Folder, name), true);
                    if (ext == ".DS") n++;
                }
            }
            List<AldlStreamInfo> l = Build(Folder, log);
            Save(l);
            log.Add(n + " datastream files copied to " + Folder + ", " + l.Count + " in the index");
            return n;
        }

        public static List<AldlStreamInfo> Build(string folder, List<string> log)
        {
            Dictionary<string, string> modules;
            Dictionary<string, List<string>> index = ReadIndexDoc(Path.Combine(folder, "INDEX.DOC"), out modules);
            List<AldlStreamInfo> res = new List<AldlStreamInfo>();
            foreach (string f in Directory.GetFiles(folder, "*.DS"))
            {
                try
                {
                    string[] lines = System.IO.File.ReadAllLines(f, Encoding.GetEncoding(1252)).Select(AldlDs.CleanText).ToArray();
                    AldlStreamInfo s = new AldlStreamInfo { Id = Path.GetFileNameWithoutExtension(f).ToUpper(), File = Path.GetFileName(f) };
                    List<string> usage = new List<string>();
                    bool inUsage = false;
                    foreach (string raw in lines.Take(120))
                    {
                        string line = raw.Trim();
                        string up = line.ToUpper();
                        if (s.Title.Length == 0 && up.Contains("DATA STREAM") && up.Contains("SPECIFICATION")) s.Title = Regex.Replace(line, @"\s+", " ");
                        if (Regex.IsMatch(up, @"ENGINE\s+USAGE|VEHICLE\s+USAGE|USAGE\s*:")) { inUsage = true; continue; }
                        if (inUsage)
                        {
                            if (up.Contains("DATA PIN") || up.Contains("BAUD") || up.StartsWith("..PAGE") || up.StartsWith("MODE")) inUsage = false;
                            else if (line.Length > 0) usage.Add(Regex.Replace(line.TrimStart('*').Trim(), @"\s+", " "));
                        }
                        Match b = Regex.Match(up, @"BAUD RATE\s*:?\s*(\d+)");
                        if (b.Success && s.Baud == 0) s.Baud = int.Parse(b.Groups[1].Value);
                    }
                    foreach (string raw in lines)
                    {
                        Match mi = Regex.Match(raw.ToUpper(), @"MESSAGE ID\s*=\s*\$([0-9A-F]{2})");
                        if (mi.Success) { s.MessageId = Convert.ToInt32(mi.Groups[1].Value, 16); break; }
                    }
                    List<string> idx;
                    if (index.TryGetValue(s.Id, out idx))
                        foreach (string u in idx) if (!usage.Any(x => Similar(x, u))) usage.Add(u);
                    s.Usage = string.Join(" | ", usage.Distinct().Take(12));
                    string mod;
                    s.Module = modules.TryGetValue(s.Id, out mod) && mod.Length > 0 ? mod : DsModule(lines);
                    Dictionary<int, Dictionary<int, AldlDsItem>> msgs = AldlDs.ParseLines(lines);
                    Dictionary<int, int> wc = msgs.ToDictionary(kv => kv.Key, kv => kv.Value.Keys.Max());
                    // Exact counts when given: response "MESSAGE LENGTH = $xx" after "MESSAGE NUMBER = $nn" (words = xx - $56),
                    // or "NUMBER OF DATA WORDS - n" next to the message heading
                    int num = -1, headMsg = -1, lastCount = 0;
                    foreach (string raw in lines)
                    {
                        string up = raw.ToUpper();
                        Match mn = Regex.Match(up, @"MESSAGE NUMBER\s*=\s*\$([0-9A-F]{2})");
                        if (mn.Success) { num = Convert.ToInt32(mn.Groups[1].Value, 16); continue; }
                        Match ml = Regex.Match(up, @"MESSAGE LENGTH\s*=\s*\$([0-9A-F]{2})");
                        if (ml.Success && num >= 0)
                        {
                            int len = Convert.ToInt32(ml.Groups[1].Value, 16) - 0x56;
                            if (len > 1 && len < 200) { wc[num] = len; num = -1; }
                            continue;
                        }
                        Match nw = Regex.Match(up, @"NUMBER OF DATA WORDS\s*-\s*(\d+)");
                        Match mh = Regex.Match(up, @"MODE 1 MESSAGE (\d+) DATA LIST");
                        if (mh.Success) headMsg = int.Parse(mh.Groups[1].Value);
                        if (nw.Success) { lastCount = int.Parse(nw.Groups[1].Value); continue; }
                        if (mh.Success && lastCount > 0) { if (!wc.ContainsKey(headMsg) || wc[headMsg] != lastCount) wc[headMsg] = lastCount; lastCount = 0; }
                    }
                    s.Words = string.Join(",", wc.OrderBy(kv => kv.Key).Select(kv => kv.Key + ":" + kv.Value));
                    res.Add(s);
                }
                catch (Exception ex) { log.Add(Path.GetFileName(f) + ": " + ex.Message); }
            }
            return res;
        }

        private static bool Similar(string a, string b)
        {
            Func<string, string> norm = x => Regex.Replace(x.ToUpper(), @"[^A-Z0-9]", "");
            return norm(a) == norm(b);
        }

        // INDEX.DOC: blocks "DATA STREAM A274" followed by the usage lines
        // Module text of a line, null when the line is usage (engine, years, car line) and not a module.
        // afterUsage: the line follows a plain "USAGE:". moduleNext: the line is a plain "USAGE:"
        private static string ModuleFromLine(string line, bool afterUsage, out bool moduleNext)
        {
            moduleNext = false;
            string l = Regex.Replace(line.TrimStart('*', '#', ' '), @"\s+", " ").Trim();
            Match u = Regex.Match(l, @"^(.*?)\s*\bUSAGES?\s*:?\s*(.*)$", RegexOptions.IgnoreCase);
            if (u.Success && !afterUsage)
            {
                string before = u.Groups[1].Value.Trim(' ', ':', '-');
                if (before.Length == 0) { if (u.Groups[2].Value.Trim().Length == 0) moduleNext = true; return null; }
                string mod = before.ToUpper();
                // "ENGINE USAGE: PCM6 4L80E": the text after the colon names the module
                string tail = u.Groups[2].Value.Trim();
                if (tail.Length > 0 && Regex.IsMatch(tail, @"^[A-Z]{2,}", RegexOptions.IgnoreCase) && !LooksLikeUsage(tail)
                    && tail.Split(' ').Length <= 4 && !Regex.IsMatch(tail, @"\bTHE\b", RegexOptions.IgnoreCase)) mod += " (" + tail.ToUpper() + ")";
                return mod;
            }
            if (Regex.IsMatch(l, @"^CAR\s+LINE", RegexOptions.IgnoreCase)) return null;
            // Not a module: a date or revision note, a car line variant ("F-CAR WITH MANUAL TRANSMISSION")
            if (Regex.IsMatch(l, @"^\d{1,2}/\d{1,2}/\d{2,4}|^REV|^[0-9A-Z,]+\s*-\s*CARS?\b|^[0-9A-Z,]+-CARS?\b", RegexOptions.IgnoreCase)) return null;
            if (LooksLikeUsage(l)) return afterUsage ? "ENGINE" : null;
            // A line with a name and no years: "BOSCH ABS", "4WAL", "Supplemental Inflatable Restraint (SIR)",
            // "Body Computer Module (bcm) 90 'Oldsmobile E' Only" (name up to the year)
            string name = Regex.Replace(l, @"\s+(19)?[789][0-9]\b.*$", "").Trim(' ', '-', ':');
            if (name.Length < 2 || !Regex.IsMatch(name, "[A-Z]", RegexOptions.IgnoreCase)) return null;
            return name.ToUpper();
        }

        // Engine, year or car line text (not a module name)
        private static bool LooksLikeUsage(string l)
        {
            return Regex.IsMatch(l, @"^[*\s]*((19)?[789][0-9]\b|[1-9]\.[0-9]|L[A-Z0-9]{2}\b)", RegexOptions.IgnoreCase)
                || Regex.IsMatch(l, @"\b[1-9]\.[0-9]\s*L\b|\bVIN\s*=", RegexOptions.IgnoreCase);
        }

        // Usage text on the module line after "USAGE:" ("USAGE: 1991 BUICK C-CAR")
        private static string UsageAfterModule(string line)
        {
            Match u = Regex.Match(line, @"\bUSAGES?\s*:\s*(.*)$", RegexOptions.IgnoreCase);
            if (!u.Success) return "";
            string rest = u.Groups[1].Value.Trim();
            return LooksLikeUsage(rest) ? Regex.Replace(rest, @"\s+", " ") : "";
        }

        // Module from the .DS header when INDEX.DOC does not have the stream: "SPECIFICATIONS FOR BCM DATA STREAM",
        // a name line before the usage ("BOSCH ABS/TCS", "PCM-6 WITH 4L60E TRANSMISSION"), "HVAC USAGE:", "HVAC:"
        private static string DsModule(string[] lines)
        {
            bool started = false, moduleNext = false;
            foreach (string raw in lines.Take(60))
            {
                string l = raw.Trim();
                string up = l.ToUpper();
                if (l.Length == 0 || l.StartsWith("..") || Regex.IsMatch(l, "^-+$")) continue;
                if (up.Contains("DATA PIN") || up.Contains("BAUD")) break;
                Match sf = Regex.Match(up, @"SPECIFI[A-Z]*\s+FOR\s+(.*?)\s*DATA\s+STREAM");
                if (sf.Success) { started = true; if (sf.Groups[1].Value.Length > 0) return sf.Groups[1].Value; continue; }
                if (up.Contains("DATA STREAM") && up.Contains("SPECIFICATION")) continue;
                if (!started && !moduleNext && LooksLikeUsage(l)) return "ENGINE";     // Engine list without a heading
                if (!started && !moduleNext && !Regex.IsMatch(up, @"USAGE|CAR\s+LINE|^[A-Z]+\s*:")) continue;
                started = true;
                Match c = Regex.Match(up, @"^([A-Z][A-Z0-9 /&-]*?)\s*:\s*$");
                if (c.Success && !Regex.IsMatch(c.Groups[1].Value, @"USAGE|CAR\s+LINE|^ENGINE$")) return c.Groups[1].Value;     // "HVAC:"
                bool next;
                string mod = ModuleFromLine(l, moduleNext, out next);
                moduleNext = next;
                if (mod != null) return mod;
                if (!next && Regex.IsMatch(up, @"USAGE|CAR\s+LINE")) continue;
                if (!next && LooksLikeUsage(l)) return "ENGINE";
            }
            return "";
        }

        private static Dictionary<string, List<string>> ReadIndexDoc(string file, out Dictionary<string, string> modules)
        {
            Dictionary<string, List<string>> d = new Dictionary<string, List<string>>();
            modules = new Dictionary<string, string>();
            if (!System.IO.File.Exists(file)) return d;
            string cur = null;
            int lineNo = 0;             // Text line number in the current entry
            bool moduleNext = false;    // "USAGE:" alone: the module is on the next line
            foreach (string raw in System.IO.File.ReadAllLines(file, Encoding.GetEncoding(1252)).Select(AldlDs.CleanText))
            {
                string line = raw.Trim();
                Match m = Regex.Match(line.ToUpper(), @"^DATA STREAM\s+A\s*(\d+)");
                if (m.Success) { cur = "A" + int.Parse(m.Groups[1].Value).ToString("000"); if (!d.ContainsKey(cur)) d[cur] = new List<string>(); lineNo = 0; moduleNext = false; continue; }
                if (line.ToUpper().StartsWith("DATA STREAM")) { cur = null; continue; }
                if (cur == null || line.Length == 0) continue;
                // Module id: the first line of the entry ("BOSCH ABS", "4WAL", "BCM USAGE:", "ENGINE USAGE:"),
                // or the line after a plain "USAGE:" ("Body Computer Module (bcm) 90 ...")
                lineNo++;
                if (lineNo == 1 || moduleNext)
                {
                    bool after = moduleNext;
                    moduleNext = false;
                    string mod = ModuleFromLine(line, after, out moduleNext);
                    if (mod != null)
                    {
                        if (!modules.ContainsKey(cur)) modules[cur] = mod;
                        if (after && mod == "ENGINE") { d[cur].Add(Regex.Replace(line.TrimStart('*').Trim(), @"\s+", " ")); continue; }   // Usage line itself
                        // Usage text on the same line: after "USAGE:", or after the module name
                        string rest = after ? Regex.Replace(line.Trim(), @"^.*?\s+(?=(19)?[789][0-9]\b)", "") : UsageAfterModule(line);
                        if (after && rest == line.Trim()) rest = "";
                        if (rest.Length > 0) d[cur].Add(Regex.Replace(rest, @"\s+", " "));
                        continue;
                    }
                    if (lineNo == 1 && LooksLikeUsage(line) && !modules.ContainsKey(cur)) modules[cur] = "ENGINE";   // Engine list without a heading
                }
                if (line.ToUpper().Contains("ENGINE USAGE")) continue;
                d[cur].Add(Regex.Replace(line.TrimStart('*').Trim(), @"\s+", " "));
            }
            return d;
        }

        // Message lists in the bin: message id and words per message (68HC11: descriptor pointer table)
        public static bool BinMessages(byte[] buf, out int msgId, out Dictionary<int, int> words)
        {
            msgId = -1; words = new Dictionary<int, int>();
            List<int> l = BinDescriptors(buf);
            if (l == null) return false;
            msgId = buf[l[0] + 2];
            for (int i = 0; i < l.Count; i++) words[i] = buf[l[i] + 5] - 1;
            return true;
        }

        // File offsets of the message descriptors: header xx xx id id 80 n, then n - 1 RAM addresses (FFFF = 16 bit value)
        public static List<int> BinDescriptors(byte[] buf)
        {
            List<Hc11Space> spaces = Hc11CodeMap.DetectSpaces(buf);
            if (spaces == null) return null;
            foreach (Hc11Space sp in spaces)
            {
                for (int p = sp.FileStart; p + 6 < sp.FileStart + sp.Size; p++)
                {
                    List<int> l = new List<int>();
                    for (int k = 0; k < 16; k++)
                    {
                        int q = p + 2 * k;
                        if (q + 1 >= sp.FileStart + sp.Size) break;
                        int f = sp.FileOf(buf[q] << 8 | buf[q + 1]);
                        if (f < 0 || f + 10 >= buf.Length || buf[f + 2] != buf[f + 3] || buf[f + 4] != 0x80 || buf[f + 2] < 0xE0 || buf[f + 2] == 0xFF || buf[f + 5] < 2 || buf[f + 5] > 130) break;
                        l.Add(f);
                    }
                    if (l.Count >= 3) return l;
                }
            }
            return null;
        }

        // Score every stream against the bin: same message id, and words per message equal (or one off)
        public static void Score(List<AldlStreamInfo> streams, byte[] buf)
        {
            int id = -1; Dictionary<int, int> bw = null;
            bool ok = buf != null && BinMessages(buf, out id, out bw);
            if (!ok) { id = -1; bw = new Dictionary<int, int>(); }
            foreach (AldlStreamInfo s in streams)
            {
                s.Score = 0; s.ScoreText = "";
                if (!ok) continue;
                Dictionary<int, int> sw = s.WordCounts();
                int same = 0, near = 0, total = 0;
                foreach (KeyValuePair<int, int> kv in sw)
                {
                    int c;
                    if (!bw.TryGetValue(kv.Key, out c)) continue;
                    total++;
                    if (c == kv.Value) same++;
                    else if (Math.Abs(c - kv.Value) <= 2) near++;
                }
                int miss = total - same - near, extra = sw.Keys.Count(k => !bw.ContainsKey(k));
                s.Score = same * 10 + near * 3 - miss * 6 - extra * 6 + (s.MessageId == id ? 5 : 0) - (sw.Count > 0 && total == 0 ? 10 : 0);
                if (total > 0) s.ScoreText = same + "/" + sw.Count + " messages" + (near > 0 ? " (+" + near + " near)" : "") + (s.MessageId == id ? ", id $" + id.ToString("X2") : "");
            }
        }

        // Datastream selector: the library sorted by match with the loaded bin, text filter on id / engine / year /
        // car line. Returns the chosen .DS path, or null
        public static string Select(IWin32Window owner, byte[] buf, string binName, bool pick)
        {
            List<AldlStreamInfo> all = Load();
            if (all.Count == 0)
            {
                if (MessageBox.Show(owner, "The datastream library is empty.\r\nImport a folder of .DS files (and INDEX.DOC) now?\r\nThey are copied to " + Folder,
                    "ALDL datastreams", MessageBoxButtons.YesNo) == DialogResult.Yes && ImportDialog(owner)) all = Load();
            }
            Score(all, buf);
            string result = null;
            Form f = new Form { Text = "Select ALDL datastream", Width = 1300, Height = 600, StartPosition = FormStartPosition.CenterParent };
            TextBox filter = new TextBox { Dock = DockStyle.Top };
            Label hint = new Label { Dock = DockStyle.Top, Height = 20, Text = "Filter (all words must match: id, engine, RPO, year, car line), for example: LT1 94 F" };
            ListView lv = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, MultiSelect = false, HideSelection = false, ShowItemToolTips = true };
            lv.Columns.Add("Id", 60); lv.Columns.Add("Match", 190); lv.Columns.Add("Words per message", 170); lv.Columns.Add("Baud", 50); lv.Columns.Add("Module", 150);
            lv.Columns.Add("Usage", 300); lv.Columns.Add("Engine codes", 110); lv.Columns.Add("Engine size", 90); lv.Columns.Add("Years", 90); lv.Columns.Add("Other", 600);
            Dictionary<AldlStreamInfo, AldlUsageParts> parts = all.ToDictionary(x => x, x => AldlUsageParts.Parse(x.Usage));
            FlowLayoutPanel pnl = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 36, FlowDirection = FlowDirection.RightToLeft };
            Button ok = new Button { Text = "OK", Width = 80 }, cancel = new Button { Text = "Cancel", Width = 80 };
            Button imp = new Button { Text = "Import folder...", Width = 120 }, browse = new Button { Text = "Other file...", Width = 100 };
            Button adx = new Button { Text = "Export TunerPro .adx...", Width = 160 };
            Label info = new Label { AutoSize = true, Padding = new Padding(0, 8, 20, 0) };
            if (!pick) { cancel.Text = "Close"; ok.Visible = false; browse.Visible = false; }
            pnl.Controls.AddRange(new Control[] { cancel, ok, browse, adx, imp, info });
            Action fill = () =>
            {
                string[] words = filter.Text.ToUpper().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                lv.BeginUpdate();
                lv.Items.Clear();
                foreach (AldlStreamInfo s in all.OrderByDescending(x => x.Score).ThenBy(x => x.Id))
                {
                    string hay = (s.Id + " " + s.Title + " " + s.Module + " " + s.Usage).ToUpper();
                    if (!words.All(w => hay.Contains(w))) continue;
                    AldlUsageParts up = parts[s];
                    ListViewItem it = new ListViewItem(new[] { s.Id, s.ScoreText, s.Words, s.Baud > 0 ? s.Baud.ToString() : "", s.Module ?? "",
                        up.First, up.Engines, up.Sizes, up.Years, up.Other }) { Tag = s, ToolTipText = s.Usage.Replace(" | ", "\r\n") };
                    lv.Items.Add(it);
                }
                if (lv.Items.Count > 0) lv.Items[0].Selected = true;
                lv.EndUpdate();
                int best = all.Count > 0 ? all.Max(x => x.Score) : 0;
                int top = all.Count(x => x.Score == best && best > 0);
                info.Text = lv.Items.Count + " of " + all.Count + " datastreams" + (top > 1 ? ", " + top + " match the bin equally: check the usage" : "");
            };
            filter.TextChanged += (s, e) => fill();
            Action accept = () =>
            {
                if (lv.SelectedItems.Count == 0) return;
                result = Path.Combine(Folder, ((AldlStreamInfo)lv.SelectedItems[0].Tag).File);
                f.DialogResult = DialogResult.OK;
            };
            ok.Click += (s, e) => accept();
            lv.DoubleClick += (s, e) => accept();
            cancel.Click += (s, e) => f.DialogResult = DialogResult.Cancel;
            adx.Click += (s, e) =>
            {
                if (lv.SelectedItems.Count == 0) return;
                AldlStreamInfo si = (AldlStreamInfo)lv.SelectedItems[0].Tag;
                bool useBin = buf != null && si.Score > 0;
                using (SaveFileDialog sfd = new SaveFileDialog { Filter = "TunerPro ADX|*.adx", FileName = si.Id + (useBin && binName != null ? "_" + Path.GetFileNameWithoutExtension(binName) : "") + ".adx" })
                {
                    if (sfd.ShowDialog(f) != DialogResult.OK) return;
                    try
                    {
                        List<string> log = new List<string>();
                        File.WriteAllText(sfd.FileName, AdxExport(Path.Combine(Folder, si.File), useBin ? buf : null, useBin ? binName : null, log));
                        MessageBox.Show(f, "Saved " + sfd.FileName + "\r\n" + (useBin ? "Message lengths and 16 bit values from the bin." : "Bin not used (it does not match this datastream).") + "\r\n\r\n" + string.Join("\r\n", log), "TunerPro .adx");
                    }
                    catch (Exception ex) { MessageBox.Show(f, ex.Message, "TunerPro .adx"); }
                }
            };
            imp.Click += (s, e) => { if (ImportDialog(f)) { all = Load(); Score(all, buf); fill(); } };
            browse.Click += (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "ALDL datastream|*.ds|All files|*.*" })
                    if (ofd.ShowDialog(f) == DialogResult.OK) { result = ofd.FileName; f.DialogResult = DialogResult.OK; }
            };
            f.Controls.Add(lv); f.Controls.Add(filter); f.Controls.Add(hint); f.Controls.Add(pnl);
            f.AcceptButton = ok; f.CancelButton = cancel;
            fill();
            f.Shown += (s, e) => filter.Focus();
            return f.ShowDialog(owner) == DialogResult.OK ? result : null;
        }

        public static bool ImportDialog(IWin32Window owner)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog { Description = "Folder with the ALDL .DS files (A001.DS ... and INDEX.DOC)" })
            {
                if (fbd.ShowDialog(owner) != DialogResult.OK) return false;
                List<string> log = new List<string>();
                int n = Import(fbd.SelectedPath, log);
                MessageBox.Show(owner, string.Join("\r\n", log.Skip(Math.Max(0, log.Count - 15))), "ALDL datastreams");
                return n > 0;
            }
        }

        // ---------------- TunerPro .adx export ----------------
        // idhash of TunerPro definitions: h = rotl(h, 5) ^ (S[c] << 5) from a fixed seed. S known for these characters
        private const string HashChars = " ,-0123456789;ABCDEFGHIJKLMNOPQRSTUVWXYabcdefghijklmnopqrstuvwxyz";
        private static readonly byte[] HashS = { 0x6E,0x2D,0x60,0x19,0x6B,0xBE,0x46,0x56,0xED,0xF0,0x22,0x48,0xF2,0xD6,0xEA,0x39,0x16,0x3C,0xFA,0x52,0xAF,0xD0,0x05,0x7F,0xC7,0x6F,0x3E,0x87,0xF8,0xAE,0xA9,0xD3,0x3A,0x42,0x9A,0x6A,0xC3,0xF5,0xAB,0x38,0x94,0x4B,0x80,0x85,0x9E,0x64,0x82,0x7E,0x5B,0x0D,0x99,0xF6,0xD8,0xDB,0x77,0x44,0xDF,0x4E,0x53,0x58,0xC9,0x63,0x7A,0x0B,0x5C };

        public static uint AdxHash(string id)
        {
            uint h = 0xDC379ACF;
            foreach (char c in id)
            {
                int k = HashChars.IndexOf(c);
                if (k < 0) throw new ArgumentException("Character not allowed in an ADX id: " + c);
                h = (h << 5 | h >> 27) ^ ((uint)HashS[k] << 5);
            }
            return h;
        }

        private static string X(string s) { return System.Security.SecurityElement.Escape(s ?? ""); }
        private static string Hx(uint h) { return "0x" + h.ToString("X8"); }
        private static string F(double d) { return d.ToString("0.000000", System.Globalization.CultureInfo.InvariantCulture); }

        // One value or flag bit of a datastream message, as both the .adx export and the logger use it
        public class AldlLogItem
        {
            public int Msg, Words, Offset, Word;
            public bool Word16;
            public string Name = "", Ram = "", Conv = "", Units = "";
            public double Scale = 1, Add = 0;
            public bool Linear;
            public int Bit = -1;                    // >= 0: flag bit of the byte
            public string TrueText = "1", FalseText = "0";
            public string BaseName = "";            // Name of the word (for bits)
        }

        public class AldlStreamItems
        {
            public int MsgId = 0xF4;
            public int Baud = 8192;
            public AldlStreamInfo Info;
            public SortedDictionary<int, int> Words = new SortedDictionary<int, int>();   // message -> data words
            public List<AldlLogItem> Items = new List<AldlLogItem>();
        }

        private static AldlStreamInfo BuildOne(string dsFile)
        {
            string dir = Path.GetDirectoryName(dsFile);
            string tmp = Path.Combine(Path.GetTempPath(), "aldl_" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(tmp);
                System.IO.File.Copy(dsFile, Path.Combine(tmp, Path.GetFileName(dsFile)));
                string idx = Path.Combine(dir, "INDEX.DOC");
                if (System.IO.File.Exists(idx)) System.IO.File.Copy(idx, Path.Combine(tmp, "INDEX.DOC"));
                return Build(tmp, new List<string>()).FirstOrDefault();
            }
            catch { return null; }
            finally { try { Directory.Delete(tmp, true); } catch { } }
        }

        // Values and flag bits of every DS message that the bin sends; 16 bit values from the FFFF markers of the bin
        // message lists (or "MSB" in the description when there is no bin)
        public static AldlStreamItems ReadItems(string dsFile, byte[] buf, List<string> log)
        {
            AldlStreamItems res = new AldlStreamItems();
            Dictionary<int, Dictionary<int, AldlDsItem>> ds = AldlDs.Parse(dsFile);
            AldlStreamInfo info = BuildOne(dsFile);
            res.Info = info;
            List<int> descs = buf != null ? BinDescriptors(buf) : null;
            if (descs != null && info != null && info.MessageId >= 0 && buf[descs[0] + 2] != info.MessageId)
            {
                log.Add("The bin sends message id $" + buf[descs[0] + 2].ToString("X2") + ", the datastream $" + info.MessageId.ToString("X2") + ": bin not used");
                descs = null;
            }
            res.MsgId = descs != null ? buf[descs[0] + 2] : (info != null && info.MessageId >= 0 ? info.MessageId : 0xF4);
            res.Baud = info != null && info.Baud > 0 ? info.Baud : 8192;
            Dictionary<int, int> wc = info != null ? info.WordCounts() : new Dictionary<int, int>();
            foreach (int m in ds.Keys.OrderBy(k => k))
            {
                int words = wc.ContainsKey(m) ? wc[m] : ds[m].Keys.Max();
                if (descs != null)
                {
                    if (m >= descs.Count) { log.Add("Message " + m + " is not in the bin, skipped"); continue; }
                    int bw = buf[descs[m] + 5] - 1;
                    if (bw != words) log.Add("Message " + m + ": " + bw + " words in the bin, " + words + " in the datastream; the bin is used");
                    words = bw;
                }
                res.Words[m] = words;
                int values = 0, bits = 0;
                foreach (AldlDsItem it in ds[m].Values.OrderBy(x => x.Word))
                {
                    if (it.Desc == "NOT USED" || it.Word < 1 || it.Word > words) continue;
                    int off = it.Word - 1;
                    bool word16 = false;
                    string ram = "";
                    if (descs != null)
                    {
                        int f = descs[m] + 10 + 2 * off;
                        int a = buf[f] << 8 | buf[f + 1];
                        // FFFF marker: this byte is the MSB of a 16 bit value whose address is in the next slot, the next byte its LSB
                        if (off > 0 && (buf[f - 2] << 8 | buf[f - 1]) == 0xFFFF && (off < 2 || (buf[f - 4] << 8 | buf[f - 3]) != 0xFFFF)) continue;
                        if (a == 0xFFFF && off + 1 < words) { word16 = true; a = buf[f + 2] << 8 | buf[f + 3]; }
                        ram = "RAM $" + a.ToString("X4");
                    }
                    else word16 = Regex.IsMatch(it.Desc, @"\bMSB\b") && !Regex.IsMatch(it.Desc, @"\bLSB\b");
                    string baseName = (it.Name.Length > 0 && it.Name != it.Desc ? it.Name + " " : "") + Regex.Replace(it.Desc, @"\s*\(?MSB\)?\s*$", "");
                    if (it.Bits.Count > 0 && it.Conv.Count == 0)
                    {
                        foreach (KeyValuePair<int, string> b in it.Bits)
                        {
                            string txt = Regex.Replace(b.Value, @"(?<=\S) {2,}(?!0\s*=)", " ");
                            if (txt.StartsWith("NOT USED")) continue;
                            string tru = "1", fal = "0";
                            Match eq = Regex.Match(txt, @"^1\s*=\s*(.*?)(?:\s{2,}0\s*=\s*(.*))?$");
                            if (eq.Success) { txt = eq.Groups[1].Value; tru = "YES"; fal = eq.Groups[2].Success ? eq.Groups[2].Value : "NO"; }
                            res.Items.Add(new AldlLogItem { Msg = m, Words = words, Offset = off, Word = it.Word, Name = txt, BaseName = baseName, Ram = ram, Bit = b.Key, TrueText = tru, FalseText = fal });
                            bits++;
                        }
                        continue;
                    }
                    AldlDsItem convItem = it, lsbItem;
                    if (word16 && it.Conv.Count == 0 && ds[m].TryGetValue(it.Word + 1, out lsbItem) && lsbItem.Conv.Count > 0) convItem = lsbItem;
                    double scale, offset; string units;
                    bool lin = AldlDs.Linear(convItem, out scale, out offset, out units);
                    if (!lin) { scale = 1; offset = 0; units = ""; }
                    res.Items.Add(new AldlLogItem { Msg = m, Words = words, Offset = off, Word = it.Word, Word16 = word16, Name = baseName, BaseName = baseName, Ram = ram,
                        Conv = string.Join("; ", convItem.Conv), Scale = scale, Add = offset, Units = units, Linear = lin });
                    values++;
                }
                log.Add("Message " + m + ": " + words + " words, " + values + " values, " + bits + " flag bits");
            }
            return res;
        }

        public static string AdxExport(string dsFile, byte[] buf, string binName, List<string> log)
        {
            AldlStreamItems st = ReadItems(dsFile, buf, log);
            int msgId = st.MsgId;
            StringBuilder body = new StringBuilder();
            int objects = 0;
            List<string> macros = new List<string>();
            foreach (KeyValuePair<int, int> mw in st.Words)
            {
                int m = mw.Key, words = mw.Value;
                string send = "SEND" + m, reply = "REPLY" + m, mac = "MSG" + m;
                body.AppendLine("  <ADXCSENDCOMMAND id=\"" + send + "\" idhash=\"" + Hx(AdxHash(send)) + "\" title=\"Mode 1 message " + m + " request\">");
                body.AppendLine("    <SNDCMDCHECKSUM type=\"2\" />");
                body.AppendLine("    <bytestring size=\"0x4\">" + msgId.ToString("X2") + "5701" + m.ToString("X2") + "</bytestring>");
                body.AppendLine("  </ADXCSENDCOMMAND>");
                body.AppendLine("  <ADXCLISTENPACKET id=\"" + reply + "\" idhash=\"" + Hx(AdxHash(reply)) + "\" title=\"Mode 1 message " + m + " reply\" flags=\"0x00000005\">");
                body.AppendLine("    <listentimeout>" + (200 + words * 4) + "</listentimeout>");
                body.AppendLine("    <packetbodylength>" + (words + 4) + "</packetbodylength>");
                body.AppendLine("    <packetoffsetinbody>3</packetoffsetinbody>");
                body.AppendLine("    <packetsize>" + words + "</packetsize>");
                body.AppendLine("  </ADXCLISTENPACKET>");
                body.AppendLine("  <ADXMACRO id=\"" + mac + "\" idhash=\"" + Hx(AdxHash(mac)) + "\" title=\"Message " + m + " data\" repeatcount=\"1\">");
                body.AppendLine("    <NODE commandID=\"" + send + "\" repeatcount=\"1\" />");
                body.AppendLine("    <NODE commandID=\"" + reply + "\" repeatcount=\"1\" />");
                body.AppendLine("  </ADXMACRO>");
                objects += 3;
                macros.Add(mac);
                string parent = Hx(AdxHash(reply));
                foreach (AldlLogItem it in st.Items.Where(x => x.Msg == m))
                {
                    if (it.Bit >= 0)
                    {
                        string id = "M" + m + "W" + it.Word + "B" + it.Bit;
                        body.AppendLine("  <ADXBITMASK id=\"" + id + "\" idhash=\"" + Hx(AdxHash(id)) + "\" title=\"" + X(it.Name) + "\">");
                        body.AppendLine("    <parentcmdidhash>" + parent + "</parentcmdidhash>");
                        body.AppendLine("    <desc>" + X("Message " + m + " word " + it.Word + " bit " + it.Bit + ": " + it.BaseName + (it.Ram.Length > 0 ? ", " + it.Ram : "")) + "</desc>");
                        body.AppendLine("    <truestring>" + X(it.TrueText) + "</truestring>");
                        body.AppendLine("    <falsestring>" + X(it.FalseText) + "</falsestring>");
                        body.AppendLine("    <packetoffset>0x" + it.Offset.ToString("X2") + "</packetoffset>");
                        body.AppendLine("    <operand>0x" + (1 << it.Bit).ToString("X8") + "</operand>");
                        body.AppendLine("    <bitop>AND</bitop>");
                        body.AppendLine("    <result>0x" + (1 << it.Bit).ToString("X8") + "</result>");
                        body.AppendLine("  </ADXBITMASK>");
                        objects++;
                        continue;
                    }
                    double scale = it.Scale, offset = it.Add;
                    double max = (it.Word16 ? 65535 : 255) * scale + offset, min = offset;
                    if (min > max) { double tmp = min; min = max; max = tmp; }
                    string vid = "M" + m + "W" + it.Word;
                    body.AppendLine("  <ADXVALUE id=\"" + vid + "\" idhash=\"" + Hx(AdxHash(vid)) + "\" title=\"" + X(it.Name) + "\">");
                    body.AppendLine("    <parentcmdidhash>" + parent + "</parentcmdidhash>");
                    body.AppendLine("    <desc>" + X("Message " + m + " word " + it.Word + (it.Ram.Length > 0 ? ", " + it.Ram : "") + (it.Conv.Length > 0 ? ". " + it.Conv : "")) + "</desc>");
                    if (it.Units.Length > 0) body.AppendLine("    <units>" + X(it.Units) + "</units>");
                    body.AppendLine("    <packetoffset>0x" + it.Offset.ToString("X2") + "</packetoffset>");
                    if (it.Word16) body.AppendLine("    <sizeinbits>16</sizeinbits>");
                    body.AppendLine("    <range low=\"" + F(min) + "\" high=\"" + F(max) + "\" />");
                    body.AppendLine("    <alarms low=\"" + F(min) + "\" high=\"" + F(max) + "\" />");
                    bool whole = scale == Math.Round(scale) && offset == Math.Round(offset);
                    body.AppendLine("    <digcount>" + (whole ? 0 : 2) + "</digcount>");
                    body.AppendLine("    <outputtype>" + (whole ? 1 : 3) + "</outputtype>");
                    body.AppendLine("    <MATH equation=\"" + Equation(scale, offset, "X") + "\">");
                    body.AppendLine("      <VAR varID=\"X\" type=\"native\" />");
                    body.AppendLine("    </MATH>");
                    body.AppendLine("  </ADXVALUE>");
                    objects++;
                }
            }
            // Mode 8 silences the normal chatter before the requests
            StringBuilder head = new StringBuilder();
            head.AppendLine("  <ADXCSENDCOMMAND id=\"SILENCE\" idhash=\"" + Hx(AdxHash("SILENCE")) + "\" title=\"Mode 8 silence chatter\">");
            head.AppendLine("    <SNDCMDCHECKSUM type=\"2\" />");
            head.AppendLine("    <bytestring size=\"0x3\">" + msgId.ToString("X2") + "5608</bytestring>");
            head.AppendLine("  </ADXCSENDCOMMAND>");
            head.AppendLine("  <ADXMACRO id=\"CONNECT\" idhash=\"" + Hx(AdxHash("CONNECT")) + "\" title=\"Connect\" repeatcount=\"1\">");
            head.AppendLine("    <NODE commandID=\"SILENCE\" repeatcount=\"1\" />");
            head.AppendLine("  </ADXMACRO>");
            head.AppendLine("  <ADXMACRO id=\"MONITOR\" idhash=\"" + Hx(AdxHash("MONITOR")) + "\" title=\"Monitor all messages\" repeatcount=\"1\">");
            foreach (string mc in macros) head.AppendLine("    <NODE commandID=\"" + mc + "\" repeatcount=\"1\" />");
            head.AppendLine("  </ADXMACRO>");
            objects += 3;
            AldlStreamInfo info = st.Info;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<ADXFORMAT version=\"1.01\">");
            sb.AppendLine("  <!-- Written by UniversalPatcher " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + " -->");
            sb.AppendLine("  <ADXHEADER>");
            sb.AppendLine("    <guid>" + Guid.NewGuid().ToString() + "</guid>");
            sb.AppendLine("    <flags>0x10001</flags>");
            sb.AppendLine("    <objectcount>" + objects + "</objectcount>");
            sb.AppendLine("    <userversion>" + X(Path.GetFileNameWithoutExtension(dsFile)) + "</userversion>");
            sb.AppendLine("    <author>UniversalPatcher</author>");
            sb.AppendLine("    <desc>" + X("Datastream " + Path.GetFileName(dsFile) + (binName != null ? ", message lists from " + binName : "") + (info != null ? ". " + info.Usage : "")) + "</desc>");
            sb.AppendLine("    <baud>" + st.Baud + "</baud>");
            sb.AppendLine("    <DEFAULTS datasizeinbits=\"8\" sigdigits=\"2\" outputtype=\"3\" baud=\"0\" signed=\"0\" lsbfirst=\"0\" float=\"0\" />");
            sb.AppendLine("    <connectcmd>CONNECT</connectcmd>");
            sb.AppendLine("    <monitorcmd>MONITOR</monitorcmd>");
            sb.AppendLine("  </ADXHEADER>");
            sb.AppendLine();
            sb.Append(head);
            sb.Append(body);
            sb.AppendLine("</ADXFORMAT>");
            return sb.ToString();
        }

        private static string Equation(double scale, double offset, string v)
        {
            System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture;
            if (scale == 1 && offset == 0) return v;
            return v + " * " + scale.ToString("0.########", ci) + " + " + offset.ToString("0.########", ci);
        }

        // Logger expression: x*0.75-40 (no "+ -" for the expression parser)
        private static string LoggerExpression(double scale, double offset)
        {
            System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture;
            string e = scale == 1 ? "x" : "x*" + scale.ToString("0.########", ci);
            if (offset > 0) e += "+" + offset.ToString("0.########", ci);
            else if (offset < 0) e += "-" + (-offset).ToString("0.########", ci);
            return e;
        }

        // ---------------- Logger parameters ----------------
        // ALDL parameters are passive PIDs: Address = AldlDevice.StreamAddress(message id, message), bit position and
        // size in the message data, message length in words. Flag words give one bitmapped PID per bit
        public static List<LogParam.PidParameter> CreateLogParams(string dsFile, byte[] buf, List<string> log)
        {
            AldlStreamItems st = ReadItems(dsFile, buf, log);
            List<LogParam.PidParameter> res = new List<LogParam.PidParameter>();
            string ds = Path.GetFileNameWithoutExtension(dsFile).ToUpper();
            foreach (AldlLogItem it in st.Items)
            {
                LogParam.PidParameter parm = new LogParam.PidParameter();
                parm.Type = LogParam.DefineBy.Passive;
                parm.Address = AldlDevice.StreamAddress(st.MsgId, it.Msg);
                parm.Custom = true;
                parm.PassivePid.MsgLength = it.Words;
                parm.PassivePid.BitStartPos = it.Offset * 8 + 7;     // Same convention as DBC big endian signals: start bit = MSB of the first byte
                parm.PassivePid.NumBits = it.Word16 ? 16 : 8;
                parm.PassivePid.MSB = true;
                parm.PassivePid.Origin = "ALDL " + ds;
                parm.DataType = it.Word16 ? LogParam.ProfileDataType.UWORD : LogParam.ProfileDataType.UBYTE;
                parm.Description = ds + " message " + it.Msg + " word " + it.Word + (it.Ram.Length > 0 ? ", " + it.Ram : "") + (it.Conv.Length > 0 ? ". " + it.Conv : "");
                if (it.Bit >= 0)
                {
                    parm.Name = it.BaseName + ": " + it.Name;
                    parm.Conversions.Add(new Conversion("Flag", it.Bit, it.TrueText, it.FalseText));
                }
                else
                {
                    parm.Name = it.Name;
                    if (it.Linear && (it.Scale != 1 || it.Add != 0 || it.Units.Length > 0))
                        parm.Conversions.Add(new Conversion(it.Units.Length > 0 ? it.Units : "Value", LoggerExpression(it.Scale, it.Add), it.Scale == Math.Round(it.Scale) && it.Add == Math.Round(it.Add) ? "0" : "0.00"));
                    parm.Conversions.Add(new Conversion("Raw", "x", "0"));
                }
                res.Add(parm);
            }
            log.Add(res.Count + " logger parameters from " + ds + " (" + st.Words.Count + " messages, message id $" + st.MsgId.ToString("X2") + ")");
            return res;
        }

        // Parameter picker for the logger: checked list with a filter. Values of message 0 are checked first
        public static List<LogParam.PidParameter> SelectLogParams(IWin32Window owner, List<LogParam.PidParameter> all, string title)
        {
            List<LogParam.PidParameter> result = null;
            HashSet<LogParam.PidParameter> chosen = new HashSet<LogParam.PidParameter>(all.Where(p => AldlDevice.StreamMessage(p.Address) == all.Min(q => AldlDevice.StreamMessage(q.Address)) &&
                !(p.Conversions.Count > 0 && p.Conversions[0].IsBitMapped)));
            Form f = new Form { Text = title, Width = 900, Height = 650, StartPosition = FormStartPosition.CenterParent };
            TextBox filter = new TextBox { Dock = DockStyle.Top };
            Label hint = new Label { Dock = DockStyle.Top, Height = 20, Text = "Filter (all words must match). Each message is one request: fewer messages = faster logging" };
            ListView lv = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, CheckBoxes = true, HideSelection = false };
            lv.Columns.Add("Parameter", 380); lv.Columns.Add("Msg", 40); lv.Columns.Add("Byte", 45); lv.Columns.Add("Bits", 40); lv.Columns.Add("Units", 70); lv.Columns.Add("Description", 600);
            FlowLayoutPanel pnl = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 36, FlowDirection = FlowDirection.RightToLeft };
            Button ok = new Button { Text = "Add", Width = 80 }, cancel = new Button { Text = "Cancel", Width = 80 };
            Button vals = new Button { Text = "Check values", Width = 100 }, none = new Button { Text = "Uncheck shown", Width = 110 }, allb = new Button { Text = "Check shown", Width = 100 };
            Label info = new Label { AutoSize = true, Padding = new Padding(0, 8, 20, 0) };
            pnl.Controls.AddRange(new Control[] { cancel, ok, allb, none, vals, info });
            bool filling = false;
            Action count = () => info.Text = chosen.Count + " checked, messages: " + string.Join(", ", chosen.Select(p => AldlDevice.StreamMessage(p.Address)).Distinct().OrderBy(x => x));
            Action fill = () =>
            {
                filling = true;
                string[] words = filter.Text.ToUpper().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                lv.BeginUpdate();
                lv.Items.Clear();
                foreach (LogParam.PidParameter p in all)
                {
                    string hay = (p.Name + " " + p.Description).ToUpper();
                    if (!words.All(w => hay.Contains(w))) continue;
                    bool bit = p.Conversions.Count > 0 && p.Conversions[0].IsBitMapped;
                    ListViewItem it = new ListViewItem(new[] { p.Name, AldlDevice.StreamMessage(p.Address).ToString(), (p.PassivePid.BitStartPos / 8 + 1).ToString(),
                        bit ? "bit " + p.Conversions[0].BitIndex : p.PassivePid.NumBits.ToString(), p.Conversions.Count > 0 ? p.Conversions[0].Units : "", p.Description }) { Tag = p, Checked = chosen.Contains(p) };
                    lv.Items.Add(it);
                }
                lv.EndUpdate();
                filling = false;
                count();
            };
            lv.ItemChecked += (s, e) =>
            {
                if (filling) return;
                LogParam.PidParameter p = (LogParam.PidParameter)e.Item.Tag;
                if (e.Item.Checked) chosen.Add(p); else chosen.Remove(p);
                count();
            };
            filter.TextChanged += (s, e) => fill();
            vals.Click += (s, e) => { foreach (ListViewItem it in lv.Items) { LogParam.PidParameter p = (LogParam.PidParameter)it.Tag; if (!(p.Conversions.Count > 0 && p.Conversions[0].IsBitMapped)) it.Checked = true; } };
            allb.Click += (s, e) => { foreach (ListViewItem it in lv.Items) it.Checked = true; };
            none.Click += (s, e) => { foreach (ListViewItem it in lv.Items) it.Checked = false; };
            ok.Click += (s, e) => { result = all.Where(p => chosen.Contains(p)).ToList(); f.DialogResult = DialogResult.OK; };
            cancel.Click += (s, e) => f.DialogResult = DialogResult.Cancel;
            f.Controls.Add(lv); f.Controls.Add(filter); f.Controls.Add(hint); f.Controls.Add(pnl);
            f.CancelButton = cancel;
            fill();
            return f.ShowDialog(owner) == DialogResult.OK ? result : null;
        }
    }
}
