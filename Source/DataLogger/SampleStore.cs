using System;
using System.Collections.Generic;

namespace UniversalPatcher
{
    /// <summary>
    /// Compact storage for the samples of the graph window.
    ///
    /// The old design kept one LogData, one PointDataGroup and one PointData per pid for every row.
    /// That is about 1.4 KB per row with 20 pids, which does not fit into the address space of a
    /// 32 bit process with big logs. This store keeps only:
    ///   - the time stamp of every row                        (8 bytes / row)
    ///   - the calculated value of the pids that are shown    (4 bytes / row / shown pid, float)
    ///   - for a log file: the file offset of every row in the LogFileReader (8 bytes / row)
    /// Everything else (point objects, all pid values of one row) is created on demand
    /// for the rows that are drawn or inspected.
    ///
    /// Data is stored in chunks, so no big contiguous arrays are needed (fragmentation in 32 bit).
    /// Missing values are stored as NaN and returned as double.MinValue.
    ///
    /// Threading: in live mode rows are added by the decoder thread while the UI thread reads.
    /// Structural changes are done inside a lock, reading is lock free and only looks at rows
    /// below Count (published after the row has been written).
    /// </summary>
    class SampleStore : IDisposable
    {
        private const int ChunkBits = 13;                   // 8192 rows per chunk
        private const int ChunkSize = 1 << ChunkBits;
        private const int ChunkMask = ChunkSize - 1;

        private readonly object sync = new object();
        private long[][] tsChunks = new long[0][];
        private volatile int count;
        private int pidCount;
        private float[][][] columns = new float[0][][];     // [pid][chunk][row in chunk], null = pid not loaded
        private LogFileReader fileSource;                   // file mode: owned by the store
        private List<DataLogger.LogData> liveSources;       // live mode: the raw rows

        public int Count { get { return count; } }
        public int PidCount { get { return pidCount; } }

        // ------------------------------------------------------------ setup

        private void ClearUnsafe()
        {
            if (fileSource != null)
            {
                fileSource.Dispose();
                fileSource = null;
            }
            liveSources = null;
            count = 0;
            tsChunks = new long[0][];
            columns = new float[0][][];
            pidCount = 0;
        }

        /// <summary>Removes all samples and closes the log file (if any).</summary>
        public void Clear()
        {
            lock (sync)
            {
                ClearUnsafe();
            }
        }

        public void Dispose()
        {
            Clear();
        }

        /// <summary>Starts an empty store for live data.</summary>
        public void ResetLive(int pids)
        {
            lock (sync)
            {
                ClearUnsafe();
                pidCount = pids;
                columns = new float[pids][][];
                liveSources = new List<DataLogger.LogData>();
            }
        }

        /// <summary>
        /// Loads the row index, the time stamps and the values of the pids in "initial" from a log file
        /// with one pass. The store owns the reader from now on and closes it in Clear()/Dispose().
        /// progress(done, total) is called now and then, it can be null.
        /// </summary>
        public void LoadFile(LogFileReader reader, int pids, int[] initial, Action<int, int> progress)
        {
            lock (sync)
            {
                ClearUnsafe();
                fileSource = reader;
                pidCount = pids;
                columns = new float[pids][][];
                if (initial != null)
                {
                    for (int i = 0; i < initial.Length; i++)
                    {
                        int p = initial[i];
                        if (p >= 0 && p < pids)
                        {
                            columns[p] = new float[0][];
                        }
                    }
                }
                int total = reader.RowCount;
                reader.Seek(0);
                for (int r = 0; r < total; r++)
                {
                    DataLogger.LogData ld = reader.ReadNext();
                    if (ld == null)
                    {
                        break;
                    }
                    EnsureChunk(r);
                    tsChunks[r >> ChunkBits][r & ChunkMask] = ld.TimeStamp;
                    for (int p = 0; p < columns.Length; p++)
                    {
                        if (columns[p] != null)
                        {
                            SetCell(p, r, Decode(ld, p));
                        }
                    }
                    count = r + 1;
                    if (progress != null && (r % 20000) == 0)
                    {
                        progress(r, total);
                    }
                }
            }
        }

        // ------------------------------------------------------------ live data

        /// <summary>
        /// Adds a live row. The values of the pids in "needed" are calculated now,
        /// other pids only when they are asked later (EnsureColumns). Returns the row number.
        /// </summary>
        public int AddLive(long timeStamp, DataLogger.LogData source, int[] needed)
        {
            lock (sync)
            {
                if (liveSources == null)
                {
                    return -1;
                }
                int n = count;
                EnsureChunk(n);
                tsChunks[n >> ChunkBits][n & ChunkMask] = timeStamp;
                liveSources.Add(source);
                if (needed != null)
                {
                    for (int i = 0; i < needed.Length; i++)
                    {
                        int p = needed[i];
                        if (p >= 0 && p < columns.Length && columns[p] != null)
                        {
                            SetCell(p, n, Decode(source, p));
                        }
                    }
                }
                count = n + 1;      // publish the row last
                return n;
            }
        }

        /// <summary>Frees the columns of the pids that are not in "pids" (live mode, they would get gaps).</summary>
        public void KeepOnly(int[] pids)
        {
            lock (sync)
            {
                for (int p = 0; p < columns.Length; p++)
                {
                    if (columns[p] != null && Array.IndexOf(pids, p) < 0)
                    {
                        columns[p] = null;
                    }
                }
            }
        }

        // ------------------------------------------------------------ columns

        public bool HasColumn(int pid)
        {
            float[][][] cols = columns;
            return pid >= 0 && pid < cols.Length && cols[pid] != null;
        }

        /// <summary>
        /// Makes sure the values of the given pids are loaded. A missing column is filled from the
        /// raw rows: from the log file with one pass over the file (can take a while with big logs),
        /// or from the stored live rows.
        /// </summary>
        public void EnsureColumns(int[] pids, Action<int, int> progress)
        {
            lock (sync)
            {
                List<int> missing = new List<int>();
                for (int i = 0; i < pids.Length; i++)
                {
                    int p = pids[i];
                    if (p >= 0 && p < columns.Length && columns[p] == null && !missing.Contains(p))
                    {
                        missing.Add(p);
                    }
                }
                if (missing.Count == 0)
                {
                    return;
                }
                int n = count;
                int chunks = (n + ChunkSize - 1) >> ChunkBits;
                float[][][] fresh = new float[missing.Count][][];
                for (int m = 0; m < missing.Count; m++)
                {
                    fresh[m] = new float[chunks][];
                    for (int c = 0; c < chunks; c++)
                    {
                        fresh[m][c] = NewFloatChunk();
                    }
                }

                if (liveSources != null)
                {
                    for (int r = 0; r < n; r++)
                    {
                        DataLogger.LogData ld = liveSources[r];
                        for (int m = 0; m < missing.Count; m++)
                        {
                            fresh[m][r >> ChunkBits][r & ChunkMask] = ToFloat(Decode(ld, missing[m]));
                        }
                    }
                }
                else if (fileSource != null)
                {
                    fileSource.Seek(0);
                    for (int r = 0; r < n; r++)
                    {
                        DataLogger.LogData ld = fileSource.ReadNext();
                        if (ld == null)
                        {
                            break;
                        }
                        for (int m = 0; m < missing.Count; m++)
                        {
                            fresh[m][r >> ChunkBits][r & ChunkMask] = ToFloat(Decode(ld, missing[m]));
                        }
                        if (progress != null && (r % 20000) == 0)
                        {
                            progress(r, n);
                        }
                    }
                }

                for (int m = 0; m < missing.Count; m++)
                {
                    columns[missing[m]] = fresh[m];
                }
            }
        }

        // ------------------------------------------------------------ reading

        public long TimeStamp(int row)
        {
            long[][] t = tsChunks;
            return t[row >> ChunkBits][row & ChunkMask];
        }

        /// <summary>The calculated value, double.MinValue if the pid is not loaded or the row has no value.</summary>
        public double Value(int pid, int row)
        {
            float[][][] cols = columns;
            if (pid < 0 || pid >= cols.Length)
            {
                return double.MinValue;
            }
            float[][] col = cols[pid];
            if (col == null)
            {
                return double.MinValue;
            }
            int ch = row >> ChunkBits;
            if (ch >= col.Length)
            {
                return double.MinValue;
            }
            float[] chunk = col[ch];
            if (chunk == null)
            {
                return double.MinValue;
            }
            float v = chunk[row & ChunkMask];
            if (float.IsNaN(v))
            {
                return double.MinValue;
            }
            return v;
        }

        /// <summary>First row whose time stamp is >= ts, Count if there is none.</summary>
        public int FindRow(long ts)
        {
            return FindRow(ts, 0);
        }

        /// <summary>First row at or after "from" whose time stamp is >= ts, Count if there is none.</summary>
        public int FindRow(long ts, int from)
        {
            int lo = from < 0 ? 0 : from;
            int hi = count;
            while (lo < hi)
            {
                int mid = (lo + hi) >> 1;
                if (TimeStamp(mid) >= ts)
                {
                    hi = mid;
                }
                else
                {
                    lo = mid + 1;
                }
            }
            return lo;
        }

        /// <summary>
        /// The raw row, all pids can be calculated from it. Live: the stored row.
        /// File: the row is read from the file (the row offset is known, so this is fast).
        /// </summary>
        public DataLogger.LogData GetSource(int row)
        {
            lock (sync)
            {
                if (liveSources != null)
                {
                    return row >= 0 && row < liveSources.Count ? liveSources[row] : null;
                }
                if (fileSource != null && row >= 0 && row < count)
                {
                    return fileSource.ReadRow(row);
                }
                return null;
            }
        }

        // ------------------------------------------------------------ internals

        private static float[] NewFloatChunk()
        {
            float[] chunk = new float[ChunkSize];
            for (int i = 0; i < chunk.Length; i++)
            {
                chunk[i] = float.NaN;
            }
            return chunk;
        }

        private static float ToFloat(double v)
        {
            if (double.IsNaN(v) || v == double.MinValue)
            {
                return float.NaN;       // no value
            }
            if (v > float.MaxValue)
            {
                return float.MaxValue;
            }
            if (v < -float.MaxValue)
            {
                return -float.MaxValue;
            }
            return (float)v;
        }

        // Live rows without a value are shown as zero, like the live graph always did
        private double Decode(DataLogger.LogData ld, int pid)
        {
            double v = ld.GetValue(pid);
            if (liveSources != null && (v == double.MinValue || v == double.MaxValue))
            {
                v = 0;
            }
            return v;
        }

        private void SetCell(int pid, int row, double v)
        {
            columns[pid][row >> ChunkBits][row & ChunkMask] = ToFloat(v);
        }

        // Allocates the chunk of the row for the time stamps and for every loaded column. Lock must be held.
        private void EnsureChunk(int row)
        {
            int ch = row >> ChunkBits;
            if (ch >= tsChunks.Length)
            {
                long[][] t = new long[Math.Max(ch + 1, tsChunks.Length * 2)][];
                Array.Copy(tsChunks, t, tsChunks.Length);
                tsChunks = t;
            }
            if (tsChunks[ch] == null)
            {
                tsChunks[ch] = new long[ChunkSize];
            }
            for (int p = 0; p < columns.Length; p++)
            {
                float[][] col = columns[p];
                if (col == null)
                {
                    continue;
                }
                if (ch >= col.Length)
                {
                    float[][] c = new float[Math.Max(ch + 1, col.Length * 2)][];
                    Array.Copy(col, c, col.Length);
                    col = c;
                    columns[p] = col;
                }
                if (col[ch] == null)
                {
                    col[ch] = NewFloatChunk();
                }
            }
        }
    }
}
