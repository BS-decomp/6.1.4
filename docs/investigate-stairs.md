# Лестницы (Ladder): «чёрная лестница на чёрном фоне» — разбор

Дата: 2026-12-16. Только чтение репозитория, ничего не менял.
Репозиторий: /home/vlal/bs/6.1.4, проект: client/ (Unity 2021.3.45f2).

## Вердикт

Причина: материал Ladder.mat в 6.1.4 ссылается на шейдер-заглушку AssetRipper
(Resources/shaders/Unlit - Transparent Colored.shader, в файле комментарий
DummyShaderTextExporter). Заглушка — непрозрачный Surface-шейдер (surface surf Lambert,
Tags RenderType = Opaque), в ней нет Blend, ZWrite Off, Cull Off. Поэтому альфа-канал
текстуры игнорируется. А текстура лестницы Ladder.png задана ТОЛЬКО альфой: RGB одинаковый
(45,45,45) у всех 4096 пикселей, различается только A (0 — фон, 255 — перекладины, ещё пара
оттенков 51/53). Без альфа-блендинга квад лестницы рисуется сплошным тёмно-серым прямоугольником
1×11 м — это и есть «откуда-то взявшийся фон», а сама лестница на нём не видна (45 против 45/51/53).

Это регресс экспорта 6.1.4, а не оригинала: в 5.0.5 тот же шейдер восстановлен по GLSL из APK
(реальный: QUEUE=Transparent, ZWrite Off, Cull Off, Blend SrcAlpha OneMinusSrcAlpha,
frag = tex2D(_MainTex, uv) * color), а в 6.1.4 восстановление шейдеров не сделано
(см. docs/export-status.md: Shaders … Recovery is deferred).

## 1. Где лестницы в проекте

- Материал: client/Assets/Material/Ladder.mat, guid d2fc018a1b27b734ba6f60ff3b120316.
  m_Shader: guid 681923eab06af3449ab5db4e0c0d44eb -> client/Assets/Resources/shaders/Unlit - Transparent Colored.shader.
  _MainTex: guid ec95783253f94974c853e89f6bd360b8 -> client/Assets/Texture2D/Ladder.png.
- Объекты: во всех .unity есть объекты с именем Ladder (69 шт. в client/Assets/Levels),
  плюс LadderTrigger (32) и LadderCollider (4). Объектов с именами Stairs/Staircase/Steps нет
  (0 совпадений) — «лестницы» в этом проекте это именно Ladder (вертикальные трапы).
- Материал Ladder.mat по guid используется в 23 сценах, всего 72 ссылки в m_Materials:
  Hot Knife 11, Battleforce 9, Meeting 9, Shooting Range 6, Labyrinth 6, Playground 5,
  Pyramids 4, Coliseum 4, MainTutorial 2, Range 2, Football 2, и по 1 в Upland, Villa, Upload,
  Turbine, Storage, Skyline, Sector, Office, Nauts, Mirage, Factory, Aim.

## 2. Конкретный случай: Labyrinth.unity, GameObject Ladder

client/Assets/Levels/Maps/HungerGames/Labyrinth/Labyrinth.unity:
- GameObject &56, m_Name: Ladder, Layer 23, Tag IgnoreDecal, m_StaticEditorFlags: 4294967295,
  активен. Компоненты: Transform &1015, MeshFilter &2160, MeshRenderer &1974, BoxCollider &2400.
- Transform &1015: позиция (-3.5, 74, -34), поворот y=90 град (0.7071069 / 0.70710677), масштаб (1,1,1).
- MeshFilter &2160: mesh guid 942aaa7d81cf4f2d7b3dac434af714bd ->
  client/Assets/RecoveredGeometry/MapGeometry-20261216-081713-0fddd8ce/Labyrinth/Renderer-1974.asset
  (guid из её .meta). Меш: 1 подмеш, 4 вершины, 6 индексов (два треугольника), AABB
  центр (-0.05, 5.5, 0.5), размер 0.0000002 × 11 × 1 — это один вертикальный квад 1×11 м.
- MeshRenderer &1974: m_Materials: [guid d2fc018a1b27b734ba6f60ff3b120316] (Ladder.mat),
  один материал, включён.
- BoxCollider &2400: size (1.788e-7, 11, 1.0), center (-0.05, 5.5, 0.5) — тонкая коробка под квад.

Декодированная вершина меша (pos float3 @0, normal float3 @12, tangent float4 @24,
color ubyte4 @40, uv0 float2 @44, uv1 float2 @52; 60 байт на вершину, 240 байт всего):
- v0 pos (-0.05, 0, 0), normal (-1,0,0), color (255,255,255,255), uv0 (0.9995, 0)
- v1 pos (-0.05, 0, 1), uv0 (0, 0)
- v2 pos (-0.05, 11, 0), uv0 (1.0, 11.0)
- v3 pos (-0.05, 11, 1), uv0 (0, 11.0)

## 3. Текстура Ladder.png

- client/Assets/Texture2D/Ladder.png: 473 байта, PNG 64×64, 8-bit RGBA.
  md5 59d7e2eb7aea3389640e7db6259a947d — совпадает с экспортом AssetRipper
  (recovered/6.1.4/ripper-export/ExportedProject/Assets/Texture2D/Ladder.png и ripper-l1/...)
  и с 5.0.5 (BS-decomp-5.0.5-feature-export-5.0.5-latest/client/Assets/Texture2D/Ladder.png).
- Пиксели (декод PNG, 4096 шт.), 4 уникальных цвета:
  - (45,45,45, 0) — 3056 (фон, прозрачный)
  - (45,45,45, 255) — 648
  - (51,51,51, 255) — 197
  - (53,53,53, 255) — 195
  Форма лестницы целиком в альфе; RGB — ровный тёмно-серый.
- Ladder.png.meta: guid ec95783253f94974c853e89f6bd360b8, alphaIsTransparency: 1,
  wrapU/V: 0 (Repeat), textureFormat: 4 (RGBA32), maxSize 2048. Импорт корректный, альфа есть.

## 4. Шейдер: что стоит в проекте и что было в APK

client/Assets/Resources/shaders/Unlit - Transparent Colored.shader целиком (сокращённо):

    Shader Unlit/Transparent Colored {
    Properties { _MainTex (Base (RGB), Alpha (A), 2D) = black {} }
        //DummyShaderTextExporter
        SubShader{
            Tags { RenderType = Opaque }
            LOD 200
            CGPROGRAM
    #pragma surface surf Lambert
    ...
            float4 c = tex2D(_MainTex, IN.uv_MainTex);
            o.Albedo = c.rgb;
            ENDCG
        }
    }

Нет Blend, ZWrite Off, Cull Off, тег Opaque, альфа не используется, вывод в o.Albedo
(то есть RGB 45,45,45 без альфы). Это заглушка DummyShaderTextExporter AssetRipper.
Таких заглушек в проекте 40 из 47 .shader; без комментария DummyShaderTextExporter только 7:
Mobile-Particle-Alpha-VertexLit, Mobile-Particle-Alpha, Particles Additive Culled, TextureSimple,
Mobile-Lightmap-Unlit, Mobile-Particle-Add, Particle Alpha Blend.

Настоящий шейдер в APK 6.1.4 есть (GLSL-текст лежит в бандле):
recovered/6.1.4/apk/assets/bin/Data/sharedassets2.assets, смещение 528700, строка
Shader Unlit/Transparent Colored {, внутри:

    Tags { QUEUE=Transparent IGNOREPROJECTOR=true RenderType=Transparent }
    ZWrite Off
    Cull Off
    Blend SrcAlpha OneMinusSrcAlpha
    ...
    gl_FragData[0] = (texture2D (_MainTex, xlv_TEXCOORD0) * xlv_COLOR);

То есть оригинал — прозрачный unlit с альфа-блендингом и умножением на цвет вершины
(вершины белые (255,255,255,255), значит цвет = цвет текстуры с альфой). Бандл собран Unity 4.7.2f1,
проект — 2021.3.45f2.

## 5. Сравнение с оригиналом 5.0.5

/home/vlal/Downloads/BS-decomp-5.0.5-feature-export-5.0.5-latest:
- client/Assets/Resources/shaders/Unlit - Transparent Colored.shader — настоящий шейдер,
  восстановлен по GLSL из APK (шапка: Rebuilt from APK evidence: tools/shader-extract/shader_25_...),
  md5 0ac17d4332f27c9baac8cb163f3e5380, guid в 5.0.5 cccb3e89e405e7f4980c712b37c540bb.
  Заглушек в 5.0.5: 0 из 45 шейдеров. Инструменты: tools/extract_shader_texts.py,
  tools/rebuild_shaders.py, tools/shader-extract/ (там же shader_25_Unlit_-_Transparent_Colored.txt).
- Material/Ladder.mat в 5.0.5 — те же свойства (_MainTex, _Cutoff 0.5, _EmisColor 0.486…),
  отличие только в guid шейдера и guid текстуры.
- Текстура Ladder.png — тот же md5 59d7e2eb7aea3389640e7db6259a947d.
- Меш лестницы в 5.0.5 (RecoveredGeometry/20261209-e5-7c41a9d3/u1Hj#M+Ag53K/Renderer-1878.asset,
  guid e95bbee2d770258a5e2f3494f83755b0): 4 вершины, 6 индексов, те же UV (0.9999..1, 0..11),
  белый цвет вершин — совпадает с 6.1.4 вершина-в-вершину.
Вывод: у 5.0.5 лестница рендерится правильно и является эталоном.

## 6. Гипотезы

- (а) потеряна текстура -> чёрный материал — ОТВЕРГНУТА. Файл на месте, guid резолвится,
  байты идентичны экспорту и 5.0.5. Плюс при отсутствии текстуры Unity показывает белый/розовый
  дефолт, а не чёрный.
- (б) шейдер сломан, не поддерживает альфу/cull — ПОДТВЕРЖДЕНА, это причина.
  В проекте заглушка DummyShaderTextExporter: нет Blend/ZWrite Off/Cull Off, тег Opaque.
  Исходник в APK (sharedassets2.assets) содержит настоящий прозрачный шейдер. У 5.0.5 шейдер
  восстановлен и всё работает.
- (в) лишняя плоскость/фон (quad/backdrop/collider) — ОТВЕРГНУТА. У объекта Ladder
  ровно один MeshRenderer, один подмеш, 4 вершины (один квад 1×11 м). Фон — это тот же квад,
  у которого из-за непрозрачного шейдера видны прозрачные пиксели (RGB 45 тёмно-серый).
  Коллайдер — тонкий BoxCollider (1.788e-7 × 11 × 1), визуально ничего не рисует.
- (г) сломан UV — ОТВЕРГНУТА. UV = 0..1 по X и 0..11 по Y (тайлинг 11 раз по высоте),
  совпадает с эталонным мешем 5.0.5; у текстуры wrap=Repeat, так что тайлинг штатный.

## 7. Что чинить

Правильный материал и текстура уже верные — трогать Ladder.mat и Ladder.png не нужно
(оба не изменялись с коммита 8023b40 Add AssetRipper 2.0.0 export of the original APK,
git status по ним пуст). Чинить надо шейдер:

1. Портировать в 6.1.4 восстановление шейдеров из 5.0.5:
   tools/extract_shader_texts.py, tools/rebuild_shaders.py, tools/shader-extract
   (источник — /home/vlal/Downloads/BS-decomp-5.0.5-feature-export-5.0.5-latest/tools/),
   адаптировав пути к APK 6.1.4 (recovered/6.1.4/apk/assets/...; GLSL-тексты там есть,
   проверено выше на sharedassets2.assets).
2. Пересобрать client/Assets/Resources/shaders/Unlit - Transparent Colored.shader из GLSL
   бандла 6.1.4 (эталон для сверки — пересобранный файл 5.0.5: shader Unlit/Transparent Colored,
   QUEUE=Transparent, ZWrite Off, Cull Off, Blend SrcAlpha OneMinusSrcAlpha,
   vert: pos/uv/color, frag: tex2D(_MainTex, uv) * color).
   guid в .shader.meta оставить 681923eab06af3449ab5db4e0c0d44eb — на него завязаны 5 материалов.
3. Тем же прогоном закрыть остальные 39 заглушек (в первую очередь Unlit - Transparent Colored *,
   Unlit - Premultiplied Colored*, Unlit - Text*, Unlit - Transparent Masked/Packed*):
   от этого же шейдера зависят ещё 4 материала UI Atlas, Maps, WeaponsIconsAtlas,
   StickersAtlas из client/Assets/Material/ — их текстуры-атласы (Texture2D/UI Atlas.png,
   Maps.png и т.д.) тоже с альфой, и они тоже пострадают от заглушки (сопутствующий симптом).

Риски: менять нужно только .shader-файлы (и, если скрипт трогает, их .meta с сохранением guid);
материалы, текстуры, меши и сцены не трогать.

## 8. Как проверить, что стало как в оригинале

1. В файле client/Assets/Resources/shaders/Unlit - Transparent Colored.shader нет строки
   DummyShaderTextExporter, есть Tags { ... QUEUE=Transparent ... }, ZWrite Off,
   Cull Off, Blend SrcAlpha OneMinusSrcAlpha; .meta хранит guid 681923eab06af3449ab5db4e0c0d44eb.
2. В Unity: Material Ladder рендерится с очередью Transparent (3000, из очереди шейдера), а не Opaque.
3. Визуально в Labyrinth у объекта Ladder (-3.5, 74, -34): видна только решётка лестницы,
   промежутки прозрачны, фон сквозь них виден; лестница видна с обеих сторон (Cull Off).
   Сверить с 5.0.5-эталоном (BS-decomp-5.0.5-feature-export-5.0.5-latest) — картинка должна совпасть.
4. Пройти по остальным 22 сценам с Ladder (список в разделе 1): все 69 объектов Ladder должны
   рисоваться как решётка, без тёмного прямоугольника-фона. Заодно проверить UI/иконки/карту
   (атласы) — они перестанут быть непрозрачными прямоугольниками.
