# Loop audit — `+= 0` increments against the original assembly

Every `for (…; i += 0)` in the decompiled scripts was compared with the IL of the
original `Assembly-CSharp.dll` taken from the shipped APK, to establish whether the
increment was lost by the exporter or is genuinely absent in the game.

## Method

1. `monodis` (shipped with the Unity 2021.3.45f2 Mono runtime) dumps the APK's
   `Assembly-CSharp.dll` to IL.
2. For every method, each backwards branch (loop back-edge) is paired with the
   increment instructions in its body, and the increment constant is read directly.
3. A C# loop is matched to its IL loop by a fingerprint of the loop body: called
   methods, accessed fields and string literals. A match is accepted only when the
   best candidate is strictly better than the second one.

## Result

| Category | Loops |
| --- | --- |
| Total `+= 0` loops in the decompiled scripts | 285 |
| Proven to be `+= 0` in the original IL as well | 154 |
| Proven export losses (increment present in IL) | 5 |
| Not decidable from IL automatically | 126 |

**The `+= 0` loops are mostly not an export defect.** In 154 of the 159 loops that could be matched, the IL of the shipped
game contains the same `ldc.i4.0 ; add` sequence. Those loops are obfuscator filler
that exists in the original binary; they are left untouched, because changing them
would diverge from the original.

## Losses that were real, and were fixed

* `AccountWeaponStickers.cs:140` — increment `+= 1` (matched on: `Add`, `IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ`, `Index`, `StickerID`)
* `IIIJJIJIJIJIJIJIIJJIIIIIIJIJIIIJIIIIIIIJJIJJJJJ.cs:592` — increment `+= 1` (matched on: `IJIJJJIJJIJIJJIJJJIIJJIJJJIJIIJIIJJJIIIIIJJIIIJ`, `JJIJJIIJJJIJJIJIIJIJJIIIIJJIJJIIJIIJIIJJJJJJIII`)
* `IIJJIJJIJIIJJJIIIJIIIJJIJIJIJJIJJIIIIJIJIJIIJJJ.cs:231` — increment `+= 1` (matched on: `Add`, `GetCustomAttributes`, `GetParameters`, `IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI`)
* `JJIIJIIIJJJJJIJIIJJIIIJJJJJIJIJIJIJJJIIIJJIJJIJ.cs:226` — increment `+= 1` (matched on: `AppendLine`, `Buy`, `Concat`, `Empty`)
* `JJIJIJIJJIIIIIIIIJJJJIJJJIJIJIJJJJJIJJJIIJIIIII.cs:11` — increment `+= 1` (matched on: `Add`, `Buy`, `ContainsKey`, `FireStats`)

## Not decidable automatically

* ambiguous: two candidates with the same number of matches: 63
* C# method could not be mapped to the IL method: 31
* loop body has no distinguishing signals: 29
* other (method missing in the IL dump): 3

These loops were **not** modified: there is no way to prove from the IL which loop in
the method they correspond to, and guessing would silently change game logic.

## Caveat

Compiling is not the same as running. Nothing here was verified in a player build. The
loops proven to be `+= 0` in the original are still infinite if they ever execute —
exactly as in the shipped game.
