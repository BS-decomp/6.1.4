// Block Strike 6.1.4 recovery: force the 71 legacy lightmap atlases (LightmapFar-0.png)
// to a plain Default import.
//
// Unity 2021 imported the AssetRipper texture .meta files as Sprite (textureType: 8)
// with isReadable off and a duplicated DefaultTexturePlatform platform-settings block
// whose second entry has overridden: 1 + textureCompression: 1 (a project-wide
// conversion artifact). The 71 atlases are the original Unity 4 baked non-directional
// sRGB maps, so they must import as:
//   textureType          0  (Default)       -- never "Lightmap": that re-encodes dLDR pixels
//   sRGBTexture          1  (on)
//   textureCompression   0  (Uncompressed)  -- no per-platform override
//   isReadable           1
//   enableMipMap         1                  -- same as the APK (AssetRipper export) and 5.0.5
//   platformSettings     a single DefaultTexturePlatform entry, overridden: 0
//
// The tool edits only the texture importer settings of the 71 atlas files, backs up
// every .meta before changing it to RecoveryBackups/LightmapImport/<token>/ and is
// idempotent. It does not touch scenes, geometry or lighting data.
//
// Batch entry points (-batchmode -quit -executeMethod):
//   BlockStrikeLightmapImportFix.FixBatch
//   BlockStrikeLightmapImportFix.VerifyBatch
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class BlockStrikeLightmapImportFix
{
    const string DataFolder = "Assets/Editor/BlockStrikeRecovery/LightmapBinding";
    const string BackupFolder = "RecoveryBackups/LightmapImport";
    const int ExpectedAtlasCount = 71;
    const int DefaultMaxTextureSize = 2048;
    const string LogPrefix = "[BS614 Lightmaps] ImportFix: ";

    [Serializable]
    class Manifest
    {
        public string sceneName;
        public string scenePath;
        public string lightmapPath;
        public string lightmapGuid;
    }

    [Serializable]
    class BackupEntry
    {
        public string assetPath;
        public string backupPath;
        public string reason;
    }

    [Serializable]
    class Receipt
    {
        public string token;
        public string createdUtc;
        public BackupEntry[] files;
    }

    class PlainState
    {
        public bool textureTypeDefault;
        public bool srgb;
        public bool readable;
        public bool mipmaps;
        public bool uncompressed;
        public bool singleDefaultPlatform;
        public bool noPlatformOverride;
        public string importerText;
        public int defaultMaxTextureSize = DefaultMaxTextureSize;

        public bool Plain
        {
            get
            {
                return textureTypeDefault && srgb && readable && mipmaps && uncompressed &&
                    singleDefaultPlatform && noPlatformOverride;
            }
        }

        public string Describe()
        {
            var bad = new List<string>();
            if (!textureTypeDefault) bad.Add("textureType!=Default(0)");
            if (!srgb) bad.Add("sRGB=off");
            if (!readable) bad.Add("isReadable=0");
            if (!mipmaps) bad.Add("mipmaps=off");
            if (!uncompressed) bad.Add("textureCompression!=Uncompressed(0)");
            if (!singleDefaultPlatform) bad.Add("platformSettings.DefaultTexturePlatform count!=1");
            if (!noPlatformOverride) bad.Add("platformSettings has overridden!=0");
            return bad.Count == 0 ? "plain" : string.Join(", ", bad.ToArray());
        }
    }

    static string ProjectRoot
    {
        get { return Directory.GetParent(Application.dataPath).FullName; }
    }

    static string ProjectFile(string path)
    {
        if (Path.IsPathRooted(path)) return path;
        return Path.Combine(ProjectRoot, path);
    }

    static void Require(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }

    // The 71 atlas paths come from the installed lightmap manifests, i.e. the same
    // source of truth the binding tool uses.
    static List<string> AtlasPaths()
    {
        string folder = ProjectFile(DataFolder);
        Require(Directory.Exists(folder), "Lightmap manifests are not installed: " + DataFolder +
            ". Run tools/install_lightmap_recovery.sh before using this tool.");
        string[] files = Directory.GetFiles(folder, "*.json");
        Array.Sort(files, StringComparer.Ordinal);
        Require(files.Length == ExpectedAtlasCount,
            "Expected " + ExpectedAtlasCount + " lightmap manifests, found " + files.Length + ".");
        var paths = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string file in files)
        {
            Manifest manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(file));
            Require(manifest != null && !string.IsNullOrEmpty(manifest.lightmapPath),
                "Invalid lightmap manifest: " + file);
            string path = manifest.lightmapPath.Replace('\\', '/');
            Require(path.StartsWith("Assets/Levels/", StringComparison.Ordinal) &&
                    path.EndsWith("/LightmapFar-0.png", StringComparison.Ordinal),
                manifest.sceneName + ": unexpected lightmap path " + path);
            Require(File.Exists(ProjectFile(path)), "Legacy lightmap is missing: " + path);
            Require(File.Exists(ProjectFile(path + ".meta")), "Lightmap meta is missing: " + path + ".meta");
            Require(AssetDatabase.AssetPathToGUID(path) == manifest.lightmapGuid,
                manifest.sceneName + ": " + path + " no longer has the manifest GUID " + manifest.lightmapGuid + ".");
            if (seen.Add(path)) paths.Add(path);
        }
        Require(paths.Count == ExpectedAtlasCount,
            "Expected " + ExpectedAtlasCount + " distinct lightmap atlases, found " + paths.Count + ".");
        return paths;
    }

    // ---- .meta text inspection ---------------------------------------------------------

    class PlatformSettingsInfo
    {
        public int startLine = -1;
        public int endLine = -1;               // exclusive
        public int defaultEntries;
        public int overriddenEntries;
        public bool defaultUncompressed;
        public int defaultMaxTextureSize = DefaultMaxTextureSize;
        public string rawBlock = "";
    }

    static PlatformSettingsInfo ReadPlatformSettings(string metaText)
    {
        var info = new PlatformSettingsInfo();
        string[] lines = metaText.Replace("\r\n", "\n").Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].TrimEnd() == "  platformSettings:") { info.startLine = i; break; }
        }
        if (info.startLine < 0) return info;
        int end = lines.Length;
        for (int i = info.startLine + 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.StartsWith("  ", StringComparison.Ordinal) &&
                !line.StartsWith("  - ", StringComparison.Ordinal) &&
                !line.StartsWith("    ", StringComparison.Ordinal))
            {
                end = i;
                break;
            }
        }
        info.endLine = end;
        info.rawBlock = string.Join("\n", lines, info.startLine, end - info.startLine);

        // Parse "- " entries and their "    key: value" fields.
        string buildTarget = null;
        bool overridden = false;
        bool compressionZero = false;
        int maxSize = DefaultMaxTextureSize;
        int entryStart = -1;
        var entryLines = new List<string>();
        Action flush = () =>
        {
            if (entryStart < 0) return;
            if (buildTarget == "DefaultTexturePlatform")
            {
                info.defaultEntries++;
                if (compressionZero) info.defaultUncompressed = true;
                info.defaultMaxTextureSize = maxSize;
            }
            if (overridden) info.overriddenEntries++;
        };
        for (int i = info.startLine + 1; i < end; i++)
        {
            string line = lines[i];
            if (line.StartsWith("  - ", StringComparison.Ordinal))
            {
                flush();
                entryStart = i;
                buildTarget = null;
                overridden = false;
                compressionZero = false;
                maxSize = DefaultMaxTextureSize;
                entryLines.Clear();
            }
            if (entryStart < 0) continue;
            entryLines.Add(line);
            string trimmed = line.Trim();
            if (trimmed.StartsWith("buildTarget:", StringComparison.Ordinal))
                buildTarget = trimmed.Substring("buildTarget:".Length).Trim();
            else if (trimmed.StartsWith("overridden:", StringComparison.Ordinal))
                overridden = trimmed.Substring("overridden:".Length).Trim() == "1";
            else if (trimmed.StartsWith("textureCompression:", StringComparison.Ordinal))
                compressionZero = trimmed.Substring("textureCompression:".Length).Trim() == "0";
            else if (trimmed.StartsWith("maxTextureSize:", StringComparison.Ordinal))
            {
                int parsed;
                if (int.TryParse(trimmed.Substring("maxTextureSize:".Length).Trim(), out parsed) && parsed > 0)
                    maxSize = parsed;
            }
        }
        flush();
        return info;
    }

    // A single plain DefaultTexturePlatform entry, no platform overrides at all.
    static string CanonicalPlatformBlock(int maxTextureSize)
    {
        var sb = new StringBuilder();
        sb.Append("  platformSettings:\n");
        sb.Append("  - serializedVersion: 3\n");
        sb.Append("    buildTarget: DefaultTexturePlatform\n");
        sb.Append("    maxTextureSize: ").Append(maxTextureSize).Append('\n');
        sb.Append("    resizeAlgorithm: 0\n");
        sb.Append("    textureFormat: -1\n");
        sb.Append("    textureCompression: 0\n");
        sb.Append("    compressionQuality: 50\n");
        sb.Append("    crunchedCompression: 0\n");
        sb.Append("    allowsAlphaSplitting: 0\n");
        sb.Append("    overridden: 0\n");
        sb.Append("    androidETC2FallbackOverride: 0\n");
        sb.Append("    forceMaximumCompressionQuality_BC6H_BC7: 0\n");
        return sb.ToString().TrimEnd('\n');
    }

    // Returns the meta text with a canonical platformSettings block, or the original
    // text when the block is already the canonical single Default entry.
    static string CanonicalizePlatformSettings(string metaText, out bool changed)
    {
        changed = false;
        bool crlf = metaText.Contains("\r\n");
        string normalized = metaText.Replace("\r\n", "\n");
        PlatformSettingsInfo info = ReadPlatformSettings(normalized);
        if (info.startLine < 0) return metaText;
        int maxSize = info.defaultMaxTextureSize > 0 ? info.defaultMaxTextureSize : DefaultMaxTextureSize;
        string canonical = CanonicalPlatformBlock(maxSize);
        string current = info.rawBlock.TrimEnd('\n');
        if (current == canonical) return metaText;
        string[] lines = normalized.Split('\n');
        var result = new StringBuilder();
        for (int i = 0; i < info.startLine; i++) result.Append(lines[i]).Append('\n');
        result.Append(canonical).Append('\n');
        for (int i = info.endLine; i < lines.Length; i++)
        {
            result.Append(lines[i]);
            if (i < lines.Length - 1) result.Append('\n');
        }
        changed = true;
        string text = result.ToString();
        if (crlf) text = text.Replace("\n", "\r\n");
        return text;
    }

    static PlainState ReadState(string texturePath)
    {
        TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
        Require(importer != null, "Unity cannot load the texture importer for " + texturePath);
        var state = new PlainState();
        state.textureTypeDefault = importer.textureType == TextureImporterType.Default;
        state.srgb = importer.sRGBTexture;
        state.readable = importer.isReadable;
        state.mipmaps = importer.mipmapEnabled;
        state.uncompressed = importer.textureCompression == TextureImporterCompression.Uncompressed;
        string metaPath = ProjectFile(texturePath + ".meta");
        string metaText = File.ReadAllText(metaPath);
        PlatformSettingsInfo info = ReadPlatformSettings(metaText);
        state.importerText = metaText;
        state.singleDefaultPlatform = info.defaultEntries == 1 && info.defaultUncompressed;
        state.noPlatformOverride = info.overriddenEntries == 0;
        state.defaultMaxTextureSize = info.defaultMaxTextureSize;
        return state;
    }

    public static bool IsPlainImport(string texturePath)
    {
        try { return ReadState(texturePath).Plain; }
        catch { return false; }
    }

    // Idempotent. Applies all plain-import settings via the importer API, then removes
    // the duplicated/overriding platformSettings entry textually when Unity's API kept it.
    // Returns true when the importer or its .meta changed.
    public static bool EnsurePlainImport(string texturePath)
    {
        PlainState before = ReadState(texturePath);
        if (before.Plain) return false;

        TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
        Require(importer != null, "Unity cannot load the texture importer for " + texturePath);
        bool apiChanged = false;
        if (importer.textureType != TextureImporterType.Default) { importer.textureType = TextureImporterType.Default; apiChanged = true; }
        if (!importer.sRGBTexture) { importer.sRGBTexture = true; apiChanged = true; }
        if (!importer.isReadable) { importer.isReadable = true; apiChanged = true; }
        if (!importer.mipmapEnabled) { importer.mipmapEnabled = true; apiChanged = true; }
        if (importer.textureCompression != TextureImporterCompression.Uncompressed)
        {
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            apiChanged = true;
        }
        foreach (string platform in new[] { "Standalone", "Android", "iPhone", "tvOS", "WebGL", "Windows Store Apps", "PS4", "Xbox One", "Switch" })
        {
            TextureImporterPlatformSettings settings = importer.GetPlatformTextureSettings(platform);
            if (settings != null && settings.overridden)
            {
                settings.overridden = false;
                importer.SetPlatformTextureSettings(settings);
                apiChanged = true;
            }
        }
        if (apiChanged) importer.SaveAndReimport();

        string metaPath = ProjectFile(texturePath + ".meta");
        string metaText = File.ReadAllText(metaPath);
        bool rewritten;
        string canonical = CanonicalizePlatformSettings(metaText, out rewritten);
        if (rewritten)
        {
            File.WriteAllText(metaPath, canonical, new UTF8Encoding(false));
            AssetDatabase.ImportAsset(texturePath, ImportAssetOptions.ForceUpdate);
        }

        PlainState after = ReadState(texturePath);
        Require(after.Plain, texturePath + " is still not a plain import after fixing: " + after.Describe());
        return apiChanged || rewritten;
    }

    // ---- backup -------------------------------------------------------------------------

    static string NewToken()
    {
        return DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 8);
    }

    static void BackupMeta(string token, string texturePath, out string backupPath)
    {
        string relative = texturePath.Replace('\\', '/');
        Require(relative.StartsWith("Assets/", StringComparison.Ordinal), "Unexpected asset path: " + texturePath);
        backupPath = Path.Combine(Path.Combine(Path.Combine(ProjectRoot, BackupFolder), token), relative) + ".meta";
        Directory.CreateDirectory(Path.GetDirectoryName(backupPath));
        File.Copy(ProjectFile(relative + ".meta"), backupPath, false);
    }

    // ---- public entry points ------------------------------------------------------------

    static string FixCore(bool interactive)
    {
        List<string> paths = AtlasPaths();
        var toChange = new List<string>();
        foreach (string path in paths)
        {
            PlainState state = ReadState(path);
            if (!state.Plain) toChange.Add(path);
        }
        string counters = "atlases=" + paths.Count + " plain=" + (paths.Count - toChange.Count) +
            "/" + paths.Count + " changed=" + toChange.Count + " bad=0";
        if (toChange.Count == 0)
        {
            string unchanged = counters + "; all lightmap atlases already import as plain Default. No files were changed.";
            Debug.Log(LogPrefix + unchanged);
            if (interactive) EditorUtility.DisplayDialog("Lightmap importers already plain", unchanged, "OK");
            return unchanged;
        }

        string token = NewToken();
        var entries = new List<BackupEntry>();
        foreach (string path in toChange)
        {
            string backupPath;
            BackupMeta(token, path, out backupPath);
            BackupEntry entry = new BackupEntry();
            entry.assetPath = path;
            entry.backupPath = backupPath;
            entry.reason = ReadState(path).Describe();
            entries.Add(entry);
        }
        string backupRoot = Path.Combine(ProjectRoot, BackupFolder);
        Receipt receipt = new Receipt();
        receipt.token = token;
        receipt.createdUtc = DateTime.UtcNow.ToString("o");
        receipt.files = entries.ToArray();
        string receiptPath = Path.Combine(Path.Combine(backupRoot, token), "receipt.json");
        File.WriteAllText(receiptPath, JsonUtility.ToJson(receipt, true));

        int changed = 0;
        var stillBad = new List<string>();
        foreach (string path in toChange)
        {
            if (EnsurePlainImport(path)) changed++;
            PlainState after = ReadState(path);
            if (!after.Plain) stillBad.Add(path + ": " + after.Describe());
        }
        int bad = stillBad.Count;
        int nowPlain = paths.Count - bad;
        Require(bad == 0, "Lightmap atlases still not plain after fixing: " + string.Join("; ", stillBad.ToArray()));
        counters = "atlases=" + paths.Count + " plain=" + nowPlain + "/" + paths.Count +
            " changed=" + changed + " bad=" + bad;
        string result = counters + "; backups and receipt: " + receiptPath;
        Debug.Log(LogPrefix + "Fix complete: " + result);
        if (interactive)
            EditorUtility.DisplayDialog("Lightmap texture importers fixed", result, "OK");
        return result;
    }

    static string VerifyCore(bool interactive)
    {
        List<string> paths = AtlasPaths();
        int plain = 0;
        int textureTypeBad = 0;
        int overrides = 0;
        var problems = new List<string>();
        foreach (string path in paths)
        {
            PlainState state = ReadState(path);
            if (state.Plain) plain++;
            else problems.Add(path + ": " + state.Describe());
            if (!state.textureTypeDefault) textureTypeBad++;
            if (!state.noPlatformOverride) overrides++;
        }
        // Project-wide sweep: no LightmapFar*.png.meta under Assets/Levels may stay outside the manifests.
        string levels = ProjectFile("Assets/Levels");
        string root = Path.GetFullPath(ProjectRoot).TrimEnd('/', '\\');
        if (Directory.Exists(levels))
        {
            foreach (string meta in Directory.GetFiles(levels, "LightmapFar*.png.meta", SearchOption.AllDirectories))
            {
                string full = Path.GetFullPath(meta);
                if (!full.StartsWith(root, StringComparison.Ordinal)) continue;
                string rel = full.Substring(root.Length).TrimStart('/', '\\').Replace('\\', '/');
                if (rel.EndsWith(".meta", StringComparison.Ordinal))
                    rel = rel.Substring(0, rel.Length - ".meta".Length);
                if (!paths.Contains(rel))
                    problems.Add("LightmapFar meta not covered by a manifest: " + rel);
            }
        }
        int bad = paths.Count - plain;
        string counters = "atlases=" + paths.Count + " plain=" + plain + "/" + paths.Count +
            " bad=" + bad + " textureTypeNotDefault=" + textureTypeBad + " overrides=" + overrides;
        Debug.Log(LogPrefix + "Verify: " + counters);
        foreach (string problem in problems) Debug.LogError(LogPrefix + problem);
        string summary = "ImportFix verify passed: " + counters + "; all atlases are plain Default (sRGB, uncompressed, readable, mipmaps, single DefaultTexturePlatform, no overrides).";
        Require(bad == 0 && textureTypeBad == 0 && overrides == 0 && problems.Count == 0,
            "ImportFix verify failed: " + counters + " | " + string.Join("; ", problems.ToArray()));
        Debug.Log(LogPrefix + summary);
        if (interactive) EditorUtility.DisplayDialog("Lightmap texture importers verify", summary, "OK");
        return summary;
    }

    [MenuItem("Tools/Block Strike Recovery/Fix ALL lightmap texture importers")]
    public static void FixAll()
    {
        FixCore(true);
    }

    [MenuItem("Tools/Block Strike Recovery/Verify ALL lightmap texture importers")]
    public static void VerifyAll()
    {
        VerifyCore(true);
    }

    // ---- batch-mode entry points (-batchmode -quit -executeMethod) -----------------------

    public static void FixBatch()
    {
        FixCore(false);
    }

    public static void VerifyBatch()
    {
        VerifyCore(false);
    }
}
