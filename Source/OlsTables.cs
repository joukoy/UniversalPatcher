using System;
using System.Collections.Generic;
using System.Linq;
using OlsFormat;
using static Upatcher;

namespace UniversalPatcher
{
    /// <summary>
    /// .ols/.kp maps as UniversalPatcher tables (the parser, OlsFile.cs, is shared with A2LReader).
    /// </summary>
    public static class OlsTables
    {

        /// <summary>
        /// Maps as UniversalPatcher tables. Data is column major (y index runs fastest), checked on the sample files.
        /// Maps whose data is not inside an image of imageSize bytes (RAM variables etc.) are skipped; imageSize 0 = no check.
        /// Axes with an address become tables of their own (category AXIS) linked with "Table: name".
        /// </summary>
        public static List<TableData> ToTableDatas(this OlsFile ols, string os, int imageSize, out int skipped)
        {
            List<TableData> tds = new List<TableData>();
            Dictionary<string, int> names = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            Func<string, string> unique = n =>
            {
                int c;
                if (!names.TryGetValue(n, out c))
                {
                    names[n] = 1;
                    return n;
                }
                names[n] = c + 1;
                string u = n + "_" + (c + 1).ToString();
                while (names.ContainsKey(u))
                    u += "_";
                names[u] = 1;
                return u;
            };
            skipped = 0;
            foreach (OlsFile.Map m in ols.Maps)
            {
                if (m.Columns < 1 || m.Rows < 1 || m.Columns * m.Rows > 0x10000)
                {
                    skipped++;
                    continue;
                }
                long size = (long)m.Columns * m.Rows * m.ElementSize;
                if (imageSize > 0 && m.Address + size > imageSize)
                {
                    skipped++;
                    continue;
                }
                TableData td = new TableData();
                td.OS = os ?? "";
                td.TableName = unique(m.DisplayName);
                string desc = "";
                if (!string.IsNullOrEmpty(m.Name) && m.Description.Length > 0 && m.Description != m.Name)
                    desc = m.Description;
                if (UsefulText(m.Label) && m.Label != m.Description)
                    desc += (desc.Length > 0 ? Environment.NewLine : "") + m.Label;
                if (m.OtherNames != null)
                    foreach (string n in m.OtherNames)
                        if (UsefulText(n) && n != td.TableName && n != m.Description && !desc.Contains(n))
                            desc += (desc.Length > 0 ? Environment.NewLine : "") + n;
                td.TableDescription = desc;
                List<string> folders = ols.FolderNames(m);
                td.Category = folders.Count > 0 ? folders[0] : (m.Type == "MAP" ? "Maps" : (m.Type == "CURVE" ? "Curves" : "Values"));
                if (folders.Count > 1)
                    td.ExtraCategories = string.Join(" - ", folders.Skip(1).ToArray());
                td.Address = m.Address.ToString("X");
                td.Columns = (ushort)m.Columns;
                td.Rows = (ushort)m.Rows;
                td.RowMajor = false;
                td.DataType = DataTypeOf(m.ElementSize, m.Signed, m.Float);
                td.ByteOrder = ByteOrderOf(m.DataType, m.ElementSize, m.BigEndian);
                td.Math = m.Reciprocal ? ReciprocalMath(m.Scale, m.Divider, m.Offset) : MathText(m.Scale, m.Offset);
                td.Decimals = m.Decimals >= 0 && m.Decimals <= 9 ? (ushort)m.Decimals : DecimalsOf(m.Scale, m.Offset, m.Float);
                td.Units = UsefulText(m.Unit) ? m.Unit : "";
                td.OutputType = m.Radix == 16 && !m.Float ? OutDataType.Hex : OutDataType.Float;
                td.Min = double.MinValue;
                td.Max = double.MaxValue;
                td.Origin = "ols";
                td.originfile = ols.FileName;
                if (m.Enums != null && m.Enums.Count > 0)
                    td.Values = "Enum: " + string.Join(",", m.Enums.Select(e => e.Key.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" +
                        e.Value.Replace(",", ";").Trim()).ToArray());
                td.ColumnHeaders = AxisHeader(ols, m.XAxis, m.Columns, td.TableName + " X", os, imageSize, tds, unique);
                td.RowHeaders = AxisHeader(ols, m.YAxis, m.Rows, td.TableName + " Y", os, imageSize, tds, unique);
                tds.Add(td);
            }
            return tds;
        }

        private static string AxisHeader(OlsFile ols, OlsFile.Axis ax, int count, string tableName, string os, int imageSize, List<TableData> tds, Func<string, string> unique)
        {
            if (ax == null || count < 2)
                return "";
            string units = UsefulText(ax.Unit) ? ax.Unit : "";
            //Labels stored in the project: text, values, or computed from the index
            List<string> labels = OlsFile.AxisLabels(ax, count);
            if (labels != null)
                return labels.Count == 0 ? units : (units.Length > 0 ? units.Replace(",", ";") + " " : "") +
                    string.Join(",", labels.Select(l => l.Replace(",", ";")).ToArray());
            if (!ax.HasAddress || (imageSize > 0 && ax.Address + (long)count * ax.ElementSize > imageSize))
                return units;
            TableData td = new TableData();
            td.OS = os ?? "";
            td.TableName = unique(tableName);
            td.TableDescription = UsefulText(ax.Name) ? ax.Name : "";
            td.Category = "AXIS";
            td.Address = ax.Address.ToString("X");
            td.Columns = 1;
            td.Rows = (ushort)count;
            td.RowMajor = false;
            td.DataType = DataTypeOf(ax.ElementSize, ax.Signed, ax.Float);
            td.ByteOrder = ByteOrderOf(ax.DataType, ax.ElementSize, ax.BigEndian);
            td.Math = MathText(ax.Scale, ax.Offset);
            td.Decimals = ax.Decimals >= 0 && ax.Decimals <= 9 ? (ushort)ax.Decimals : DecimalsOf(ax.Scale, ax.Offset, ax.Float);
            td.Units = units;
            td.OutputType = OutDataType.Float;
            td.Min = double.MinValue;
            td.Max = double.MaxValue;
            td.Origin = "ols";
            td.originfile = ols.FileName;
            tds.Add(td);
            return "Table: " + td.TableName;
        }

        private static InDataType DataTypeOf(int size, bool signed, bool isFloat)
        {
            switch (size)
            {
                case 1: return signed ? InDataType.SBYTE : InDataType.UBYTE;
                case 2: return signed ? InDataType.SWORD : InDataType.UWORD;
                case 4: return isFloat ? InDataType.FLOAT32 : (signed ? InDataType.INT32 : InDataType.UINT32);
                case 8: return isFloat ? InDataType.FLOAT64 : (signed ? InDataType.INT64 : InDataType.UINT64);
            }
            return InDataType.UNKNOWN;
        }

        private static bool UsefulText(string s)
        {
            return !string.IsNullOrEmpty(s) && s != "-" && s != "?" && s.Trim().Length > 0;
        }

        private static Byte_Order ByteOrderOf(uint dt, int size, bool bigEndian)
        {
            if (dt == 0 || size < 2)
                return Byte_Order.PlatformOrder;
            return bigEndian ? Byte_Order.MSB : Byte_Order.LSB;
        }

        private static string MathText(double scale, double offset)
        {
            if (scale == 0 || double.IsNaN(scale) || double.IsInfinity(scale))
                scale = 1;
            if (double.IsNaN(offset) || double.IsInfinity(offset))
                offset = 0;
            string m = "X";
            if (scale != 1)
                m += "*" + scale.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
            if (offset != 0)
                m += (offset > 0 ? "+" : "-") + Math.Abs(offset).ToString("R", System.Globalization.CultureInfo.InvariantCulture);
            return m;
        }

        /// <summary>Reciprocal map: value = Scale / (Divider + raw) + Offset.</summary>
        private static string ReciprocalMath(double scale, double divider, double offset)
        {
            System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture;
            string m = scale.ToString("R", ci) + "/(" + (divider != 0 ? divider.ToString("R", ci) + "+" : "") + "X)";
            if (offset != 0)
                m += (offset > 0 ? "+" : "-") + Math.Abs(offset).ToString("R", ci);
            return m;
        }

        private static ushort DecimalsOf(double scale, double offset, bool isFloat)
        {
            if (isFloat)
                return 3;
            double s = Math.Abs(scale);
            if (s == 0 || double.IsNaN(s) || double.IsInfinity(s))
                return 0;
            if (s == Math.Floor(s) && offset == Math.Floor(offset))
                return 0;
            int d = (int)Math.Ceiling(-Math.Log10(s));
            if (d < 1) d = 1;
            if (d > 6) d = 6;
            return (ushort)d;
        }
    }
}
