"""Generate immutable static-geometry manifests for the 6.1.4 editor repair tool.

6.1.4 port of tools/build_geometry_manifests.py from BS-decomp/3.7.0.  The manifest
schema and the output directory are unchanged, because the editor tool
(tools/unity-editor/BlockStrikeGeometryRecovery.cs) reads them verbatim:

    {"version":1,"sceneName":...,"scenePath":...,"originalScenePath":...,
     "renderers":[{rendererId,filterId,transformId,objectName,meshGuid,
                   vertexCount,subMeshCount,positionHash,subsets,indexHash,
                   batchRootId,lightmapIndex,lightmapScaleOffset,
                   localPosition,localRotation,localScale}]}

The 3.7.0 script read an AssetRipper ZIP export; here the Unity project in
client/ is the source of truth, so scenePath is relative to client/ (the Unity
project root) exactly like the export paths were relative to UnityProject/.
"""
import argparse
import hashlib
import json
import re
import struct
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from audit_static_batches import (  # noqa: E402  (path bootstrap must come first)
    MAX_RECOVERED_VERTICES, PROJECT, ROOT, blocks, field, load_mesh, mesh_guid_index,
    optional_field, ref, resolve_scene, scene_paths, scene_rel, validate_atlas_uv2,
    vector,
)

OUT_DIR = ROOT / "tools" / "unity-editor" / "MapGeometry"
RENDERER_CLASS = 23
FILTER_CLASS = 33
TRANSFORM_CLASS = 4


def fail(message):
    raise ValueError(message)


def mappings():
    """Scene paths in manifest order (sorted, so indexes and file names are stable)."""
    return [scene_rel(path) for path in scene_paths()]


def output_name(index, scene):
    safe = re.sub(r"[^A-Za-z0-9 _.-]+", "_", Path(scene).stem)
    return "%02d_%s.json" % (index, safe)


def generate(rel):
    """Manifest for one scene.  Fails closed on any data the editor tool cannot use."""
    rel = resolve_scene(rel)
    text = (PROJECT / rel).read_text(errors="replace")
    objects = blocks(text)

    filters = {}
    transforms = {}
    for file_id, (kind, body) in objects.items():
        if kind == FILTER_CLASS:
            go = ref(body, "m_GameObject")
            if go in filters:
                fail("%s: game object %d has more than one MeshFilter" % (rel, go))
            filters[go] = (file_id, body)
        elif kind == TRANSFORM_CLASS:
            go = ref(body, "m_GameObject")
            if go in transforms:
                fail("%s: game object %d has more than one Transform" % (rel, go))
            transforms[go] = (file_id, body)

    records = []
    meshes = {}
    for renderer_id in sorted(objects):
        kind, body = objects[renderer_id]
        if kind != RENDERER_CLASS or not optional_field(body, "m_SubsetIndices").strip():
            continue
        raw_subsets = bytes.fromhex(optional_field(body, "m_SubsetIndices"))
        if len(raw_subsets) % 4:
            fail("%s renderer %d: m_SubsetIndices is not a multiple of 4 bytes" % (rel, renderer_id))
        subsets = list(struct.unpack("<" + "I" * (len(raw_subsets) // 4), raw_subsets))

        go = ref(body, "m_GameObject")
        if go not in filters:
            fail("%s renderer %d: game object %d has no MeshFilter" % (rel, renderer_id, go))
        if go not in transforms:
            fail("%s renderer %d: game object %d has no Transform (class 4)" % (rel, renderer_id, go))
        filter_id, filter_body = filters[go]
        transform_id, transform_body = transforms[go]

        match = re.search(r"guid: (\w+)", field(filter_body, "m_Mesh"))
        if not match:
            fail("%s renderer %d: MeshFilter has no mesh guid" % (rel, renderer_id))
        guid = match[1]
        if guid not in meshes:
            meshes[guid] = load_mesh(guid)
        _path, raw, stride, submeshes, channels = meshes[guid]

        materials = body.split("  m_Materials:\n", 1)[1].split("  m_SubsetIndices:", 1)[0]
        material_count = len(re.findall(r"^  - ", materials, re.M))
        if len(subsets) != material_count:
            fail("%s renderer %d: %d subsets but %d materials"
                 % (rel, renderer_id, len(subsets), material_count))
        outside = [subset for subset in subsets if subset >= len(submeshes)]
        if outside:
            fail("%s renderer %d: subset(s) %s outside the mesh's %d submeshes"
                 % (rel, renderer_id, outside, len(submeshes)))

        batch_root = ref(body, "m_StaticBatchRoot")
        if batch_root != 0:
            fail("%s renderer %d: static batch root %d is not supported by the editor tool"
                 % (rel, renderer_id, batch_root))

        indices = [index for subset in subsets for index in submeshes[subset]]
        used = len(set(indices))
        if used > MAX_RECOVERED_VERTICES:
            fail("%s renderer %d: %d used vertices exceeds the %d-vertex limit"
                 % (rel, renderer_id, used, MAX_RECOVERED_VERTICES))

        lightmap_index = int(field(body, "m_LightmapIndex"))
        scale_offset = vector(body, "m_LightmapTilingOffset")
        # Every surveyed lightmapped renderer in 6.1.4 already has UV2 transformed
        # into the atlas rectangle; fail closed if that ever changes.
        if lightmap_index < 254 and not validate_atlas_uv2(raw, stride, channels, indices, scale_offset):
            fail("%s renderer %d: UV2 does not match the original lightmap atlas rectangle"
                 % (rel, renderer_id))

        records.append({
            "rendererId": renderer_id,
            "filterId": filter_id,
            "transformId": transform_id,
            "objectName": field(objects[go][1], "m_Name"),
            "meshGuid": guid,
            "vertexCount": len(raw) // stride,
            "subMeshCount": len(submeshes),
            "positionHash": hashlib.sha256(
                b"".join(raw[i:i + 12] for i in range(0, len(raw), stride))).hexdigest(),
            "subsets": subsets,
            "indexHash": hashlib.sha256(
                struct.pack("<" + "i" * len(indices), *indices)).hexdigest(),
            "batchRootId": batch_root,
            "lightmapIndex": lightmap_index,
            "lightmapScaleOffset": scale_offset,
            "localPosition": vector(transform_body, "m_LocalPosition"),
            "localRotation": vector(transform_body, "m_LocalRotation"),
            "localScale": vector(transform_body, "m_LocalScale"),
        })

    return {
        "version": 1,
        "sceneName": Path(rel).stem,
        "scenePath": rel,
        # 6.1.4 ships the ported project itself: there is no second, encrypted
        # original path, so both fields point at the same scene.
        "originalScenePath": rel,
        "renderers": records,
    }


def write(rel, index=None):
    index = mappings().index(rel) if index is None else index
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    path = OUT_DIR / output_name(index, rel)
    path.write_text(json.dumps(generate(rel), separators=(",", ":")) + "\n")
    return path


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--all", action="store_true", help="write every scene manifest")
    parser.add_argument("--scene", help="write one scene manifest (name or relative path)")
    args = parser.parse_args()
    if args.all == bool(args.scene):
        parser.error("choose exactly one of --all or --scene")

    if not args.all:
        path = write(args.scene)
        print("%s: %s" % (path.relative_to(ROOT), path.stat().st_size))
        return 0

    if OUT_DIR.parent.parent != ROOT / "tools" or OUT_DIR.parent.name != "unity-editor":
        fail("unexpected manifest directory: %s" % OUT_DIR)
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    names = mappings()
    expected = [output_name(index, rel) for index, rel in enumerate(names)]
    if len(set(expected)) != len(expected):
        fail("scene file names collide; manifests would overwrite each other")
    for stale in sorted(OUT_DIR.glob("*.json")):
        stale.unlink()
    total = renderers = size = 0
    for index, rel in enumerate(names):
        manifest = generate(rel)
        path = OUT_DIR / expected[index]
        path.write_text(json.dumps(manifest, separators=(",", ":")) + "\n")
        total += 1
        renderers += len(manifest["renderers"])
        size += path.stat().st_size
    print("%d scene manifests; %d static-batched renderers; %d files, %d bytes"
          % (total, renderers, total, size))
    return 0


if __name__ == "__main__":
    try:
        sys.exit(main())
    except (ValueError, OSError) as exc:  # fail closed with a readable message, not a traceback
        print(str(exc), file=sys.stderr)
        sys.exit(1)
