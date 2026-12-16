# Static batching in the 6.1.4 project

**Status: offline data audit and manifests done; no Unity run, no scene changed.**
Every number below was measured from this repository (`client/`) on 2026-12-16 and
reproduced by re-running the commands in this file. Nothing is estimated.

## What the problem is

6.1.4 still carries Unity 4 static-batch data that Unity 2021 imports as ordinary
`MeshFilter`/`MeshRenderer` pairs:

- `MeshRenderer.m_SubsetIndices` is a hex array of little-endian `uint32` submesh
  ids that select which pieces of a shared combined mesh this renderer owns;
- the shared meshes are `Combined Mesh (root: scene)` assets whose vertices are in
  combined (batch) space, so only the subset arrays plus the original transforms
  describe the scene.

Imported without that legacy information, a renderer draws the first submeshes of
the combined mesh at already-combined coordinates. The 3.7.0 repository repaired
this with an editor tool (`tools/unity-editor/BlockStrikeGeometryRecovery.cs`) that
splits each renderer's subsets into a standalone mesh. It consumes manifests from
`tools/unity-editor/MapGeometry/*.json`, and those manifests were produced offline
by `tools/build_geometry_manifests.py`. This document covers the 6.1.4 port of the
offline half only.

Scene names need no recovery in 6.1.4: the scenes are already named `Hill.unity`,
`Spleef.unity`, … The 3.7.0 `tools/scene-names.json` and
`tools/recover_scene_names.py` exist because that export only had DES-encrypted
scene file names. Those two tools are intentionally **not** ported — there is
nothing to decrypt here.

## Data as it exists in this repository

| Field | Value |
| --- | --- |
| Scenes under `client/Assets/Levels` | 74 `.unity` |
| Scenes containing `m_SubsetIndices` | 71 |
| Scenes with at least one non-empty subset array | 70 |
| `MeshRenderer` blocks in those scenes | 7 168 |
| Non-empty `m_SubsetIndices` arrays on `MeshRenderer` | 4 185 |
| `m_SubsetIndices` occurrences in total | 7 453 |
| … on `MeshRenderer` (class 23) | 7 168 |
| … on `ParticleSystemRenderer` (class 199) | 274 |
| … on `LineRenderer` (class 120) | 11 |
| Distinct combined meshes referenced | 70 (one per batched scene) |
| Mesh guids not resolvable through `.meta` | 0 |
| Scenes where some subset id is outside the mesh | 0 |
| Scenes where subset count ≠ material count | 0 |
| Renderers with `m_StaticBatchRoot` other than `{fileID: 0}` | 0 |
| Submeshes never selected / selected twice (any scene) | 0 / 0 |
| Largest subset id | 736 (mesh has 737 submeshes, `Spleef`) |
| Most subsets on one renderer | 8 |
| Most vertices used by one renderer | 9 090 |
| Largest combined mesh | 26 519 vertices |
| Baked-lightmap renderers (`m_LightmapIndex` 0) | 2 507 |
| Renderers with `m_LightmapIndex` 254 / 255 | 212 / 1 466 |

The 7 453 count is worth keeping straight: only 4 185 are real static batching.
The extra 285 fields are the same legacy inset array on particle and line
renderers, which the editor repair tool does not touch (it only handles class 23).

Scenes without static batching, and why:

| Scene | Reason |
| --- | --- |
| `Assets/Levels/AwakeScene.unity` | scene has no `m_SubsetIndices` field |
| `Assets/Levels/GDPR.unity` | scene has no `m_SubsetIndices` field |
| `Assets/Levels/Logo.unity` | scene has no `m_SubsetIndices` field |
| `Assets/Levels/Menu.unity` | field present, but every `MeshRenderer` array is empty |

## Vertex layout (this is where a naive decoder breaks)

All 70 meshes are `serializedVersion: 8`, uncompressed (`m_MeshCompression: 0`),
with a 16-bit `m_IndexBuffer` and exactly one interleaved vertex stream. Two
attribute layouts exist:

| `m_StreamCompression` | stride | channels | meshes |
| --- | --- | --- | --- |
| 0 | 60 B | position f32×3, normal f32×3, colour unorm8, uv0 f32×2, uv2 f32×2, tangent f32×4 | 27 |
| 1 | 40 B | position f32×3, normal f16×4, colour unorm8, uv0 f16×2, uv2 f16×2, tangent f16×4 | 43 |

`m_StreamCompression: 1` keeps float32 positions but stores normals, UVs and
tangents as half floats. Decoding UV2 as `<ff` therefore yields denormal garbage
for the 1 201 baked renderers that use the half-float layout. The audit decodes by
the declared channel format (0=float32, 1=float16) and the 3.7.0-style atlas check
then passes **2 507 / 2 507** baked renderers: UV2 already contains the lightmap
atlas rectangle implied by `m_LightmapTilingOffset` (1 306 baked renderers with
float32 UV2, 1 201 with half-float UV2).

## Manifests

`tools/build_geometry_manifests.py` writes to
`tools/unity-editor/MapGeometry/`, i.e. exactly where the 3.7.0 installer
(`Install-GeometryRecovery.ps1`) picks them up and copies them into
`Assets/Editor/BlockStrikeRecovery/MapGeometry` for the editor tool. Names are
`%02d_<scene>.json` in sorted scene-path order, and the contents are
byte-compatible with the 3.7.0 schema:

```json
{"version":1,"sceneName":"Hill",
 "scenePath":"Assets/Levels/Maps/Hunter/Hill/Hill.unity",
 "originalScenePath":"Assets/Levels/Maps/Hunter/Hill/Hill.unity",
 "renderers":[{"rendererId":1552,"filterId":1603,"transformId":801,
   "objectName":"Object002","meshGuid":"9860e5333d65ebd4a811fd0d54af6220",
   "vertexCount":1923,"subMeshCount":47,
   "positionHash":"79d4b06a…","subsets":[43],"indexHash":"93796b14…",
   "batchRootId":0,"lightmapIndex":254,
   "lightmapScaleOffset":[1.0,1.0,0.0,0.0],
   "localPosition":[0.0,0.0,0.0],"localRotation":[0.0,0.0,0.0,1.0],
   "localScale":[1.0,1.0,1.0]}]}
```

Field names, order and types match `BlockStrikeGeometryRecovery.Manifest`/`Record`
exactly; `test_manifest_schema_matches_the_editor_tool` enforces that.

- 74 files, 2 213 597 bytes in total; the three empty manifests are 134 B
  (`GDPR`, `Logo`, `Menu`), `AwakeScene` is 152 B, the largest is
  `34_Spleef.json` at 371 259 B.
- `vertexCount`, `subMeshCount`, `positionHash` are per mesh, not per renderer:
  `positionHash` is SHA-256 of the whole mesh's 12-byte float32 positions, and
  `indexHash` is SHA-256 of the concatenated little-endian `int32` triangle
  indices of the selected subsets — identical to `HashPositions`/`HashIndices` in
  the C# tool.
- `scenePath`/`originalScenePath` are relative to `client/`, the Unity project
  root. 6.1.4 has one project, not an export plus a converted copy, so both point
  at the same file. `SceneFile()` in the C# tool already tries `scenePath` first.

## How to run

```sh
python3 tools/audit_static_batches.py                 # audit every scene, writes .cache/static-batch-audit.json
python3 tools/audit_static_batches.py --scene Hill --objects
python3 tools/build_geometry_manifests.py --all       # regenerate all 74 manifests
python3 tools/build_geometry_manifests.py --scene Hill
cd tools && python3 -m unittest -v test_geometry_manifests test_recovered_scene_geometry
```

Real output of the full audit (11.3 s):

```
scenes: 74, MeshRenderers: 7168, legacy m_SubsetIndices fields: 7453, batched records: 4185
audited scenes: 70, renderers: 4185, meshes: 70, missing submeshes: 0, repeated: 0
max subset id: 736, max submeshes/mesh: 737, max subsets/renderer: 8, max selected vertices: 9090, max mesh vertices: 26519
scenes without static batch:
  Assets/Levels/AwakeScene.unity                          scene has no m_SubsetIndices field
  Assets/Levels/GDPR.unity                                scene has no m_SubsetIndices field
  Assets/Levels/Logo.unity                                scene has no m_SubsetIndices field
  Assets/Levels/Menu.unity                                field present but every MeshRenderer subset array is empty
mesh guids referenced but missing under Assets: 0
report: .cache/static-batch-audit.json (19539 bytes)
```

Real output of a full build (10.1 s):

```
74 scene manifests; 4185 static-batched renderers; 74 files, 2213597 bytes
```

## Determinism

Rebuilding produces the same bytes:

```
$ sha256sum tools/unity-editor/MapGeometry/*.json > /tmp/a
$ python3 tools/build_geometry_manifests.py --all
$ sha256sum -c /tmp/a --quiet && echo identical
identical
$ sha256sum tools/unity-editor/MapGeometry/*.json | sha256sum
d85051994d5c6253db3ab2352e0d07743d588ef2fb076641b3e9c12ed8954093  -
```

Records are emitted in ascending `rendererId` order and keys in a fixed order, so
the files are stable under re-runs and diff cleanly.

## Fail closed

The audit and the builder validate the format and refuse to guess. Verified on a
throwaway copy of `Hill` with injected faults (`/tmp/faultproj`, real `client/`
untouched):

```
$ python3 tools/audit_static_batches.py --scene Assets/Levels/Map/SubsetOutOfRange.unity
Assets/Levels/Map/SubsetOutOfRange.unity: 1 static-batch problem(s)
  renderer 1552: subset(s) [255] outside the mesh's 47 submeshes        # exit 1

$ python3 tools/audit_static_batches.py --scene Assets/Levels/Map/MaterialMismatch.unity
Assets/Levels/Map/MaterialMismatch.unity: 1 static-batch problem(s)
  renderer 1552: 1 subsets but 0 materials                             # exit 1

$ python3 tools/audit_static_batches.py --scene Assets/Levels/Map/Ok.unity
Assets/Mesh/Combined Mesh (root_ scene)_14.asset: unsupported mesh serializedVersion (only the Unity 4 layout is handled)   # exit 1

$ python3 tools/build_geometry_manifests.py --scene Assets/Levels/Map/SubsetOutOfRange.unity
Assets/Levels/Map/SubsetOutOfRange.unity renderer 1552: subset(s) [255] outside the mesh's 47 submeshes   # exit 1
```

(`m_StreamCompression: 3` is rejected the same way.) Compressed meshes, 32-bit
index buffers, multiple vertex streams, non-triangle topology and a non-zero
`m_StaticBatchRoot` are all hard errors, because the editor tool cannot consume
them.

## Tests

`python3 -m unittest -v test_geometry_manifests test_recovered_scene_geometry`
in `tools/`: 7 tests pass, 1 skipped, 42.9 s.

- `test_all_manifests_reproducible_and_order_preserved` — every manifest equals a
  fresh generation, 74 manifests, 4 185 renderers, per-scene spot counts (Hill 45,
  Spleef 736, Pyramids 200, 50Traps 3, Menu/Logo/AwakeScene/GDPR 0).
- `test_manifest_directory_is_exactly_what_the_tool_generates` — no stale files.
- `test_extraction_invariants_for_every_scene` — all 70 batched scenes: every
  submesh selected exactly once, byte-identical vertex records after split.
- `test_manifest_scene_and_component_ids` — ids positive and unique, vectors sized,
  `batchRootId` 0, subsets non-empty.
- `test_manifest_schema_matches_the_editor_tool` — exact key list/types.
- `test_hashes_are_recomputed_from_the_mesh_bytes` — hashes recomputed independently
  for Hill/Spleef/Pyramids.
- `test_manifests_still_match_the_scenes_on_disk` — all 4 185 records compared with
  the current YAML: component ids, game object, mesh guid, subsets, lightmap, STO,
  local transform. This is the offline half of the 3.7.0
  `test_recovered_scene_geometry.py`, adapted because 6.1.4 has not been repaired.
- `test_recovered_scene_geometry.py` — ported as-is in spirit (a repaired renderer
  must keep a persistent reference to `Renderer-<id>.asset` under
  `RecoveredGeometry/MapGeometry-<token>/<scene>/`) and **skipped**: 6.1.4 has no
  `Assets/RecoveredGeometry/MapGeometry-*` yet and no `MeshAtlas.cs`, because the
  editor tool has not been ported or run. It will check the repair result once it
  has been.

## What the editor tool port must change

The manifests are portable, but the 3.7.0 Unity-side tooling is not, verbatim:

1. **Counts.** The installer and `BlockStrikeGeometryRecovery.cs` hardcode 56
   manifests (`$manifests.Count -ne 56`, `files.Length == 56`). 6.1.4 has 74.
2. **Scene names** are the real map names, and they are unique across these 74
   scenes, so `SafeName(sceneName)` folders do not collide. The builder refuses to
   run if that ever changes.
3. `Prefix = "BS608_Recovered_"` and the `[BS608 Recovery]` log tag are 3.7.0
   leftovers — cosmetic, but misleading in 6.1.4 logs.
4. **Lightmap data**: only `m_LightmapIndex: 0` is a real bake. The 3.7.0 logic
   (keep baked UV2, set `lightmapScaleOffset` to identity afterwards, enforce UV2
   inside the atlas rect) remains correct because the invariant holds for all
   2 507 baked renderers, including the half-float layout.
5. **Bit width**: `m_IndexBuffer` is 16-bit, so no combined mesh exceeds 65 535
   vertices; the C# `used.Count <= 65534` guard is intact and no observed renderer
   comes close (max 9 090).
6. Particle and line renderers keep their own legacy `m_SubsetIndices`; the tool
   ignores them, as in 3.7.0.

## Limitations

- No Unity was run and no scene was modified by this work. Import behaviour of
  Unity 2021.3.45f2 for this data is unverified; only the on-disk data is proven.
- Manifest hashes are bound to the exact float32 position bytes and to the 16-bit
  triangle indices of these assets. If Unity re-serializes the meshes with
  different rounding, the C# tool logs a warning and falls back to its index checks.
  That fallback path was not exercised here.
- The audit understands one layout family only (single stream, uncompressed,
  16-bit indices). That is all 70 meshes at the moment, but a future import can
  break it, and then it fails rather than produces a wrong manifest.
- `.cache/static-batch-audit.json` is a local report and is not part of the
  deliverable; only `tools/` and the manifests are.
