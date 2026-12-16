# Ф1. Шейдеры — отчёт (Block Strike 6.1.4 → Unity 2021.3.45f2)

Дата: 2026-12-16. Ветка `restore/6.1.4`, база `6c807369`. Правки — только в `client/Assets/Shader/**`,
`client/Assets/Resources/shaders/**` (40 `.shader`), `tools/` (3 инструмента + `tools/shader-extract/`),
`exports/shader-compare.json`, `docs/` (этот отчёт, `docs/shader-recovery.md`, `docs/shader-f1/`).
Прод `client/` не открывался в Unity; все прогоны — на копии `~/bs/workmaps-shaders/client`.

## Итог

- Пересобраны все **40** заглушек `DummyShaderTextExporter`; 7 настоящих шейдеров не тронуты.
- APK 6.1.4 (694 сериализованных файла, Unity 4.7.2f1): **69** объектов Shader = **47** проектных + **22**
  встроенных; ошибок парсинга — **0**. Извлечены 3 новых относительно 5.0.5 шейдера:
  `Mobile-Diffuse`, `WFX_S Particle AddSoft A8`, `WFX_S Particle Multiply A8`.
- `compare_shaders.py --gate` → `total 69 | match 47 | placeholder 0 | drift 0 | builtin 22 | missing 0`,
  `gate: PASS` (exit 0).
- `grep -rl DummyShaderTextExporter client/Assets --include='*.shader' | wc -l` → **0**.
- `.shader.meta`: **0** изменённых (GUID сохранены), `.mat`: **0** изменённых.
- Компиляция в Unity 2021.3.45f2 (batchmode, копия): **47 шейдеров, withErrors=0, withWarnings=0**;
  в логе `Shader error` — **0**, `error CS` — **0**.
- Визуал: `Labyrinth` / `Ladder` (-3.5, 74, -34), материал `Ladder` → `Unlit/Transparent Colored`.
  До: непрозрачный тёмный прямоугольник (заглушка). После: решётка, фон виден сквозь прозрачные
  пиксели. Скриншоты: `docs/shader-f1/ladder-labyrinth-before.png` / `-after.png`.

## 1. Инструменты и данные 6.1.4

Портированы из 5.0.5 (`~/Downloads/BS-decomp-5.0.5-feature-export-5.0.5-latest/tools`):

- `tools/extract_shader_texts.py` — добавлена сборка `.splitN`-файлов APK 6.1.4: большие сериализованные
  файлы разрезаны на куски по 1 МиБ (`<name>.split0..N`, 84 группы / 323 файла), заголовок `split0`
  объявляет полный размер, поэтому части склеиваются в память и разбираются как один файл.
  `split1..N` в обходе пропускаются (иначе дубликаты). Остальной код (формат Unity 4.7.2f1 v9,
  объект Shader classID 48, парсер ShaderLab) не менялся.
- `tools/compare_shaders.py` — без изменений.
- `tools/rebuild_shaders.py` — `CODES` переведён с индекса инвентаря на **имя ассета** (индексы в 6.1.4
  другие, а в 5.0.5 был ещё `DirtyLens`, которого в 6.1.4 нет); добавлена проверка «число пассов в
  тексте == числу тел в CODES»; добавлены 3 новых шейдера; шапка файлов говорит про 6.1.4.
- `tools/shader-extract/` — **данные 6.1.4** (69 `.txt` + 69 `.meta.json` + `inventory.json`).

Проверка парсера на 6.1.4 (7 настоящих шейдеров из HEAD против извлечённого текста APK):
`selfcheck: 7 exported shaders with real text … selfcheck: PASS`, у всех 7 `bytes=identical`
(`Mobile-Lightmap-Unlit`, `Mobile-Particle-Add`, `Mobile-Particle-Alpha`,
`Mobile-Particle-Alpha-VertexLit`, `Particle Alpha Blend`, `Particles Additive Culled`, `TextureSimple`).

## 2. Пересборка 40 заглушек

```sh
python3 tools/extract_shader_texts.py --data recovered/6.1.4/apk/assets/bin/Data --out tools/shader-extract
python3 tools/compare_shaders.py --gate --inventory tools/shader-extract/inventory.json \
    --client client/Assets --json exports/shader-compare.json
python3 tools/rebuild_shaders.py --out /home/vlal/bs/6.1.4
```

- 37 шейдеров, общих с 5.0.5: свойства, LOD/теги сабшейдеров, состояние пассов и `SetTexture` берутся
  дословно из текста 6.1.4; тела программ — те же CG-трансляции GLSL, что прошли приёмку в 5.0.5.
- 3 новых (в 5.0.5 их не было), тела написаны под GLSL/ffp-цепочку 6.1.4:
  - `Mobile-Diffuse` (`Mobile/Diffuse`, 3 пасса): FORWARD — `multi_compile_fwdbase` + `multi_compile_fog`,
    `ShadeSH9`/`DecodeLightmap` + `_LightColor0 * saturate(dot(N, L))` + `LIGHT_ATTENUATION`;
    PREPASS base — нормаль `*0.5+0.5`; PREPASS final — текстура (+ lightmap под `LIGHTMAP_ON`), `ZWrite Off`
    из текста. Fallback `Mobile/VertexLit` сохранён.
  - `WFX_S Particle AddSoft A8` (`WFX/Additive (Soft) Alpha8`): цепочка ffp та же, что у `Additive Alpha8`
    (`constant*primary`, `texture alpha*previous double`), отличается только `Blend OneMinusDstColor One`
    (состояние скопировано дословно) → тело `WFX_PARTICLE_ADD_A8` (с soft particles `_InvFade`).
  - `WFX_S Particle Multiply A8` (`WFX/Multiply Alpha8`): `Blend Zero SrcColor`; fp в APK не скомпилирован
    (только vp), смысл из ffp-цепочек: `combine texture alpha * primary` (+ lerp к (1,1,1,1));
    тело: `col.a = vertexColor.a * tex.a * softFade; return fixed4(col.rgb * col.a, 1)` → `dst *= a*color`.
- `python3 tools/rebuild_shaders.py --check` (на момент, когда заглушки ещё были placeholder):
  `40 rebuilt, 0 drifted`.
- Между 6.1.4 и 5.0.5 у общих шейдеров состояние/свойства совпадают (`drift 0` по 6.1.4-тексту);
  отличия только внутри скомпилированных программ, которые гейт не сравнивает.

## 3. Гейты (реальный вывод)

```sh
$ python3 tools/compare_shaders.py --gate --inventory tools/shader-extract/inventory.json \
      --client client/Assets --json exports/shader-compare.json
total 69 | match 47 | placeholder 0 | drift 0 | builtin 22 | missing 0
project .shader files: 47, orphan (not in APK inventory): 0
placeholder == hasCompiledPrograms: n/a (no placeholders left)
gate: PASS
$ echo $?
0

$ grep -rl DummyShaderTextExporter client/Assets --include='*.shader' | wc -l
0
$ git diff --name-only -- '*.shader.meta' | wc -l
0
$ git diff --name-only -- '*.mat' | wc -l
0
```

До пересборки (для протокола): `total 69 | match 7 | placeholder 40 | drift 0 | builtin 22 | missing 0`.

## 4. Компиляция в Unity 2021.3.45f2 (только копия `workmaps-shaders`)

Временный editor-скрипт `Assets/Editor/BS614Shaders/ShaderCompileCheck.cs` (лежит только в копии,
в репозиторий не попал): `AssetDatabase.ImportAsset(..., ForceUpdate)` для всех `.shader` в
`Assets/Shader` и `Assets/Resources/shaders`, затем `ShaderUtil.GetShaderMessages` +
`ShaderUtil.ShaderHasError`; отчёт в `workmaps-shaders/shader-check.log` (копия:
`docs/shader-f1/shader-compile-check.txt`).

```sh
UNITY=/home/vlal/Unity/Hub/Editor/2021.3.45f2/Editor/Unity
LD_LIBRARY_PATH=/home/vlal/bs/tools-binaries/libcompat/root/usr/lib/x86_64-linux-gnu \
DISPLAY=:0 XAUTHORITY=… "$UNITY" -batchmode -quit -projectPath /home/vlal/bs/workmaps-shaders/client \
  -executeMethod ShaderCompileCheck.Run -logFile /home/vlal/bs/workmaps-shaders/shader-compile.log
```

Вывод:
```
unity_exit=0
[BS614 Shaders] TOTAL shaders=47 withErrors=0 withWarnings=0
grep -c "error CS"   shader-compile.log → 0
grep -c "Shader error" shader-compile.log → 0
```
Негативный тест (скрипт реально ловит ошибки): в копии в `Mobile-Diffuse.shader` временно вставлен
`broken_token_here;` → `unity_exit=1`, `TOTAL shaders=47 withErrors=1`, в отчёте
`syntax error: unexpected token 'broken_token_here'`, в логе `Shader error` = 57. Файл восстановлен
из репозитория побайтово, повторный чистый прогон — снова `withErrors=0`.

Замечание по среде (не правил, не мои пути): `tools/unity_env.sh` в 6.1.4 не распаковывает
`libicu74`/`libssl1.1` (условие проверяет только наличие `libxml2.so.2`), а при пустом
`LD_LIBRARY_PATH` падает с `unbound variable` из-за `set -u`. Использован полный общий каталог
`~/bs/tools-binaries/libcompat/root/usr/lib/x86_64-linux-gnu` (как у соседнего агента).

## 5. Визуальная проверка: `Labyrinth`, объект `Ladder`

Временный editor-скрипт (только в копии) открывал
`Assets/Levels/Maps/HungerGames/Labyrinth/Labyrinth.unity`, находил `Ladder` около (-3.5, 74, -34),
ставил камеру с `clearFlags=SolidColor` (мажента `(1,0,1)`), рендерил в RenderTexture 1024×768 с 5
ракурсов, сохранял PNG и считал статистику пикселей.

Данные цели: `ladders=6` в сцене; target `(-3.50, 74.00, -34.00)`, bounds center `(-3.000, 79.500,
-33.950)` size `(1.000, 11.000, 0.000)`, материал `Ladder`, шейдер `Unlit/Transparent Colored`,
текстура `Ladder 64x64`, меш `Renderer-1974` (4 вершины, 2 треугольника).

| кадр | файл | весь кадр: magenta / dark(<70) | кроп лестницы (x470..570, y520..700): magenta / dark |
|---|---|---|---|
| до (заглушка из HEAD) | `docs/shader-f1/ladder-labyrinth-before.png` | 40.43% / 1.94% | 39.7% / 54.8% |
| после (пересобран) | `docs/shader-f1/ladder-labyrinth-after.png` | 41.35% / 0.86% | 79.6% / 14.8% |

На скриншотах видно: до — сплошной тёмный вертикальный прямоугольник на всю высоту квада; после —
решётка лестницы, сквозь прозрачные пиксели просвечивает стена/фон (доля фона в кропе выросла с
39.7% до 79.6%, доля тёмных пикселей упала с 54.8% до 14.8% — остались только перекладины).

Все лестницы сцены используют тот же шейдер: статический аудит (скрипт по YAML сцен и `.mat`/`.meta`):
`Ladder` встречается в **18** сценах (**69** объектов), у 62 объектов есть MeshRenderer, все 62
рендерера ссылаются на один материал `Ladder.mat` (guid `d2fc018a1b27b734ba6f60ff3b120316`) →
шейдер `Assets/Resources/shaders/Unlit - Transparent Colored.shader` (guid
`681923eab06af3449ab5db4e0c0d44eb`, `.shader.meta` не менялся). 7 объектов `Ladder` без рендерера
в сцене (вероятно, контейнеры/префаб-инстансы) — не влияет на шейдер.

## 6. Использование шейдеров (для приоритетов других фаз)

180 `.mat` в `client/Assets`; `m_Shader: {fileID: 0}` — 0; 25 проектных шейдеров + 1 ссылка на
встроенный guid `000…f000…` (не мой путь). Топ по материалам: `Mobile-Lightmap-Unlit` 89 (настоящий),
`Mobile-VertexLit-OnlyDirectionalLights` 17, `Mobile-Particle-Alpha-VertexLit` 9 (настоящий),
`Mobile-VertexLit` 8, `Mobile-Particle-Alpha` 8 (настоящий), `TextureSimple` 7 (настоящий),
`Mobile-Particle-Add` 6 (настоящий), `WFX_S Particle Add A8` 6, `Unlit - Transparent Colored` 5
(Ladder), `Unlit-Alpha` 5, `DiffuseVertexColor` 4; 3 новых: `Mobile-Diffuse` 1,
`WFX_S Particle AddSoft A8` 1, `WFX_S Particle Multiply A8` 1. 24 NGUI-шейдера лежат в
`Resources/shaders` и частью грузятся через `Shader.Find` — счётчик материалов занижен.

## 7. Риски и недоделки (честно)

- CG-тела 37 общих шейдеров — те же, что в 5.0.5; визуальная попиксельная сверка с APK на устройстве
  не делалась (только компиляция + визуал Ladder в редакторе). `WFX/Additive (Soft) Alpha8` и
  `WFX/Multiply Alpha8`: fp в APK не скомпилирован (только vp, `!!GLES`), поведение выведено из
  fixed-function `SetTexture`-цепочек; для Multiply Alpha8 формула `dst *= a*color` — вывод, не
  побайтовое совпадение с оригиналом.
- `Mobile/Diffuse`: в 6.1.4 это форвардный Lambert с `*2.0` в GLSL Unity 4.7; в CG для 2021.3
  множитель не ставился (как в принятом 5.0.5 `Mobile/VertexLit`), PREPASS-пассы в forward-пути не
  исполняются и проверены только компиляцией.
- `WFX_S Particle Multiply A8`: свойство `_InvFade` используется в soft-fade; цвет фона/тусклость
  множителя на живых частицах не смотрелась (в сценах — 1 материал, отдельной сцены с ним не
  проверял).
- Fixed-function пассы (`SetTexture`, 31 из 77 пассов проектных шейдеров) в 2021.3 компилируются, но
  что они рисуют на устройстве — не проверялось (как и в 5.0.5).
- Проверка визуала — только `Labyrinth`/`Ladder` в копии; остальные 17 сцен с `Ladder` статически
  используют тот же материал/шейдер, но не рендерились.
- `docs/shader-f1/shader-compile-check.txt` — отчёт последнего чистого прогона; сам временный
  скрипт в репозиторий не входит (жизнь только в копии `workmaps-shaders`).
