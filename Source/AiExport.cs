using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using static Upatcher;

namespace UniversalPatcher
{
    //Text for "Copy for AI": tables, compares and histograms as plain text with a question.
    //Nothing is sent anywhere, the user pastes the text into the AI chat they use.
    public static class AiExport
    {
        public const int MaxFullTables = 10;        //Tables with all values
        public const int MaxSummaryTables = 300;    //Tables with one summary line
        public const int MaxCells = 4000;           //Bigger tables: definition only
        public const int MaxDiffCells = 1000;       //Bigger compared tables: no difference grid
        private static readonly CultureInfo inv = CultureInfo.InvariantCulture;

        public static string PlatformLine(PcmFile pcm)
        {
            if (pcm == null)
                return "";
            return "Platform: " + pcm.configFile + ", OS " + pcm.OS;
        }

        //Table definition lines (no values)
        public static string TableDefinition(TableData td)
        {
            StringBuilder sb = new StringBuilder();
            Action<string, string> add = (k, txt) => { if (!string.IsNullOrWhiteSpace(txt)) sb.AppendLine(k + ": " + txt.Trim()); };
            add("Category", td.Category);
            add("Description", td.TableDescription);
            add("More description", td.ExtraDescription);
            add("Units", td.Units);
            add("Math (raw X -> shown value)", td.Math);
            add("Data type", td.DataType.ToString() + (string.IsNullOrEmpty(td.BitMask) ? "" : ", bit mask " + td.BitMask));
            add("Output type", td.OutputType.ToString());
            add("Min / Max", td.Min.ToString(inv) + " / " + td.Max.ToString(inv));
            add("Size", td.Rows.ToString() + " rows x " + td.Columns.ToString() + " columns");
            add("Column axis (X)", AxisSource(td.ColumnHeaders));
            add("Row axis (Y)", AxisSource(td.RowHeaders));
            return sb.ToString();
        }

        //Definition and all values of one table
        public static string TableText(TableData td, PcmFile pcm)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== Table: " + td.TableName);
            sb.Append(TableDefinition(td));
            int cells = td.Rows * td.Columns;
            if (cells > MaxCells)
            {
                sb.AppendLine("(table has " + cells.ToString() + " cells, values left out)");
                return sb.ToString();
            }
            double[,] v = ReadValues(td, pcm);
            sb.AppendLine("Values (tab separated; first line = column headers, first column = row headers):");
            sb.Append(Grid(Axis(td.ColumnHeaders, td.Columns, pcm), Axis(td.RowHeaders, td.Rows, pcm), (r, c) => Fmt(v[r, c], td.Decimals)));
            return sb.ToString();
        }

        public static double[,] ReadValues(TableData td, PcmFile pcm)
        {
            double[,] v = new double[td.Rows, td.Columns];
            for (int r = 0; r < td.Rows; r++)
                for (int c = 0; c < td.Columns; c++)
                    v[r, c] = GetValue(pcm.buf, td.CellAddress(r, c), td, 0, pcm);
            return v;
        }

        public static string Fmt(double v, int decimals)
        {
            if (double.IsNaN(v) || double.IsInfinity(v))
                return "";
            string fmt = "0." + new string('#', Math.Max(1, Math.Min(6, decimals)));
            return v.ToString(fmt, inv);
        }

        //Tab separated grid: first line column headers, each row starts with its row header
        public static string Grid(string[] cHeaders, string[] rHeaders, Func<int, int, string> cell)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder line = new StringBuilder();
            for (int c = 0; c < cHeaders.Length; c++)
                line.Append('\t').Append(cHeaders[c]);
            sb.AppendLine(line.ToString());
            for (int r = 0; r < rHeaders.Length; r++)
            {
                line.Clear();
                line.Append(rHeaders[r]);
                for (int c = 0; c < cHeaders.Length; c++)
                    line.Append('\t').Append(cell(r, c));
                sb.AppendLine(line.ToString());
            }
            return sb.ToString();
        }

        public static string AxisSource(string hdr)
        {
            if (string.IsNullOrWhiteSpace(hdr))
                return "";
            string h = hdr.Trim();
            string l = h.ToLower();
            if (l.StartsWith("table:") || l.StartsWith("guid:"))
                return "values of table " + h.Substring(h.IndexOf(':') + 1);
            return "";
        }

        public static string[] Axis(string hdr, int count, PcmFile pcm)
        {
            string[] res = new string[count];
            for (int i = 0; i < count; i++)
                res[i] = i.ToString();
            if (string.IsNullOrWhiteSpace(hdr))
                return res;
            string h = hdr.Trim();
            string l = h.ToLower();
            string[] parts;
            if (l.StartsWith("table:") || l.StartsWith("guid:"))
            {
                TableData headerTd = pcm == null ? null : pcm.GetTdbyHeader(h);
                parts = headerTd == null ? new string[0] : LoadHeaderFromTable(headerTd, count, pcm);
            }
            else
                parts = h.Split(',');
            for (int i = 0; i < count && i < parts.Length; i++)
                if (parts[i] != null && parts[i].Trim().Length > 0)
                    res[i] = parts[i].Trim();
            return res;
        }

        //Selected tables with a question: explain or check
        public static string TablesPrompt(List<TableData> tds, PcmFile pcm, bool check)
        {
            string s = tds.Count > 1 ? "s" : "";
            StringBuilder sb = new StringBuilder();
            if (check)
            {
                sb.AppendLine("I am tuning an engine/transmission control module calibration with UniversalPatcher. Please check the table" + s + " below:");
                sb.AppendLine("- anything that looks like a mistake: a single cell far from its neighbours, steps or noise in an otherwise smooth surface, values outside Min/Max, axes that are not in order, units or signs that do not fit the description");
                sb.AppendLine("- whether the shape makes sense for what the table does");
                sb.AppendLine("List the cells you would look at (row and column header) and why. Do not suggest new values unless I ask; I decide the changes.");
            }
            else
            {
                sb.AppendLine("I am working on an engine/transmission control module calibration with UniversalPatcher. Please explain the table" + s + " below:");
                sb.AppendLine("- what it most likely controls and how the module uses it (the inputs on the axes, what the values mean)");
                sb.AppendLine("- what the shape of the data says (trends, flat areas, unusual cells)");
                sb.AppendLine("- related tables I should look at together with it");
                sb.AppendLine("If the name and the data are not enough to be sure, say what you are guessing.");
            }
            sb.AppendLine();
            sb.AppendLine(PlatformLine(pcm));
            int n = 0;
            foreach (TableData td in tds)
            {
                if (++n > MaxFullTables)
                {
                    sb.AppendLine();
                    sb.AppendLine("(" + (tds.Count - MaxFullTables).ToString() + " more selected tables left out)");
                    break;
                }
                sb.AppendLine();
                sb.Append(TableText(td, pcm));
            }
            return sb.ToString();
        }

        //Selected tables in the current file (A) against the same tables in the compare file (B)
        public static string ComparePrompt(List<TableData> tds, PcmFile pcmA, PcmFile pcmB)
        {
            StringBuilder body = new StringBuilder();
            List<string> unchanged = new List<string>();
            List<string> missing = new List<string>();
            List<string> summaries = new List<string>();
            int full = 0;
            int changedCount = 0;
            foreach (TableData tdA in tds)
            {
                TableData tdB = FindTableData(tdA, pcmB.tableDatas);
                if (tdB == null)
                {
                    missing.Add(tdA.TableName);
                    continue;
                }
                bool sameShape = tdA.Rows == tdB.Rows && tdA.Columns == tdB.Columns;
                int cellsA = tdA.Rows * tdA.Columns;
                int cellsB = tdB.Rows * tdB.Columns;
                if (cellsA > MaxCells || cellsB > MaxCells)
                {
                    changedCount++;
                    summaries.Add(tdA.TableName + ": " + cellsA.ToString() + " cells, too big to compare here");
                    continue;
                }
                double[,] a = ReadValues(tdA, pcmA);
                double[,] b = ReadValues(tdB, pcmB);
                string[] cA = Axis(tdA.ColumnHeaders, tdA.Columns, pcmA);
                string[] rA = Axis(tdA.RowHeaders, tdA.Rows, pcmA);
                string[] cB = Axis(tdB.ColumnHeaders, tdB.Columns, pcmB);
                string[] rB = Axis(tdB.RowHeaders, tdB.Rows, pcmB);
                bool axesSame = sameShape && cA.SequenceEqual(cB) && rA.SequenceEqual(rB);
                int diffCells = 0;
                double maxDiff = 0;
                if (sameShape)
                {
                    for (int r = 0; r < tdA.Rows; r++)
                        for (int c = 0; c < tdA.Columns; c++)
                        {
                            double d = a[r, c] - b[r, c];
                            if (Fmt(a[r, c], tdA.Decimals) != Fmt(b[r, c], tdA.Decimals))
                            {
                                diffCells++;
                                if (Math.Abs(d) > Math.Abs(maxDiff))
                                    maxDiff = d;
                            }
                        }
                    if (diffCells == 0 && axesSame)
                    {
                        unchanged.Add(tdA.TableName);
                        continue;
                    }
                }
                changedCount++;
                if (full >= MaxFullTables)
                {
                    if (summaries.Count < MaxSummaryTables)
                    {
                        if (sameShape)
                            summaries.Add(tdA.TableName + ": " + diffCells.ToString() + " of " + cellsA.ToString() + " cells differ, biggest A-B " + Fmt(maxDiff, tdA.Decimals) + " " + (tdA.Units ?? "").Trim()
                                + ", A " + Fmt(Min(a), tdA.Decimals) + ".." + Fmt(Max(a), tdA.Decimals) + ", B " + Fmt(Min(b), tdA.Decimals) + ".." + Fmt(Max(b), tdA.Decimals)
                                + (axesSame ? "" : ", axes differ"));
                        else
                            summaries.Add(tdA.TableName + ": size differs, A " + tdA.Rows + "x" + tdA.Columns + ", B " + tdB.Rows + "x" + tdB.Columns);
                    }
                    continue;
                }
                full++;
                body.AppendLine();
                body.AppendLine("=== Table: " + tdA.TableName);
                body.Append(TableDefinition(tdA));
                if (sameShape)
                    body.AppendLine("Changed cells: " + diffCells.ToString() + " of " + cellsA.ToString() + (axesSame ? "" : " (axis values differ)"));
                else
                    body.AppendLine("Size differs: A " + tdA.Rows + "x" + tdA.Columns + ", B " + tdB.Rows + "x" + tdB.Columns);
                body.AppendLine("A values:");
                body.Append(Grid(cA, rA, (r, c) => Fmt(a[r, c], tdA.Decimals)));
                body.AppendLine("B values:");
                body.Append(Grid(cB, rB, (r, c) => Fmt(b[r, c], tdB.Decimals)));
                if (sameShape && cellsA <= MaxDiffCells)
                {
                    body.AppendLine("Difference A - B (empty = same):");
                    body.Append(Grid(cA, rA, (r, c) => Fmt(a[r, c], tdA.Decimals) == Fmt(b[r, c], tdA.Decimals) ? "" : Fmt(a[r, c] - b[r, c], tdA.Decimals)));
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("I am working on an engine/transmission control module calibration with UniversalPatcher. A is the file I am working on, B is the compare file (often the stock or an earlier file). Please look at the differences below:");
            sb.AppendLine("- what each change most likely does to how the engine/transmission behaves");
            sb.AppendLine("- changes that look risky or like a mistake (single odd cells, steps, values near Min/Max, changes that do not fit together with the other tables)");
            sb.AppendLine("- related tables that usually change together with these, if they are not in the list");
            sb.AppendLine("If the name and the data are not enough to be sure, say what you are guessing.");
            sb.AppendLine();
            sb.AppendLine("A: " + System.IO.Path.GetFileName(pcmA.FileName) + "  (" + PlatformLine(pcmA) + ")");
            sb.AppendLine("B: " + System.IO.Path.GetFileName(pcmB.FileName) + "  (" + PlatformLine(pcmB) + ")");
            sb.AppendLine("Compared " + tds.Count.ToString() + " tables: " + changedCount.ToString() + " differ, " + unchanged.Count.ToString() + " same, " + missing.Count.ToString() + " not found in B");
            sb.Append(body);
            if (summaries.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("More tables that differ (summary only):");
                foreach (string line in summaries)
                    sb.AppendLine("- " + line);
                if (changedCount - full > summaries.Count)
                    sb.AppendLine("(" + (changedCount - full - summaries.Count).ToString() + " more left out)");
            }
            if (missing.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Not found in B: " + string.Join(", ", missing.Take(50)) + (missing.Count > 50 ? ", ..." : ""));
            }
            return sb.ToString();
        }

        private static double Min(double[,] v) { double m = double.MaxValue; foreach (double d in v) if (d < m) m = d; return m; }
        private static double Max(double[,] v) { double m = double.MinValue; foreach (double d in v) if (d > m) m = d; return m; }

        //Histogram: logged value per cell (average, hits, min, max) and the table it was built on
        public static string HistogramPrompt(string[] cHeaders, string[] rHeaders, Histogram.HitData[,] hits, Histogram.HistogramSetup setup,
            int decimals, TableData td, PcmFile pcm, string logFile)
        {
            int rows = rHeaders.Length;
            int cols = cHeaders.Length;
            int total = 0;
            int usedCells = 0;
            foreach (Histogram.HitData hd in hits)
                if (hd != null && hd.Values.Count > 0)
                {
                    total += hd.Values.Count;
                    usedCells++;
                }
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("I am tuning an engine/transmission control module calibration with UniversalPatcher. Below is a histogram made from a datalog: the logged value is averaged in each cell of the table axes. Please:");
            sb.AppendLine("- tell where the engine/transmission ran most (cells with many hits) and which cells have no or too few hits to trust");
            sb.AppendLine("- explain what the averages say about the table" + (td == null ? "" : " values") + ": which areas look off and in which direction they would need to change, and how sure you are (count of hits, spread between min and max)");
            sb.AppendLine("- anything in the data that looks like a logging problem rather than a calibration problem");
            sb.AppendLine("Do not give final new table values unless I ask; I decide the changes.");
            sb.AppendLine();
            if (pcm != null)
                sb.AppendLine(PlatformLine(pcm));
            if (setup != null)
            {
                sb.AppendLine("X (columns): " + setup.XParameter);
                sb.AppendLine("Y (rows): " + setup.YParameter);
                sb.AppendLine("Logged value: " + setup.ValueParameter);
                if (!string.IsNullOrWhiteSpace(setup.SkipParameter))
                    sb.AppendLine("Samples skipped when " + setup.SkipParameter + " = " + setup.SkipValue.ToString(inv));
                sb.AppendLine("Colour limits used: low < " + setup.LowValue.ToString(inv) + ", high > " + setup.HighValue.ToString(inv));
            }
            if (!string.IsNullOrWhiteSpace(logFile))
                sb.AppendLine("Log file: " + System.IO.Path.GetFileName(logFile));
            sb.AppendLine("Samples in cells: " + total.ToString() + ", cells with hits: " + usedCells.ToString() + " of " + (rows * cols).ToString());
            if (rows * cols > MaxCells)
            {
                sb.AppendLine("(histogram has " + (rows * cols).ToString() + " cells, values left out)");
                return sb.ToString();
            }
            sb.AppendLine();
            sb.AppendLine("Average of logged value (empty = no hits):");
            sb.Append(Grid(cHeaders, rHeaders, (r, c) => hits[r, c] == null || hits[r, c].Values.Count == 0 ? "" : Fmt(hits[r, c].CurrentAverage, decimals)));
            sb.AppendLine("Hits per cell:");
            sb.Append(Grid(cHeaders, rHeaders, (r, c) => hits[r, c] == null ? "0" : hits[r, c].Values.Count.ToString()));
            sb.AppendLine("Min / max of logged value:");
            sb.Append(Grid(cHeaders, rHeaders, (r, c) => hits[r, c] == null || hits[r, c].Values.Count == 0 ? "" : Fmt(hits[r, c].Values.Min(), decimals) + "/" + Fmt(hits[r, c].Values.Max(), decimals)));
            if (td != null && pcm != null && pcm.buf != null)
            {
                sb.AppendLine();
                sb.AppendLine("The table the histogram is built on (same axes, axis values may be shown in other units):");
                sb.Append(TableText(td, pcm));
            }
            return sb.ToString();
        }
    }
}
