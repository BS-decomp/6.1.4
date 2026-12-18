# Block Strike 6.1.4

An unofficial, community-driven reconstruction of the Unity project behind the shipped
Android release of **Block Strike 6.1.4**. The goal is to make this version's scenes,
scripts, and assets accessible for study, preservation, and repair. This repository is
a recovery workspace, **not an official game release**.

* Ground truth: `original/apk/com.rexetstudio.blockstrike_6.1.4_1964.apk`,
  61 495 717 bytes, SHA-256
  `85dd950262047f47b487456bf02ae37e878eb757d26319d7484726b7e97a2bf6`,
  built with Unity 4.7.2f1 (Mono, armeabi-v7a only), 822 zip entries,
  15 managed assemblies under `assets/bin/Data/Managed/`.
* Backend: scripts are plain Mono assemblies (`libmono.so`), not IL2CPP, so
  `Assembly-CSharp.dll` decompiles directly.
* Target editor: **Unity 2021.3.45f2** (revision `88f88f591b2e`), the same target the
  5.0.5 recovery settled on. This may be revised once the export has been measured.
* Status: 🚧 in development — repository bootstrapped, recovery has not started yet. No
  export has been produced and no parity claim is made.

## Things specific to 6.1.4

* Only **armeabi-v7a** native libraries are shipped; there is no 64-bit slice.
* The game embeds **xLua** (`lib/armeabi-v7a/libxlua.so`), so part of the game logic may
  live in Lua outside `Assembly-CSharp.dll`. Where those scripts are loaded from still
  has to be determined before the export is considered complete.
* Online play goes through **Photon** (`Photon3Unity3D.dll`,
  `libPhotonSocketPlugin.so`); services outside the Unity project cannot be recovered here.

## Open the project

Not possible yet: `client/` does not contain a Unity project until the export step has
been run. This section will be replaced with real instructions once the recovered project
is published.

## Repository layout

| Path | Contents |
| --- | --- |
| `client/` | Recovered Unity project: scenes, scripts, assets, and editor tooling. |
| `original/apk/` | Original Android APK kept as reference material; it is not a build of this project. |
| `tools/` | Scripts and Unity editor tools reproducing parts of the recovery process. |
| `docs/` | Technical notes: export status, scene names, geometry, shaders, lightmaps, compatibility. |
| `exports/` | Generated manifests (hashes, sizes, counts), not the asset data itself. |
| `recovered/` | Unpacked APK tree, local only, not in git. |
| `AGENTS.md` | Working rules for agents and contributors (in Russian), where present. |

## Builds

Player builds are driven by `client/Assets/Editor/BSBuild.cs` and `build-all.sh`. The product is
`vlalStrike 6.1.4`, package `com.byvlal.vlalstrike614`, version `0.0.1` (versionCode 1).

| Command | Target | Output |
| --- | --- | --- |
| `./build-all.sh android` | Android, IL2CPP, ARMv7 + ARM64 | `build/vlalStrike-6.1.4-0.0.1.apk` |
| `./build-all.sh linux` | Linux x64, IL2CPP | `build/linux64/vlalStrike.x86_64` |
| `./build-all.sh windows` | Windows x64, Mono | `build/windows64/vlalStrike.exe` |
| `./build-all.sh all` | all targets | `build/` |
| `./build-all.sh check` | Unity build support check | `build/logs/` |

Android SDK, NDK and JDK are taken from Unity's AndroidPlayer modules; override them with
`ANDROID_SDK_ROOT`, `ANDROID_NDK_ROOT` and `JAVA_HOME`. Set `UNITY` if Unity is not in the default
Hub path. Windows uses Mono because Unity cannot generate an IL2CPP Windows player on a Linux host.
`RefreshRateBootstrap` requests the highest display mode and caps the frame rate at 120 FPS; the
panel's own maximum still applies.

## Bugs and contributions

This is a reconstruction, so bugs, missing functionality, and differences from the
original game are possible. Opening a scene in the editor does not guarantee that an
Android build or online gameplay will work: some platform integrations and services
depend on components outside the recovered Unity project.

If you find an issue, please include the game version, the scene or feature involved,
steps to reproduce, your Unity version, and any relevant logs or screenshots.

## Rights

Block Strike and its original content belong to Rexet Studio and their respective
rights holders. The presence of a [`LICENSE`](LICENSE) file does not by itself grant
permission to redistribute the original game, APK, or third-party assets; please respect
their applicable rights when using this repository.
