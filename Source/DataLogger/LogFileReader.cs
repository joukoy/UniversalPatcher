using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using static Upatcher;
using static Helpers;
using static LoggerUtils;
using static UniversalPatcher.DataLogger;

namespace UniversalPatcher
{
    /// <summary>
    /// Reads a saved log file (UPX logfile or plain CSV) on its own.
    /// It does not touch the state of the live DataLogger (SelectedPids, LogPids, current log file,
    /// log reader), so a log can be opened for viewing while the logger and the dashboard are in use.
    ///
    /// Rows are returned as lazily decoded LogData objects: the file contains the raw values and the
    /// conversions are calculated when the values are asked (LogData.GetValue / GetStringValue).
    ///
    /// Not thread safe: use one instance from one thread.
    /// </summary>
    public sealed class LogFileReader : IDisposable
    {
        private StreamReader reader;
        private readonly List<long> rowOffsets = new List<long>();

        // CSV import state (used only when csvMode is true)
        private bool csvMode;
        private string csvSeparator = ";";
        private int csvTimestampCols = 1;
        private int csvElapsedIndex = -1;
        private TimestampFormat csvTsf;
        private DateTime csvStartTime = DateTime.MinValue;
        private long csvPrevTicks;
        private DateTime csvBaseTime;

        public string FileName { get; private set; }

        /// <summary>True when the file is a plain CSV, false when it is a UPX logfile.</summary>
        public bool IsCsv { get { return csvMode; } }

        /// <summary>The columns of the file. Index i matches LogData.Values[i].</summary>
        public LogParam.PidSettings[] Pids { get; private set; } = new LogParam.PidSettings[0];

        /// <summary>Number of data rows.</summary>
        public int RowCount { get { return rowOffsets.Count; } }

        /// <summary>Time between two rows (measured from the first rows), zero if unknown.</summary>
        public TimeSpan StepTime { get; private set; }

        /// <summary>
        /// Number of the pids the user selected. They are the first SelectedCount columns, the rest are
        /// hidden sub-pids of math pids. Older logfiles do not tell it, then all pids are counted.
        /// </summary>
        public int SelectedCount { get; private set; }

        /// <summary>Returns true when the file is a UPX logfile, false when it is a plain CSV.</summary>
        public static bool IsUpxLogFile(string fileName)
        {
            using (StreamReader sr = new StreamReader(new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)))
            {
                string first = sr.ReadLine();
                return first != null && first.StartsWith("UPX logfile");
            }
        }

        /// <summary>
        /// Opens the file and indexes the rows. The format is detected from the first line.
        /// csvSeparator is used only for CSV files, if empty it is detected from the header.
        /// Returns false (and logs the reason) if the file can not be used.
        /// </summary>
        public bool Open(string path, string csvSeparator)
        {
            Close();
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                {
                    LoggerBold("File not found: " + path);
                    return false;
                }
                FileName = path;
                Logger("Loading file: " + path);
                bool ok = IsUpxLogFile(path) ? OpenUpx(path) : OpenCsv(path, csvSeparator);
                if (!ok)
                {
                    Close();
                    return false;
                }
                Logger("[OK]");
                return true;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(st.FrameCount - 1);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();
                LoggerBold("Error, LogFileReader line " + line + ": " + ex.Message);
                Close();
                return false;
            }
        }

        public void Close()
        {
            if (reader != null)
            {
                reader.Dispose();
                reader = null;
            }
            rowOffsets.Clear();
            Pids = new LogParam.PidSettings[0];
            SelectedCount = 0;
            StepTime = TimeSpan.Zero;
            csvTsf = null;
            ResetCsvState();
        }

        public void Dispose()
        {
            Close();
        }

        /// <summary>Moves to the given row, the next ReadNext() returns that row.</summary>
        public void Seek(int row)
        {
            reader.BaseStream.Seek(rowOffsets[row], SeekOrigin.Begin);
            reader.DiscardBufferedData();
            if (row == 0)
            {
                ResetCsvState();
            }
            else
            {
                // Random access: do not compare the timestamp to the row that was read before
                csvPrevTicks = 0;
            }
        }

        /// <summary>Reads the next row, null at the end of the file.</summary>
        public DataLogger.LogData ReadNext()
        {
            string logLine = reader.ReadLine();
            if (logLine == null)
            {
                return null;
            }
            return csvMode ? ParseCsvRow(logLine) : ParseUpxRow(logLine);
        }

        /// <summary>Random access read. Note: CSV timestamps are repaired from the previous row, so read CSV sequentially when possible.</summary>
        public DataLogger.LogData ReadRow(int row)
        {
            Seek(row);
            return ReadNext();
        }

        private void ResetCsvState()
        {
            csvStartTime = DateTime.MinValue;
            csvPrevTicks = 0;
        }

        private void OpenStream(string path)
        {
            if (reader != null) reader.Dispose();
            reader = new StreamReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
        }

        // Counts newlines, row n starts after the (skip + n + 1)th newline.
        private void IndexRows(string path, int skip)
        {
            rowOffsets.Clear();
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 65536))
            {
                int n;
                int count = 0;
                byte[] buf = new byte[65536];
                long offset = 0;
                while ((n = fs.Read(buf, 0, buf.Length)) > 0)
                {
                    for (int i = 0; i < n; i++)
                    {
                        if (buf[i] == (byte)'\n')
                        {
                            count++;
                            if (count > skip)
                            {
                                rowOffsets.Add(offset + i + 1);
                            }
                        }
                    }
                    offset += n;
                }
                // A file ending with a newline has no row after the last newline
                if (rowOffsets.Count > 0 && rowOffsets[rowOffsets.Count - 1] >= offset)
                {
                    rowOffsets.RemoveAt(rowOffsets.Count - 1);
                }
            }
        }

        private void CalculateStepTime()
        {
            StepTime = TimeSpan.Zero;
            if (rowOffsets.Count > 4)
            {
                DataLogger.LogData ld1 = ReadRow(1);
                DataLogger.LogData ld2 = ReadRow(2);
                if (ld1 != null && ld2 != null)
                {
                    StepTime = new DateTime(ld2.TimeStamp).Subtract(new DateTime(ld1.TimeStamp));
                }
            }
            Seek(0);
        }

        // ---------------------------------------------------------------- UPX logfile

        private bool OpenUpx(string path)
        {
            csvMode = false;
            OpenStream(path);
            string firstLine = reader.ReadLine();      // "UPX logfile <time>;selected=<count>"
            int skip = 1;
            bool dataFound = false;
            StringBuilder sb = new StringBuilder();
            string logLine;
            while ((logLine = reader.ReadLine()) != null)
            {
                if (logLine.Contains("LOGDATA:"))
                {
                    dataFound = true;
                    break;
                }
                sb.Append(logLine);
                skip++;
            }
            if (!dataFound)
            {
                LoggerBold("Not a valid UPX logfile: LOGDATA marker not found");
                return false;
            }
            Pids = LogParamFile.XmlDataToPids(sb.ToString()).ToArray();
            if (Pids.Length == 0)
            {
                LoggerBold("No pids in logfile header");
                return false;
            }
            SelectedCount = ParseSelectedCount(firstLine);
            if (SelectedCount <= 0 || SelectedCount > Pids.Length)
            {
                SelectedCount = Pids.Length;
            }
            IndexRows(path, skip);
            if (rowOffsets.Count == 0)
            {
                LoggerBold("No data rows in file?");
                return false;
            }
            CalculateStepTime();
            return true;
        }

        private static int ParseSelectedCount(string firstLine)
        {
            const string tag = ";selected=";
            if (firstLine == null)
            {
                return 0;
            }
            int pos = firstLine.IndexOf(tag, StringComparison.Ordinal);
            if (pos < 0)
            {
                return 0;
            }
            string num = firstLine.Substring(pos + tag.Length).Trim();
            int count;
            return int.TryParse(num, out count) ? count : 0;
        }

        // Row: <timestamp ticks>;<raw value 1>;<raw value 2>... (empty = no value)
        private DataLogger.LogData ParseUpxRow(string logLine)
        {
            DataLogger.LogData ld = new DataLogger.LogData(Pids);
            string[] lParts = logLine.Split(new char[] { ';' }, StringSplitOptions.None);

            ld.TimeStamp = Convert.ToInt64(lParts[0]);
            for (int r = 1; r < lParts.Length && (r - 1) < ld.Values.Length; r++)
            {
                if (!string.IsNullOrEmpty(lParts[r]))
                {
                    ld.Values[r - 1] = ParseNumber(lParts[r], double.MinValue);
                }
            }
            return ld;
        }

        private static double ParseNumber(string text, double failValue)
        {
            string valStr = text.Trim().Replace(",", ".");
            if (OffStrings.Contains(valStr.ToLower()))
                valStr = "0";
            else if (OnStrings.Contains(valStr.ToLower()))
                valStr = "1";
            if (double.TryParse(valStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
            {
                return val;
            }
            return failValue;
        }

        // ---------------------------------------------------------------- CSV

        private bool OpenCsv(string path, string separator)
        {
            csvMode = true;
            string hdrLine;
            using (StreamReader sr = new StreamReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)))
            {
                hdrLine = sr.ReadLine();
            }
            if (string.IsNullOrEmpty(hdrLine))
            {
                LoggerBold("Empty file?");
                return false;
            }
            if (string.IsNullOrEmpty(separator))
            {
                separator = DetectSeparator(hdrLine);
            }
            csvSeparator = separator;
            string[] hdr = hdrLine.Split(new string[] { separator }, StringSplitOptions.None);

            // Leading columns containing "time" are timestamp columns
            csvTimestampCols = 0;
            csvElapsedIndex = -1;
            for (int i = 0; i < hdr.Length; i++)
            {
                string h = hdr[i].ToLower();
                if (!h.Contains("time"))
                {
                    break;
                }
                if (h.Contains("elapsed"))
                {
                    csvElapsedIndex = i;
                }
                csvTimestampCols++;
            }
            if (csvTimestampCols == 0)
            {
                LoggerBold("No timestamp column found in header");
                return false;
            }

            // Fake profile: values are already calculated, so use an identity conversion.
            // Type must be set before Id (the Id setter parses hex for Pid type).
            List<LogParam.PidSettings> pids = new List<LogParam.PidSettings>();
            for (int c = csvTimestampCols; c < hdr.Length; c++)
            {
                LogParam.PidParameter parm = new LogParam.PidParameter();
                parm.Type = LogParam.DefineBy.Proprietary;
                parm.Name = hdr[c].Trim();
                parm.Id = "csv" + c.ToString();
                parm.Conversions.Add(new Conversion("Raw", "x", "0.######"));
                pids.Add(new LogParam.PidSettings(parm));
            }
            Pids = pids.ToArray();
            SelectedCount = Pids.Length;

            // Data starts after the first newline
            IndexRows(path, 0);
            if (rowOffsets.Count == 0)
            {
                LoggerBold("No data rows in file?");
                return false;
            }

            csvBaseTime = File.GetCreationTime(path);
            // Use the explicit format only if the user has set one, otherwise auto-detect
            csvTsf = string.IsNullOrWhiteSpace(AppSettings.LogImportTimeStampFormat) ? null : new TimestampFormat(csvBaseTime);
            ResetCsvState();

            OpenStream(path);
            CalculateStepTime();
            return true;
        }

        private static string DetectSeparator(string hdrLine)
        {
            string[] candidates = { ";", "\t", "," };
            string best = candidates[0];
            int bestCount = -1;
            foreach (string c in candidates)
            {
                int count = hdrLine.Split(new string[] { c }, StringSplitOptions.None).Length - 1;
                if (count > bestCount)
                {
                    best = c;
                    bestCount = count;
                }
            }
            return best;
        }

        private DateTime ParseCsvTimestamp(string s)
        {
            s = s.Trim();
            if (csvTsf != null)
            {
                return csvTsf.ConvertTimeStamp(s);      // explicit user format
            }
            DateTime dt;
            // Our own export format
            if (!string.IsNullOrEmpty(AppSettings.LoggerTimestampFormat) &&
                DateTime.TryParseExact(s, AppSettings.LoggerTimestampFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                return dt;
            }
            // Any common date/time text
            if (DateTime.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.None, out dt) ||
                DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                return dt;
            }
            // Plain number: seconds from the start of the file
            if (double.TryParse(s.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, out double sec))
            {
                return csvBaseTime.AddSeconds(sec);
            }
            return csvBaseTime;     // unknown format, the monotonic fixer spaces the rows by 1 ms
        }

        private DataLogger.LogData ParseCsvRow(string logLine)
        {
            string[] parts = logLine.Split(new string[] { csvSeparator }, StringSplitOptions.None);
            DataLogger.LogData ld = new DataLogger.LogData(Pids);

            // Timestamp: elapsed column if available, otherwise parse the first column
            DateTime tStamp = ParseCsvTimestamp(parts[0]);
            if (csvStartTime == DateTime.MinValue)
            {
                csvStartTime = tStamp;
            }
            else if (csvElapsedIndex > -1 && csvElapsedIndex < parts.Length &&
                     TimeSpan.TryParse(parts[csvElapsedIndex], out TimeSpan elapsed))
            {
                tStamp = csvStartTime.Add(elapsed);
            }
            // Keep timestamps strictly increasing (graph code expects it).
            // Note: relies on sequential reading, state is reset in Seek(0).
            if (tStamp.Ticks <= csvPrevTicks)
            {
                tStamp = new DateTime(csvPrevTicks).AddMilliseconds(1);
            }
            csvPrevTicks = tStamp.Ticks;
            ld.TimeStamp = tStamp.Ticks;

            for (int r = csvTimestampCols; r < parts.Length && (r - csvTimestampCols) < ld.Values.Length; r++)
            {
                string valStr = parts[r].Trim();
                if (valStr.Length == 0)
                {
                    continue;   // stays MinValue
                }
                double val = ParseNumber(valStr, double.MinValue);
                if (val != double.MinValue)
                {
                    ld.Values[r - csvTimestampCols] = val;
                }
            }
            return ld;
        }
    }
}
