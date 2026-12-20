using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using static Helpers;

namespace UniversalPatcher
{
    /// <summary>
    /// .cal calibration file support.
    ///
    /// File = 1024-byte header + flash image. The image is not encrypted.
    ///
    /// Header:
    ///   0x000  17  VIN, ASCII
    ///   0x011  10  PCM hardware/service number, one decimal digit per byte (00 01 02 05 08 09 04 06 03 = 0012589463)
    ///   0x01B   1  N = number of part numbers that follow (1 in P04 files, 8 in P01/P59/E38/E92, 4 in T87A)
    ///   0x01C  N*10  Part numbers, one digit per byte: OS first, then the calibration segments
    ///   ...    zero up to 0x7F
    ///   0x080 896  Comment text, ASCII, padded with spaces (e.g. "CS-14 8/30/25 19% leaner")
    /// The header has no checksum. The image keeps its own GM segment checksums.
    ///
    /// Image layout depends on the platform. The .cal image leaves out the boot block (or the P01/P59 VIN block):
    ///   P04  (512K)       complete flash
    ///   P01/P59, P08 (L6) [0-3FFF][20000-end][8000-1FFFF]; 4000-7FFF (VIN/parameter block) left out
    ///   E38  (2M)         flash 10000-end
    ///   T87A (2M)         flash 30000-end
    ///   E92  (4M)         flash 40000-end
    /// When loading, the left-out area is filled with 0xFF. When saving, it is removed again.
    /// </summary>
    public class CalImageFile
    {
        public const string Extension = ".cal";
        public const int HeaderSize = 0x400;
        private const int VinOffset = 0x00;
        private const int VinLength = 17;
        private const int HwOffset = 0x11;
        private const int CountOffset = 0x1B;
        private const int PnOffset = 0x1C;
        private const int DigitFieldLength = 10;
        private const int MaxPartNumbers = (0x80 - PnOffset) / DigitFieldLength;   //10
        private const int CommentOffset = 0x80;
        private const int CommentLength = HeaderSize - CommentOffset;

        private const int P01VinStart = 0x4000;
        private const int P01CalStart = 0x8000;
        private const int P01OsHigh = 0x20000;

        public enum LayoutType { Full, P01P59, Offset }

        /// <summary>How the image in a .cal maps to the flash.</summary>
        public class ImageLayout
        {
            public LayoutType Type;
            public int FlashSize;
            public int Offset;      //LayoutType.Offset: flash address of the first image byte

            public int ImageSize
            {
                get
                {
                    if (Type == LayoutType.P01P59) return FlashSize - (P01CalStart - P01VinStart);
                    if (Type == LayoutType.Offset) return FlashSize - Offset;
                    return FlashSize;
                }
            }

            public override string ToString()
            {
                if (Type == LayoutType.P01P59) return "P01/P59/P08 order, VIN block 4000-7FFF not included";
                if (Type == LayoutType.Offset) return "flash " + Offset.ToString("X") + "-" + (FlashSize - 1).ToString("X") + ", 0-" + (Offset - 1).ToString("X") + " not included";
                return "complete flash";
            }

            /// <summary>Layout of an image of this size read from a .cal.</summary>
            public static ImageLayout FromImageSize(int imageSize)
            {
                int full = 1;
                while (full < imageSize) full <<= 1;
                ImageLayout l = new ImageLayout();
                l.FlashSize = full;
                int missing = full - imageSize;
                if (missing == 0)
                    l.Type = LayoutType.Full;
                else if (missing == P01CalStart - P01VinStart && (full == 0x80000 || full == 0x100000))
                    l.Type = LayoutType.P01P59;
                else
                {
                    l.Type = LayoutType.Offset;
                    l.Offset = missing;
                }
                return l;
            }

            /// <summary>Layout for writing a bin of the given UniversalPatcher config/platform as .cal.</summary>
            public static ImageLayout FromPlatform(string config, int flashSize)
            {
                string c = (config ?? "").ToLowerInvariant();
                ImageLayout l = new ImageLayout();
                l.FlashSize = flashSize;
                l.Type = LayoutType.Full;
                if ((c.Contains("p01") || c.Contains("p59") || c.Contains("p08")) && (flashSize == 0x80000 || flashSize == 0x100000))
                    l.Type = LayoutType.P01P59;
                else if (c.Contains("e38") && flashSize == 0x200000)
                    SetOffset(l, 0x10000);
                else if (c.Contains("t87") && flashSize == 0x200000)
                    SetOffset(l, 0x30000);
                else if (c.Contains("e92") && flashSize == 0x400000)
                    SetOffset(l, 0x40000);
                return l;
            }

            private static void SetOffset(ImageLayout l, int offset)
            {
                l.Type = LayoutType.Offset;
                l.Offset = offset;
            }

            public byte[] ToFlash(byte[] image)
            {
                if (image.Length != ImageSize)
                    throw new Exception(".cal: image size " + image.Length.ToString("X") + " does not match layout (" + ImageSize.ToString("X") + ")");
                if (Type == LayoutType.Full)
                    return (byte[])image.Clone();
                byte[] flash = new byte[FlashSize];
                for (int i = 0; i < flash.Length; i++)
                    flash[i] = 0xFF;
                if (Type == LayoutType.Offset)
                {
                    Array.Copy(image, 0, flash, Offset, image.Length);
                }
                else
                {
                    int osHighLen = FlashSize - P01OsHigh;
                    Array.Copy(image, 0, flash, 0, P01VinStart);
                    Array.Copy(image, P01VinStart, flash, P01OsHigh, osHighLen);
                    Array.Copy(image, P01VinStart + osHighLen, flash, P01CalStart, P01OsHigh - P01CalStart);
                }
                return flash;
            }

            public byte[] FromFlash(byte[] flash)
            {
                if (flash.Length != FlashSize)
                    throw new Exception(".cal: bin size " + flash.Length.ToString("X") + " does not match layout (" + FlashSize.ToString("X") + ")");
                if (Type == LayoutType.Full)
                    return (byte[])flash.Clone();
                byte[] image = new byte[ImageSize];
                if (Type == LayoutType.Offset)
                {
                    Array.Copy(flash, Offset, image, 0, image.Length);
                }
                else
                {
                    int osHighLen = FlashSize - P01OsHigh;
                    Array.Copy(flash, 0, image, 0, P01VinStart);
                    Array.Copy(flash, P01OsHigh, image, P01VinStart, osHighLen);
                    Array.Copy(flash, P01CalStart, image, P01VinStart + osHighLen, P01OsHigh - P01CalStart);
                }
                return image;
            }
        }

        public string FileName { get; private set; }
        public byte[] Header { get; private set; }
        public ImageLayout Layout { get; set; }

        public string Vin { get { return Encoding.ASCII.GetString(Header, VinOffset, VinLength).TrimEnd('\0', ' '); } }
        public string HardwareNumber { get { return ReadDigits(Header, HwOffset); } }
        public int PartNumberCount { get { return Header[CountOffset]; } }
        public string OsId { get { return PartNumberCount > 0 ? ReadDigits(Header, PnOffset) : ""; } }
        public string Comment { get { return Encoding.ASCII.GetString(Header, CommentOffset, CommentLength).TrimEnd(' ', '\0'); } }

        public List<string> PartNumbers
        {
            get
            {
                List<string> l = new List<string>();
                for (int i = 0; i < PartNumberCount; i++)
                    l.Add(ReadDigits(Header, PnOffset + i * DigitFieldLength).TrimStart('0'));
                return l;
            }
        }

        public static bool HasCalExtension(string fileName)
        {
            return !string.IsNullOrEmpty(fileName) &&
                string.Equals(Path.GetExtension(fileName), Extension, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>True when the file has a .cal extension and a valid .cal header.</summary>
        public static bool IsCalFile(string fileName)
        {
            if (!HasCalExtension(fileName) || !File.Exists(fileName))
                return false;
            long len = new FileInfo(fileName).Length;
            if (len <= HeaderSize || (len - HeaderSize) % 0x400 != 0)
                return false;
            byte[] hdr = new byte[HeaderSize];
            using (FileStream fs = File.OpenRead(fileName))
            {
                if (fs.Read(hdr, 0, HeaderSize) != HeaderSize)
                    return false;
            }
            return IsValidHeader(hdr);
        }

        public static bool IsValidHeader(byte[] hdr)
        {
            if (hdr == null || hdr.Length < HeaderSize)
                return false;
            for (int i = 0; i < VinLength; i++)
            {
                byte b = hdr[VinOffset + i];
                if (b != 0 && (b < 0x20 || b > 0x7E))
                    return false;
            }
            int count = hdr[CountOffset];
            if (count < 1 || count > MaxPartNumbers)
                return false;
            for (int i = 0; i < DigitFieldLength; i++)
                if (hdr[HwOffset + i] > 9)
                    return false;
            int end = PnOffset + count * DigitFieldLength;
            for (int i = PnOffset; i < end; i++)
                if (hdr[i] > 9)
                    return false;
            for (int i = end; i < CommentOffset; i++)
                if (hdr[i] != 0)
                    return false;
            return true;
        }

        /// <summary>Load a .cal. Returns the header; flash gets the full flash image (left-out areas 0xFF).</summary>
        public static CalImageFile Load(string fileName, out byte[] flash)
        {
            byte[] all = File.ReadAllBytes(fileName);
            if (all.Length <= HeaderSize)
                throw new Exception(Path.GetFileName(fileName) + ": too short for a .cal file");
            CalImageFile cal = new CalImageFile();
            cal.FileName = fileName;
            cal.Header = new byte[HeaderSize];
            Array.Copy(all, 0, cal.Header, 0, HeaderSize);
            if (!IsValidHeader(cal.Header))
                throw new Exception(Path.GetFileName(fileName) + ": not a .cal file (invalid header)");
            byte[] image = new byte[all.Length - HeaderSize];
            Array.Copy(all, HeaderSize, image, 0, image.Length);
            cal.Layout = ImageLayout.FromImageSize(image.Length);
            flash = cal.Layout.ToFlash(image);
            return cal;
        }

        /// <summary>Header for a new .cal made from a plain bin. VIN is searched from the flash;
        /// hardware number is unknown and left as zeros. partNumbers: OS first, then calibration segments.</summary>
        public static CalImageFile CreateNew(byte[] flash, ImageLayout layout, IList<string> partNumbers)
        {
            CalImageFile cal = new CalImageFile();
            cal.Layout = layout;
            cal.Header = new byte[HeaderSize];
            for (int i = CommentOffset; i < HeaderSize; i++)
                cal.Header[i] = 0x20;
            string vin = FindVin(flash);
            if (vin != null)
                Encoding.ASCII.GetBytes(vin, 0, VinLength, cal.Header, VinOffset);
            cal.SetPartNumbers(partNumbers);
            return cal;
        }

        /// <summary>Replace the part number list (OS first). Non-numeric entries are skipped.</summary>
        public void SetPartNumbers(IList<string> partNumbers)
        {
            for (int i = PnOffset; i < CommentOffset; i++)
                Header[i] = 0;
            int n = 0;
            if (partNumbers != null)
            {
                foreach (string pn in partNumbers)
                {
                    ulong val;
                    if (n >= MaxPartNumbers || pn == null || !ulong.TryParse(pn.Trim(), out val))
                        continue;
                    WriteDigits(Header, PnOffset + n * DigitFieldLength, val);
                    n++;
                }
            }
            if (n == 0)
                n = 1;      //Count is never 0 in .cal files
            Header[CountOffset] = (byte)n;
        }

        public void SetOsId(string os)
        {
            ulong val;
            if (string.IsNullOrEmpty(os) || !ulong.TryParse(os.Trim(), out val))
                return;
            WriteDigits(Header, PnOffset, val);
        }

        public void SetComment(string text)
        {
            byte[] t = Encoding.ASCII.GetBytes(text ?? "");
            for (int i = 0; i < CommentLength; i++)
                Header[CommentOffset + i] = i < t.Length ? t[i] : (byte)0x20;
        }

        /// <summary>Write header + image (flash in this file's layout). Header OS id is updated.</summary>
        public void Save(string fileName, byte[] flash, string os)
        {
            if (Layout == null)
                Layout = ImageLayout.FromImageSize(flash.Length);
            byte[] image = Layout.FromFlash(flash);
            SetOsId(os);
            using (FileStream fs = File.Create(fileName))
            {
                fs.Write(Header, 0, HeaderSize);
                fs.Write(image, 0, image.Length);
            }
            FileName = fileName;
        }

        public override string ToString()
        {
            string hw = HardwareNumber.TrimStart('0');
            return "VIN " + Vin + ", PCM " + (hw.Length > 0 ? hw : "(unknown)") + ", P/N " + string.Join(" ", PartNumbers.ToArray()) +
                (Comment.Length > 0 ? ", \"" + Comment.Replace("\r", " ").Replace("\n", " ").Trim() + "\"" : "") +
                (Layout != null ? ", image: " + Layout.ToString() : "");
        }

        private static string ReadDigits(byte[] buf, int offset)
        {
            StringBuilder sb = new StringBuilder(DigitFieldLength);
            for (int i = 0; i < DigitFieldLength; i++)
                sb.Append((char)('0' + buf[offset + i]));
            return sb.ToString();
        }

        private static void WriteDigits(byte[] buf, int offset, ulong value)
        {
            for (int i = DigitFieldLength - 1; i >= 0; i--)
            {
                buf[offset + i] = (byte)(value % 10);
                value /= 10;
            }
        }

        /// <summary>First 17-character string in the image that passes the North American VIN check digit.</summary>
        private static string FindVin(byte[] image)
        {
            const string trans = "0123456789.ABCDEFGH..JKLMN.P.R..STUVWXYZ";
            int[] weights = { 8, 7, 6, 5, 4, 3, 2, 10, 0, 9, 8, 7, 6, 5, 4, 3, 2 };
            for (int start = 0; start + VinLength <= image.Length; start++)
            {
                int sum = 0;
                bool ok = true;
                for (int i = 0; i < VinLength; i++)
                {
                    char c = (char)image[start + i];
                    if (c == 'I' || c == 'O' || c == 'Q') { ok = false; break; }
                    int v;
                    if (c >= '0' && c <= '9') v = c - '0';
                    else if (c >= 'A' && c <= 'Z') v = (trans.IndexOf(c) % 10);
                    else { ok = false; break; }
                    sum += v * weights[i];
                }
                if (!ok)
                    continue;
                int check = sum % 11;
                char expected = check == 10 ? 'X' : (char)('0' + check);
                if ((char)image[start + 8] == expected)
                    return Encoding.ASCII.GetString(image, start, VinLength);
            }
            return null;
        }
    }
}
