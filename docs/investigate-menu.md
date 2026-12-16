# Разведка: главное меню (проблема №3)

Дата: 2026-12-16. Метод: только чтение (ssh, grep/python, Editor.log работающего GUI).
Ничего не менялось, Unity не трогался.

Проект: `/home/vlal/bs/6.1.4/client` (Unity 2021.3.45f2), эталон:
`/home/vlal/Downloads/BS-decomp-5.0.5-feature-export-5.0.5-latest/client`.

---

## 1. Сцены меню

Из `ProjectSettings/EditorBuildSettings.asset` (порядок):

1. `Assets/Levels/AwakeScene.unity` — 11 KB, 242 строки (пустая, только Main Camera)
2. `Assets/Levels/GDPR.unity` — 42 KB
3. `Assets/Levels/Logo.unity` — 29 KB
4. `Assets/Levels/Menu.unity` — **6 305 167 байт, 210 537 строк** ← главное меню
5. далее карты (`Assets/Levels/Maps/...`)

Других сцен меню нет. `Assets/Scenes` не существует; всё в `Assets/Levels`.

## 2. Что реально в Menu.unity

Файл целый, не обрезан: 8596 объектов YAML.

| Класс | Кол-во |
|---|---|
| GameObject (!u!1) | 2270 |
| Transform (!u!4) | 2270 |
| MonoBehaviour (!u!114) | 2660 |
| MeshFilter + MeshRenderer | 550 + 550 |
| BoxCollider (!u!65) | 264 |
| Camera (!u!20) | 6 |
| Canvas (!u!223) | **0** |
| RectTransform (!u!224) | **0** |
| TMP_* / m_fontAsset | **0** |

Корневые объекты сцены (6): `Scene Cameras`, `AccountManager`, `UI Root`,
`ScriptsObject`, `ScriptsObjectOthers`, `StoreManager`.

Иерархия UI живая. Пример (`UI Root`, активен):

```
UI Root [act=1]
  Camera 2            (Camera, depth 10, layer 21)
    Fade / Elements / Region / IgnoreClick / About / InApp
    PlayerData (Money, Player, XP) / RoundData / PlayerStats
  Background          (Camera, depth -0.2)
    Texture / Sticker / CaseFinish / Weapon x2 / Background
  Camera              (Camera, depth 0)
    CaseFinish / Clan / More / PlayerSkin / OfficialServers / ...
```

Неактивных объектов 392 (свёрнутые подменю — норма).

Ссылок на несуществующие GUID в сцене: **2**, обе — встроенные Unity-ресурсы
(`0000000000000000e000000000000000`, `...f000...`). Битых ссылок на ассеты нет.

**Вывод по п.2:** иерархия меню НЕ потеряна. «Меню не восстановлено» — не про сцену,
а про ассеты, которыми эта сцена рисуется (см. п.5).

## 3. Технология UI: это NGUI, не uGUI и не TMP

Доказательства:
- в скриптах есть `[MenuItem("NGUI/UI/Sprite")]`, `[MenuItem("NGUI/UI/Texture")]`,
  `[MenuItem("NGUI/Atlas3D/MeshAtlas")]`;
- в сцене 2660 MonoBehaviour, все NGUI-виджеты на обычных Transform
  (NGUI не использует Canvas/RectTransform — потому их 0, это не потеря);
- есть `Assets/Scripts/Assembly-CSharp/NGUIFont.cs`, `NGUIAtlas.cs`, `BMFont.cs`;
- шейдеры NGUI лежат в `Assets/Resources/shaders/`.

Состав виджетов в сцене:

| Виджет | Кол-во | Состояние ссылок |
|---|---|---|
| UILabel | 411 | `mFont` = 0 у всех, `mTrueTypeFont` = `Roboto-Medium.ttf` у всех 411 |
| UISprite | 621 | `mAtlas` задан у всех 621 (но см. п.5 — часть атласов без материала) |
| UITexture | 220 | `mMat` = 0 (для UITexture это норма) |

Слои: layer 21 — 1593 объекта (UI), layer 31 — 629 (оружие), layer 0 — 25, 8 — 6, 22 — 17.
`TagManager.asset` слои на месте, индексы не поехали.

## 4. TMP: чёрные квадраты — НЕ от TMP

- `Packages/manifest.json` содержит `com.unity.textmeshpro: 3.0.6`, но
- `ProjectSettings/TMP_Settings.asset` — **нет**,
- TMP Essential Resources (Fonts & Materials) — **нет**,
- в проекте нет ни одного `.asset` с TMP_Script (`TMP_FontAsset`, `TMP_Settings`),
- в Menu.unity нет ни одного TMP-компонента.

То есть TMP в сцене не участвует вообще. Чёрные прямоугольники — это NGUI.

## 5. ГЛАВНАЯ ПОЛОМКА: атласы меню

В сцене спрайты ссылаются на 5 атласов:

| GUID атласа | Файл | Спрайтов в сцене | `material` |
|---|---|---|---|
| `5c48a992...` | `Assets/GameObject/UI Atlas.prefab` | **356** | **{fileID: 0} — ПУСТО** |
| `fbed0f18...` | `Assets/MonoBehaviour/UI Atlas.asset` | 158 | `UI Atlas.mat` (ok) |
| `2350ded8...` | `Assets/MonoBehaviour/WeaponsIconsAtlas.asset` | 104 | ok |
| `ca473f52...` | `Assets/GameObject/StickersAtlas.prefab` | 2 | **{fileID: 0} — ПУСТО** |
| `4327e56b...` | `Assets/MonoBehaviour/Maps.asset` | 1 | ok |

Также без материала: `Assets/GameObject/WeaponsAtlas.prefab`.

Сравнение с эталоном 5.0.5 (все префабы-атласы там с материалом):

```
5.0.5: UI Atlas.prefab        material: {fileID: 2100000, guid: 5f26c5e4...}
       StickersAtlas.prefab   material: {fileID: 2100000, guid: 41606096...}
       WeaponsAtlas.prefab    material: {fileID: 2100000, guid: 903802af...}
6.1.4: те же файлы            material: {fileID: 0}
```

**Плюс несовпадение текстуры атласа:**

| | 5.0.5 | 6.1.4 |
|---|---|---|
| `Assets/Texture2D/UI Atlas.png` | **1024×512** | **512×512** |
| спрайты `UI Atlas.prefab` | до x+w = 970, y+h = 512 | те же до 970 (34 спрайта) |
| спрайты `UI Atlas.asset` | — | до 504 (37 спрайтов) |

То есть в 6.1.4 под именем `UI Atlas` лежат ДВА разных атласа:
- префаб на 1024×512 (как в 5.0.5) — без материала и **без своей текстуры**
  (1024-пиксельного `UI Atlas.png` в проекте нет);
- `.asset` на 512×512 со своим материалом — этой текстуре соответствует.

356 из 621 спрайта меню смотрят в префаб, у которого нет ни материала, ни корректной
текстуры → NGUI не может их нарисовать (материал null) → «в меню ничего нет».
Остальные 158/104 рисуются, но это меньшая часть.

## 6. Шрифты

- `Assets/Font/` — 4 валидных TTF (Roboto-Light/Medium/Regular/Thin, магия `00 01 00 00`).
- UILabel используют динамический TTF (`mTrueTypeFont`, fileID 12800000), не BMFont.
- NGUI-шрифтовых ассетов (UIFont) в проекте **ноль** — ни один `.asset`/`.prefab` не
  использует `NGUIFont.cs` (guid `cb8c3c2d...`). Так же и в 5.0.5 — это норма для этой игры.

Значит текст рисуется Unity-шрифтом; чёрные квадраты — не «нет атласа шрифта», а
следствие обрыва перестройки текста (п.9).

## 7. Шейдеры UI

Все NGUI-шейдеры на месте и с правильными внутренними именами:

```
Assets/Resources/shaders/Unlit - Transparent Colored.shader -> Shader "Unlit/Transparent Colored"
Assets/Resources/shaders/Unlit - Text.shader                -> Shader "Unlit/Text"
Hidden/Unlit/Transparent Colored 1..3, Hidden/Unlit/Text 1..3,
Unlit/Premultiplied Colored, Unlit/Transparent Masked, Unlit/Transparent Packed ...
```

`Assets/Material/UI Atlas.mat`: шейдер `681923ea...` = `Unlit/Transparent Colored` (резолвится),
текстура `9547bf04...` = `Assets/Texture2D/UI Atlas.png` (резолвится, 512×512,
1706 уникальных цветов — текстура живая, не заглушка).

`UI/Default` и `TMP/SDF` в проекте отсутствуют — они и не нужны: uGUI/TMP не используются.
Аудит 180 материалов: битых ссылок на шейдер 1, пустых `_MainTex` — 0.

## 8. Голубой фон: чья это камера

6 камер в Menu.unity, у ВСЕХ `m_ClearFlags: 3`, `RenderSettings.m_SkyboxMaterial: {fileID: 0}`
(скайбокса нет вообще):

| Камера | layer | depth | cullingMask | background |
|---|---|---|---|---|
| Map Camera | 0 | -1 | всё, кроме layer 15 | `#43A9FF` (0.265, 0.665, 1) |
| Player Camera | 0 | -0.15 | всё, кроме 13 | тёмно-синий |
| Weapon Camera | 0 | -0.1 | только 31 | тёмно-синий |
| Background | 21 | -0.2 | только 21 | серый 0.5 |
| Camera | 21 | 0 | только 21 | серый 0.5 |
| Camera 2 | 21 | 10 | только 21 | серый 0.5 |

В эталоне 5.0.5 камер **7**: есть дополнительная `Camera` на layer 15
(`m_ClearFlags: 2`, cullingMask = 32768, только слой «Skybox»,
background `0.671, 0.851, 0.890`). Это камера неба/фона меню. **В 6.1.4 её нет.**

Плюс `RenderSettings` в 6.1.4 урезан: нет `m_AmbientMode`, `m_AmbientSkyColor`,
`m_AmbientEquatorColor`, `m_AmbientGroundColor`, `m_AmbientIntensity`,
`m_SubtractiveShadowColor`, `m_DefaultReflectionMode` (в 5.0.5 всё это есть).

Итог по п.8: голубой — это `BackgroundColor` камеры `Map Camera` (`#43A9FF`), единственный
цвет, который вообще остаётся на экране, т.к. ни одна камера не чистит цвет, а камера неба
потеряна. Это НЕ UI-панель и НЕ скайбокс.

## 9. Что говорит живой Editor.log (редактор открыт на этом проекте)

`~/.config/unity3d/Editor.log`, mtime 16.12 15:56.

Сразу после `Loaded scene Assets/Levels/Menu.unity` (строка 1147) и на перестройке
текстуры шрифта — 11 одинаковых падений:

```
NullReferenceException
  at TimerManager.In (...) [0x0002b] in .../TimerManager.cs:186
  at UILabel.OnFontTextureRebuilt (Font) [0x0010c] in .../JJJJIJJIIJJJJJJJIJJIIIIIIIIIJIIIIJJJJJIIIIJJJII.cs:1512
  at UnityEngine.Font.InvokeTextureRebuilt_Internal (Font)
```

Строка 186 `TimerManager.cs` = `if (instance.pool.<Count> > 0)` → `instance` либо
`instance.pool` равно null. При этом `Init()` (строка 96-103) должен создавать
`GameObject("TimerManager")` + `AddComponent<TimerManager>()`.

Важно: компонента `TimerManager` (guid `b04f9ae9...`) в Menu.unity **ноль** — при том что
он есть во всех картах (`Assets/Levels/Maps/...`). Т.е. в меню он появляется только через
`Init()`, и этот `Init()` в редакторе не срабатывает (падение идёт из него же по стеку).

Последствие: именно в конце `OnFontTextureRebuilt` NGUI планирует через `TimerManager.In`
дожатие текста (трюк `"1#2"`, строки 1505-1520 UILabel). Падает → текст не перестраивается
и остаётся пустым/квадратным. Это и есть «чёрные квадраты вместо текста».

Прочие ошибки в том же логе:
- `TypeInitializationException` для `JIIJJJJIJJJJJIIJIJJIJIIIIJJJJJJJJIJJIIIIIJJIIII`
  (статический конструктор, строка 11) из-за NRE в
  `IJJIIIIIIJIIIIJIJIJJIJJJJJJIIJIIIIJIJJIJIJJIIIJ.cs:1391` — это загрузчик
  `Settings.json` через `AndroidJavaClass`; в редакторе AndroidJNI недоступен →
  настройки/профиль не читаются;
- `Exception: Field currentActivity or type signature not found` (AndroidJNI);
- `DllNotFoundException: xlua` — нативная библиотека `libxlua` отсутствует, Lua-часть
  (`Assets/Resources/xlua`) не работает;
- `Component GUI Layer in Main Camera ... is no longer available` (AwakeScene).

## 10. Вердикт

Почему всё голубое и пустое — по пунктам:

1. **Меню рисуется NGUI-спрайтами, и 356 из 621 спрайта ссылаются на
   `Assets/GameObject/UI Atlas.prefab` с `material: {fileID: 0}`** (в 5.0.5 материал был).
   Без материала NGUI виджет не рисует. То же у `StickersAtlas.prefab` и `WeaponsAtlas.prefab`.
2. **Текстура этого атласа неверная/отсутствует**: префаб рассчитан на 1024×512
   (координаты спрайтов до 970), а `Assets/Texture2D/UI Atlas.png` в 6.1.4 — 512×512
   (в 5.0.5 было 1024×512). 1024-пиксельной текстуры в проекте нет вообще.
   Второй атлас с тем же именем (`Assets/MonoBehaviour/UI Atlas.asset`, 512×512) —
   другой набор спрайтов; сцена мешает два разных атласа.
3. **Текст не перестраивается**: `UILabel.OnFontTextureRebuilt` → `TimerManager.In` →
   NRE (TimerManager.cs:186), 11 раз в логе. Отсюда пустые/чёрные плашки вместо надписей.
4. **Фон голубой, потому что**: ни одна из 6 камер не чистит цвет (у всех
   `m_ClearFlags: 3`), скайбокса нет (`m_SkyboxMaterial: 0`), а камера неба,
   которая в 5.0.5 закрывала фон (layer 15, SolidColor), в 6.1.4 потеряна. На экране
   остаётся `BackgroundColor` камеры `Map Camera` = `#43A9FF`.
5. **TMP тут не при чём**: TMP-ресурсов в проекте нет и в сцене нет ни одного TMP-компонента.
6. Сцена и иерархия меню при этом целы: 2270 объектов, UI Root, 42 панели, 411 UILabel,
   621 UISprite, 220 UITexture, все GUID резолвятся.

## 11. Что делать, чтобы стало как в оригинале

По порядку, каждый шаг проверяем в редакторе:

1. **Материалы атласов.** Проставить `material` у `Assets/GameObject/UI Atlas.prefab`,
   `WeaponsAtlas.prefab`, `StickersAtlas.prefab` на соответствующие `.mat`
   (`Assets/Material/UI Atlas.mat` и т.д.). Проверка: в инспекторе атласа Material != None,
   спрайты в меню появляются.
2. **Текстура UI Atlas 1024×512.** Достать из оригинального бандла (в проекте её нет).
   Пока её нет — либо перегенерировать атлас из спрайтов, либо перевести спрайты меню
   на существующий 512×512 атлас (`UI Atlas.asset`), но тогда нужно переписать
   `mAtlas`/`mSpriteName` у 356 спрайтов и сверить имена.
   Проверка: спрайт `Panel 5` в превью атласа выглядит как панель, а не как мусор.
3. **TimerManager.** Разобраться, почему `Init()` не поднимает instance в меню
   (в картах компонент есть в сцене, в Menu — нет). Минимум — добавить объект
   `TimerManager` в Menu.unity, как это сделано в картах. Проверка: в консоли пропадает
   NRE из `UILabel.OnFontTextureRebuilt`, надписи появляются.
4. **Камера неба.** Вернуть 7-ю камеру из 5.0.5 (layer 15, cullingMask 32768,
   ClearFlags = SolidColor, bg `0.671, 0.851, 0.890`) и/или объект неба на layer 15.
   Проверка: фон меню перестаёт быть плоским `#43A9FF`.
5. **RenderSettings.** Дописать недостающие поля ambient (`m_AmbientMode: 3`,
   `m_AmbientSkyColor/Equator/Ground`, `m_AmbientIntensity: 1`) как в 5.0.5 —
   иначе 3D-часть меню освещена неправильно.
6. **Побочное (не про меню, но валит старт):** `xlua` (нет `libxlua`), AndroidJNI-загрузчик
   настроек, `GUI Layer` в AwakeScene. Это отдельные задачи, но без них меню всё равно
   не оживёт полностью.

## 12. Что добрать из оригинальных бандлов

- текстура `UI Atlas` 1024×512 (в проекте отсутствует);
- материал(ы), на которые ссылались префабы-атласы в 5.0.5;
- камера неба / объект неба (layer 15) для Menu.unity;
- полный блок RenderSettings для Menu.unity.

Исходники для сверки: `/home/vlal/bs/6.1.4/original/apk`,
`/home/vlal/bs/6.1.4/exports` (ripper.json), `/home/vlal/bs/6.1.4/recovered`.
