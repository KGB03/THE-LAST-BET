# 天台对赌环境：风格设定与单层提示词（旧版，已停用）

> 2026-12-20：用户已否定这一版的世界观与素材清单（含云、雨、灯光、工业码头、吊机、赌场桌和酒杯）。  
> **不要再从本文件复制提示词。** 新的无云无雨无灯、普通木桌版本见 `Scene_Background_Prompts_v2.md`。

> 配合 `HANDOFF_Rooftop_UI.md` 使用。这里只包含正式对赌流程的 8 张环境层；恶魔角色、UI、雨雾烟尘特效不在本批。
>
> **本文件的核心规则：8 张图是“图层素材”，不是 8 张场景图。每张图只允许出现该层自己的内容，其余区域必须是纯色平背景。**

## 0. 为什么上次会直接生成整张环境图

上次的提示词/流程有三个问题，这次都改掉：

1. **把总场景 Key Visual 当成了参考图**：参考图里有完整的天台、桌子、吊灯、城市，模型最自然的做法就是照着再生成一张完整场景。**图层阶段不能再上传整张总场景图。**
2. **图层提示词里还带着场景语言**：例如 “for the rooftop gambling scene”“same framing”“horizon at 42%”“scene” 等，会把模型往完整构图上推。
3. **统一风格后缀里写了 “game environment”**：这会强化“环境场景”而不是“单层素材”。现在后缀只负责画法，不含场景要素。

### 生成这三条必须遵守

1. **纯文生图生成每一层**。不要上传 Key Visual 或任何完整场景图作为参考。
2. 如果工具必须给参考图：只能用 **风格参考（Style Reference）/ 色板参考**，强度设得很低，绝不能用构图参考（Composition / Image-to-Image）。
3. **一次只复制一层**的正向提示词和负向提示词。不要把总场景描述粘进来，也不要把多层写进同一个提示词。

---

## 1. 对赌时环境风格

### 1.1 气质

1990 年代黑色犯罪电影式的雨夜天台赌局：潮湿、冷蓝、旧铜、柴油灯下的安静压迫感。不是赛博朋克，不是霓虹夜市，不是现代玻璃幕墙，不是白天，也不是奇幻场景。画面要像“暴雨中的非法对赌”而不是旅游夜景。

### 1.2 最终合成构图（只在最后拼场景时使用）

- 玩家坐在赌桌这一侧，固定平视机位。
- 地平线约在画面 **42%** 高度。
- 赌桌在画面下方中央，对面位置留空。
- 吊灯在画面左上，暖光落在桌面。
- 城市压在赌桌和女儿墙后面；前景铁管、电缆、雨棚只从边缘压进来。
- 动态雨丝、雾、烟、灯光锥、闪电、暗角**不做进静态层**，后面单独做特效。

### 1.3 颜色

- 夜蓝黑：`#070D16`
- 雨夜冷蓝灰：`#7C92AF`
- 旧铜/老灯光暖黄：`#D0A15E`
- 血红点缀：`#A93531`
- 骨白高光：`#E6DED0`
- 湿混凝土：`#1A222B`
- 锈铁：`#5A3A2A`
- 旧木：`#2A1C16`
- 暗绿黑桌绒：`#122019`

### 1.4 光线

- 主光：左上方暖琥珀色实用光（吊灯），低照度、硬阴影、局部亮。
- 环境光：冷蓝月光/雨光从右后方勾边。
- 红色只做小面积警示灯、远处航空灯，不要大面积红。
- 所有静态层都保持“左上暖、右侧冷”的固定光向，方便合成。

### 1.5 材质

湿混凝土、锈蚀铁管、旧木、暗绿桌绒、黄铜筹码、弹壳、烟灰缸、湿玻璃、铁丝网、旧帆布、水滴、剥落搪瓷。表面高光要湿，但不要把雨丝画成实体。

### 1.6 画法

- 电影感 2D 黑色电影插画，写实绘画底子。
- 低调光影、深暗部、克制细节。
- 轻微胶片颗粒和很轻的低分辨率复古像素质感。
- 不要高饱和霓虹、不要赛璐璐、不要扁平矢量、不要 3D 渲染、不要日光。
- **单独生成图层时，画法第一优先；不要为了“电影感”自行补完整场景。**

---

## 2. 图层清单与生成参数

| 顺序 | 文件 | 图层内容 | 建议画布 | 背景 / 叠加 |
|---|---|---|---|---|
| 1 | `bg_game_sky.png` | 夜空 | 2560×1440 | 不透明，底层 |
| 2 | `bg_game_clouds_far.png` | 远处云带 | 2560×1440 | 纯黑，Screen/Additive |
| 3 | `bg_game_city_far.png` | 远城市剪影 | 2560×1440 | 中灰，普通叠加 |
| 4 | `fx_game_city_lights.png` | 城市灯点 | 2560×1440 | 纯黑，Screen/Additive |
| 5 | `bg_game_rooftop.png` | 天台中间层 | 2560×1440 | 中灰，普通叠加 |
| 6 | `bg_game_table.png` | 赌桌与桌面道具 | 2048×2048 | 中灰，普通叠加 |
| 7 | `fg_game_frame.png` | 前景遮挡框 | 2560×1440 | 中灰，普通叠加 |
| 8 | `fg_game_lamp.png` | 吊灯独立素材 | 1024×1024 | 中灰，普通叠加 |

> 如果工具支持透明底，优先直接输出透明底；不支持时按表格里的纯黑/中灰底生成，再按亮度/色差抠图。**不要用带渐变、阴影、地面或景物的背景。**

### 统一画法后缀（只负责画法，不含场景）

下面每条正向提示词都已经包含了这段；如果你要自己拼，只需要拼“本层内容 + 画法”，不要拼总场景描述。

```text
Rendering style only: painterly cinematic 2D noir illustration, low-key chiaroscuro, deep navy-black palette, cold rain-blue #7C92AF shadows, warm amber #D0A15E practical light, rare blood-red #A93531 accents, bone-white highlights, wet specular surfaces, subtle film grain, restrained detail, painterly realism with a subtle retro low-res pixel texture, consistent soft key light from upper-left, no text, no UI, no watermark.
```

---

## 3. 逐层提示词

### 1. `bg_game_sky.png` — 夜空（不透明底层）

**正向提示词**

```text
Single isolated opaque sky background layer, full-bleed 16:9. ONLY the night sky: deep navy-black at the top fading to dark desaturated rain-blue near the lower sky, a very subtle horizon transition at about 42% from the top, faint high-altitude rain haze, starless, cloudless and calm. No clouds, no moon, no stars, no city, no buildings, no skyline, no rooftop, no table, no lamp, no rain streaks, no lightning, no lens flare, no vignette, no objects. Clean flat background layer, not a full scene, 2560x1440. Rendering style only: painterly cinematic 2D noir illustration, low-key chiaroscuro, deep navy-black palette, cold rain-blue #7C92AF shadows, warm amber #D0A15E practical light, rare blood-red #A93531 accents, bone-white highlights, wet specular surfaces, subtle film grain, restrained detail, painterly realism with a subtle retro low-res pixel texture, consistent soft key light from upper-left, no text, no UI, no watermark.
```

**负向提示词**

```text
clouds, cloud bank, moon, stars, city, skyline, buildings, rooftop, table, lamp, people, human figures, demon, character, rain streaks, raindrops, lightning, lens flare, vignette, light rays, landscape, ground, sea, full scene, objects, text, letters, UI, watermark, border, frame, gradient banding, oversaturated blue.
```

---

### 2. `bg_game_clouds_far.png` — 远处云带

**正向提示词**

```text
Single isolated far-cloud overlay layer. ONLY one long horizontal bank of ragged storm clouds: deep blue-gray cloud bodies, faint cold cyan edge light, subtle violet inner shadows, thin soft mist feathered at the edges, and open gaps showing pure black. Arrange the clouds as a wide band across the middle of the canvas; make the cloud bank horizontally seamless at both left and right edges. Flat solid pure black (#000000) everywhere outside the clouds. No sky gradient, no horizon line, no stars, no moon, no city, no rooftop, no table, no lamp, no rain streaks, no lightning, no glow, no other layers, no frame. 2560x1440. Rendering style only: painterly cinematic 2D noir illustration, low-key chiaroscuro, deep navy-black palette, cold rain-blue #7C92AF shadows, warm amber #D0A15E practical light, rare blood-red #A93531 accents, bone-white highlights, wet specular surfaces, subtle film grain, restrained detail, painterly realism with a subtle retro low-res pixel texture, consistent soft key light from upper-left, no text, no UI, no watermark.
```

**负向提示词**

```text
full scene, sky background, blue sky, gradient background, stars, moon, city, skyline, rooftop, table, lamp, rain, lightning, sun, sunrise, sunset, horizon, ground, landscape, gray background, white background, text, letters, UI, watermark, border, frame, multiple cloud layers, extra objects.
```

---

### 3. `bg_game_city_far.png` — 远城市剪影

**正向提示词**

```text
Single isolated distant skyline layer. ONLY a continuous low silhouette of a 1990s coastal city: low-rise buildings, warehouses, dock cranes, chimneys, TV antennas and a distant bridge; dark blue-gray, low contrast, soft distant haze; no window lights, no neon signs. The skyline forms a wide band across the middle-lower part of a plain 16:9 asset canvas with a flat base; the rest of the canvas is flat solid neutral mid-gray (#808080). No sky, no clouds, no water, no street, no foreground rooftop, no ships, no people, no rain, no reflected light, no gradient, no cast shadow, no frame. 2560x1440. Rendering style only: painterly cinematic 2D noir illustration, low-key chiaroscuro, deep navy-black palette, cold rain-blue #7C92AF shadows, warm amber #D0A15E practical light, rare blood-red #A93531 accents, bone-white highlights, wet specular surfaces, subtle film grain, restrained detail, painterly realism with a subtle retro low-res pixel texture, consistent soft key light from upper-left, no text, no UI, no watermark.
```

**负向提示词**

```text
sky, clouds, stars, moon, window lights, lit windows, neon, street, water, reflections, ships, rooftop, table, lamp, people, demon, character, rain, full scene, landscape, horizon line, ground plane, gradient background, cast shadow, foreground objects, text, letters, UI, watermark, border, frame, extra layers.
```

---

### 4. `fx_game_city_lights.png` — 城市灯点（叠加层）

**正向提示词**

```text
Single isolated additive city-light overlay. ONLY scattered tiny cold-blue (#7C92AF) and pale-amber (#D0A15E) window lights, a few small red (#A93531) aviation beacons, faint abstract neon accents with no legible letters, and a few rooftop signal lamps. The lights form a low skyline band across the middle-lower part of a plain 16:9 canvas, with many tiny irregular points and small soft halos around individual lights. Flat solid pure black (#000000) background. No buildings, no silhouette, no sky, no clouds, no street, no water, no reflections, no people, no rain, no lamp, no large glow, no frame. 2560x1440. Rendering style only: painterly cinematic 2D noir illustration, low-key chiaroscuro, deep navy-black palette, cold rain-blue #7C92AF shadows, warm amber #D0A15E practical light, rare blood-red #A93531 accents, bone-white highlights, wet specular surfaces, subtle film grain, restrained detail, painterly realism with a subtle retro low-res pixel texture, consistent soft key light from upper-left, no text, no UI, no watermark.
```

**负向提示词**

```text
buildings, city silhouette, sky, clouds, stars, moon, street, water, reflections, people, demon, character, rain, lamp, table, full scene, background gradient, text, legible neon signs, UI, watermark, large glow, lens flare, border, frame, extra objects.
```

---

### 5. `bg_game_rooftop.png` — 天台中间层

**正向提示词**

```text
Single isolated rooftop midground layer. ONLY wet concrete parapet, chain-link fence, corrugated metal shed, rusted water tower, TV antenna, ventilation pipes, hanging cables, puddles and a dark wet roof floor. The rooftop structures and roof floor occupy the lower two-thirds of a plain 16:9 canvas and span the full width; the upper third is flat solid neutral mid-gray (#808080). No city, no skyline, no sky, no clouds, no moon, no stars, no table, no lamp, no light cone, no foreground pipes, no people, no demon, no rain streaks, no light pools, no frame. 2560x1440. Rendering style only: painterly cinematic 2D noir illustration, low-key chiaroscuro, deep navy-black palette, cold rain-blue #7C92AF shadows, warm amber #D0A15E practical light, rare blood-red #A93531 accents, bone-white highlights, wet specular surfaces, subtle film grain, restrained detail, painterly realism with a subtle retro low-res pixel texture, consistent soft key light from upper-left, no text, no UI, no watermark.
```

**负向提示词**

```text
city, skyline, buildings, sky, clouds, moon, stars, table, lamp, light cone, foreground frame, people, demon, character, rain streaks, full scene, landscape, room, studio background, gradient background, text, letters, UI, watermark, border, frame, extra objects.
```

---

### 6. `bg_game_table.png` — 赌桌与桌面道具

**正向提示词**

```text
Single isolated tabletop prop layer. ONLY an old dark wooden gambling table with a worn dark green-black felt inset, brass chips, spent shell casings, an ashtray, a short glass, a few worn playing cards and an old dark revolver. Seen from a seated player's eye level, slight three-quarter angle; tabletop and front edge only. The table is centered in a plain square 1:1 asset canvas, occupying about 85% of the canvas width, with generous empty flat solid neutral mid-gray (#808080) around it. No room, no floor, no walls, no chair, no lamp, no light cone, no people, no hands, no demon, no city, no sky, no rooftop, no cast shadow, no background scenery, no frame. Keep the center playing area calm and readable for UI. 2048x2048. Rendering style only: painterly cinematic 2D noir illustration, low-key chiaroscuro, deep navy-black palette, cold rain-blue #7C92AF shadows, warm amber #D0A15E practical light, rare blood-red #A93531 accents, bone-white highlights, wet specular surfaces, subtle film grain, restrained detail, painterly realism with a subtle retro low-res pixel texture, consistent soft key light from upper-left, no text, no UI, no watermark.
```

**负向提示词**

```text
full scene, room, wall, floor, ceiling, chair, background, rooftop, city, sky, clouds, lamp, light cone, glow, people, human figures, hands, demon, character, rain, cast shadow, studio backdrop, gradient background, text, legible letters, UI, HUD, watermark, border, frame, checkerboard background, extra objects.
```

---

### 7. `fg_game_frame.png` — 前景遮挡框

**正向提示词**

```text
Single isolated foreground framing layer. ONLY near-black wet rusted iron pipes and thick cables crossing the top edge, the corner of a torn canvas awning at the upper right, a short chain-link edge, hanging chains, dark rooftop structure edges and a few water droplets. These elements hug the top, left and right edges of a plain 16:9 canvas; the central 70% and the lower area are completely empty. Silhouetted with cold blue rim light. Flat solid neutral mid-gray (#808080) background everywhere outside the elements. No sky, no city, no rooftop floor, no table, no lamp, no people, no demon, no rain streaks, no light cone, no border, no picture frame, no other objects. 2560x1440. Rendering style only: painterly cinematic 2D noir illustration, low-key chiaroscuro, deep navy-black palette, cold rain-blue #7C92AF shadows, warm amber #D0A15E practical light, rare blood-red #A93531 accents, bone-white highlights, wet specular surfaces, subtle film grain, restrained detail, painterly realism with a subtle retro low-res pixel texture, consistent soft key light from upper-left, no text, no UI, no watermark.
```

**负向提示词**

```text
full scene, sky, city, skyline, rooftop floor, table, lamp, light cone, people, demon, character, rain, background scenery, room, floor, landscape, gradient background, cast shadow, border, picture frame, rectangular outline, vignette, center objects, text, letters, UI, watermark, extra objects.
```

---

### 8. `fg_game_lamp.png` — 吊灯独立素材

**正向提示词**

```text
Single isolated hanging industrial pendant lamp asset. ONLY an old enameled metal shade with chipped paint, a dark chain and cable, a warm glowing bulb and wet specks; three-quarter view; centered in a square 1:1 asset canvas with empty margin. No light cone, no glow halo, no room, no wall, no ceiling, no table, no city, no sky, no rooftop, no people, no demon, no rain, no frame. Flat solid neutral mid-gray (#808080) background; 1024x1024. Rendering style only: painterly cinematic 2D noir illustration, low-key chiaroscuro, deep navy-black palette, cold rain-blue #7C92AF shadows, warm amber #D0A15E practical light, rare blood-red #A93531 accents, bone-white highlights, wet specular surfaces, subtle film grain, restrained detail, painterly realism with a subtle retro low-res pixel texture, consistent soft key light from upper-left, no text, no UI, no watermark.
```

**负向提示词**

```text
full scene, room, ceiling, wall, floor, table, city, sky, rooftop, people, human figures, demon, character, light cone, volumetric light, strong glow, halo, rain streaks, background scenery, gradient background, cast shadow, text, letters, UI, watermark, border, frame, extra objects.
```

---

## 4. 如果模型还是生成整张环境图

按这个顺序排查：

1. **先移除参考图**。只输入本层正向提示词 + 负向提示词；不要再用总场景图。
2. 把正向提示词缩到只保留“单层对象 + 平背景 + 画法”三部分，删掉任何 “scene / environment / horizon / rooftop gambling” 描述。
3. 强化负向词：`full scene, complete environment, landscape, background scenery, horizon, room, floor, sky, city, table, lamp, extra objects`。
4. 单独道具（赌桌、吊灯）尝试 1:1 方图；全宽图层才用 16:9。
5. 如果工具提供“透明背景 / 抠图 / 背景移除”，在纯色平背景生成后再抠图，不要要求模型一次性画透明 PNG。
6. 图层生成阶段不要追求“完整构图”；位置、缩放、遮挡在 Unity 里拼。

> 图层提示词不是“场景配方”，而是“素材配方”。每张图只负责自己这一层。
