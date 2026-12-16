# Ф3. Главное меню NGUI — отчёт (Block Strike 6.1.4 → Unity 2021.3.45f2)

Дата: 2026-12-16. Ветка `restore/6.1.4`, база `6b19b9d004e061cac8013e2193b194d46d6e189b` (Ф1).
Правки только в своих путях: `client/Assets/GameObject/{UI Atlas,StickersAtlas,WeaponsAtlas}.prefab`,
`client/Assets/Levels/Menu.unity`, `tools/check_menu_restore.py`, `docs/report-menu.md`.
Прод `client/` в Unity не открывался; Play/рендер — на копии `~/bs/workmaps-menu/client`.

## Итог

- Трём NGUI-префабам проставлен `material` (вместо `{fileID: 0}`):
  `UI Atlas.prefab` → `ffb67ee5d7698dd43ab6f597ce9c7319`,
  `StickersAtlas.prefab` → `034a5213a54c4dc4f87cf1c0a26185a0`,
  `WeaponsAtlas.prefab` → `5d753147a08c56f4287b426fc33b893d`. Все `_MainTex` и шейдеры резолвятся.
- `UI Atlas.png` **не менялся**: 512×512, md5 `d1a72f979672759e9f7a44b47ef07f7a`.
  Это ключевая поправка к плану/`investigate-menu.md`: в APK 6.1.4 текстура `UI Atlas` тоже 512×512
  (декодирована из `sharedassets3.assets.split0..28`, совпадает с проектной). Спрайты 5.0.5 1024×512
  сюда не подходят. 34 «старых» спрайта в `UI Atlas.prefab` (до x=970) перекрываются в рантайме
  через `mReplacement` → `Assets/MonoBehaviour/UI Atlas.asset` (37 спрайтов, все в 512×512, тот же
  материал). У `StickersAtlas.prefab` также `mReplacement` → `StickersAtlas.asset` (75 спрайтов в 512×256).
- `Menu.unity`:
  - `RenderSettings` приведён к `serializedVersion: 9` с полями как в 5.0.5: `m_AmbientMode: 3`,
    `m_AmbientSkyColor/EquatorColor/GroundColor = (0.6117647, 0.68235296, 0.78431374, 1)`,
    `m_AmbientIntensity: 1`, `m_SubtractiveShadowColor: (0.42, 0.478, 0.627, 1)`,
    `m_DefaultReflectionMode: 0`, встроенный `m_SpotCookie`.
  - Добавлен корневой GameObject `TimerManager` с компонентом `TimerManager`
    (script guid `b04f9ae90ba0d7a75435780b4558c0c6`, `eventCount: 0`), layer 0, active 1.
  - Добавлена корневая камера неба `Camera`: layer 15, `m_ClearFlags: 2` (SolidColor), `m_Depth: -2`,
    `m_CullingMask: 32768`, фон `(0.67058825, 0.8509804, 0.8901961, 0.019607844)`, near 0.3, far 350.
  - Порядок камер сохранён: sky -2, Map -1, Background -0.2, Player -0.15, Weapon -0.1, Camera 0,
    Camera 2 10. `Map Camera` (clearFlags=3 Depth) больше не заливает кадр плоским `#43A9FF`.
- Добавлен офлайн-валидатор `tools/check_menu_restore.py` (Python 3, только stdlib).

## Проверки (реальные команды и вывод)

### 1. Офлайн-валидатор

```sh
cd /home/vlal/bs/6.1.4 && python3 tools/check_menu_restore.py
```

Ключевые строки вывода:

```
ok   Assets/GameObject/UI Atlas.prefab material=ffb67ee5d7698dd43ab6f597ce9c7319 ...
ok   Assets/Texture2D/UI Atlas.png размер (512, 512) ...
ok   Assets/Texture2D/UI Atlas.png md5=d1a72f979672759e9f7a44b47ef07f7a ...
ok   Assets/GameObject/UI Atlas.prefab mReplacement=fbed0f18eca6aa748b4ed182bbfd7e8d -> Assets/MonoBehaviour/UI Atlas.asset
ok   Assets/MonoBehaviour/UI Atlas.asset спрайтов=37 вне 512x512=0
ok   Assets/GameObject/StickersAtlas.prefab mReplacement=737452bf3a3ea934f8dd6e618a03e646 -> Assets/MonoBehaviour/StickersAtlas.asset
ok   Assets/MonoBehaviour/StickersAtlas.asset спрайтов=75 вне 512x256=0
ok   Assets/GameObject/WeaponsAtlas.prefab material=5d753147a08c56f4287b426fc33b893d ...
ok   Assets/MonoBehaviour/WeaponsAtlas.asset material=5d753147a08c56f4287b426fc33b893d ...
ok   RenderSettings AmbientMode 3 ... AmbientSkyColor/EquatorColor/GroundColor ... SubtractiveShadowColor ...
ok   корневых GameObject=8 (ожидалось 8)
ok   корневой TimerManager=1 ... Script guid=b04f9ae90ba0d7a75435780b4558c0c6 ... eventCount=0
ok   sky Camera layer=15 ... clearFlags=2 (SolidColor) ... depth=-2 ... cullingMask=32768 ...
ok   порядок камер depths=[-2.0, -1.0, -0.2, -0.15, -0.1, 0.0, 10.0]
ok   mAtlas ссылок=621 (ожидалось 621); неразрешённых mAtlas=0
  mAtlas -> UI Atlas.prefab: 356, UI Atlas.asset: 158, StickersAtlas.prefab: 2,
           WeaponsIconsAtlas.asset: 104, Maps.asset: 1
RESULT: PASS (0 failures)
```

Предупреждение (вне меню, не блокирует Ф3): в `Assets/MonoBehaviour/WeaponsAtlas.asset`
(769 спрайтов) 62 спрайта выходят за 2048×1024, в префабе — 29 из 715. Это исходные данные
экспорта, не правились; `Menu.unity` ссылается на `WeaponsIconsAtlas.asset`, а не на `WeaponsAtlas`.

### 2. Unity 2021.3.45f2 на копии `~/bs/workmaps-menu/client`

Временный editor-скрипт `Assets/Editor/BS614Menu/MenuCheck.cs` (лежит только в копии, в репозиторий
не коммитится): открывает `Menu.unity`, снимает статическое состояние, входит в Play, проверяет
рантайм и рендерит активные камеры в RenderTexture 1024×768. Лог: `~/bs/workmaps-menu/menu-check.log`.

```sh
grep -c "error CS" menu-check.log                        # 0
grep -c "Shader error" menu-check.log                    # 0
grep -c "TimerManager.In\|OnFontTextureRebuilt" menu-check.log  # 0
grep -c "NullReferenceException" menu-check.log          # 2
```

Оставшиеся 2 NRE — не NGUI/`TimerManager`: это существующий загрузчик настроек из Ф4/AndroidJNI
(`IJJIIIIIIJ...cs:1391` → `TypeInitializationException` в `JIIJJJJ...cs:11`), к меню не относится
(`TimerManager` в логе инициализируется без ошибок).

Статическое состояние (`check/static-result.txt`):

```
scene=Assets/Levels/Menu.unity roots=8 rootCount=Scene Cameras,AccountManager,UI Root,ScriptsObject,ScriptsObjectOthers,StoreManager,TimerManager,Camera
TimerManager components in scene=1 active=1
cameras static=7
 cam name=Camera goLayer=15 depth=-2 clear=SolidColor bg=RGBA(0.6706, 0.8510, 0.8902, 0.0196) cull=32768 enabled=True active=True
 ... Map Camera (-1, Depth), Background (-0.2), Player Camera (-0.15, enabled=False),
     Weapon Camera (-0.1, enabled=False), Camera (0), Camera 2 (10)
RenderSettings ambientMode=Flat sky=RGBA(0.612, 0.682, 0.784, 1.000) ... intensity=1
  subtractive=RGBA(0.420, 0.478, 0.627, 1.000) defaultReflectionMode=Skybox skybox=null
```

Рантайм Play (`check/result.txt`):

```
entered play mode Screen=640x480 frame=2
runtime frame=151 time=2.56
  mat [NGUI] UI Atlas|UI Atlas 512x512 renderers=3
  mat [NGUI] Unlit/Transparent Colored|null renderers=16
  mat PlayerAtlasBlue|PlayerAtlasBlue 512x512 renderers=15
  ...
Atlas-material MeshRenderers active=18 total MeshRenderers=52
runtime active cameras=5
 rcam Camera depth=-2 clear=SolidColor bg=RGBA(0.6706, 0.8510, 0.8902, 0.0196) cull=32768 pixelRect=640x480
 rcam Map Camera depth=-1 clear=Depth ... (перекрыт sky-камерой)
TimerManager.instance=set
TimerManager eventCount=2
saved /home/vlal/bs/workmaps-menu/check/menu-play.png 1024x768 bytes=357922
center=#332C23
sha256=6bcd1dff89d04ff09ced25bf43d86cc35a14cf5d550fb4db8c5a208ef86a3e02
```

Скриншот: `~/bs/workmaps-menu/check/menu-play.png` (копия на телефоне:
`Download/menu_check/menu-play-1024x768.png`), sha256 совпадает с `result.txt`.
Визуально: полноценное меню — размытый 3D-фон, три карточки (OFFICIAL SERVERS / COMMUNITY SERVERS /
SHOP) с иконками, читаемый текст, верхняя панель валюты/заголовка, нижняя навигация; чёрных
квадратов и плоской заливки `#43A9FF` нет. Доля уникальных RGB — 18 645 цветов на 786 432 пикселя.

## Ограничения и честные замечания

- В `Menu.unity` 6.1.4 нет sky-объектов на layer 15 (в 5.0.5 их 11: SkyDome, Stars, Moon, Sun,
  Clouds и т.д.). Восстановлены только камера неба с SolidColor и RenderSettings; анимированное небо
  и звёзды из 5.0.5 не переносились — это отдельная задача, если понадобится 1:1 с 5.0.5.
- `UI Atlas.asset` имеет 37 спрайтов и перекрывает старые 34 спрайта префаба; для 5.0.5-макета
  с 1024×512 это не проверялось, т.к. 6.1.4 использует 512×512.
- 16 MeshRenderer’ов рисуются материалом `[NGUI] Unlit/Transparent Colored` с `mainTexture == null`
  в момент замера `sharedMaterial` (рантайм-материалы NGUI draw call’ов); на скриншоте это не
  проявляется как пропущенные элементы, но отдельно не исследовалось.
- `WeaponsAtlas.asset` (вне меню) имеет 62 спрайта вне текстуры 2048×1024 — исходная проблема
  экспорта, не правилась в рамках Ф3.
- Проверка выполнена в batchmode на копии в RenderTexture 1024×768 (4:3 как у batchmode Screen
  640×480); на реальном Android-устройстве и на APK паритет не проверялся.
- 2 NRE загрузчика настроек (Ф4/AndroidJNI) остаются в логе и не относятся к Ф3.
