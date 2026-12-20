using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using static Helpers;

namespace UniversalPatcher
{
    /// <summary>
    /// .tun tune file (format version 7) support. EXPERIMENTAL.
    ///
    /// File = zlib stream (2-byte header + deflate + 4-byte Adler-32, big endian).
    /// Decompressed:
    ///   ASCII metadata, CRLF lines:
    ///     [FILE],2 / VERSION=7.1 / DECSEP=.
    ///     [INFO],n      X=..., VIN=..., PCM=..., Rev98=...
    ///     [COMMENTS],n
    ///     [HISTORY],n   TEXT="date",,,"table","..."
    ///     [End_Of_Meta_Data],0
    ///   followed by one or more flash images, each a power of two in size and scrambled on its own:
    ///     stored[s] = SwapNibbles(flash[BitReverse(s)]) XOR PopCount(s)
    ///   s = index inside that image, BitReverse over log2(image size) bits.
    ///   Most files have one image (LB7/LLY 512K or 1M). LBZ/LMM files can have 0x280000 bytes:
    ///   2M ECM + 512K Allison TCM. The first image is used, the others are kept for saving.
    ///
    /// Areas outside the tune are stored as 0x00 (e.g. LB7 0x70000-0x7FFFF, 4AFC fill in a real read).
    /// Verified on GM LB7 (E54) files: code and calibration byte-exact against a read of the same OS.
    /// LLY checked against a .cal file of the same OS, LBZ/LMM (ECM + TCM) by PowerPC code alignment.
    /// The meaning of [INFO] X= is unknown (checksum/signature?). It is kept as it was when saving,
    /// so the program that made the file may refuse a modified file.
    /// </summary>
    public class TunImageFile
    {
        public const string Extension = ".tun";
        private const string MetaEnd = "[End_Of_Meta_Data],0\r\n";
        private const int MaxMetaSize = 0x100000;

        public string FileName { get; private set; }
        /// <summary>Metadata text, including the [End_Of_Meta_Data] line.</summary>
        public string Header { get; private set; }
        /// <summary>Decoded images in file order. Images[0] is the one opened in UniversalPatcher.</summary>
        public List<byte[]> Images { get; private set; }
        public int ImageSize { get { return Images[0].Length; } }

        /// <summary>Short name for an image: ECM/TCM when the file has two images (LBZ/LMM), otherwise image n/m.</summary>
        public string ImageName(int imageIndex)
        {
            if (Images == null || Images.Count < 2)
                return "";
            if (Images.Count == 2)
                return imageIndex == 0 ? "ECM" : "TCM";
            return "image " + (imageIndex + 1).ToString() + "/" + Images.Count.ToString();
        }

        public string Vin { get { return GetInfo("VIN"); } }
        public string Pcm { get { return GetInfo("PCM"); } }
        public string FormatVersion { get { return GetInfo("VERSION"); } }

        public int HistoryCount
        {
            get
            {
                foreach (string line in HeaderLines())
                {
                    if (line.StartsWith("[HISTORY],", StringComparison.OrdinalIgnoreCase))
                    {
                        int n;
                        if (int.TryParse(line.Substring(10).Trim(), out n))
                            return n;
                    }
                }
                return 0;
            }
        }

        public static bool HasTunExtension(string fileName)
        {
            return !string.IsNullOrEmpty(fileName) &&
                string.Equals(Path.GetExtension(fileName), Extension, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>True when the file has a .tun extension and starts with a zlib header.</summary>
        public static bool IsTunFile(string fileName)
        {
            if (!HasTunExtension(fileName) || !File.Exists(fileName))
                return false;
            byte[] hdr = new byte[2];
            using (FileStream fs = File.OpenRead(fileName))
            {
                if (fs.Read(hdr, 0, 2) != 2)
                    return false;
            }
            return IsZlibHeader(hdr[0], hdr[1]);
        }

        private static bool IsZlibHeader(byte cmf, byte flg)
        {
            return (cmf & 0x0F) == 8 && (cmf >> 4) <= 7 && ((cmf << 8) | flg) % 31 == 0 && (flg & 0x20) == 0;
        }

        /// <summary>Load a .tun. flash gets the descrambled image number imageIndex (0 = first image, ECM).</summary>
        public static TunImageFile Load(string fileName, out byte[] flash, int imageIndex = 0)
        {
            byte[] z = File.ReadAllBytes(fileName);
            if (z.Length < 8 || !IsZlibHeader(z[0], z[1]))
                throw new Exception(Path.GetFileName(fileName) + ": not a .tun file (no zlib header)");
            byte[] raw = Inflate(z);
            int metaLen = FindMetaEnd(raw);
            if (metaLen < 0)
                throw new Exception(Path.GetFileName(fileName) + ": not a .tun file (metadata end not found)");
            int total = raw.Length - metaLen;
            List<int> sizes = SplitImageSizes(total);
            if (sizes == null)
                throw new Exception(Path.GetFileName(fileName) + ": unexpected .tun image size " + total.ToString("X"));

            TunImageFile tun = new TunImageFile();
            tun.FileName = fileName;
            tun.Header = Encoding.ASCII.GetString(raw, 0, metaLen);
            tun.Images = new List<byte[]>();
            int pos = metaLen;
            foreach (int size in sizes)
            {
                tun.Images.Add(Descramble(raw, pos, size));
                pos += size;
            }
            if (imageIndex < 0 || imageIndex >= tun.Images.Count)
                throw new Exception(Path.GetFileName(fileName) + ": image " + (imageIndex + 1).ToString() + " not found, file has " + tun.Images.Count.ToString() + " image(s)");
            flash = (byte[])tun.Images[imageIndex].Clone();
            return tun;
        }

        /// <summary>Write metadata (unchanged) + scrambled images. flash replaces Images[imageIndex] and must be the same size;
        /// the other images are written as they are in this object.</summary>
        public void Save(string fileName, byte[] flash, int imageIndex = 0)
        {
            if (imageIndex < 0 || imageIndex >= Images.Count)
                throw new Exception(".tun: image " + (imageIndex + 1).ToString() + " not found");
            if (flash.Length != Images[imageIndex].Length)
                throw new Exception(".tun: bin size " + flash.Length.ToString("X") + " does not match the original image (" + Images[imageIndex].Length.ToString("X") + ")");
            Images[imageIndex] = (byte[])flash.Clone();
            byte[] hdr = Encoding.ASCII.GetBytes(Header);
            int total = hdr.Length;
            foreach (byte[] img in Images)
                total += img.Length;
            byte[] raw = new byte[total];
            Buffer.BlockCopy(hdr, 0, raw, 0, hdr.Length);
            int pos = hdr.Length;
            foreach (byte[] img in Images)
            {
                Scramble(img, raw, pos);
                pos += img.Length;
            }
            File.WriteAllBytes(fileName, Deflate(raw));
            FileName = fileName;
        }

        /// <summary>Image sizes in a payload of this length: largest power of two first (0x280000 = 0x200000 + 0x80000).</summary>
        private static List<int> SplitImageSizes(int total)
        {
            List<int> sizes = new List<int>();
            int left = total;
            while (left > 0)
            {
                int size = 1;
                while (size * 2 <= left)
                    size *= 2;
                if (size < 0x10000 || sizes.Count >= 4)
                    return null;
                sizes.Add(size);
                left -= size;
            }
            return sizes.Count > 0 ? sizes : null;
        }

        private static byte[] Descramble(byte[] raw, int offset, int size)
        {
            int bits = Log2(size);
            byte[] img = new byte[size];
            for (int s = 0; s < size; s++)
            {
                byte v = (byte)(raw[offset + s] ^ PopCount(s));
                img[BitReverse(s, bits)] = (byte)((v << 4) | (v >> 4));
            }
            return img;
        }

        private static void Scramble(byte[] img, byte[] raw, int offset)
        {
            int bits = Log2(img.Length);
            for (int s = 0; s < img.Length; s++)
            {
                byte v = img[BitReverse(s, bits)];
                raw[offset + s] = (byte)((byte)((v << 4) | (v >> 4)) ^ PopCount(s));
            }
        }

        public override string ToString()
        {
            string vin = Vin;
            string pcm = Pcm;
            return ".tun" + (FormatVersion.Length > 0 ? " V" + FormatVersion : "") +
                (vin.Length > 0 ? ", VIN " + vin : "") +
                (pcm.Length > 0 ? ", PCM " + pcm : "") +
                ", history entries " + HistoryCount.ToString() +
                ", image" + (Images.Count > 1 ? "s" : "") + " " + string.Join(" + ", Images.ConvertAll(i => "0x" + i.Length.ToString("X")).ToArray()) + " bytes";
        }

        private IEnumerable<string> HeaderLines()
        {
            return (Header ?? "").Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
        }

        private string GetInfo(string key)
        {
            string prefix = key + "=";
            foreach (string line in HeaderLines())
            {
                if (line.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return line.Substring(prefix.Length).Trim();
            }
            return "";
        }

        private static int FindMetaEnd(byte[] d)
        {
            byte[] m = Encoding.ASCII.GetBytes(MetaEnd);
            int limit = Math.Min(d.Length - m.Length, MaxMetaSize);
            for (int i = 0; i <= limit; i++)
            {
                int j = 0;
                while (j < m.Length && d[i + j] == m[j])
                    j++;
                if (j == m.Length)
                    return i + m.Length;
            }
            return -1;
        }

        private static int Log2(int n)
        {
            if (n <= 0 || (n & (n - 1)) != 0)
                return -1;
            int bits = 0;
            while ((1 << bits) < n)
                bits++;
            return bits;
        }

        private static byte PopCount(int x)
        {
            int c = 0;
            while (x != 0)
            {
                x &= x - 1;
                c++;
            }
            return (byte)c;
        }

        private static int BitReverse(int x, int bits)
        {
            int r = 0;
            for (int i = 0; i < bits; i++)
            {
                r = (r << 1) | (x & 1);
                x >>= 1;
            }
            return r;
        }

        //.NET 4.0 DeflateStream handles raw deflate only: skip the 2-byte zlib header, ignore the Adler-32 trailer
        private static byte[] Inflate(byte[] z)
        {
            using (MemoryStream ms = new MemoryStream(z, 2, z.Length - 2))
            using (DeflateStream ds = new DeflateStream(ms, CompressionMode.Decompress))
            using (MemoryStream outMs = new MemoryStream())
            {
                byte[] buffer = new byte[0x10000];
                int r;
                while ((r = ds.Read(buffer, 0, buffer.Length)) > 0)
                    outMs.Write(buffer, 0, r);
                return outMs.ToArray();
            }
        }

        private static byte[] Deflate(byte[] data)
        {
            using (MemoryStream outMs = new MemoryStream())
            {
                outMs.WriteByte(0x78);
                outMs.WriteByte(0x9C);
                using (DeflateStream ds = new DeflateStream(outMs, CompressionMode.Compress, true))
                {
                    ds.Write(data, 0, data.Length);
                }
                uint a = 1, b = 0;
                for (int i = 0; i < data.Length; i++)
                {
                    a = (a + data[i]) % 65521;
                    b = (b + a) % 65521;
                }
                uint adler = (b << 16) | a;
                outMs.WriteByte((byte)(adler >> 24));
                outMs.WriteByte((byte)(adler >> 16));
                outMs.WriteByte((byte)(adler >> 8));
                outMs.WriteByte((byte)adler);
                return outMs.ToArray();
            }
        }
    }
}
