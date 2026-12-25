# 天台对赌背景提示词 v2（无云 / 无雨 / 无灯 / 普通木桌）

> 状态：2026-12-20 按用户最新要求重写。  
> 本版取代 `Scene_Environment_Prompts.md` 中带云、雨、城市灯、码头吊机、吊灯和绿绒赌桌的旧提示词。  
> 目标：给后期粒子雨留干净底图；风格继续沿用《THE LAST BET》剧情漫画的复古 16-bit 硬边像素黑色电影画法。

## 硬性限制（先读）

- **不要吊机、塔吊、起重机、吊臂、吊钩、吊灯、悬挂电缆或任何悬吊物。**
- **不要工业区、码头、海港、仓库、集装箱、货轮、烟囱的远景。**
- **不要任何灯和发光体**：路灯、窗灯、霓虹、车灯、航空灯、信号灯、台灯、射灯、灯笼、烛光、光锥、光晕、暖光都不要。
- **夜空无云、无雨、无雨丝、无雨滴、无雾、无烟、无闪电、无月亮、无星星。**
- **赌桌是普通老木桌**：方形直边、普通木腿、旧木纹、哑光；不要绿呢、桌布、皮革、金属包角、赌场机关。
- **桌面上不要任何开口容器**：酒杯、玻璃杯、高脚杯、碗、烟灰缸、开口瓶、易拉罐、罐子全部不要。
- 镜头保持坐在玩家一侧的平视略俯；桌在画面下半部中央，对面留空，不画人物。
- 画面中央上方留大片暗部负空间，方便以后叠 UI 和粒子雨。底部不要放必须看清的细节。
- 只使用冷蓝夜色环境光；没有可见光源。不要暖黄、不要舞台打光。
- 风格以《THE LAST BET》剧情漫画为准：复古 16-bit、原生 480×270 像素网格、硬边像素、有限色阶、无平滑渐变、无抗锯齿。

## 一、整幅背景提示词（推荐直接复制）

### 中文正向

```text
《THE LAST BET》天台对赌场景背景，16:9 横构图，复古 16-bit 硬边像素黑色电影插画，原生 480×270 像素网格放大，硬边像素，阶梯轮廓，无抗锯齿，无平滑渐变。
固定坐姿玩家视角，平视略俯，克制的电影构图。一个普通、空旷的夜晚天台，只有低矮的素水泥女儿墙和暗色屋面，画面中央上方保留大片安静负空间。镜头下方中央是一张普通的旧木桌：方形直边桌面，简单直木桌腿，深棕旧木纹，哑光，低反光；不是赌场牌桌，不铺桌布，没有绿绒、皮革、金属包角、抽屉机关。桌对面空着，不画人物。
桌面只摆几叠旧黄铜筹码、几张无字旧纸牌、一把深色旧左轮手枪、几枚空弹壳和一块合上的旧怀表。不要杯子、玻璃杯、高脚杯、碗、烟灰缸、瓶子、罐子或任何开口容器。
远景只保留极低、极暗、无灯的老居民楼低层屋顶剪影，几乎融进夜空；不要工业区、码头、海港、仓库、集装箱、货轮、烟囱、吊机、塔吊、起重臂、吊钩。不要铁管、电缆、吊灯、棚架等悬吊物。
夜空干净：无云、无雨、无雨丝、无雨滴、无雾、无烟、无闪电、无月亮、无星星；只有近黑到深蓝的极克制色阶与像素抖动。
没有任何灯具或发光体：不要路灯、窗灯、霓虹、灯带、车灯、航空灯、信号灯、台灯、射灯、灯笼、烛光；不要灯锥、光晕、暖黄补光。只用很弱的冷蓝夜色环境光，暗部占大面积，木桌与牌面保持可读，但不要像舞台打亮。
调色：近黑 #02040A、深海蓝 #06101B、暗蓝灰 #12202F 为主；冷灰蓝 #7A94AC、冰蓝 #C8D8E8 只做极克制的轮廓高光；没有暖色灯光，血红最多只做极小点缀。低饱和、低照度、高对比、大面积暗部、细颗粒、轻微暗角。整体气质与前面《THE LAST BET》剧情漫画完全一致：冷、静、孤独、宿命感。不要人物，不要恶魔，不要手，不要倒影中的脸。不要文字、字母、数字、UI、按钮、水印、边框或可读招牌。
```

### 中文负向

```text
吊机、塔吊、起重机、吊臂、吊钩、吊灯、悬挂电缆、悬吊物、工业区、码头、海港、港口、仓库、集装箱、货轮、船只、烟囱、铁架、工厂、工业设备、路灯、窗灯、霓虹、灯带、车灯、航空灯、信号灯、台灯、射灯、灯笼、烛光、光锥、光晕、灯晕、暖黄光、暖光、舞台灯光、云、云层、乌云、雨、雨丝、雨滴、斜雨、水花、水洼、积水、雾、烟雾、闪电、月亮、星星、人群、人物、恶魔、手、倒影中的脸、酒杯、高脚杯、玻璃杯、开口杯、碗、烟灰缸、瓶子、易拉罐、开口容器、桌布、绿绒、绿色台呢、皮革包边、金属包角、抽屉机关、赌场牌桌、赌场轮盘、手机、现代塑料、现代建筑、玻璃幕墙、铁丝网、铁管、电缆、棚架、招牌文字、字母、数字、UI、按钮、水印、边框、平滑渐变、抗锯齿、模糊、3D 渲染、写实照片、厚涂油画、赛璐璐、动漫、Q 版、霓虹赛博、高饱和、大片暖橙、镜头光晕、鱼眼、俯拍航拍。
```

### English positive

```text
THE LAST BET rooftop gambling background, 16:9 cinematic composition, retro 16-bit hard-edge pixel-art film noir graphic novel, native 480×270 pixel grid, crisp stepped pixels, no anti-aliasing, no smooth gradients.
Seated-player eye-level view, looking slightly down at a plain old wooden table in the lower center of an empty night rooftop. The table is an ordinary rectangular old wooden table with simple straight legs, dark brown wood grain, matte and low-reflection; no tablecloth, no green felt, no leather, no brass trim, no casino fittings. The opposite seat is empty; no people.
Table props only: a few stacks of old brass chips, several blank old playing cards, one dark old revolver, a few spent shell casings, and one closed brass pocket watch. No cups, no glasses, no goblets, no bowls, no ashtrays, no bottles, no cans and no open-top containers of any kind.
The rooftop has only a low plain concrete parapet and dark roof surface. The distant background is only a very low, almost silhouetted row of ordinary old low-rise residential rooftops, with no lights. No industrial district, dock, harbor, warehouse, shipping containers, ships, smokestacks, cranes, tower cranes, crane arms, crane hooks, hoists, suspended cables, overhead pipes or hanging fixtures.
Clean empty sky: no clouds, no rain, no falling raindrops, no rain streaks, no mist, no smoke, no lightning, no moon and no stars; only restrained near-black to deep-navy color steps and subtle pixel dithering.
No lamps, no glowing lights, no light fixtures: no street lights, window lights, neon, lamp posts, desk lamps, spotlights, lanterns, candlelight, headlights, beacons or signal lights; no light cones, no glows, no halos and no warm light. Very dim cool-blue night ambient light only; large dark areas, the wooden table and card shapes readable without stage lighting.
Palette: near-black #02040A, deep navy #06101B, dark blue-gray #12202F; muted steel blue #7A94AC and ice blue #C8D8E8 only for restrained rim highlights; no warm light, no large red. Low saturation, low-key, high contrast, fine grain, slight vignette. Same cold, quiet, lonely, fatalistic mood as the previous THE LAST BET story comics. No people, no demon, no hands, no faces in reflections. No text, letters, numbers, logos, UI, buttons, watermark, borders or readable signs.
```

### English negative

```text
crane, tower crane, gantry crane, crane arm, crane hook, hoist, hanging lamp, hanging cable, suspended object, industrial district, dock, harbor, port, warehouse, shipping container, cargo ship, ship, smokestack, factory, industrial equipment, street light, window light, neon, light strip, car headlight, beacon, signal light, desk lamp, spotlight, lantern, candle, light cone, glow, halo, warm yellow light, warm light, stage lighting, cloud, clouds, overcast, storm cloud, rain, rain streaks, raindrops, slanting rain, splash, puddle, mist, smoke, lightning, moon, stars, people, crowd, demon, hands, face in reflection, wine glass, goblet, glass, open cup, bowl, ashtray, bottle, can, open container, tablecloth, green felt, leather trim, brass corners, casino table, roulette, phone, modern plastic, modern building, glass curtain wall, chain-link fence, pipes, cables, awning, readable sign, text, letters, numbers, UI, buttons, watermark, border, smooth gradient, anti-aliasing, blur, 3D render, photorealistic, thick oil painting, cel shading, anime, chibi, neon cyberpunk, oversaturation, large warm orange, lens flare, fisheye, bird's-eye view.
```

## 二、如果仍按分层流程生成

这一版建议只用三层：**干净天空 / 普通天台平面 / 普通木桌与桌面道具**。不要再生成云层、城市灯点、工业码头远景或吊灯。

### 1. 干净夜空层（16:9 不透明底层）

```text
Single isolated empty night-sky background layer, full-bleed 16:9, 2560×1440. ONLY a near-black to deep navy night sky: very restrained vertical color steps, subtle pixel dithering, slightly lighter cold blue at the horizon line around 45% from the top. Perfectly clear: no clouds, no rain, no rain streaks, no mist, no smoke, no moon, no stars, no lightning, no light source, no halo, no lamp, no city, no buildings, no rooftop, no table, no objects, no text, no UI, no watermark. Retro 16-bit hard-edge pixel art, native 480×270 pixel grid, no anti-aliasing, no smooth gradient, no vignette that implies objects.
```

负向：`cloud, clouds, rain, raindrops, mist, smoke, moon, stars, lightning, light, glow, halo, lamp, city, skyline, buildings, rooftop, table, landscape, ground, sea, gradient banding, smooth gradient, anti-aliasing, blur, text, UI, watermark`

### 2. 天台中间层（不透明天台的透明/纯色背景素材）

```text
Single isolated plain rooftop midground layer. ONLY a low plain concrete parapet, an empty dark roof floor and a little worn concrete texture across the lower part of a 16:9 canvas; generous empty sky-facing area above. No lights, no lamps, no light fixtures, no pipes, no hanging cables, no overhead structure, no chain-link fence, no water tank, no air conditioner, no city, no dock, no industrial buildings, no cranes, no table, no people, no demon, no rain, no puddles, no clouds, no moon, no stars. Flat solid neutral gray background outside the rooftop shapes (or transparent if supported). Retro 16-bit hard-edge pixel art, native 480×270 pixel grid, no anti-aliasing, no smooth gradient, no text, no UI, no watermark.
```

负向：`city, skyline, sea, dock, harbor, industrial, factory, crane, hangar, containers, lamp, light, glow, light cone, pipes, cables, chain-link fence, water tower, air conditioner, table, chair, people, demon, rain, puddle, clouds, moon, stars, full scene, room, floor, gradient background, text, UI, watermark`

### 3. 普通木桌与桌面道具层（1:1 方图）

```text
Single isolated tabletop prop layer on a flat neutral gray background (or transparent): ONLY one ordinary old wooden table, rectangular straight tabletop, simple straight wooden legs, dark brown wood grain, matte low-reflection, slightly worn; no cloth, no green felt, no leather, no brass corners, no casino fittings. On the tabletop: a few stacks of old brass chips, several blank old playing cards, one dark old revolver, a few spent shell casings, one closed brass pocket watch. No cups, glasses, goblets, bowls, ashtrays, bottles, cans or any open-top container. No room, no floor, no wall, no rooftop, no sky, no city, no lamp, no light cone, no people, no hand, no demon, no rain, no puddle, no cast shadow, no text, no readable markings, no UI, no watermark. Retro 16-bit hard-edge pixel art, native pixel grid, no anti-aliasing, no smooth gradient.
```

负向：`full scene, room, floor, wall, roof, sky, city, lamp, light cone, glow, people, hands, demon, rain, puddle, cast shadow, cup, wine glass, goblet, glass, bowl, ashtray, bottle, can, open container, tablecloth, green felt, leather, brass corners, casino, roulette, gradient background, studio backdrop, text, letters, UI, watermark, border, anti-aliasing, blur`

> 旧版里的 `bg_game_clouds_far.png`、`fx_game_city_lights.png`、`fg_game_lamp.png` 这一版不要生成，也不要用旧图补回。

## 三、出图后快速验收

- [ ] 画面里没有吊机、吊臂、吊钩、吊灯、悬吊电缆。
- [ ] 没有工业区、码头、海港、仓库、集装箱、货轮、烟囱。
- [ ] 没有任何灯具、窗灯、路灯、霓虹、光锥或暖黄光。
- [ ] 天空完全干净：无云、无雨、无雨丝、无雾、无闪电、无月、无星。
- [ ] 桌子是普通旧木桌：无绿绒、无桌布、无皮革、无金属包角。
- [ ] 桌面没有杯、玻璃、碗、烟灰缸、瓶子、罐子等任何开口容器。
- [ ] 没有人物、恶魔、手、倒影人脸；没有文字、UI、水印。
- [ ] 硬边像素、有限色阶、无平滑渐变，色调与《THE LAST BET》剧情漫画一致。
- [ ] 画面中央上方留暗部负空间；底部没有必须看清的小细节。
