using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;
using Ionic.Zip;
using static Helpers;

namespace UniversalPatcher
{
    /// <summary>
    /// PcmHammer package (.phz) support: open, read the main image of one controller, and save it back.
    /// Written to PcmHammer's Docs/pcmhammer-file-format.md, format "pcmhammer/package" version 1 only.
    /// A .phz is a ZIP of manifest.json plus one folder per controller ("<id>/<file>"); every stored image
    /// carries its size and SHA-256 in the manifest.
    /// Saving changes only the edited image entry and that image's size/sha256 (and osid) in the manifest;
    /// every other entry and manifest field is kept as it was.
    /// </summary>
    public class PhzFile
    {
        public const string Extension = ".phz";
        private const string ManifestName = "manifest.json";
        private const string FormatName = "pcmhammer/package";
        private const int SupportedVersion = 1;

        public class Controller
        {
            public int Id;
            public string Type;
            public string ModuleType;
            public string Osid;
            public long Size;
            public string File;

            public override string ToString()
            {
                return "Controller " + Id + (string.IsNullOrEmpty(ModuleType) ? "" : " " + ModuleType);
            }
        }

        /// <summary>Called when a package has more than one controller with a main image. Returns the chosen
        /// controller id, or -1 to cancel. Set by the UI at startup; without it the first controller is used.</summary>
        public static Func<PhzFile, int> SelectControllerHandler;

        public string FileName { get; private set; }

        /// <summary>Controllers that carry a stored "main" image (the ones that can be opened).</summary>
        public List<Controller> MainControllers { get; private set; }

        /// <summary>Number of images in the manifest across all controllers (stored or reference).</summary>
        public int ImageCount { get; private set; }

        public static bool IsPhz(string fileName)
        {
            return !string.IsNullOrEmpty(fileName) &&
                string.Equals(Path.GetExtension(fileName), Extension, StringComparison.OrdinalIgnoreCase);
        }

        public static PhzFile Load(string fileName)
        {
            PhzFile phz = new PhzFile();
            phz.FileName = fileName;
            phz.MainControllers = new List<Controller>();
            using (ZipFile zip = ZipFile.Read(fileName))
            {
                Dictionary<string, object> manifest = ReadManifest(zip, fileName);
                foreach (Dictionary<string, object> ctrl in ListOf(manifest, "controllers"))
                {
                    phz.ImageCount += ListOf(ctrl, "images").Count();
                    Dictionary<string, object> main = MainImage(ctrl);
                    if (main == null)
                        continue;
                    string file = Str(main, "file");
                    int id = Convert.ToInt32(ctrl["id"], CultureInfo.InvariantCulture);
                    if (string.IsNullOrEmpty(file) || zip[EntryName(id, file)] == null)
                        continue;   // a reference image (no stored bytes) can't be edited
                    phz.MainControllers.Add(new Controller
                    {
                        Id = id,
                        Type = Str(ctrl, "type"),
                        ModuleType = Str(ctrl, "moduleType"),
                        Osid = Str(main, "osid"),
                        Size = main.ContainsKey("size") ? Convert.ToInt64(main["size"], CultureInfo.InvariantCulture) : 0,
                        File = file
                    });
                }
            }
            if (phz.MainControllers.Count == 0)
                throw new Exception(Path.GetFileName(fileName) + ": the package has no controller with a main image.");
            return phz;
        }

        /// <summary>Pick the controller to open: the only one, or ask through <see cref="SelectControllerHandler"/>.</summary>
        public int ChooseController()
        {
            if (MainControllers.Count == 1)
                return MainControllers[0].Id;
            if (SelectControllerHandler != null)
                return SelectControllerHandler(this);
            Logger("PHZ has " + MainControllers.Count + " controllers, using controller " + MainControllers[0].Id);
            return MainControllers[0].Id;
        }

        /// <summary>The main image of a controller, checked against the manifest's size and SHA-256.</summary>
        public byte[] ReadMainImage(int controllerId)
        {
            using (ZipFile zip = ZipFile.Read(FileName))
            {
                Dictionary<string, object> manifest = ReadManifest(zip, FileName);
                Dictionary<string, object> main = MainImage(FindController(manifest, controllerId));
                string entryName = EntryName(controllerId, Str(main, "file"));
                ZipEntry entry = zip[entryName];
                if (entry == null)
                    throw new Exception(Path.GetFileName(FileName) + ": " + entryName + " is missing - the package is corrupt.");
                byte[] data = ReadEntry(entry);
                long size = main.ContainsKey("size") ? Convert.ToInt64(main["size"], CultureInfo.InvariantCulture) : -1;
                if (size >= 0 && size != data.LongLength)
                    throw new Exception(Path.GetFileName(FileName) + ": " + entryName + " is " + data.Length +
                        " bytes but the manifest says " + size + " - the file is incomplete or altered.");
                string sha = Str(main, "sha256");
                if (!string.IsNullOrEmpty(sha) && !string.Equals(sha, Sha256(data), StringComparison.OrdinalIgnoreCase))
                    throw new Exception(Path.GetFileName(FileName) + ": " + entryName +
                        " failed its SHA-256 check - the file is corrupt or altered.");
                return data;
            }
        }

        /// <summary>
        /// Write this package to <paramref name="destFile"/> (may be the same file) with the main image of
        /// <paramref name="controllerId"/> replaced. Everything else is copied unchanged.
        /// </summary>
        public void SaveMainImage(string destFile, int controllerId, byte[] image, string os)
        {
            string temp = destFile + ".tmp";
            using (ZipFile zip = ZipFile.Read(FileName))
            {
                Dictionary<string, object> manifest = ReadManifest(zip, FileName);
                Dictionary<string, object> main = MainImage(FindController(manifest, controllerId));
                main["size"] = image.LongLength;
                main["sha256"] = Sha256(image);
                if (main.ContainsKey("osid") && TryOsid(os, out long osid))
                    main["osid"] = osid;
                zip.UpdateEntry(EntryName(controllerId, Str(main, "file")), image);
                zip.UpdateEntry(ManifestName, Encoding.UTF8.GetBytes(JsonWriter.Write(manifest)));
                if (File.Exists(temp))
                    File.Delete(temp);
                zip.Save(temp);
            }
            ReplaceFile(temp, destFile);
        }

        /// <summary>Create a new one-controller package holding <paramref name="image"/> as "1/main.bin".</summary>
        public static void CreateNew(string destFile, byte[] image, string os)
        {
            Dictionary<string, object> img = new Dictionary<string, object>();
            img["target"] = "main";
            img["file"] = "main.bin";
            img["size"] = image.LongLength;
            img["sha256"] = Sha256(image);
            if (TryOsid(os, out long osid))
                img["osid"] = osid;
            Dictionary<string, object> ctrl = new Dictionary<string, object>();
            ctrl["id"] = 1;
            ctrl["images"] = new object[] { img };
            Dictionary<string, object> manifest = new Dictionary<string, object>();
            manifest["format"] = FormatName;
            manifest["formatVersion"] = SupportedVersion;
            manifest["generator"] = "UniversalPatcher";
            manifest["created"] = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
            manifest["controllers"] = new object[] { ctrl };

            string readme = "PcmHammer package (.phz)" + Environment.NewLine +
                "This is a ZIP. manifest.json describes the controllers and images." + Environment.NewLine +
                "Keep the whole file together - the images are checksummed and only valid as a set." + Environment.NewLine +
                "Controller 1: main.bin (" + image.Length.ToString("N0", CultureInfo.InvariantCulture) + " bytes)" + Environment.NewLine;
            string temp = destFile + ".tmp";
            using (ZipFile zip = new ZipFile())
            {
                zip.AddEntry(ManifestName, Encoding.UTF8.GetBytes(JsonWriter.Write(manifest)));
                zip.AddEntry("readme.txt", Encoding.UTF8.GetBytes(readme));
                zip.AddEntry(EntryName(1, "main.bin"), image);
                if (File.Exists(temp))
                    File.Delete(temp);
                zip.Save(temp);
            }
            ReplaceFile(temp, destFile);
        }

        public static string Sha256(byte[] data)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(data);
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static Dictionary<string, object> ReadManifest(ZipFile zip, string fileName)
        {
            ZipEntry entry = zip[ManifestName];
            if (entry == null)
                throw new Exception(Path.GetFileName(fileName) + " is not a PcmHammer package - it has no manifest.json.");
            string json = Encoding.UTF8.GetString(ReadEntry(entry)).TrimStart('﻿');
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = int.MaxValue;
            Dictionary<string, object> manifest = serializer.DeserializeObject(json) as Dictionary<string, object>;
            if (manifest == null)
                throw new Exception(Path.GetFileName(fileName) + ": the package manifest is empty or unreadable.");
            string format = Str(manifest, "format");
            int version = manifest.ContainsKey("formatVersion") ? Convert.ToInt32(manifest["formatVersion"], CultureInfo.InvariantCulture) : -1;
            if (format != FormatName || version != SupportedVersion)
                throw new Exception(Path.GetFileName(fileName) + ": unsupported package format \"" + format + "\" version " + version +
                    ". This version of UniversalPatcher supports " + FormatName + " version " + SupportedVersion + ".");
            return manifest;
        }

        private static byte[] ReadEntry(ZipEntry entry)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                entry.Extract(ms);
                return ms.ToArray();
            }
        }

        private static IEnumerable<Dictionary<string, object>> ListOf(Dictionary<string, object> obj, string key)
        {
            if (obj == null || !obj.ContainsKey(key) || !(obj[key] is IEnumerable))
                yield break;
            foreach (object o in (IEnumerable)obj[key])
            {
                if (o is Dictionary<string, object>)
                    yield return (Dictionary<string, object>)o;
            }
        }

        private static Dictionary<string, object> FindController(Dictionary<string, object> manifest, int id)
        {
            foreach (Dictionary<string, object> ctrl in ListOf(manifest, "controllers"))
            {
                if (ctrl.ContainsKey("id") && Convert.ToInt32(ctrl["id"], CultureInfo.InvariantCulture) == id)
                    return ctrl;
            }
            throw new Exception("Controller " + id + " is not in the package.");
        }

        private static Dictionary<string, object> MainImage(Dictionary<string, object> controller)
        {
            return ListOf(controller, "images").FirstOrDefault(
                i => string.Equals(Str(i, "target"), "main", StringComparison.OrdinalIgnoreCase));
        }

        private static string Str(Dictionary<string, object> obj, string key)
        {
            if (obj == null || !obj.ContainsKey(key) || obj[key] == null)
                return null;
            return Convert.ToString(obj[key], CultureInfo.InvariantCulture);
        }

        private static string EntryName(int controllerId, string file)
        {
            return controllerId.ToString(CultureInfo.InvariantCulture) + "/" + file;
        }

        private static bool TryOsid(string os, out long osid)
        {
            return long.TryParse(os, NumberStyles.Integer, CultureInfo.InvariantCulture, out osid) && osid > 0;
        }

        private static void ReplaceFile(string temp, string destFile)
        {
            if (File.Exists(destFile))
                File.Delete(destFile);
            File.Move(temp, destFile);
        }

        /// <summary>Indented JSON writer for the manifest model (dictionaries, arrays, strings, numbers, bools).</summary>
        private static class JsonWriter
        {
            public static string Write(object value)
            {
                StringBuilder sb = new StringBuilder();
                WriteValue(sb, value, 0);
                return sb.ToString();
            }

            private static void WriteValue(StringBuilder sb, object value, int indent)
            {
                if (value == null)
                    sb.Append("null");
                else if (value is string)
                    WriteString(sb, (string)value);
                else if (value is bool)
                    sb.Append((bool)value ? "true" : "false");
                else if (value is IDictionary<string, object>)
                {
                    IDictionary<string, object> d = (IDictionary<string, object>)value;
                    if (d.Count == 0) { sb.Append("{}"); return; }
                    sb.Append("{\n");
                    int n = 0;
                    foreach (KeyValuePair<string, object> kv in d)
                    {
                        sb.Append(' ', (indent + 1) * 2);
                        WriteString(sb, kv.Key);
                        sb.Append(": ");
                        WriteValue(sb, kv.Value, indent + 1);
                        sb.Append(++n < d.Count ? ",\n" : "\n");
                    }
                    sb.Append(' ', indent * 2).Append('}');
                }
                else if (value is IEnumerable)
                {
                    List<object> items = ((IEnumerable)value).Cast<object>().ToList();
                    if (items.Count == 0) { sb.Append("[]"); return; }
                    sb.Append("[\n");
                    for (int i = 0; i < items.Count; i++)
                    {
                        sb.Append(' ', (indent + 1) * 2);
                        WriteValue(sb, items[i], indent + 1);
                        sb.Append(i < items.Count - 1 ? ",\n" : "\n");
                    }
                    sb.Append(' ', indent * 2).Append(']');
                }
                else if (value is IFormattable)
                    sb.Append(((IFormattable)value).ToString(null, CultureInfo.InvariantCulture));
                else
                    WriteString(sb, value.ToString());
            }

            private static void WriteString(StringBuilder sb, string s)
            {
                sb.Append('"');
                foreach (char c in s)
                {
                    switch (c)
                    {
                        case '"': sb.Append("\\\""); break;
                        case '\\': sb.Append("\\\\"); break;
                        case '\n': sb.Append("\\n"); break;
                        case '\r': sb.Append("\\r"); break;
                        case '\t': sb.Append("\\t"); break;
                        default:
                            if (c < 0x20)
                                sb.Append("\\u").Append(((int)c).ToString("x4"));
                            else
                                sb.Append(c);
                            break;
                    }
                }
                sb.Append('"');
            }
        }
    }
}
