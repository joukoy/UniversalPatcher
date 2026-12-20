using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace OlsFormat
{
    /// <summary>
    /// .ols project file and .kp map pack reader. Read only, no dependencies: shared by UniversalPatcher
    /// (Source\OlsFile.cs, tables in OlsTables.cs) and A2LReader (linked file, converted in OlsImport.cs).
    ///
    /// Layout ported from ols-parser by Cristian Tabuyo (BSD Zero Clause License, github.com/ctabuyo/ols-parser).
    /// Changes: map name may be empty or free text (the description is then the name), dimensions checked
    /// against the data size, image addresses of the old layout are not shifted, .kp map packs.
    ///
    /// File: u32 11, "WinOLS File", NUL, u32 format version @0x10, u32 file size @0x14, metadata strings.
    /// Strings: u32 length + text. Format &lt; 439: NUL after the text. Format &gt;= 439: no NUL, -1/-2/-3 = "-"/"?"/"%".
    /// Anchors (LE u32): 0x42007899 (version table, old layout), 0x11883377 (maps: 00, u32 count, records).
    /// Images (versions):
    ///   segmented: descriptors with 0xFADECAFE 0xCAFEAFFE sentinels, flash base/end | 0x80000000,
    ///              76 framing bytes at the start of each segment. A version ends where the base drops.
    ///   old layout: 3 u32 before 0x42007899 = [versions-1][data start][image size], images follow.
    /// .kp: same header, then 0x11883377 00 u32 and a ZIP entry "intern" (deflate) holding the map records.
    /// Map addresses in a .kp are offsets in the matching .bin.
    /// </summary>
    public class OlsFile
    {
        public const string Extension = ".ols";
        public const string KpExtension = ".kp";

        private const uint Magic = 0x0000000B;
        private const uint M1 = 0x42007899;
        private const uint M2 = 0x11883377;
        private const uint PostZip = 0x98638811;
        private const uint SentinelA = 0xFADECAFE;
        private const uint SentinelB = 0xCAFEAFFE;
        private const int FramingBytes = 76;
        private const uint MaxSegSize = 16u * 1024 * 1024;
        private const uint DimA276Max = 0x4000;
            private const uint DimA400Max = 0x1F400;

        public class Axis
        {
            public string Name = "";
            public string Id = "";
            public uint DataSize;
            public string Unit = "";
            public uint Address;
            public bool HasAddress;
            public uint DataType;      //Cell data type (see Map.DataType), 0 = unknown
            public int ElementSize;
            public bool Signed;
            public bool BigEndian;
            public bool Float;
            public double Scale = 1;
            public double Offset;
            public double Divider = 1;
            public int Count;
            /// <summary>0 = index (value = i*Scale+Offset), 1 = from the image, 2/3 = image +/- (difference),
            /// 4 = values stored in the project (Values), 5 = image, reversed, 6/7 = data/index pairs, 8 = text (Labels)</summary>
            public uint DataSource = 1;
            public int Radix = 10;           //Number format: 2, 10 or 16
            public bool Mirror;
            public int Decimals = -1;        //-1 = not set
            public double[] Values;          //DataSource 4
            public List<string> Labels;      //DataSource 8
        }

        public class Map
        {
            public string Name = "";           //Identifier, can be empty
            public string Description = "";    //Free text name/comment
            public string Label = "";          //Value description
            public string Unit = "";
            public uint Address;
            public uint EndAddress;            //Exclusive
            public int Columns = 1;            //x
            public int Rows = 1;               //y
            /// <summary>1 = 8 bit, 2/3 = 16 bit BE/LE, 4/5 = 32 bit BE/LE, 6/7 = float BE/LE,
            /// 10/11 = 64 bit BE/LE, 12/13 = double BE/LE, 0 = unknown</summary>
            public uint DataType;
            public int ElementSize;
            public bool Signed;
            public bool BigEndian;
            public bool Float;
            public bool ColumnMajor = true;
            public double Scale = 1;
            public double Offset;
            public double Divider = 1;
            public bool Reciprocal;          //value = Scale / (Divider + raw) + Offset
            public bool Difference;
            public bool Percent;
            public int Radix = 10;           //Number format: 2, 10 or 16
            public int Decimals = -1;        //-1 = not set
            public double Min = double.NaN, Max = double.NaN;   //Value range for the cell size, NaN = not stored
            /// <summary>Stored value ranges (format &gt;= 67): min/max for 8, 16 and 32 bit cells, null when not stored.</summary>
            public double[] Ranges;
            public uint Kind;
            /// <summary>Folder ids (see OlsFile.Folders); a map in several folders is stored once per folder.</summary>
            public List<uint> FolderIds = new List<uint>();
            /// <summary>Value texts (raw value -&gt; text), null when none.</summary>
            public List<KeyValuePair<long, string>> Enums;
            /// <summary>Names in other languages, null when none.</summary>
            public List<string> OtherNames;
            public Axis XAxis;                 //Count = Columns
            public Axis YAxis;                 //Read first in the record; Count = Rows
            public string Type
            {
                get
                {
                    if (Columns <= 1 && Rows <= 1) return "VALUE";
                    if (Rows <= 1) return "CURVE";
                    return "MAP";
                }
            }
            /// <summary>Name shown in lists: identifier, or the description when the map has no identifier.</summary>
            public string DisplayName
            {
                get
                {
                    if (!string.IsNullOrEmpty(Name)) return Name;
                    if (!string.IsNullOrEmpty(Description)) return Description;
                    return "Map_" + Address.ToString("X");
                }
            }
        }

        public class Version
        {
            public string Name = "";
            public uint BaseAddress;
            public byte[] Data;
        }

        public string FileName { get; private set; }
        public bool IsMapPack { get; private set; }
        public uint FormatVersion { get; private set; }
        /// <summary>Project texts (vehicle, ECU, ...): keys in MetaNames, MetaNames2 and "ProjectSize".</summary>
        public Dictionary<string, string> Info { get; private set; }
        public DateTime Created { get; private set; }
        public DateTime Modified { get; private set; }

        private static DateTime FromUnixTime(uint t)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(t).ToLocalTime();
        }
        public List<Version> Versions { get; private set; }
        public List<Map> Maps { get; private set; }
        /// <summary>Folder id -&gt; name (WinOLS map folders), without the "Hexdump" folder.</summary>
        public Dictionary<uint, string> Folders { get; private set; }
        public List<string> Warnings { get; private set; }

        public string ImageName(int index)
        {
            if (Versions == null || Versions.Count < 2)
                return "";
            return Versions[index].Name;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("format " + FormatVersion.ToString());
            foreach (string key in new string[] { "VehicleProducer", "VehicleSeries", "EcuProducer", "EcuBuild", "EcuSW" })
            {
                string v;
                if (Info.TryGetValue(key, out v) && v.Length > 0 && v != "-" && v != "?")
                    sb.Append(", " + key + " " + v);
            }
            if (!IsMapPack)
                sb.Append(", " + Versions.Count.ToString() + " version(s)");
            sb.Append(", " + Maps.Count.ToString() + " maps");
            return sb.ToString();
        }

        public static bool HasOlsExtension(string fileName)
        {
            return !string.IsNullOrEmpty(fileName) &&
                string.Equals(Path.GetExtension(fileName), Extension, StringComparison.OrdinalIgnoreCase);
        }

        public static bool HasKpExtension(string fileName)
        {
            return !string.IsNullOrEmpty(fileName) &&
                string.Equals(Path.GetExtension(fileName), KpExtension, StringComparison.OrdinalIgnoreCase);
        }

        private static bool HasHeader(string fileName)
        {
            if (!File.Exists(fileName))
                return false;
            byte[] hdr = new byte[16];
            using (FileStream fs = File.OpenRead(fileName))
            {
                if (fs.Read(hdr, 0, 16) != 16)
                    return false;
            }
            return Rd32(hdr, 0) == Magic && Encoding.ASCII.GetString(hdr, 4, 11) == "WinOLS File" && hdr[15] == 0;
        }

        /// <summary>True when the file has an .ols extension and the .ols header.</summary>
        public static bool IsOlsFile(string fileName)
        {
            return HasOlsExtension(fileName) && HasHeader(fileName);
        }

        /// <summary>True when the file has a .kp extension and the .ols header.</summary>
        public static bool IsKpFile(string fileName)
        {
            return HasKpExtension(fileName) && HasHeader(fileName);
        }

        public static OlsFile Load(string fileName)
        {
            byte[] buf = File.ReadAllBytes(fileName);
            OlsFile ols = new OlsFile();
            ols.FileName = fileName;
            ols.Parse(buf, HasKpExtension(fileName));
            return ols;
        }

        private OlsFile()
        {
            Info = new Dictionary<string, string>();
            Versions = new List<Version>();
            Maps = new List<Map>();
            Folders = new Dictionary<uint, string>();
            Warnings = new List<string>();
        }

        #region Low level

        private static ushort Rd16(byte[] b, long o) { return (ushort)(b[o] | (b[o + 1] << 8)); }
        private static uint Rd32(byte[] b, long o) { return (uint)(b[o] | (b[o + 1] << 8) | (b[o + 2] << 16) | (b[o + 3] << 24)); }
        private static ulong Rd64(byte[] b, long o) { return Rd32(b, o) | ((ulong)Rd32(b, o + 4) << 32); }
        private static double RdF64(byte[] b, long o) { return BitConverter.Int64BitsToDouble((long)Rd64(b, o)); }

        private static long FindU32(byte[] b, uint v, long from, long to)
        {
            byte b0 = (byte)v, b1 = (byte)(v >> 8), b2 = (byte)(v >> 16), b3 = (byte)(v >> 24);
            if (to > b.Length) to = b.Length;
            for (long i = from; i + 4 <= to; i++)
                if (b[i] == b0 && b[i + 1] == b1 && b[i + 2] == b2 && b[i + 3] == b3)
                    return i;
            return -1;
        }

        private static bool IsText(byte[] b, long o, long n)
        {
            if (n <= 0)
                return false;
            long ok = 0;
            for (long i = 0; i < n; i++)
            {
                byte c = b[o + i];
                if ((c >= 32 && c < 127) || c == 9 || c == 10 || c == 13 || c >= 0x80)
                    ok++;
            }
            return ok * 100 >= n * 85;
        }

        private static readonly Encoding Latin1 = Encoding.GetEncoding(28591);

        /// <summary>String at o, end = offset after it. False when there is no valid string.</summary>
        private static bool ReadString(byte[] b, long o, uint schema, long maxLen, out string text, out long end)
        {
            text = "";
            end = o;
            if (o < 0 || o + 4 > b.Length)
                return false;
            int slen = (int)Rd32(b, o);
            if (schema >= 439)
            {
                if (slen == -1) { text = "-"; end = o + 4; return true; }
                if (slen == -2) { text = "?"; end = o + 4; return true; }
                if (slen == -3) { text = "%"; end = o + 4; return true; }
                if (slen <= 0) { end = o + 4; return true; }
                if (slen > maxLen || o + 4 + slen > b.Length || !IsText(b, o + 4, slen))
                    return false;
                text = Latin1.GetString(b, (int)o + 4, slen);
                end = o + 4 + slen;
                return true;
            }
            if (slen < 0 || slen > maxLen)
                return false;
            if (slen == 0) { end = o + 4; return true; }
            if (o + 4 + slen + 1 > b.Length || !IsText(b, o + 4, slen) || b[o + 4 + slen] != 0)
                return false;
            text = Latin1.GetString(b, (int)o + 4, slen);
            end = o + 4 + slen + 1;
            return true;
        }

        /// <summary>Folder reference: text + (format dependent) folder list.</summary>
        private static bool ReadFolderRef(byte[] b, long o, uint schema, out string text, out long end)
        {
            List<string> entries;
            return ReadFolderRef(b, o, schema, out text, out end, out entries);
        }

        /// <summary>Text, then (format &gt;= 330) a list of names: the map name in other languages.</summary>
        private static bool ReadFolderRef(byte[] b, long o, uint schema, out string text, out long end, out List<string> entries)
        {
            entries = null;
            end = o;
            if (!ReadString(b, o, schema, 8192, out text, out o))
                return false;
            if (schema < 330)
            {
                end = o;
                return true;
            }
            if (schema >= 345)
                o += 8;
            if (o + 4 > b.Length)
                return false;
            uint count = Rd32(b, o);
            o += 4;
            if (count > 0x1000)
                return false;
            if (schema >= 345)
            {
                if (count > 0)
                    entries = new List<string>();
                for (uint i = 0; i < count; i++)
                {
                    string entry;
                    if (!ReadString(b, o, schema, 8192, out entry, out o))
                        return false;
                    entries.Add(entry);
                    o += 4;
                    if (o > b.Length)
                        return false;
                }
            }
            end = o;
            return true;
        }

        private static int BytesFromDataType(uint dt)
        {
            switch (dt)
            {
                case 2: case 3: return 2;
                case 4: case 5: case 6: case 7: return 4;
                case 10: case 11: case 12: case 13: return 8;
            }
            return 1;
        }

        private static bool IsBigEndianType(uint dt)
        {
            return dt == 2 || dt == 4 || dt == 6 || dt == 10 || dt == 12;
        }

        private static bool IsFloatType(uint dt)
        {
            return dt == 6 || dt == 7 || dt == 12 || dt == 13;
        }

        private static int CellBitsToBytes(uint cb)
        {
            switch (cb)
            {
                case 2: return 1;
                case 8: return 1;
                case 10: return 2;
                case 16: return 2;
                case 32: return 4;
            }
            return 2;
        }

        #endregion

        #region Parse

        private void Parse(byte[] buf, bool mapPack)
        {
            if (buf.Length < 24 || Rd32(buf, 0) != Magic || Encoding.ASCII.GetString(buf, 4, 11) != "WinOLS File" || buf[15] != 0)
                throw new Exception(Path.GetFileName(FileName) + ": not a WinOLS file (bad header)");
            FormatVersion = Rd32(buf, 0x10);
            uint declared = Rd32(buf, 0x14);
            if (FormatVersion >= 200 && declared != (uint)buf.Length)
                Warnings.Add("header size " + declared.ToString() + " != file size " + buf.Length.ToString());

            ParseMetadata(buf, FormatVersion >= 200 ? 0x18 : 0x14);

            long m2 = FindU32(buf, M2, 0, buf.Length);
            if (mapPack)
            {
                IsMapPack = true;
                if (m2 < 0)
                    throw new Exception(Path.GetFileName(FileName) + ": map list not found");
                byte[] intern = ReadIntern(buf, m2 + 9);
                WalkMaps(intern, 5, intern.Length, FormatVersion);
                long kpz = FindU32(intern, PostZip, 0, intern.Length);
                if (kpz >= 0)
                    ReadFolders(intern, kpz, FormatVersion);
                else
                    ReadFolders(buf, m2, FormatVersion);
                MergeDuplicates();
                return;
            }

            ReadVersions(buf);
            long rend = buf.Length;
            long pz = FindU32(buf, PostZip, m2 < 0 ? 0 : m2, buf.Length);
            if (pz > 0)
                rend = pz;
            WalkMaps(buf, m2 >= 0 ? m2 + 9 : 0x180, rend, FormatVersion);
            if (pz > 0)
                ReadFolders(buf, pz, FormatVersion);
            MergeDuplicates();

            //Segmented images start at the flash base: map addresses are flash addresses
            if (Versions.Count > 0 && Versions[0].BaseAddress > 0)
            {
                uint b = Versions[0].BaseAddress;
                foreach (Map m in Maps)
                {
                    if (m.Address >= b) { m.Address -= b; m.EndAddress -= b; }
                    foreach (Axis a in new Axis[] { m.XAxis, m.YAxis })
                        if (a != null && a.HasAddress && a.Address >= b)
                            a.Address -= b;
                }
            }
        }

        //Names as in A2LReader's header layout and the WinOLS project dialog
        public static readonly string[] MetaNames = {
            "VehicleProducer", "VehicleSeries", "VehicleModel", "VehicleModelYear", "EngineType", "EngineDisplacement",
            "EngineOutput", "EngineGear", "MemoryType", "EcuProducer", "EcuBuild", "EcuNrProd", "EcuNrEcu", "EcuSW",
            "Name", "LicensePlate" };
        public static readonly string[] MetaNames2 = {
            "ProjectFile", "OlsVersion", "Unknown1", "VersionName", "VIN", "EngineName", "Unknown2" };

        private void ParseMetadata(byte[] b, long o)
        {
            string s;
            foreach (string name in MetaNames)
            {
                if (!ReadString(b, o, FormatVersion, 8192, out s, out o))
                    return;
                Info[name] = s;
            }
            if (o + 8 > b.Length)
                return;
            Created = FromUnixTime(Rd32(b, o));
            Modified = FromUnixTime(Rd32(b, o + 4));
            o += 8;
            foreach (string name in MetaNames2)
            {
                if (!ReadString(b, o, FormatVersion, 8192, out s, out o))
                    return;
                Info[name] = s;
            }
            if (FormatVersion >= 0x6E && ReadString(b, o, FormatVersion, 8192, out s, out o))
                Info["ProjectSize"] = s;
        }

        /// <summary>Inflate the "intern" entry of the ZIP local header at zip.</summary>
        private byte[] ReadIntern(byte[] b, long zip)
        {
            if (zip + 30 > b.Length || Rd32(b, zip) != 0x04034B50)
                throw new Exception(Path.GetFileName(FileName) + ": map pack data not found");
            ushort method = Rd16(b, zip + 8);
            uint csize = Rd32(b, zip + 18);
            uint usize = Rd32(b, zip + 22);
            ushort nlen = Rd16(b, zip + 26);
            ushort elen = Rd16(b, zip + 28);
            string name = Encoding.ASCII.GetString(b, (int)zip + 30, nlen);
            long data = zip + 30 + nlen + elen;
            if (name != "intern")
                Warnings.Add("map pack entry '" + name + "', expected 'intern'");
            if (csize == 0 || data + csize > b.Length)
                csize = (uint)(b.Length - data);
            if (method == 0)
            {
                byte[] stored = new byte[csize];
                Array.Copy(b, data, stored, 0, csize);
                return stored;
            }
            if (method != 8)
                throw new Exception(Path.GetFileName(FileName) + ": unsupported compression " + method.ToString());
            using (MemoryStream ms = new MemoryStream(b, (int)data, (int)csize))
            using (DeflateStream ds = new DeflateStream(ms, CompressionMode.Decompress))
            using (MemoryStream outMs = new MemoryStream(usize > 0 && usize < 0x40000000 ? (int)usize : 0x10000))
            {
                byte[] tmp = new byte[0x10000];
                int n;
                while ((n = ds.Read(tmp, 0, tmp.Length)) > 0)
                    outMs.Write(tmp, 0, n);
                return outMs.ToArray();
            }
        }

        private class Segment
        {
            public uint FlashBase;
            public uint FlashSize;
            public long DataStart;
            public uint Framing;
        }

        private void ReadVersions(byte[] b)
        {
            List<Segment> segs = new List<Segment>();
            if (FormatVersion >= 200)
            {
                long pos = 0;
                while (true)
                {
                    long j = FindU32(b, SentinelA, pos, b.Length);
                    if (j < 0)
                        break;
                    if (j + 8 <= b.Length && Rd32(b, j + 4) == SentinelB)
                    {
                        Segment s = ParseDescriptor(b, j);
                        if (s != null)
                            segs.Add(s);
                    }
                    pos = j + 1;
                }
            }
            if (segs.Count > 0)
            {
                //A new version starts where the flash base drops
                int start = 0;
                for (int i = 1; i <= segs.Count; i++)
                {
                    if (i == segs.Count || segs[i].FlashBase < segs[i - 1].FlashBase)
                    {
                        AddSegmentedVersion(b, segs.GetRange(start, i - start));
                        start = i;
                    }
                }
                return;
            }

            long m1 = FindU32(b, M1, 0, b.Length);
            if (m1 < 12)
                return;
            uint nver = Rd32(b, m1 - 12) + 1;
            uint vstart = Rd32(b, m1 - 8);
            uint vrec = Rd32(b, m1 - 4);
            if (nver == 0 || nver > 64 || vrec == 0 || vrec > 64u * 1024 * 1024)
                return;
            if ((long)vstart + 4 + (long)vrec * nver > b.Length)
                return;
            for (int i = 0; i < nver; i++)
            {
                Version v = new Version();
                v.Name = "Version " + i.ToString();
                v.BaseAddress = 0;
                v.Data = new byte[vrec];
                Array.Copy(b, (long)vstart + 4 + (long)vrec * i, v.Data, 0, vrec);
                Versions.Add(v);
            }
        }

        private static Segment ParseDescriptor(byte[] b, long fade)
        {
            const int descPre = 20, projSlot = 18, projTag = 10, dataStartPre = 26;
            if (fade < descPre)
                return null;
            long desc = fade - descPre;
            if (desc < projSlot || desc + 32 > b.Length)
                return null;
            uint fb = Rd32(b, desc + 12) & 0x7FFFFFFF;
            uint fe = Rd32(b, desc + 16) & 0x7FFFFFFF;
            if (fb >= fe)
                return null;
            uint sz = fe - fb + 1;
            if (sz > MaxSegSize)
                return null;
            long proj = desc - projSlot;
            bool allAf = true, allP = true;
            for (int i = 0; i < projTag; i++)
            {
                byte c = b[proj + i];
                if (c != 0xAF) allAf = false;
                if (c < 0x20 || c >= 0x7F) allP = false;
            }
            if (!allAf && !allP)
                return null;
            Segment s = new Segment();
            s.FlashBase = fb;
            s.FlashSize = sz;
            s.DataStart = proj - dataStartPre;
            s.Framing = sz > FramingBytes ? (uint)FramingBytes : 0;
            return s;
        }

        private void AddSegmentedVersion(byte[] b, List<Segment> segs)
        {
            uint minBase = uint.MaxValue, maxEnd = 0;
            foreach (Segment s in segs)
            {
                if (s.FlashSize <= s.Framing)
                    continue;
                uint ee = s.FlashBase + s.FlashSize;
                if (s.FlashBase < minBase) minBase = s.FlashBase;     //Image starts at the flash base, framing bytes stay 0xFF
                if (ee > maxEnd) maxEnd = ee;
            }
            if (maxEnd <= minBase)
                return;
            byte[] rom = new byte[maxEnd - minBase];
            for (int i = 0; i < rom.Length; i++)
                rom[i] = 0xFF;
            foreach (Segment s in segs)
            {
                if (s.FlashSize <= s.Framing)
                    continue;
                long dst = s.FlashBase + s.Framing - minBase;
                long src = s.DataStart + s.Framing;
                long n = s.FlashSize - s.Framing;
                if (src < 0 || src >= b.Length)
                    continue;
                if (src + n > b.Length) n = b.Length - src;
                if (dst + n > rom.Length) n = rom.Length - dst;
                Array.Copy(b, src, rom, dst, n);
            }
            Version v = new Version();
            v.Name = "Version " + Versions.Count.ToString();
            v.BaseAddress = minBase;
            v.Data = rom;
            Versions.Add(v);
        }

        private void WalkMaps(byte[] b, long start, long end, uint schema)
        {
            long off = start;
            while (off + 8 < end)
            {
                Map m;
                long next;
                if (ParseMap(b, off, end, schema, out m, out next))
                {
                    Maps.Add(m);
                    off = next;
                    continue;
                }
                off++;
            }
        }

        private static readonly HashSet<string> Envelope = new HashSet<string> {
            "(DAMOS)", "OLS 5.0 (Windows)", "Hexdump", "My maps", "Original", "Passenger car", "Engine",
            "Binary data", "0 (Original)", "Version 1" };

        /// <summary>Value texts after the record (layout from A2LReader): FF FF FF FF, 40 bytes, u32 count,
        /// count x u32 value, u32, count x string. recEnd moves past them.</summary>
        private static List<KeyValuePair<long, string>> ReadEnums(byte[] b, long o, uint schema, long limit, ref long recEnd)
        {
            if (o + 48 > limit || Rd32(b, o) != 0xFFFFFFFF)
                return null;
            long p = o + 44;
            uint count = Rd32(b, p);
            p += 4;
            if (count == 0 || count > 1000 || p + 4L * count + 4 > limit)
                return null;
            long[] values = new long[count];
            for (int i = 0; i < count; i++)
                values[i] = (int)Rd32(b, p + 4 * i);
            p += 4L * count + 4;
            List<KeyValuePair<long, string>> result = new List<KeyValuePair<long, string>>();
            for (int i = 0; i < count; i++)
            {
                string text;
                if (!ReadString(b, p, schema, 1000, out text, out p) || p > limit)
                    return null;
                result.Add(new KeyValuePair<long, string>(values[i], text));
            }
            if (!result.Exists(e => e.Value.Trim().Length > 0))
                return null;
            recEnd = p;
            return result;
        }

        /// <summary>Folder table after the map list: 11 88 63 98, u32 count, then per folder
        /// u32 id, u32 type (0x2328 "My maps", 0x2329 "Hexdump", ...), name, and a version dependent tail.</summary>
        private void ReadFolders(byte[] b, long from, uint schema)
        {
            //The first folder is "Hexdump" (type 0x2329): u32 count, u32 id, 29 23 00 00, 07 00 00 00 "Hexdump"
            byte[] pat = { 0x29, 0x23, 0, 0, 7, 0, 0, 0, (byte)'H', (byte)'e', (byte)'x', (byte)'d', (byte)'u', (byte)'m', (byte)'p' };
            long t = -1;
            for (long i = Math.Max(8, from); i + pat.Length <= b.Length; i++)
            {
                if (b[i] != 0x29) continue;
                int k = 1;
                while (k < pat.Length && b[i + k] == pat[k]) k++;
                if (k == pat.Length) { t = i; break; }
            }
            if (t < 0)
                return;
            long p = t - 8;
            uint count = Rd32(b, p);
            if (count == 0 || count > 100000)
                return;
            p += 4;
            for (uint i = 0; i < count; i++)
            {
                if (p + 12 > b.Length)
                    return;
                uint id = Rd32(b, p);
                uint type = Rd32(b, p + 4);
                string name;
                long end;
                if (!ReadString(b, p + 8, schema, 4096, out name, out end))
                    return;
                if (!Folders.ContainsKey(id) && type != 0x2329)
                    Folders[id] = FolderName(name);
                if (i + 1 == count)
                    break;
                //Next entry: small id, known type, readable name
                long next = -1;
                for (long q = end; q + 12 <= b.Length && q < end + 0x200; q++)
                {
                    uint ft = Rd32(b, q + 4), nid = Rd32(b, q);
                    if ((ft != 0 && (ft < 0x2328 || ft > 0x2340)) || nid > 0x100000)
                        continue;
                    string n2;
                    long e2;
                    if (ReadString(b, q + 8, schema, 4096, out n2, out e2) && n2.Length > 0)
                    {
                        next = q;
                        break;
                    }
                }
                if (next < 0)
                    return;
                p = next;
            }
        }

        /// <summary>'NAME: "description"' -&gt; NAME</summary>
        private static string FolderName(string text)
        {
            string n = text.Trim();
            int q = n.IndexOf(": \"", StringComparison.Ordinal);
            if (q > 0)
                n = n.Substring(0, q).Trim();
            return n.TrimEnd('-').Trim();
        }

        /// <summary>A map in several folders is stored once per folder: keep one, with all folder ids.</summary>
        private void MergeDuplicates()
        {
            Dictionary<string, Map> seen = new Dictionary<string, Map>();
            List<Map> result = new List<Map>();
            foreach (Map m in Maps)
            {
                string key = m.Name + "\u0001" + m.Description + "\u0001" + m.Address.ToString() + "\u0001" + m.Columns + "x" + m.Rows +
                    "\u0001" + m.DataType + "\u0001" + m.Scale.ToString("R") + "\u0001" + m.Offset.ToString("R");
                Map first;
                if (seen.TryGetValue(key, out first))
                {
                    foreach (uint f in m.FolderIds)
                        if (!first.FolderIds.Contains(f))
                            first.FolderIds.Add(f);
                    continue;
                }
                seen[key] = m;
                result.Add(m);
            }
            Maps = result;
        }

        /// <summary>Folder names of a map ("" for the root folders), first = main folder.</summary>
        public List<string> FolderNames(Map m)
        {
            List<string> names = new List<string>();
            foreach (uint id in m.FolderIds)
            {
                string n;
                if (id == 0)
                    continue;           //Root folder ("My maps", "-")
                if (Folders.TryGetValue(id, out n) && n.Length > 0 && !names.Contains(n))
                    names.Add(n);
            }
            return names;
        }

        /// <summary>Cursor over the record; reads past the end return 0 and set Fail.</summary>
        private class Cur
        {
            public byte[] B;
            public long O;
            public bool Fail;
            public uint U32() { if (O + 4 > B.Length) { Fail = true; return 0; } uint v = Rd32(B, O); O += 4; return v; }
            public byte U8() { if (O + 1 > B.Length) { Fail = true; return 0; } return B[O++]; }
            public double F64() { if (O + 8 > B.Length) { Fail = true; return 0; } double v = RdF64(B, O); O += 8; return v; }
        }

        private static bool ParseMap(byte[] b, long recStart, long hardLimit, uint schema, out Map map, out long next)
        {
            map = null;
            next = recStart;
            if (schema < 80)
                return false;
            string comment;
            long o;
            List<string> otherNames;
            if (!ReadFolderRef(b, recStart, schema, out comment, out o, out otherNames))
                return false;
            if (Envelope.Contains(comment) || comment.StartsWith("Imported from"))
                return false;
            Cur c = new Cur { B = b, O = o };
            if (b.Length - c.O < 28)
                return false;
            uint kind = c.U32();
            if (kind < 1 || kind > 8)
                return false;
            c.U32();
            uint cellDt = c.U32();
            c.U32();
            uint cellBits = c.U32();          //Number format (radix) 2, 10 or 16
            if (cellBits != 2 && cellBits != 10 && cellBits != 16)
                cellBits = 10;
            if (cellDt > 13)
                return false;
            uint folderId = c.U32();
            string name;
            if (!ReadString(b, c.O, schema, 8192, out name, out c.O))
                return false;
            if (name.Length == 0 && comment.Length == 0)
                return false;

            if (schema >= 298) c.U32();
            if (schema >= 299) c.U32();
            if (schema >= 94) c.U32();
            if (schema >= 74) c.U8();
            if (schema >= 123) c.U32();
            //Value ranges: min/max for 8, 16 and 32 bit cells (format >= 67), format >= 300 adds 48 bytes
            double[] ranges = null;
            if (schema >= 67)
            {
                ranges = new double[6];
                for (int i = 0; i < 6; i++) ranges[i] = c.F64();
                if (schema >= 300) c.O += 48;
            }
            else if (schema >= 66)
                c.O += 16;
            else if (schema < 59)
                c.O += 8;

            bool reciprocal = c.U8() != 0;
            bool cellSigned = c.U8() != 0;
            bool difference = c.U8() != 0;
            bool percent = c.U8() != 0;
            uint a276 = c.U32();
            uint a280 = c.U32();
            uint a396 = c.U32();
            uint a400 = c.U32();
            uint precision = c.U32();
            if (c.Fail)
                return false;

            string label, unit;
            if (!ReadString(b, c.O, schema, 8192, out label, out c.O))
                return false;
            if (!ReadString(b, c.O, schema, 8192, out unit, out c.O))
                return false;
            double scale = c.F64();
            double offset = c.F64();
            uint romAddr = c.U32();
            uint romEnd = c.U32();
            c.U32();
            double divider = 1;
            if (schema >= 264) divider = c.F64();
            if (schema >= 61) c.U32();
            if (schema >= 105) { c.U32(); c.U32(); c.U32(); c.U32(); }
            if (c.Fail)
                return false;

            //Columns (x) = a280, rows (y) = a276: matches the data size in all sample files (format 113...503).
            //The a396/a400 pair used by the original parser for some kinds does not.
            int cb = cellDt != 0 ? BytesFromDataType(cellDt) : CellBitsToBytes(cellBits);
            if (a280 > DimA400Max || a276 > DimA276Max)
                return false;
            int nx = a280 > 0 ? (int)a280 : 1;
            int ny = a276 > 0 ? (int)a276 : 1;
            if (cellDt == 0 && romEnd > romAddr)
            {
                uint cs = (romEnd - romAddr) / (uint)(nx * ny);
                if (cs == 1 || cs == 2 || cs == 4)
                    cb = (int)cs;
            }

            Axis rowsAx, colsAx;
            long o2;
            if (!ReadAxis(b, c.O, schema, ny, out rowsAx, out o2))
                return false;
            if (!ReadAxis(b, o2, schema, nx, out colsAx, out o2))
                return false;

            //Record ends with 01 01 01
            long trailerEnd = Math.Min(o2 + 0x800, hardLimit);
            long recEnd = o2;
            for (long i = o2; i + 3 <= trailerEnd; i++)
            {
                if (b[i] == 1 && b[i + 1] == 1 && b[i + 2] == 1)
                {
                    recEnd = i + 3;
                    break;
                }
            }
            List<KeyValuePair<long, string>> enums = ReadEnums(b, recEnd, schema, hardLimit, ref recEnd);

            Map m = new Map();
            m.Name = name.Trim();
            m.Description = comment.Trim();
            m.OtherNames = otherNames;
            m.FolderIds.Add(folderId);
            m.Enums = enums;
            m.Label = label;
            m.Unit = unit.Length > 0 ? unit : label;
            m.Kind = kind;
            m.Address = romAddr;
            m.EndAddress = romEnd;
            m.Columns = nx;
            m.Rows = ny;
            m.DataType = cellDt;
            m.ElementSize = cb;
            m.BigEndian = IsBigEndianType(cellDt);
            m.Float = IsFloatType(cellDt);
            m.Signed = cellDt != 0 ? cellSigned : ((cb == 1 && cellBits == 10) || offset < 0);
            m.Scale = scale != 0 ? scale : 1;
            m.Offset = offset;
            m.Divider = divider;
            m.Reciprocal = reciprocal;
            m.Difference = difference;
            m.Percent = percent;
            m.Radix = (int)cellBits;
            m.Decimals = precision <= 15 ? (int)precision : -1;
            m.Ranges = ranges;
            if (ranges != null)
            {
                int ri = cb == 1 ? 0 : (cb == 2 ? 2 : 4);
                if (!m.Float && ranges[ri] < ranges[ri + 1])
                {
                    m.Min = ranges[ri];
                    m.Max = ranges[ri + 1];
                }
            }
            m.XAxis = colsAx;
            m.YAxis = rowsAx;
            map = m;
            next = recEnd;
            return true;
        }

        private static bool ReadAxis(byte[] b, long start, uint schema, int count, out Axis ax, out long end)
        {
            ax = null;
            end = start;
            string input, unit;
            long o;
            if (!ReadFolderRef(b, start, schema, out input, out o))
                return false;
            if (!ReadString(b, o, schema, 8192, out unit, out o))
                return false;
            Cur c = new Cur { B = b, O = o };
            double scale = c.F64();
            double offset = c.F64();
            uint source = c.U32();
            uint axisRom = c.U32();
            uint axisDt = c.U32();
            uint dataSize = c.U32();
            uint cellBits = c.U32();
            if (cellBits != 2 && cellBits != 10 && cellBits != 16)
                cellBits = 10;
            bool mirror = c.U8() != 0;
            bool axSigned = c.U8() != 0;
            double divider = 1;
            if (schema >= 264) divider = c.F64();
            if (schema >= 241) c.O += 4;
            uint precision = 0xFFFFFFFF;
            if (schema >= 8) precision = c.U32();
            bool flag3 = false;
            if (schema >= 12) flag3 = c.U8() != 0;
            double[] values = null;
            if (schema >= 73)
            {
                uint inline = c.U32();      //Bytes of values stored in the project (float32)
                if (inline > 0x10000 || c.O + inline > b.Length)
                    return false;
                if (inline >= 4 && inline % 4 == 0)
                {
                    values = new double[inline / 4];
                    for (int i = 0; i < values.Length; i++)
                        values[i] = BitConverter.ToSingle(b, (int)(c.O + i * 4));
                }
                c.O += inline;
            }
            if (schema >= 77) c.U32();
            uint axisRom2 = 0;
            if (schema >= 91) axisRom2 = c.U32();
            if (c.Fail || c.O > b.Length)
                return false;
            string axisId = "";
            if (schema >= 354)
            {
                if (!ReadString(b, c.O, schema, 8192, out axisId, out c.O))
                    return false;
            }
            List<string> labels = null;
            if (schema >= 372)
            {
                uint fc = c.U32();          //Text labels
                if (c.Fail || fc > 0x1000)
                    return false;
                if (fc > 0)
                    labels = new List<string>();
                for (uint i = 0; i < fc; i++)
                {
                    string text;
                    if (!ReadFolderRef(b, c.O, schema, out text, out c.O))
                        return false;
                    labels.Add(text);
                }
            }
            if (schema >= 440) c.U32();
            if (c.Fail)
                return false;

            uint rom = axisRom;
            if (rom == 0 || rom == 0xFFFFFFFF)
                rom = (axisRom2 != 0 && axisRom2 != 0xFFFFFFFF) ? axisRom2 : 0;

            ax = new Axis();
            ax.Name = input.Trim();
            ax.Id = axisId.Trim();
            ax.DataSize = dataSize;
            ax.Unit = unit;
            ax.HasAddress = rom > 0 && rom != 0xFFFFFFFF;
            ax.Address = rom;
            ax.DataType = axisDt;
            ax.ElementSize = axisDt != 0 ? BytesFromDataType(axisDt) : CellBitsToBytes(cellBits);
            ax.Signed = flag3 || axSigned;   //flag3 matches the data (monotonic axes); the byte after Mirror is 0 in all samples
            ax.DataSource = source;
            ax.Radix = (int)cellBits;
            ax.Mirror = mirror;
            ax.Divider = divider;
            ax.Decimals = precision <= 15 ? (int)precision : -1;
            ax.Values = values;
            ax.Labels = labels;
            ax.BigEndian = IsBigEndianType(axisDt);
            ax.Float = IsFloatType(axisDt);
            ax.Count = count;
            ax.Scale = scale;
            ax.Offset = offset;
            end = c.O;
            return true;
        }

        #endregion

        #region Values

        /// <summary>Axis labels stored in the project: text labels (source 8), values (4, scaled as the axis),
        /// or index * scale + offset (0). Empty list: plain index axis. null: values are in the image.</summary>
        public static List<string> AxisLabels(Axis ax, int count)
        {
            if (ax.DataSource == 8 && ax.Labels != null && ax.Labels.Count >= count)
                return ax.Labels.Take(count).Select(l => l.Trim()).ToList();
            if (ax.DataSource == 4 && ax.Values != null && ax.Values.Length >= count)
                return ax.Values.Take(count).Select(v => FormatValue(v * ax.Scale + ax.Offset, ax.Decimals)).ToList();
            if (ax.DataSource == 0)
            {
                if (ax.Scale == 1 && ax.Offset == 0)
                    return new List<string>();
                return Enumerable.Range(0, count).Select(i => FormatValue(i * ax.Scale + ax.Offset, ax.Decimals)).ToList();
            }
            return null;
        }

        public static string FormatValue(double v, int decimals)
        {
            if (decimals >= 0 && decimals <= 9)
                return v.ToString("F" + decimals.ToString(), System.Globalization.CultureInfo.InvariantCulture);
            return v.ToString("G6", System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>Raw cell value at addr of img (elementSize/bigEndian/signed/float as in Map or Axis).</summary>
        public static double ReadRaw(byte[] img, long addr, int size, bool bigEndian, bool signed, bool isFloat)
        {
            byte[] t = new byte[size];
            Array.Copy(img, addr, t, 0, size);
            if (bigEndian && size > 1)
                Array.Reverse(t);
            switch (size)
            {
                case 1: return signed ? (double)(sbyte)t[0] : t[0];
                case 2: return signed ? (double)BitConverter.ToInt16(t, 0) : BitConverter.ToUInt16(t, 0);
                case 4:
                    if (isFloat) return BitConverter.ToSingle(t, 0);
                    return signed ? (double)BitConverter.ToInt32(t, 0) : BitConverter.ToUInt32(t, 0);
                case 8:
                    if (isFloat) return BitConverter.ToDouble(t, 0);
                    return signed ? (double)BitConverter.ToInt64(t, 0) : BitConverter.ToUInt64(t, 0);
            }
            return 0;
        }

        #endregion
    }
}
