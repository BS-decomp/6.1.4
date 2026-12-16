# Ф2. Лайтмапы — отчёт (Block Strike 6.1.4 → Unity 2021.3.45f2)

Дата: 2026-12-16. Ветка `restore/6.1.4`, база на момент работы `62fbea03` (Ф3; Ф1 — `6b19b9d0`).
Прод `client/` в Unity не открывался: editor-прогоны выполнялись только на копии
`~/bs/workmaps-lightmaps/client`; в боевой `client` перенесены файлы (скрипты, манифесты,
70 сцен, 71 `.meta` атласов). `Menu.unity` не тронут — его правил Ф3.
Все логи прогонов лежат в `~/bs/workmaps-lightmaps/lm-*.log`, `audit-copy.log`, `audit-prod.log`.

## Итог

- `tools/unity-editor/BlockStrikeLightmapRecovery.cs`: `MapCounts`
  (`renderers`, `found`, `missing`, `indexBad`, `offsetBad`, `atlasUvBad`, `importBad`) в
  Validate/Bind/Verify; идемпотентный no-op Bind сохраняет предыдущий Revert-receipt и удаляет
  пустую backup-папку; `RestoreSavedMeshReferences` возвращает GUID-ссылки на меши перед
  `SaveScene`; в batchmode `RestoreSceneSetup` пропускается.
- Новый `tools/unity-editor/BlockStrikeLightmapImportFix.cs(.meta)`: plain Default-импорт 71
  атласа (`textureType: 0`, sRGB 1, `isReadable: 1`, `enableMipMap: 1`, один
  `DefaultTexturePlatform` с `compression 0 / overridden 0`, без overridden-записей),
  канонизация текстового блока `platformSettings`, `FixBatch`/`VerifyBatch` и sweep
  `LightmapFar*.png.meta`. Установщик `tools/install_lightmap_recovery.sh` обновлён под него.
- `tools/audit_lightmaps.py`: поддержка bound-сцен Unity 2021 по binder guid
  `bd3bf1ebc21a4ea2b9876f86f52daa9f` (сверка `renderers`, `lightmapScaleOffsets`,
  `sourceManifest`, `lightmapColor`, mesh guid → `RecoveredGeometry` ⇔ `staticBatched`),
  проверки plain-меты, `--manifests` (по умолчанию `tools/unity-editor/LightmapBinding`).
- Источник истины — манифесты `tools/unity-editor/LightmapBinding/*.json` (71 шт.) и их копия в
  проекте `client/Assets/Editor/BlockStrikeRecovery/LightmapBinding/`, а не поля сцен Unity 4:
  `LegacyLightmapBinder` хранит список renderers, `lightmapScaleOffsets`, `sourceManifest` и
  ссылку на атлас, а `Apply()` заново выставляет `LightmapSettings` (1 текстура,
  NonDirectional) и лайтмап-поля рендереров.
- Боевой `client`: установлены скрипты и 71 манифест; из копии перенесены 70 сцен (все
  манифесты кроме `Menu.unity`), 71 `.meta` атласов (включая
  `Assets/Levels/Menu/LightmapFar-0.png.meta`), `LightmapBinding.meta` и 71 `*.json.meta`.
  `Menu.unity` не изменён (sha256 `deb98b7d337b3ee95443e7dbf8e15a22bb946b00db9af928a40cd6f17ee46bd5`
  до и после), чужие пути Ф3 не затронуты.

## Гейты на копии (реальные команды и вывод)

Запуск: `/tmp/lm_run.sh <Method> <log>` — обёртка над
`Unity -batchmode -quit -projectPath ~/bs/workmaps-lightmaps/client -executeMethod <Method> -logFile <log>`.

### 1. Validate (`lm-validate.log`)

```
[BS614 Lightmaps] Preflight detail: 0/71 scenes already carry LegacyLightmapBinder; 0/71 lightmap textures already import as plain Default (sRGB, uncompressed, readable, mipmaps).
[BS614 Lightmaps] Preflight passed: 71 manifests, 71 scenes, 3215 renderer bindings (2507 statically batched with identity scale/offset, 708 single with their original m_LightmapTilingOffset), one LightmapFar-0.png per scene.
```

### 2. Bind (`lm-bind.log`)

```
[BS614 Lightmaps] Binding complete: renderers=3215 found=3215/3215 missing=0 indexBad=0 offsetBad=0 atlasUvBad=0 importBad=0; 3215 renderers in 71 scenes; 71 texture importers changed to plain Default; 71 scene files changed. Backup: /home/vlal/bs/workmaps-lightmaps/client/RecoveryBackups/LightmapBinding/20261216-143355-a31fa2d8
```

`RestoreSavedMeshReferences` восстановил 39 GUID-ссылок на меши: Hill 4, Military Range 4,
Shooting Range 4, Playground 12, Menu 15. Inline-блоки `--- !u!43` в 5 сценах (28 шт.) были в
baseline Ф0 и сохранены.

### 3. VerifyBoundBatch (`lm-verify.log`)

```
[BS614 Lightmaps] Verify passed: 71/71 scenes, renderers=3215 found=3215/3215 missing=0 indexBad=0 offsetBad=0 atlasUvBad=0 importBad=0 (2507 identity, 708 original rectangle); LightmapSettings holds one texture per scene; importers are plain Default.
```

### 4. Идемпотентный повторный Bind (`lm-bind2.log`)

```
[BS614 Lightmaps] Lightmaps already bound: renderers=3215 found=3215/3215 missing=0 indexBad=0 offsetBad=0 atlasUvBad=0 importBad=0; 71 scenes, 3215 renderer bindings and texture import settings already match. No files were changed; the previous Revert receipt was preserved.
```

Проверено отдельно: sha256 145 файлов (74 сцены + 71 `.meta`) после повторного Bind совпали с
состоянием после первого Bind (`SCENES_METAS_UNCHANGED`), sha `last.json` не изменился
(`RECEIPT_UNCHANGED`), список backup-папок не изменился (`BACKUP_DIRS_UNCHANGED`).

### 5. Revert (`lm-revert.log`)

```
[BS614 Lightmaps] Reverted last lightmap binding from /home/vlal/bs/workmaps-lightmaps/client/RecoveryBackups/LightmapBinding/20261216-143355-a31fa2d8: 71 scenes and their texture importer settings restored.
```

`sha256sum -c ~/bs/workmaps-lightmaps/sha-before.txt --quiet` → `REVERT_SHA256_MATCH_BEFORE`
(145/145 файлов байт-в-байт); receipt удалён; сцен с `BS614_LegacyLightmaps` — 0; `.meta` с
`textureType: 8` — снова 71.

### 6. Финальный Bind, Verify и ImportFix (`lm-bind3.log`, `lm-verify2.log`, `lm-importverify.log`)

```
[BS614 Lightmaps] Binding complete: renderers=3215 found=3215/3215 missing=0 indexBad=0 offsetBad=0 atlasUvBad=0 importBad=0; 3215 renderers in 71 scenes; 71 texture importers changed to plain Default; 71 scene files changed. Backup: /home/vlal/bs/workmaps-lightmaps/client/RecoveryBackups/LightmapBinding/20261216-143702-a7eb9f9b
[BS614 Lightmaps] Verify passed: 71/71 scenes, renderers=3215 found=3215/3215 missing=0 indexBad=0 offsetBad=0 atlasUvBad=0 importBad=0 (2507 identity, 708 original rectangle); ...
[BS614 Lightmaps] ImportFix: ImportFix verify passed: atlases=71 plain=71/71 bad=0 textureTypeNotDefault=0 overrides=0; all atlases are plain Default (sRGB, uncompressed, readable, mipmaps, single DefaultTexturePlatform, no overrides).
```

Примечание: sha сцен после Bind3 отличается от Bind1 (локальные ID/порядок сериализации
пересохранённой сцены между сессиями Unity); на Verify и аудит это не влияет — оба проходят.

### 7. Офлайн-аудит копии (`audit-copy.log`)

```sh
cd ~/bs/6.1.4 && python3 tools/audit_lightmaps.py --client ~/bs/workmaps-lightmaps/client
```

```
scenes: 74
legacy lightmap manifests: 71
scenes with LegacyLightmapBinder: 71
baked renderers (m_LightmapIndex < 254): 3215
importer textureType: 0=71
LightmapsMode: 0=71, 1=3
problems: 0
```

## Применение в боевой `client` (без запуска Unity)

```sh
bash ~/bs/6.1.4/tools/install_lightmap_recovery.sh /home/vlal/bs/6.1.4/client
```

→ установлены `LegacyLightmapBinder.cs(.meta)`, `BlockStrikeLightmapRecovery.cs(.meta)`,
`BlockStrikeLightmapImportFix.cs(.meta)` и 71 манифест; существующих файлов не было, поэтому
backup-папка не создавалась.

Из копии скопированы (sha256 совпали с проверенной копией, 141/141):

- 70 сцен — все `scenePath` из манифестов, кроме `Assets/Levels/Menu.unity`;
- 71 `.meta` атласов `LightmapFar-0.png.meta` (включая `Menu/LightmapFar-0.png.meta`);
- `LightmapBinding.meta` + 71 `*.json.meta` (сгенерированы Unity на копии, как у `MapGeometry` из Ф0).

Гейты на боевом `client`:

```sh
grep -rl "BS614_LegacyLightmaps" client/Assets/Levels --include="*.unity" | wc -l   # 70
ls client/Assets/Editor/BlockStrikeRecovery/LightmapBinding/*.json | wc -l          # 71
grep -rl "textureType: 8" client/Assets/Levels --include="LightmapFar*.meta" | wc -l # 0
sha256sum -c /tmp/menu-prod-before.sha  # client/Assets/Levels/Menu.unity: OK
```

Мета: 71 файл, у каждого ровно один `DefaultTexturePlatform` с `overridden: 0`, нарушений 0.

`git status --porcelain --untracked-files=all`: 296 строк = 144 `M` (70 сцен + 71 `.meta` +
3 tool-скрипта) + 152 `??` (2 файла ImportFix в tools, 6 скриптов/мет в client, 143 файла
`LightmapBinding`, `docs/report-lightmaps.md`); все пути — свои, 0 файлов Ф3/Ф1, `Menu.unity`
отсутствует, бэкапов, `Library` и логов в статусе нет.

Офлайн-аудит боевого `client` (`audit-prod.log`):

```
scenes: 74
legacy lightmap manifests: 71
scenes with LegacyLightmapBinder: 70
baked renderers (m_LightmapIndex < 254): 3215
importer textureType: 0=71
LightmapsMode: 0=71, 1=3
problems: 17
```

Все 17 проблем — только `Assets/Levels/Menu.unity` (16 проверок UV2 у несвязанной сцены +
`manifest exists but scene has no LegacyLightmapBinder`); строк по другим сценам 0. Причина —
`Menu.unity` намеренно не применялся (его правит Ф3). После связывания актуального `Menu.unity`
аудит должен дать 0, как на полной копии.

## Ограничения и что осталось

- `Menu.unity` в боевом `client` не связан (70/71 сцен); его манифест и `.meta` атласа на месте.
  Нужно отдельно перегенерировать/провалидировать манифест `Menu` под сцену после Ф3
  (`62fbea03`) и выполнить Bind/Verify на актуальном `Menu.unity` (на копии — до нуля проблем).
- Визуальная проверка (Scene View/Play, свет на Hill/Dust/Labyrinth, меню) не выполнялась:
  проверка структурная/редакторная. Прод-проект в Unity после переноса ещё не открывался.
- Остаточные inline-блоки мешей `--- !u!43` — 28 шт. в 5 сценах: Rise 3, MainTutorial 5,
  Playground 12, Meeting 7, Gravity 1 (были в baseline Ф0, сохранены как есть).
- `LightingData.asset` не генерировался (в Unity 2021 невозможно, см. `investigate-light.md`);
  ambient/`RenderSettings` не менялись.
- NRE от NGUI/TimerManager (`[ExecuteInEditMode]`) в логах batchmode — посторонний шум, не
  связан с Ф2; каждый прогон завершился `Exiting batchmode successfully now!` (EXIT=0).

## Затронутые пути

- `tools/install_lightmap_recovery.sh`, `tools/audit_lightmaps.py`
- `tools/unity-editor/BlockStrikeLightmapRecovery.cs`, `tools/unity-editor/BlockStrikeLightmapImportFix.cs(.meta)`
- `tools/unity-editor/LightmapBinding/**` — уже в репо (71 манифест), не менялись
- `client/Assets/Scripts/Assembly-CSharp/LegacyLightmapBinder.cs(.meta)`
- `client/Assets/Editor/BlockStrikeRecovery/BlockStrikeLightmapRecovery.cs(.meta)`,
  `BlockStrikeLightmapImportFix.cs(.meta)`, `LightmapBinding/**` (+`LightmapBinding.meta`)
- `client/Assets/Levels/**` — 70 сцен + 71 `LightmapFar-0.png.meta`
- `docs/report-lightmaps.md`
