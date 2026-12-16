#!/usr/bin/env python3
"""Build the legacy lightmap-binding manifests for the Block Strike 6.1.4 project.

6.1.4 scene files are still Unity 4 serialization, so the baked-lightmap data the
Unity 2021 editor tool needs is only in the raw YAML: each `MeshRenderer` carries
`m_LightmapIndex` and `m_LightmapTilingOffset`, and `LightmapSettings.m_Lightmaps`
references the scene's `LightmapFar-0.png` GUID. Unity 2021 maps none of those
fields and drops them the first time a scene is saved, so the values are read here,
offline, and written to `tools/unity-editor/LightmapBinding/<NN>_<scene>.json`.

Two renderer layouts exist and need different transforms (measured by
`tools/audit_lightmaps.py`):

  * statically batched renderers (`m_SubsetIndices` non-empty): their combined mesh
    already stores UV2 in lightmap atlas space, so the binder must use the identity
    scale/offset. Applying the original rectangle would transform UV2 twice.
  * single renderers (no `m_SubsetIndices`): UV2 is the original [0, 1] object-space
    lightmap UV, so the binder applies the original `m_LightmapTilingOffset`
    (`lightmapScaleOffset`), exactly like Unity 4 did.

`sourceScaleOffset` keeps the raw Unity 4 value for both groups; `lightmapScaleOffset`
is the effective value the binder applies.

Usage:
    python3 tools/build_lightmap_manifests.py [--client client] [--out DIR] [--check]
"""
import argparse
import json
import sys
from pathlib import Path

TOOLS = Path(__file__).resolve().parent
sys.path.insert(0, str(TOOLS))
import audit_lightmaps as audit  # noqa: E402

ROOT = TOOLS.parent
DEFAULT_OUT = TOOLS / "unity-editor" / "LightmapBinding"
IDENTITY = [1.0, 1.0, 0.0, 0.0]

EXPECTED_MANIFESTS = 71
EXPECTED_RENDERERS = 3215
EXPECTED_STATIC_BATCHED = 2507
EXPECTED_SINGLE = 708


class ManifestError(Exception):
    pass


def fail(message):
    raise ManifestError(message)


def round_value(value):
    """JSON-friendly float without -0.0 and without float32 noise beyond the YAML."""
    number = float(value)
    return 0.0 if number == 0 else number


def build(client):
    """Return ({filename: bytes}, summary) for every scene with baked renderers."""
    if not (client / "Assets" / "Levels").is_dir():
        fail("not a Block Strike client folder: " + str(client))
    index, duplicates = audit.guid_index(client)
    if duplicates:
        fail("duplicate asset GUIDs in client: " + ", ".join(sorted(duplicates)[:3]))

    manifests = {}
    summary = {"scenes": 0, "renderers": 0, "staticBatched": 0, "single": 0,
               "skippedScenes": [], "lightmaps": 0}
    order = sorted((client / "Assets" / "Levels").rglob("*.unity"),
                   key=lambda path: path.relative_to(client).as_posix())

    for number, scene in enumerate(order):
        scene_rel = scene.relative_to(client).as_posix()
        scene_name = scene.stem
        rows, lightmaps, settings = audit.scene_rows(client, scene, index, parse_meshes=False)

        baked = []
        for row in rows:
            value = row["lightmapIndex"]
            if value is None:
                fail(scene_rel + ": MeshRenderer " + str(row["rendererId"]) + " has no m_LightmapIndex")
            if value >= 254:
                continue
            if value != 0:
                fail(scene_rel + ": unsupported original lightmap index %d on renderer %d" %
                     (value, row["rendererId"]))
            baked.append(row)

        if not baked:
            if lightmaps:
                fail(scene_rel + ": has lightmaps but no baked renderers")
            summary["skippedScenes"].append(scene_name)
            continue

        # LightmapSettings must reference exactly one texture: this scene's LightmapFar-0.png.
        if len(lightmaps) != 1 or not lightmaps[0]["guid"]:
            fail(scene_rel + ": expected exactly one LightmapSettings lightmap with a GUID, found %d" %
                 len(lightmaps))
        lightmap_guid = lightmaps[0]["guid"]
        lightmap_path = index.get(lightmap_guid)
        expected_path = (Path(scene_rel).parent / scene_name / "LightmapFar-0.png").as_posix()
        if lightmap_path != expected_path:
            fail(scene_rel + ": LightmapSettings points at %s, expected %s" %
                 (lightmap_path, expected_path))
        texture_file = client / lightmap_path
        if not texture_file.is_file() or not Path(str(texture_file) + ".meta").is_file():
            fail(scene_rel + ": lightmap texture or its .meta is missing: " + lightmap_path)
        png = audit.png_header(texture_file)
        if png["colourType"] != 2:
            fail(scene_rel + ": LightmapFar-0.png is not 8-bit RGB (colour type %d)" % png["colourType"])
        width = int(audit.field(settings, "m_TextureWidth"))
        height = int(audit.field(settings, "m_TextureHeight"))
        lightmaps_mode = int(audit.field(settings, "m_LightmapsMode"))
        if lightmaps_mode != 0:
            fail(scene_rel + ": expected lightmaps mode 0 (non-directional), found %d" % lightmaps_mode)

        records = []
        seen_renderers = set()
        seen_filters = set()
        for row in sorted(baked, key=lambda item: item["rendererId"]):
            renderer_id = row["rendererId"]
            if renderer_id <= 0 or renderer_id in seen_renderers:
                fail(scene_rel + ": invalid or duplicate renderer local ID %d" % renderer_id)
            seen_renderers.add(renderer_id)
            filter_id = row["filterId"]
            if not filter_id or filter_id <= 0 or filter_id in seen_filters:
                fail(scene_rel + ": renderer %d has an invalid or duplicate MeshFilter ID %s" %
                     (renderer_id, filter_id))
            seen_filters.add(filter_id)
            if row["lightmapScaleOffset"] is None:
                fail(scene_rel + ": renderer %d has no m_LightmapTilingOffset" % renderer_id)
            if not row["objectName"]:
                fail(scene_rel + ": renderer %d has an empty GameObject name" % renderer_id)
            if any(ord(character) < 32 for character in row["objectName"]):
                fail(scene_rel + ": renderer %d name has control characters" % renderer_id)
            source_offset = [round_value(value) for value in row["lightmapScaleOffset"]]
            batched = bool(row["subsets"])
            effective = list(IDENTITY) if batched else list(source_offset)
            if sum(1 for a, b in zip(effective, IDENTITY) if abs(a - b) > 1e-9) != 0:
                # A single renderer with an identity rectangle is legal in Unity 4 and
                # needs no transform; audit counts how many exist (currently zero).
                pass
            records.append({
                "rendererId": renderer_id,
                "filterId": filter_id,
                "objectName": row["objectName"],
                "lightmapIndex": 0,
                "lightmapScaleOffset": effective,
                "sourceScaleOffset": source_offset,
                "staticBatched": batched,
            })

        summary["scenes"] += 1
        summary["renderers"] += len(records)
        summary["staticBatched"] += sum(1 for record in records if record["staticBatched"])
        summary["single"] += sum(1 for record in records if not record["staticBatched"])
        summary["lightmaps"] += 1

        manifest = {
            "version": 1,
            "sceneName": scene_name,
            "scenePath": scene_rel,
            "lightmapPath": lightmap_path,
            "lightmapGuid": lightmap_guid,
            "lightmapsMode": lightmaps_mode,
            "textureWidth": png["width"],
            "textureHeight": png["height"],
            "settingsTextureWidth": width,
            "settingsTextureHeight": height,
            "renderers": records,
        }
        text = json.dumps(manifest, ensure_ascii=False, separators=(",", ":")) + "\n"
        filename = "%02d_%s.json" % (number, scene_name)
        manifests[filename] = text.encode("utf-8")

    if len(manifests) != EXPECTED_MANIFESTS:
        fail("expected %d lightmapped scenes, found %d" % (EXPECTED_MANIFESTS, len(manifests)))
    if summary["renderers"] != EXPECTED_RENDERERS:
        fail("expected %d lightmapped renderers, found %d" % (EXPECTED_RENDERERS, summary["renderers"]))
    if summary["staticBatched"] != EXPECTED_STATIC_BATCHED:
        fail("expected %d statically batched renderers, found %d" %
             (EXPECTED_STATIC_BATCHED, summary["staticBatched"]))
    if summary["single"] != EXPECTED_SINGLE:
        fail("expected %d single renderers, found %d" % (EXPECTED_SINGLE, summary["single"]))
    return manifests, summary


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--client", default=str(ROOT / "client"))
    parser.add_argument("--out", default=str(DEFAULT_OUT))
    parser.add_argument("--check", action="store_true",
                        help="compare with the files in --out instead of writing them")
    args = parser.parse_args()

    client = Path(args.client).resolve()
    out = Path(args.out)
    try:
        manifests, summary = build(client)
    except ManifestError as error:
        print("FAILED: " + str(error), file=sys.stderr)
        return 1

    print("scenes: %d, baked renderers: %d (%d statically batched, %d single)" %
          (summary["scenes"], summary["renderers"], summary["staticBatched"], summary["single"]))
    print("scenes without baked renderers (skipped): " + ", ".join(summary["skippedScenes"]))
    print("total manifest bytes: %d" % sum(len(data) for data in manifests.values()))

    if args.check:
        existing = {path.name: path for path in out.glob("*.json")} if out.is_dir() else {}
        problems = []
        for name, data in sorted(manifests.items()):
            if name not in existing:
                problems.append("missing: " + name)
            elif existing[name].read_bytes() != data:
                problems.append("differs: " + name)
        for name in sorted(set(existing) - set(manifests)):
            problems.append("unexpected: " + name)
        if problems:
            print("CHECK FAILED (%d):" % len(problems), file=sys.stderr)
            for problem in problems:
                print("  " + problem, file=sys.stderr)
            return 1
        print("check passed: %d manifests in %s match the client scenes" % (len(manifests), out))
        return 0

    out.mkdir(parents=True, exist_ok=True)
    for stale in out.glob("*.json"):
        stale.unlink()
    for name, data in sorted(manifests.items()):
        (out / name).write_bytes(data)
    print("wrote %d manifests to %s" % (len(manifests), out))
    return 0


if __name__ == "__main__":
    sys.exit(main())
