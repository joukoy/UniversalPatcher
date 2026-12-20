using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using static Upatcher;

namespace UniversalPatcher
{
    /// <summary>Unit system the Tuner shows values in. Native = as defined in the table definition.</summary>
    public enum UnitSystemSelection
    {
        Native = 0,
        Metric = 1,
        Imperial = 2
    }

    public class UnitDef
    {
        [XmlAttribute] public string Id { get; set; }
        [XmlAttribute] public string Name { get; set; }
        [XmlAttribute] public string Quantity { get; set; }
        [XmlAttribute] public string System { get; set; }      //Metric, Imperial, None
        [XmlAttribute] public string Aliases { get; set; }

        [XmlIgnore, Browsable(false)]
        public bool IsMetric { get { return string.Equals(System, "Metric", StringComparison.OrdinalIgnoreCase); } }
        [XmlIgnore, Browsable(false)]
        public bool IsImperial { get { return string.Equals(System, "Imperial", StringComparison.OrdinalIgnoreCase); } }
        public bool InSystem(UnitSystemSelection sel)
        {
            return (sel == UnitSystemSelection.Metric && IsMetric) || (sel == UnitSystemSelection.Imperial && IsImperial);
        }
    }

    public class UnitConversionRule
    {
        public UnitConversionRule() { Factor = 1; Enabled = true; }
        [XmlAttribute] public string From { get; set; }
        [XmlAttribute] public string To { get; set; }
        [XmlAttribute] public double Factor { get; set; }
        [XmlAttribute, DefaultValue(0.0)] public double Offset { get; set; }
        [XmlAttribute, DefaultValue(true)] public bool Enabled { get; set; }
    }

    [XmlRoot("UnitCatalog")]
    public class UnitCatalog
    {
        public UnitCatalog() { Units = new List<UnitDef>(); Conversions = new List<UnitConversionRule>(); }
        [XmlArray("Units"), XmlArrayItem("Unit")] public List<UnitDef> Units { get; set; }
        [XmlArray("Conversions"), XmlArrayItem("Conversion")] public List<UnitConversionRule> Conversions { get; set; }
    }

    /// <summary>Display conversion for one native unit text: display = native * Factor + Offset.</summary>
    public class DisplayConversion
    {
        public double Factor = 1;
        public double Offset = 0;
        public string NativeText = "";
        public string DisplayText = "";

        public double ToDisplay(double native)
        {
            return native * Factor + Offset;
        }

        public double ToNative(double display)
        {
            return (display - Offset) / Factor;
        }

        /// <summary>Extra decimals needed so converted values keep their resolution (kPa -> psi: +1).</summary>
        public int ExtraDecimals
        {
            get
            {
                double f = Math.Abs(Factor);
                if (f >= 1 || f == 0)
                    return 0;
                return Math.Min(4, (int)Math.Ceiling(-Math.Log10(f) - 1e-9));
            }
        }

        public override string ToString()
        {
            return NativeText + " -> " + DisplayText + " (x" + Factor.ToString(CultureInfo.InvariantCulture) +
                (Offset != 0 ? " + " + Offset.ToString(CultureInfo.InvariantCulture) : "") + ")";
        }
    }

    /// <summary>
    /// Metric/imperial display conversion. Definitions keep their native units; the Tuner converts values,
    /// units, min/max and axis headers for display, and converts typed values back before saving.
    /// Catalogue: XML\Common\UnitSystems.xml
    /// </summary>
    public static class UnitConverter
    {
        public const string CatalogFileName = "UnitSystems.xml";

        private static UnitCatalog catalog = new UnitCatalog();
        private static Dictionary<string, UnitDef> aliasIndex = new Dictionary<string, UnitDef>(StringComparer.OrdinalIgnoreCase);
        private static Dictionary<string, UnitDef> idIndex = new Dictionary<string, UnitDef>(StringComparer.OrdinalIgnoreCase);
        private static Dictionary<string, DisplayConversion> cache = new Dictionary<string, DisplayConversion>();
        private static readonly object locker = new object();
        private static UnitSystemSelection? systemOverride;

        /// <summary>Selected system. Normally AppSettings.TunerUnitSystem; settable for tests.</summary>
        public static UnitSystemSelection CurrentSystem
        {
            get
            {
                if (systemOverride.HasValue)
                    return systemOverride.Value;
                try
                {
                    if (Upatcher.AppSettings != null)
                        return Upatcher.AppSettings.TunerUnitSystem;
                }
                catch { }
                return UnitSystemSelection.Native;
            }
            set
            {
                systemOverride = value;
                ClearCache();
            }
        }

        public static bool Active { get { return CurrentSystem != UnitSystemSelection.Native && catalog.Units.Count > 0; } }

        public static UnitCatalog Catalog { get { return catalog; } }

        public static void Load(string fileName)
        {
            UnitCatalog cat = new UnitCatalog();
            if (!string.IsNullOrEmpty(fileName) && File.Exists(fileName))
            {
                XmlSerializer reader = new XmlSerializer(typeof(UnitCatalog));
                using (StreamReader sr = new StreamReader(fileName))
                    cat = (UnitCatalog)reader.Deserialize(sr);
            }
            SetCatalog(cat);
        }

        public static void SetCatalog(UnitCatalog cat)
        {
            lock (locker)
            {
                catalog = cat ?? new UnitCatalog();
                aliasIndex = new Dictionary<string, UnitDef>(StringComparer.OrdinalIgnoreCase);
                idIndex = new Dictionary<string, UnitDef>(StringComparer.OrdinalIgnoreCase);
                foreach (UnitDef u in catalog.Units)
                {
                    if (string.IsNullOrEmpty(u.Id))
                        continue;
                    idIndex[u.Id] = u;
                    if (!aliasIndex.ContainsKey(Normalize(u.Id)))
                        aliasIndex[Normalize(u.Id)] = u;
                    if (string.IsNullOrEmpty(u.Aliases))
                        continue;
                    foreach (string a in u.Aliases.Split(';'))
                    {
                        string key = Normalize(a);
                        if (key.Length > 0 && !aliasIndex.ContainsKey(key))
                            aliasIndex[key] = u;
                    }
                }
                cache.Clear();
            }
        }

        public static void ClearCache()
        {
            lock (locker)
                cache.Clear();
        }

        /// <summary>Conversion for a table, or null when its values are shown as defined.</summary>
        public static DisplayConversion For(TableData td)
        {
            if (td == null)
                return null;
            switch (td.OutputType)
            {
                case OutDataType.Float:
                case OutDataType.Int:
                    return For(td.Units);
                default:
                    return null;    //Hex, Text, Flag, Bitmap, Filename...
            }
        }

        /// <summary>Conversion for a unit text, or null when it is not converted in the current system.</summary>
        public static DisplayConversion For(string unitText)
        {
            UnitSystemSelection sys = CurrentSystem;
            if (sys == UnitSystemSelection.Native || string.IsNullOrWhiteSpace(unitText))
                return null;
            string key = ((int)sys).ToString() + "|" + unitText;
            lock (locker)
            {
                DisplayConversion dc;
                if (cache.TryGetValue(key, out dc))
                    return dc;
                dc = Resolve(unitText.Trim(), sys);
                cache[key] = dc;
                return dc;
            }
        }

        /// <summary>Unit text shown for a native unit text.</summary>
        public static string DisplayUnits(string unitText)
        {
            DisplayConversion dc = For(unitText);
            return dc != null ? dc.DisplayText : unitText;
        }

        /// <summary>
        /// Convert one axis header label such as "Deg C -40", "40 kPa" or "MPH".
        /// Labels without a known unit (plain numbers, text) are returned unchanged.
        /// </summary>
        public static string ConvertHeaderLabel(string label)
        {
            if (string.IsNullOrEmpty(label) || CurrentSystem == UnitSystemSelection.Native)
                return label;
            string trimmed = label.Trim();
            Match m = headerRegex.Match(trimmed);
            if (m.Success)
            {
                string pre = m.Groups["pre"].Value.Trim();
                string post = m.Groups["post"].Value.Trim();
                string numTxt = m.Groups["num"].Value;
                string unitTxt = pre.Length > 0 ? pre : post;
                if (unitTxt.Length == 0 || (pre.Length > 0 && post.Length > 0))
                    return label;
                DisplayConversion dc = For(unitTxt);
                double num;
                if (dc == null || !double.TryParse(numTxt, NumberStyles.Float, CultureInfo.InvariantCulture, out num))
                    return label;
                //At least one decimal: -28 degC = -18.4 degF (trailing zeros are not shown)
                string newNum = FormatNumber(dc.ToDisplay(num), Math.Max(1, CountDecimals(numTxt) + dc.ExtraDecimals));
                return pre.Length > 0 ? dc.DisplayText + " " + newNum : newNum + " " + dc.DisplayText;
            }
            DisplayConversion only = For(trimmed);
            if (only != null)
                return only.DisplayText;
            return label;
        }

        public static string FormatNumber(double value, int decimals)
        {
            decimals = Math.Max(0, Math.Min(6, decimals));
            string fmt = decimals == 0 ? "0" : "0." + new string('#', decimals);
            string s = value.ToString(fmt, CultureInfo.InvariantCulture);
            return s == "-0" ? "0" : s;
        }

        private static readonly Regex headerRegex = new Regex(
            @"^(?<pre>[^\d+\-.]*?)\s*(?<num>[+\-]?(\d+(\.\d*)?|\.\d+))\s*(?<post>[^\d]*)$", RegexOptions.Compiled);

        private static int CountDecimals(string numTxt)
        {
            int p = numTxt.IndexOf('.');
            return p < 0 ? 0 : numTxt.Length - p - 1;
        }

        private static string Normalize(string s)
        {
            if (s == null)
                return "";
            return Regex.Replace(s.Trim(), @"\s+", " ");
        }

        private static UnitDef Lookup(string text)
        {
            if (text == null)
                return null;
            string key = Normalize(text);
            UnitDef u;
            if (aliasIndex.TryGetValue(key, out u))
                return u;
            //"(km/h)" -> "km/h"
            if (key.Length > 2 && key[0] == '(' && key[key.Length - 1] == ')' && key.IndexOf(')') == key.Length - 1)
            {
                if (aliasIndex.TryGetValue(Normalize(key.Substring(1, key.Length - 2)), out u))
                    return u;
            }
            return null;
        }

        /// <summary>Rule converting unit u into the selected system, as (factor, offset, target). Null if none.</summary>
        private static bool FindRule(UnitDef u, UnitSystemSelection sys, out double factor, out double offset, out UnitDef target)
        {
            factor = 1; offset = 0; target = null;
            if (u == null || u.InSystem(sys) || (!u.IsMetric && !u.IsImperial))
                return false;
            foreach (UnitConversionRule r in catalog.Conversions)
            {
                if (!r.Enabled || r.Factor == 0 || !string.Equals(r.From, u.Id, StringComparison.OrdinalIgnoreCase))
                    continue;
                UnitDef t;
                if (idIndex.TryGetValue(r.To ?? "", out t) && t.InSystem(sys))
                {
                    factor = r.Factor; offset = r.Offset; target = t;
                    return true;
                }
            }
            foreach (UnitConversionRule r in catalog.Conversions)
            {
                if (!r.Enabled || r.Factor == 0 || !string.Equals(r.To, u.Id, StringComparison.OrdinalIgnoreCase))
                    continue;
                UnitDef t;
                if (idIndex.TryGetValue(r.From ?? "", out t) && t.InSystem(sys))
                {
                    factor = 1 / r.Factor; offset = -r.Offset / r.Factor; target = t;
                    return true;
                }
            }
            return false;
        }

        private static DisplayConversion Resolve(string text, UnitSystemSelection sys)
        {
            double f, o;
            UnitDef target;

            //1. Whole text is a known unit
            UnitDef u = Lookup(text);
            if (u != null)
            {
                if (FindRule(u, sys, out f, out o, out target))
                    return new DisplayConversion { Factor = f, Offset = o, NativeText = text, DisplayText = target.Name };
                return null;
            }

            //2. Unit with a comment: "ms (pulse width)", "g/s (MAF)"
            Match cm = Regex.Match(text, @"^(?<u>.+?)\s*(?<c>\([^()]*\))$");
            if (cm.Success)
            {
                UnitDef bu = Lookup(cm.Groups["u"].Value);
                if (bu != null && FindRule(bu, sys, out f, out o, out target))
                    return new DisplayConversion { Factor = f, Offset = o, NativeText = text, DisplayText = target.Name + " " + cm.Groups["c"].Value };
                if (bu != null)
                    return null;
            }

            //3. Compound: "km/h per update", "kPa per Nm", "EQ per degC", "Pulses/Mile", "Grad C/s"
            //   Rates and differences: factor only, no offset.
            //   Alternatives ("km/h or mph", "TRUE|FALSE") are not units.
            if (text.IndexOf(" or ", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf('|') >= 0)
                return null;
            DisplayConversion best = null;
            int bestScore = -1;
            int bestMatched = -1;
            foreach (Split sp in Splits(text))
            {
                UnitDef lu = Lookup(sp.Left);
                UnitDef ru = Lookup(sp.Right);
                if (lu == null && ru == null)
                    continue;
                double fl = 1, fr = 1, dummy;
                UnitDef lt = null, rt = null;
                bool lConv = lu != null && FindRule(lu, sys, out fl, out dummy, out lt);
                bool rConv = ru != null && FindRule(ru, sys, out fr, out dummy, out rt);
                if (!lConv && !rConv)
                    continue;
                int score = (lu != null ? 1 : 0) + (ru != null ? 1 : 0);
                int matched = (lu != null ? sp.Left.Length : 0) + (ru != null ? sp.Right.Length : 0) + (sp.IsPer ? 1 : 0);
                if (score < bestScore || (score == bestScore && matched <= bestMatched))
                    continue;
                string left = lConv ? KeepParens(sp.Left, lt.Name) : sp.Left;
                string right = rConv ? KeepParens(sp.Right, rt.Name) : sp.Right;
                best = new DisplayConversion
                {
                    Factor = (lConv ? fl : 1) / (rConv ? fr : 1),
                    Offset = 0,
                    NativeText = text,
                    DisplayText = left + sp.Separator + right
                };
                bestScore = score;
                bestMatched = matched;
            }
            return best;
        }

        /// <summary>"(kg/h)" -> "(lb/h)": keep parentheses of the original side.</summary>
        private static string KeepParens(string original, string name)
        {
            string t = original.Trim();
            if (t.Length > 2 && t[0] == '(' && t[t.Length - 1] == ')')
                return "(" + name + ")";
            return name;
        }

        private struct Split
        {
            public string Left;
            public string Right;
            public string Separator;
            public bool IsPer;
        }

        private static IEnumerable<Split> Splits(string text)
        {
            int idx = 0;
            while ((idx = text.IndexOf(" per ", idx, StringComparison.OrdinalIgnoreCase)) > 0)
            {
                yield return new Split { Left = text.Substring(0, idx).Trim(), Right = text.Substring(idx + 5).Trim(), Separator = " per ", IsPer = true };
                idx += 5;
            }
            int depth = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '(') depth++;
                else if (c == ')') depth--;
                else if (c == '/' && depth == 0 && i > 0 && i < text.Length - 1)
                {
                    string l = text.Substring(0, i).Trim();
                    string r = text.Substring(i + 1).Trim();
                    if (l.Length > 0 && r.Length > 0)
                    {
                        bool spaced = text[i - 1] == ' ' || text[i + 1] == ' ';
                        yield return new Split { Left = l, Right = r, Separator = spaced ? " / " : "/", IsPer = false };
                    }
                }
            }
        }
    }
}
