# Разведка: Lua, xLua и запуск из AwakeScene (Block Strike 6.1.4)

Дата: 16.12.2026. Только чтение, ничего не менялось, Unity не запускался.
Все пути абсолютные, все числа сняты с этой машины.

## 0. Итог в трёх строках

1. Рантайм — **xLua** (Lua 5.3.4, LibVersion 103) с нативной библиотекой
   `DllImport("xlua")`. В APK есть только **ARM-сборка** `libxlua.so`, поэтому в редакторе
   Unity любой Lua падает с `DllNotFoundException: xlua` — это главная, но не единственная
   причина неработающего AwakeScene.
2. Реального геймплея на Lua нет: 11 `TextAsset`-ов в `Resources` — это учебные файлы
   самого xLua (util, profiler, signatured1..3, coroutine-тесты). Единственный
   «настоящий» Lua-скрипт 6.1.4 лежит **зашифрованным в самой сцене** AwakeScene
   (`CryptoString hiddenValue`) и запускается из `Start()` на Main Camera.
3. Переход AwakeScene → Logo в 6.1.4 делает компонент с `m_Enabled: 0` (выключен), и он же
   перед переходом вычисляет **RC4-ключ из размеров `classes.dex` и
   `Assembly-CSharp.dll`** — в редакторе этих файлов нет, ключ не выставляется, все
   расшифровываемые строки (включая имена сцен в других местах) остаются мусором.
   В эталоне 5.0.5 эта же проблема решена жёстко зашитым ключом (см. §6).

## 1. Какой Lua-рантайм

**xLua (Tencent), Lua 5.3.4.** Доказательства:

| Факт | Где |
| --- | --- |
| `libxlua.so`, 545 440 байт, ELF 32-bit ARM `armeabi-v7a`, `with debug_info, not stripped` | `/home/vlal/bs/6.1.4/recovered/6.1.4/apk/lib/armeabi-v7a/libxlua.so` (в APK: `lib/armeabi-v7a/libxlua.so`) |
| Строка версии внутри .so | `strings ... \| grep Lua` → `$LuaVersion: Lua 5.3.4  Copyright (C) 1994-2017 Lua.org, PUC-Rio $`, пути `/data/johnche/build/lua-5.3.4/src/lapi.c` и т.д. |
| 112 P/Invoke на `xlua`, 21 на `zipw` | файл `/home/vlal/bs/6.1.4/client/Assets/Scripts/Assembly-CSharp/JJJJJJJJIIIJIJIJJIJIIIIJJIIJJJIJIIIJJIJJIIIIJII.cs`, строки 9+ (`[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pgettable_bypath")]` и далее) |
| Проверка версии библиотеки: `expect: 103 but got:` | `.../JJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ.cs:97-99` (это класс `LuaEnv`, 458 строк; поле-константа `= 103`, допустимо также 102) |
| Полный C#-порт xLua (LuaEnv, LuaTable, LuaBase, LuaDLL, ObjectTranslator, xlua.gen) | те же обфусцированные файлы, `using XLua;` в `IJJIIIIJJIJIIIIIJIIJJJJJJJIIIJJJJJJJJIJJJIJIJJJ.cs` (1238 строк), `JJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ.cs`, `JJJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.cs` |
| От xLua остался только `XLua/LuaException.cs` с читаемым именем | `/home/vlal/bs/6.1.4/client/Assets/Scripts/Assembly-CSharp/XLua/LuaException.cs` (240 байт) |

Версии MoonSharp / tolua в проекте нет вообще — поиск по `MoonSharp|tolua|LuaDLL` даёт только
файлы xLua. Своей обёртки тоже нет: вызовы идут либо в `xlua_*` через P/Invoke, либо в
`LuaEnv`/`LuaTable`.

Для сравнения, в 5.0.5 структура та же и читаемая:
`/home/vlal/Downloads/BS-decomp-5.0.5-feature-export-5.0.5-latest/client/Assets/Scripts/Assembly-CSharp/XLua/`
(`LuaDLL/Lua.cs`, `CSObjectWrap/*.cs` — там же видно, что это xLua с генератором обёрток).

## 2. Сцена AwakeScene: что в ней и что происходит

Файл: `/home/vlal/bs/6.1.4/client/Assets/Levels/AwakeScene.unity` (11 334 байта).
Сцена крошечная: **2 GameObject-а и 4 MonoBehaviour**.

| GameObject | Компонент (fileID) | guid | Скрипт |
| --- | --- | --- | --- |
| Managers | MB &31 | `86a36096ba2ca1af68a9dd6e30acebc6` | `JJJIJJIJJJJJIIJIJIIJIIIJJIJIIIJIIIJJIJIIJIJIJJJ.cs` (356 строк) — читает `Resources/Others/nValue`, сверяет статические int/float и гравитацию, ловит подмену значений, `DontDestroyOnLoad` |
| Managers | MB &32 | `9c3f654bbc5937a2ac054736f7b786bf` | `IJJIJJIJIIJIIIIIJIJJJJJIJJIJJJIIIIJJIJIIIJJJIIJ.cs` (430 строк) — `Awake()` → запрос Android-разрешений (AndroidJavaClass), `Start()` → `OnApplicationPause(false)`, таймеры 2 с и 5 с (проверка разрешений/аккаунта) |
| Main Camera | MB &33, **`m_Enabled: 0`** | `f29661307596402bddf130df4b4a1acf` | `JIJIJIJJIJIJJIJJIIIIJIIIJJIJJIIJJIJIIJJJIJJJIIJ.cs` (229 строк) — **загрузчик сцены Logo** |
| Main Camera | MB &34, `m_Enabled: 1` | `bf4b78909d8d7d3f1e17f35d9d8f4f84` | `IJJIIIIIJJIIJJJIJIJIJJIIJJJIJJIJJIJJIIJIJJIIJJJ.cs` (68 строк) — **создаёт `LuaEnv` в `Start()` и исполняет скрытый Lua** |

### 2.1 Lua-компонент (MB &34)

`/home/vlal/bs/6.1.4/client/Assets/Scripts/Assembly-CSharp/IJJIIIIIJJIIJJJIJIJIJJIIJJJIJJIJJIJJIIJIJJIIJJJ.cs`:

```
14  private void Start()
15  {
16      IIJJIIJJIIJIIJIJIIIIIJJIJIJJJJIJJJIIIIIJJIIIIII = new JJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ();   // new LuaEnv()
17      ...DoString(CryptoString.<op_Implicit>(JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII));                    // скрытый скрипт из сцены
18      ...DoString(env.Global.Get<string>("a"));                                                                     // вторая ступень, уже из C#
19  }
26  private void Update() { ... env.Tick(); }
```

Поле `JJIJIJIJJIJJIIJJJJ...` — это `CryptoString` прямо в YAML сцены (см. §3.2).

### 2.2 Загрузчик Logo (MB &33, выключен)

`/home/vlal/bs/6.1.4/client/Assets/Scripts/Assembly-CSharp/JIJIJIJJIJIJJIJJIIIIJIIIJJIJJIIJJIJIIJJJIJJJIIJ.cs`:

```
225  private void Start()
227      StartCoroutine(JJIIIJJIJJIJJJJIJIJJJIJIIIJJIIJJIJJIJJIJIIIIJJI());
...
120    JIJJIIJJ.. = <RC4-строка> + Application.dataPath + <RC4-строка>;   // первый файл
121    IIJIJJJII... = new WWW(JIJJIIJJ..);                                // читает байты
126    JJJJIJJJIIIJJIJJJIIIJIJJJJJJIIJJIIIJJJJJJJIIJJI = WWW.bytes;
127    IIJIJJJII... = new WWW(<RC4-строка> + Application.dataPath + <RC4-строка>);  // второй файл
134    JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJIIIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIIJ =
           JIJIIIJJ...JJJJIIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIIJ(<len1>.Length + <len2>.ToString().Remove(...));
140    JIJJJIIJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIJII.JIJJJIIJJIIJIIIJIJIIIJIJIIJIIIJJJJIIIJIJIJIIJII("Logo");
```

Строка 80/140 — по смыслу: прочитать два файла рядом с `Application.dataPath`, склеить их
**размеры в строку**, взять от неё MD5 (`JJJJIIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIIJ` →
`MD5CryptoServiceProvider`, строки 168-179 того же файла) и положить в статическое поле
`JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJIIIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIIJ`
(строки 80/84/134/138/170/174). Это и есть **ключ RC4**, которым расшифровываются все
шифрованные строки игры (использование — `JIJJJIIJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIJII.cs:37`,
режим `true` = encrypt).

`LoadLevel("Logo")` идёт через
`JIJJJIIJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIJII.cs:81-84`:

```
81  public static void JIJJJIIJJIIJIIIJIJIIIJIJIIJIIIJJJJIIIJIJIJIIJII(string name)
83      Application.LoadLevel(name);
```

`Application.LoadLevel` в Unity 2021.3.45f2 ещё существует
(`strings .../UnityEngine.CoreModule.dll | grep -x LoadLevel` → есть), поэтому 14 вызовов
компилируются без ошибок (в логе `grep -c "error CS"` = 0,
`Library/ScriptAssemblies/Assembly-CSharp.dll` = 3 345 920 байт).

### 2.3 Цепочка «как в оригинале»

По `ProjectSettings/EditorBuildSettings.asset` порядок сцен:
`0 Assets/Levels/AwakeScene.unity`, `1 Assets/Levels/GDPR.unity`, `2 Assets/Levels/Logo.unity`,
`3 Assets/Levels/Menu.unity`, далее карты.

Внутри игры: AwakeScene → **Logo** (MB &33), в Logo стоит скрипт
`JIJJIIJJJIJJIJJIJIIIIJJIJIIJIJIIIIJJIIIIIJIJIIJ.cs` (guid `73dc0d51495c7cddbb6e4fd3217777c7`,
строка 173) → грузит **GDPR**, а после принятия — **Menu**
(`JIJJJIIIJJJJJIIJIIJIJJJJIIIJIJJJIJJJJJIIIIIIJIJ.cs:145/171/183/215/239`),
дальше карты по режимам через `Resources/Others/SceneManager` (список сцен, XOR/RC4 +
`GameSettings.Keys[0]`, `JIJJJIIJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIJII.cs:108-131`).

## 3. Где лежат Lua-скрипты и в каком они виде

### 3.1 В `Resources` — 11 файлов, 19 904 байта (это учебные примеры xLua)

`find /home/vlal/bs/6.1.4/client/Assets/Resources -name "*.lua"`:

| Файл | Байт | Вид |
| --- | --- | --- |
| `xlua/util.lua.lua` | 5 123 | открытый UTF-8 текст (шапка Tencent, CRLF) |
| `perf/profiler.lua.lua` | 4 487 | открытый текст |
| `tdr/tdr.lua.lua` | 3 280 | открытый текст |
| `perf/memory.lua.lua` | 1 595 | открытый текст |
| `async_test.lua.lua` | 1 606 | открытый текст |
| `message_box.lua.lua` | 1 177 | открытый текст |
| `cs_coroutine.lua.lua` | 1 097 | открытый текст |
| `coruntine_test.lua.lua` | 985 | открытый текст |
| `signatured1.lua.lua` | 200 | **зашифрован подписью xLua** (`file` → `data`) |
| `signatured2.lua.lua` | 177 | то же |
| `signatured3.lua.lua` | 177 | то же |

`file client/Assets/Resources/signatured1.lua.lua` → `data`; `head -c 300` показывает мусор и
хвост открытым текстом `require signatured3 ... print(signatured1: this source was signatured!)` —
это штатный пример xLua «код с подписью»: чанк зашифрован, RSA-подпись проверяется загрузчиком,
публичный ключ лежит в коде —
`JJJIJIIJIIJJIJIIJIJJJIIJJIIJIJIJJJIIIJIJJIJJJIJ.cs:6`,
`"BgIAAACkAABSU0ExAAQAAAEAAQBVDDC5QJ+0..."` (CAPI `PUBLICKEYBLOB`), и там же загрузчик
`TextAsset`-ов из `Resources` (`...Replace(., /) + ".lua"`, строки 18-25, 74-77), плюс
`Start()` делает `require signatured1` и `require signatured2` (строка 78).
Ни один GameObject/префаб на этот скрипт не ссылается (`grep -rl 190b48a05aad8d44c40c34b203fad044`
по `*.prefab/*.unity/*.asset` — пусто), т.е. в 6.1.4 демо-подпись просто лежит мёртвым грузом.

`Game logic itself is C#` — это же зафиксировано в `exports/ripper.json`
(`reason: xLua utility scripts (xlua/util.lua, perf/profiler.lua, perf/memory.lua, message_box.lua,
coroutine tests, signatured1..3.lua). Game logic itself is C#.`).

### 3.2 Единственный «настоящий» Lua 6.1.4 — зашифрован в сцене

В `AwakeScene.unity`, компонент Main Camera (`m_Script` guid `bf4b7890...`), сериализован
`CryptoString`:

```
cryptoKey:  85fba0ef43b68ac6b3110e8502          (13 байт)
hiddenValue: e4fb80ef7eb6aac6...adc69a11        (2740 байт)
inited: 1
```

Алгоритм (`/home/vlal/bs/6.1.4/client/Assets/Scripts/Assembly-CSharp/CryptoString.cs:31-50,120-160`):
`byte[i] = hiddenValue[i] XOR cryptoKey[i % len]`, затем `Buffer.BlockCopy` в `char[]` (UTF-16LE),
затем `fakeValue`-проверка на подмену. Я расшифровал оффлайн (только чтение, без записи файлов) —
получилось **1370 символов Lua**:

```lua
a = CS.JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("<base64, ~2.4 КБ>")
```

То есть Lua вызывает C#-расшифровщик строк
(`JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.cs:217-226`, RC4 + ключ
`GameSettings.instance.Keys[0]` из `Resources/Others/GameSettings.asset`), получает **вторую
ступень кода** и тут же её исполняет (`DoString(env.Global.Get<string>("a"))`). Это классическая
анти-тампер обвязка: в открытом виде в проекте Lua-логики нет вообще, она собирается в рантайме.
`Update()` каждый кадр дергает `LuaEnv.Tick()`.

### 3.3 В APK

Отдельных `.lua`/`.luac`/`data.unity3d` нет: `unzip -l` по APK даёт 822 записи, Lua живёт
только как `TextAsset` внутри `assets/bin/Data/*` (708 файлов с хеш-именами) и как блоб в сцене.
`assets/bin/Data/Managed/Assembly-CSharp.dll` = 3 322 880 байт, `classes.dex` = 8 908 872 байт
(эти два размера — вход для ключа, §2.2).

## 4. Какие ошибки сейчас при запуске

### 4.1 `~/.config/unity3d/Editor.log` (2368 строк, GUI-сессия на этом проекте)

`grep -c`: `NullReferenceException` = 16, `DllNotFoundException: xlua` = 1,
`Fallback handler could not load library ... xlua` = 16, `InvalidProgramException` = 0,
`LuaException` = 0, `error CS` = 0, `LoadLevel` = 0.

Ключевая цитата (строки ~1514-1541):

```
Fallback handler could not load library /home/vlal/Unity/Hub/Editor/2021.3.45f2/Editor/Data/MonoBleedingEdge/lib/xlua
Fallback handler could not load library /home/vlal/Unity/Hub/Editor/2021.3.45f2/Editor/Data/MonoBleedingEdge/lib/libxlua.so
... (16 строк)
DllNotFoundException: xlua assembly:<unknown assembly> type:<unknown type> member:(null)
  at (wrapper managed-to-native) JJJJJJJJIIIJIJIJJIJIIIIJJIIJJJIJIIIJJIJJIIIIJII.JJJJIJJIIIJJIJIJJJJJJJJIIIIIIIIIJIJJIJJJJJJJIJJ()
  at JJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ..ctor () [0x00053] .../JJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ.cs:97
  at IJJIIIIIJJIIJJJIJIJIJJIIJJJIJJIJJIJJIIJIJJIIJJJ.Start () .../IJJIIIIIJJIIJJJIJIJIJJIIJJJIJJIJJIJJIIJIJJIIJJJ.cs:16
```

Это ровно компонент Main Camera из AwakeScene: `Start()` → `new LuaEnv()` → первый P/Invoke →
`DllNotFoundException`. Дальше `Update()` и `OnDestroy()` этого компонента дают
`NullReferenceException` (`...IJJIIIII...cs:53`).

Android-пути в редакторе (AwakeScene, Managers):

```
Exception: Field currentActivity or type signature  not found
  at UnityEngine._AndroidJNIHelper.GetFieldID ...
  at IIIIJIIIIIIIIJJIIIIJJJIJJJIJJIIJJIIIIIIJIJJJIJJ.IJIJJJIIJJJJJJJJIJJJJJIIIJJIJIIIIIJIJJIIIJIJJII () .../IIIIJIIIIIIIIJJIIIIJJJIJJJIJJIIJJIIIIIIJIJJJIJJ.cs:107
  at IJJIJJIJIIJIIIIIJIJJJJJIJJIJJJIIIIJJIJIIIJJJIIJ.Awake () .../IJJIJJIJIIJIIIIIJIJJJJJIJJIJJJIIIIJJIJIIIJJJIIJ.cs:376
```

И статический конструктор «настроек» (`JIIJJJJIJJJJJIIJIJJIJIIIIJJJJJJJJIJJIIIIIJJIIII`,
путь к `.../Block Strike/Settings.json` через AndroidJNI):

```
NullReferenceException: Object reference not set to an instance of an object
  at IJJIIIIIIJIIIIJIJIJJIJJJJJJIIJIIIIJIJJIJIJJIIIJ.IJIIIJJJIIJJIJJIJJJJJJIJIJJJJIIJIIJIIIJJIIJJIII () .../IJJIIIIIIJIIIIJIJIJJIJJJJJJIIJIIIIJIJJIJIJJIIIJ.cs:1391
  at JIIJJJJIJJJJJIIJIJJIJIIIIJJJJJJJJIJJIIIIIJJIIII..cctor () .../JIIJJJJIJJJJJIIJIJJIJIIIIJJJJJJJJIJJIIIIIJJIIII.cs:11
Rethrow as TypeInitializationException: The type initializer for JIIJJJJIJJJJJIIJIJJIJIIIIJJJJJJJJIJJIIIIIJJIIII threw an exception.
  at JIIJIIIJJJIJIJJJJJJJJIJJIIJJIIIJIIIJJJIJIIIIJJI.Awake () .../JIIJIIIJJJJJIJIJJJJJJJJIJJIIJJIIIJIIIJJJIJIIIIJJI.cs:265
```

Плюс `OnApplicationPause` → `NullReferenceException` на `IJJIIIIIIJIIIIJIJIJJIJJJJJJIIJIIIIJIJJIJIJJIIIJ.cs:1651`
(та же причина: AndroidJNI в редакторе).

### 4.2 `/home/vlal/bs/workmaps-c/selftest.log` (2 914 231 байт)

Это прогон **не игры**, а batch-теста лайтмапов:
`-executeMethod BlockStrikeLightmapRecovery.SelfTestBatch`, проект `/home/vlal/bs/workmaps-c/client`.
Честно: `grep -c` по нему — `AwakeScene` = **0**, `lua` = **0**, `xlua` = **0**,
`MissingMethod` = **0**, `DllNotFound` = **0**, `NullReference` = **1039** (это геометрия и
лайтмапы, к Lua отношения не имеют). Сцен в этом прогоне не играли, поэтому Lua-ошибок там быть
и не могло — единственный источник правды по Lua это `Editor.log` из §4.1.

## 5. Что сломано структурно (по пунктам, с фактами)

1. **Нет нативной библиотеки для редактора.** `DllImport("xlua")` (112 точек) ищет
   `xlua`/`libxlua.so` для Linux x86_64. На диске единственная копия —
   `recovered/6.1.4/apk/lib/armeabi-v7a/libxlua.so` (ELF 32-bit ARM).
   `find /home/vlal -name "libxlua*" -o -name "xlua.dll"` → один файл, ARM.
   Отсюда `Fallback handler could not load library ... libxlua.so` и `DllNotFoundException: xlua`.
2. **Выключен загрузчик сцены.** В `AwakeScene.unity` у MB &33 (`f29661307596402bddf130df4b4a1acf`,
   `JIJIJIJJ...cs`) стоит `m_Enabled: 0`; `Start()` у выключенного MonoBehaviour не вызывается,
   значит `LoadLevel("Logo")` не происходит вообще. Для сравнения: AssetRipper флаг `m_Enabled`
   переносит корректно — в 5.0.5 у `UIFontControl` тоже `0`, а у загрузчика `Helloworld` — `1`.
3. **Ключ RC4 не вычисляется.** Он берётся из размеров двух файлов рядом с
   `Application.dataPath` (`JIJIJIJJ...cs:80/134/170`). В редакторе `Application.dataPath` =
   `/home/vlal/bs/6.1.4/client/Assets`, файлов `Managed/Assembly-CSharp.dll` и `classes.dex`
   там нет → `new WWW(...)` не отдаёт байты → `.bytes` бросает/даёт null → корутина умирает
   раньше `LoadLevel`, а статическое поле
   `JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJIIIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIIJ`
   остаётся `string.Empty` (`...JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.cs:11`).
   Следствие: всё, что расшифровывается этим ключом (имена сцен/карт, часть текстов),
   превращается в мусор — даже если компонент включить.
4. **Android-only код исполняется в редакторе.** 6.1.4 напичкан `AndroidJavaClass/CallStatic`
   без проверки `Application.platform` (см. §4.1): `IJJIJJIJ...cs:326/376`,
   `IJJIIIIIIJIIIIJIJIJJIJJJJJJIIJIIIIJIJJIJIJJIIIJ.cs:1391/1651`. Это не «вырезанные методы»,
   а отсутствие платформенных проверок в редакторе.
5. **Обфускация и шифрование строк.** Все имена классов/методов — мусор
   (`JIJIJIJJIJIJJIJJIIIIJIIIJJIJJIIJJIJIIJJJIJJJIIJ`), строки зашифрованы
   `RC4(base64) + MD5-ключ`, сцены и `CryptoString` — XOR + UTF-16. Ничего «потерянного» тут нет,
   но читать код без расшифровки невозможно. 15 из 15 карт-режимов и `SceneManager.txt`
   тоже зашифрованы (`head -c 200 Resources/others/SceneManager.txt` → base64-мусор).
6. **`+= 0` циклы и мусорные методы.** 285 таких циклов, из них 154 идентичны IL оригинала
   (`docs/loop-audit.md`); в `JIJIJIJJ...` вообще 5 одинаковых приватных методов-пустышек,
   которые запускают один и тот же корутин. Это не поломка, но путает.
7. **Чего не хватает из данных**: бандлов `UnityFS` в игре нет вообще — ассеты лежат
   россыпью в `assets/bin/Data/*` (708 файлов) и в `Resources`; `data.unity3d` нет
   (`exports/ripper.json`: `No .lua files and no data.unity3d are shipped`).
   Т.е. «загрузчик бандлов» не нужен и не сломан.

## 6. Как это было в эталоне 5.0.5

`/home/vlal/Downloads/BS-decomp-5.0.5-feature-export-5.0.5-latest/`

В `client/Assets/Scripts/Assembly-CSharp/Helloworld.cs` прямо описан оригинальный механизм
(цитата дословно, строки 3-8, 11, 19, 28):

```
// BS505: boot scene (AwakeScene) gate. The original Start() ran an XLua script that read
// classes.dex and Assembly-CSharp.dll out of the APK, hashed their sizes and used that MD5
// as the RC4 key for every scene name (LevelManager.LoadLevel). XLua and the native
// libraries are gone, so the key is a constant now and the scene is loaded directly.
// The value below is MD5("7912180" + "2176032" + "fuckyouruit") - the dex and dll sizes of
// the original 5.0.5 APK. It decides all 72 scene names: do not change it.
public const string SceneKey = "4a75f550ef197657d252e2957e2395af";
...
Utils.test = SceneKey;          // Set before any Start(): LevelManager divides by the key length.
LevelManager.LoadLevel("Logo");
```

То есть эталонный подход ровно такой:

* Lua из цепочки запуска **выброшен**, его роль (RC4-ключ) заменена константой,
  посчитанной из размеров `classes.dex` и `Assembly-CSharp.dll` того APK;
* ключ присваивается в `Awake()`, до любых `Start()`;
* переход делается напрямую `LevelManager.LoadLevel("Logo")`;
* античит выключен флагом (`CheckManager.cs:17` — `private static readonly bool anticheatEnabled = false; // BS505: anticheat disabled`);
* добавлен шим `client/Assets/Scripts/Assembly-CSharp/UnityEngine/SceneManagement/SceneManager.cs`
  (`LoadScene(string) → LevelManager.LoadLevel(name)`), чтобы код, написанный под
  `UnityEngine.SceneManagement`, работал на `Application.LoadLevel`;
* в `AwakeScene` 5.0.5 загрузчик **включён**: `GO Main Camera → MB 38 Helloworld (m_Enabled: 1)`;
  выключенным там висит только `UIFontControl` (MB 37).

Дополнительно: в 5.0.5 AwakeScene была богаче — `Managers` (Loom, nValue, AntiSpeedHack,
CheckManager), `Main Camera` (UIFontControl, Helloworld), `Analytics` (AppMetrica) — 17 GO.
В 6.1.4 от этого осталось 2 GO и 4 компонента, а «Helloworld» и «Lua-гейт» слились в один
скрипт `JIJIJIJJ...`, который вдобавок выключен.

## 7. Вердикт: что нужно, чтобы в редакторе прошло AwakeScene → Logo → GDPR → Menu

Порядок работ (каждый шаг проверяем отдельно, без «заодно»):

1. **Включить загрузчик.** В `AwakeScene.unity` у MB &33 поставить `m_Enabled: 1`
   (либо, как в 5.0.5, отдельный `Helloworld`-аналог). Без этого перехода нет физически.
2. **Подставить ключ RC4.** В `JIJIJIJJ...cs` заменить вычисление из размеров файлов на
   константу: `JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJIIIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIIJ = "<32 hex>"`,
   и выставить её **до** первого `Start()` (в `Awake()`). Ключ = MD5 от склейки размеров
   `classes.dex` (8 908 872) и `Assembly-CSharp.dll` (3 322 880) и, судя по 5.0.5, соли
   `fuckyouruit`; порядок/формат в 6.1.4 надо подтвердить экспериментом: я проверил
   `MD5("8908872"+"3322880"+"fuckyouruit")` = `8e6a841119db1717c0b2e2f7eef5b384` и два других
   порядка — **RC4-расшифровка известных строк не дала осмысленного текста**, значит соль или
   порядок в 6.1.4 другие (либо в склейку идут размеры уже распакованных/пересобранных файлов).
   Проверять так: расшифровать любую известную строку, например
   `Tv8YJ78LhME/IIp8IYBW+fpUmb+X++1zoTeExd+UvAni5bGOm1UWAQQ=` из `IJJIJJIJ...cs:352`
   — должна получиться строка вида `android.permission.*`.
3. **Lua: два варианта, выбрать осознанно.**
   * «Как в оригинале»: собрать xLua нужной версии (Lua 5.3.4, LibVersion 103) под Linux x86_64
     и положить в `Assets/Plugins/x86_64/libxlua.so`. Тогда `new LuaEnv()` в `Start()`
     заработает и скрытый Lua из сцены исполнится. Версия проверяется на старте
     (`JJIJJIIII...cs:97-99`: допустимо 102 или 103).
   * «Как в 5.0.5»: убрать Lua-компонент из Main Camera (или заменить его телом без `LuaEnv`),
     ключ взять константой. Это дешевле и даёт запуск, но расходится с оригиналом.
   Промежуточных вариантов нет: без `libxlua` этот компонент всегда будет падать.
4. **Платформенные заглушки.** Три места гарантированно шумят в редакторе: `IJJIJJIJ...Awake`
   (разрешения Android), `IJJIIIIIIJIIIIJIJIJJIJJJJJJIIJIIIIJIJJIJIJJIIIJ.cs:1391/1651`
   (AndroidJNI: `currentActivity`, `getFilesDir`), `JIIJJJJIJJJJJIIJIJIJ...cctor`
   (путь к `Settings.json`). В 5.0.5 это решено отключением античита и правкой тела под
   `if (Application.platform != RuntimePlatform.Android) return;`. В 6.1.4 такие проверки
   местами есть (`IJJIIIII...` строка 1374 `if (Application.platform == RuntimePlatform.Android)`,
   строка 1651 — уже нет), поэтому нужен точечный аудит.
5. **Проверка.** Открыть AwakeScene, Play, ждать: (а) в консоли нет `DllNotFoundException: xlua`
   и `NullReference` от `IJJIIIII...`; (б) через 1-2 с в логе `LoadLevel` и загружен `Logo`;
   (в) в Logo доходит до `GDPR`/`Menu`; (г) в `Menu` видны карты (это уже проверка
   `Resources/Others/SceneManager` + ключа). Логи писать в файл и присылать целиком.

### Что заведомо не заработает в редакторе и почему

* **Photon / онлайн** — сетевые комнаты зависят от внешних сервисов; `Photon3Unity3D.dll` есть,
  серверов нет.
* **Реклама/биллинг/аналитика** (AppMetrica, AdColony, IronSource, Chartboost, Purchasing) —
  Android-плагины и `.so`; `AndroidJavaClass` в редакторе не работает.
* **Разрешения и чтение APK** — `classes.dex`, `Android/data`, `PackageManager`: в редакторе этих
  путей нет, поэтому шаг 2 обязателен, «само не заведётся».
* **Anti-cheat/тампер-проверки** — в 6.1.4 часть из них вшита в цепочку запуска; в 5.0.5 их
  пришлось выключить, иначе сцена не идёт.
* **64-битная сборка** — в APK только `armeabi-v7a`; для Android-билда из редактора нативной
  части не хватит (это отдельная задача, не про Play в редакторе).

## 8. Файлы, на которые смотреть в первую очередь

| Назначение | Путь |
| --- | --- |
| Сцена запуска | `/home/vlal/bs/6.1.4/client/Assets/Levels/AwakeScene.unity` |
| Загрузчик Logo + ключ | `client/Assets/Scripts/Assembly-CSharp/JIJIJIJJIJIJJIJJIIIIJIIIJJIJJIIJJIJIIJJJIJJJIIJ.cs` |
| Lua в сцене | `client/Assets/Scripts/Assembly-CSharp/IJJIIIIIJJIIJJJIJIJIJJIIJJJIJJIJJIJJIIJIJJIIJJJ.cs` |
| `LuaEnv` | `client/Assets/Scripts/Assembly-CSharp/JJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ.cs` |
| P/Invoke `xlua` | `client/Assets/Scripts/Assembly-CSharp/JJJJJJJJIIIJIJIJJIJIIIIJJIIJJJIJIIIJJIJJIIIIJII.cs` |
| Расшифровка строк | `client/Assets/Scripts/Assembly-CSharp/JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.cs` |
| `CryptoString` | `client/Assets/Scripts/Assembly-CSharp/CryptoString.cs` |
| Ключи | `client/Assets/Resources/Others/GameSettings.asset` |
| Список сцен | `client/Assets/Resources/Others/SceneManager.txt` (зашифрован) |
| Эталон | `/home/vlal/Downloads/BS-decomp-5.0.5-feature-export-5.0.5-latest/client/Assets/Scripts/Assembly-CSharp/Helloworld.cs` |
