using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Serialization;
using UniversalPatcher;
using static Upatcher;

public static class Helpers
{
    public static string ExtraCategories = "* * * * Extra categories * * * *";
    public static string EmptyCategories = "(Empty)";
    public static string PatchFilter = "PATCH files (*.patch;*.xml)|*.patch;*.xml|All files (*.*)|*.*";
    public static string XmlPatchFilter = "XMLPATCH files(*.xmlpatch)|*.xmlpatch|All files(*.*)|*.*";
    public static string UpxLogFilter = "UPX log files (*.upxlog;*.csv)|*.upxlog;*.csv|All files (*.*)|*.*";
    public static string BinFilter = "BIN files (*.bin;*.phz;*.cal;*.tun;*.ols)|*.bin;*.phz;*.cal;*.tun;*.ols|All files (*.*)|*.*";
    public static string CsvFilter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
    public static string DbcFilter = "DBC files (*.dbc)|*.dbc|All files (*.*)|*.*";
    public static string XmlFilter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string TunerSessionFilter = "Session files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string JProfileFilter = "Jprofile files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string HistogramFilter = "Histogram files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string ChecksumSearchFilter = "Cksum files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string DisplayProfileFilter = "DisplayProfile files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string PidParmFilter = "PidParameter files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string TablelistFilter = "Tablelist files (*.upx;*.xml)|*.upx;*.xml|All files (*.*)|*.*";
    //Opening only: map definitions of .kp/.ols files can be loaded like a tablelist, not saved
    public static string TablelistOpenFilter = "Tablelist files (*.upx;*.xml;*.kp;*.ols)|*.upx;*.xml;*.kp;*.ols|Tablelist files (*.upx;*.xml)|*.upx;*.xml|Map packs (*.kp;*.ols)|*.kp;*.ols|All files (*.*)|*.*";
    public static string PlatformConfigFilter = "Platform files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string SegmentseekFilter = "Segmentseek files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string TableseekFilter = "Tableseek files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string AutodetectFilter = "Autodetect files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string SegmentConfigFilter = "SegmentConfig files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string TableSearchFilter = "Tablesearch files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string DashboardFilter = "Dash files (*.xml)|*.xml|All files (*.*)|*.*";
    public static string XmlXFilter = "XMLX files (*.xmlx)|*.xmlx|All files (*.*)|*.*";
    public static string TxtFilter = "TXT files (*.txt)|*.txt|All files (*.*)|*.*";
    public static string DebuglogFilter = "Debug log files (*.txt)|*.txt|All files (*.*)|*.*";
    public static string AnalyzerFilter = "Analyzer files (*.txt)|*.txt|All files (*.*)|*.*";
    public static string ScriptFilter = "Script files (*.txt)|*.txt|All files (*.*)|*.*";
    public static string XdfFilter = "XDF files (*.xdf)|*.xdf|All files (*.*)|*.*";
    public static string RtfFilter = "RTF files (*.rtf)|*.rtf|All files (*.*)|*.*";
    public static string RtfFTxtFilter = "RTF or TXT (*.rtf;*.txt)|*.rtf;*.txt|All files (*.*)|*.*";
    public static string ProfileFilter = "XML files (*.xml)|*.xml|LogProfile files (*.logprofile)|*.logprofile|All files (*.*)|*.*";
    public static string ZipFilter = "ZIP files (*.zip)|*.zip|All files (*.*)|*.*";

    public static string[] OnStrings = { "on", "enabled", "enable", "reduced", "low", "active", "set", "open", "yes", "good", "presed", "pressed", "true" };
    public static string[] OffStrings = { "off", "disabled", "disable", "normal", "inactive", "not set", "closed", "no", "bad", "released", "false" };

    public static UPLogger uPLogger = new UPLogger();
    public static DataLogger.LogDataEvents LoggerDataEvents = new DataLogger.LogDataEvents();

    public static List<object> ClipBrd;
    private static int? _processId;

    public static void Logger(string LogText, Boolean NewLine = true, bool Bold = false)
    {
        uPLogger.Add(LogText, NewLine, Bold);
    }
    public static void LoggerBold(string LogText, Boolean NewLine = true)
    {
        Logger(LogText, NewLine, true);
    }
    public static int ProcessId
    {
        get
        {
            if (_processId == null)
            {
                using (var thisProcess = System.Diagnostics.Process.GetCurrentProcess())
                {
                    _processId = thisProcess.Id;
                }
            }
            return _processId.Value;
        }
    }
    /*
    public static byte[] ReadBin(string FileName)
    {

        uint Length = (uint)new FileInfo(FileName).Length;
        byte[] buf = new byte[Length];

        long offset = 0;
        long remaining = Length;

        using (BinaryReader freader = new BinaryReader(File.Open(FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)))
        {
            freader.BaseStream.Seek(0, 0);
            while (remaining > 0)
            {
                int read = freader.Read(buf, (int)offset, (int)remaining);
                if (read <= 0)
                    throw new EndOfStreamException
                        (String.Format("End of stream reached with {0} bytes left to read", remaining));
                remaining -= read;
                offset += read;
            }
            freader.Close();
        }
        return buf;
    }
    
    public static void WriteBinToFile(string FileName, byte[] Buf)
    {
        using (FileStream stream = new FileStream(FileName, FileMode.Create))
        {
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write(Buf);
                writer.Close();
            }
        }
    }
    */
    public static void WriteSegmentToFile(string FileName, List<Block> Addr, byte[] Buf)
    {
        using (FileStream stream = new FileStream(FileName, FileMode.Create))
        {
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                for (int b = 0; b < Addr.Count; b++)
                {
                    uint StartAddr = Addr[b].Start;
                    uint Length = Addr[b].End - Addr[b].Start + 1;
                    writer.Write(Buf, (int)StartAddr, (int)Length);
                }
                writer.Close();
            }
        }
    }

    /*
    public static string ReadTextFile(string fileName)
    {
        StreamReader sr = new StreamReader(fileName);
        string fileContent = sr.ReadToEnd();
        sr.Close();
        return fileContent;
    }

    public static void WriteTextFile(string fileName, string fileContent, bool append = false)
    {
        using (StreamWriter writetext = new StreamWriter(fileName, append))
        {
            writetext.Write(fileContent);
        }
    }
    */
    public static List<string> SelectMultipleFiles(string Title = "Select files", string Filter = "BIN files (*.bin;*.phz;*.cal;*.tun;*.ols)|*.bin;*.phz;*.cal;*.tun;*.ols|All files (*.*)|*.*", string defaultFile = "")
    {
        List<string> fileList = new List<string>();

        OpenFileDialog fdlg = new OpenFileDialog();
        if (Filter == BinFilter)
        {
            fdlg.InitialDirectory = GetLastFolder(BinFilter);
            Filter = GenerateFilter();
        }
        if (defaultFile.Length > 0)
        {

            fdlg.FileName = Path.GetFileName(defaultFile);
            fdlg.InitialDirectory = Path.GetDirectoryName(defaultFile);
        }
        else
        {
            fdlg.InitialDirectory = GetLastFolder(Filter);
        }

        fdlg.Title = Title;
        fdlg.Filter = Filter;
        fdlg.FilterIndex = 1;
        fdlg.RestoreDirectory = true;
        fdlg.Multiselect = true;
        if (fdlg.ShowDialog() == DialogResult.OK)
        {
            foreach (string fName in fdlg.FileNames)
                fileList.Add(fName);
        }
        return fileList;
    }

    private static string GenerateFilter()
    {
        //Formats from the optional ForeignFormats.dll: "" when it is not installed
        string foreignPatterns = ForeignFormatPlugin.ImageFilterPatterns();
        string Filter = "BIN/PHZ/CAL/TUN/OLS" + ForeignFormatPlugin.ImageFilterNames() + " files (*.bin;*.phz;*.cal;*.tun;*.ols" + foreignPatterns + ")|*.bin;*.phz;*.cal;*.tun;*.ols" + foreignPatterns + "|BIN files (*.bin)|*.bin";
        int def = int.MaxValue;
        for (int f = 0; f < fileTypeList.Count; f++)
        {
            if (fileTypeList[f].Default)
                def = f;
        }

        if (def < int.MaxValue)
        {
            Filter = fileTypeList[def].Description + "|" + fileTypeList[def].Extension;
        }
        for (int f = 0; f < fileTypeList.Count; f++)
        {
            if (f != def)
            {
                string newFilter = "|" + fileTypeList[f].Description + "|" + fileTypeList[f].Extension;
                Filter += newFilter;
            }
        }
        if (!fileTypeList.Any(X => X.Extension != null && X.Extension.ToLower().Contains("*.phz")))
            Filter += "|PcmHammer PHZ files (*.phz)|*.phz";
        if (!fileTypeList.Any(X => X.Extension != null && X.Extension.ToLower().Contains("*.cal")))
            Filter += "|CAL files (*.cal)|*.cal";
        if (!fileTypeList.Any(X => X.Extension != null && X.Extension.ToLower().Contains("*.tun")))
            Filter += "|TUN files, experimental (*.tun)|*.tun";
        if (!fileTypeList.Any(X => X.Extension != null && X.Extension.ToLower().Contains("*.ols")))
            Filter += "|OLS files, read only (*.ols)|*.ols";
        foreach (ForeignFormatInfo ff in ForeignFormatPlugin.ImageFormats)
        {
            if (!fileTypeList.Any(X => X.Extension != null && X.Extension.ToLower().Contains(ff.Patterns.ToLower())))
                Filter += "|" + ff.Filter;
        }
        Filter += "|All files (*.*)|*.*";
        return Filter;
    }

    public static string GetLastFolder(string Filter)
    {
        FiletypeFolder lastfolder = LastFolders.Where(X => X.Filter == Filter).FirstOrDefault();
        if (lastfolder == null)
        {
            if (Filter == XdfFilter)
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Tunerpro Files", "Bin Definitions");
            }
            else if (Filter == XmlFilter)
            {
                return XmlPaths.Root;
            }
            else if (Filter == PatchFilter || Filter == XmlPatchFilter)
            {
                return Path.Combine(Application.StartupPath, "Patches");
            }
            return "";
        }
        else
        {
            return lastfolder.LastFolder;
        }
    }
    public static void SetLastFolder(string Filter, string Folder)
    {
        try
        {
            FiletypeFolder lastfolder = LastFolders.Where(X => X.Filter == Filter).FirstOrDefault();
            if (lastfolder == null)
            {
                lastfolder = new FiletypeFolder();
                lastfolder.Filter = Filter;
                lastfolder.LastFolder = "";
                LastFolders.Add(lastfolder);
            }
            if (Folder != lastfolder.LastFolder)
            {
                lastfolder.LastFolder = Folder;
                string lastFoldersFile = XmlPaths.Get("lastfolders.xml");
                using (FileStream stream = new FileStream(lastFoldersFile, FileMode.Create))
                {
                    System.Xml.Serialization.XmlSerializer writer = new System.Xml.Serialization.XmlSerializer(typeof(List<FiletypeFolder>));
                    writer.Serialize(stream, LastFolders);
                    stream.Close();
                }

            }
        }
        catch (Exception ex)
        {
            var st = new StackTrace(ex, true);
            // Get the top stack frame
            var frame = st.GetFrame(st.FrameCount - 1);
            // Get the line number from the stack frame
            var line = frame.GetFileLineNumber();
            LoggerBold("Error, j2534Client line " + line + ": " + ex.Message);
        }
    }
    public static string SelectFile(string Title = "Select file", string Filter = "BIN files (*.bin)|*.bin|All files (*.*)|*.*", string defaultFile = "")
    {
        OpenFileDialog fdlg = new OpenFileDialog();
        fdlg.Title = Title;
        fdlg.Filter = Filter;
        fdlg.FilterIndex = 1;
        fdlg.RestoreDirectory = true;
        if (Filter == "" || Filter == BinFilter)
        {
            fdlg.Filter = GenerateFilter();
        }
        if (!string.IsNullOrEmpty(defaultFile))
        {
            fdlg.FileName = Path.GetFileName(defaultFile);
            fdlg.InitialDirectory = Path.GetDirectoryName(defaultFile);
        }
        else
        {
            fdlg.InitialDirectory = GetLastFolder(Filter);
        }

        if (fdlg.ShowDialog() == DialogResult.OK)
        {
            SetLastFolder(Filter, Path.GetDirectoryName(fdlg.FileName));
            return fdlg.FileName;
        }
        return "";
    }

    public static string SelectSaveFile(string Filter = "", string defaultFileName = "")
    {
        SaveFileDialog fdlg = new SaveFileDialog();
        fdlg.Filter = Filter;
        fdlg.RestoreDirectory = true;
        fdlg.Title = "Save to file";
        if (Filter == "" || Filter == BinFilter)
        {
            fdlg.Filter = GenerateFilter();
        }
        if (!string.IsNullOrEmpty(defaultFileName))
        {
            fdlg.FileName = Path.GetFileName(defaultFileName);
            string defPath = Path.GetDirectoryName(defaultFileName);
            if (defPath != "")
            {
                fdlg.InitialDirectory = defPath;
            }
        }
        else
        {
            fdlg.InitialDirectory =  GetLastFolder(Filter);
        }

        if (fdlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            SetLastFolder(Filter, Path.GetDirectoryName(fdlg.FileName));
            return fdlg.FileName;
        }
        else
            return "";
    }

    public static string SelectFolder(string Title, string defaultFolder = "")
    {
        string folderPath = "";
        OpenFileDialog folderBrowser = new OpenFileDialog();
        // Set validate names and check file exists to false otherwise windows will
        // not let you select "Folder Selection."
        folderBrowser.ValidateNames = false;
        folderBrowser.CheckFileExists = false;
        folderBrowser.CheckPathExists = true;
        if (defaultFolder.Length > 0)
            folderBrowser.InitialDirectory = defaultFolder;
        // Always default to Folder Selection.
        folderBrowser.Title = Title;
        folderBrowser.FileName = "Folder Selection";
        if (folderBrowser.ShowDialog() == DialogResult.OK)
        {
            folderPath = Path.GetDirectoryName(folderBrowser.FileName);
        }
        return folderPath;
    }

    [DllImport("shell32.dll", SetLastError = true)]
    public static extern int SHOpenFolderAndSelectItems(IntPtr pidlFolder, uint cidl, [In, MarshalAs(UnmanagedType.LPArray)] IntPtr[] apidl, uint dwFlags);

    [DllImport("shell32.dll", SetLastError = true)]
    public static extern void SHParseDisplayName([MarshalAs(UnmanagedType.LPWStr)] string name, IntPtr bindingContext, [Out] out IntPtr pidl, uint sfgaoIn, [Out] out uint psfgaoOut);

    public static void OpenFolderAndSelectItem(string folderPath, string file)
    {
        IntPtr nativeFolder;
        uint psfgaoOut;
        SHParseDisplayName(folderPath, IntPtr.Zero, out nativeFolder, 0, out psfgaoOut);

        if (nativeFolder == IntPtr.Zero)
        {
            // Log error, can't find folder
            return;
        }

        IntPtr nativeFile;
        SHParseDisplayName(Path.Combine(folderPath, file), IntPtr.Zero, out nativeFile, 0, out psfgaoOut);

        IntPtr[] fileArray;
        if (nativeFile == IntPtr.Zero)
        {
            // Open the folder without the file selected if we can't find the file
            fileArray = new IntPtr[0];
        }
        else
        {
            fileArray = new IntPtr[] { nativeFile };
        }

        SHOpenFolderAndSelectItems(nativeFolder, (uint)fileArray.Length, fileArray, 0);

        Marshal.FreeCoTaskMem(nativeFolder);
        if (nativeFile != IntPtr.Zero)
        {
            Marshal.FreeCoTaskMem(nativeFile);
        }
    }

    public static string ReplaceFileNameInvalidChars(string filename)
    {
        string regexSearch = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
        Regex r = new Regex(string.Format("[{0}]", Regex.Escape(regexSearch)));
        filename = r.Replace(filename, "_");
        return filename;
    }
    public static bool HexToUint64(string Hex, out UInt64 x)
    {
        x = 0;
        if (!UInt64.TryParse(Hex, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out x))
            return false;
        return true;
    }

    public static bool HexToUint(string Hex, out uint x)
    {
        x = 0;
        if (!UInt32.TryParse(Hex, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out x))
            return false;
        return true;
    }
    public static bool HexToInt(string Hex, out int x)
    {
        x = 0;
        if (!int.TryParse(Hex, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out x))
            return false;
        return true;
    }

    public static bool HexToUshort(string Hex, out ushort x)
    {
        x = 0;
        if (!UInt16.TryParse(Hex, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out x))
            return false;
        return true;
    }
    public static bool HexToByte(string Hex, out byte x)
    {
        x = 0;
        if (!byte.TryParse(Hex, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out x))
            return false;
        return true;
    }

    public static string ReadTextBlock(byte[] buf, int Address, int Bytes, bool numsLettersOnly = true)
    {
        string result = System.Text.Encoding.ASCII.GetString(buf, (int)Address, Bytes);
        if (numsLettersOnly)
            result = Regex.Replace(result, "[^a-zA-Z0-9]", "?");
        else
            result = Regex.Replace(result, @"[^\u0020-\u007E]", "?");
        return result;
    }

    public static UInt64 ReadUint64(byte[] buf, uint offset, bool MSB)
    {
        byte[] tmp = new byte[8];
        Array.Copy(buf, offset, tmp, 0, 8);
        if (MSB)
            Array.Reverse(tmp);
        return BitConverter.ToUInt64(tmp, 0);
    }

    public static Int64 ReadInt64(byte[] buf, uint offset, bool MSB)
    {
        byte[] tmp = new byte[8];
        Array.Copy(buf, offset, tmp, 0, 8);
        if (MSB)
            Array.Reverse(tmp);
        return BitConverter.ToInt64(tmp, 0);
    }
    public static Double ReadFloat64(byte[] buf, uint offset, bool MSB)
    {
        byte[] tmp = new byte[8];
        Array.Copy(buf, offset, tmp, 0, 8);
        if (MSB)
            Array.Reverse(tmp);
        return BitConverter.ToDouble(tmp, 0);
    }
    public static float ReadFloat32(byte[] buf, uint offset, bool MSB)
    {
        byte[] tmp = new byte[4];
        Array.Copy(buf, offset, tmp, 0, 4);
        if (MSB)
            Array.Reverse(tmp);
        return BitConverter.ToSingle(tmp, 0);
    }

    public static uint ReadUint32(byte[] buf, uint offset, bool MSB)
    {
        //Shift first byte 24 bits left, second 16bits left...
        //return (uint)((buf[offset] << 24) | (buf[offset + 1] << 16) | (buf[offset + 2] << 8) | buf[offset + 3]);
        byte[] tmp = new byte[4];
        Array.Copy(buf, offset, tmp, 0, 4);
        if (MSB)
            Array.Reverse(tmp);
        return BitConverter.ToUInt32(tmp, 0);
    }

    public static UInt16 ReadUint16(byte[] buf, uint offset, bool MSB)
    {
        if (MSB)
            return (UInt16)((buf[offset] << 8) | buf[offset + 1]);
        else
            return (UInt16)((buf[offset + 1] << 8) | buf[offset]);
    }

    public static UInt64 ReadValue(byte[] buf, int offset, int bytecount)
    {
        UInt64 value = buf[offset];
        for (int i=1;i<bytecount && (offset + i) < buf.Length;i++)
        {
            value = value << 8 | buf[offset + i];
        }
        return value;
    }
    public static int ReadInt32(byte[] buf, uint offset, bool MSB)
    {
        //Shift first byte 24 bits left, second 16bits left...
        //return (int)((buf[offset] << 24) | (buf[offset + 1] << 16) | (buf[offset + 2] << 8) | buf[offset + 3]);
        byte[] tmp = new byte[4];
        Array.Copy(buf, offset, tmp, 0, 4);
        if (MSB)
            Array.Reverse(tmp);
        return BitConverter.ToInt32(tmp, 0);
    }

    public static Int16 ReadInt16(byte[] buf, uint offset, bool MSB)
    {
        if (MSB)
            return (Int16)((buf[offset] << 8) | buf[offset + 1]);
        else
            return (Int16)((buf[offset + 1] << 8) | buf[offset]);
    }
    public static void SaveFloat32(byte[] buf, uint offset, Single data, bool MSB)
    {
        byte[] tmp = new byte[4];
        tmp = BitConverter.GetBytes(data);
        if (MSB)
            Array.Reverse(tmp);
        Array.Copy(tmp, 0, buf, offset, 4);
    }
    public static void SaveFloat64(byte[] buf, uint offset, double data, bool MSB)
    {
        byte[] tmp = new byte[8];
        tmp = BitConverter.GetBytes(data);
        if (MSB)
            Array.Reverse(tmp);
        Array.Copy(tmp, 0, buf, offset, 8);
    }

    public static void SaveUint64(byte[] buf, uint offset, UInt64 data, bool MSB)
    {
        byte[] tmp = new byte[8];
        tmp = BitConverter.GetBytes(data);
        if (MSB)
            Array.Reverse(tmp);
        Array.Copy(tmp, 0, buf, offset, 8);
    }

    public static void SaveInt64(byte[] buf, uint offset, Int64 data, bool MSB)
    {
        byte[] tmp = new byte[8];
        tmp = BitConverter.GetBytes(data);
        if (MSB)
            Array.Reverse(tmp);
        Array.Copy(tmp, 0, buf, offset, 8);
    }
    public static void SaveUint32(byte[] buf, uint offset, UInt32 data, bool MSB)
    {
        byte[] tmp = new byte[4];
        tmp = BitConverter.GetBytes(data);
        if (MSB)
            Array.Reverse(tmp);
        Array.Copy(tmp, 0, buf, offset, 4);
    }
    public static void SaveInt32(byte[] buf, uint offset, Int32 data, bool MSB)
    {
        byte[] tmp = new byte[4];
        tmp = BitConverter.GetBytes(data);
        if (MSB)
            Array.Reverse(tmp);
        Array.Copy(tmp, 0, buf, offset, 4);
    }

    public static void Save3Bytes(byte[] buf, uint offset, UInt32 data, bool MSB)
    {
        if (MSB)
        {
            buf[offset] = (byte)(data & 0xff);
            buf[offset + 1] = (byte)((data >> 8) & 0xff);
            buf[offset + 2] = (byte)((data >> 16) & 0xff);
        }
        else
        {
            buf[offset + 2] = (byte)(data & 0xff);
            buf[offset + 1] = (byte)((data >> 8) & 0xff);
            buf[offset] = (byte)((data >> 16) & 0xff);
        }
    }

    public static void SaveUshort(byte[] buf, uint offset, ushort data, bool MSB)
    {
        byte[] tmp = new byte[2];
        tmp = BitConverter.GetBytes(data);
        if (MSB)
            Array.Reverse(tmp);
        Array.Copy(tmp, 0, buf, offset, 2);
    }
    public static void SaveShort(byte[] buf, uint offset, short data, bool MSB)
    {
        byte[] tmp = new byte[2];
        tmp = BitConverter.GetBytes(data);
        if (MSB)
            Array.Reverse(tmp);
        Array.Copy(tmp, 0, buf, offset, 2);
    }

    /*    public static ushort SwapBytes(ushort x)
        {
            return (ushort)((ushort)((x & 0xff) << 8) | ((x >> 8) & 0xff));
        }

        public static uint SwapBytes(uint x)
        {
            return ((x & 0x000000ff) << 24) +
                    ((x & 0x0000ff00) << 8) +
                    ((x & 0x00ff0000) >> 8) +
                    ((x & 0xff000000) >> 24);
        }
    */
    public static UInt64 SwapBytes(UInt64 data, int bytes)
    {
        byte[] tmp = new byte[8];
        tmp = BitConverter.GetBytes(data);
        byte[] tmp2 = new byte[bytes];
        Array.Copy(tmp, 0, tmp2, 0, bytes);
        Array.Reverse(tmp2);
        tmp = BitConverter.GetBytes((UInt64)0);
        Array.Copy(tmp2, tmp, bytes);
        return BitConverter.ToUInt64(tmp, 0);
    }

    public static void UseComboBoxForEnums(DataGridView g)
    {
        try
        {
            g.Columns.Cast<DataGridViewColumn>()
                .Where(x => x.ValueType.IsEnum && x.GetType() != typeof(DataGridViewComboBoxColumn))
                .ToList().ForEach(x =>
                {
                    var index = x.Index;
                    g.Columns.RemoveAt(index);
                    var c = new DataGridViewComboBoxColumn();
                    c.ValueType = x.ValueType;
                    c.ValueMember = "Value";
                    c.DisplayMember = "Name";
                    c.DataPropertyName = x.DataPropertyName;
                    c.HeaderText = x.HeaderText;
                    c.Name = x.Name;
                    if (x.ValueType.IsEnum)
                    {
                        c.DataSource = Enum.GetValues(x.ValueType).Cast<object>().Select(v => new
                        {
                            Value = (int)v,
                            Name = Enum.GetName(x.ValueType, v) /* or any other logic to get text */
                        }).ToList();
                    }

                    g.Columns.Insert(index, c);
                });
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
        }
    }

    public static string GetShortcutTarget(string shortcutFilename)
    {
        try
        {
            string pathOnly = System.IO.Path.GetDirectoryName(shortcutFilename);
            string filenameOnly = System.IO.Path.GetFileName(shortcutFilename);

            Shell32.Shell shell = new Shell32.Shell();
            Shell32.Folder folder = shell.NameSpace(pathOnly);
            Shell32.FolderItem folderItem = folder.ParseName(filenameOnly);
            if (folderItem != null)
            {
                Shell32.ShellLinkObject link = (Shell32.ShellLinkObject)folderItem.GetLink;
                return link.Path;
            }
            return ""; // not found
        }
        catch
        {
            return "";
        }
    }


    public static void CreateShortcut(string DestinationFolder, string scName, string args)
    {
        object shDesktop = (object)"Desktop";

        IWshRuntimeLibrary.WshShell shell = new IWshRuntimeLibrary.WshShell();
        string shortcutAddress = (string)shell.SpecialFolders.Item(ref shDesktop);
        if (DestinationFolder.Length > 0)
            shortcutAddress = DestinationFolder;
        shortcutAddress = Path.Combine(shortcutAddress, scName + ".lnk");
        IWshRuntimeLibrary.IWshShortcut shortcut = (IWshRuntimeLibrary.IWshShortcut)shell.CreateShortcut(shortcutAddress);
        shortcut.Description = "UniversalPatcher";
        shortcut.Arguments = args;
        shortcut.TargetPath = Application.ExecutablePath;
        shortcut.Save();
    }

    private static string GetNextBase26(string a)
    {
        return Base26Sequence().SkipWhile(x => x != a).Skip(1).First();
    }

    private static IEnumerable<string> Base26Sequence()
    {
        long i = 0L;
        while (true)
            yield return Base26Encode(i++);
    }

    private static char[] base26Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
    public static string Base26Encode(Int64 value)
    {
        string returnValue = null;
        do
        {
            returnValue = base26Chars[value % 26] + returnValue;
            value /= 26;
        } while (value-- != 0);
        return returnValue;
    }

    public static List<string> ParseCswRow(string eRow)
    {
        List<string> retVal = new List<string>();
        StringBuilder rPart = new StringBuilder();
        //string rPart = "";
        int parCount = 0;
        for (int i = 0; i < eRow.Length; i++)
        {
            if (eRow[i] == '"')
            {
                parCount++;
            }
            else if (eRow[i] == ',' && parCount % 2 == 0)
            {
                retVal.Add(rPart.ToString());
                rPart = new StringBuilder();
            }
            else
            {
                rPart.Append(eRow[i]);
            }
        }

        return retVal;
    }

    public class Utf8StringWriter : StringWriter
    {
        // Use UTF8 encoding but write no BOM to the wire
        public override Encoding Encoding
        {
            get { return new UTF8Encoding(false); } // in real code I'll cache this encoding.
        }
    }
    public static string SerializeObjectToXML<T>(T toSerialize)
    {
        XmlSerializer xmlSerializer = new XmlSerializer(toSerialize.GetType());

        using (Utf8StringWriter textWriter = new Utf8StringWriter())
        {
            xmlSerializer.Serialize(textWriter, toSerialize);
            return textWriter.ToString();
        }
    }

    public static T XmlDeserializeFromString<T>(this string objectData)
    {
        return (T)XmlDeserializeFromString(objectData, typeof(T));
    }

    public static object XmlDeserializeFromString(this string objectData, Type type)
    {
        var serializer = new XmlSerializer(type);
        object result;

        using (TextReader reader = new StringReader(objectData))
        {
            result = serializer.Deserialize(reader);
        }

        return result;
    }

    public static byte[] ObjectToByteArray(object obj)
    {
        if (obj == null)
            return null;
        BinaryFormatter bf = new BinaryFormatter();
        using (MemoryStream ms = new MemoryStream())
        {
            bf.Serialize(ms, obj);
            return ms.ToArray();
        }
    }

    public static Object ByteArrayToObject(byte[] arrBytes)
    {
        try
        {
            MemoryStream memStream = new MemoryStream();
            BinaryFormatter binForm = new BinaryFormatter();
            memStream.Write(arrBytes, 0, arrBytes.Length);
            memStream.Seek(0, SeekOrigin.Begin);
            Object obj = (Object)binForm.Deserialize(memStream);

            return obj;
        }
        catch (Exception ex)
        {
            var st = new StackTrace(ex, true);
            // Get the top stack frame
            var frame = st.GetFrame(st.FrameCount - 1);
            // Get the line number from the stack frame
            var line = frame.GetFileLineNumber();
            //LoggerBold("Error, Helpers line " + line + ": " + ex.Message);
        }
        return null;
    }

    public static void SaveCsvDatagridview(DataGridView dgv)
    {
        try
        {
            string FileName = SelectSaveFile(CsvFilter);
            if (FileName.Length == 0)
                return;
            Logger("Writing to file: " + Path.GetFileName(FileName), false);
            using (StreamWriter writetext = new StreamWriter(FileName))
            {
                string row = "";
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    if (i > 0)
                        row += ";";
                    row += dgv.Columns[i].HeaderText;
                }
                writetext.WriteLine(row);
                for (int r = 0; r < (dgv.Rows.Count - 1); r++)
                {
                    row = "";
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        if (i > 0)
                            row += ";";
                        if (dgv.Rows[r].Cells[i].Value != null)
                            row += dgv.Rows[r].Cells[i].Value.ToString();
                    }
                    row = row.Replace(Environment.NewLine, ":");
                    row = row.Replace(",", " ");
                    writetext.WriteLine(row);
                }
            }
            Logger(" [OK]");
        }
        catch (Exception ex)
        {
            LoggerBold(ex.Message);
        }
    }

    public static void LoadCsvDatagridview(DataGridView dgv)
    {
        try
        {
            string FileName = SelectFile("Select CSV file", CsvFilter);
            if (FileName.Length == 0)
                return;
            List<int> colPositions = new List<int>();
            StreamReader sr = new StreamReader(FileName);
            string line = sr.ReadLine();
            string[] lineparts = line.Split(';');
            foreach(string part in lineparts)
            {
                for (int c=0;c<dgv.Columns.Count;c++)
                {
                    if (part == dgv.Columns[c].Name)
                    {
                        colPositions.Add(c);
                        break;
                    }
                }
            }

            while ((line = sr.ReadLine()) != null)
            {
                int row = dgv.Rows.Add();
                lineparts = line.Split(';');
                for (int c = 0; c < lineparts.Length; c++)
                {
                    if (colPositions.Contains(c))
                    {
                        int dgvCol = colPositions[c];
                        dgv.Rows[row].Cells[dgvCol].Value = lineparts[c];
                    }
                }
            }

            sr.Close();
        }
        catch (Exception ex)
        {
            LoggerBold(ex.Message);
        }
    }

    public class EnumWithName<T>
    {
        public string Name { get; set; }
        public T Value { get; set; }
        //public int Value { get; set; }

        public static EnumWithName<T>[] ParseEnum()
        {
            List<EnumWithName<T>> list = new List<EnumWithName<T>>();

            foreach (object o in Enum.GetValues(typeof(T)))
            {
                list.Add(new EnumWithName<T>
                {
                    Name = Enum.GetName(typeof(T), o).Replace('_', ' '),
                    Value = (T)o
                });
            }

            return list.ToArray();
        }
    }

    public static int GetRichBoxDisplayableLines(RichTextBox rtb)
    {
        Size s = TextRenderer.MeasureText("A", rtb.Font, rtb.Size, TextFormatFlags.WordBreak);
        int letterHeight = s.Height;
        int displayableLines = rtb.Height / letterHeight - 3;
        return displayableLines;
    }

    public static TableLayoutPanel CreateValueEditor(string header, int count)
    {
        string[] values = header.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        if (count > 0 && values.Length != count)
        {
            Array.Resize(ref values, count);
        }
        TableLayoutPanel table = new TableLayoutPanel
        {
            ColumnCount = values.Length,
            RowCount = 1,
            Dock = DockStyle.Top,
            AutoSize = false,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };

        for (int i = 0; i < values.Length; i++)
        {
            table.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100f / values.Length));

            var textBox = new TextBox
            {
                Text = values[i],
                Dock = DockStyle.Fill,
                Tag = i,
                Margin = new Padding(2),
                TextAlign = HorizontalAlignment.Center
            };
            if (count < 0) textBox.ReadOnly = true; //For original text
            table.Controls.Add(textBox, i, 0);
        }

        return table;
    }
}
