# Шейдеры: извлечение из APK 6.1.4, пересборка 40 заглушек и сверка (Ф1)

Дата: 2026-12-16. Ветка `restore/6.1.4`, база `6c807369`. Документ — порт
`docs/shader-recovery.md` из 5.0.5 с пересчётом на APK 6.1.4; отчёт по фазе Ф1 —
`docs/report-shaders.md`.

Артефакты: `tools/extract_shader_texts.py`, `tools/compare_shaders.py`,
`tools/rebuild_shaders.py`, `tools/shader-extract/` (69 `.txt` + 69 `.meta.json` +
`inventory.json`), `exports/shader-compare.json`, `docs/shader-f1/` (скриншоты before/after,
info.txt, shader-compile-check.txt).

## Итог

- шейдеров в APK 6.1.4: **69 из 69**. Текст извлечён у всех 69, ошибок валидации — **0**.
- Источники: **47** проектных (в хеш-бандлах `assets/bin/Data` и `sharedassets*.assets*`,
  включая склеенные `.splitN`-файлы), **18** в `unity default resources`, **4** в
  `assets/bin/Data/Resources/unity_builtin_extra`. Внешних источников не понадобилось.
  `verified`.
- Парсер доказан на 6.1.4: 7 шейдеров с настоящим текстом в HEAD совпали с извлечением
  **байт-в-байт** (`selfcheck: PASS`).
- В проекте до Ф1: **7 настоящих**, **40 заглушек** `DummyShaderTextExporter`, **22
  встроенных** (файлов в проекте нет по определению). Потерянных и лишних `.shader` — **0**
  (47 файлов в `client/Assets`, каждый привязан к записи инвентаря).
- После Ф1: `compare_shaders.py --gate` → `total 69 | match 47 | placeholder 0 | drift 0 |
  builtin 22 | missing 0`, `gate: PASS`, exit 0.
- Новые относительно 5.0.5 шейдеры (в 5.0.5 их не было, в 6.1.4 — 3):
  `Mobile-Diffuse` (`Mobile/Diffuse`), `WFX_S Particle AddSoft A8` (`WFX/Additive (Soft) Alpha8`),
  `WFX_S Particle Multiply A8` (`WFX/Multiply Alpha8`).
- `.shader.meta` и `.mat` не изменялись (0 файлов): GUID материалов/шейдеров сохранены.

## Метод

Unity 4.7 хранит в объекте Shader **полный текст** `.shader` вместе со скомпилированными
программами, поэтому AssetRipper и пишет заглушку `DummyShaderTextExporter`, а оригинал
достаётся из APK без догадок. Контейнер и объект Shader (classID 48) — те же, что в 5.0.5:
заголовок big-endian (`metadataSize, fileSize=9, dataOffset`), метаданные little-endian
(версия Unity `4.7.2f1`, `typeCount=0`, `objectCount`, по 20 байт на объект), данные с
`dataOffset + byteStart`; у Shader: `name` (u32+NUL, align 4), `script` (то же), хвостовой блоб
(сохранён hex, не интерпретируется).

Отличие 6.1.4: APK разрезал большие сериализованные файлы на куски по 1 МиБ
(`<name>.split0 … .splitN`; 84 группы, 323 файла, 253 МиБ). `split0` несёт заголовок с полным
`fileSize`, поэтому `tools/extract_shader_texts.py` (порт из 5.0.5) дополнен: части группы
склеиваются в память в порядке индекса, проверяется непрерывность `0..N`, `split1..N` в обходе
пропускаются. Иначе все шейдеры из `sharedassets*/level*`-сплитов (включая 3 новых) терялись:
без сплитов извлекалось только 49 объектов, с ними — 69.

Текст валидируется жёстко: маркер `Shader "`, правдоподобная длина, printable ASCII, наличие
`SubShader`. Итог: 0 проблем на 69 объектах.

## Доказательство парсера (6.1.4)

7 шейдеров, у которых AssetRipper в HEAD отдал настоящий текст (не заглушку), сверены с
извлечением из APK (`--selfcheck` по HEAD-копиям): все 7 — `bytes=identical`, `selfcheck: PASS`:

| шейдер | байты | свойства | сабшейдеры | пассы |
|---|---|---|---|---|
| Mobile-Lightmap-Unlit | identical | 1 | 1 | 3 |
| Mobile-Particle-Add | identical | 1 | 1 | 1 |
| Mobile-Particle-Alpha | identical | 1 | 1 | 1 |
| Mobile-Particle-Alpha-VertexLit | identical | 2 | 1 | 1 |
| Particle Alpha Blend | identical | 1 | 1 | 1 |
| Particles Additive Culled | identical | 2 | 2 | 2 |
| TextureSimple | identical | 1 | 1 | 1 |

Косвенно: признак «есть скомпилированные программы» совпал с «AssetRipper написал заглушку» на
всех 47 проектных шейдерах до Ф1 (7 без программ — настоящие, 40 с программами — заглушки).

## Инвентарь: 69 шейдеров 6.1.4

`GLSL` — есть ли скомпилированные программы (gles/gles3) в APK; «материалов» — число `.mat` в
`client/Assets`, ссылающихся на шейдер по guid (для NGUI занижено: часть грузится `Shader.Find`).

| # | имя ассета | объявленное имя | семейство | св. | пассов | GLSL | материалов | статус |
|---|---|---|---|---|---|---|---|---|
| 1 | DiffuseVertexColor | `ProBuilder/Diffuse Vertex Color` | probuilder | 1 | 4 | да | 4 | пересобран |
| 2 | MADFINGER-blinking-god-rays | `MADFINGER/Transparent/Blinking GodRays` | madfinger | 13 | 1 | да | 1 | пересобран |
| 3 | MADFINGER-god-rays | `MADFINGER/Transparent/GodRays` | madfinger | 5 | 1 | да | 1 | пересобран |
| 4 | Mobile-Diffuse | `Mobile/Diffuse` | unity47-mobile | 1 | 3 | да | 1 | заглушка→пересобран (6.1.4) |
| 5 | Mobile-Lightmap-Unlit | `Mobile/Unlit (Supports Lightmap)` | unity47-mobile | 1 | 3 | нет | 89 | настоящий |
| 6 | Mobile-Particle-Add | `Mobile/Particles/Additive` | unity47-mobile | 1 | 1 | нет | 6 | настоящий |
| 7 | Mobile-Particle-Alpha | `Mobile/Particles/Alpha Blended` | unity47-mobile | 1 | 1 | нет | 8 | настоящий |
| 8 | Mobile-Particle-Alpha-VertexLit | `Mobile/Particles/VertexLit Blended` | unity47-mobile | 2 | 1 | нет | 9 | настоящий |
| 9 | Mobile-VertexLit | `Mobile/VertexLit` | unity47-mobile | 1 | 5 | да | 8 | пересобран |
| 10 | Mobile-VertexLit-OnlyDirectionalLights | `Mobile/VertexLit (Only Directional Lights)` | unity47-mobile | 1 | 1 | да | 17 | пересобран |
| 11 | Particle Alpha Blend | `MADFINGER/Particles/Alpha Blended` | madfinger | 1 | 1 | нет | 1 | настоящий |
| 12 | Particles Additive Culled | `MADFINGER/Particles/Additive TwoSide` | madfinger | 2 | 2 | нет | 2 | настоящий |
| 13 | pb_HideVertices | `Hidden/ProBuilder/HideVertices` | probuilder | 0 | 1 | да | 1 | пересобран |
| 14 | pb_UnlitVertexColor | `ProBuilder/UnlitVertexColor` | probuilder | 0 | 1 | да | 1 | пересобран |
| 15 | TextureSimple | `MADFINGER/Diffuse/Simple` | madfinger | 1 | 1 | нет | 7 | настоящий |
| 16 | Unlit - Premultiplied Colored | `Unlit/Premultiplied Colored` | ngui-unlit | 1 | 2 | да | 0 | пересобран |
| 17 | Unlit - Premultiplied Colored (TextureClip) | `Hidden/Unlit/Premultiplied Colored (TextureClip)` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 18 | Unlit - Premultiplied Colored 1 | `Hidden/Unlit/Premultiplied Colored 1` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 19 | Unlit - Premultiplied Colored 2 | `Hidden/Unlit/Premultiplied Colored 2` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 20 | Unlit - Premultiplied Colored 3 | `Hidden/Unlit/Premultiplied Colored 3` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 21 | Unlit - Text | `Unlit/Text` | ngui-unlit | 1 | 2 | да | 1 | пересобран |
| 22 | Unlit - Text (TextureClip) | `Hidden/Unlit/Text (TextureClip)` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 23 | Unlit - Text 1 | `Hidden/Unlit/Text 1` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 24 | Unlit - Text 2 | `Hidden/Unlit/Text 2` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 25 | Unlit - Text 3 | `Hidden/Unlit/Text 3` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 26 | Unlit - Transparent Colored | `Unlit/Transparent Colored` | ngui-unlit | 1 | 2 | да | 5 | пересобран |
| 27 | Unlit - Transparent Colored (Packed) (TextureClip) | `Unlit/Transparent Colored (Packed) (TextureClip)` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 28 | Unlit - Transparent Colored (TextureClip) | `Hidden/Unlit/Transparent Colored (TextureClip)` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 29 | Unlit - Transparent Colored 1 | `Hidden/Unlit/Transparent Colored 1` | ngui-unlit | 1 | 2 | да | 0 | пересобран |
| 30 | Unlit - Transparent Colored 2 | `Hidden/Unlit/Transparent Colored 2` | ngui-unlit | 1 | 2 | да | 0 | пересобран |
| 31 | Unlit - Transparent Colored 3 | `Hidden/Unlit/Transparent Colored 3` | ngui-unlit | 1 | 2 | да | 0 | пересобран |
| 32 | Unlit - Transparent Masked | `Unlit/Transparent Masked` | ngui-unlit | 2 | 2 | да | 0 | пересобран |
| 33 | Unlit - Transparent Masked 1 | `Hidden/Unlit/Transparent Masked 1` | ngui-unlit | 2 | 2 | да | 0 | пересобран |
| 34 | Unlit - Transparent Masked 2 | `Hidden/Unlit/Transparent Masked 2` | ngui-unlit | 2 | 2 | да | 0 | пересобран |
| 35 | Unlit - Transparent Masked 3 | `Hidden/Unlit/Transparent Masked 3` | ngui-unlit | 2 | 2 | да | 0 | пересобран |
| 36 | Unlit - Transparent Packed | `Unlit/Transparent Packed` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 37 | Unlit - Transparent Packed 1 | `Hidden/Unlit/Transparent Packed 1` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 38 | Unlit - Transparent Packed 2 | `Hidden/Unlit/Transparent Packed 2` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 39 | Unlit - Transparent Packed 3 | `Hidden/Unlit/Transparent Packed 3` | ngui-unlit | 1 | 1 | да | 0 | пересобран |
| 40 | Unlit-Alpha | `Unlit/Transparent` | unity47-unlit-alpha | 1 | 1 | да | 5 | пересобран |
| 41 | UnlitSolidColor | `ProBuilder/Unlit Solid Color` | probuilder | 1 | 1 | да | 1 | пересобран |
| 42 | WFX_S Add Scroll | `WFX/Scroll/Additive` | wfx | 3 | 3 | да | 1 | пересобран |
| 43 | WFX_S Multiply Soft Scroll | `WFX/Scroll/Multiply Soft Tint` | wfx | 3 | 1 | да | 1 | пересобран |
| 44 | WFX_S Particle Add A8 | `WFX/Additive Alpha8` | wfx | 3 | 3 | да | 6 | пересобран |
| 45 | WFX_S Particle AddSoft A8 | `WFX/Additive (Soft) Alpha8` | wfx | 3 | 3 | да | 1 | заглушка→пересобран (6.1.4) |
| 46 | WFX_S Particle Multiply A8 | `WFX/Multiply Alpha8` | wfx | 2 | 3 | да | 1 | заглушка→пересобран (6.1.4) |
| 47 | WFX_S Smoke Scroll | `WFX/Scroll/Smoke` | wfx | 3 | 1 | да | 1 | пересобран |
| 48 | Camera-DepthNormalTexture | `Hidden/Camera-DepthNormalTexture` | unity-builtin:default-resources | 3 | 10 | да | - | встроенный |
| 49 | Camera-DepthTexture | `Hidden/Camera-DepthTexture` | unity-builtin:default-resources | 3 | 9 | да | - | встроенный |
| 50 | Font | `GUI/Text Shader` | unity-builtin:default-resources | 2 | 1 | да | - | встроенный |
| 51 | Internal-BlitCopy | `Hidden/BlitCopy` | unity-builtin:default-resources | 1 | 1 | да | - | встроенный |
| 52 | Internal-Clear | `Hidden/InternalClear` | unity-builtin:default-resources | 0 | 8 | да | - | встроенный |
| 53 | Internal-CombineDepthNormals | `Hidden/Internal-CombineDepthNormals` | unity-builtin:default-resources | 0 | 1 | да | - | встроенный |
| 54 | Internal-ErrorShader | `Hidden/InternalErrorShader` | unity-builtin:default-resources | 0 | 1 | да | - | встроенный |
| 55 | Internal-Flare | `Hidden/Internal-Flare` | unity-builtin:default-resources | 0 | 1 | да | - | встроенный |
| 56 | Internal-GUITexture | `Hidden/Internal-GUITexture` | unity-builtin:default-resources | 1 | 1 | да | - | встроенный |
| 57 | Internal-GUITextureBlit | `Hidden/Internal-GUITextureBlit` | unity-builtin:default-resources | 1 | 1 | да | - | встроенный |
| 58 | Internal-GUITextureClip | `Hidden/Internal-GUITextureClip` | unity-builtin:default-resources | 1 | 1 | да | - | встроенный |
| 59 | Internal-GUITextureClipText | `Hidden/Internal-GUITextureClipText` | unity-builtin:default-resources | 1 | 1 | да | - | встроенный |
| 60 | Internal-Halo | `Hidden/Internal-Halo` | unity-builtin:default-resources | 0 | 1 | да | - | встроенный |
| 61 | Internal-PrePassCollectShadows | `Hidden/Internal-PrePassCollectShadows` | unity-builtin:default-resources | 1 | 1 | да | - | встроенный |
| 62 | Internal-PrePassLighting | `Hidden/Internal-PrePassLighting` | unity-builtin:default-resources | 3 | 3 | да | - | встроенный |
| 63 | Shadow-ScreenBlur | `Hidden/Shadow-ScreenBlur` | unity-builtin:default-resources | 1 | 1 | да | - | встроенный |
| 64 | Shadow-ScreenBlurRotated | `Hidden/Shadow-ScreenBlurRotated` | unity-builtin:default-resources | 1 | 1 | да | - | встроенный |
| 65 | Sprites-Default | `Sprites/Default` | unity-builtin:default-resources | 5 | 1 | да | - | встроенный |
| 66 | Normal-Diffuse | `Diffuse` | unity-builtin:builtin-extra | 2 | 4 | да | - | встроенный |
| 67 | Normal-VertexLit | `VertexLit` | unity-builtin:builtin-extra | 5 | 5 | да | - | встроенный |
| 68 | UI-Default | `UI/Default` | unity-builtin:builtin-extra | 9 | 1 | да | - | встроенный |
| 69 | UI-DefaultFont | `UI/Default Font` | unity-builtin:builtin-extra | 8 | 1 | да | - | встроенный |

## Встроенные шейдеры (22): пересобирать не нужно

`unity default resources` (18): `Camera-DepthNormalTexture`, `Camera-DepthTexture`, `Font`
(`Shader "GUI/Text Shader"`), `Internal-BlitCopy`, `Internal-Clear`, `Internal-CombineDepthNormals`,
`Internal-ErrorShader`, `Internal-Flare`, `Internal-GUITexture`, `Internal-GUITextureBlit`,
`Internal-GUITextureClip`, `Internal-GUITextureClipText`, `Internal-Halo`,
`Internal-PrePassCollectShadows`, `Internal-PrePassLighting`, `Shadow-ScreenBlur`,
`Shadow-ScreenBlurRotated`, `Sprites-Default`.

`unity_builtin_extra` (4): `Normal-Diffuse`, `Normal-VertexLit`, `UI-Default`, `UI-DefaultFont`.
В 6.1.4 они в контейнере бандлов APK; файлов в проекте по определению нет, гейт считает их
`builtin`. Материалы на них не ссылаются (кроме одного `.mat` на встроенный guid `000…f000…`,
не шейдер проекта).

## Заглушки (40): что было потеряно

- 77 пассов на 47 проектных шейдерах; из них **31** содержат `SetTexture` (fixed-function часть
  переносится как есть). Остальные пассы — состояние плюс скомпилированные программы.
- CG/HLSL исходника в дампе нет: Unity 4 сохраняет результат компиляции (GLSL), а не исходник.
  Правило: пересборка по GLSL и состоянию пассов, не «по памяти».
- Типовой дефект заглушки AssetRipper: один сабшейдер, `LOD 200`, `RenderType=Opaque`, один
  `_MainTex`, surface-шейдер Lambert; настоящие `Blend`/`ZWrite`/`Cull`/`Offset`/`LOD`/теги и
  несколько сабшейдеров потеряны — отсюда чёрные квады (лестницы) и прозрачные панели.

## Пересборка 40 заглушек (Ф1)

`tools/rebuild_shaders.py` берёт из `tools/shader-extract/*.txt` свойства, LOD, теги, состояние
пассов и `SetTexture` **дословно** и подставляет только тела программ (CG вместо GLSL). Порты
относительно 5.0.5:

- `CODES` ключуется **именем ассета** (в 6.1.4 сдвинулись индексы, исчез `DirtyLens`);
- добавлена проверка «число пассов в тексте == числу тел в CODES» (при несовпадении — ошибка);
- 37 общих шейдеров — те же CG-трансляции 5.0.5, проверенные `--check` (было `40 rebuilt, 0 drifted`);
- 3 новых — тела написаны заново по 6.1.4:
  - `Mobile/Diffuse` (3 пасса): FORWARD на `multi_compile_fwdbase` + `multi_compile_fog`,
    `ShadeSH9`/`DecodeLightmap` + `_LightColor0*saturate(dot(N,L))` + `LIGHT_ATTENUATION`;
    PREPASS base (нормаль `*0.5+0.5`); PREPASS final (текстура × lightmap под `LIGHTMAP_ON`,
    `ZWrite Off` из текста). Fallback `Mobile/VertexLit` сохранён;
  - `WFX/Additive (Soft) Alpha8`: ffp-цепочка как у `Additive Alpha8`, отличается только
    `Blend OneMinusDstColor One` (состояние скопировано) → тело `WFX_PARTICLE_ADD_A8`;
  - `WFX/Multiply Alpha8`: `Blend Zero SrcColor`; fp в APK не скомпилирован (только vp), смысл из
    ffp `combine texture alpha * primary` → `col.a = vertexColor.a * tex.a * softFade;
    return fixed4(col.rgb * col.a, 1)` (умножение фона на alpha8-маску × цвет вершины).

Происхождение (upstream не скачивался, в репо исходников NGUI 3.x / WFX / ProBuilder /
MADFINGER нет; все 40 — свой код по GLSL, метка в шапке каждого файла и в `ORIGIN`):

| семейство | шт | из них пересобрано | откуда | метка |
|---|---|---|---|---|
| `ngui-unlit` (Unlit/…, Hidden/Unlit/…) | 24 | 24 | по тексту и GLSL 6.1.4 (семейство NGUI 3.x) | опознание `probable` |
| `unity47-mobile` (Mobile/…) | 6 | 3 (Mobile-VertexLit, OnlyDirectionalLights, Mobile-Diffuse) | 3 настоящих уже в проекте; 3 — по GLSL/UnityCG | `verified` (GLSL), upstream `unknown` |
| `madfinger` (MADFINGER/…) | 4 | 2 (blinking-god-rays, god-rays) | по GLSL; 2 частицы — настоящие в проекте | `probable` |
| `wfx` (WFX/…) | 6 | 6 (вкл. 2 новых) | по GLSL/ffp | `probable` |
| `probuilder` (ProBuilder/…, pb_…) | 4 | 4 | по GLSL (простые unlit/diffuse + vertex color) | `probable` |
| `unity47-unlit-alpha` (Unlit-Alpha) | 1 | 1 | `Unlit/Transparent` Unity 4.7 по GLSL | `verified` |
| builtin (2 контейнера) | 22 | 0 | не пересобирать | `verified` |

## Адаптации под Unity 2021.3 (без изменения поведения)

- `_LightColor0` без множителя `*2.0` из шейдер-модели 4.7 (в 2021 те же значения без множителя).
- Fixed-function `combine … double` на лайтмапе → `DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, uv))`.
- Тени через `LIGHT_ATTENUATION`/`AutoLight.cginc`; легаси `SHADOWCOLLECTOR` оставлен как в APK,
  в 2021 forward-путём не вызывается.
- `fract` → `frac`, `UNITY_MATRIX_MVP` → `UnityObjectToClipPos`.
- Пассы с `SetTexture` перенесены дословно; где в пассе есть и программа, и `SetTexture`, программа
  стоит первой (ShaderLab не принимает `CGPROGRAM` после начала `SetTexture`; порядок строк
  состояния гейт не сравнивает).

## Проверки Ф1 (реальный вывод — в `docs/report-shaders.md`)

- `compare_shaders.py --gate` → `total 69 | match 47 | placeholder 0 | drift 0 | builtin 22 |
  missing 0`, `gate: PASS`, exit 0; `exports/shader-compare.json`.
- `grep -rl DummyShaderTextExporter client/Assets --include='*.shader' | wc -l` → 0.
- `git diff --name-only -- '*.shader.meta'` → пусто; `-- '*.mat'` → пусто.
- Компиляция Unity 2021.3.45f2 batchmode (копия `workmaps-shaders`): `TOTAL shaders=47
  withErrors=0 withWarnings=0`, `Shader error` = 0, `error CS` = 0; негативный тест (битый токен)
  дал `withErrors=1` — проверка реально ловит ошибки.
- Визуал `Labyrinth` / `Ladder` (-3.5, 74, -34): до — тёмный непрозрачный прямоугольник, после —
  решётка с прозрачностью (PNG в `docs/shader-f1/`, статистика в `docs/report-shaders.md`).

## Не проверено / риски

- **Попиксельная идентичность** пересобранных шейдеров APK на устройстве не проверялась; визуал
  проверен на `Labyrinth`/`Ladder` в редакторе (компиляция + картинка), не на телефоне.
- **Fixed-function пассы** (31 пасс с `SetTexture`): в 2021.3 компилируются; что рисуют на
  устройстве — не измерено (как и в 5.0.5).
- **Soft particles (WFX)** и `WFX/Multiply Alpha8`: ветка `SOFTPARTICLES_ON` и формула умножения —
  вывод из ffp-цепочек; fp в APK для WFX 6.1.4 не скомпилирован (только vp).
- **NGUI `_ClipArgs`**: в APK часть `vec2`, часть `vec4`; в CG все `float4` — безопасно (NGUI
  передаёт Vector4), проверено компиляцией, не картинкой.
- **Mobile/Diffuse**: PREPASS-пассы в forward-пути не исполняются; `*2.0` из GLSL 4.7 в CG не
  переносился (единообразно с `Mobile/VertexLit` 5.0.5) — яркость Lambert в 2021 может отличаться
  от APK на множитель.
- **`tools/unity_env.sh` 6.1.4**: не распаковывает `libicu74`/`libssl1.1` (условие проверяет
  только `libxml2.so.2`) и падает при пустом `LD_LIBRARY_PATH` (`set -u`); для прогонов
  использован общий `~/bs/tools-binaries/libcompat`. Сам файл не правил (не моя зона).
- **Хвостовой блоб** 8–20 байт в объекте Shader — `unknown`, сохранён hex.

## Воспроизведение

```sh
cd /home/vlal/bs/6.1.4
python3 tools/extract_shader_texts.py --data recovered/6.1.4/apk/assets/bin/Data \
    --out tools/shader-extract
python3 tools/compare_shaders.py --gate --inventory tools/shader-extract/inventory.json \
    --client client/Assets --json exports/shader-compare.json
python3 tools/rebuild_shaders.py --out /home/vlal/bs/6.1.4   # только для placeholder
grep -rl DummyShaderTextExporter client/Assets --include='*.shader' | wc -l   # 0
```

Файлы в `tools/shader-extract/`: `shader_NN_<имя>.txt` — текст как в APK (с GLSL),
`shader_NN_<имя>.meta.json` — `name`, `declaredName`, `family`, `properties[]`, `passState[]`,
`hasCompiledPrograms`, `compiledProfiles`, `sha256`, `source="apk"`, `inventory.json` — 69 записей,
разбивка по контейнерам/семействам/группам (`text_intact` 47, `ripper_placeholder` 0, `builtin` 22,
`missing` 0 после Ф1).
