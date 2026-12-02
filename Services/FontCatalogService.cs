using FontExtractor.Models;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Windows.UI.Text;

namespace FontExtractor.Services;

public class FontCatalogService
{
    private static readonly string DefaultLiveTypeDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        @"Adobe\CoreSync\plugins\livetype");

    private static readonly string ConfigFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        @"FontExtractor\source_path.txt");

    private static readonly string PreviewCacheDir = Path.Combine(
        AppContext.BaseDirectory, "PreviewCache");

    private static readonly string[] SearchFolders = ["r", "e", "w", "c"];
    private static readonly Regex InvalidCharsRegex = new(@"[\\/:*?""<>|]", RegexOptions.Compiled);
    private static readonly Regex TkdIdRegex = new(@"TkD-(\d+)-", RegexOptions.Compiled);

    public string CurrentLiveTypeDir { get; private set; } = DefaultLiveTypeDir;

    private record XmlFontMeta(
        string Id,
        string FullName,
        string FamilyName,
        string VariationName,
        string InstallState,
        string Fvd,
        bool IsVariable);

    private record OpenTypeMetadata(
        string? FamilyName,
        ushort Weight,
        FontStyle Style,
        FontStretch Stretch,
        bool HasOs2);

    public void SetLiveTypeDir(string path, bool persist = true)
    {
        CurrentLiveTypeDir = path;
        if (persist)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ConfigFilePath)!);
                File.WriteAllText(ConfigFilePath, path, Encoding.UTF8);
            }
            catch { }
        }
    }

    public string? LoadSavedPath()
    {
        try
        {
            if (File.Exists(ConfigFilePath))
            {
                var saved = File.ReadAllText(ConfigFilePath, Encoding.UTF8).Trim();
                if (!string.IsNullOrEmpty(saved) && IsValidLiveTypeDir(saved))
                    return saved;
            }
        }
        catch { }

        return null;
    }

    public string? ResolveLiveTypePath(string pickedPath)
    {
        if (string.IsNullOrWhiteSpace(pickedPath) || !Directory.Exists(pickedPath))
            return null;

        string[] relativeCandidates =
        [
            "",
            "livetype",
            @"plugins\livetype",
            @"CoreSync\plugins\livetype",
            @"Adobe\CoreSync\plugins\livetype",
            @"Roaming\Adobe\CoreSync\plugins\livetype",
            @"AppData\Roaming\Adobe\CoreSync\plugins\livetype"
        ];

        foreach (var rel in relativeCandidates)
        {
            var candidate = string.IsNullOrEmpty(rel) ? pickedPath : Path.Combine(pickedPath, rel);
            if (IsValidLiveTypeDir(candidate))
                return candidate;
        }

        var parent = Directory.GetParent(pickedPath)?.FullName;
        if (!string.IsNullOrEmpty(parent) && IsValidLiveTypeDir(parent))
            return parent;

        return null;
    }

    public List<string> DetectAdobeInstallations()
    {
        var found = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void TryAdd(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            try
            {
                var full = Path.GetFullPath(path);
                if (seen.Contains(full)) return;
                if (IsValidLiveTypeDir(full))
                {
                    seen.Add(full);
                    found.Add(full);
                }
            }
            catch { }
        }

        TryAdd(DefaultLiveTypeDir);

        foreach (var drive in DriveInfo.GetDrives())
        {
            if (!drive.IsReady) continue;
            if (drive.DriveType is not (DriveType.Fixed or DriveType.Removable)) continue;

            var root = drive.RootDirectory.FullName;

            var usersDir = Path.Combine(root, "Users");
            if (Directory.Exists(usersDir))
            {
                try
                {
                    foreach (var userFolder in Directory.EnumerateDirectories(usersDir))
                    {
                        TryAdd(Path.Combine(userFolder, @"AppData\Roaming\Adobe\CoreSync\plugins\livetype"));
                    }
                }
                catch { }
            }

            TryAdd(Path.Combine(root, @"Adobe\CoreSync\plugins\livetype"));
            TryAdd(Path.Combine(root, @"ProgramData\Adobe\CoreSync\plugins\livetype"));
            TryAdd(Path.Combine(root, @"Program Files\Adobe\CoreSync\plugins\livetype"));
            TryAdd(Path.Combine(root, @"Program Files (x86)\Adobe\CoreSync\plugins\livetype"));
        }

        return found;
    }

    public bool IsValidLiveTypeDir(string path)
    {
        if (!Directory.Exists(path)) return false;

        var xml = Path.Combine(path, @"c\entitlements.xml");
        if (File.Exists(xml)) return true;

        foreach (var sub in SearchFolders)
        {
            var subPath = Path.Combine(path, sub);
            if (!Directory.Exists(subPath)) continue;

            try
            {
                if (Directory.EnumerateFiles(subPath, "*", SearchOption.TopDirectoryOnly).Any())
                    return true;
            }
            catch { }
        }

        return false;
    }

    public List<AdobeFontItem> LoadFonts(PreviewSettings sharedSettings)
    {
        Directory.CreateDirectory(PreviewCacheDir);
        var results = new List<AdobeFontItem>();

        if (!Directory.Exists(CurrentLiveTypeDir))
            return results;

        var xmlPath = Path.Combine(CurrentLiveTypeDir, @"c\entitlements.xml");
        var catalog = LoadXmlCatalog(xmlPath);
        var seenDestinations = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var sub in SearchFolders)
        {
            var dir = Path.Combine(CurrentLiveTypeDir, sub);
            if (!Directory.Exists(dir)) continue;

            IEnumerable<string> files;
            try
            {
                files = Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories);
            }
            catch
            {
                continue;
            }

            foreach (var filePath in files)
            {
                var ext = DetectFontExtension(filePath);
                if (ext is null) continue;

                var fileName = Path.GetFileName(filePath);
                var baseName = Path.GetFileNameWithoutExtension(filePath);
                var cleanBase = baseName.TrimStart('.');

                XmlFontMeta? meta = null;
                if (catalog.TryGetValue(fileName, out var m1)) meta = m1;
                else if (catalog.TryGetValue(baseName, out var m2)) meta = m2;
                else if (catalog.TryGetValue(cleanBase, out var m3)) meta = m3;
                else
                {
                    var match = TkdIdRegex.Match(cleanBase);
                    if (match.Success && catalog.TryGetValue(match.Groups[1].Value, out var m4))
                        meta = m4;
                }

                var family = meta?.FamilyName ?? "_SemCatalogo";
                var fullName = meta?.FullName ?? cleanBase;
                var variation = meta?.VariationName ?? string.Empty;
                var installState = meta?.InstallState ?? "??";
                var fvd = meta?.Fvd ?? string.Empty;
                var isVariable = meta?.IsVariable ?? false;
                var id = meta?.Id ?? cleanBase;

                if (isVariable && !fullName.Contains("Variable", StringComparison.OrdinalIgnoreCase)
                               && !fullName.Contains("VF", StringComparison.OrdinalIgnoreCase))
                {
                    fullName = $"{fullName} (Variable)";
                }

                var uniqueKey = $"{family}|{fullName}{ext}";
                if (!seenDestinations.Add(uniqueKey)) continue;

                var pathHash = ComputeShortHash(filePath);
                var cacheFileName = $"{SanitizeFileName(id)}_{sub}_{pathHash}{ext}";
                var cachePath = Path.Combine(PreviewCacheDir, cacheFileName);

                try
                {
                    if (!File.Exists(cachePath))
                    {
                        File.Copy(filePath, cachePath, overwrite: true);
                        File.SetAttributes(cachePath, FileAttributes.Normal);
                    }
                }
                catch
                {
                    continue;
                }

                var otMeta = ReadOpenTypeMetadata(cachePath);
                var internalFamily = otMeta.FamilyName ?? family;

                ushort weight = otMeta.HasOs2 ? otMeta.Weight : ParseWeightFromFvd(fvd);
                FontStyle style = otMeta.HasOs2 ? otMeta.Style : ParseStyleFromFvd(fvd, variation);
                FontStretch stretch = otMeta.HasOs2 ? otMeta.Stretch : ParseStretchFromName(variation);

                var previewFamily = new FontFamily($"/PreviewCache/{cacheFileName}#{internalFamily}");

                results.Add(new AdobeFontItem
                {
                    UniqueKey = uniqueKey,
                    Id = id,
                    FullName = fullName,
                    FamilyName = family,
                    VariationName = variation,
                    InstallState = installState,
                    SourceFolder = sub,
                    SourcePath = filePath,
                    Extension = ext,
                    IsVariable = isVariable,
                    PreviewFontFamily = previewFamily,
                    PreviewWeight = new FontWeight { Weight = weight },
                    PreviewStyle = style,
                    PreviewStretch = stretch,
                    Settings = sharedSettings
                });
            }
        }

        return results
            .OrderBy(f => f.FamilyName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(f => f.PreviewWeight.Weight)
            .ThenBy(f => f.PreviewStyle)
            .ThenBy(f => f.FullName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public int ExportSelectedFonts(IEnumerable<AdobeFontItem> items, string destinationRoot)
    {
        int exported = 0;

        foreach (var item in items.Where(i => i.IsSelected))
        {
            var safeFamily = SanitizeFileName(item.FamilyName);
            if (string.IsNullOrWhiteSpace(safeFamily)) safeFamily = "_SemCatalogo";

            var safeName = SanitizeFileName(item.FullName);
            var familyDir = Path.Combine(destinationRoot, safeFamily);
            Directory.CreateDirectory(familyDir);

            var destPath = Path.Combine(familyDir, $"{safeName}{item.Extension}");
            File.Copy(item.SourcePath, destPath, overwrite: true);
            File.SetAttributes(destPath, FileAttributes.Normal);
            exported++;
        }

        return exported;
    }

    private static Dictionary<string, XmlFontMeta> LoadXmlCatalog(string xmlPath)
    {
        var map = new Dictionary<string, XmlFontMeta>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(xmlPath)) return map;

        try
        {
            var doc = XDocument.Load(xmlPath);
            foreach (var fontEl in doc.Descendants("font"))
            {
                var id = fontEl.Element("id")?.Value?.Trim();
                var props = fontEl.Element("properties");
                if (string.IsNullOrEmpty(id) || props is null) continue;

                var fullName = props.Element("fullName")?.Value?.Trim();
                var familyName = props.Element("familyName")?.Value?.Trim();
                var variation = props.Element("variationName")?.Value?.Trim() ?? string.Empty;
                var installState = props.Element("installState")?.Value?.Trim() ?? "?";
                var syncId = props.Element("syncFontId")?.Value?.Trim();
                var fvd = props.Element("fvd")?.Value?.Trim() ?? string.Empty;
                var isVar = string.Equals(props.Element("isVariable")?.Value, "true", StringComparison.OrdinalIgnoreCase);

                fullName ??= familyName ?? id;
                familyName ??= fullName;

                var meta = new XmlFontMeta(id, fullName, familyName, variation, installState, fvd, isVar);
                map[id] = meta;
                if (!string.IsNullOrEmpty(syncId)) map[syncId] = meta;
            }
        }
        catch { }

        return map;
    }

    private static string ComputeShortHash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input.ToLowerInvariant()));
        return Convert.ToHexString(bytes, 0, 4);
    }

    private static string? DetectFontExtension(string filePath)
    {
        try
        {
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            Span<byte> buf = stackalloc byte[4];
            if (fs.Read(buf) < 4) return null;

            var tag = Encoding.ASCII.GetString(buf);
            if (tag == "OTTO") return ".otf";
            if ((buf[0] == 0 && buf[1] == 1 && buf[2] == 0 && buf[3] == 0) || tag == "true") return ".ttf";
            if (tag == "ttcf") return ".ttc";
            return null;
        }
        catch
        {
            return null;
        }
    }

    private static OpenTypeMetadata ReadOpenTypeMetadata(string filePath)
    {
        try
        {
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            if (fs.Length < 12) return new OpenTypeMetadata(null, 400, FontStyle.Normal, FontStretch.Normal, false);

            using var br = new BinaryReader(fs);
            var sfnt = Encoding.ASCII.GetString(br.ReadBytes(4));
            if (sfnt == "ttcf") return new OpenTypeMetadata(null, 400, FontStyle.Normal, FontStretch.Normal, false);

            ushort numTables = ReadUInt16BE(br);
            br.ReadBytes(6);

            uint nameTableOffset = 0;
            uint os2TableOffset = 0;
            uint os2TableLength = 0;

            for (int i = 0; i < numTables; i++)
            {
                var tag = Encoding.ASCII.GetString(br.ReadBytes(4));
                br.ReadUInt32();
                uint offset = ReadUInt32BE(br);
                uint length = ReadUInt32BE(br);

                if (tag == "name") nameTableOffset = offset;
                else if (tag == "OS/2")
                {
                    os2TableOffset = offset;
                    os2TableLength = length;
                }
            }

            string? nameId1 = null;
            string? nameId16 = null;

            if (nameTableOffset > 0 && nameTableOffset + 6 <= fs.Length)
            {
                fs.Seek(nameTableOffset, SeekOrigin.Begin);
                ReadUInt16BE(br);
                ushort count = ReadUInt16BE(br);
                ushort stringOffset = ReadUInt16BE(br);

                for (int i = 0; i < count; i++)
                {
                    ushort platformId = ReadUInt16BE(br);
                    ushort encodingId = ReadUInt16BE(br);
                    ushort languageId = ReadUInt16BE(br);
                    ushort nameId = ReadUInt16BE(br);
                    ushort length = ReadUInt16BE(br);
                    ushort strOffset = ReadUInt16BE(br);

                    if (platformId == 3 && (encodingId == 1 || encodingId == 10) && (nameId == 1 || nameId == 16))
                    {
                        long currentPos = fs.Position;
                        long targetPos = nameTableOffset + stringOffset + strOffset;
                        if (targetPos + length <= fs.Length)
                        {
                            fs.Seek(targetPos, SeekOrigin.Begin);
                            var strBytes = br.ReadBytes(length);
                            var decoded = Encoding.BigEndianUnicode.GetString(strBytes).Trim();

                            if (!string.IsNullOrEmpty(decoded))
                            {
                                if (nameId == 16 && (nameId16 is null || languageId == 0x0409))
                                    nameId16 = decoded;
                                else if (nameId == 1 && (nameId1 is null || languageId == 0x0409))
                                    nameId1 = decoded;
                            }
                        }
                        fs.Seek(currentPos, SeekOrigin.Begin);
                    }
                }
            }

            ushort weight = 400;
            FontStyle style = FontStyle.Normal;
            FontStretch stretch = FontStretch.Normal;
            bool hasOs2 = false;

            if (os2TableOffset > 0 && os2TableLength >= 64 && os2TableOffset + 64 <= fs.Length)
            {
                fs.Seek(os2TableOffset + 4, SeekOrigin.Begin);
                ushort weightClass = ReadUInt16BE(br);
                ushort widthClass = ReadUInt16BE(br);

                fs.Seek(os2TableOffset + 62, SeekOrigin.Begin);
                ushort fsSelection = ReadUInt16BE(br);

                weight = (weightClass >= 100 && weightClass <= 999) ? weightClass : (ushort)400;

                if ((fsSelection & 0x0001) != 0) style = FontStyle.Italic;
                else if ((fsSelection & 0x0200) != 0) style = FontStyle.Oblique;

                stretch = widthClass switch
                {
                    1 => FontStretch.UltraCondensed,
                    2 => FontStretch.ExtraCondensed,
                    3 => FontStretch.Condensed,
                    4 => FontStretch.SemiCondensed,
                    6 => FontStretch.SemiExpanded,
                    7 => FontStretch.Expanded,
                    8 => FontStretch.ExtraExpanded,
                    9 => FontStretch.UltraExpanded,
                    _ => FontStretch.Normal
                };

                hasOs2 = true;
            }

            return new OpenTypeMetadata(nameId16 ?? nameId1, weight, style, stretch, hasOs2);
        }
        catch
        {
            return new OpenTypeMetadata(null, 400, FontStyle.Normal, FontStretch.Normal, false);
        }
    }

    private static ushort ParseWeightFromFvd(string fvd)
    {
        if (fvd.Length >= 2 && char.IsDigit(fvd[1]))
        {
            int digit = fvd[1] - '0';
            if (digit >= 1 && digit <= 9) return (ushort)(digit * 100);
        }
        return 400;
    }

    private static FontStyle ParseStyleFromFvd(string fvd, string variation)
    {
        if (fvd.StartsWith('i') || variation.Contains("Italic", StringComparison.OrdinalIgnoreCase))
            return FontStyle.Italic;
        if (fvd.StartsWith('o') || variation.Contains("Oblique", StringComparison.OrdinalIgnoreCase) || variation.Contains("Slanted", StringComparison.OrdinalIgnoreCase))
            return FontStyle.Oblique;
        return FontStyle.Normal;
    }

    private static FontStretch ParseStretchFromName(string variation)
    {
        if (variation.Contains("Compressed", StringComparison.OrdinalIgnoreCase) || variation.Contains("ExtraCondensed", StringComparison.OrdinalIgnoreCase))
            return FontStretch.ExtraCondensed;
        if (variation.Contains("Condensed", StringComparison.OrdinalIgnoreCase))
            return FontStretch.Condensed;
        if (variation.Contains("Extended", StringComparison.OrdinalIgnoreCase) || variation.Contains("Expanded", StringComparison.OrdinalIgnoreCase))
            return FontStretch.Expanded;
        return FontStretch.Normal;
    }

    private static ushort ReadUInt16BE(BinaryReader br)
    {
        var b = br.ReadBytes(2);
        return (ushort)((b[0] << 8) | b[1]);
    }

    private static uint ReadUInt32BE(BinaryReader br)
    {
        var b = br.ReadBytes(4);
        return (uint)((b[0] << 24) | (b[1] << 16) | (b[2] << 8) | b[3]);
    }

    private static string SanitizeFileName(string name) =>
        InvalidCharsRegex.Replace(name.Trim().TrimEnd('.'), "_");
}