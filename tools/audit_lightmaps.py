#!/usr/bin/env python3
"""Offline audit of the Unity 4 baked-lightmap data in the Block Strike 6.1.4 client.

Reads only text (scene YAML, mesh assets, texture metas, PNG headers). It does not
need Unity, does not import anything into the project and writes nothing except an
optional JSON dump.

Why the scenes have to be read as text: 6.1.4 scenes are still Unity 4 serialization
(`m_LightmapIndex`, `m_LightmapTilingOffset`, `m_SubsetIndices`). Unity 2021 maps none
of those fields, so the data is only available from the raw file -- and it disappears
the first time Unity re-saves a scene. This audit is what the lightmap manifests are
built from.

Usage:
    python3 tools/audit_lightmaps.py [--client client] [--json out.json]
"""
import argparse
import json
import re
import struct
import sys
from collections import Counter, defaultdict
from pathlib import Path

BLOCK = re.compile(r"(?m)^--- !u!(\d+) &(\d+)\s*$")
GUID_META = re.compile(r"(?m)^guid: ([0-9a-f]{32})\s*$")

class AuditError(Exception):
    pass


def field(body, name):
    match = re.search(r"(?m)^[ \t]*" + re.escape(name) + r":[ \t]*(.*?)[ \t]*$", body)
    if not match:
        raise AuditError("missing field " + name)
    return match.group(1)


def opt_field(body, name, default=""):
    match = re.search(r"(?m)^[ \t]*" + re.escape(name) + r":[ \t]*(.*?)[ \t]*$", body)
    return match.group(1) if match else default


def vector(body, name):
    text = opt_field(body, name)
    match = re.match(r"\{x: ([-\d.eE+]+), y: ([-\d.eE+]+), z: ([-\d.eE+]+), w: ([-\d.eE+]+)\}", text)
    if not match:
        raise AuditError("bad vector " + name + ": " + text)
    return [float(value) for value in match.groups()]


def ref(body, name):
    """(fileID, guid or None) of an inline asset reference."""
    text = opt_field(body, name)
    match = re.match(r"\{fileID: (-?\d+)(?:, guid: ([0-9a-f]{32}), type: \d+)?\}", text)
    if not match:
        return None, None
    return int(match.group(1)), match.group(2)


def blocks(text):
    """{classId: {localId: body}} for one YAML file."""
    result = defaultdict(dict)
    matches = list(BLOCK.finditer(text))
    for position, match in enumerate(matches):
        start = match.end() + 1
        end = matches[position + 1].start() if position + 1 < len(matches) else len(text)
        result[int(match.group(1))][int(match.group(2))] = text[start:end]
    return result


def guid_index(client):
    index = {}
    duplicates = {}
    for meta in client.glob("Assets/**/*.meta"):
        text = meta.read_text(errors="replace")
        match = GUID_META.search(text)
        if not match:
            continue
        guid = match.group(1)
        if guid in index:
            duplicates.setdefault(guid, [index[guid]]).append(meta.with_suffix("").relative_to(client).as_posix())
            continue
        index[guid] = meta.with_suffix("").relative_to(client).as_posix()
    return index, duplicates


def png_header(path):
    data = path.read_bytes()[:33]
    if data[:8] != b"\x89PNG\r\n\x1a\n" or data[12:16] != b"IHDR":
        raise AuditError("not a PNG: " + str(path))
    width, height = struct.unpack(">II", data[16:24])
    bit_depth, colour_type = data[24], data[25]
    names = {0: "grey", 2: "RGB", 3: "palette", 4: "grey+alpha", 6: "RGBA"}
    return {"width": width, "height": height, "bitDepth": bit_depth,
            "colourType": colour_type, "colour": names.get(colour_type, str(colour_type))}


def texture_importer(meta_path):
    text = meta_path.read_text(errors="replace")
    settings = {}
    for name in ("textureType", "sRGBTexture", "enableMipMap", "wrapU", "wrapV",
                 "textureFormat", "maxTextureSize", "alphaUsage",
                 "applyGammaDecoding"):
        match = re.search(r"(?m)^[ \t]*" + name + r":[ \t]*(\S+)[ \t]*$", text)
        settings[name] = match.group(1) if match else None
    return settings


def mesh_uv2(client, asset_path, subsets, scale_offset):
    """(vertexCount, mode) describing UV2 of the submeshes this renderer draws.

    Parsing is delegated to tools/audit_static_batches.py (mesh_data / mesh_channels /
    decode_channel): it owns the Unity 4 vertex layout, including half-float UV2
    (format 1), which is 43 of the 70 combined meshes and 1201 baked renderers.

    mode (for a baked renderer, against m_LightmapTilingOffset = (sx, sy, ox, oy)):
      atlas        every used UV2 is inside [ox, ox+sx] x [oy, oy+sy]
      atlas+zero   same, but some used vertices carry UV2 exactly (0, 0)
      outside      no non-zero UV2 is inside that rectangle (object-space UV2)
      partial      some inside, some outside
      zero         every used UV2 is exactly (0, 0)
      none         the mesh has no UV2 channel
      unused       no used vertices
      error        mesh asset unreadable (e.g. compressed m_CompressedMesh)
    """
    sys.path.insert(0, str(Path(__file__).resolve().parent))
    import audit_static_batches as batches

    text = asset_path.read_text(errors="replace")
    count_match = re.search(r"(?m)^[ \t]*m_VertexCount:[ \t]*(\d+)", text)
    count = int(count_match.group(1)) if count_match else 0
    try:
        raw, stride, submeshes = batches.mesh_data(text, asset_path.name)
        channels = batches.mesh_channels(text)
        if len(channels) <= 4 or channels[4][3] < 2:
            return count, "none"
        if subsets:
            used = set()
            for subset in subsets:
                if subset >= len(submeshes):
                    raise AuditError("subset %d outside %s" % (subset, asset_path.name))
                used.update(submeshes[subset])
        else:
            used = set(index for submesh in submeshes for index in submesh)
        if not used:
            return count, "unused"
        sx, sy, ox, oy = scale_offset if scale_offset else (1.0, 1.0, 0.0, 0.0)
        inside = 0
        zero = 0
        for index in used:
            uv = batches.decode_channel(raw, stride, channels[4], index)
            if abs(uv[0]) < 1e-6 and abs(uv[1]) < 1e-6:
                zero += 1
                continue
            if ox - 0.002 <= uv[0] <= ox + sx + 0.002 and oy - 0.002 <= uv[1] <= oy + sy + 0.002:
                inside += 1
        nonzero = len(used) - zero
        if nonzero == 0:
            return count, "zero"
        if inside == nonzero:
            return count, "atlas+zero" if zero else "atlas"
        if inside == 0:
            return count, "outside"
        return count, "partial"
    except AuditError:
        raise
    except Exception:
        return count, "error"


def scene_rows(client, scene_path, index, parse_meshes=True):
    text = scene_path.read_text(errors="replace")
    parts = blocks(text)
    objects = parts.get(1, {})
    filters = parts.get(33, {})
    renderers = parts.get(23, {})
    settings = next(iter(parts.get(157, {}).values()), "")

    by_game_object = defaultdict(dict)
    for component_id, body in filters.items():
        go = ref(body, "m_GameObject")[0]
        by_game_object[go][33] = (component_id, body)
    for component_id, body in renderers.items():
        go = ref(body, "m_GameObject")[0]
        by_game_object[go][23] = (component_id, body)

    lightmaps = []
    for match in re.finditer(r"(?m)^[ \t]*- m_Lightmap: \{fileID: (-?\d+)(?:, guid: ([0-9a-f]{32}), type: \d+)?\}", settings):
        lightmaps.append({"fileID": int(match.group(1)), "guid": match.group(2)})

    rows = []
    for go, components in by_game_object.items():
        if 23 not in components:
            continue
        renderer_id, body = components[23]
        name = opt_field(objects.get(go, ""), "m_Name", "")
        try:
            lightmap_index = int(field(body, "m_LightmapIndex"))
        except AuditError:
            lightmap_index = None
        try:
            scale_offset = vector(body, "m_LightmapTilingOffset")
        except AuditError:
            scale_offset = None
        subset_hex = opt_field(body, "m_SubsetIndices")
        subsets = [value for (value,) in struct.iter_unpack("<I", bytes.fromhex(subset_hex))] if subset_hex else []
        materials = re.findall(r"(?m)^[ \t]*- \{fileID: 2100000(?:, guid: ([0-9a-f]{32}), type: \d+)?\}", body)

        filter_id = None
        mesh_guid = None
        if 33 in components:
            filter_id, filter_body = components[33]
            mesh_guid = ref(filter_body, "m_Mesh")[1]

        uv2 = "unresolved"
        vertices = 0
        mesh_path = index.get(mesh_guid) if mesh_guid else None
        if not parse_meshes:
            uv2 = "not-parsed"
        elif mesh_guid == "0000000000000000e000000000000000":
            uv2 = "builtin"
        elif mesh_path:
            if mesh_path.endswith(".asset"):
                vertices, uv2 = mesh_uv2(client, client / mesh_path, subsets, scale_offset)
            else:
                uv2 = "notmesh"
        elif mesh_guid:
            uv2 = "missing"

        rows.append({
            "rendererId": renderer_id,
            "filterId": filter_id,
            "gameObjectId": go,
            "objectName": name,
            "lightmapIndex": lightmap_index,
            "lightmapScaleOffset": scale_offset,
            "subsets": subsets,
            "meshGuid": mesh_guid,
            "meshPath": mesh_path,
            "vertexCount": vertices,
            "uv2": uv2,
            "materials": materials,
        })

    return rows, lightmaps, settings


def shader_support(client, index, shader_guid):
    path = index.get(shader_guid or "")
    if not path:
        return {"path": None, "hasLightmapKeyword": None, "samplesLightmap": None}
    file = client / path
    text = file.read_text(errors="replace") if file.is_file() else ""
    return {
        "path": path,
        "hasLightmapKeyword": bool(re.search(r"LIGHTMAP_ON|unity_Lightmap|DecodeLightmap", text)),
        "samplesLightmap": "unity_Lightmap" in text,
    }


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--client", default="client")
    parser.add_argument("--json")
    args = parser.parse_args()

    client = Path(args.client).resolve()
    if not (client / "Assets/Levels").is_dir():
        raise SystemExit("not a Block Strike client folder: " + str(client))

    index, duplicates = guid_index(client)

    material_shader = {}
    for path, asset in list(index.items()):
        if not asset.endswith(".mat"):
            continue
        text = (client / asset).read_text(errors="replace")
        match = re.search(r"m_Shader: \{fileID: -?\d+(?:, guid: ([0-9a-f]{32}), type: \d+)?\}", text)
        material_shader[path] = match.group(1) if match else None

    scenes = sorted((client / "Assets/Levels").rglob("*.unity"))
    report = []
    uv2_totals = Counter()
    index_totals = Counter()
    uv2_by_index = defaultdict(Counter)
    problems = []
    shaders_used = Counter()
    lightmapped_renderers = 0
    lightmapped_scenes = 0

    for scene in scenes:
        rel = scene.relative_to(client).as_posix()
        name = scene.stem
        rows, lightmaps, settings = scene_rows(client, scene, index)

        expected = scene.parent / name / "LightmapFar-0.png"
        expected_rel = expected.relative_to(client).as_posix()
        settings_guids = [entry["guid"] for entry in lightmaps]
        settings_paths = [index.get(guid) for guid in settings_guids]

        png = None
        png_info = None
        importer = None
        importer_found = None
        if settings_paths and settings_paths[0]:
            png = settings_paths[0]
        if png is None:
            png = expected_rel if expected.is_file() else None
        if png and (client / png).is_file():
            png_info = png_header(client / png)
            meta = Path(str(client / png) + ".meta")
            importer_found = meta.is_file()
            if importer_found:
                importer = texture_importer(meta)

        baked = [row for row in rows if row["lightmapIndex"] is not None and row["lightmapIndex"] < 254]
        if baked:
            lightmapped_scenes += 1
            lightmapped_renderers += len(baked)

        for row in rows:
            bucket = row["lightmapIndex"]
            index_totals[bucket] += 1
            uv2_totals[row["uv2"]] += 1
            if bucket is not None:
                uv2_by_index[bucket][row["uv2"]] += 1
            for guid in row["materials"]:
                if guid:
                    shader = material_shader.get(guid)
                    if shader:
                        shaders_used[shader] += 1

        if baked and png is None:
            problems.append(rel + ": baked renderers but no lightmap texture reference or file")
        if baked and png and png != expected_rel:
            problems.append(rel + ": lightmap is " + png + ", path convention says " + expected_rel)
        if baked and png and not (client / png).is_file():
            problems.append(rel + ": referenced lightmap file missing: " + png)
        if baked and importer and importer.get("textureType") not in ("0",):
            problems.append(rel + ": lightmap importer textureType=" + str(importer.get("textureType")) +
                            " (expected 0 Default), file " + str(png))
        if not baked and png:
            problems.append(rel + ": no baked renderers but a lightmap file exists: " + png)
        if len(lightmaps) > 1:
            problems.append(rel + ": LightmapSettings has " + str(len(lightmaps)) + " lightmaps")
        if baked and not lightmaps:
            problems.append(rel + ": baked renderers but empty LightmapSettings.m_Lightmaps")
        if len(set(settings_guids)) != len(settings_guids):
            problems.append(rel + ": LightmapSettings lists the same texture twice")
        for row in rows:
            if row["lightmapIndex"] is not None and row["lightmapIndex"] < 254 and row["uv2"] != "atlas":
                problems.append(rel + ": renderer %d (%s) has index %d but UV2 mode %s" % (
                    row["rendererId"], row["objectName"], row["lightmapIndex"], row["uv2"]))

        nonzero_st = [row for row in baked if row["lightmapScaleOffset"] and
                      any(abs(a - b) > 1e-6 for a, b in zip(row["lightmapScaleOffset"], (1, 1, 0, 0)))]
        report.append({
            "scenePath": rel,
            "sceneName": name,
            "staticBatched": any(row["subsets"] for row in rows),
            "renderers": len(rows),
            "baked": len(baked),
            "index0": sum(1 for row in rows if row["lightmapIndex"] == 0),
            "index254": sum(1 for row in rows if row["lightmapIndex"] == 254),
            "index255": sum(1 for row in rows if row["lightmapIndex"] == 255),
            "nonIdentityScaleOffset": len(nonzero_st),
            "uv2": dict(Counter(row["uv2"] for row in rows)),
            "lightmapSettings": [{"fileID": entry["fileID"], "guid": entry["guid"],
                                  "path": index.get(entry["guid"] or "")} for entry in lightmaps],
            "lightmapPath": png,
            "lightmapExpectedPath": expected_rel,
            "png": png_info,
            "importer": importer,
            "importerMeta": importer_found,
            "lightmapsMode": opt_field(settings, "m_LightmapsMode"),
            "bakedColorSpace": opt_field(settings, "m_BakedColorSpace"),
            "textureSize": (opt_field(settings, "m_TextureWidth") + "x" + opt_field(settings, "m_TextureHeight")),
        })

    print("scenes: %d" % len(report))
    print("scenes with baked renderers: %d" % lightmapped_scenes)
    print("MeshRenderer blocks: %d" % sum(report_i["renderers"] for report_i in report))
    print("baked renderers (m_LightmapIndex < 254): %d" % lightmapped_renderers)
    print("m_LightmapIndex histogram: " + ", ".join("%s=%d" % item for item in sorted(
        index_totals.items(), key=lambda item: (item[0] is None, item[0]))))
    print("UV2 modes: " + ", ".join("%s=%d" % item for item in uv2_totals.most_common()))
    print()
    print("UV2 by lightmap index:")
    for value in sorted(uv2_by_index):
        print("  %s: %s" % (value, ", ".join("%s=%d" % item for item in uv2_by_index[value].most_common())))
    print()
    print("lightmap textures: %d files" % sum(1 for report_i in report if report_i["png"]))
    print("importer textureType: " + ", ".join(
        "%s=%d" % item for item in Counter(
            (report_i["importer"] or {}).get("textureType") for report_i in report
            if report_i["baked"]).most_common()))
    print("PNG sizes: " + ", ".join("%s=%d" % item for item in Counter(
        (report_i["png"] or {}).get("width") for report_i in report if report_i["png"]).most_common()))
    print("PNG colour types: " + ", ".join("%s=%d" % item for item in Counter(
        (report_i["png"] or {}).get("colour") for report_i in report if report_i["png"]).most_common()))
    print("LightmapsMode: " + ", ".join("%s=%d" % item for item in Counter(
        report_i["lightmapsMode"] for report_i in report).most_common()))
    print()
    print("shaders on lightmap-capable materials (by guid):")
    for shader_guid, count in shaders_used.most_common(12):
        info = shader_support(client, index, shader_guid)
        print("  %-58s %5d  unity_Lightmap=%s" % (
            (info["path"] or shader_guid)[:58], count, info["samplesLightmap"]))
    print()
    print("problems: %d" % len(problems))
    for problem in problems[:40]:
        print("  " + problem)

    if args.json:
        Path(args.json).write_text(json.dumps({
            "scenes": report,
            "uv2ByIndex": {str(key): dict(value) for key, value in uv2_by_index.items()},
            "indexTotals": {str(key): value for key, value in index_totals.items()},
            "lightmappedScenes": lightmapped_scenes,
            "lightmappedRenderers": lightmapped_renderers,
            "problems": problems,
            "duplicateGuids": duplicates,
        }, indent=1), encoding="utf-8")
        print("\nJSON: " + args.json)


if __name__ == "__main__":
    sys.exit(main())
