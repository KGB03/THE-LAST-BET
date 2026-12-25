# THE LAST BET · 古雅赌场风像素按钮框提示词

> 用途：生成新的游戏 UI 按钮框 / 9-slice 按钮素材。  
> 先只出空框，**不写按钮文字**；`使用`、`开枪选择`、`筹码兑换` 等文字仍由 Unity 叠。

## 1. 风格方向

- 复古 16-bit 硬边像素 UI，不是平滑矢量，不是 3D 浮雕，不是写实金属。
- 古雅老赌场：旧黄铜、磨损酒红珐琅、瓶绿台呢色、胡桃木棕、褪色象牙纸。
- **框内不要填黑**：主按钮用酒红 / 勃艮第珐琅；次按钮用老瓶绿；不使用纯黑底色。
- 有限色阶，约 12–16 色；硬边、阶梯切角、1–2px 细线，不要大块高光。
- 中心区域干净，留给文字；四角可有一点磨损、旧铜钉、细内线，但不要塞满花纹。

## 2. 主按钮提示词（酒红 + 旧黄铜，中文）

```text
一张独立的复古16-bit硬边像素风游戏UI按钮框素材，古雅老赌场风，用于九宫格拉伸；方形96×96像素资产，透明背景。四角是2–3级像素阶梯切角，硬边，无圆角，无抗锯齿。外框是磨旧古黄铜：主轮廓#A77C47，左上高光#D1AD72，右下阴影#5A3C27，外缘2px深棕线；内侧一圈1px旧铜内线，局部有细微磨损、铜绿点和小铆钉。框内不是黑色：中心面填暗酒红/勃艮第珐琅，从#5A2024到#3C171B的有限色阶与细小像素抖动，带极淡旧漆磨损；中心留大片平坦空白，只用于之后叠按钮文字。边框和四角要有清楚的像素台阶与细节，四条直边可平铺/拉伸，中心不要被装饰横穿。不要文字，不要数字，不要图标，不要logo，不要水印，不要人物，不要场景，不要透视，不要厚石刻，不要玻璃反光，不要3D浮雕，不要平滑渐变，不要模糊，不要霓虹，不要现代塑料，不要纯黑填充。有限调色板约12–16色，低饱和、烟熏、克制、旧钱赌场的贵族气。
```

## 3. 次按钮提示词（瓶绿 + 旧黄铜，中文）

```text
与主按钮同款的复古16-bit硬边像素 UI 按钮框，古雅老赌场风，方形96×96像素资产，透明背景，2–3级阶梯切角，磨旧黄铜外框（#8F6C3E、高光#B99560、阴影#4B3625），1px旧铜内线。中心面不要黑色：填褪色瓶绿/旧台呢色 #1E4034 到 #18352C，有限色阶和轻微像素抖动，少量旧漆斑驳。中心大面积平坦留白，边框局部有微小铜绿、磨损和一颗小铜钉。不要文字、数字、图标、水印、logo；不要人物、风景、透视、3D浮雕、厚石刻、玻璃反光、平滑渐变、模糊、霓虹、现代塑料、纯黑填充。
```

## 4. 强调按钮（筹码商店入口，墨绿 + 亮旧金）

```text
一枚更醒目但不刺眼的古雅赌场风像素按钮框，复古16-bit硬边像素 UI，方形96×96透明资产，2–3级阶梯切角。外框为较亮的旧金/黄铜（主色#C49A57，高光#E0BD7D，阴影#6A4A2D），1px内金线，轻微磨损。中心面填深孔雀绿珐琅 #21473D 到 #17382F，或者深酒红 #4E1D22 到 #331418，不要黑色。中心平坦空白留给按钮字；边框可多一点小铜钉和细纹，但仍保持干净、古雅、旧赌场，不做霓虹。不要文字、数字、图标、水印、logo、场景、人物、透视、3D、厚石刻、玻璃光泽、平滑渐变、模糊、现代塑料、纯黑填充。
```

## 5. 状态变化（同一个框，换色/加线，不改造型）

| 状态 | 中心面 | 边框 | 细节 |
|---|---|---|---|
| Normal | 酒红 `#5A2024→#3C171B` 或瓶绿 `#1E4034→#18352C` | 旧黄铜 `#A77C47` | 正常磨损 |
| Hover | 中心提亮一档 | 高光 `#D1AD72`，加一条1px亮金内线 | 不发光、不模糊 |
| Pressed | 中心压暗一档 | 黄铜降为 `#8F6C3E` | 顶部1px内阴影，看起来按下 |
| Disabled | 灰绿/褪色橄榄，低饱和 | 暗铜 `#6B5A44` | 细节减弱，仍不是纯黑 |
| Selected | 中心略亮 | 亮金外线 + 底部小金色横标 | 只能是小硬边亮线，不要大光晕 |

> 每个状态最好单独生成或从同一个底框换色；一次生成四张拼图容易让四角像素细节跑偏。

## 6. 英文主提示词

```text
A single isolated retro 16-bit hard-edge pixel-art game UI button frame, antique old-money casino style, designed as a square 96×96 transparent 9-slice asset. Stepped 2–3 level pixel-cut corners, crisp hard edges, no rounded corners, no anti-aliasing. Outer frame: worn antique brass #A77C47 with highlights #D1AD72 and shadows #5A3C27, a 2px dark-brown outer edge, a thin 1px aged-brass inner line, tiny chips, a little verdigris and small brass rivets. The inner face is NOT black: fill it with aged oxblood / burgundy enamel from #5A2024 to #3C171B using limited colour steps and subtle pixel dithering, with very light chipped-paint wear. Keep a large flat blank centre for Unity text overlay. Crisp, detailed pixel steps around the corners and straight edges; the straight edges and centre must be clean enough for 9-slice stretching; no ornaments crossing the centre. No text, no numbers, no icons, no logo, no watermark, no people, no scenery, no perspective, no heavy stone frame, no glass reflection, no 3D relief, no smooth gradient, no blur, no neon, no modern plastic, no pure black fill. Limited palette of about 12–16 colours, desaturated, smoky, restrained, old-money casino elegance.
```

## 7. 负向提示词

```text
text, title, Chinese characters, English letters, numbers, icons, logo, watermark, pure black fill, black center, #000000 background, black panel, neon, cyberpunk, saturated green, bright red, plastic button, glossy glass, photographic metal, 3D render, embossed bevel, thick stone frame, marble, ornate fantasy scrollwork, gemstones, smooth gradient, anti-aliasing, blur, glow, halo, lens flare, drop shadow, people, hand, scene, perspective, multiple buttons in one image, huge gold blob, cluttered noise, random pixels, illegible texture
```

## 8. 使用提示

- 先只生成**普通态主按钮**；确认 2–3 级阶梯角、黄铜线、酒红中心、中心留白都正确，再做瓶绿次按钮和状态色。
- 生成尺寸建议原生 96×96 或 128×128；若工具输出更大，用最近邻整数倍缩放，不要用双线性。
- 检查：中心是否被填成黑色；四角是否有像素阶梯；边线是否是1–2px；中心是否足够空；细节是否只在边框。
- 文字与图标由 Unity 叠；按钮框本身不要带任何字。

