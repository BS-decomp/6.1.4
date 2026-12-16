# Export status — Block Strike 6.1.4

**Status: export done, project compiles with 0 errors in Unity 2021.3.45f2; runtime not
verified.** Nothing below is guessed: every number was measured from this APK and this
export, and no parity with the original build is claimed.

## Ground truth

| Field | Value |
| --- | --- |
| APK | `original/apk/com.rexetstudio.blockstrike_6.1.4_1964.apk` |
| Size | 61 495 717 bytes |
| SHA-256 | `85dd950262047f47b487456bf02ae37e878eb757d26319d7484726b7e97a2bf6` |
| Zip entries | 822 |
| Unity | 4.7.2f1 |
| Scripting backend | Mono (`lib/armeabi-v7a/libmono.so`) |
| ABI | `armeabi-v7a` only |
| Managed assemblies | 15 under `assets/bin/Data/Managed/` |
| Target editor | Unity 2021.3.45f2, revision `88f88f591b2e` |

## Export (measured)

AssetRipper **2.0.0** (Linux x64, pinned by `tools/get_assetripper.sh`) produced the
project in a single run:

| Metric | Value |
| --- | --- |
| Exported files | 8 514 |
| Exported size | 317 189 176 bytes |
| Run time | 15 s |
| Scenes | 74 |
| Decompiled C# files | 933 |
| Shader files | 47 |
| Managed assemblies kept in `Assets/` | 10 |
| Lua `TextAsset`s | 11 (19 904 bytes) |

`ScriptContentLevel` **2** is required: at level 1 the exporter emits dummy class bodies
that cannot compile. The full run record is in `exports/ripper.json`.

## Import and compilation

The project opens in Unity 2021.3.45f2 and compiles with **0 errors** and 628 warnings.
`Assembly-CSharp.dll` is produced (3 345 920 bytes). The script repairs that were needed,
with the exact numbers at each step, are documented in
[`script-reconstruction.md`](script-reconstruction.md).

Unity on this Ubuntu release needs compatibility libraries (the system ships newer
`libxml2`, `libicu`, `libssl` than the editor expects); see
[`environment.md`](environment.md) for the `LD_LIBRARY_PATH` used, and note that a batch
compile also needs an X display on this machine.

## What is known to be incomplete

* **`+= 0` loops.** 285 loops read `for (int i = 0; i < n; i += 0)`. They were audited
  against the IL of the original assembly: 154 are identical in the shipped binary
  (obfuscator filler), 5 were real export losses and are restored, 126 are not decidable
  automatically and were left alone. See [`loop-audit.md`](loop-audit.md).
* **Shaders.** 47 shader files were exported, but the APK carries most of them compiled
  only, so their source text cannot be recovered by the exporter. Recovery is deferred.
* **Runtime.** No scene has been played and no player build has been made from this
  repository. Scene loading, prefab references and script GUIDs have not been audited.
* **Online play.** Photon (`Photon3Unity3D.dll`, `libPhotonSocketPlugin.so`) depends on
  services outside the recovered project.
* **Lua.** xLua is embedded (`lib/armeabi-v7a/libxlua.so`); 11 Lua assets were exported,
  but the full Lua surface is unknown, so some logic may not live in `Assembly-CSharp` at
  all.
* **32-bit only.** The APK ships only the `armeabi-v7a` native slice. A 64-bit build has
  to be produced from the recovered project; it cannot be extracted.
