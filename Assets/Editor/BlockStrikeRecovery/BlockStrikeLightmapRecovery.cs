// Editor-only recovery for the baked lightmaps that Unity 2021 dropped from the
// Unity 4.7.2 export of Block Strike 6.1.4.
//
// The scenes still contain the original Unity 4 fields (m_LightmapIndex,
// m_LightmapTilingOffset, LightmapSettings.m_Lightmaps), but Unity 2021 maps none of
// them and there is no LightingData asset, so the maps render unlit. The values were
// read offline from the raw scene YAML into Assets/Editor/BlockStrikeRecovery/
// LightmapBinding/*.json (tools/build_lightmap_manifests.py).
//
// This tool preflights all 71 map scenes and their 3215 lightmapped renderers before
// making changes, backs up scene and texture-importer metadata outside Assets, adds a
// LegacyLightmapBinder to each scene, switches the lightmap textures to plain Default
// import, and supports a full revert. It does not bake and it does not touch geometry:
// statically batched renderers keep identity scale/offset (their UV2 is already in
// atlas space), single renderers keep their original m_LightmapTilingOffset.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public static class BlockStrikeLightmapRecovery
{
    const string DataFolder = "Assets/Editor/BlockStrikeRecovery/LightmapBinding";
    const string BackupFolder = "RecoveryBackups/LightmapBinding";
    const string ReceiptRelativePath = BackupFolder + "/last.json";
    const string BinderObjectName = "BS614_LegacyLightmaps";
    const int ExpectedManifestCount = 71;
    const int ExpectedMapCount = 71;
    const int ExpectedLightmappedRendererCount = 3215;
    const int ExpectedStaticBatchedCount = 2507;
    const int ExpectedSingleCount = 708;

    [Serializable]
    class Manifest
    {
        public int version;
        public string sceneName;
        public string scenePath;
        public string lightmapPath;
        public string lightmapGuid;
        public int lightmapsMode;
        public Record[] renderers;
    }

    [Serializable]
    class Record
    {
        public int rendererId;
        public int filterId;
        public string objectName;
        public int lightmapIndex;
        public float[] lightmapScaleOffset;
        public float[] sourceScaleOffset;
        public bool staticBatched;
    }

    [Serializable]
    class ReceiptEntry
    {
        public string sceneName;
        public string scenePath;
        public string backupScene;
        public string backupSceneMeta;
        public string texturePath;
        public string backupTextureMeta;
        public string manifestFile;
        public int renderers;
    }

    [Serializable]
    class Receipt
    {
        public string token;
        public string backupRoot;
        public string status;
        public string previousReceiptBackup;
        public ReceiptEntry[] scenes;
    }

    class MapInfo
    {
        public Manifest manifest;
        public string manifestFile;
        public string texturePath;
        public Texture2D texture;
        public List<Record> lightmappedRecords;
        public ReceiptEntry receiptEntry;
    }

    class ResolvedRenderer
    {
        public MeshRenderer renderer;
        public MeshFilter filter;
    }

    class ResolvedMap
    {
        public Scene scene;
        public Texture2D texture;
        public Renderer[] renderers;
        public ResolvedRenderer[] geometry;
        public Dictionary<long, SavedMeshReference> savedMeshes;
    }

    class MapCounts
    {
        public int renderers;
        public int found;
        public int missing;
        public int indexBad;
        public int offsetBad;
        public int atlasUvBad;
        public int importBad;

        public void Add(MapCounts other)
        {
            renderers += other.renderers;
            found += other.found;
            missing += other.missing;
            indexBad += other.indexBad;
            offsetBad += other.offsetBad;
            atlasUvBad += other.atlasUvBad;
            importBad += other.importBad;
        }

        public bool HasProblems
        {
            get
            {
                return missing != 0 || indexBad != 0 || offsetBad != 0 || atlasUvBad != 0 ||
                    importBad != 0 || found != renderers;
            }
        }

        public string Text()
        {
            return "renderers=" + renderers + " found=" + found + "/" + renderers +
                " missing=" + missing + " indexBad=" + indexBad + " offsetBad=" + offsetBad +
                " atlasUvBad=" + atlasUvBad + " importBad=" + importBad;
        }
    }

    static string ProjectRoot
    {
        get { return Directory.GetParent(Application.dataPath).FullName; }
    }

    static string ReceiptPath
    {
        get { return Path.Combine(ProjectRoot, ReceiptRelativePath); }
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

    static Vector4 Identity()
    {
        return new Vector4(1f, 1f, 0f, 0f);
    }

    static Vector4 V4(float[] values)
    {
        Require(values != null && values.Length == 4, "expected four scale/offset numbers.");
        return new Vector4(values[0], values[1], values[2], values[3]);
    }

    static bool Close(Vector4 a, Vector4 b)
    {
        return Mathf.Abs(a.x - b.x) <= 1e-6f && Mathf.Abs(a.y - b.y) <= 1e-6f &&
               Mathf.Abs(a.z - b.z) <= 1e-6f && Mathf.Abs(a.w - b.w) <= 1e-6f;
    }

    static bool IsIdentity(Vector4 value)
    {
        return Close(value, Identity());
    }

    static string LightmapPath(string scenePath)
    {
        string directory = Path.GetDirectoryName(scenePath);
        string sceneFolder = Path.GetFileNameWithoutExtension(scenePath);
        return Path.Combine(Path.Combine(directory, sceneFolder), "LightmapFar-0.png").Replace('\\', '/');
    }

    static Manifest LoadManifest(string path)
    {
        Manifest manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(path));
        Require(manifest != null && manifest.version == 1 && manifest.sceneName != null &&
                manifest.scenePath != null && manifest.lightmapPath != null &&
                manifest.lightmapGuid != null && manifest.renderers != null,
            "Invalid lightmap manifest: " + path);
        return manifest;
    }

    static List<MapInfo> LoadMaps()
    {
        string folder = ProjectFile(DataFolder);
        Require(Directory.Exists(folder), "Lightmap manifests are not installed: " + DataFolder +
            ". Run tools/install_lightmap_recovery.sh before using the editor tool.");
        string[] files = Directory.GetFiles(folder, "*.json");
        Array.Sort(files, StringComparer.Ordinal);
        Require(files.Length == ExpectedManifestCount,
            "Expected " + ExpectedManifestCount + " lightmap manifests, found " + files.Length + ".");

        var maps = new List<MapInfo>();
        int totalRenderers = 0;
        int totalBatched = 0;
        int totalSingle = 0;
        var scenePaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var texturePaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < files.Length; i++)
        {
            Manifest manifest = LoadManifest(files[i]);
            Require(scenePaths.Add(manifest.scenePath),
                "Duplicate scene path in manifests: " + manifest.scenePath);
            Require(manifest.scenePath.EndsWith(".unity", StringComparison.Ordinal) &&
                    manifest.scenePath.StartsWith("Assets/Levels/", StringComparison.Ordinal),
                manifest.sceneName + ": unexpected scene path " + manifest.scenePath);
            string expectedTexture = LightmapPath(manifest.scenePath);
            Require(manifest.lightmapPath == expectedTexture,
                manifest.sceneName + ": manifest lightmap path is " + manifest.lightmapPath +
                ", expected " + expectedTexture + ".");
            Require(manifest.lightmapsMode == 0,
                manifest.sceneName + ": expected lightmaps mode 0 (non-directional), found " +
                manifest.lightmapsMode + ".");
            Require(File.Exists(ProjectFile(manifest.scenePath)),
                "Scene is missing: " + manifest.scenePath);
            Require(File.Exists(ProjectFile(manifest.scenePath + ".meta")),
                "Scene meta is missing: " + manifest.scenePath + ".meta");
            Require(File.Exists(ProjectFile(manifest.lightmapPath)),
                "Legacy lightmap is missing: " + manifest.lightmapPath);
            Require(File.Exists(ProjectFile(manifest.lightmapPath + ".meta")),
                "Lightmap meta is missing: " + manifest.lightmapPath + ".meta");
            Require(texturePaths.Add(manifest.lightmapPath),
                "Two scenes unexpectedly use the same lightmap path: " + manifest.lightmapPath);
            Require(AssetDatabase.AssetPathToGUID(manifest.lightmapPath) == manifest.lightmapGuid,
                manifest.sceneName + ": " + manifest.lightmapPath + " no longer has the manifest GUID " +
                manifest.lightmapGuid + ".");

            TextureImporter importer = AssetImporter.GetAtPath(manifest.lightmapPath) as TextureImporter;
            Require(importer != null, "Unity cannot load the texture importer for " + manifest.lightmapPath);
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(manifest.lightmapPath);
            Require(texture != null, "Unity did not import the lightmap texture: " + manifest.lightmapPath);

            Require(manifest.renderers.Length > 0,
                manifest.sceneName + ": manifest contains no renderers; scenes without baked lightmaps must not be listed.");
            var records = new List<Record>();
            var rendererIds = new HashSet<int>();
            var filterIds = new HashSet<int>();
            int batched = 0;
            int single = 0;
            foreach (Record record in manifest.renderers)
            {
                Require(record != null, manifest.sceneName + ": null renderer record.");
                Require(record.lightmapIndex == 0,
                    manifest.sceneName + ": expected original lightmap index 0, found " +
                    record.lightmapIndex + ".");
                Require(record.rendererId > 0 && rendererIds.Add(record.rendererId),
                    manifest.sceneName + ": invalid or duplicate renderer local ID " + record.rendererId + ".");
                Require(record.filterId > 0 && filterIds.Add(record.filterId),
                    manifest.sceneName + ": invalid or duplicate MeshFilter local ID " + record.filterId + ".");
                Require(!string.IsNullOrEmpty(record.objectName),
                    manifest.sceneName + ": renderer " + record.rendererId + " has no object name.");
                Vector4 effective = V4(record.lightmapScaleOffset);
                Vector4 source = V4(record.sourceScaleOffset);
                if (record.staticBatched)
                {
                    // Combined batch meshes already carry atlas-space UV2.
                    Require(IsIdentity(effective),
                        manifest.sceneName + "/" + record.objectName + ": statically batched renderer " +
                        record.rendererId + " must use identity scale/offset.");
                    batched++;
                }
                else
                {
                    // Single renderers keep object-space UV2; the original Unity 4 rectangle applies.
                    Require(Close(effective, source),
                        manifest.sceneName + "/" + record.objectName + ": single renderer " +
                        record.rendererId + " must keep its original m_LightmapTilingOffset.");
                    single++;
                }
                records.Add(record);
            }
            Require(batched + single == records.Count, manifest.sceneName + ": renderer classification is incomplete.");

            MapInfo info = new MapInfo();
            info.manifest = manifest;
            info.manifestFile = Path.GetFileName(files[i]);
            info.texturePath = manifest.lightmapPath;
            info.texture = texture;
            info.lightmappedRecords = records;
            maps.Add(info);
            totalRenderers += records.Count;
            totalBatched += batched;
            totalSingle += single;
        }
        Require(maps.Count == ExpectedMapCount,
            "Expected " + ExpectedMapCount + " lightmapped scenes, found " + maps.Count + ".");
        Require(totalRenderers == ExpectedLightmappedRendererCount,
            "Expected " + ExpectedLightmappedRendererCount + " lightmapped renderers, found " + totalRenderers + ".");
        Require(totalBatched == ExpectedStaticBatchedCount,
            "Expected " + ExpectedStaticBatchedCount + " statically batched renderers, found " + totalBatched + ".");
        Require(totalSingle == ExpectedSingleCount,
            "Expected " + ExpectedSingleCount + " single renderers, found " + totalSingle + ".");
        return maps;
    }

    // Scene-object local file ID, the same number that appears as "&id" in the scene YAML.
    static long LocalId(Object obj)
    {
        Require(obj != null, "Cannot read a local ID from a null object.");
        GlobalObjectId globalId = GlobalObjectId.GetGlobalObjectIdSlow(obj);
        if (globalId.targetObjectId != 0)
            return (long)globalId.targetObjectId;

        // Fallback for editors where GlobalObjectId does not cover the object.
        SerializedObject serialized = new SerializedObject(obj);
        PropertyInfo mode = typeof(SerializedObject).GetProperty("inspectorMode",
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Require(mode != null, "This editor does not expose serialized local IDs.");
        mode.SetValue(serialized, Enum.ToObject(mode.PropertyType, 1), null);
        SerializedProperty property = serialized.FindProperty("m_LocalIdentfierInFile");
        if (property == null) property = serialized.FindProperty("m_LocalIdentifierInFile");
        Require(property != null, "Cannot read local ID for " + obj.name);
        return property.longValue;
    }

    static Dictionary<int, ResolvedRenderer> IndexRenderers(Scene scene, Manifest manifest)
    {
        var wanted = new Dictionary<int, Record>();
        foreach (Record record in manifest.renderers)
            wanted.Add(record.rendererId, record);

        var result = new Dictionary<int, ResolvedRenderer>();
        foreach (GameObject root in scene.GetRootGameObjects())
        foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
        {
            MeshRenderer renderer = transform.GetComponent<MeshRenderer>();
            if (renderer == null) continue;
            long id = LocalId(renderer);
            if (id <= 0 || id > int.MaxValue || !wanted.ContainsKey((int)id)) continue;
            Require(!result.ContainsKey((int)id),
                manifest.sceneName + ": duplicate MeshRenderer local ID " + id + ".");
            Record record = wanted[(int)id];
            MeshFilter filter = transform.GetComponent<MeshFilter>();
            Require(filter != null, manifest.sceneName + ": missing MeshFilter on " + transform.name + ".");
            long filterId = LocalId(filter);
            Require(filterId == record.filterId,
                manifest.sceneName + "/" + transform.name + ": expected MeshFilter local ID " +
                record.filterId + ", found " + filterId + ".");
            Require(renderer.gameObject.name == record.objectName,
                manifest.sceneName + ": renderer " + id + " is now named '" + renderer.gameObject.name +
                "', the manifest recorded '" + record.objectName + "'.");
            ResolvedRenderer resolved = new ResolvedRenderer();
            resolved.renderer = renderer;
            resolved.filter = filter;
            result.Add((int)id, resolved);
        }
        foreach (Record record in manifest.renderers)
            Require(result.ContainsKey(record.rendererId), manifest.sceneName +
                ": cannot find original MeshRenderer local ID " + record.rendererId +
                " (" + record.objectName + "). No name-based guessing was attempted.");
        return result;
    }

    static LegacyLightmapBinder[] FindBinders(Scene scene)
    {
        var binders = new List<LegacyLightmapBinder>();
        foreach (GameObject root in scene.GetRootGameObjects())
        foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
        {
            LegacyLightmapBinder binder = transform.GetComponent<LegacyLightmapBinder>();
            if (binder != null) binders.Add(binder);
        }
        return binders.ToArray();
    }

    static ResolvedMap ResolveMap(MapInfo info)
    {
        Scene scene = EditorSceneManager.OpenScene(info.manifest.scenePath, OpenSceneMode.Single);
        Require(scene.IsValid() && scene.isLoaded, "Could not open scene " + info.manifest.sceneName + ".");
        Dictionary<int, ResolvedRenderer> indexed = IndexRenderers(scene, info.manifest);
        Renderer[] renderers = new Renderer[info.lightmappedRecords.Count];
        ResolvedRenderer[] geometry = new ResolvedRenderer[info.lightmappedRecords.Count];
        for (int i = 0; i < info.lightmappedRecords.Count; i++)
        {
            ResolvedRenderer resolvedRenderer = indexed[info.lightmappedRecords[i].rendererId];
            geometry[i] = resolvedRenderer;
            renderers[i] = resolvedRenderer.renderer;
        }
        LegacyLightmapBinder[] existing = FindBinders(scene);
        Require(existing.Length <= 1, info.manifest.sceneName +
            ": found multiple LegacyLightmapBinder components; remove duplicates manually before binding.");
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(info.texturePath);
        Require(texture != null, "Lightmap failed to import: " + info.texturePath);
        ResolvedMap result = new ResolvedMap();
        result.scene = scene;
        result.texture = texture;
        result.renderers = renderers;
        result.geometry = geometry;
        result.savedMeshes = ReadSavedMeshReferences(info.manifest.scenePath);
        return result;
    }

    static bool SameRenderers(Renderer[] a, Renderer[] b)
    {
        if (a == null || b == null || a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
        return true;
    }

    static bool SameOffsets(Vector4[] a, Vector4[] b)
    {
        if (a == null || b == null || a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++) if (!Close(a[i], b[i])) return false;
        return true;
    }

    static Vector4[] EffectiveOffsets(List<Record> records)
    {
        Vector4[] offsets = new Vector4[records.Count];
        for (int i = 0; i < records.Count; i++) offsets[i] = V4(records[i].lightmapScaleOffset);
        return offsets;
    }

    static string NewToken()
    {
        return DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 8);
    }

    static Receipt CreateBackups(List<MapInfo> maps, string token)
    {
        string backupRoot = Path.Combine(ProjectRoot, BackupFolder + "/" + token);
        var entries = new List<ReceiptEntry>();
        foreach (MapInfo info in maps)
        {
            string safe = info.manifest.sceneName.Replace('/', '_').Replace('\\', '_');
            ReceiptEntry entry = new ReceiptEntry();
            entry.sceneName = info.manifest.sceneName;
            entry.scenePath = info.manifest.scenePath;
            entry.texturePath = info.texturePath;
            entry.manifestFile = info.manifestFile;
            entry.renderers = info.lightmappedRecords.Count;
            entry.backupScene = Path.Combine(Path.Combine(backupRoot, "Scenes"), safe + ".unity");
            entry.backupSceneMeta = Path.Combine(Path.Combine(backupRoot, "Scenes"), safe + ".unity.meta");
            entry.backupTextureMeta = Path.Combine(Path.Combine(backupRoot, "TextureMetas"), safe + ".png.meta");

            Directory.CreateDirectory(Path.GetDirectoryName(entry.backupScene));
            Directory.CreateDirectory(Path.GetDirectoryName(entry.backupTextureMeta));
            File.Copy(ProjectFile(entry.scenePath), entry.backupScene, false);
            File.Copy(ProjectFile(entry.scenePath + ".meta"), entry.backupSceneMeta, false);
            File.Copy(ProjectFile(entry.texturePath + ".meta"), entry.backupTextureMeta, false);
            info.receiptEntry = entry;
            entries.Add(entry);
        }
        Receipt receipt = new Receipt();
        receipt.token = token;
        receipt.backupRoot = backupRoot;
        receipt.status = "backed-up";
        receipt.scenes = entries.ToArray();
        Directory.CreateDirectory(Path.GetDirectoryName(ReceiptPath));
        if (File.Exists(ReceiptPath))
        {
            receipt.previousReceiptBackup = Path.Combine(backupRoot, "previous-last.json");
            File.Copy(ReceiptPath, receipt.previousReceiptBackup, false);
        }
        WriteReceipt(receipt);
        return receipt;
    }

    static void WriteReceipt(Receipt receipt)
    {
        File.WriteAllText(ReceiptPath, JsonUtility.ToJson(receipt, true));
    }

    static int SetLightmapImporters(List<MapInfo> maps)
    {
        int changed = 0;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (MapInfo info in maps)
        {
            if (!seen.Add(info.texturePath)) continue;
            // Plain Default import on purpose: the "Lightmap" type re-encodes the pixels per
            // platform (RGBM on desktop, dLDR on mobile) while these PNGs are the original
            // Unity 4 dLDR data. Same reasoning as BS-decomp/3.7.0 docs/android-lightmap-overexposure.md.
            // BlockStrikeLightmapImportFix also sets sRGB/readable/mipmaps/uncompressed and
            // canonicalizes the duplicated Unity 2021 platformSettings entry.
            if (BlockStrikeLightmapImportFix.EnsurePlainImport(info.texturePath)) changed++;
        }
        return changed;
    }

    // NGUI's Atlas3D scripts ([ExecuteInEditMode]) swap MeshFilter.sharedMesh for an in-memory
    // "<name>_Atlas" mesh as soon as a legacy scene opens, so the live MeshFilter cannot tell us
    // which mesh the scene file references. Check the serialized scene (the binding target):
    // recovered static-batch meshes live under Assets/RecoveredGeometry/.
    static bool HasAtlasUvInMesh(ResolvedMap resolved, long filterId)
    {
        SavedMeshReference reference;
        if (resolved.savedMeshes == null || !resolved.savedMeshes.TryGetValue(filterId, out reference) ||
            string.IsNullOrEmpty(reference.guid)) return false;
        string path = AssetDatabase.GUIDToAssetPath(reference.guid);
        return !string.IsNullOrEmpty(path) &&
            path.Replace('\\', '/').StartsWith("Assets/RecoveredGeometry/", StringComparison.Ordinal);
    }

    static MapCounts InspectMap(MapInfo info, ResolvedMap resolved)
    {
        MapCounts counts = new MapCounts();
        counts.renderers = info.lightmappedRecords.Count;
        for (int i = 0; i < info.lightmappedRecords.Count; i++)
        {
            Record record = info.lightmappedRecords[i];
            ResolvedRenderer geometry = i < resolved.geometry.Length ? resolved.geometry[i] : null;
            if (geometry == null || geometry.renderer == null)
            {
                counts.missing++;
                continue;
            }
            counts.found++;
            Renderer renderer = geometry.renderer;
            if (renderer.lightmapIndex != record.lightmapIndex) counts.indexBad++;
            if (!Close(renderer.lightmapScaleOffset, V4(record.lightmapScaleOffset))) counts.offsetBad++;
            if (HasAtlasUvInMesh(resolved, record.filterId) != record.staticBatched) counts.atlasUvBad++;
        }
        if (!BlockStrikeLightmapImportFix.IsPlainImport(info.texturePath)) counts.importBad++;
        return counts;
    }

    static readonly Regex SceneBlockHeader = new Regex(@"^--- !u!(\d+) &(\d+)\s*$", RegexOptions.Compiled);
    static readonly Regex MeshReference = new Regex(
        @"^[ \t]*m_Mesh: \{fileID: (-?\d+)(?:, guid: ([0-9a-f]{32}), type: (\d+))?\}[ \t]*$",
        RegexOptions.Compiled);

    class SavedMeshReference
    {
        public long fileId;
        public string guid;
    }

    static Dictionary<long, SavedMeshReference> ReadSavedMeshReferences(string scenePath)
    {
        var result = new Dictionary<long, SavedMeshReference>();
        using (StreamReader reader = new StreamReader(ProjectFile(scenePath)))
        {
            int blockClass = 0;
            long blockId = 0;
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                Match header = SceneBlockHeader.Match(line);
                if (header.Success)
                {
                    blockClass = int.Parse(header.Groups[1].Value);
                    blockId = long.Parse(header.Groups[2].Value);
                    continue;
                }
                if (blockClass != 33) continue;
                Match mesh = MeshReference.Match(line);
                if (!mesh.Success) continue;
                SavedMeshReference reference = new SavedMeshReference();
                reference.fileId = long.Parse(mesh.Groups[1].Value);
                reference.guid = mesh.Groups[2].Success ? mesh.Groups[2].Value : null;
                result[blockId] = reference;
                blockClass = 0;
            }
        }
        return result;
    }

    // Put the serialized mesh asset references back before SaveScene. Without this, SaveScene
    // writes the in-memory Atlas3D meshes inline (--- !u!43) and replaces the original
    // Assets/RecoveredGeometry (or original game mesh) GUID references. Inline references that
    // were already in the saved file cannot be resolved to a GUID and are left untouched.
    static void RestoreSavedMeshReferences(Scene scene, MapInfo info)
    {
        Dictionary<long, SavedMeshReference> saved = ReadSavedMeshReferences(info.manifest.scenePath);
        int restored = 0;
        int unresolved = 0;
        int inlineKept = 0;
        foreach (GameObject root in scene.GetRootGameObjects())
        foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))
        {
            SavedMeshReference reference;
            if (!saved.TryGetValue(LocalId(filter), out reference)) continue;
            if (string.IsNullOrEmpty(reference.guid))
            {
                inlineKept++;
                continue;
            }
            string assetPath = AssetDatabase.GUIDToAssetPath(reference.guid);
            Mesh asset = string.IsNullOrEmpty(assetPath) ? null : AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
            if (asset == null)
            {
                unresolved++;
                continue;
            }
            if (filter.sharedMesh != asset)
            {
                filter.sharedMesh = asset;
                EditorUtility.SetDirty(filter);
                restored++;
            }
        }
        if (restored > 0)
        {
            Debug.Log("[BS614 Lightmaps] Restored " + restored + " saved mesh asset reference(s) in " +
                info.manifest.sceneName + " before saving (unresolved=" + unresolved +
                ", pre-existing inline=" + inlineKept + ").");
        }
    }

    static bool BindOne(MapInfo info, out MapCounts counts)
    {
        ResolvedMap resolved = ResolveMap(info);
        Scene scene = resolved.scene;
        bool changed = false;
        Vector4[] offsets = EffectiveOffsets(info.lightmappedRecords);

        LegacyLightmapBinder[] existing = FindBinders(scene);
        LegacyLightmapBinder binder;
        if (existing.Length == 0)
        {
            GameObject go = new GameObject(BinderObjectName);
            binder = go.AddComponent<LegacyLightmapBinder>();
            changed = true;
        }
        else
        {
            binder = existing[0];
        }

        if (binder.lightmapColor != resolved.texture || !SameRenderers(binder.renderers, resolved.renderers) ||
            !SameOffsets(binder.lightmapScaleOffsets, offsets) ||
            binder.sourceManifest != info.manifestFile || !binder.enabled || !binder.gameObject.activeSelf)
            changed = true;

        if (changed)
        {
            binder.lightmapColor = resolved.texture;
            binder.renderers = resolved.renderers;
            binder.lightmapScaleOffsets = offsets;
            binder.sourceManifest = info.manifestFile;
            if (!binder.gameObject.activeSelf) binder.gameObject.SetActive(true);
            if (!binder.enabled) binder.enabled = true;
            EditorUtility.SetDirty(binder);
            EditorUtility.SetDirty(binder.gameObject);
            binder.Apply();
            RestoreSavedMeshReferences(scene, info);
            EditorSceneManager.MarkSceneDirty(scene);
            Require(EditorSceneManager.SaveScene(scene), "Could not save bound scene " + info.manifest.sceneName + ".");
        }
        else
        {
            binder.Apply();
        }
        counts = InspectMap(info, resolved);
        return changed;
    }

    static bool IsBusy()
    {
        if (!EditorApplication.isPlayingOrWillChangePlaymode) return false;
        if (Application.isBatchMode)
            throw new InvalidOperationException("Stop Play mode before changing scenes.");
        EditorUtility.DisplayDialog("Lightmap recovery", "Stop Play mode before changing scenes.", "OK");
        return true;
    }

    static SceneSetup[] CaptureSceneSetup()
    {
        return EditorSceneManager.GetSceneManagerSetup();
    }

    static void RestoreSceneSetup(SceneSetup[] setup)
    {
        if (setup == null || Application.isBatchMode) return;
        try
        {
            EditorSceneManager.RestoreSceneManagerSetup(setup);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[BS614 Lightmaps] Could not restore the previous open-scene setup: " + ex.Message);
        }
    }

    static void Progress(bool interactive, string title, string info, float progress)
    {
        if (interactive) EditorUtility.DisplayProgressBar(title, info, progress);
    }

    // Opens every scene read-only and resolves each recorded renderer by local ID.
    // Makes no scene or importer changes.
    static int ValidateScenes(List<MapInfo> maps, bool interactive)
    {
        int bindersPresent = 0;
        int importersPlain = 0;
        for (int i = 0; i < maps.Count; i++)
        {
            MapInfo info = maps[i];
            Progress(interactive, "Validate legacy lightmaps", info.manifest.sceneName, (float)i / maps.Count);
            ResolvedMap resolved = ResolveMap(info);
            LegacyLightmapBinder[] existing = FindBinders(resolved.scene);
            if (existing.Length == 1) bindersPresent++;
            TextureImporter importer = AssetImporter.GetAtPath(info.texturePath) as TextureImporter;
            Require(importer != null, "Texture importer disappeared: " + info.texturePath);
            if (BlockStrikeLightmapImportFix.IsPlainImport(info.texturePath)) importersPlain++;
        }
        Debug.Log("[BS614 Lightmaps] Preflight detail: " + bindersPresent + "/" + maps.Count +
            " scenes already carry LegacyLightmapBinder; " + importersPlain + "/" + maps.Count +
            " lightmap textures already import as plain Default (sRGB, uncompressed, readable, mipmaps).");
        return bindersPresent;
    }

    static string ValidateCore(bool interactive)
    {
        if (IsBusy()) return null;
        if (interactive && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return null;
        SceneSetup[] setup = CaptureSceneSetup();
        try
        {
            List<MapInfo> maps = LoadMaps();
            ValidateScenes(maps, interactive);
            string message = "Preflight passed: " + maps.Count + " manifests, " + maps.Count + " scenes, " +
                ExpectedLightmappedRendererCount + " renderer bindings (" + ExpectedStaticBatchedCount +
                " statically batched with identity scale/offset, " + ExpectedSingleCount +
                " single with their original m_LightmapTilingOffset), one LightmapFar-0.png per scene.";
            Debug.Log("[BS614 Lightmaps] " + message);
            if (interactive)
                EditorUtility.DisplayDialog("Lightmap preflight passed",
                    message + "\n\nNo scene files or texture-importer settings were changed.", "OK");
            return message;
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            if (interactive)
            {
                EditorUtility.DisplayDialog("Lightmap preflight failed", ex.Message +
                    "\n\nNo binding changes were made.", "OK");
                return null;
            }
            throw;
        }
        finally
        {
            if (interactive) EditorUtility.ClearProgressBar();
            RestoreSceneSetup(setup);
        }
    }

    static string BindCore(bool interactive, bool assumeYes)
    {
        if (IsBusy()) return null;
        if (interactive && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return null;
        SceneSetup[] setup = CaptureSceneSetup();
        Receipt receipt = null;
        bool completed = false;
        try
        {
            List<MapInfo> maps = LoadMaps();
            ValidateScenes(maps, interactive);
            if (interactive && !assumeYes)
            {
                if (!EditorUtility.DisplayDialog("Bind legacy lightmaps",
                    "Preflight passed. This will:\n" +
                    "• add one LegacyLightmapBinder to each of the " + maps.Count + " map scenes;\n" +
                    "• bind " + ExpectedLightmappedRendererCount + " renderers to their original LightmapFar-0.png " +
                    "(identity for " + ExpectedStaticBatchedCount + " batched renderers, original rectangle for " +
                    ExpectedSingleCount + " single renderers);\n" +
                    "• import the " + maps.Count + " lightmap textures as plain (Default) textures;\n" +
                    "• back up all changed scene files and texture .meta files outside Assets.\n\n" +
                    "No light bake is run and geometry is not modified. A Revert command restores the backups. Continue?",
                    "Bind lightmaps", "Cancel")) return null;
            }

            string token = NewToken();
            receipt = CreateBackups(maps, token);
            int importersChanged = SetLightmapImporters(maps);
            int scenesChanged = 0;
            int renderersBound = 0;
            MapCounts totals = new MapCounts();
            for (int i = 0; i < maps.Count; i++)
            {
                MapInfo info = maps[i];
                Progress(interactive, "Bind legacy lightmaps", info.manifest.sceneName, (float)i / maps.Count);
                MapCounts counts;
                if (BindOne(info, out counts)) scenesChanged++;
                totals.Add(counts);
                renderersBound += info.lightmappedRecords.Count;
                if (counts.HasProblems)
                    Debug.LogError("[BS614 Lightmaps] Bind check " + info.manifest.sceneName + ": " + counts.Text());
            }
            if (scenesChanged == 0 && importersChanged == 0)
            {
                Require(!totals.HasProblems, "Lightmap bind check failed: " + totals.Text());
                string createdBackup = receipt.backupRoot;
                RestorePreviousReceipt(receipt);
                try
                {
                    if (Directory.Exists(createdBackup)) Directory.Delete(createdBackup, true);
                }
                catch (Exception cleanup)
                {
                    Debug.LogWarning("[BS614 Lightmaps] Could not remove the unused no-op backup " +
                        createdBackup + ": " + cleanup.Message);
                }
                completed = true;
                string unchanged = "Lightmaps already bound: " + totals.Text() + "; " + maps.Count +
                    " scenes, " + renderersBound +
                    " renderer bindings and texture import settings already match. No files were changed; " +
                    "the previous Revert receipt was preserved.";
                Debug.Log("[BS614 Lightmaps] " + unchanged);
                if (interactive)
                    EditorUtility.DisplayDialog("Lightmaps already bound", unchanged, "OK");
                return unchanged;
            }
            Require(!totals.HasProblems, "Lightmap bind check failed: " + totals.Text());
            receipt.status = "complete";
            WriteReceipt(receipt);
            completed = true;
            string result = "Binding complete: " + totals.Text() + "; " + renderersBound + " renderers in " +
                maps.Count + " scenes; " + importersChanged +
                " texture importers changed to plain Default; " +
                scenesChanged + " scene files changed. Backup: " + receipt.backupRoot;
            Debug.Log("[BS614 Lightmaps] " + result);
            if (interactive)
                EditorUtility.DisplayDialog("Lightmap binding complete",
                    result + "\n\nThe binding is applied in edit mode and when scenes load at runtime. " +
                    "Visual results still need checking in Unity once the shaders sample lights; " +
                    "use Revert if anything looks wrong.", "OK");
            return result;
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            if (receipt != null)
            {
                try
                {
                    RestoreReceipt(receipt);
                    RestorePreviousReceipt(receipt);
                }
                catch (Exception rollback)
                {
                    Debug.LogError("[BS614 Lightmaps] Automatic rollback needs attention. Backups: " +
                        receipt.backupRoot + "\n" + rollback);
                    if (interactive)
                        EditorUtility.DisplayDialog("Lightmap rollback needs attention",
                            ex.Message + "\n\nAutomatic rollback failed. Use the saved backups here:\n" +
                            receipt.backupRoot, "OK");
                }
            }
            if (interactive)
            {
                EditorUtility.DisplayDialog("Lightmap binding stopped",
                    ex.Message + (receipt != null ? "\n\nThe tool attempted to restore its backups." :
                        "\n\nPreflight failed before any file changes."), "OK");
                return null;
            }
            throw;
        }
        finally
        {
            if (interactive) EditorUtility.ClearProgressBar();
            RestoreSceneSetup(setup);
            if (!completed && receipt != null)
                Debug.Log("[BS614 Lightmaps] Failed run backup remains at " + receipt.backupRoot + ".");
        }
    }

    static void RestorePreviousReceipt(Receipt receipt)
    {
        if (receipt != null && !string.IsNullOrEmpty(receipt.previousReceiptBackup) &&
            File.Exists(receipt.previousReceiptBackup))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ReceiptPath));
            File.Copy(receipt.previousReceiptBackup, ReceiptPath, true);
        }
        else if (File.Exists(ReceiptPath))
        {
            File.Delete(ReceiptPath);
        }
    }

    static void RestoreReceipt(Receipt receipt)
    {
        Require(receipt != null && receipt.scenes != null && receipt.scenes.Length == ExpectedMapCount,
            "Invalid lightmap-binding receipt: expected " + ExpectedMapCount + " scenes.");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        foreach (ReceiptEntry entry in receipt.scenes)
        {
            Require(File.Exists(entry.backupScene) && File.Exists(entry.backupSceneMeta) &&
                    File.Exists(entry.backupTextureMeta),
                "Backup is incomplete for " + entry.sceneName + ". Check " + receipt.backupRoot + ".");
            File.Copy(entry.backupScene, ProjectFile(entry.scenePath), true);
            File.Copy(entry.backupSceneMeta, ProjectFile(entry.scenePath + ".meta"), true);
            File.Copy(entry.backupTextureMeta, ProjectFile(entry.texturePath + ".meta"), true);
        }
        foreach (ReceiptEntry entry in receipt.scenes)
        {
            AssetDatabase.ImportAsset(entry.texturePath, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(entry.scenePath, ImportAssetOptions.ForceUpdate);
        }
        AssetDatabase.Refresh();
    }

    static string VerifyBoundCore()
    {
        List<MapInfo> maps = LoadMaps();
        int scenesChecked = 0;
        int identityOffsets = 0;
        int rectOffsets = 0;
        MapCounts totals = new MapCounts();
        var problems = new List<string>();
        foreach (MapInfo info in maps)
        {
            string name = info.manifest.sceneName;
            ResolvedMap resolved = ResolveMap(info);
            LegacyLightmapBinder[] existing = FindBinders(resolved.scene);
            if (existing.Length != 1)
            {
                problems.Add(name + ": expected exactly one LegacyLightmapBinder, found " + existing.Length);
                totals.renderers += info.lightmappedRecords.Count;
                totals.missing += info.lightmappedRecords.Count;
                continue;
            }
            LegacyLightmapBinder binder = existing[0];
            if (!binder.gameObject.activeSelf) problems.Add(name + ": binder object is inactive.");
            if (!binder.enabled) problems.Add(name + ": binder component is disabled.");
            if (binder.gameObject.name != BinderObjectName)
                problems.Add(name + ": binder object is named '" + binder.gameObject.name +
                    "', expected " + BinderObjectName + ".");
            if (binder.lightmapColor != resolved.texture)
                problems.Add(name + ": binder lightmapColor is not " + info.texturePath + ".");
            if (binder.sourceManifest != info.manifestFile)
                problems.Add(name + ": binder sourceManifest is '" + binder.sourceManifest +
                    "', expected " + info.manifestFile + ".");
            int count = info.lightmappedRecords.Count;
            if (binder.renderers == null || binder.renderers.Length != count ||
                binder.lightmapScaleOffsets == null || binder.lightmapScaleOffsets.Length != count)
            {
                problems.Add(name + ": binder lists " +
                    (binder.renderers == null ? 0 : binder.renderers.Length) + " renderers / " +
                    (binder.lightmapScaleOffsets == null ? 0 : binder.lightmapScaleOffsets.Length) +
                    " scale/offsets, manifest lists " + count + ".");
                totals.renderers += count;
                totals.missing += count;
                continue;
            }
            for (int i = 0; i < count; i++)
            {
                Record record = info.lightmappedRecords[i];
                if (binder.renderers[i] != resolved.renderers[i])
                    problems.Add(name + ": binder renderer " + i + " is not manifest renderer " +
                        record.rendererId + ".");
                else if (LocalId(binder.renderers[i]) != record.rendererId)
                    problems.Add(name + ": binder renderer " + i + " local ID mismatch.");
                if (!Close(binder.lightmapScaleOffsets[i], V4(record.lightmapScaleOffset)))
                    problems.Add(name + "/" + record.objectName +
                        ": binder scale/offset differs from the manifest.");
            }

            binder.Apply();

            LightmapData[] data = LightmapSettings.lightmaps;
            if (data == null || data.Length != 1 || data[0] == null ||
                data[0].lightmapColor != resolved.texture)
                problems.Add(name + ": LightmapSettings.lightmaps does not hold " +
                    info.texturePath + " after Apply().");
            if (LightmapSettings.lightmapsMode != LightmapsMode.NonDirectional)
                problems.Add(name + ": LightmapSettings.lightmapsMode is not NonDirectional after Apply().");

            MapCounts counts = InspectMap(info, resolved);
            totals.Add(counts);
            if (counts.HasProblems)
                Debug.LogError("[BS614 Lightmaps] Verify " + name + ": " + counts.Text());
            for (int i = 0; i < count; i++)
            {
                Renderer renderer = resolved.renderers[i];
                if (IsIdentity(renderer.lightmapScaleOffset)) identityOffsets++;
                else rectOffsets++;
            }
            scenesChecked++;
        }
        Require(totals.renderers == ExpectedLightmappedRendererCount,
            "Verify failed: expected " + ExpectedLightmappedRendererCount +
            " manifest renderers, found " + totals.renderers + ".");
        bool ok = scenesChecked == maps.Count && !totals.HasProblems && problems.Count == 0;
        if (!ok)
        {
            Debug.LogError("[BS614 Lightmaps] Verify failed: " + totals.Text() +
                "; problems=" + problems.Count);
            foreach (string problem in problems) Debug.LogError("[BS614 Lightmaps] Verify problem: " + problem);
            Require(false, "Verify failed: " + totals.Text() + " | " +
                (problems.Count == 0 ? "counter mismatch" : string.Join("; ", problems.ToArray())));
        }
        string summary = "Verify passed: " + scenesChecked + "/" + maps.Count + " scenes, " +
            totals.Text() + " (" + identityOffsets + " identity, " + rectOffsets +
            " original rectangle); LightmapSettings holds one texture per scene; importers are plain Default.";
        Debug.Log("[BS614 Lightmaps] " + summary);
        return summary;
    }

    static string RevertCore(bool interactive, bool assumeYes)
    {
        if (IsBusy()) return null;
        if (interactive && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return null;
        if (!File.Exists(ReceiptPath))
        {
            if (interactive)
                EditorUtility.DisplayDialog("Lightmap recovery", "No lightmap-binding receipt found.", "OK");
            else
                throw new InvalidOperationException("No lightmap-binding receipt found at " + ReceiptPath + ".");
            return null;
        }
        if (interactive && !assumeYes)
        {
            if (!EditorUtility.DisplayDialog("Revert lightmap binding",
                "Restore all " + ExpectedMapCount + " map scenes and texture importer settings from the previous binding backup?\n\n" +
                "Later edits to those scenes and lightmap .meta files will be discarded. Backups are kept on disk.",
                "Revert", "Cancel")) return null;
        }
        SceneSetup[] setup = CaptureSceneSetup();
        try
        {
            Receipt receipt = JsonUtility.FromJson<Receipt>(File.ReadAllText(ReceiptPath));
            RestoreReceipt(receipt);
            RestorePreviousReceipt(receipt);
            string result = "Reverted last lightmap binding from " + receipt.backupRoot +
                ": " + receipt.scenes.Length + " scenes and their texture importer settings restored.";
            Debug.Log("[BS614 Lightmaps] " + result);
            if (interactive)
                EditorUtility.DisplayDialog("Lightmap binding reverted", result, "OK");
            return result;
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            if (interactive)
            {
                EditorUtility.DisplayDialog("Lightmap revert failed", ex.Message +
                    "\n\nBackups have not been deleted.", "OK");
                return null;
            }
            throw;
        }
        finally
        {
            RestoreSceneSetup(setup);
        }
    }

    [MenuItem("Tools/Block Strike Recovery/Validate ALL legacy lightmaps")]
    public static void ValidateAll()
    {
        ValidateCore(true);
    }

    [MenuItem("Tools/Block Strike Recovery/Bind ALL legacy lightmaps")]
    public static void BindAll()
    {
        BindCore(true, false);
    }

    [MenuItem("Tools/Block Strike Recovery/Revert last legacy lightmap binding")]
    public static void RevertLast()
    {
        RevertCore(true, false);
    }

    // ---- Batch-mode entry points (-batchmode -executeMethod ...) ----------------------

    public static void ValidateBatch()
    {
        ValidateCore(false);
    }

    public static void BindBatch()
    {
        BindCore(false, true);
    }

    public static void VerifyBoundBatch()
    {
        VerifyBoundCore();
    }

    public static void RevertBatch()
    {
        RevertCore(false, true);
    }

    static string Sha256(string path)
    {
        using (SHA256 sha = SHA256.Create())
        using (FileStream stream = File.OpenRead(path))
        {
            byte[] hash = sha.ComputeHash(stream);
            var builder = new StringBuilder(hash.Length * 2);
            foreach (byte value in hash) builder.Append(value.ToString("x2"));
            return builder.ToString();
        }
    }

    static Dictionary<string, string> SnapshotFiles(List<MapInfo> maps)
    {
        var snapshot = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (MapInfo info in maps)
        {
            string[] files = { info.manifest.scenePath, info.manifest.scenePath + ".meta", info.texturePath + ".meta" };
            foreach (string file in files)
                snapshot[file] = Sha256(ProjectFile(file));
        }
        return snapshot;
    }

    // One-command integration test for a throwaway copy of the project:
    // validate -> bind -> verify edit-mode state -> revert -> compare file hashes.
    public static void SelfTestBatch()
    {
        List<MapInfo> maps = LoadMaps();
        Dictionary<string, string> before = SnapshotFiles(maps);
        Debug.Log("[BS614 Lightmaps][SELFTEST] snapshot: " + before.Count + " files (scenes, scene metas, lightmap metas)");

        string validate = ValidateCore(false);
        Debug.Log("[BS614 Lightmaps][SELFTEST] validate: " + validate);

        string bind = BindCore(false, true);
        Debug.Log("[BS614 Lightmaps][SELFTEST] bind: " + bind);

        Dictionary<string, string> bound = SnapshotFiles(maps);
        int changedScenes = 0;
        int changedMetas = 0;
        foreach (KeyValuePair<string, string> pair in before)
        {
            if (bound[pair.Key] == pair.Value) continue;
            if (pair.Key.EndsWith(".unity", StringComparison.Ordinal)) changedScenes++;
            else changedMetas++;
        }
        Require(changedScenes == ExpectedMapCount,
            "SELFTEST: expected " + ExpectedMapCount + " changed scene files after bind, found " + changedScenes + ".");
        Require(changedMetas == ExpectedMapCount,
            "SELFTEST: expected " + ExpectedMapCount + " changed lightmap .meta files after bind, found " + changedMetas + ".");
        Require(File.Exists(ReceiptPath), "SELFTEST: receipt was not written.");
        Debug.Log("[BS614 Lightmaps][SELFTEST] bound state: " + changedScenes + " scene files changed, " +
            changedMetas + " lightmap metas changed, receipt " + ReceiptPath + " present");

        string verify = VerifyBoundCore();
        Debug.Log("[BS614 Lightmaps][SELFTEST] verify: " + verify);

        // Second run must be a no-op and keep the previous receipt.
        string again = BindCore(false, true);
        Require(again.StartsWith("Lightmaps already bound", StringComparison.Ordinal),
            "SELFTEST: second bind was not a no-op: " + again);
        Debug.Log("[BS614 Lightmaps][SELFTEST] second bind: " + again);

        string revert = RevertCore(false, true);
        Debug.Log("[BS614 Lightmaps][SELFTEST] revert: " + revert);

        int mismatched = 0;
        foreach (KeyValuePair<string, string> pair in before)
        {
            if (Sha256(ProjectFile(pair.Key)) != pair.Value)
            {
                mismatched++;
                Debug.LogError("[BS614 Lightmaps][SELFTEST] file differs after revert: " + pair.Key);
            }
        }
        Require(mismatched == 0, "SELFTEST: " + mismatched + " files differ after revert.");
        Require(!File.Exists(ReceiptPath), "SELFTEST: receipt still present after revert.");

        string restored = ValidateCore(false);
        Debug.Log("[BS614 Lightmaps][SELFTEST] post-revert validate: " + restored);
        Debug.Log("[BS614 Lightmaps][SELFTEST] PASS: " + maps.Count + " scenes, " +
            before.Count + " files byte-identical after revert.");
    }
}
