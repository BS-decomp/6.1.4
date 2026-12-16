// Editor-only static-geometry recovery for the Block Strike 6.1.4 export under Unity 2021.3.
// Port of the 3.7.0 / Unity 5.6 BlockStrikeGeometryRecovery.cs editor tool.
// Does not add or replace runtime components, scripts, cameras, events or plugins.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

public static class BlockStrikeGeometryRecovery
{
    const string DataFolder = "Assets/Editor/BlockStrikeRecovery/MapGeometry";
    const string Prefix = "BS614_Recovered_";
    const string RecoveryFolder = "RecoveryBackups/MapGeometry";

    [Serializable]
    public class Manifest
    {
        public int version;
        public string sceneName, scenePath, originalScenePath;
        public Record[] renderers;
    }

    [Serializable]
    public class Record
    {
        public int rendererId, filterId, transformId, vertexCount, subMeshCount;
        public int batchRootId, lightmapIndex;
        public string objectName, meshGuid, indexHash, positionHash;
        public int[] subsets;
        public float[] lightmapScaleOffset, localPosition, localRotation, localScale;
    }

    [Serializable]
    public class ReceiptEntry
    {
        public string manifestFile, sceneName, scenePath, backupScene, backupMeta, assetFolder;
        public int renderers;
        public bool skipped;
        public string skipReason;
    }

    [Serializable]
    public class Receipt
    {
        public string token, backupRoot, assetRoot;
        public ReceiptEntry[] scenes;
    }

    class Pending
    {
        public Record record;
        public MeshFilter filter;
        public MeshRenderer renderer;
        public Mesh mesh;
    }

    static string ProjectRoot { get { return Directory.GetParent(Application.dataPath).FullName; } }
    static string ReceiptPath { get { return Path.Combine(ProjectRoot, RecoveryFolder + "/last.json"); } }

    static string ProjectFile(string path)
    {
        if (Path.IsPathRooted(path)) return path;
        return Path.Combine(ProjectRoot, path);
    }

    static void Require(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }

    static bool Interactive { get { return !Application.isBatchMode; } }

    static void Notify(string title, string message)
    {
        if (Interactive) EditorUtility.DisplayDialog(title, message, "OK");
        else Debug.Log("[BS614 Recovery] " + title + ": " + message.Replace("\n", " "));
    }

    static long LocalId(Object obj)
    {
        string guid;
        long localId;
        if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(obj, out guid, out localId) && localId != 0)
            return localId;
        var serialized = new SerializedObject(obj);
        var mode = typeof(SerializedObject).GetProperty("inspectorMode", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Require(mode != null, "This editor does not expose serialized local IDs.");
        mode.SetValue(serialized, Enum.ToObject(mode.PropertyType, 1), null);
        var property = serialized.FindProperty("m_LocalIdentfierInFile"); // Unity's spelling
        if (property == null) property = serialized.FindProperty("m_LocalIdentifierInFile");
        Require(property != null, "Cannot read local ID for " + obj.name);
        return property.longValue;
    }

    static Vector3 V3(float[] v) { return new Vector3(v[0], v[1], v[2]); }
    static Vector4 V4(float[] v) { return new Vector4(v[0], v[1], v[2], v[3]); }
    static bool Finite(float v) { return !float.IsNaN(v) && !float.IsInfinity(v); }

    static T Get<T>(Dictionary<long, Object> objects, long id) where T : Object
    {
        Object obj;
        Require(objects.TryGetValue(id, out obj) && obj is T,
            "Missing/wrong imported component ID " + id + " (" + typeof(T).Name + "). No guessing by name.");
        return (T)obj;
    }

    static Dictionary<long, Object> IndexScene(UnityEngine.SceneManagement.Scene scene, Manifest manifest)
    {
        var wanted = new HashSet<long>();
        foreach (Record record in manifest.renderers)
        {
            wanted.Add(record.rendererId);
            wanted.Add(record.filterId);
            wanted.Add(record.transformId);
        }
        var result = new Dictionary<long, Object>();
        // Unrelated prefab-instance components may have generated IDs. Only the
        // exact original IDs requested by the manifest are mandatory.
        foreach (GameObject root in scene.GetRootGameObjects())
        foreach (Transform tr in root.GetComponentsInChildren<Transform>(true))
        {
            Consider(result, wanted, tr);
            var filter = tr.GetComponent<MeshFilter>();
            var renderer = tr.GetComponent<MeshRenderer>();
            if (filter != null) Consider(result, wanted, filter);
            if (renderer != null) Consider(result, wanted, renderer);
        }
        return result;
    }

    static void Consider(Dictionary<long, Object> objects, HashSet<long> wanted, Object obj)
    {
        long id = LocalId(obj);
        if (!wanted.Contains(id)) return;
        Require(id != 0 && !objects.ContainsKey(id), "Invalid/duplicate local ID for " + obj.name);
        objects.Add(id, obj);
    }

    // Unity 2021 ignores the legacy Unity 4 m_SubsetIndices field and may not even
    // serialize it anymore. Clearing is therefore best-effort: every field that
    // exists is reset, and a scene where none of them exist is left alone.
    static void ClearBatchFields(MeshRenderer renderer)
    {
        var serialized = new SerializedObject(renderer);
        var batch = serialized.FindProperty("m_StaticBatchInfo");
        var subsets = serialized.FindProperty("m_SubsetIndices");
        var batchRoot = serialized.FindProperty("m_StaticBatchRoot");
        bool changed = false;
        if (batch != null)
        {
            var first = batch.FindPropertyRelative("firstSubMesh");
            var count = batch.FindPropertyRelative("subMeshCount");
            if (first != null) { first.intValue = 0; changed = true; }
            if (count != null) { count.intValue = 0; changed = true; }
        }
        if (subsets != null && subsets.isArray)
        {
            subsets.ClearArray();
            changed = true;
        }
        if (batchRoot != null && batchRoot.objectReferenceValue != null)
        {
            batchRoot.objectReferenceValue = null;
            changed = true;
        }
        if (changed) serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    static string HashIndices(List<int[]> submeshes)
    {
        using (var stream = new MemoryStream())
        using (var writer = new BinaryWriter(stream))
        {
            foreach (int[] indices in submeshes)
            foreach (int index in indices)
                writer.Write(index);
            writer.Flush();
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(stream.ToArray())).Replace("-", "").ToLowerInvariant();
        }
    }

    static string HashPositions(Vector3[] vertices)
    {
        using (var stream = new MemoryStream())
        using (var writer = new BinaryWriter(stream))
        {
            foreach (Vector3 v in vertices)
            {
                writer.Write(v.x); writer.Write(v.y); writer.Write(v.z);
            }
            writer.Flush();
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(stream.ToArray())).Replace("-", "").ToLowerInvariant();
        }
    }

    static List<T> Select<T>(IList<T> source, List<int> used, int vertexCount, string label)
    {
        var output = new List<T>();
        if (source == null || source.Count == 0) return output;
        Require(source.Count == vertexCount, "Unexpected " + label + " array length.");
        output.Capacity = used.Count;
        for (int i = 0; i < used.Count; i++) output.Add(source[used[i]]);
        return output;
    }

    static bool ValidateIdentity(Dictionary<long, Object> objects, Record record,
        out MeshRenderer renderer, out MeshFilter filter, out Transform tr)
    {
        renderer = Get<MeshRenderer>(objects, record.rendererId);
        filter = Get<MeshFilter>(objects, record.filterId);
        tr = Get<Transform>(objects, record.transformId);
        Require(renderer.gameObject == filter.gameObject && tr.gameObject == renderer.gameObject,
            "Static geometry components are on different objects: " + record.objectName);
        Require(tr.name == record.objectName, "Object name differs from the original export: ID " + record.transformId);
        Require((tr.localPosition - V3(record.localPosition)).sqrMagnitude < 1e-8f,
            "Object position was edited: " + tr.name);
        Require((tr.localScale - V3(record.localScale)).sqrMagnitude < 1e-8f,
            "Object scale was edited: " + tr.name);
        var q = record.localRotation;
        Require(Quaternion.Angle(tr.localRotation, new Quaternion(q[0], q[1], q[2], q[3])) < 0.05f,
            "Object rotation was edited: " + tr.name);
        return IsRecoveredMesh(filter.sharedMesh);
    }

    enum SceneRepairState { NotRepaired, Repaired, Partial, Unknown }

    // Runtime editor scripts can swap filter.sharedMesh for an in-memory "_Atlas"
    // clone, so the live reference cannot prove what the saved scene contains.
    // Read the saved MeshFilter blocks instead and match the exact recovered
    // Renderer-<id>.asset for this scene.
    static SceneRepairState ReadRepairState(string scenePath, Manifest manifest)
    {
        string text;
        try { text = File.ReadAllText(ProjectFile(scenePath)); }
        catch { return SceneRepairState.Unknown; }
        var filters = new Dictionary<long, string>();
        foreach (Match m in Regex.Matches(text, @"(?ms)^--- !u!33 &(\d+)\r?\n(.*?)(?=^--- !u!|\Z)"))
            filters[long.Parse(m.Groups[1].Value)] = m.Groups[2].Value;
        if (filters.Count == 0) return SceneRepairState.Unknown;

        string safe = SafeName(manifest.sceneName);
        int repaired = 0;
        foreach (Record record in manifest.renderers)
        {
            string body;
            if (!filters.TryGetValue(record.filterId, out body)) return SceneRepairState.Unknown;
            var reference = Regex.Match(body, @"m_Mesh: \{fileID: 4300000, guid: ([0-9a-f]{32}), type: 2\}");
            if (!reference.Success) continue;
            string path = AssetDatabase.GUIDToAssetPath(reference.Groups[1].Value);
            if (path.StartsWith("Assets/RecoveredGeometry/MapGeometry-", StringComparison.Ordinal) &&
                path.EndsWith("/" + safe + "/Renderer-" + record.rendererId + ".asset", StringComparison.Ordinal))
                repaired++;
        }
        if (repaired == manifest.renderers.Length) return SceneRepairState.Repaired;
        if (repaired == 0) return SceneRepairState.NotRepaired;
        return SceneRepairState.Partial;
    }

    // Fallback for a scene file this tool cannot read as YAML.
    static bool IsRecoveredMesh(Mesh mesh)
    {
        if (mesh == null) return false;
        string path = AssetDatabase.GetAssetPath(mesh);
        return path.StartsWith("Assets/RecoveredGeometry/MapGeometry-", StringComparison.Ordinal);
    }

    static bool PositionDataMatches(Mesh source, Record record)
    {
        if (source == null) return false;
        return source.vertexCount == record.vertexCount &&
               source.subMeshCount == record.subMeshCount &&
               HashPositions(source.vertices) == record.positionHash;
    }

    static Mesh ResolveSourceMesh(MeshFilter filter, Record record, string sceneName)
    {
        // Prefer the immutable mesh asset named by the original export. Unity's
        // editor can expose a regenerated static-batch mesh through sharedMesh,
        // especially after a scene was repaired and later reverted.
        string manifestPath = AssetDatabase.GUIDToAssetPath(record.meshGuid);
        Mesh manifestMesh = null;
        if (manifestPath.Length > 0)
            manifestMesh = AssetDatabase.LoadAssetAtPath<Mesh>(manifestPath);
        if (PositionDataMatches(manifestMesh, record)) return manifestMesh;
        if (manifestMesh != null)
            Debug.LogWarning("[BS614 Recovery] " + sceneName + "/" + filter.name +
                ": manifest mesh asset no longer has the original content; checking the scene mesh instead.");

        Mesh sceneMesh = filter.sharedMesh;
        Require(sceneMesh != null, "Missing source mesh: " + filter.name);
        string scenePath = AssetDatabase.GetAssetPath(sceneMesh);
        string sceneGuid = AssetDatabase.AssetPathToGUID(scenePath);
        if (sceneGuid != record.meshGuid)
            Debug.LogWarning("[BS614 Recovery] " + sceneName + "/" + filter.name +
                ": scene mesh GUID changed from " + record.meshGuid + " to " + sceneGuid +
                "; exact triangle/index checks will decide.");
        return sceneMesh;
    }

    static Mesh Split(Mesh source, Transform tr, Record record)
    {
        Require(source.vertexCount == record.vertexCount && source.subMeshCount == record.subMeshCount,
            "Imported mesh layout differs from export: " + tr.name +
            " (expected " + record.vertexCount + " vertices/" + record.subMeshCount +
            " submeshes, got " + source.vertexCount + "/" + source.subMeshCount + ")");
        Vector3[] sourceVertices = source.vertices;
        Require(HashPositions(sourceVertices) == record.positionHash,
            "Imported vertex positions differ from the original export: " + tr.name);
        Require(source.blendShapeCount == 0,
            "Blend-shape geometry is not supported by this static repair: " + tr.name);

        var original = new List<int[]>();
        foreach (int subset in record.subsets)
        {
            Require(subset >= 0 && subset < source.subMeshCount && source.GetTopology(subset) == MeshTopology.Triangles,
                "Invalid source subset: " + tr.name);
            original.Add(source.GetTriangles(subset));
        }
        Require(HashIndices(original) == record.indexHash,
            "Imported triangle data differs from original export: " + tr.name);

        var used = new List<int>();
        var remap = new Dictionary<int, int>();
        var triangles = new List<int[]>();
        foreach (int[] indices in original)
        {
            var rebuilt = new int[indices.Length];
            for (int j = 0; j < indices.Length; j++)
            {
                int old = indices[j], mapped;
                Require(old >= 0 && old < source.vertexCount, "Index outside vertex buffer: " + tr.name);
                if (!remap.TryGetValue(old, out mapped))
                {
                    mapped = used.Count;
                    remap.Add(old, mapped);
                    used.Add(old);
                }
                rebuilt[j] = mapped;
            }
            triangles.Add(rebuilt);
        }
        Require(used.Count > 0, "Empty recovered mesh: " + tr.name);
        Require(record.batchRootId == 0, "Non-world batch root requires a different conversion: " + tr.name);

        Matrix4x4 toLocal = tr.worldToLocalMatrix;
        Require(Finite(toLocal.determinant) && Mathf.Abs(toLocal.determinant) > 1e-10f,
            "Singular transform: " + tr.name);
        List<Vector3> vertices = Select(sourceVertices, used, source.vertexCount, "vertices");
        for (int i = 0; i < vertices.Count; i++)
        {
            Vector3 world = vertices[i];
            Vector3 local = toLocal.MultiplyPoint3x4(world);
            vertices[i] = local;
            Vector3 roundtrip = tr.localToWorldMatrix.MultiplyPoint3x4(local);
            Require(Finite(local.x) && Finite(local.y) && Finite(local.z) &&
                    (roundtrip - world).sqrMagnitude < 0.0001f,
                "World/local roundtrip failed: " + tr.name);
        }

        List<Vector3> normals = Select(source.normals, used, source.vertexCount, "normals");
        Matrix4x4 normalMatrix = toLocal.inverse.transpose;
        for (int i = 0; i < normals.Count; i++) normals[i] = normalMatrix.MultiplyVector(normals[i]).normalized;
        List<Vector4> tangents = Select(source.tangents, used, source.vertexCount, "tangents");
        float sign = toLocal.determinant < 0 ? -1f : 1f;
        for (int i = 0; i < tangents.Count; i++)
        {
            Vector3 xyz = toLocal.MultiplyVector(new Vector3(tangents[i].x, tangents[i].y, tangents[i].z)).normalized;
            tangents[i] = new Vector4(xyz.x, xyz.y, xyz.z, tangents[i].w * sign);
        }
        List<Color32> colors = Select(source.colors32, used, source.vertexCount, "colors32");

        // All eight UV channels are carried over with their original dimension.
        // The legacy "UV2" is channel index 1.
        var uvData = new List<Vector4>[8];
        var uvDimension = new int[8];
        for (int channel = 0; channel < 8; channel++)
        {
            var raw = new List<Vector4>();
            source.GetUVs(channel, raw);
            if (raw.Count == 0) continue;
            Require(raw.Count == source.vertexCount,
                "Unexpected UV" + (channel + 1) + " array length: " + tr.name);
            uvData[channel] = Select(raw, used, source.vertexCount, "UV" + (channel + 1));
            uvDimension[channel] = source.GetVertexAttributeDimension(
                (VertexAttribute)((int)VertexAttribute.TexCoord0 + channel));
        }

        if (record.lightmapIndex < 254)
        {
            Require(uvData[1] != null && uvData[1].Count == vertices.Count,
                "Missing baked lightmap coordinates: " + tr.name);
            Vector4 st = V4(record.lightmapScaleOffset);
            foreach (Vector4 uv in uvData[1])
                Require(uv.x >= st.z - 0.002f && uv.x <= st.z + st.x + 0.002f &&
                        uv.y >= st.w - 0.002f && uv.y <= st.w + st.y + 0.002f,
                    "Imported UV2 is not the expected baked atlas data: " + tr.name);
        }

        // Bone channels are inert on a MeshRenderer, but are carried over if a
        // combined mesh happens to contain them.
        List<BoneWeight> boneWeights = Select(source.boneWeights, used, source.vertexCount, "boneWeights");
        Matrix4x4[] bindposes = source.bindposes;
        Require(boneWeights.Count == 0 || bindposes.Length > 0,
            "Bone weights without bind poses: " + tr.name);

        var mesh = new Mesh();
        try
        {
            mesh.name = Prefix + record.rendererId + "_" + record.objectName;
            if (used.Count > 65535)
            {
                Debug.Log("[BS614 Recovery] " + tr.name + ": " + used.Count +
                    " vertices; using 32-bit index buffer.");
                mesh.indexFormat = IndexFormat.UInt32;
            }
            else
            {
                mesh.indexFormat = IndexFormat.UInt16;
            }
            mesh.SetVertices(vertices);
            if (normals.Count > 0) mesh.SetNormals(normals);
            if (tangents.Count > 0) mesh.SetTangents(tangents);
            if (colors.Count > 0) mesh.SetColors(colors);
            for (int channel = 0; channel < 8; channel++)
            {
                if (uvData[channel] == null) continue;
                int dimension = uvDimension[channel];
                if (dimension == 2)
                {
                    var list = new List<Vector2>(uvData[channel].Count);
                    foreach (Vector4 v in uvData[channel]) list.Add(new Vector2(v.x, v.y));
                    mesh.SetUVs(channel, list);
                }
                else if (dimension == 3)
                {
                    var list = new List<Vector3>(uvData[channel].Count);
                    foreach (Vector4 v in uvData[channel]) list.Add(new Vector3(v.x, v.y, v.z));
                    mesh.SetUVs(channel, list);
                }
                else
                {
                    mesh.SetUVs(channel, uvData[channel]);
                }
            }
            if (boneWeights.Count > 0)
            {
                mesh.boneWeights = boneWeights.ToArray();
                mesh.bindposes = bindposes;
            }
            mesh.subMeshCount = triangles.Count;
            for (int i = 0; i < triangles.Count; i++) mesh.SetTriangles(triangles[i], i);
            mesh.RecalculateBounds();
            return mesh;
        }
        catch
        {
            Object.DestroyImmediate(mesh);
            throw;
        }
    }

    // Creating the folder through AssetDatabase avoids a full AssetDatabase.Refresh(),
    // which makes imported game scripts run their font/atlas editor callbacks and
    // floods the console with NullReferenceExceptions during a batch repair.
    static void EnsureAssetFolder(string path)
    {
        Require(path.StartsWith("Assets/", StringComparison.Ordinal),
            "Recovered mesh folder must be inside Assets: " + path);
        string current = "Assets";
        foreach (string part in path.Substring("Assets/".Length).Split('/'))
        {
            Require(part.Length > 0, "Invalid recovered mesh folder: " + path);
            string next = current + "/" + part;
            if (!AssetDatabase.IsValidFolder(next))
            {
                string guid = AssetDatabase.CreateFolder(current, part);
                Require(!string.IsNullOrEmpty(guid), "Could not create asset folder: " + next);
            }
            current = next;
        }
    }

    static string SafeName(string value)
    {
        var chars = value.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            char c = chars[i];
            bool ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') ||
                      (c >= '0' && c <= '9') || c == ' ' || c == '_' || c == '-' || c == '.';
            if (!ok) chars[i] = '_';
        }
        return new string(chars);
    }

    static Manifest LoadManifest(string path)
    {
        var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(path));
        Require(manifest != null && manifest.version == 1 && manifest.sceneName != null && manifest.renderers != null,
            "Invalid geometry manifest: " + path);
        Require(!string.IsNullOrEmpty(manifest.scenePath) || !string.IsNullOrEmpty(manifest.originalScenePath),
            "Manifest has no scene path: " + path);
        foreach (Record record in manifest.renderers)
        {
            Require(record != null && record.objectName != null && record.meshGuid != null &&
                    record.subsets != null && record.subsets.Length > 0 &&
                    record.lightmapScaleOffset != null && record.lightmapScaleOffset.Length == 4 &&
                    record.localPosition != null && record.localPosition.Length == 3 &&
                    record.localRotation != null && record.localRotation.Length == 4 &&
                    record.localScale != null && record.localScale.Length == 3,
                "Incomplete renderer record in manifest: " + path);
        }
        return manifest;
    }

    static string SceneFile(Manifest manifest)
    {
        if (!string.IsNullOrEmpty(manifest.scenePath) && File.Exists(ProjectFile(manifest.scenePath)))
            return manifest.scenePath;
        if (!string.IsNullOrEmpty(manifest.originalScenePath) && File.Exists(ProjectFile(manifest.originalScenePath)))
            return manifest.originalScenePath;
        throw new InvalidOperationException("Scene not found: " + manifest.sceneName);
    }

    static ReceiptEntry Skipped(Manifest manifest, string manifestFile, string reason)
    {
        return new ReceiptEntry
        {
            manifestFile = manifestFile,
            sceneName = manifest.sceneName,
            scenePath = manifest.scenePath,
            backupScene = "", backupMeta = "", assetFolder = "",
            renderers = 0, skipped = true, skipReason = reason
        };
    }

    static ReceiptEntry RepairOne(Manifest manifest, string manifestFile,
        string token, string assetRoot, string backupRoot)
    {
        if (manifest.renderers.Length == 0)
            return Skipped(manifest, manifestFile, "no static-batched renderers");

        string scenePath = SceneFile(manifest);
        SceneRepairState state = ReadRepairState(scenePath, manifest);
        if (state == SceneRepairState.Repaired)
        {
            Debug.Log("[BS614 Recovery] " + manifest.sceneName + " is already repaired; leaving it unchanged.");
            return Skipped(manifest, manifestFile, "already repaired");
        }
        Require(state != SceneRepairState.Partial,
            manifest.sceneName + " is only partially repaired. Restore its backup before applying this tool.");
        string safe = SafeName(manifest.sceneName);
        string sceneBackup = Path.Combine(backupRoot, safe + ".unity");
        string metaBackup = Path.Combine(backupRoot, safe + ".unity.meta");
        string assetFolder = assetRoot + "/" + safe;
        var pending = new List<Pending>();
        bool sceneTouched = false;
        bool assetsCreated = false;
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        try
        {
            var objects = IndexScene(scene, manifest);
            if (state == SceneRepairState.Unknown)
            {
                // The saved scene was not readable as YAML: fall back to live objects.
                int already = 0;
                foreach (Record record in manifest.renderers)
                {
                    MeshRenderer renderer; MeshFilter filter; Transform tr;
                    if (ValidateIdentity(objects, record, out renderer, out filter, out tr)) already++;
                }
                if (already == manifest.renderers.Length)
                {
                    Debug.Log("[BS614 Recovery] " + manifest.sceneName + " is already repaired; leaving it unchanged.");
                    return Skipped(manifest, manifestFile, "already repaired");
                }
                Require(already == 0,
                    manifest.sceneName + " is only partially repaired. Restore its backup before applying this tool.");
            }

            foreach (Record record in manifest.renderers)
            {
                MeshRenderer renderer; MeshFilter filter; Transform tr;
                ValidateIdentity(objects, record, out renderer, out filter, out tr);
                Mesh sourceMesh = ResolveSourceMesh(filter, record, manifest.sceneName);
                Require(renderer.sharedMaterials.Length == record.subsets.Length,
                    "Material count differs: " + tr.name);
                Require(!string.IsNullOrEmpty(AssetDatabase.GetAssetPath(sourceMesh)),
                    "Source mesh is not a persistent asset: " + tr.name);
                pending.Add(new Pending
                {
                    record = record,
                    filter = filter,
                    renderer = renderer,
                    mesh = Split(sourceMesh, tr, record)
                });
            }

            // Every source check and in-memory mesh conversion succeeded. Only now write.
            Directory.CreateDirectory(backupRoot);
            Require(File.Exists(ProjectFile(scenePath + ".meta")),
                "Scene meta file is missing: " + scenePath + ".meta");
            File.Copy(ProjectFile(scenePath), sceneBackup, false);
            File.Copy(ProjectFile(scenePath + ".meta"), metaBackup, false);
            EnsureAssetFolder(assetFolder);
            assetsCreated = true;
            // Adding all meshes in one asset-editing batch keeps the import (and the
            // editor callbacks of the recovered game scripts) to a single pass.
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (Pending item in pending)
                    AssetDatabase.CreateAsset(item.mesh, assetFolder + "/Renderer-" + item.record.rendererId + ".asset");
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            AssetDatabase.SaveAssets();

            sceneTouched = true;
            foreach (Pending item in pending)
            {
                ClearBatchFields(item.renderer);
                item.filter.sharedMesh = item.mesh;
                if (item.record.lightmapIndex < 254)
                    item.renderer.lightmapScaleOffset = new Vector4(1, 1, 0, 0);
                EditorUtility.SetDirty(item.filter);
                EditorUtility.SetDirty(item.renderer);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            Require(EditorSceneManager.SaveScene(scene), "Could not save repaired scene: " + manifest.sceneName);
            return new ReceiptEntry
            {
                manifestFile = manifestFile,
                sceneName = manifest.sceneName,
                scenePath = scenePath,
                backupScene = sceneBackup,
                backupMeta = metaBackup,
                assetFolder = assetFolder,
                renderers = pending.Count,
                skipped = false,
                skipReason = ""
            };
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            try
            {
                if (sceneTouched && File.Exists(sceneBackup) && File.Exists(metaBackup))
                    RestoreFiles(scenePath, sceneBackup, metaBackup, true);
                if (assetsCreated && AssetDatabase.IsValidFolder(assetFolder))
                    AssetDatabase.DeleteAsset(assetFolder);
            }
            catch (Exception rollback)
            {
                Debug.LogError("[BS614 Recovery] Rollback needs attention for " + manifest.sceneName +
                    ". Backup: " + sceneBackup + "\n" + rollback);
            }
            throw new InvalidOperationException(manifest.sceneName + ": " + ex.Message, ex);
        }
        finally
        {
            foreach (Pending item in pending)
                if (item.mesh != null && !AssetDatabase.Contains(item.mesh))
                    Object.DestroyImmediate(item.mesh);
        }
    }

    static void RestoreFiles(string scenePath, string backupScene, string backupMeta, bool reopen)
    {
        Require(File.Exists(backupScene) && File.Exists(backupMeta), "Backup is incomplete: " + scenePath);
        // The caller explicitly agreed to save/discard current scene changes where applicable.
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        File.Copy(backupScene, ProjectFile(scenePath), true);
        File.Copy(backupMeta, ProjectFile(scenePath + ".meta"), true);
        AssetDatabase.ImportAsset(scenePath, ImportAssetOptions.ForceUpdate);
        if (reopen) EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
    }

    static void RepairAll()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            if (Interactive) EditorUtility.DisplayDialog("Recovery", "Stop Play first.", "OK");
            else Debug.LogError("[BS614 Recovery] Stop Play first.");
            return;
        }
        if (Interactive && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (Interactive && !EditorUtility.DisplayDialog("Repair all scene geometry",
            "This repairs static MeshRenderer geometry in all scenes that have a manifest. Empty or already repaired scenes are skipped safely.\n\n" +
            "Each modified scene and .meta is backed up outside Assets. Cameras, events, scripts, colliders, transforms, hierarchy and materials are not replaced.\n\nProceed?",
            "Repair", "Cancel")) return;

        string token = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 8);
        string backupRoot = Path.Combine(ProjectRoot, RecoveryFolder + "/" + token);
        string assetRoot = "Assets/RecoveredGeometry/MapGeometry-" + token;
        var completed = new List<ReceiptEntry>();
        int repairedScenes = 0, repairedRenderers = 0, skippedScenes = 0;
        try
        {
            Require(Directory.Exists(ProjectFile(DataFolder)), "Geometry manifests are not installed: " + DataFolder);
            var files = Directory.GetFiles(ProjectFile(DataFolder), "*.json");
            Array.Sort(files, StringComparer.Ordinal);
            Require(files.Length > 0, "No geometry manifests found in " + DataFolder + ".");
            Debug.Log("[BS614 Recovery] Found " + files.Length + " geometry manifest(s) in " + DataFolder + ".");
            float total = files.Length;
            for (int i = 0; i < files.Length; i++)
            {
                var manifest = LoadManifest(files[i]);
                EditorUtility.DisplayProgressBar("Repair all scene geometry", manifest.sceneName, i / total);
                string manifestFile = Path.GetFileName(files[i]);
                ReceiptEntry entry = RepairOne(manifest, manifestFile, token, assetRoot, backupRoot);
                completed.Add(entry);
                if (entry.skipped) skippedScenes++;
                else
                {
                    repairedScenes++;
                    repairedRenderers += entry.renderers;
                }
                var receipt = new Receipt
                {
                    token = token,
                    backupRoot = backupRoot,
                    assetRoot = assetRoot,
                    scenes = completed.ToArray()
                };
                if (!entry.skipped || repairedScenes > 0)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(ReceiptPath));
                    File.WriteAllText(ReceiptPath, JsonUtility.ToJson(receipt, true));
                }
            }
            Debug.Log("[BS614 Recovery] Geometry repair complete: " + repairedRenderers +
                " renderers in " + repairedScenes + " scenes; " + skippedScenes + " scenes skipped.");
            Notify("Geometry repair complete",
                "Repaired " + repairedRenderers + " renderers in " + repairedScenes + " scenes.\n" +
                "Skipped " + skippedScenes + " scenes (empty or already repaired).\n\n" +
                "Open maps in Scene view without Play. Shaders, baked lighting, startup and online services are separate remaining tasks.\n\nBackup: " + backupRoot);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            Notify("Geometry recovery stopped",
                ex.Message + "\n\nScenes completed before this point were kept. The failing scene attempted to roll back to its backup. See Console for details.");
            if (!Interactive) throw;
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    [MenuItem("Tools/Block Strike Recovery/Repair ALL scene geometry")]
    public static void RepairAllScenes()
    {
        RepairAll();
    }

    [MenuItem("Tools/Block Strike Recovery/Revert last full geometry repair")]
    public static void RevertFullRepair()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (Interactive && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!File.Exists(ReceiptPath))
        {
            if (Interactive) EditorUtility.DisplayDialog("Recovery", "No full-repair receipt found.", "OK");
            else Debug.LogWarning("[BS614 Recovery] No full-repair receipt found: " + ReceiptPath);
            return;
        }
        if (Interactive && !EditorUtility.DisplayDialog("Revert geometry repair",
            "Restore every scene changed by the last full repair from its backup? Later edits to those scenes will be lost. Recovered mesh assets stay on disk so other references are not broken.",
            "Revert", "Cancel")) return;
        try
        {
            var receipt = JsonUtility.FromJson<Receipt>(File.ReadAllText(ReceiptPath));
            Require(receipt != null && receipt.scenes != null, "Invalid repair receipt.");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            int restored = 0;
            foreach (ReceiptEntry entry in receipt.scenes)
            {
                if (entry.skipped || string.IsNullOrEmpty(entry.backupScene)) continue;
                Require(File.Exists(entry.backupScene) && File.Exists(entry.backupMeta),
                    "Backup is incomplete: " + entry.sceneName);
                File.Copy(entry.backupScene, ProjectFile(entry.scenePath), true);
                File.Copy(entry.backupMeta, ProjectFile(entry.scenePath + ".meta"), true);
                AssetDatabase.ImportAsset(entry.scenePath, ImportAssetOptions.ForceUpdate);
                restored++;
            }
            File.Delete(ReceiptPath);
            AssetDatabase.Refresh();
            Notify("Geometry repair reverted", "Restored " + restored + " scenes from backups.");
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            if (Interactive) EditorUtility.DisplayDialog("Revert failed", ex.Message, "OK");
            else throw;
        }
    }
}
