# Script reconstruction — Block Strike 6.1.4

How the decompiled C# in `client/Assets/Scripts/` was taken from "does not compile" to
"compiles with 0 errors" in Unity 2021.3.45f2, and what is still not proven.

All numbers below were measured on this machine, not estimated.

## Baseline

AssetRipper 2.0.0 exported **933** `.cs` files into `Assembly-CSharp/` from the shipped
`Assembly-CSharp.dll` (Unity 4.7.2f1, Mono). The first batchmode compile of the migrated
project produced **606** `error CS` lines.

Two independent defects were present, and they had to be fixed in a specific order: while
declaration-level errors exist, Roslyn never binds method bodies, so body errors stay
hidden.

## Defect 1 — split property accessors (declaration errors)

The game's obfuscator renamed a property's accessors separately from the property itself.
An obfuscated interface therefore declared the same member twice:

```csharp
// before
BMFont IIJIJJIIJJJIJII… { get; set; }          // garbage name
BMFont get_bmFont();                           // readable accessor pair
void   set_bmFont(BMFont x);
```

Implementing classes (`NGUIFont`, `NGUIAtlas`) declared ordinary properties
(`public BMFont bmFont`), which can implement only one of the two. In the shipped binary
this worked because the runtime binds by metadata tokens; in source it produces
CS0535 / CS0686 / CS0470 / CS0534 / CS0115.

Repair:

* garbage duplicate declarations were removed from the two interfaces (19 from the font
  interface, 6 from the UI-sprite interface); the `get_`/`set_` accessors stayed because
  other decompiled code calls them directly;
* `NGUIFont` and `NGUIAtlas` got **31** and **10** explicit interface implementations,
  because public forwarders collide with the accessors of the same-named property
  (CS0686);
* BCL wrapper types had `get_`/`set_` rewritten into real properties, indexers and an
  event with a backing field; a stale `[DefaultMember("Item")]` was dropped where an
  indexer was added (CS0646).

Result: **606 → 198** errors.

## Defect 2 — anti-cheat types and body-level errors

`CodeStage/AntiCheat/ObscuredTypes/*` and about 40 other files failed on conversions,
missing members, event usage (CS0079), delegate conversions (CS1908), array sizes and
duplicate members. The `Obscured*` family was reduced to the plain underlying types while
keeping the public surface (members, constructors, operators, implicit conversions), so
call sites did not have to change. Signature checking and tamper defence are not
preserved — this is intentional: the goals here are study and preservation, not shipping a
protected build.

Result: **198 → 3** errors.

## Defect 3 — obsolete Unity API (`UnityUpgradable`)

Once the bodies were finally bound, 192 unique errors of the form

```
error CS0619: 'GameObject.rigidbody' is obsolete: Use GetComponent<Rigidbody>() instead. (UnityUpgradable)
```

appeared. These are not decompiler bugs: they are Unity 4-era API calls that Unity marks
`[Obsolete(..., true)]`. They were fixed by Unity's own API Updater, which is what the
editor does on an interactive upgrade, run here in batch mode:

```sh
Unity -batchmode -quit -accept-apiupdate -projectPath client
```

It needs two passes (the updater rewrites what it can see, and the next compile exposes the
rest): 192 unique → 33 → 3.

## Defect 4 — the last two files

Fixed by hand:

* `IJIJJIJJJJIIJJJJIIIJIJJIIIJJJJIIJIIIJJJJIIIIJII.cs` used `List<ParticleCollisionEvent>`
  with no `using System.Collections.Generic;` — the using was missing after the export.
  Added.
* `IJJIIIIIJIJIJJJIIJJIJJJIJJJIIJJIIJIIJIJJJIIJIII.cs` contained
  `new GameMode[-2]` followed by writes up to index 117. The array is sized 118 so every
  write is in range; the method is obfuscator filler, but the repair keeps it runnable
  instead of throwing.

## Verified result

```
$ Unity -batchmode -quit -accept-apiupdate -projectPath client -logFile recovered/unity-final.log
exit=0
$ grep -c "error CS" recovered/unity-final.log
0
$ ls -l client/Library/ScriptAssemblies/Assembly-CSharp.dll
3345920 bytes
```

628 warnings remain (`CS0618` obsolete-but-allowed API, `CS1522` empty switch sections,
`CS0252`/`CS0251` reference-vs-value comparisons — all decompiler artefacts of the
original obfuscated control flow). They do not block compilation or scene loading.

## The `+= 0` loops

285 loops read `for (int i = 0; i < n; i += 0)`. They were audited against the IL of the
original `Assembly-CSharp.dll` before touching anything, and the audit changed the
conclusion: see [`loop-audit.md`](loop-audit.md).

* **154** of the **159** loops that could be matched contain the same `ldc.i4.0 ; add` in
  the shipped binary. They are obfuscator filler that exists in the original game, and
  they are left untouched — changing them would diverge from the original.
* **5** loops really did lose their increment in the export. They were restored to `i++`,
  with the matching IL loop recorded in the audit.
* **126** loops could not be mapped to a specific IL loop automatically (ambiguous
  candidates, no distinguishing signals, or method mapping failures). They were not
  modified; guessing would silently change game logic.

## What is still not proven

**Not runtime-verified.** Compilation is not gameplay: no scene has been played, no player
build was made, and scene loading, prefab references and script GUIDs have not been
audited.

**Not runtime-verified.** Compilation is not gameplay. No scene has been played, no player
build was made from this repository, and no parity claim is made. Scene loading, prefab
references and script GUIDs have not been audited yet.

**Not recoverable here.** Photon-based online play depends on services outside this
project. The APK embeds xLua; 11 Lua `TextAsset`s (19 904 bytes) were exported, but the
full Lua surface is unknown, so some logic may live outside `Assembly-CSharp` entirely.

**Shaders.** 47 `.shader` files were exported; the shipped APK carries most of them as
compiled bytecode only. Recovery is deferred.
