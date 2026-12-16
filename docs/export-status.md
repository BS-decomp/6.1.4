# Export status — Block Strike 6.1.4

**Status: not started.** No export has been produced. Nothing below is guessed: the table
holds facts measured from the shipped APK, and no parity with the original build is
claimed.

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
| Target editor | Unity 2021.3.45f2, revision `88f88f591b2e` — provisional |

The target editor is provisional: it is the version the 5.0.5 recovery settled on, and it
may change once this version's export has actually been measured.

## Known specifics of this version

- Only the 32-bit native slice is shipped. There is no `arm64-v8a`, so a 64-bit build has
  to be produced from the recovered project; it cannot be extracted.
- **xLua is embedded** (`lib/armeabi-v7a/libxlua.so`). In the shipped APK there are no
  `.lua` files and no `data.unity3d`, so where the Lua scripts live is still unknown.
  This has to be traced before the export can be called complete: part of the logic may
  not be in `Assembly-CSharp.dll` at all.
- Online play goes through **Photon** (`Photon3Unity3D.dll`, `libPhotonSocketPlugin.so`).
  Those services sit outside the recovered project and cannot be recovered here.

## Next steps

1. Unpack the APK and inventory `assets/bin/Data`: scenes, shaders, textures, audio.
2. Decompile `Assembly-CSharp.dll` and check it for Lua hooks and bootstrap code.
3. Export with AssetRipper, then migrate the project to the target Unity version.
4. Replace this section with measured numbers: scene count, manifest hashes, diff against
   the original build.
