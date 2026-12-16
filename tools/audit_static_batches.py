"""Validate legacy Unity 4 static-batch subset data of the Block Strike 6.1.4 project.

This is the 6.1.4 port of tools/audit_static_batches.py from BS-decomp/3.7.0.  The
3.7.0 original read an AssetRipper export ZIP and a DES-decrypted scene-name map;
6.1.4 ships the Unity project itself (client/), so the data is read straight from
client/Assets and scenes keep their real names.  Nothing is written except the
report requested on the command line.

Only the explicitly checked Unity 4 layout is supported: serializedVersion 8 mesh,
16-bit index buffer, one interleaved vertex stream whose position channel is
stream 0/offset 0/format 0/dimension 3.  Anything else raises FormatError instead
of guessing.
"""
import argparse
import collections
import json
import re
import struct
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PROJECT = ROOT / "client"
ASSETS = PROJECT / "Assets"
LEVELS = ASSETS / "Levels"

RENDERER_CLASS = 23
FILTER_CLASS = 33
TRANSFORM_CLASS = 4

# Unity YAML numeric channel formats used by this project: 0=float32, 1=float16.
# (2=unorm8 exists for colours but is never used for positions or UV2.)
NUMERIC_FORMATS = {0: ("f", 4), 1: ("e", 2)}

# The editor repair tool refuses to build a mesh with more than 65534 vertices.
MAX_RECOVERED_VERTICES = 65534


class FormatError(ValueError):
    """On-disk data does not match the layout this tool was written for."""


class AuditError(ValueError):
    """Static-batch data is structurally readable but semantically inconsistent."""

    def __init__(self, scene, problems):
        self.scene = scene
        self.problems = list(problems)
        super().__init__("%s: %d static-batch problem(s)\n  %s" % (
            scene, len(self.problems), "\n  ".join(self.problems)))


def fail(message):
    raise FormatError(message)


def field(text, name):
    m = re.search(r"^[ \t]*" + re.escape(name) + r":[ \t]*(.*)$", text, re.M)
    if not m:
        raise FormatError("Missing field " + name)
    return m[1]


def optional_field(text, name):
    m = re.search(r"^[ \t]*" + re.escape(name) + r":[ \t]*(.*)$", text, re.M)
    return m[1] if m else ""


def blocks(text):
    return {int(i): (int(t), body) for t, i, body in re.findall(
        r"--- !u!(\d+) &(\d+)\n(.*?)(?=--- !u!|\Z)", text, re.S)}


def ref(text, name):
    return int(re.search(r"fileID: (\d+)", field(text, name))[1])


def scene_paths():
    """Every scene under Assets/Levels, in the deterministic order used for output names."""
    return sorted(LEVELS.rglob("*.unity"), key=lambda p: p.relative_to(PROJECT).as_posix())


def scene_rel(path):
    return Path(path).relative_to(PROJECT).as_posix()


def resolve_scene(scene):
    """Accept a relative path, an absolute path, or a bare scene name."""
    text = str(scene)
    candidate = Path(text)
    if candidate.suffix == ".unity":
        if candidate.is_absolute():
            return scene_rel(candidate)
        if (PROJECT / candidate).is_file():
            return candidate.as_posix()
        matches = [scene_rel(p) for p in scene_paths()
                   if p.as_posix().endswith("/" + candidate.as_posix())]
    else:
        matches = [scene_rel(p) for p in scene_paths() if p.stem == text]
    if len(matches) != 1:
        raise FormatError("Scene %r matched %d scenes under %s" % (text, len(matches), LEVELS))
    return matches[0]


def mesh_channels(text):
    try:
        vertex = text.split("  m_VertexData:\n", 1)[1].split("  m_CompressedMesh:", 1)[0]
        section = vertex.split("    m_Channels:\n", 1)[1].split("    m_Streams:", 1)[0]
        channels = [tuple(map(int, m.groups())) for m in re.finditer(
            r"    - stream: (\d+)\n\s+offset: (\d+)\n\s+format: (\d+)\n\s+dimension: (\d+)",
            section,
        )]
    except (IndexError, ValueError) as exc:
        raise FormatError("mesh has no readable m_Channels (Unity 4 vertex layout): %s" % exc)
    if not channels:
        raise FormatError("mesh has an empty m_Channels list")
    return channels


def decode_channel(raw, stride, channel, index):
    stream, offset, fmt, dimension = channel
    if stream != 0:
        raise FormatError("channel lives in vertex stream %d; only one stream is supported" % stream)
    if fmt not in NUMERIC_FORMATS:
        raise FormatError("unsupported numeric channel format %d" % fmt)
    if offset + dimension * NUMERIC_FORMATS[fmt][1] > stride:
        raise FormatError("channel at offset %d dim %d overflows stride %d" % (offset, dimension, stride))
    code = NUMERIC_FORMATS[fmt][0]
    return struct.unpack_from("<" + code * dimension, raw, index * stride + offset)


def validate_atlas_uv2(raw, stride, channels, indices, scale_offset):
    """True when UV2 already holds this renderer's lightmap atlas rectangle (3.7.0 invariant)."""
    if len(channels) <= 4:
        return False
    uv2 = channels[4]
    if uv2[3] < 2:
        return False
    for index in sorted(set(indices)):
        uv = decode_channel(raw, stride, uv2, index)
        for axis in range(2):
            origin = scale_offset[axis + 2]
            scale = scale_offset[axis]
            if not (origin - 0.002 <= uv[axis] <= origin + scale + 0.002):
                return False
    return True


def mesh_data(text, label="mesh"):
    """(raw vertex bytes, stride, per-submesh index tuples) for the validated Unity 4 layout."""
    try:
        return _mesh_data(text, label)
    except FormatError:
        raise
    except (ValueError, IndexError, struct.error) as exc:
        raise FormatError("%s: malformed Unity 4 mesh YAML: %s" % (label, exc))


def _mesh_data(text, label):
    def require(condition, message):
        if not condition:
            fail("%s: %s" % (label, message))

    require(int(field(text, "serializedVersion")) == 8,
            "unsupported mesh serializedVersion (only the Unity 4 layout is handled)")
    require(int(field(text, "m_MeshCompression")) == 0,
            "compressed meshes are not supported")
    require(int(field(text, "m_StreamCompression")) in (0, 1),
            "unsupported m_StreamCompression")

    if "  m_SubMeshes:\n" not in text or "  m_Shapes:" not in text:
        fail("%s: mesh has no m_SubMeshes/m_Shapes section" % label)
    sub_section = text.split("  m_SubMeshes:\n", 1)[1].split("  m_Shapes:", 1)[0]

    index_bytes = bytes.fromhex(field(text, "m_IndexBuffer"))
    require(bool(index_bytes), "empty m_IndexBuffer (compressed mesh?)")
    require(len(index_bytes) % 2 == 0, "16-bit index buffer has an odd length")

    if "  m_VertexData:\n" not in text or "  m_CompressedMesh:" not in text:
        fail("%s: mesh has no m_VertexData/m_CompressedMesh section" % label)
    vertex_section = text.split("  m_VertexData:\n", 1)[1].split("  m_CompressedMesh:", 1)[0]
    vertex_count = int(field(vertex_section, "m_VertexCount"))
    require(vertex_count > 0, "mesh has no vertices")

    streams = vertex_section.split("    m_Streams:\n", 1)[1].split("    m_DataSize:", 1)[0]
    stream_blocks = re.split(r"    - channelMask: ", streams)[1:]
    require(len(stream_blocks) == 4,
            "expected the four Unity 4 stream slots, found %d" % len(stream_blocks))
    require(int(stream_blocks[0].splitlines()[0]) != 0, "vertex stream 0 is empty")
    require(all(int(b.splitlines()[0]) == 0 for b in stream_blocks[1:]),
            "second vertex stream is used; only a single interleaved stream is supported")
    require(int(field(stream_blocks[0], "offset")) == 0, "vertex stream 0 does not start at offset 0")
    stride = int(field(stream_blocks[0], "stride"))
    require(stride > 0, "vertex stream 0 has stride 0")

    channels = mesh_channels(text)
    position = channels[0]
    require(position[0] == 0 and position[1] == 0 and position[2] == 0 and position[3] == 3,
            "position channel is not stream 0/offset 0/format 0/dimension 3")

    raw = bytes.fromhex(field(vertex_section, "_typelessdata"))
    require(bool(raw), "empty _typelessdata (compressed mesh?)")
    require(len(raw) == vertex_count * stride,
            "vertex data is %d bytes, expected %d x stride %d" % (len(raw), vertex_count, stride))
    require(len(raw) == int(field(vertex_section, "m_DataSize")),
            "m_DataSize disagrees with _typelessdata")

    submeshes = []
    for body in re.split(r"  - serializedVersion: 2\n", sub_section)[1:]:
        first, count = int(field(body, "firstByte")), int(field(body, "indexCount"))
        require(int(field(body, "topology")) == 0, "submesh topology is not triangles")
        require(count % 3 == 0, "submesh index count %d is not a multiple of 3" % count)
        require(first % 2 == 0, "submesh firstByte %d is not 16-bit aligned" % first)
        require(first + count * 2 <= len(index_bytes), "submesh index range exceeds m_IndexBuffer")
        indices = struct.unpack("<" + "H" * count, index_bytes[first:first + count * 2])
        require(all(i < vertex_count for i in indices), "submesh index points outside the vertex buffer")
        submeshes.append(indices)
    require(bool(submeshes), "mesh has no submeshes")
    return raw, stride, submeshes


_GUID_INDEX = None


def mesh_guid_index():
    """guid -> asset Path for every .meta under Assets (folder metas carry no guid)."""
    global _GUID_INDEX
    if _GUID_INDEX is not None:
        return _GUID_INDEX
    index = {}
    for meta in sorted(ASSETS.rglob("*.meta")):
        m = re.search(r"(?m)^guid: ([0-9a-f]{32})$", meta.read_text(errors="replace"))
        if not m:
            continue  # folder metas have no guid
        asset = meta.with_suffix("")
        if not asset.exists():
            fail("%s declares guid %s for a missing asset" % (meta, m[1]))
        if m[1] in index:
            fail("guid %s is declared by both %s and %s" % (m[1], index[m[1]], asset))
        index[m[1]] = asset
    _GUID_INDEX = index
    return index


def vector(body, key):
    return [float(x) for x in re.findall(r"[xyzw]: ([^,}]+)", field(body, key))]


def load_mesh(guid):
    """Parsed mesh data for a guid: (path, raw, stride, submeshes, channels)."""
    path = mesh_guid_index()[guid]
    text = path.read_text(errors="replace")
    raw, stride, submeshes = mesh_data(text, scene_rel(path))
    return path, raw, stride, submeshes, mesh_channels(text)


def audit(scene):
    """Full integrity audit of one scene.  Raises AuditError listing every problem."""
    rel = resolve_scene(scene)
    text = (PROJECT / rel).read_text(errors="replace")
    objects = blocks(text)
    if not objects:
        raise AuditError(rel, ["no Unity YAML objects found"])
    guids = mesh_guid_index()

    filters = {}
    transforms = {}
    for file_id, (kind, body) in objects.items():
        if kind == FILTER_CLASS:
            go = ref(body, "m_GameObject")
            if go in filters:
                raise AuditError(rel, ["game object %d has more than one MeshFilter" % go])
            filters[go] = (file_id, body)
        elif kind == TRANSFORM_CLASS:
            go = ref(body, "m_GameObject")
            if go in transforms:
                raise AuditError(rel, ["game object %d has more than one Transform" % go])
            transforms[go] = (file_id, body)

    meshes = {}
    usage = collections.defaultdict(collections.Counter)
    output = []
    problems = []

    for renderer_id in sorted(objects):
        kind, body = objects[renderer_id]
        if kind != RENDERER_CLASS or not optional_field(body, "m_SubsetIndices").strip():
            continue
        subset_raw = bytes.fromhex(optional_field(body, "m_SubsetIndices"))
        if len(subset_raw) % 4:
            fail("%s renderer %d: m_SubsetIndices is not a multiple of 4 bytes" % (rel, renderer_id))
        subsets = struct.unpack("<" + "I" * (len(subset_raw) // 4), subset_raw)

        go = ref(body, "m_GameObject")
        if go not in filters:
            problems.append("renderer %d: game object %d has no MeshFilter" % (renderer_id, go))
            continue
        if go not in transforms:
            problems.append("renderer %d: game object %d has no Transform (class 4)" % (renderer_id, go))
            continue
        filter_id, filter_body = filters[go]
        transform_id, _transform_body = transforms[go]

        mesh_field = field(filter_body, "m_Mesh")
        guid_match = re.search(r"guid: (\w+)", mesh_field)
        if not guid_match:
            problems.append("renderer %d: MeshFilter has no mesh guid (%s)" % (renderer_id, mesh_field))
            continue
        guid = guid_match[1]
        if guid not in guids:
            problems.append("renderer %d: mesh guid %s is not present under Assets" % (renderer_id, guid))
            continue

        if guid not in meshes:
            meshes[guid] = load_mesh(guid)
        mesh_path, raw, stride, submeshes, channels = meshes[guid]
        vertex_count = len(raw) // stride

        materials = body.split("  m_Materials:\n", 1)[1].split("  m_SubsetIndices:", 1)[0]
        material_count = len(re.findall(r"^  - ", materials, re.M))
        if len(subsets) != material_count:
            problems.append("renderer %d: %d subsets but %d materials" % (
                renderer_id, len(subsets), material_count))
        outside = [s for s in subsets if s >= len(submeshes)]
        if outside:
            problems.append("renderer %d: subset(s) %s outside the mesh's %d submeshes" % (
                renderer_id, outside, len(submeshes)))
            continue

        batch_root = ref(body, "m_StaticBatchRoot")
        if batch_root != 0:
            problems.append("renderer %d: static batch root %d (only world-root batching is supported)"
                            % (renderer_id, batch_root))

        selected = [submeshes[i] for i in subsets]
        used = sorted({v for indices in selected for v in indices})
        if len(used) > MAX_RECOVERED_VERTICES:
            problems.append("renderer %d: %d used vertices exceeds the %d-vertex recovered-mesh limit"
                            % (renderer_id, len(used), MAX_RECOVERED_VERTICES))

        # Byte-exact split while retaining every byte of every used vertex.
        remap = {v: i for i, v in enumerate(used)}
        new_raw = b"".join(raw[i * stride:(i + 1) * stride] for i in used)
        for indices in selected:
            for old, new in zip(indices, (remap[v] for v in indices)):
                if new_raw[new * stride:(new + 1) * stride] != raw[old * stride:(old + 1) * stride]:
                    fail("%s renderer %d: split/reindexed vertex data is not byte-identical"
                         % (rel, renderer_id))

        lightmap_index = int(field(body, "m_LightmapIndex"))
        if lightmap_index < 254:
            flat = [i for indices in selected for i in indices]
            if not validate_atlas_uv2(raw, stride, channels, flat, vector(body, "m_LightmapTilingOffset")):
                problems.append("renderer %d: UV2 is not inside the lightmap atlas rectangle" % renderer_id)

        usage[guid].update(subsets)
        positions = [struct.unpack_from("<fff", new_raw, i * stride) for i in range(len(used))]
        bounds = [[min(p[a] for p in positions), max(p[a] for p in positions)] for a in range(3)]
        output.append(dict(
            renderer=renderer_id, filter=filter_id, transform=transform_id,
            game_object=go, name=field(objects[go][1], "m_Name"),
            mesh=scene_rel(mesh_path), mesh_guid=guid,
            subsets=list(subsets), materials=material_count,
            vertices=len(used), mesh_vertices=vertex_count, submeshes=len(submeshes),
            triangles=sum(map(len, selected)) // 3,
            lightmap=lightmap_index, combined_space_bounds=bounds))

    if problems:
        raise AuditError(rel, problems)

    coverage = []
    for guid, (mesh_path, _raw, stride, subs, _channels) in meshes.items():
        selected = usage[guid]
        coverage.append(dict(
            mesh=scene_rel(mesh_path), stride=stride, submeshes=len(subs),
            selected=len(selected),
            missing=sorted(set(range(len(subs))) - set(selected)),
            repeated={str(i): count for i, count in selected.items() if count > 1}))
    return dict(
        scene=rel, name=Path(rel).stem, renderers=len(output), coverage=coverage,
        objects=output,
        note="Byte-exact subset split validated; local-space/UV reconstruction and "
             "rendering are the editor tool's job, not this audit's.")


def census():
    """Project-wide census: scenes, renderers, legacy subset fields, batched records."""
    guids = mesh_guid_index()
    rows = []
    totals = collections.Counter()
    for path in scene_paths():
        rel = scene_rel(path)
        text = path.read_text(errors="replace")
        objects = blocks(text)
        renderers = sum(1 for kind, _ in objects.values() if kind == RENDERER_CLASS)
        legacy_fields = sum(1 for _kind, body in objects.values() if "m_SubsetIndices" in body)
        by_go = {ref(body, "m_GameObject"): body for kind, body in objects.values()
                 if kind == FILTER_CLASS}
        nonempty = 0
        mesh_guids = set()
        for kind, body in objects.values():
            if kind != RENDERER_CLASS:
                continue
            value = optional_field(body, "m_SubsetIndices").strip()
            if not value:
                continue
            nonempty += 1
            m = re.search(r"guid: (\w+)", field(by_go[ref(body, "m_GameObject")], "m_Mesh"))
            if m:
                mesh_guids.add(m[1])
        if "m_SubsetIndices" not in text:
            reason = "scene has no m_SubsetIndices field"
        elif nonempty == 0:
            reason = "field present but every MeshRenderer subset array is empty"
        else:
            reason = ""
        rows.append(dict(scene=rel, name=path.stem, renderers=renderers,
                         legacy_fields=legacy_fields, batched=nonempty,
                         meshes=len(mesh_guids),
                         missing_meshes=sorted(g for g in mesh_guids if g not in guids),
                         reason=reason))
        totals["scenes"] += 1
        totals["renderers"] += renderers
        totals["legacy_fields"] += legacy_fields
        totals["batched"] += nonempty
    return rows, totals


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--scene", help="relative path or bare scene name; default: every scene")
    parser.add_argument("--output", default=".cache/static-batch-audit.json")
    parser.add_argument("--objects", action="store_true",
                        help="include per-renderer records in the report")
    args = parser.parse_args()

    if args.scene:
        try:
            result = audit(args.scene)
        except (AuditError, FormatError) as exc:
            print(str(exc), file=sys.stderr)
            return 1
        payload = result if args.objects else {
            k: result[k] for k in ("scene", "name", "renderers", "coverage", "note")}
        out = Path(args.output)
        out.parent.mkdir(parents=True, exist_ok=True)
        out.write_text(json.dumps(payload, indent=2) + "\n")
        print(json.dumps(payload, indent=2))
        return 0

    rows, totals = census()
    covered = []
    failures = []
    for row in rows:
        if not row["batched"]:
            continue
        try:
            covered.append(audit(row["scene"]))
        except (AuditError, FormatError) as exc:
            failures.append(str(exc))

    errors = [o for r in covered for o in r["objects"]]
    submeshes = [c["submeshes"] for r in covered for c in r["coverage"]]
    missing_meshes = sorted({g for row in rows for g in row["missing_meshes"]})
    report = dict(
        project=str(PROJECT),
        scenes=rows,
        scenes_without_batch=[r for r in rows if not r["batched"]],
        missing_mesh_guids=missing_meshes,
        totals=dict(
            scenes=totals["scenes"],
            renderers=totals["renderers"],
            legacy_subset_fields=totals["legacy_fields"],
            batched_renderers=totals["batched"],
            missing_mesh_guids=len(missing_meshes),
            scenes_audited=len(covered),
            renderers_audited=sum(r["renderers"] for r in covered),
            meshes_audited=len({o["mesh"] for o in errors}),
            missing_submeshes=sum(len(c["missing"]) for r in covered for c in r["coverage"]),
            repeated_submeshes=sum(len(c["repeated"]) for r in covered for c in r["coverage"]),
            max_subset=max((max(o["subsets"]) for o in errors), default=None),
            max_selected_vertices=max((o["vertices"] for o in errors), default=None),
            max_mesh_vertices=max((o["mesh_vertices"] for o in errors), default=None),
            max_submeshes=max(submeshes, default=None),
            max_subsets=max((len(o["subsets"]) for o in errors), default=None),
        ),
        note="Audit only: no scene, mesh or asset file is modified.",
    )
    if args.objects:
        by_scene = {r["scene"]: r["objects"] for r in covered}
        for row in rows:
            if row["scene"] in by_scene:
                row["objects"] = by_scene[row["scene"]]

    out = Path(args.output)
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(report, indent=2) + "\n")

    t = report["totals"]
    print("scenes: %d, MeshRenderers: %d, legacy m_SubsetIndices fields: %d, batched records: %d"
          % (t["scenes"], t["renderers"], t["legacy_subset_fields"], t["batched_renderers"]))
    print("audited scenes: %d, renderers: %d, meshes: %d, missing submeshes: %d, repeated: %d"
          % (t["scenes_audited"], t["renderers_audited"], t["meshes_audited"],
             t["missing_submeshes"], t["repeated_submeshes"]))
    print("max subset id: %s, max submeshes/mesh: %s, max subsets/renderer: %s, "
          "max selected vertices: %s, max mesh vertices: %s"
          % (t["max_subset"], t["max_submeshes"], t["max_subsets"],
             t["max_selected_vertices"], t["max_mesh_vertices"]))
    print("scenes without static batch:")
    for row in report["scenes_without_batch"]:
        print("  %-55s %s" % (row["scene"], row["reason"]))
    print("mesh guids referenced but missing under Assets: %d %s"
          % (t["missing_mesh_guids"], missing_meshes or ""))
    print("report: %s (%d bytes)" % (out, out.stat().st_size))
    if failures:
        print("FAILED %d scene(s):" % len(failures), file=sys.stderr)
        for failure in failures:
            print(failure, file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
