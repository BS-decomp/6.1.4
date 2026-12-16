#!/usr/bin/env python3
"""Ф3: офлайн-проверка восстановления главного меню (NGUI-атласы, Menu.unity, TimerManager, камера неба)."""
import hashlib
import os
import re
import struct
import sys
from collections import Counter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ASSETS = os.path.join(ROOT, "client", "Assets")
MENU = os.path.join(ASSETS, "Levels", "Menu.unity")
TIMER_SCRIPT_GUID = "b04f9ae90ba0d7a75435780b4558c0c6"
TIMER_SCRIPT_PATH = "Assets/Scripts/Assembly-CSharp/TimerManager.cs"
EXPECT_CAM_DEPTHS = [-2.0, -1.0, -0.2, -0.15, -0.1, 0.0, 10.0]
EXPECT_ROOTS = 8
EXPECT_ATLAS_REFS = 621

# префаб -> (материал .mat, текстура .png, ожидаемый размер, ожидаемый md5)
ATLASES = {
    "Assets/GameObject/UI Atlas.prefab": (
        "Assets/Material/UI Atlas.mat",
        "Assets/Texture2D/UI Atlas.png",
        (512, 512),
        "d1a72f979672759e9f7a44b47ef07f7a",
    ),
    "Assets/GameObject/StickersAtlas.prefab": (
        "Assets/Material/StickersAtlas.mat",
        "Assets/Texture2D/StickersAtlas.png",
        (512, 256),
        None,
    ),
    "Assets/GameObject/WeaponsAtlas.prefab": (
        "Assets/Material/WeaponsAtlas.mat",
        "Assets/Texture2D/WeaponsAtlas.png",
        (2048, 1024),
        None,
    ),
}

fails = []


def check(cond, msg):
    print(("ok   " if cond else "FAIL ") + msg)
    if not cond:
        fails.append(msg)


def read(rel):
    if rel.startswith("Assets/"):
        rel = rel[len("Assets/"):]
    with open(os.path.join(ASSETS, rel), encoding="utf-8", errors="replace") as f:
        return f.read()


def meta_guid(rel):
    m = re.search(r"(?m)^guid: (\w+)", read(rel + ".meta"))
    return m.group(1) if m else None


def build_guid_map():
    gmap = {}
    for d, _, files in os.walk(ASSETS):
        for f in files:
            if f.endswith(".meta"):
                p = os.path.join(d, f)
                with open(p, encoding="utf-8", errors="ignore") as fh:
                    m = re.search(r"(?m)^guid: (\w+)", fh.read())
                if m:
                    gmap[m.group(1)] = os.path.relpath(p[:-5], os.path.dirname(ASSETS)).replace(os.sep, "/")
    return gmap


def png_size(path):
    with open(path, "rb") as f:
        head = f.read(24)
    if head[:8] != b"\x89PNG\r\n\x1a\n" or head[12:16] != b"IHDR":
        return None
    return struct.unpack(">II", head[16:24])


def parse_sprites(text):
    out = []
    pat = re.compile(
        r"- name: ([^\n]+)\n    x: (-?\d+)\n    y: (-?\d+)\n    width: (\d+)\n    height: (\d+)"
    )
    for m in pat.finditer(text):
        out.append((m.group(1), int(m.group(2)), int(m.group(3)), int(m.group(4)), int(m.group(5))))
    return out


def material_ref(text, field="material"):
    m = re.search(r"(?m)^  %s: \{fileID: \d+, guid: (\w+), type: \d\}" % field, text)
    return m.group(1) if m else None


def main():
    gmap = build_guid_map()
    tex_cache = {}

    for prefab_rel, (mat_rel, tex_rel, exp_size, exp_md5) in ATLASES.items():
        print("-- " + prefab_rel)
        prefab = read(prefab_rel)
        mat_guid = meta_guid(mat_rel)
        mat = read(mat_rel)
        tex_guid = meta_guid(tex_rel)
        shader_guid = re.search(r"m_Shader: \{fileID: \d+, guid: (\w+)", mat).group(1)

        pmat = material_ref(prefab, "material")
        check(pmat == mat_guid, "%s material=%s (ожидался %s)" % (prefab_rel, pmat, mat_guid))
        main_tex = re.search(
            r"name: _MainTex\n(?:.*\n){0,3}?\s+m_Texture: \{fileID: \d+, guid: (\w+)", mat
        )
        main_tex = main_tex.group(1) if main_tex else None
        check(main_tex == tex_guid, "%s _MainTex=%s -> %s (ожидалась текстура %s)" % (
            mat_rel, main_tex, gmap.get(main_tex), tex_rel))
        check(gmap.get(main_tex) == tex_rel, "текстура материала совпадает с %s" % tex_rel)
        shader_path = gmap.get(shader_guid)
        check(bool(shader_path), "%s m_Shader=%s -> %s" % (mat_rel, shader_guid, shader_path))

        tex_abs = os.path.join(ROOT, "client", tex_rel)
        size = png_size(tex_abs) if os.path.exists(tex_abs) else None
        with open(tex_abs, "rb") as f:
            md5 = hashlib.md5(f.read()).hexdigest()
        check(size == exp_size, "%s размер %s (ожидался %s)" % (tex_rel, size, exp_size))
        if exp_md5 is not None:
            check(md5 == exp_md5, "%s md5=%s (ожидался %s)" % (tex_rel, md5, exp_md5))
        else:
            print("info %s md5=%s" % (tex_rel, md5))
        tex_cache[tex_rel] = size

        rep_guid = material_ref(prefab, "mReplacement")
        rep_rel = gmap.get(rep_guid)
        check(bool(rep_rel), "%s mReplacement=%s -> %s" % (prefab_rel, rep_guid, rep_rel))
        if rep_rel:
            rep = read(rep_rel)
            rmat = material_ref(rep, "material")
            check(rmat == mat_guid, "%s material=%s (ожидался %s)" % (rep_rel, rmat, mat_guid))
            sprites = parse_sprites(rep)
            w, h = exp_size
            bad = [s for s in sprites if s[1] < 0 or s[2] < 0 or s[1] + s[3] > w or s2_bad(s, h)]
            msg = "%s спрайтов=%d вне %dx%d=%d" % (rep_rel, len(sprites), w, h, len(bad))
            if prefab_rel in ("Assets/GameObject/UI Atlas.prefab", "Assets/GameObject/StickersAtlas.prefab"):
                check(bool(sprites) and not bad, msg)
            else:
                print(("warn " if bad else "ok   ") + msg + " (вне меню, не блокирует Ф3)")
        legacy = parse_sprites(prefab)
        w, h = exp_size
        legacy_bad = [s for s in legacy if s[1] < 0 or s[2] < 0 or s[1] + s[3] > w or s2_bad(s, h)]
        print("info %s legacy mSprites=%d, вне %dx%d=%d (перекрываются mReplacement)" % (
            prefab_rel, len(legacy), w, h, len(legacy_bad)))

    print("-- Menu.unity")
    check(gmap.get(TIMER_SCRIPT_GUID) == TIMER_SCRIPT_PATH,
          "guid TimerManager %s -> %s" % (TIMER_SCRIPT_GUID, gmap.get(TIMER_SCRIPT_GUID)))
    menu = read("Levels/Menu.unity")
    blocks = {}
    for m in re.finditer(r"--- !u!(\d+) &(\d+)\n(.*?)(?=\n--- !u!|\Z)", menu, re.S):
        blocks[int(m.group(2))] = (int(m.group(1)), m.group(3))

    rs = [t for c, t in blocks.values() if c == 104]
    check(len(rs) == 1, "RenderSettings блоков=%d" % len(rs))
    rs = rs[0] if rs else ""
    for pat, label in [
        (r"(?m)^  serializedVersion: 9$", "serializedVersion 9"),
        (r"(?m)^  m_AmbientSkyColor: \{r: 0\.6117647, g: 0\.68235296, b: 0\.78431374, a: 1\}$", "AmbientSkyColor"),
        (r"(?m)^  m_AmbientEquatorColor: \{r: 0\.6117647, g: 0\.68235296, b: 0\.78431374, a: 1\}$", "AmbientEquatorColor"),
        (r"(?m)^  m_AmbientGroundColor: \{r: 0\.6117647, g: 0\.68235296, b: 0\.78431374, a: 1\}$", "AmbientGroundColor"),
        (r"(?m)^  m_AmbientIntensity: 1$", "AmbientIntensity 1"),
        (r"(?m)^  m_AmbientMode: 3$", "AmbientMode 3"),
        (r"(?m)^  m_SubtractiveShadowColor: \{r: 0\.42, g: 0\.478, b: 0\.627, a: 1\}$", "SubtractiveShadowColor"),
        (r"(?m)^  m_DefaultReflectionMode: 0$", "DefaultReflectionMode 0"),
        (r"(?m)^  m_SpotCookie: \{fileID: 10001, guid: 0000000000000000e000000000000000, type: 0\}$", "SpotCookie builtin"),
    ]:
        check(bool(re.search(pat, rs)), "RenderSettings " + label)

    father = {}
    for fid, (c, t) in blocks.items():
        if c == 4:
            m = re.search(r"m_Father: \{fileID: (\d+)\}", t)
            father[fid] = int(m.group(1)) if m else 0
    roots = []
    for fid, (c, t) in blocks.items():
        if c == 1:
            tr = None
            for cf, (cc, tt) in blocks.items():
                if cc == 4 and re.search(r"m_GameObject: \{fileID: %d\}" % fid, tt) and tt:
                    tr = cf
                    break
            if tr is not None and father.get(tr) == 0:
                nm = re.search(r"(?m)^  m_Name: (.*)", t)
                roots.append((fid, nm.group(1) if nm else "?", tr))
    print("info roots=%d: %s" % (len(roots), ", ".join(r[1] for r in roots)))
    check(len(roots) == EXPECT_ROOTS, "корневых GameObject=%d (ожидалось %d)" % (len(roots), EXPECT_ROOTS))

    tm = [r for r in roots if r[1] == "TimerManager"]
    check(len(tm) == 1, "корневой TimerManager=%d" % len(tm))
    if tm:
        go_txt = blocks[tm[0][0]][1]
        check(re.search(r"(?m)^  m_IsActive: 1$", go_txt) is not None, "TimerManager active=1")
        check(re.search(r"(?m)^  m_Layer: 0$", go_txt) is not None, "TimerManager layer=0")
        tmb = [t for c, t in blocks.values() if c == 114 and
               re.search(r"m_GameObject: \{fileID: %d\}" % tm[0][0], t)]
        check(len(tmb) == 1 and
              re.search(r"m_Script: \{fileID: 11500000, guid: %s, type: 3\}" % TIMER_SCRIPT_GUID, tmb[0] or "") is not None,
              "TimerManager Script guid=%s" % TIMER_SCRIPT_GUID)
        check(bool(tmb) and re.search(r"(?m)^  eventCount: 0$", tmb[0]) is not None,
              "TimerManager eventCount=0")

    sky = [r for r in roots if r[1] == "Camera"]
    check(len(sky) == 1, "корневая камера неба Camera=%d" % len(sky))
    if sky:
        go_txt = blocks[sky[0][0]][1]
        check(re.search(r"(?m)^  m_Layer: 15$", go_txt) is not None, "sky Camera layer=15")
        check(re.search(r"(?m)^  m_IsActive: 1$", go_txt) is not None, "sky Camera active=1")
        cam = [t for c, t in blocks.values() if c == 20 and
               re.search(r"m_GameObject: \{fileID: %d\}" % sky[0][0], t)]
        check(len(cam) == 1, "sky Camera компонент=%d" % len(cam))
        if cam:
            for pat, label in [
                (r"(?m)^  m_Enabled: 1$", "enabled=1"),
                (r"(?m)^  m_ClearFlags: 2$", "clearFlags=2 (SolidColor)"),
                (r"(?m)^  m_BackGroundColor: \{r: 0\.67058825, g: 0\.8509804, b: 0\.8901961, a: 0\.019607844\}$", "backgroundColor"),
                (r"(?m)^  m_Depth: -2$", "depth=-2"),
                (r"(?m)^  m_CullingMask:\n    serializedVersion: 2\n    m_Bits: 32768$", "cullingMask=32768"),
                (r"(?m)^  near clip plane: 0\.3$", "near=0.3"),
                (r"(?m)^  far clip plane: 350$", "far=350"),
            ]:
                check(bool(re.search(pat, cam[0])), "sky Camera " + label)

    cams = []
    for fid, (c, t) in blocks.items():
        if c == 20:
            go = re.search(r"m_GameObject: \{fileID: (\d+)\}", t)
            nm = re.search(r"(?m)^  m_Name: (.*)", blocks[int(go.group(1))][1]).group(1)
            dep = float(re.search(r"m_Depth: ([-\d.]+)", t).group(1))
            cams.append((dep, nm))
    cams.sort()
    print("info cameras(depth): " + ", ".join("%s=%g" % (n, d) for d, n in cams))
    check([d for d, _ in cams] == EXPECT_CAM_DEPTHS,
          "порядок камер depths=%s (ожидалось %s)" % ([d for d, _ in cams], EXPECT_CAM_DEPTHS))

    refs = re.findall(r"(?m)^  mAtlas: \{fileID: \d+, guid: (\w+)", menu)
    check(len(refs) == EXPECT_ATLAS_REFS, "mAtlas ссылок=%d (ожидалось %d)" % (len(refs), EXPECT_ATLAS_REFS))
    by_target = Counter(gmap.get(g, "MISSING:" + g) for g in refs)
    for k in sorted(by_target):
        print("info mAtlas -> %s: %d" % (k, by_target[k]))
    missing = sum(v for k, v in by_target.items() if k.startswith("MISSING:"))
    check(missing == 0, "неразрешённых mAtlas=%d" % missing)
    check(by_target.get("Assets/GameObject/UI Atlas.prefab", 0) > 0 and
          by_target.get("Assets/MonoBehaviour/UI Atlas.asset", 0) > 0,
          "Menu использует оба атласа (prefab + replacement .asset)")

    print("RESULT: %s (%d failures)" % ("PASS" if not fails else "FAIL", len(fails)))
    return 1 if fails else 0


def s2_bad(s, h):
    return s[2] + s[4] > h


if __name__ == "__main__":
    sys.exit(main())
