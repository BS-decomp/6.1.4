# Environment

What the recovery of this version was actually run on, and what had to be worked around.

| Component | Version |
| --- | --- |
| OS | Ubuntu 26.04.1 LTS, x86_64 |
| CPU | Intel Core i5-9400F, 6 cores / 6 threads |
| RAM | 15 GiB, plus 27 GiB swap (4 GiB swap file + 24 GiB zram) |
| Disk | NVMe 953 GB, 557 GB free at export time |
| GPU | NVIDIA GTX 1050 Ti, 4 GB, driver 580.196.07 |
| Unity | 2021.3.45f2 (`~/Unity/Hub/Editor/2021.3.45f2`) |
| AssetRipper | 2.0.0, `AssetRipper_linux_x64.tar.xz`, self-contained, no .NET runtime needed |
| Python | 3.14.4 |
| git | 2.53.0 |

## AssetRipper is not committed

The binary is a 30 MB archive that unpacks into a 143 MB single-file executable; committing
it would bloat the repository for no benefit. `tools/get_assetripper.sh` downloads the
pinned 2.0.0 release and verifies its SHA-256 against the digest published on the GitHub
release, so the export stays reproducible.

Saved settings for the export (AssetRipper defaults, matching the 5.0.5 work):

| Setting | Value |
| --- | --- |
| `ShaderExportMode` | Dummy Shader |
| `SpriteExportMode` | Yaml |
| `ImageExportFormat` | Png |
| `ScriptExportMode` | Hybrid |
| `ScriptContentLevel` | Level 2 |
| `AudioExportFormat` | Default |
| `LightmapTextureExportFormat` | Yaml |
| `TextExportMode` | Parse |

## Unity on Ubuntu 26.04 needs three older libraries

Unity 2021.3.45f2 was built against libxml2 with the 2.9 ABI (`libxml2.so.2`) and ICU 74
(`libicuuc.so.74`). Ubuntu 26.04 ships libxml2 2.15 (`libxml2.so.16`) and ICU 78, so the
editor refuses to start:

```
error while loading shared libraries: libxml2.so.2: cannot open shared object file
```

The bundled .NET 5 runtime that compiles the scripts then hits the second problem: it was
built for OpenSSL 1.1, while Ubuntu 26.04 ships OpenSSL 3.5, so every script compilation
aborts the whole import with:

```
No usable version of libssl was found
Aborted (core dumped)
Scripts have compiler errors.
```

`tools/unity_env.sh` downloads the Ubuntu 24.04/20.04 packages that still carry the old
sonames (`libxml2.so.2`, `libicuuc.so.74`, `libssl.so.1.1`, `libcrypto.so.1.1`), verifies
their SHA-256, unpacks them into `tools-binaries/libcompat` and prints the
`LD_LIBRARY_PATH` to use:

```sh
eval "$(tools/unity_env.sh)"
"$UNITY" -batchmode -quit -projectPath client -logFile -
```

Nothing is installed system-wide and no system library is replaced. On a distribution new
enough for neither fix to be needed, the script is unnecessary.

Display access, when Unity has to run with a window over SSH, is
`DISPLAY=:0` plus the `XAUTHORITY` file of the running Xwayland:

```sh
XAUTHORITY=$(tr '\0' '\n' < /proc/$(pgrep -f 'Xwayland :0' | head -1)/environ \
             | sed -n 's/^XAUTHORITY=//p')
```

The path contains a random suffix and is regenerated on every login, so it must be looked
up each session instead of being hardcoded.
