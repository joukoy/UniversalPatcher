using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;

namespace UniversalPatcher
{
    class GraphSettings
    {
        public GraphSettings() 
        {
            ZoomStartTime = 0;
            ZoomEndTime = long.MaxValue;
            zoomStarts = new List<long>();
            zoomEnds = new List<long>();
        }
        public GraphSettings(Chart chart)
        {
            this.chart = chart;
            ZoomStartTime = 0;
            ZoomEndTime = long.MaxValue;
            zoomStarts = new List<long>();
            zoomEnds = new List<long>();
        }
        private Chart chart;
        public long ZoomStartTime 
        {
            get { return startTime; } 
            set
            {
                startTime = value;
                int row = Samples.FindRow(value);
                startPoint = row < Samples.Count ? row : 0;
            }
        }
        public long ZoomEndTime
        {
            get { return endTime; }
            set
            {
                endTime = value;
                int row = Samples.FindRow(value);
                endPoint = row < Samples.Count ? row : SampleCount - 1;
            }
        }
        public long NextStartTime { get; set; }

        public long FirstSampleTime
        {
            get
            {
                if (Samples.Count == 0)
                    return DateTime.MinValue.Ticks;
                return Samples.TimeStamp(0);
            }
        }
        public long LastSampleTime
        {
            get
            {
                int n = Samples.Count;
                if (n == 0)
                    return DateTime.MinValue.Ticks;
                return Samples.TimeStamp(n - 1);
            }
        }
        public int ZoomStartPoint
        {
            get
            {
                return startPoint;
            }
            set
            {
                if (SampleCount == 0)
                    ZoomStartTime = 0;
                else
                    ZoomStartTime = Samples.TimeStamp(value);
            }
        }
        public int ZoomEndPoint
        {
            get
            {
                return endPoint;
            }
            set
            {
                if (SampleCount == 0)
                    ZoomEndTime = long.MaxValue;
                else
                    ZoomEndTime = Samples.TimeStamp(value);
            }
        }
        public int ZoomAreaLength { get { return ZoomEndPoint - ZoomStartPoint; } }
        public int SampleCount { get { return Samples.Count; } }
        public List<long> zoomStarts = new List<long>();
        public List<long> zoomEnds = new List<long>();
        // The samples (time stamps and the calculated values of the shown pids)
        public readonly SampleStore Samples = new SampleStore();
        private int startPoint;
        private int endPoint;
        private long startTime;
        private long endTime;
        public void SetNextStartTime(long AddMilliseconds)
        {
            NextStartTime = new DateTime(ZoomStartTime).AddMilliseconds(AddMilliseconds).Ticks;
        }
        public void Forward(long ms)
        {
            int rangeLen = ZoomAreaLength;
            DateTime dtCurrent = new DateTime(ZoomStartTime);
            long target = dtCurrent.AddMilliseconds(ms).Ticks;
            int p = Samples.FindRow(target, ZoomStartPoint);
            if (p < SampleCount)
            {
                if (p + rangeLen >= SampleCount)
                {
                    Debug.WriteLine("Zoom end out of range");
                    ZoomStartPoint = SampleCount - rangeLen;
                    ZoomEndPoint = SampleCount - 1;
                }
                else
                {
                    ZoomStartPoint = p;
                    ZoomEndPoint = p + rangeLen;
                }
            }
        }
    }
    class PointData
    {
        public PointData(string pidId, string Pid, long TStamp, double Val, double ScaledVal, int row)
        {
            PidId = pidId;
            PidName = Pid;
            TimeStamp = TStamp;
            Value = Val;
            ScaledValue = ScaledVal;
            Row = row;
        }
        public string PidId { get; set; }
        public string PidName { get; set; }
        public long TimeStamp { get; set; }
        public double Value { get; set; }
        public double ScaledValue { get; set; }
        public int Row { get; set; }
    }

    class PointDataGroup
    {
        public PointDataGroup(int count)
        {
            pointDatas = new PointData[count];
        }
        public PointData[] pointDatas { get; set; }
        // Not used any more (rows are read on demand from the SampleStore), kept for compatibility
        public DataLogger.LogData Source;
    }


}
