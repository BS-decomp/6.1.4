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
BINDER_GUID = "bd3bf1ebc21a4ea2b9876f86f52daa9f"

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
    for name in ("textureType", "sRGBTexture", "enableMipMap", "isReadable", "wrapU", "wrapV",
                 "textureFormat", "maxTextureSize", "alphaUsage",
                 "applyGammaDecoding"):
        match = re.search(r"(?m)^[ \t]*" + name + r":[ \t]*(\S+)[ \t]*$", text)
        settings[name] = match.group(1) if match else None
    settings["platformSettings"] = parse_platform_settings(text)
    return settings


def parse_platform_settings(text):
    lines = text.replace("\r\n", "\n").split("\n")
    start = None
    for i, line in enumerate(lines):
        if line.strip() == "platformSettings:":
            start = i + 1
            break
    if start is None:
        return []
    entries = []
    current = None
    for line in lines[start:]:
        if not line.strip():
            continue
        if line.startswith("  ") and not line.startswith("  - ") and not line.startswith("    "):
            break
        if line.startswith("  - "):
            if current is not None:
                entries.append(current)
            current = {}
        if current is None:
            continue
        match = re.match(r"^[ \t-]+([A-Za-z0-9_]+):[ \t]*(.*?)[ \t]*$", line)
        if match:
            current[match.group(1)] = match.group(2)
    if current is not None:
        entries.append(current)
    return entries


def meta_problems(settings):
    issues = []
    expected = (("textureType", "0"), ("sRGBTexture", "1"), ("isReadable", "1"),
                ("enableMipMap", "1"))
    for name, want in expected:
        got = settings.get(name)
        if got != want:
            issues.append(name + "=" + str(got) + " (expected " + want + ")")
    entries = settings.get("platformSettings") or []
    if len(entries) != 1:
        issues.append("platformSettings entries=%d (expected 1 DefaultTexturePlatform)" % len(entries))
    overridden = [entry for entry in entries if entry.get("overridden") != "0"]
    if overridden:
        issues.append("platformSettings overridden entries=%d (expected 0)" % len(overridden))
    defaults = [entry for entry in entries if entry.get("buildTarget") == "DefaultTexturePlatform"]
    if len(defaults) != 1:
        issues.append("DefaultTexturePlatform entries=%d (expected 1)" % len(defaults))
    elif defaults[0].get("textureCompression") != "0":
        issues.append("DefaultTexturePlatform textureCompression=" +
                      str(defaults[0].get("textureCompression")) + " (expected 0 Uncompressed)")
    return issues


def load_manifests(folder):
    folder = Path(folder)
    if not folder.is_dir():
        raise AuditError("lightmap manifest folder not found: " + str(folder))
    manifests = {}
    for path in sorted(folder.glob("*.json")):
        data = json.loads(path.read_text(encoding="utf-8"))
        manifests[data["scenePath"]] = (path.name, data)
    return manifests


def binder_section(body, name):
    match = re.search(r"(?m)^  " + re.escape(name) + r":[ \t]*$", body)
    if not match:
        return []
    items = []
    for line in body[match.end():].splitlines():
        if not line.strip():
            continue
        if line.startswith("  ") and not line.startswith("  - "):
            break
        if line.startswith("  - "):
            items.append(line[4:].strip())
    return items


def parse_binders(parts):
    objects = parts.get(1, {})
    binders = []
    for block_id, body in parts.get(114, {}).items():
        script = re.search(r"(?m)^[ \t]*m_Script: \{fileID: -?\d+, guid: ([0-9a-f]{32}), type: \d+\}", body)
        if not script or script.group(1) != BINDER_GUID:
            continue
        go_id = ref(body, "m_GameObject")[0]
        go_name = opt_field(objects.get(go_id, ""), "m_Name", "")
        color = ref(body, "lightmapColor")
        renderers = []
        for item in binder_section(body, "renderers"):
            match = re.match(r"\{fileID: (-?\d+)\}", item)
            if match:
                renderers.append(int(match.group(1)))
        offsets = []
        for item in binder_section(body, "lightmapScaleOffsets"):
            match = re.match(r"\{x: ([^,]+), y: ([^,]+), z: ([^,]+), w: ([^}]+)\}", item)
            if match:
                try:
                    offsets.append([float(value) for value in match.groups()])
                except ValueError:
                    offsets.append([])
        binders.append({
            "id": block_id,
            "gameObjectId": go_id,
            "gameObjectName": go_name,
            "enabled": opt_field(body, "m_Enabled", "0") == "1",
            "lightmapColorFileId": color[0],
            "lightmapColorGuid": color[1],
            "renderers": renderers,
            "lightmapScaleOffsets": offsets,
            "sourceManifest": opt_field(body, "sourceManifest", ""),
        })
    return binders


def scene_rows_bound(client, scene_path, parts, manifest, index):
    objects = parts.get(1, {})
    filters = parts.get(33, {})
    renderer_blocks = parts.get(23, {})
    settings = next(iter(parts.get(157, {}).values()), "")
    records = manifest["renderers"] if manifest else []
    rec_by_renderer = {record["rendererId"]: record for record in records}

    by_game_object = defaultdict(dict)
    for filter_id, body in filters.items():
        go = ref(body, "m_GameObject")[0]
        by_game_object[go][33] = (filter_id, body)
    for renderer_id, body in renderer_blocks.items():
        go = ref(body, "m_GameObject")[0]
        by_game_object[go][23] = (renderer_id, body)

    rows = []
    seen_renderers = set()
    for go, components in by_game_object.items():
        if 23 not in components:
            continue
        renderer_id, body = components[23]
        name = opt_field(objects.get(go, ""), "m_Name", "")
        subset_hex = opt_field(body, "m_SubsetIndices")
        subsets = [value for (value,) in struct.iter_unpack("<I", bytes.fromhex(subset_hex))] if subset_hex else []
        materials = re.findall(r"(?m)^[ \t]*- \{fileID: 2100000(?:, guid: ([0-9a-f]{32}), type: \d+)?\}", body)
        filter_id = None
        mesh_guid = None
        if 33 in components:
            filter_id, filter_body = components[33]
            mesh_guid = ref(filter_body, "m_Mesh")[1]
        mesh_path = index.get(mesh_guid) if mesh_guid else None
        record = rec_by_renderer.get(renderer_id)
        if record is not None:
            seen_renderers.add(renderer_id)
            index_value = 0
            scale_offset = record["lightmapScaleOffset"]
            uv2 = "atlas" if record["staticBatched"] else "rectangle"
        else:
            index_value = 255
            scale_offset = None
            uv2 = "none"
        rows.append({
            "rendererId": renderer_id,
            "filterId": filter_id,
            "gameObjectId": go,
            "objectName": name,
            "lightmapIndex": index_value,
            "lightmapScaleOffset": scale_offset,
            "subsets": subsets,
            "meshGuid": mesh_guid,
            "meshPath": mesh_path,
            "vertexCount": 0,
            "uv2": uv2,
            "materials": materials,
        })

    scene_problems = []
    for record in records:
        renderer_id = record["rendererId"]
        filter_id = record["filterId"]
        if renderer_id not in seen_renderers:
            scene_problems.append("manifest renderer %d (%s) is missing from the bound scene" %
                                  (renderer_id, record["objectName"]))
            rows.append({
                "rendererId": renderer_id,
                "filterId": filter_id,
                "gameObjectId": None,
                "objectName": record["objectName"],
                "lightmapIndex": 0,
                "lightmapScaleOffset": record["lightmapScaleOffset"],
                "subsets": [],
                "meshGuid": None,
                "meshPath": None,
                "vertexCount": 0,
                "uv2": "missing",
                "materials": [],
            })
        filter_body = filters.get(filter_id)
        if filter_body is None:
            scene_problems.append("manifest MeshFilter %d (%s) is missing from the bound scene" %
                                  (filter_id, record["objectName"]))
            continue
        if 33 in by_game_object.get(ref(filter_body, "m_GameObject")[0], {}):
            actual_filter_id = by_game_object[ref(filter_body, "m_GameObject")[0]][33][0]
            if actual_filter_id != filter_id:
                scene_problems.append("MeshFilter %d is not the component of the expected renderer" % filter_id)
        mesh_guid = ref(filter_body, "m_Mesh")[1]
        mesh_path = index.get(mesh_guid) if mesh_guid else None
        recovered = bool(mesh_path and mesh_path.startswith("Assets/RecoveredGeometry/"))
        if recovered != bool(record["staticBatched"]):
            scene_problems.append(
                "renderer %d (%s): mesh %s is %s but manifest staticBatched=%s" % (
                    renderer_id, record["objectName"], mesh_path or (mesh_guid or "inline/missing"),
                    "Assets/RecoveredGeometry" if recovered else "not Assets/RecoveredGeometry",
                    str(bool(record["staticBatched"])).lower()))
    return rows, settings, scene_problems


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
    parser.add_argument("--manifests",
                        default=str(Path(__file__).resolve().parent / "unity-editor" / "LightmapBinding"))
    args = parser.parse_args()

    client = Path(args.client).resolve()
    if not (client / "Assets/Levels").is_dir():
        raise SystemExit("not a Block Strike client folder: " + str(client))

    index, duplicates = guid_index(client)
    manifests = load_manifests(args.manifests)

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
    bound_scene_paths = set()

    for scene in scenes:
        rel = scene.relative_to(client).as_posix()
        name = scene.stem
        text = scene.read_text(errors="replace")
        parts = blocks(text)
        binders = parse_binders(parts)
        bound = bool(binders)
        manifest_entry = manifests.get(rel)
        manifest = None
        if bound:
            bound_scene_paths.add(rel)
            binder = binders[0]
            if len(binders) != 1:
                problems.append(rel + ": found %d LegacyLightmapBinder components (expected 1)" % len(binders))
            if not binder["enabled"]:
                problems.append(rel + ": LegacyLightmapBinder component is disabled")
            if binder["gameObjectName"] != "BS614_LegacyLightmaps":
                problems.append(rel + ": binder object is named '" + binder["gameObjectName"] +
                                "', expected BS614_LegacyLightmaps")
            if manifest_entry is None:
                problems.append(rel + ": LegacyLightmapBinder present but no lightmap manifest for this scene")
            else:
                manifest_file, manifest = manifest_entry
                if manifest.get("scenePath") != rel:
                    problems.append(rel + ": manifest scenePath is " + str(manifest.get("scenePath")))
                if binder["sourceManifest"] != manifest_file:
                    problems.append(rel + ": binder sourceManifest is '" + binder["sourceManifest"] +
                                    "', expected " + manifest_file)
                if binder["lightmapColorGuid"] != manifest.get("lightmapGuid"):
                    problems.append(rel + ": binder lightmapColor guid " + str(binder["lightmapColorGuid"]) +
                                    " != manifest lightmapGuid " + str(manifest.get("lightmapGuid")))
                records = manifest.get("renderers", [])
                expected_ids = [record["rendererId"] for record in records]
                if binder["renderers"] != expected_ids:
                    problems.append(rel + ": binder renderers do not match manifest renderer IDs in order "
                                    "(binder=%d manifest=%d)" % (len(binder["renderers"]), len(expected_ids)))
                expected_offsets = [record["lightmapScaleOffset"] for record in records]
                if len(binder["lightmapScaleOffsets"]) != len(expected_offsets):
                    problems.append(rel + ": binder has %d scale/offsets, manifest has %d" % (
                        len(binder["lightmapScaleOffsets"]), len(expected_offsets)))
                else:
                    bad_offsets = 0
                    for got, expected_offset in zip(binder["lightmapScaleOffsets"], expected_offsets):
                        if len(got) != 4 or any(abs(a - b) > 1e-5 for a, b in zip(got, expected_offset)):
                            bad_offsets += 1
                    if bad_offsets:
                        problems.append(rel + ": %d binder scale/offset values differ from manifest" % bad_offsets)
            expected = scene.parent / name / "LightmapFar-0.png"
            expected_rel = expected.relative_to(client).as_posix()
            if manifest is not None and manifest.get("lightmapPath") != expected_rel:
                problems.append(rel + ": manifest lightmapPath is " + str(manifest.get("lightmapPath")) +
                                ", path convention says " + expected_rel)
            rows, settings, bound_problems = scene_rows_bound(client, scene, parts, manifest, index)
            problems.extend(rel + ": " + problem for problem in bound_problems)
            lightmaps = [{"fileID": binder["lightmapColorFileId"], "guid": binder["lightmapColorGuid"]}]
        else:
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
        if png is None and expected.is_file():
            png = expected_rel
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
        if baked and png and not importer_found:
            problems.append(rel + ": lightmap .meta is missing: " + png + ".meta")
        if baked and importer:
            for issue in meta_problems(importer):
                problems.append(rel + ": lightmap importer " + issue + ", file " + png)
        if not baked and png:
            problems.append(rel + ": no baked renderers but a lightmap file exists: " + png)
        if len(lightmaps) > 1:
            problems.append(rel + ": LightmapSettings has " + str(len(lightmaps)) + " lightmaps")
        if baked and not lightmaps:
            problems.append(rel + ": baked renderers but empty LightmapSettings.m_Lightmaps")
        if len(set(settings_guids)) != len(settings_guids):
            problems.append(rel + ": LightmapSettings lists the same texture twice")
        if not bound:
            for row in rows:
                if row["lightmapIndex"] is not None and row["lightmapIndex"] < 254 and row["uv2"] != "atlas":
                    problems.append(rel + ": renderer %d (%s) has index %d but UV2 mode %s" % (
                        row["rendererId"], row["objectName"], row["lightmapIndex"], row["uv2"]))

        nonzero_st = [row for row in baked if row["lightmapScaleOffset"] and
                      any(abs(a - b) > 1e-6 for a, b in zip(row["lightmapScaleOffset"], (1, 1, 0, 0)))]
        report.append({
            "scenePath": rel,
            "sceneName": name,
            "bound": bound,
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
            "lightmapsMode": (str(manifest.get("lightmapsMode")) if bound and manifest is not None
                              else opt_field(settings, "m_LightmapsMode")),
            "bakedColorSpace": opt_field(settings, "m_BakedColorSpace"),
            "textureSize": (opt_field(settings, "m_TextureWidth") + "x" + opt_field(settings, "m_TextureHeight")),
        })

    for path in sorted(set(manifests) - bound_scene_paths):
        problems.append(path + ": manifest exists but scene has no LegacyLightmapBinder")

    print("scenes: %d" % len(report))
    print("legacy lightmap manifests: %d" % len(manifests))
    print("scenes with LegacyLightmapBinder: %d" % len(bound_scene_paths))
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
            "boundScenes": len(bound_scene_paths),
            "manifests": len(manifests),
            "problems": problems,
            "duplicateGuids": duplicates,
        }, indent=1), encoding="utf-8")
        print("\nJSON: " + args.json)


if __name__ == "__main__":
    sys.exit(main())
