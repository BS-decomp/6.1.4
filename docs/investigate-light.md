# Свет в Block Strike 6.1.4: разведка (только чтение, Unity не запускался)

Дата: 2026-12-16. Всё ниже измерено на `/home/vlal/bs/6.1.4` командами из раздела 7.
Ничего в репозиторий не писалось, Unity (GUI-инстанс) не трогался.

## 0. Короткий вывод

**Данные bake не потеряны. Потеряна привязка.** Лайтмап-атласы (71 PNG) лежат в
`Assets` с теми же GUID, что в APK; оригинальные `m_LightmapIndex` /
`m_LightmapTilingOffset` / `LightmapSettings.m_Lightmaps` есть в git `HEAD` и уже
выгружены в 71 манифест. Но в сценах нет ни `LightingData.asset`, ни биндера, поэтому
Unity 2021 не рисует ни одного лайтмапа, а картинку делает плоский ambient
(`m_AmbientMode: 3`) при `pixelLightCount: 0`, `shadows: 0`. Это и есть «плоский свет».

**Отдельный, независимый дефект:** 40 из 47 `.shader` — заглушки
`DummyShaderTextExporter` (Lambert-surface с одним albedo). Шейдер карт
(`Mobile-Lightmap-Unlit`, 89 материалов) настоящий, поэтому карты «плоские», но не
«белые»; техника/объекты на `Mobile/VertexLit` (25 материалов) теряют вершинный свет.

## 1. Что сейчас в проекте (факты)

| Параметр | Значение | Как измерено |
| --- | --- | --- |
| Сцен `.unity` под `client/Assets/Levels` | 74 | `find … -name "*.unity" \| wc -l` |
| `LightmapFar-0.png` (не .meta) | 71 (70 карт + Menu) | `find … -name "LightmapFar*.png" ! -name "*.meta" \| wc -l` |
| `*.lighting` (LightingSettings) | 70 | `find … -name "*.lighting" \| wc -l` |
| `LightingData.asset` | **0** | `find client/Assets -iname "LightingData*"` — пусто |
| `m_LightingDataAsset` в сценах | `{fileID: 0}` везде (Hill, Menu) | `grep -n m_LightingDataAsset …/Hill.unity` — строка 31472 |
| `RenderSettings.m_AmbientMode` | `3` (Flat) | Hill.unity:31467 |
| ambient цвет | `0.6118, 0.6824, 0.7843` (sky = equator = ground) | Hill.unity:31208–31210 |
| `m_SkyboxMaterial` | `{fileID: 0}` (скайбокса нет) | Hill.unity:31214 |
| `m_Sun` | `{fileID: 0}` | Hill.unity |
| `m_Fog` | 0 | Hill.unity:31202 |
| `LightmapSettings.m_EnableBakedLightmaps` | 1, realtime 0 | Hill.unity:31418 |
| `LightmapSettings.m_Lightmaps` (массив атласов) | **нет** (2021 поле не пишет) | в текущем Hill.unity отсутствует, в `git show HEAD:` есть |
| QualitySettings | `pixelLightCount: 0`, `shadows: 0`, `shadowDistance: 40` | `ProjectSettings/QualitySettings.asset:11–16` |
| Color space | `m_ActiveColorSpace: 0` (Gamma) | `ProjectSettings/ProjectSettings.asset:50` |
| GraphicsSettings | `m_LightmapStripping: 0`, `m_LightmapKeepPlain: 1` | `GraphicsSettings.asset:50,53` |
| Источники света в 74 сценах | 83 baked (`m_Lightmapping: 1`), 787 mixed (`: 2`); 3 сцены без света | подсчёт по всем `.unity` |
| Light Probes / Reflection Probes | **0 компонентов** (`!u!220`, `!u!215`, `!u!205` в Hill — 0) | `grep -c` |

### Ключевой факт: рабочая копия сцен уже потеряла Unity 4 поля

`git status`: 70 сцен помечены ` M`, mtime `2026-12-16 15:17` — их перезаписал
`Assets/Editor/BlockStrikeRecovery/BlockStrikeGeometryRecovery.cs` (сплит статических
батчей, `EditorSceneManager.SaveScene`).

```
git show HEAD:"client/Assets/Levels/Maps/Hunter/Hill/Hill.unity" | grep -o "m_LightmapIndex: [0-9]*" | sort | uniq -c
     39 m_LightmapIndex: 0
      4 m_LightmapIndex: 254
      9 m_LightmapIndex: 255
grep -c "m_LightmapIndex" "client/Assets/Levels/Maps/Hunter/Hill/Hill.unity"   # 0
```

То же с массивом атласов — в HEAD:

```
  m_Lightmaps:
  - m_Lightmap: {fileID: 2800000, guid: b7a0f635f30395940b1a4403422b1bad, type: 3}
  m_LightmapsMode: 0
  m_BakedColorSpace: 0
```

`b7a0f635f30395940b1a4403422b1bad` — GUID файла
`Assets/Levels/Maps/Hunter/Hill/Hill/LightmapFar-0.png` (совпадает с `.meta`).
В `Menu.unity` (не пересохранялся) поля живы: 16×`index 0`, 534×`255`,
550×`m_LightmapTilingOffset`.

**Вывод:** источник истины для привязки — `git HEAD` + `tools/unity-editor/LightmapBinding/*.json`
(71 манифест, 3215 лайтмап-рендереров, 2507 static-batched, 708 одиночных).
`git checkout` вернёт поля, но сотрёт восстановленную геометрию — так нельзя.

### Атласы настоящие, не серые

`PIL`, статистика по каналу L:

```
Hill/LightmapFar-0.png  RGB (512,512)   mean=91.4 min=38 max=133 std=19.9 uniq=96
Dust/LightmapFar-0.png  RGB (1024,1024) mean=86.4 min=25 max=165 std=28.0 uniq=141
Menu/LightmapFar-0.png  RGB (512,512)   mean=119.8 min=109 max=147 std=3.2
```

Реальные запечённые атласы (512 или 1024, RGB24, без альфы), как и в 5.0.5.

### Что уже готово, но НЕ установлено

В репозитории лежит комплект, которого нет в `Assets`:

* `tools/unity-editor/LegacyLightmapBinder.cs` — runtime/editor компонент
  (`[ExecuteInEditMode]`, поля `lightmapColor`, `renderers[]`, `lightmapScaleOffsets[]`;
  пишет `LightmapSettings.lightmaps` и `Renderer.lightmapIndex/lightmapScaleOffset`);
* `tools/unity-editor/BlockStrikeLightmapRecovery.cs` — editor-инструмент с preflight,
  бэкапами и revert; ожидает 71 манифест / 3215 рендереров;
* `tools/unity-editor/LightmapBinding/*.json` — 71 манифест (в `25_Hill.json`:
  `lightmapGuid b7a0f635…`, `lightmapsMode 0`, записи с `lightmapIndex`,
  `sourceScaleOffset`, `staticBatched:true`);
* `tools/install_lightmap_recovery.sh` — установщик (проверяет `Temp/UnityLockfile`);
* `tools/build_lightmap_manifests.py`, `tools/audit_lightmaps.py` — офлайн-аудит.

Состояние установки:

```
ls client/Assets/Editor/BlockStrikeRecovery     — только BlockStrikeGeometryRecovery.cs + MapGeometry/
ls client/Assets/Binding                          — No such file or directory
grep -c "BS614_LegacyLightmaps" Hill.unity        — 0
grep -rl "BS614_LegacyLightmaps" --include="*.unity" Levels | wc -l — 0
```

Биндер **не установлен ни в одной из 70 сцен**. Отсюда «свет не восстановлен».

Замечание: `BlockStrikeGeometryRecovery.cs` ставит только
`renderer.lightmapScaleOffset = (1,1,0,0)` для бывших батчей (строки 635–636) и
**не трогает** `lightmapIndex` — сам по себе он свет не восстанавливает.

## 2. Что есть в оригинале и что из этого восстановимо

Оригинал: `original/apk/com.rexetstudio.blockstrike_6.1.4_1964.apk` (Unity 4.7.2f1,
Mono, armeabi-v7a; см. `docs/export-status.md`). В APK один атлас на сцену,
`m_LightmapsMode: 0` (NonDirectional), `m_BakedColorSpace: 0` (Gamma) — то же
независимо подтверждено на 5.0.5 (`docs/lightmap-binding.md`, §1).

| Что | Есть ли | Где |
| --- | --- | --- |
| Лайтмап-текстуры | **да, 71** | `client/Assets/Levels/**/LightmapFar-0.png` (+ `Levels/Menu/`) |
| GUID совпадают с APK | да | GUID в HEAD-сцене = GUID `.meta` PNG |
| per-renderer index + tiling/offset | **да** | `git show HEAD:…unity`, `tools/unity-editor/LightmapBinding/*.json` |
| `LightmapSettings.m_Lightmaps` (список атласов) | да, в HEAD | тот же файл |
| `LightingData.asset` (class 1120) | **нет и восстановить нельзя** | см. ниже |
| Light Probes / probe occlusion | нет, и в APK в этих сценах не было | 0 компонентов |
| `LightmapParameters` | дефолтные (`{fileID: 15204, guid: 0000…f000…}`) | `*Settings.lighting` |

**Почему LightingData не восстановить.** Доказано на 5.0.5 контрольным
экспериментом (`docs/lightmap-binding.md`, §3): сгенерированный вручную asset из
тех же данных (та же текстура, тот же index, тот же ST 0.9523577…) грузится,
`m_Lightmaps` парсится, текстура резолвится — но runtime отвечает
`isValid=False` с сообщением «Lighting data asset is incompatible with the current
Unity version. Please use Generate Lighting to rebuild the lighting data.»
Проверены 37 вариантов `serializedVersion`, Enlighten-поля, embedded `LightProbes`,
ForceBinary, `mainObjectFileID` — везде `False`. Честный bake той же сцены —
`isValid=True`. Внутреннюю структуру (Enlighten-данные, light outputs) пишет только
бейкер.

**Следствие:** путь «восстановить настоящий LightingData» закрыт. Рабочий путь —
биндер, который в `Awake`/`OnEnable` выставляет `LightmapSettings.lightmaps` +
`Renderer.lightmapIndex/lightmapScaleOffset`. В 5.0.5 он проверен: 70 сцен, атласы
70/70, `found=5165/5165`, `missing=0`, `indexBad=0`, `offsetBad=0`; на Android
`46 shaders / 328 passes / 0 errors`; владелец подтвердил вид в Scene View.
Пиксельного сравнения с APK не делали ни там, ни здесь.

**Что нельзя восстановить точно:** сам `LightingData.asset` (значит и
`BakedAmbientProbe`, probe-occlusion, per-light bake outputs); «near»-лайтмапы Unity 4
(их в APK нет — одна non-directional карта, терять нечего).

## 3. Шейдеры

```
find client/Assets -name "*.shader" | wc -l            — 47
с текстом DummyShaderTextExporter                      — 40  (заглушки)
настоящих                                              — 7
```

Настоящие (текст из APK; по аудиту 5.0.5 совпал с AssetRipper байт-в-байт):
`Mobile-Lightmap-Unlit`, `Mobile-Particle-Add`, `Mobile-Particle-Alpha`,
`Mobile-Particle-Alpha-VertexLit`, `Particles Additive Culled`, `TextureSimple`,
`Particle Alpha Blend`.

Заглушки — типовой дефект: один сабшейдер, `LOD 200`, `RenderType=Opaque`,
surface-шейдер `#pragma surface surf Lambert`, только `_MainTex`, без
`Blend/ZWrite/Cull/LOD/SetTexture`. Пример — `Assets/Shader/Mobile-VertexLit.shader`:
5 пассов в APK против одного фиктивного; настоящий `Mobile/VertexLit` должен быть
`LOD 80`, `LIGHTMODE=Vertex`, `Lighting On`, `Material { Ambient … Diffuse … }`.

Материалы (174 `.mat`) по шейдерам, с пометкой заглушка/настоящий:

| материалов | шейдер | статус |
| --- | --- | --- |
| 89 | `Mobile-Lightmap-Unlit` (fixed-function, `LIGHTMODE=VertexLM`) | настоящий |
| 17 | `Mobile-VertexLit-OnlyDirectionalLights` | **заглушка** |
| 9 | `Mobile-Particle-Alpha-VertexLit` | настоящий |
| 8 | `Mobile-VertexLit` | **заглушка** |
| 7 | `TextureSimple` | настоящий |
| 6 | `Mobile-Particle-Add` | настоящий |
| 6 | `Mobile-Particle-Alpha` | настоящий |
| 6 | `WFX_S Particle Add A8` | **заглушка** |
| 5 | `Unlit - Transparent Colored` (NGUI, `Resources/shaders`) | **заглушка** |
| 5 | `Unlit-Alpha` | **заглушка** |
| остальные 15 шейдеров | по 1–2 материала | 13 из них заглушки |

Итого: **53 из 174 материалов на заглушках**. Карты (89 материалов) стоят на
настоящем `Mobile-Lightmap-Unlit` — он fixed-function, но именно он и делал
«текстура × лайтмап» в Unity 4.7; в 5.0.5 используется тот же файл и он работает.
Второго ключевого шейдера там нет нужды изобретать: `Mobile/VertexLit` и
`Mobile/VertexLit (Only Directional Lights)` — штатные Unity 4.7, их текст взят из
APK и переписан в 5.0.5 (E6b).

**Оценка:** переписывать «с нуля» не нужно — нужно **портировать уже переписанные**
38 шейдеров из 5.0.5 (`docs/shader-recovery.md`: `gate: PASS`,
`match 44 | placeholder 0 | drift 0`, компиляция в 2021.3.45f2 — 0 ошибок) либо
прогнать тот же экстрактор/генератор на APK 6.1.4 и сверить `compare_shaders.py --gate`.
Приоритет по числу материалов: `Mobile-VertexLit-OnlyDirectionalLights` (17),
`Mobile-VertexLit` (8), `WFX_S Particle Add A8` (6), NGUI
`Unlit - Transparent Colored` (5), `Unlit-Alpha` (5).
Отдельно помнить: 24 NGUI-шейдера лежат в `Assets/Resources/shaders` и грузятся в
рантайме через `Shader.Find`, поэтому счётчик материалов их важность занижает.

## 4. Как это решено в 5.0.5 (главный ориентир)

Единственный клон на машине:
`/home/vlal/Downloads/BS-decomp-5.0.5-feature-export-5.0.5-latest`.
Клонов 3.7.0 в `/home/vlal/Downloads` нет (`ls -d *3.7*` — No such file).

| Аспект | 5.0.5 | 6.1.4 сейчас |
| --- | --- | --- |
| Заглушки шейдеров | 0 (`rebuild_shaders.py`, 38 переписаны по GLSL, gate PASS) | 40 |
| `LightingData.asset` | нет (признан невозможным, §3 док.) | нет |
| Привязка лайтмапов | `Levels/**/LightmapBinding.asset` + `Assets/Binding/LightmapBinder.cs` в каждой сцене | 71 манифест в `tools/`, биндер **не установлен** |
| Импорт атласов | `textureType: 0`, sRGB 1, uncompressed (`textureCompression: 0`), `isReadable: 1`, без platform override | `textureType: 8` у всех 237 текстур, sRGB 1, `textureCompression: 0`, `isReadable: 0` |
| Проверка | 70 сцен, 5165/5165 рендереров, `atlasUvBad=0`, `runtimeIndexBad=0` | нет |
| Static-batch нюанс | `atlasUvEncoded`: UV2 уже в атласных координатах → ST = identity; одиночным — оригинальный ST | та же логика уже заложена в `build_lightmap_manifests.py` |
| Ambient | в сцене тот же 0.61/0.68/0.78, а по байтам APK заявлен 0.2 | 0.61/0.68/0.78 |

`LightmapBinding.asset` в 5.0.5 — MonoBehaviour с `scenePath`, `lightmapsMode`,
`atlases[]`, `entries[{path, rendererType, lightmapIndex, atlasUvEncoded, scaleOffset}]`.
В 6.1.4 сделано иначе (компонент `LegacyLightmapBinder` со ссылками на `Texture2D`
и массивами renderer-ов) — это нормально, но проверять надо его, а не копировать
5.0.5 вслепую: там адресация рендереров идёт по `GlobalObjectId`, здесь по путям.

## 5. Вердикт: что конкретно сделать, чтобы свет стал как в оригинале

1. **Установить биндер (главное, даёт 90 % результата).**
   `tools/install_lightmap_recovery.sh /home/vlal/bs/6.1.4/client` при закрытом Unity,
   затем в редакторе `BlockStrikeLightmapRecovery`: preflight → apply. Он добавит
   `BS614_LegacyLightmaps` в 71 сцену и выставит 3215 рендереров по манифестам.
   Риск: требует закрытого Unity (`Temp/UnityLockfile`); сцены уже пересохранены,
   поэтому манифесты — единственный источник index/ST; revert в инструменте есть.

2. **Привести импорт атласов к «plain».** Default-импорт: uncompressed, sRGB on,
   без platform override, mip как в APK (эталон 5.0.5: `textureType: 0`,
   `textureCompression: 0`, `isReadable: 1`). Сейчас `textureType: 8` у всех 237
   текстур и `isReadable: 0`. Риск: правка importer-а перезаписывает `.meta` —
   нужен бэкап (у инструмента он есть).

3. **Портировать шейдеры-заглушки.** Взять 38 готовых файлов либо генератор из 5.0.5
   (`tools/rebuild_shaders.py` + `tools/shader-extract/`, gate PASS), или прогнать
   экстрактор на APK 6.1.4 и сверить `compare_shaders.py --gate`.
   Обязательный минимум: `Mobile-VertexLit`, `Mobile-VertexLit-OnlyDirectionalLights`
   (25 материалов), затем WFX и NGUI. Риск: визуальная сверка пересобранных шейдеров
   не делалась ни в 5.0.5, ни здесь.

4. **Проверить ambient.** `m_AmbientMode: 3` + `0.61/0.68/0.78` при
   `pixelLightCount: 0` и `shadows: 0`: даже с лайтмапами ambient может давать
   пересвет и «плоскость». По байтам APK в 5.0.5 заявлен ambient `0.2,0.2,0.2`, а в
   сценах обоих проектов стоит 0.61/0.68/0.78 — расхождение не объяснено, требует
   отдельной проверки. Риск: неверный ambient = «плоско» даже при рабочем лайтмапе.

5. **Зафиксировать данные до следующих прогонов.** 70 сцен сейчас `M`
   (Unity 4-поля в рабочей копии потеряны, живут в `HEAD` и манифестах). Нужно
   закоммитить результат геометрии отдельным коммитом и записать в документации,
   что манифесты — источник истины. Риск: `git checkout -- client/Assets/Levels`
   сотрёт восстановленную геометрию, а повторный `SaveScene` добьёт остатки полей.

6. **Проверять результат картинкой.** `LegacyLightmapBinder` только выставляет
   индексы/ST; что engine рисует атлас так же, как Unity 4, не измерено (в 5.0.5 это
   открытый пункт WS-11, pixel parity). Нужен скриншот одной карты (Hill) в 2021 и
   сравнение с APK на телефоне.

**Чего делать нельзя:** генерировать `LightingData.asset`. Проверено и отклонено
движком (37 + 14 вариантов, `isValid=False`) — потеря времени.

## 6. Что нельзя восстановить точно и почему

* `LightingData.asset` (class 1120): Unity 2021 отвергает любой ручной вариант,
  структуру пишет только бейкер. Значит нет и исходного `BakedAmbientProbe` — ambient
  остаётся тем, что записан в сцене.
* Per-light bake outputs для 787 mixed-светов: в APK они были запечены в атлас; с
  биндером они остаются mixed-источниками без собственных light outputs. Картинка
  компенсируется атласом, но точной динамики (переключение света в рантайме) не будет.
* Light Probes / Reflection Probes: в сценах APK 0 компонентов, ambient probe брался
  из `RenderSettings`. Восстанавливать нечего, но и «как в оригинале» проверить нечем,
  кроме цвета.
* Near/dual lightmaps Unity 4: в APK их нет (`m_UseDualLightmapsInForward: 0`, одна
  non-directional карта), системы в 2021 тоже нет — терять нечего.
* Визуальная 1:1 идентичность не доказана нигде и без сборки на телефоне и сравнения
  кадров не доказуема.

## 7. Команды (воспроизведение, всё read-only)

```sh
cd /home/vlal/bs/6.1.4
find client/Assets -iname "LightingData*"                                    # пусто
find client/Assets/Levels -name "LightmapFar*.png" ! -name "*.meta" | wc -l   # 71
find client/Assets/Levels -name "*.lighting" | wc -l                          # 70
grep -n "m_LightingDataAsset\|m_AmbientMode\|m_SkyboxMaterial" "client/Assets/Levels/Maps/Hunter/Hill/Hill.unity"
awk "/^--- !u!157 /,/^--- !u!196 /" "client/Assets/Levels/Maps/Hunter/Hill/Hill.unity"   # блок LightmapSettings
git status --porcelain | wc -l                                                # 231, из них 70 сцен
git show HEAD:"client/Assets/Levels/Maps/Hunter/Hill/Hill.unity" | grep -o "m_LightmapIndex: [0-9]*" | sort | uniq -c
ls tools/unity-editor/LightmapBinding | wc -l                                 # 71 манифест
grep -c "BS614_LegacyLightmaps" "client/Assets/Levels/Maps/Hunter/Hill/Hill.unity"   # 0
for f in client/Assets/Shader/*.shader; do grep -c DummyShaderTextExporter "$f"; done
grep -n "pixelLightCount\|shadows:" client/ProjectSettings/QualitySettings.asset
```

Python-аудиты (read-only, те же, что использовались выше):
`tools/audit_lightmaps.py`, `tools/build_lightmap_manifests.py --check`.

Сравнение: `/home/vlal/Downloads/BS-decomp-5.0.5-feature-export-5.0.5-latest/docs/`
→ `lightmap-binding.md` (доказательство невозможности LightingData + runtime binder),
`shader-recovery.md` (пересборка 38 заглушек, gate PASS), `unity2021-port.md`.
