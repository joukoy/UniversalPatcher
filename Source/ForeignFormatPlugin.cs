using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using static Upatcher;
using static Helpers;

namespace UniversalPatcher
{
    /// <summary>A file format implemented in ForeignFormats.dll.</summary>
    public class ForeignFormatInfo
    {
        public string Id;
        public string Description;
        public string Patterns;     //"*.abc;*.xyz"
        public bool IsImage;        //false: definition file, no flash image
        public bool CanSave;

        public string[] Extensions
        {
            get { return Patterns.Split(';').Select(p => p.Trim().TrimStart('*').ToLowerInvariant()).Where(p => p.Length > 0).ToArray(); }
        }

        public bool HasExtension(string fileName)
        {
            return !string.IsNullOrEmpty(fileName) && Extensions.Contains(Path.GetExtension(fileName).ToLowerInvariant());
        }

        /// <summary>For file dialogs: "Description files (*.abc)|*.abc"</summary>
        public string Filter { get { return Description + " files (" + Patterns + ")|" + Patterns; } }
    }

    /// <summary>A file opened with ForeignFormats.dll. ImageCount > 1: several images (memory regions or
    /// modules), selected with PcmFile.TunImageIndex like the ECM/TCM images of a .tun file.</summary>
    public class ForeignImageFile
    {
        internal object Handle;
        public ForeignFormatInfo Format;
        public string FileName;
        public int ImageCount;
        public string Info;
        public string[] Warnings;

        public string ImageName(int index) { return (string)ForeignFormatPlugin.Invoke("GetImageName", Handle, index); }
        public uint ImageAddress(int index) { return (uint)ForeignFormatPlugin.Invoke("GetImageAddress", Handle, index); }
        public byte[] GetImage(int index) { return (byte[])ForeignFormatPlugin.Invoke("GetImage", Handle, index); }

        /// <summary>Write fileName in this format with image <paramref name="index"/> replaced by image.</summary>
        public void Save(string fileName, int index, byte[] image)
        {
            ForeignFormatPlugin.Invoke("SaveImage", Handle, fileName, index, image);
            FileName = fileName;
        }
    }

    /// <summary>
    /// Optional ForeignFormats.dll (separate project, ..\ForeignFormats): readers/writers for other
    /// tuners' files. Loaded with reflection from the program folder when it exists, so UniversalPatcher
    /// builds and runs without it: the formats are then simply not supported.
    /// </summary>
    public static class ForeignFormatPlugin
    {
        public const string DllName = "ForeignFormats.dll";
        const int SupportedApiVersion = 1;

        static bool initialized;
        static Type registry;
        static readonly List<ForeignFormatInfo> formats = new List<ForeignFormatInfo>();

        /// <summary>Why the plugin is not available (null when it is).</summary>
        public static string LoadError { get; private set; }

        public static bool Available { get { Init(); return registry != null; } }

        public static IList<ForeignFormatInfo> Formats { get { Init(); return formats.AsReadOnly(); } }

        public static IEnumerable<ForeignFormatInfo> ImageFormats { get { return Formats.Where(f => f.IsImage); } }

        static void Init()
        {
            if (initialized)
                return;
            initialized = true;
            try
            {
                string dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string path = Path.Combine(dir, DllName);
                if (!File.Exists(path))
                {
                    LoadError = DllName + " not found";
                    return;
                }
                //UnsafeLoadFrom: a dll that came in a downloaded zip carries the Internet zone mark, and
                //LoadFrom refuses it (0x80131515 "Operation is not supported") until it is unblocked
                Assembly asm = Assembly.UnsafeLoadFrom(path);
                Type t = asm.GetType("ForeignFormats.FormatRegistry", false);
                if (t == null)
                    throw new Exception("ForeignFormats.FormatRegistry not found");
                FieldInfo api = t.GetField("ApiVersion");
                int apiVersion = api == null ? 0 : Convert.ToInt32(api.GetValue(null));
                if (apiVersion != SupportedApiVersion)
                    throw new Exception("API version " + apiVersion + ", expected " + SupportedApiVersion);
                string[][] rows = (string[][])t.GetMethod("GetFormats").Invoke(null, null);
                foreach (string[] r in rows)
                {
                    formats.Add(new ForeignFormatInfo
                    {
                        Id = r[0],
                        Description = r[1],
                        Patterns = r[2],
                        IsImage = r[3] == "Image",
                        CanSave = r[4] == "1",
                    });
                }
                registry = t;
                Debug.WriteLine(DllName + " loaded: " + string.Join(", ", formats.Select(f => f.Id).ToArray()));
            }
            catch (Exception ex)
            {
                Exception e = ex is TargetInvocationException && ex.InnerException != null ? ex.InnerException : ex;
                LoadError = DllName + ": " + e.Message;
                Debug.WriteLine(LoadError);
                registry = null;
                formats.Clear();
            }
        }

        internal static object Invoke(string method, params object[] args)
        {
            if (!Available)
                throw new NotSupportedException("File format not supported (" + LoadError + ")");
            try
            {
                return registry.GetMethod(method).Invoke(null, args);
            }
            catch (TargetInvocationException ex) when (ex.InnerException != null)
            {
                throw new Exception(ex.InnerException.Message, ex.InnerException);
            }
        }

        /// <summary>Format of this file when the plugin handles it (extension and content checked), else null.</summary>
        public static ForeignFormatInfo Detect(string fileName)
        {
            if (!Available || string.IsNullOrEmpty(fileName))
                return null;
            //Cheap extension check first: called for every opened file
            if (!formats.Any(f => f.HasExtension(fileName)))
                return null;
            string id = Invoke("Detect", fileName) as string;
            return id == null ? null : formats.FirstOrDefault(f => f.Id == id);
        }

        /// <summary>Image format to use when saving to this file name (by extension), else null.</summary>
        public static ForeignFormatInfo ImageFormatForFile(string fileName)
        {
            return ImageFormats.FirstOrDefault(f => f.HasExtension(fileName));
        }

        /// <summary>Open an image file. Throws with a readable message on error, and for definition files.</summary>
        public static ForeignImageFile Open(string fileName)
        {
            ForeignFormatInfo fmt = Detect(fileName);
            object h = Invoke("Open", fileName);
            ForeignImageFile f = new ForeignImageFile
            {
                Handle = h,
                FileName = fileName,
                Format = fmt ?? formats.First(x => x.Id == (string)Invoke("GetFormatId", h)),
                ImageCount = (int)Invoke("GetImageCount", h),
                Info = (string)Invoke("GetInfo", h),
                Warnings = (string[])Invoke("GetWarnings", h),
            };
            return f;
        }

        // ---- Definitions ----------------------------------------------------------------

        /// <summary>True when the plugin can offer definitions (tables) for images.</summary>
        public static bool DefinitionsAvailable
        {
            get { return Available && registry.GetMethod("FindImageDefinitions") != null; }
        }

        /// <summary>Definitions the plugin offers for pcm's image (file paths, best first); empty when none.
        /// Problems finding them are returned in info.</summary>
        public static string[] FindDefinitions(PcmFile pcm, out string info)
        {
            info = "";
            if (!DefinitionsAvailable)
                return new string[0];
            object handle = pcm.Foreign == null ? null : pcm.Foreign.Handle;
            object[] args = { handle, pcm.TunImageIndex, pcm.OS ?? "", pcm.buf, null };
            try
            {
                string[] defs = (string[])registry.GetMethod("FindImageDefinitions").Invoke(null, args);
                info = (string)args[4] ?? "";
                return defs ?? new string[0];
            }
            catch (TargetInvocationException ex) when (ex.InnerException != null)
            {
                throw new Exception(ex.InnerException.Message, ex.InnerException);
            }
        }

        /// <summary>Tables of a definition from FindDefinitions for pcm's image (addresses relative to pcm.buf).</summary>
        public static List<TableData> LoadDefinition(string definition, PcmFile pcm, out string info)
        {
            if (!DefinitionsAvailable)
                throw new NotSupportedException("Definitions not supported (" + (LoadError ?? DllName + " too old") + ")");
            object handle = pcm.Foreign == null ? null : pcm.Foreign.Handle;
            uint imageBase = pcm.Foreign == null ? 0 : pcm.Foreign.ImageAddress(pcm.TunImageIndex);
            object[] args = { definition, handle, pcm.TunImageIndex, pcm.OS ?? "", pcm.buf, imageBase, null, null, null };
            string[][] rows;
            try
            {
                rows = (string[][])registry.GetMethod("LoadImageDefinition").Invoke(null, args);
            }
            catch (TargetInvocationException ex) when (ex.InnerException != null)
            {
                throw new Exception(ex.InnerException.Message, ex.InnerException);
            }
            string xdf = (string)args[6];
            string origin = (string)args[7] ?? "plugin";
            info = (string)args[8] ?? "";
            List<TableData> tds = new List<TableData>();
            if (xdf != null)
            {
                new XDF().ImportXdfText(pcm, tds, xdf, definition);
                return tds;
            }
            if (rows == null || rows.Length == 0)
                return tds;
            Dictionary<string, int> f = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < rows[0].Length; i++)
                f[rows[0][i]] = i;
            for (int r = 1; r < rows.Length; r++)
            {
                string[] row = rows[r];
                Func<string, string> v = name => f.ContainsKey(name) && f[name] < row.Length ? row[f[name]] ?? "" : "";
                Func<string, double> dbl = name =>
                {
                    double d;
                    return double.TryParse(v(name), NumberStyles.Float, CultureInfo.InvariantCulture, out d) ? d : 0;
                };
                Func<string, int> num = name =>
                {
                    int n;
                    return int.TryParse(v(name), NumberStyles.Integer, CultureInfo.InvariantCulture, out n) ? n : 0;
                };
                TableData td = new TableData();
                td.OS = pcm.OS ?? "";
                td.TableName = v("TableName");
                td.ExtraTableName = v("ExtraTableName");
                td.Category = v("Category");
                td.TableDescription = v("TableDescription");
                td.Address = v("Address");
                td.Rows = (ushort)num("Rows");
                td.Columns = (ushort)num("Columns");
                td.DataType = ConvertToDataType(num("ElementSize"), v("Signed") == "1", v("Float") == "1");
                td.RowMajor = v("RowMajor") == "1";
                td.MinorStride = (short)num("MinorStride");
                td.Math = v("Math").Length > 0 ? v("Math") : "X";
                td.Min = dbl("Min");
                td.Max = dbl("Max");
                td.Decimals = (ushort)num("Decimals");
                td.Units = v("Units");
                OutDataType ot;
                td.OutputType = Enum.TryParse(v("OutputType"), out ot) ? ot : OutDataType.Float;
                td.BitMask = v("BitMask");
                td.Values = v("Values");
                td.ColumnHeaders = v("ColumnHeaders");
                td.RowHeaders = v("RowHeaders");
                Byte_Order bo;
                td.ByteOrder = Enum.TryParse(v("ByteOrder"), out bo) ? bo : Byte_Order.PlatformOrder;
                td.Origin = origin;
                td.originfile = definition;
                tds.Add(td);
            }
            return tds;
        }

        /// <summary>";*.abc" etc. for the combined BIN filter, "" without the plugin.</summary>
        public static string ImageFilterPatterns()
        {
            return string.Concat(ImageFormats.Select(f => ";" + f.Patterns).ToArray());
        }

        /// <summary>"/ABC" etc. for the combined BIN filter title, "" without the plugin.</summary>
        public static string ImageFilterNames()
        {
            return string.Concat(ImageFormats.SelectMany(f => f.Extensions).Select(e => "/" + e.TrimStart('.').ToUpperInvariant()).ToArray());
        }
    }
}
