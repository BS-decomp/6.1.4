# План восстановления Block Strike 6.1.4 (Unity 2021.3.45f2)

Дата: 2026-12-16. Репозиторий: `/home/vlal/bs/6.1.4`. Проект: `client/`. Эталон 5.0.5:
`/home/vlal/Downloads/BS-decomp-5.0.5-feature-export-5.0.5-latest`. Источник истины — APK
`original/apk/com.rexetstudio.blockstrike_6.1.4_1964.apk` + `git HEAD` + `tools/unity-editor/LightmapBinding/*.json`.
Ничего не менять в коде/ассетах/сценах и не запускать Unity на `client`, пока не выполнен Ф0 и
не согласован порядок из §6.

## 1. Цель

Проект открывается в Unity 2021.3.45f2 у любого разработчика и визуально 1:1 с оригинальным
APK 6.1.4: восстановлен свет/лайтмапы; прозрачные материалы (лестницы и прочие) рисуются как
в оригинале; главное меню (NGUI) показывает спрайты, текст, фон и камеру неба; запуск идёт с
`AwakeScene` с переходами `AwakeScene -> Logo -> GDPR -> Menu -> карта` как в оригинале.

## 2. Общий диагноз (7 строк)

1. 40 из 47 `.shader` в `client/Assets` — заглушки `DummyShaderTextExporter` (включая 24 NGUI из
   `Assets/Resources/shaders`); из-за этого `Ladder.mat` (`Unlit/Transparent Colored`) рисует
   непрозрачный тёмный квад, UI-атласы и WFX/VertexLit ломаются. Настоящий текст шейдеров есть в APK.
2. Лайтмапы не потеряны: 71 атлас `LightmapFar-0.png` на месте с GUID APK; индексы и ST рендереров
   живы в `git HEAD` и в 71 манифесте `LightmapBinding/*.json`. Но `LightingData.asset` в 2021
   создать нельзя (проверено движком), а `LegacyLightmapBinder` в сцены не установлен; 70 сцен
   после геометрии пересохранены и уже потеряли поля Unity 4 (`m_LightmapIndex`/`m_LightmapTilingOffset`).
3. Меню — NGUI (не uGUI/TMP): сцена и 2660 MonoBehaviour целы, но у 3 префабов-атласов
   `material: {fileID: 0}` (356 из 621 спрайта без материала), `Assets/Texture2D/UI Atlas.png`
   512×512 вместо 1024×512 (координаты спрайтов до 970×512), в `Menu.unity` нет `TimerManager`
   (NRE в `UILabel.OnFontTextureRebuilt`), потеряна 7-я камера неба (layer 15) и часть `RenderSettings`.
4. Запуск: загрузчик в `AwakeScene` выключен (`m_Enabled: 0`), ключ RC4 считается из размеров
   `classes.dex` и `Assembly-CSharp.dll` (в редакторе файлов нет), xLua `DllImport("xlua")` не
   имеет Linux-нативки (`DllNotFoundException`), AndroidJNI-код падает в редакторе.
5. Лайтмапы восстанавливаются одним рычагом (биндер + импорт атласов), внешний вид — вторым
   (порт шейдеров), меню и запуск — отдельными независимыми правками. Смешивать фазы нельзя:
   каждая — свой коммит-кандидат с откатом.
6. Ограничения, которые надо принять: `LightingData.asset` невосстановим (нет `BakedAmbientProbe`,
   per-light outputs, probes — в APK их данных для 2021 нет); online/Photon, реклама, биллинг,
   Android-разрешения в редакторе не работают; 32-битная нативка APK — не задача редактора.

## 3. Ф0. Гигиена репозитория и рабочие копии (обязательно до фаз)

Состояние сейчас: `git status --short` = 70 модифицированных сцен `client/Assets/Levels/**` + 165
untracked записей (`*Settings.lighting`, `RecoveredGeometry/`, `Assets/Editor/BlockStrikeRecovery/`,
`tools/`, `docs/investigate-*.md`, `client/RecoveryBackups/`, `.cache/`). `git checkout -- client/Assets/Levels`
делать **нельзя** — сотрёт восстановленную геометрию; Unity 4 поля уже есть в `HEAD` и манифестах.

Шаги (агент «интегратор», 0.5–1 ч):
1. В `/home/vlal/bs/6.1.4` создать ветку от `main` (`ba16d37`) и резервный тег:
   `git switch -c restore/6.1.4 && git tag backup/pre-restore-20261216`.
2. Закоммитить текущее состояние логическими коммитами, НЕ добавляя `client/Library/`, `Logs/`,
   `client/RecoveryBackups/`, `.cache/` (локально исключить в `.git/info/exclude`, не в `.gitignore`):
   - `docs` + `tools` (включая `docs/investigate-*.md`, `tools/unity-editor/`);
   - `ProjectSettings/`, `Packages/`, новые `Assets/Editor/**`, `*Settings.lighting` + `.meta`;
   - результат геометрии: 70 сцен, `Assets/RecoveredGeometry/`, `Assets/RecoveredGeometry.meta`.
3. Проверка: `git status --short` пуст (кроме исключённых локальных папок), `git log --oneline -4`
   показывает коммиты Ф0.
4. Единственная рабочая копия для Unity-прогонов: `/home/vlal/bs/workmaps-restore/client`
   (`cp -a /home/vlal/bs/6.1.4/client /home/vlal/bs/workmaps-restore/`, ~1.7 ГБ, Library копируется
   для быстрого импорта; при переходе между фазами синхронизировать `Assets/` из коммита фазы).
   Все batchmode/Play-прогоны делать только на копии. Перенос в боевой `client` — после приёмки
   фазы и только когда заказчик разрешит закрыть GUI-инстанс; проверка перед установкой:
   `pgrep -af 'Unity.*-projectPath /home/vlal/bs/6.1.4/client'` и `test ! -e client/Temp/UnityLockfile`.
   Никогда не запускать `pkill`/`kill` Unity самостоятельно.

## 4. Фазы

Каждая фаза = ветка от `restore/6.1.4` + один коммит-кандидат; откат — `git revert <commit>` или
возврат к тегу `restore-fN-ok` (ставить после приёмки фазы).

### Ф1. Шейдеры (агент «шейдеры» + проверяющий «компиляция», 4–6 ч)

Файлы-цели: все 40 заглушек в `client/Assets/Shader/*.shader` и `client/Assets/Resources/shaders/*.shader`
(список: `Unlit *` 24 шт., `DiffuseVertexColor`, `MADFINGER-blinking-god-rays`, `MADFINGER-god-rays`,
`Mobile-Diffuse`, `Mobile-VertexLit`, `Mobile-VertexLit-OnlyDirectionalLights`, `pb_HideVertices`,
`pb_UnlitVertexColor`, `Unlit-Alpha`, `UnlitSolidColor`, `WFX_S Add Scroll`, `WFX_S Multiply Soft Scroll`,
`WFX_S Particle Add A8`, `WFX_S Particle AddSoft A8`, `WFX_S Particle Multiply A8`, `WFX_S Smoke Scroll`).
Не трогать 7 настоящих: `Mobile-Lightmap-Unlit`, `Mobile-Particle-Add`, `Mobile-Particle-Alpha`,
`Mobile-Particle-Alpha-VertexLit`, `Particles Additive Culled`, `TextureSimple`, `Particle Alpha Blend`.

Шаги:
1. Портировать инструменты из 5.0.5 в `6.1.4/tools/`: `extract_shader_texts.py`, `compare_shaders.py`,
   `rebuild_shaders.py`, при необходимости `tools/shader-extract/` (эталонный выход 5.0.5 — только
   для сверки, не подменять им данные 6.1.4). Адаптировать пути к `recovered/6.1.4/apk/assets/bin/Data`.
2. Извлечь тексты из APK 6.1.4 (694 сериализованных файла; для `UI Atlas`/шейдеров искать в
   `sharedassets*.assets*`): `python3 tools/extract_shader_texts.py --data recovered/6.1.4/apk/assets/bin/Data --out tools/shader-extract`.
   Ожидание: 47 проектных шейдеров 6.1.4 (плюс 22 builtin, если считает инвентарь), 0 ошибок парсинга;
   отдельно убедиться, что извлечены 3 новых: `Mobile-Diffuse`, `WFX_S Particle AddSoft A8`,
   `WFX_S Particle Multiply A8`.
3. Пересобрать 40 заглушек:
   - 37 общих с 5.0.5 (38 переписанных в 5.0.5 минус `DirtyLens_01_ParticleMobile_HUD`, которого в
     6.1.4 нет): либо скопировать текст из 5.0.5 после `compare_shaders.py` по 6.1.4 (`drift 0`),
     либо прогнать `rebuild_shaders.py` на извлечённых текстах 6.1.4;
   - 3 новых — добавить CG-тела в `rebuild_shaders.py` по их GLSL из `tools/shader-extract/shader_*.txt`
     (правила 5.0.5: свойства/теги/LOD/состояние пассов и `SetTexture` дословно, тела по GLSL;
     `UNITY_MATRIX_MVP` -> `UnityObjectToClipPos`, `DecodeLightmap` и т.д.);
   - записывать только `.shader`, **`.shader.meta` не трогать**: GUID материалов сохраняются
     (например `Unlit - Transparent Colored.shader.meta` guid `681923eab06af3449ab5db4e0c0d44eb` —
     на него ссылаются 5 материалов, включая `Assets/Material/Ladder.mat`). Внутренние имена
     `Shader "..."` должны совпадать с APK/5.0.5 (24 NGUI-шейдера грузятся через `Shader.Find`).
4. Временно (не в коммит) добавить editor-скрипт компиляции шейдеров в `workmaps-restore/client/Assets/Editor/`
   с `AssetDatabase.ImportAsset` + `ShaderUtil.GetShaderMessages` для всех 47 файлов.
5. Проверка:
   - `python3 tools/compare_shaders.py --gate --inventory tools/shader-extract/inventory.json --client client/Assets`
     -> `gate: PASS, match 47, placeholder 0, drift 0, missing 0`;
   - `grep -rl DummyShaderTextExporter client/Assets --include='*.shader' | wc -l` -> `0`;
   - `git diff --name-only -- '*.shader.meta'` -> пусто; `git diff --name-only -- '*.mat'` -> пусто;
   - batch-компиляция на копии (§5): `Shader error` = 0, `error CS` = 0;
   - визуально на копии: `Assets/Levels/Maps/HungerGames/Labyrinth/Labyrinth.unity`, объект `Ladder`
     (-3.5, 74, -34) — видна только решётка, без тёмного прямоугольника; проверить все сцены с
     `Ladder` (23 сцены, 69 объектов) и `Labyrinth`.
Риск: CG скомпилируется без ошибок, но даст иной цвет/блендинг (fixed-function `SetTexture` в 2021
не проверен на устройстве; NGUI `_ClipArgs` vec2/vec4). Откат: `git revert` коммита Ф1.

### Ф2. Лайтмапы (агент «лайтмапы», 2–3 ч)

Файлы/данные: `tools/install_lightmap_recovery.sh`, `tools/unity-editor/LegacyLightmapBinder.cs`,
`tools/unity-editor/BlockStrikeLightmapRecovery.cs`, `tools/unity-editor/LightmapBinding/*.json` (71 шт.,
3215 рендереров = 2507 static-batched с identity ST + 708 одиночных с оригинальным ST),
`client/Assets/Levels/**/LightmapFar-0.png` (71), их `.meta`.

Шаги:
1. На `workmaps-restore/client` (Unity закрыт на копии) выполнить
   `tools/install_lightmap_recovery.sh /home/vlal/bs/workmaps-restore/client`.
   Он кладёт `Assets/Scripts/Assembly-CSharp/LegacyLightmapBinder.cs`,
   `Assets/Editor/BlockStrikeRecovery/BlockStrikeLightmapRecovery.cs` и манифесты в
   `Assets/Editor/BlockStrikeRecovery/LightmapBinding/`.
2. В Unity на копии запустить по порядку (batchmode `-executeMethod` или GUI):
   `BlockStrikeLightmapRecovery.ValidateBatch` -> `BindBatch` -> `VerifyBoundBatch` -> `BindBatch`
   повторно (идемпотентность) -> `RevertBatch` (проверка отката) -> снова `BindBatch`.
   Ожидаемые логи `[BS614 Lightmaps]`: 71 манифест, preflight ok, `found=3215/3215`, `missing=0`,
   `indexBad=0`, `offsetBad=0`; повторный Bind ничего не меняет; Revert возвращает байты сцен к
   состоянию до Bind (сверить sha256 снимка сцен).
3. Импорт атласов: написать editor-инструмент (в `tools/unity-editor/`, установка по образцу
   `install_lightmap_recovery.sh`) для 71 `LightmapFar*.png`: `textureType: 0`, sRGB on,
   `textureCompression: 0` (uncompressed), без platform override, `isReadable: 1`, mip как в APK;
   перед правкой `.meta` — бэкап. Сейчас у 237 текстур `textureType: 8`, `isReadable: 0`.
   Проверить после: `grep -l "textureType: 8" ...LightmapFar*.meta` пусто; `audit_lightmaps.py` без ошибок.
4. Применить в боевой `client` (после разрешения закрыть Unity) тем же установщиком + editor-прогоном;
   закоммитить: новые editor/runtime скрипты, `LightmapBinding/`, 71 (или 70) изменённую сцену,
   исправленные `.meta` атласов. Документировать в `docs/` что источник истины — манифесты,
   а не поля сцен.
5. Проверка: `VerifyBoundBatch` PASS; `grep -c BS614_LegacyLightmaps` по сценам = числу
   привязанных; в Scene View `Hill.unity`/`Dust.unity` есть запечённый свет, не плоский ambient.
Риск: перезапись YAML сцен и `.meta`; откат есть в инструменте (`RevertBatch`, бэкапы в
`client/RecoveryBackups/`), плюс `git revert`. Не генерировать `LightingData.asset` — доказано
невозможно. Ambient `0.61/0.68/0.78` vs `0.2` из APK — не менять молча, см. §6.

### Ф3. Главное меню NGUI (агент «меню», 3–5 ч)

Файлы: `client/Assets/GameObject/UI Atlas.prefab` (guid `5c48a992f8134ff4d8dfb54f98dc9177`),
`WeaponsAtlas.prefab` (guid `7c50ecfc1cb00ab46bb7ec33efd4d758`),
`StickersAtlas.prefab` (guid `ca473f522914ec34eb2898863131379b`),
`client/Assets/Texture2D/UI Atlas.png` (+ `.meta`, guid `9547bf04ffc1e4f4ab55f7c06286443b`),
`client/Assets/Material/{UI Atlas,WeaponsAtlas,StickersAtlas}.mat`, `client/Assets/Levels/Menu.unity`,
`client/Assets/Scripts/Assembly-CSharp/TimerManager.cs` (guid `b04f9ae90ba0d7a75435780b4558c0c6`).

Шаги:
1. Проставить материал в трёх префабах вместо `material: {fileID: 0}`:
   `UI Atlas.prefab` -> guid `ffb67ee5d7698dd43ab6f597ce9c7319` (`Assets/Material/UI Atlas.mat`),
   `StickersAtlas.prefab` -> `034a5213a54c4dc4f87cf1c0a26185a0`,
   `WeaponsAtlas.prefab` -> `5d753147a08c56f4287b426fc33b893d`. Сверить `_MainTex` этих материалов.
2. `UI Atlas.png` 1024×512: сейчас в проекте и в экспорте AssetRipper 512×512 (md5
   `d1a72f979672759e9f7a44b47ef07f7a`), а спрайты префаба до x+w=970, y+h=512. Достать настоящую
   Texture2D «UI Atlas» из `recovered/6.1.4/apk/assets/bin/Data/sharedassets3.assets.split28|25|0`,
   декодировать (ширина/высота, RGBA) и сохранить PNG в `client/Assets/Texture2D/UI Atlas.png`,
   **сохранив старый `.meta`** (guid). Проверить формат/размер: ожидается 1024×512; если в APK
   тоже 512×512 — остановиться и вынести на решение заказчика (см. §6).
   Учесть второй атлас `Assets/MonoBehaviour/UI Atlas.asset` (512×512, guid `fbed0f18...`) —
   не смешивать наборы спрайтов; проверить, что 356 спрайтов префаба после замены текстуры
   отображаются без мусора (`Panel 5`, `Aim`, `Mail` и др.).
3. `TimerManager` в `Menu.unity`: в 70 картах компонент есть в сцене, в `Menu.unity` — 0.
   Добавить в `Menu.unity` GameObject `TimerManager` с `TimerManager` (guid `b04f9ae9...`),
   `DontDestroyOnLoad` уже в `Awake`. Это убирает NRE `UILabel.OnFontTextureRebuilt -> TimerManager.In`
   (`TimerManager.cs:186`, `instance.pool`/`instance` null до `Start`). Проверить по Editor.log:
   11 NRE исчезли, `UILabel` получают текст.
4. Камера неба и RenderSettings `Menu.unity`: в 5.0.5 7 камер, в 6.1.4 6. Добавить 7-ю камеру
   `Camera` на layer 15: `m_ClearFlags: 2` (SolidColor), `m_Depth: -2`, `m_CullingMask: 32768`,
   `m_BackGroundColor: {r: 0.67058825, g: 0.8509804, b: 0.8901961, a: 0.019607844}`, active=1;
   проверить наличие объекта неба на layer 15 в 5.0.5 (`grep -n 'm_Layer: 15' .../Menu.unity`).
   Дополнить `RenderSettings` недостающими полями (`m_AmbientMode: 3`, `m_AmbientSkyColor/EquatorColor/GroundColor`,
   `m_AmbientIntensity: 1`, `m_SubtractiveShadowColor`, `m_DefaultReflectionMode`) как в 5.0.5.
   Порядок камер оставить как в 6.1.4: sky -2, Map -1, Background -0.2, Player -0.15, Weapon -0.1,
   Camera 0, Camera 2 10; `Map Camera` #43A9FF больше не должен быть виден — его перекрывает sky.
5. Проверка на копии: открыть `Menu.unity`, Play/рендер; в консоли 0 NRE от `TimerManager`,
   спрайты 621/621 с материалом, текст `UILabel` виден, фон не плоский #43A9FF; скриншот
   сравнить с 5.0.5/APK (см. §5).
Риск: ручная правка YAML сцены/префабов — делать скриптом с фиксированными fileID/guid и
бэкапом `Menu.unity`; откат `git revert`. Визуальная часть зависит от Ф1 (NGUI-шейдеры).

### Ф4. xLua и запуск с AwakeScene (агент «запуск», 6–10 ч; риск высокий)

Файлы: `client/Assets/Levels/AwakeScene.unity` (MB &33 guid `f29661307596402bddf130df4b4a1acf`,
MB &34 guid `bf4b78909d8d7d3f1e17f35d9d8f4f84`), `Assets/Scripts/Assembly-CSharp/JIJIJIJJIJIJJIJJIIIIJIIIJJIJJIIJJIJIIJJJIJJJIIJ.cs`
(загрузчик Logo + ключ), `IJJIJJIJIIJIIIIIJIJJJJJIJJIJJJIIIIJJIJIIIJJJIIJ.cs` (Android permissions),
`IJJIIIIIIJIIIIJIJIJJIJJJJJJIIJIIIIJIJJIJIJJIIIJ.cs` (строки 1374/1391/1651, AndroidJNI/Settings),
`JIIJJJJIJJJJJIIJIJIJJIJIIIIJJJJJJJJIJJIIIIIJJIIII.cs` (cctor Settings.json),
`IJJIIIIIJJIIJJJIJIJIJJIIJJJIJJIJJIJJIIJIJJIIJJJ.cs` (LuaEnv в сцене),
`JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.cs` (расшифровка строк),
`JJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ.cs` (LuaEnv, ожидает LibVersion 102/103),
`client/Assets/Resources/others/GameSettings.asset`, `SceneManager.txt`.

Шаги:
1. Нативка xLua под Linux-редактор: `DllImport("xlua")` в 112 местах, в APK только
   `libxlua.so` armeabi-v7a (Lua 5.3.4, LibVersion 103). Найти/скачать исходники xLua (в `/home/vlal`
   исходников нет: `find /home/vlal -iname '*xlua*'` пусто — проверить сеть) и собрать
   `libxlua.so` x86_64 с Lua 5.3.4 (gcc/make есть). Положить в
   `client/Assets/Plugins/x86_64/libxlua.so` (+ `.meta`, платформа Linux x86_64, Editor enabled).
   Проверка: `nm -D libxlua.so | grep ' xlua_'` покрывает все EntryPoint из P/Invoke-файла;
   в редакторе `new LuaEnv()` больше не даёт `DllNotFoundException`.
   Решение заказчика: вариант A (нативка + скрытый Lua, как в оригинале) или B (как в 5.0.5 —
   выключить Lua-компонент `IJJIIIII...`, заменить его no-op/ключом константой). По умолчанию
   делать A; B — только с согласия.
2. Включить загрузчик: в `AwakeScene.unity` у MB &33 `m_Enabled: 0` -> `1`. Убедиться, что его
   `Start()` доходит до `LoadLevel("Logo")` (строка ~140) и лог показывает загрузку `Logo`.
3. Ключ сцен 6.1.4:
   - разобрать точную формулу в `JIJIJIJJ...cs` (строки 120–140, 168–179) и потребителя ключа
     в `JIJIIIJJ...cs` (31–50, 120–160, 217–226); в APK размеры: `classes.dex` = 8 908 872,
     `Assembly-CSharp.dll` = 3 322 880;
   - проверить формулу расшифровкой известной строки: ciphertext
     `Tv8YJ78LhME/IIp8IYBW+fpUmb+X++1zoTeExd+UvAni5bGOm1UWAQQ=` (`IJJIJJIJ...cs:352`) должен дать
     осмысленное `android.permission.*` (как в 5.0.5 `SceneKey` = MD5(dexLenStr + dllLenStr + "fuckyouruit")).
     Перебрать варианты конкатенации/соли/порядка, пока тест-строка не расшифруется; ключ 5.0.5
     (`4a75f550...`) для 6.1.4 не использовать;
   - зафиксировать найденный ключ константой и выставить его **до любого `Start()`** (в `Awake()`
     загрузчика/стартового MonoBehaviour или статическом инициализаторе), как 5.0.5: `Utils.test = SceneKey`.
     Проверка: `SceneManager.txt`/имена сцен расшифровываются в читаемые имена, переходы работают.
4. Платформенные заглушки (не ломать Android-ветку, проверять `Application.platform`):
   - `IJJIJJIJ...Awake/Start` (строки ~326/376): запрос разрешений/аккаунта через AndroidJavaClass —
     на не-Android выходить сразу;
   - `IJJIIIIII...` (1391/1651) и `JIIJJJJI...cctor`: `Settings.json`/`getFilesDir`/`OnApplicationPause` —
     в редакторе fallback на `Assets/Resources/others/GameSettings.asset` (проверить, что
     `GameSettings.Keys[0]` читается) и ранний выход из AndroidJNI-веток;
   - античит/тампер-проверки в `JJJIJJIJ...` (`Resources/Others/nValue`, статические int/float/гравитация,
     таймеры 2/5 с) — по образцу 5.0.5 выключить/обойти только в редакторе (флаг + лог),
     не удаляя код; проверить, что в логе нет `TypeInitializationException` и NRE из этих файлов.
5. Проверка запуска на копии (`workmaps-restore`), Play в редакторе (Play mode в batchmode или
   GUI по `DISPLAY=:0` + `XAUTHORITY` из `docs/environment.md`): открыть `Assets/Levels/AwakeScene.unity`,
   Play, ждать 5–10 с. Ожидаемо в логе: `Loaded scene Assets/Levels/Logo.unity`,
   затем `GDPR` -> `Menu`; после принятия/клика перейти в карту (например Hill через
   `Resources/others/SceneManager`); `grep -c`: `DllNotFoundException: xlua`=0,
   `TypeInitializationException`=0, `error CS`=0, NRE из перечисленных Android-скриптов=0.
   Если Lua-вариант A не запускается из-за несовместимости версии — зафиксировать лог и
   переключиться на вариант B только после решения заказчика.
Риск: очень высокий (нативка, античит, скрытый Lua, ключ); откат — `git revert` + отдельная ветка,
боевой `client` не трогать до полного прохождения Play на копии.

### Ф5. Приёмка «как в оригинале» (агент «приёмка», независимый от исполнителей, 3–4 ч)

Собрать доказательства в `docs/acceptance-6.1.4.md` (+ скриншоты/логи в `docs/acceptance/`):
1. Свежий клон состояния ветки `restore/6.1.4` открывается Unity 2021.3.45f2: batch-компиляция
   `error CS = 0`, `Shader error = 0`; ноль заглушек `DummyShaderTextExporter`; `m_Shader: {fileID: 0}`
   среди 174 `.mat` = 0; все GUID материалов/текстур резолвятся.
2. Лайтмапы: `VerifyBoundBatch` — 71 манифест, 3215/3215, `atlasUvBad=0`, `runtimeIndexBad=0`,
   `runtimeOffsetBad=0`; все 71 атлас plain-импорт; скриншоты `Hill`/`Dust` в Scene View против 5.0.5.
3. Лестницы: `Labyrinth` и все сцены с `Ladder` — решётка без тёмного прямоугольника, сравнение
   скриншота с 5.0.5; UI-атласы не плашки.
4. Меню: 3 префаба с материалом; UI Atlas 1024×512; `TimerManager` в `Menu.unity`; sky-камера;
   скриншот меню (логотип/кнопки/текст/фон) рядом с 5.0.5/APK; 0 NRE `TimerManager`.
5. Запуск: `AwakeScene -> Logo -> GDPR -> Menu -> Hill` в Play на копии; лог без `xlua`/AndroidJNI/
   TypeInit/NRE; имена сцен читаемые; скриншоты каждого перехода.
6. Честные ограничения в отчёте: `LightingData.asset` невосстановим; Photon/онлайн, реклама,
   биллинг, Android-разрешения не проверяются в редакторе; пиксельный parity с APK на устройстве
   не заявляется без прогона на телефоне (отдельный шаг, если заказчик даст устройство).
Критерий доказательства — реальные команды + полный вывод/логи + скриншоты, а не «должно работать».

## 5. Как проверять (единый набор команд)

Компиляция/импорт без GUI-редактора — только на копии `workmaps-restore`, не на боевом `client`:
```sh
cd /home/vlal/bs/6.1.4
eval "$(tools/unity_env.sh)"
UNITY=/home/vlal/Unity/Hub/Editor/2021.3.45f2/Editor/Unity
# при необходимости X-дисплей для batch:
XAUTHORITY=$(tr '\0' '\n' < /proc/$(pgrep -f 'Xwayland :0' | head -1)/environ | sed -n 's/^XAUTHORITY=//p')
DISPLAY=:0 XAUTHORITY="$XAUTHORITY" "$UNITY" -batchmode -quit \
  -projectPath /home/vlal/bs/workmaps-restore/client \
  -logFile /home/vlal/bs/workmaps-restore/compile.log
grep -c "error CS" /home/vlal/bs/workmaps-restore/compile.log     # ожидается 0
grep -c "Shader error" /home/vlal/bs/workmaps-restore/compile.log # ожидается 0
```
Шейдеры (офлайн, без Unity):
```sh
cd /home/vlal/bs/6.1.4
python3 tools/compare_shaders.py --gate --inventory tools/shader-extract/inventory.json --client client/Assets
grep -rl DummyShaderTextExporter client/Assets --include='*.shader' | wc -l  # 0
```
Лайтмапы (на копии, `-executeMethod`):
```sh
"$UNITY" -batchmode -quit -projectPath /home/vlal/bs/workmaps-restore/client \
  -executeMethod BlockStrikeLightmapRecovery.ValidateBatch -logFile /home/vlal/bs/workmaps-restore/lm-validate.log
"$UNITY" -batchmode -quit -projectPath /home/vlal/bs/workmaps-restore/client \
  -executeMethod BlockStrikeLightmapRecovery.BindBatch -logFile /home/vlal/bs/workmaps-restore/lm-bind.log
"$UNITY" -batchmode -quit -projectPath /home/vlal/bs/workmaps-restore/client \
  -executeMethod BlockStrikeLightmapRecovery.VerifyBoundBatch -logFile /home/vlal/bs/workmaps-restore/lm-verify.log
grep "\[BS614 Lightmaps\]" /home/vlal/bs/workmaps-restore/lm-*.log
# ожидается found=3215/3215 missing=0 indexBad=0 offsetBad=0; повторный Bind и RevertBatch — без изменений/байт-в-байт
```
Визуал и запуск: на копии открыть сцену и сделать скриншот (в GUI либо editor-скриптом с
`RenderTexture` + `Camera.Render`; сначала проверить `which gnome-screenshot scrot grim import`);
сравнить попиксельно/глазами с эталоном 5.0.5; для Play-проверки — лог с маркерами загрузки сцен
и `grep` по ошибкам из §4/Ф4. Для каждого шага в отчёте — команда и её реальный вывод.

## 6. Порядок и развилки

Порядок:
- Ф0 строго первой.
- Ф1 и Ф2 независимы (Ф1 меняет только `.shader`; Ф2 — сцены/`.meta`/editor-скрипты) — можно
  параллельно на двух копиях, но в `restore/6.1.4` вливать отдельными коммитами.
- Ф3 после Ф1 (для визуала NGUI) и после Ф2 (обе трогают `Menu.unity`/сцены — не параллелить
  правки сцен).
- Ф4 после Ф3 (нужен видимый Menu для проверки цепочки) и Ф2 (карта должна быть освещена);
  отладку xLua/ключей можно начинать параллельно на отдельной ветке, но интеграцию — после Ф3.
- Ф5 после Ф1–Ф4, отдельным агентом.

Развилки (решает заказчик, по умолчанию — первый вариант):
1. xLua: A — собрать `libxlua.so` x86_64 и оставить скрытый Lua-загрузчик (1:1 с оригиналом,
   риск/время выше) или B — как в 5.0.5: убрать Lua-компонент и зашить ключ константой.
2. `UI Atlas`: восстанавливать 1024×512 из APK (если он там есть) или переводить 356 спрайтов на
   существующий 512×512 `UI Atlas.asset` (потребует переписать `mAtlas`/`mSpriteName` у 356 спрайтов).
3. Ключ сцен: если точная формула 6.1.4 не подтвердится тест-строкой — принимать ли константу,
   найденную подбором/известную, или блокировать запуск до отдельного исследования? (константа
   обязана проходить тест расшифровки, иначе сцены не откроются).
4. Ambient: оставить значения сцен `0.61/0.68/0.78` (как в 5.0.5-сценах) или выставить `0.2` из
   декодированного APK; проверять визуально после Ф2, не менять молча.
5. Совместимость Android-билда: правки Ф4 делать под `if (Application.platform == Android)` так,
   чтобы Android-сборка не ломалась, или цель — только редактор?
6. Критерий визуала: достаточно ли скриншотов редактора против 5.0.5/референсов APK или нужна
   пиксельная сверка на реальном устройстве (потребуется телефон/APK-сборка)?
7. Окно для закрытия GUI-инстанса Unity на `/home/vlal/bs/6.1.4/client` (нужно для установки
   Ф2/Ф3/Ф4 в боевой проект; на копии работа идёт без остановки GUI).

## 7. Критерий «готово» на всю задачу

- В `restore/6.1.4` есть коммиты Ф0–Ф5, рабочее дерево чистое (кроме локальных исключений),
  бэкапы/логи/`Library`/`RecoveryBackups` не закоммичены.
- Свежее открытие проекта в Unity 2021.3.45f2: 0 ошибок компиляции, 0 ошибок шейдеров; все 47
  шейдеров настоящие (0 `DummyShaderTextExporter`), ни одного битого `m_Shader`/материала/текстуры.
- `BlockStrikeLightmapRecovery` Verify: 71 манифест, 3215/3215, `missing=0`, `indexBad=0`,
  `offsetBad=0`, `atlasUvBad=0`; импорт 71 атласа plain; свет в сценах как минимум визуально
  совпадает с 5.0.5 на контрольных сценах (Hill, Dust, Labyrinth).
- `Ladder` (все 23 сцены) — решётка без тёмного прямоугольника; UI-атласы/меню отрисованы.
- `Menu.unity`: 3 префаба с материалами, UI Atlas 1024×512, `TimerManager` есть, sky-камера есть,
  0 NRE в консоли, скриншот меню сопоставлен с 5.0.5/APK.
- Play с `AwakeScene` доходит `Logo -> GDPR -> Menu -> карта` без `DllNotFound`/AndroidJNI/
  `TypeInitializationException`/NRE; имена сцен расшифрованы; выбор варианта xLua/ключа
  зафиксирован в `docs/acceptance-6.1.4.md`.
- В `docs/acceptance-6.1.4.md` лежат реальные команды, выводы, скриншоты и честный список
  невосстановимого/непроверенного (LightingData, Phong/онлайн, device pixel parity).

## 8. Открытые вопросы заказчику (коротко)

1. xLua: собираем нативную `libxlua.so` под Linux и оставляем Lua (A) или отключаем Lua-компонент
   и ключ константой как в 5.0.5 (B)?
2. `UI Atlas`: восстанавливать 1024×512 из APK или переводить 356 спрайтов на 512×512 `UI Atlas.asset`?
3. Если формула ключа сцен 6.1.4 не подтвердится расшифровкой известной строки — что делаем:
   продолжаем искать/блокируемся или допускается иная константа/подход?
4. Ambient в сценах: оставить `0.61/0.68/0.78` или ставить `0.2` из APK?
5. Нужно ли сохранять Android-совместимость после платформенных заглушек Ф4?
6. Достаточно ли редакторских скриншотов против 5.0.5/APK или нужна пиксельная сверка на устройстве?
7. Когда можно закрыть GUI-инстанс на `client` для переноса Ф2/Ф3/Ф4 в боевой проект?
