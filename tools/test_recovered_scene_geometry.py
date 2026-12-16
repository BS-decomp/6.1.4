"""Offline checks for a completed static-batch repair (6.1.4 port).

Ported from tools/test_recovered_scene_geometry.py in BS-decomp/3.7.0.  The
original asserts that every manifest renderer points at a recovered mesh asset
written by the Unity editor tool and that MeshAtlas clones that asset.

6.1.4 has not been through that editor tool yet: there is no
Assets/RecoveredGeometry/MapGeometry-* and no MeshAtlas.cs.  Until those exist
this test is skipped; test_geometry_manifests.py proves in the meantime that the
manifests still match the unrepaired scenes byte for byte.
"""
import json
import re
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / "client" / "Assets"
MANIFESTS = ROOT / "tools" / "unity-editor" / "MapGeometry"
REPAIRED = sorted(ASSETS.glob("RecoveredGeometry/MapGeometry-*"))


@unittest.skipUnless(REPAIRED, "no repaired geometry yet: run the editor repair tool first")
class RecoveredSceneGeometryTests(unittest.TestCase):
    def test_every_manifest_renderer_keeps_its_persistent_mesh(self):
        guid_paths = {}
        for meta in ASSETS.glob("RecoveredGeometry/MapGeometry-*/*/Renderer-*.asset.meta"):
            guid = re.search(r"(?m)^guid: ([0-9a-f]{32})$", meta.read_text()).group(1)
            self.assertNotIn(guid, guid_paths, str(meta))
            guid_paths[guid] = meta.with_suffix("")

        manifests = sorted(MANIFESTS.glob("*.json"))
        self.assertEqual(len(manifests), 74)
        renderers = 0
        for manifest_file in manifests:
            manifest = json.loads(manifest_file.read_text())
            scene = (ROOT / "client" / manifest["scenePath"]).read_text(errors="replace")
            blocks = {
                int(m.group(2)): (int(m.group(1)), m.group(3))
                for m in re.finditer(r"(?ms)^--- !u!(\d+) &(\d+)\r?\n(.*?)(?=^--- !u!|\Z)", scene)
            }
            for record in manifest["renderers"]:
                renderer_id = record["rendererId"]
                label = manifest["sceneName"] + "/Renderer-" + str(renderer_id)
                self.assertEqual(blocks[renderer_id][0], 23, label)
                kind, filter_body = blocks[record["filterId"]]
                self.assertEqual(kind, 33, label)
                match = re.search(
                    r"(?m)^  m_Mesh: \{fileID: 4300000, guid: ([0-9a-f]{32}), type: 2\}$",
                    filter_body,
                )
                self.assertIsNotNone(match, label + " persistent MeshFilter reference")
                mesh_guid = match.group(1)
                path = guid_paths.get(mesh_guid)
                self.assertIsNotNone(path, label + " recovered mesh asset")
                self.assertEqual(path.name, "Renderer-" + str(renderer_id) + ".asset", label)
                self.assertEqual(path.parent.name, manifest["sceneName"], label)
                self.assertTrue(path.is_file(), label)
                renderers += 1
        self.assertEqual(
            renderers, sum(len(json.loads(path.read_text())["renderers"]) for path in manifests))


if __name__ == "__main__":
    unittest.main()
