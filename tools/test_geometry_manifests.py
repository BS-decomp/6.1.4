"""Regression tests for every static-geometry manifest used by the editor tool.

6.1.4 port of tools/test_geometry_manifests.py from BS-decomp/3.7.0.  The original
read the AssetRipper export ZIP; here the Unity project in client/ is the source of
truth, so nothing external is needed.

The scene -> manifest identity checks at the bottom are the offline half of the
3.7.0 test_recovered_scene_geometry.py: they prove the committed manifests still
describe the .unity files on disk.  The post-repair half lives in
test_recovered_scene_geometry.py and stays skipped until the editor tool runs.
"""
import hashlib
import json
import re
import struct
import unittest
from pathlib import Path

from audit_static_batches import PROJECT, audit, blocks, field, mesh_data, mesh_guid_index, vector
from build_geometry_manifests import OUT_DIR, generate, mappings, output_name

EXPECTED_SCENES = 74
EXPECTED_RENDERERS = 4185
EXPECTED_MESH_RENDERERS = 7168

# Exact field lists of BlockStrikeGeometryRecovery.Manifest / .Record (3.7.0).
MANIFEST_KEYS = ["version", "sceneName", "scenePath", "originalScenePath", "renderers"]
RECORD_KEYS = [
    "rendererId", "filterId", "transformId", "objectName", "meshGuid",
    "vertexCount", "subMeshCount", "positionHash", "subsets", "indexHash",
    "batchRootId", "lightmapIndex", "lightmapScaleOffset",
    "localPosition", "localRotation", "localScale",
]
HEX64 = re.compile(r"^[0-9a-f]{64}$")


class GeometryManifestTests(unittest.TestCase):
    def test_all_manifests_reproducible_and_order_preserved(self):
        names = mappings()
        self.assertEqual(len(names), EXPECTED_SCENES)
        total = 0
        counts = {}
        for index, rel in enumerate(names):
            path = OUT_DIR / output_name(index, rel)
            self.assertTrue(path.is_file(), str(path))
            saved = json.loads(path.read_text())
            self.assertEqual(saved, generate(rel), rel)  # includes position/index/UV2 checks
            self.assertEqual(saved["sceneName"], Path(rel).stem)
            self.assertEqual(saved["scenePath"], rel)
            self.assertNotIn("/", output_name(index, rel))
            counts[saved["sceneName"]] = len(saved["renderers"])
            total += len(saved["renderers"])
        self.assertEqual(total, EXPECTED_RENDERERS)
        self.assertEqual(counts["Hill"], 45)
        self.assertEqual(counts["Spleef"], 736)
        self.assertEqual(counts["Pyramids"], 200)
        self.assertEqual(counts["50Traps"], 3)
        self.assertEqual(counts["Menu"], 0)
        self.assertEqual(counts["Logo"], 0)
        self.assertEqual(counts["AwakeScene"], 0)
        self.assertEqual(counts["GDPR"], 0)

    def test_manifest_directory_is_exactly_what_the_tool_generates(self):
        expected = sorted(output_name(index, rel) for index, rel in enumerate(mappings()))
        self.assertEqual(sorted(path.name for path in OUT_DIR.glob("*.json")), expected)

    def test_extraction_invariants_for_every_scene(self):
        batched = 0
        for rel in mappings():
            report = audit(rel)
            self.assertEqual(sum(len(mesh["missing"]) for mesh in report["coverage"]), 0, rel)
            self.assertEqual(sum(len(mesh["repeated"]) for mesh in report["coverage"]), 0, rel)
            batched += report["renderers"]
        self.assertEqual(batched, EXPECTED_RENDERERS)

    def test_manifest_scene_and_component_ids(self):
        for rel in mappings():
            data = generate(rel)
            self.assertTrue(data["scenePath"].endswith(".unity"))
            self.assertTrue(data["originalScenePath"].endswith(".unity"))
            ids = set()
            for record in data["renderers"]:
                self.assertGreater(record["rendererId"], 0)
                self.assertGreater(record["filterId"], 0)
                self.assertGreater(record["transformId"], 0)
                self.assertEqual(record["batchRootId"], 0)
                self.assertGreater(len(record["subsets"]), 0)
                self.assertEqual(len(record["localPosition"]), 3)
                self.assertEqual(len(record["localRotation"]), 4)
                self.assertEqual(len(record["localScale"]), 3)
                self.assertNotIn(record["rendererId"], ids)
                ids.add(record["rendererId"])

    def test_manifest_schema_matches_the_editor_tool(self):
        for rel in mappings():
            data = generate(rel)
            self.assertEqual(list(data), MANIFEST_KEYS, rel)
            self.assertEqual(data["version"], 1, rel)
            self.assertIsInstance(data["renderers"], list, rel)
            for record in data["renderers"]:
                label = "%s/%d" % (rel, record["rendererId"])
                self.assertEqual(list(record), RECORD_KEYS, label)
                for key in ("rendererId", "filterId", "transformId", "vertexCount",
                            "subMeshCount", "batchRootId", "lightmapIndex"):
                    self.assertIs(type(record[key]), int, label + " " + key)
                self.assertIsInstance(record["objectName"], str, label)
                self.assertTrue(record["objectName"], label + " empty object name")
                self.assertRegex(record["meshGuid"], r"^[0-9a-f]{32}$", label)
                self.assertRegex(record["positionHash"], HEX64, label)
                self.assertRegex(record["indexHash"], HEX64, label)
                self.assertTrue(all(type(s) is int for s in record["subsets"]), label)
                self.assertLess(max(record["subsets"]), record["subMeshCount"], label)
                for key in ("lightmapScaleOffset", "localPosition", "localScale"):
                    self.assertTrue(all(type(v) is float for v in record[key]), label + " " + key)
                self.assertTrue(all(type(v) is float for v in record["localRotation"]), label)

    def test_hashes_are_recomputed_from_the_mesh_bytes(self):
        guid_index = mesh_guid_index()
        for rel, expected in (
            ("Assets/Levels/Maps/Hunter/Hill/Hill.unity", 45),
            ("Assets/Levels/Maps/MiniGames/Spleef/Spleef.unity", 736),
            ("Assets/Levels/Maps/HungerGames/Pyramids/Pyramids.unity", 200),
        ):
            manifest = generate(rel)
            self.assertEqual(len(manifest["renderers"]), expected, rel)
            for record in manifest["renderers"][:4]:
                text = guid_index[record["meshGuid"]].read_text(errors="replace")
                raw, stride, submeshes = mesh_data(text, record["meshGuid"])
                self.assertEqual(record["vertexCount"], len(raw) // stride)
                self.assertEqual(record["subMeshCount"], len(submeshes))
                self.assertEqual(
                    hashlib.sha256(b"".join(raw[i:i + 12] for i in range(0, len(raw), stride))).hexdigest(),
                    record["positionHash"])
                indices = [index for subset in record["subsets"] for index in submeshes[subset]]
                self.assertEqual(
                    hashlib.sha256(struct.pack("<" + "i" * len(indices), *indices)).hexdigest(),
                    record["indexHash"])

    def test_manifests_still_match_the_scenes_on_disk(self):
        mesh_renderers = 0
        for index, rel in enumerate(mappings()):
            manifest = json.loads((OUT_DIR / output_name(index, rel)).read_text())
            objects = blocks((PROJECT / rel).read_text(errors="replace"))
            mesh_renderers += sum(1 for kind, _ in objects.values() if kind == 23)
            for record in manifest["renderers"]:
                label = "%s/%d" % (rel, record["rendererId"])
                self.assertIn(record["rendererId"], objects, label)
                kind, body = objects[record["rendererId"]]
                self.assertEqual(kind, 23, label)
                subset_bytes = bytes.fromhex(field(body, "m_SubsetIndices"))
                self.assertEqual(record["subsets"],
                                 list(struct.unpack("<" + "I" * (len(subset_bytes) // 4), subset_bytes)),
                                 label)
                self.assertEqual(record["lightmapIndex"], int(field(body, "m_LightmapIndex")), label)
                self.assertEqual(record["lightmapScaleOffset"], vector(body, "m_LightmapTilingOffset"), label)

                go = int(re.search(r"fileID: (\d+)", field(body, "m_GameObject"))[1])
                kind, filter_body = objects[record["filterId"]]
                self.assertEqual(kind, 33, label)
                self.assertEqual(
                    int(re.search(r"fileID: (\d+)", field(filter_body, "m_GameObject"))[1]), go, label)
                self.assertEqual(
                    re.search(r"guid: (\w+)", field(filter_body, "m_Mesh"))[1], record["meshGuid"], label)

                kind, transform_body = objects[record["transformId"]]
                self.assertEqual(kind, 4, label)
                self.assertEqual(
                    int(re.search(r"fileID: (\d+)", field(transform_body, "m_GameObject"))[1]), go, label)
                self.assertEqual(record["localPosition"], vector(transform_body, "m_LocalPosition"), label)
                self.assertEqual(record["localRotation"], vector(transform_body, "m_LocalRotation"), label)
                self.assertEqual(record["localScale"], vector(transform_body, "m_LocalScale"), label)
                self.assertEqual(record["objectName"], field(objects[go][1], "m_Name"), label)
        self.assertEqual(mesh_renderers, EXPECTED_MESH_RENDERERS)


if __name__ == "__main__":
    unittest.main()
