# THE LAST BET · 六张技能牌像素风重做提示词 v2

> 状态：2026-12-20 按用户反馈重写。旧的 `UI_Card_Art_Prompts.md`（偏厚涂 / 黑菲林雕版 / 石刻框）不再使用。  
> 目标：**卡牌插画和牌框都回到《THE LAST BET》剧情漫画的复古 16-bit 硬边像素黑色电影风格。**
>
> 重要：**不要让生图模型写任何标题、效果、字母或数字**。标题和效果字继续在 Unity 里叠；生图只出牌框、留白栏和中央插画。

## 1. 这次必须改掉的旧样式

- 不要老版的厚银灰石刻框、浮雕金属边、圆角、石头纹理。
- 不要黑色电影油画、雕版、真人电影概念画、厚涂笔触、3D 渲染、写实金属反光。
- 不要平滑渐变、柔和噪点、景深、镜头光晕、模糊、抗锯齿。
- 不要旧牌那种满屏复杂纹理；改成有限色阶、硬边大像素块、清楚易读的轮廓。
- 不要旧牌框的厚重高光；改成和游戏 HUD 一套的细线阶梯切角像素牌框。
- 卡面不要雨、云、灯、玻璃反光里的场景；雨和灯光由游戏后期层处理。

## 2. 统一牌面模板（英文，推荐直接复制）

```text
One single vertical game skill card, THE LAST BET, 164:221 portrait aspect ratio, designed on a 164×221 pixel grid (if output is larger, upscale only by an integer nearest-neighbour factor and keep hard pixel edges). Retro 16-bit hard-edge pixel-art graphic novel, same visual world as THE LAST BET story comics. Flat limited palette, about 16-20 colours, crisp stepped pixel edges, no anti-aliasing, no smooth gradients, no painterly brushwork, no 3D render, no photorealistic lighting, no deep shadows with soft blur, no film grain, no noisy stone texture. Cold low-key noir palette: near-black #02040A, deep navy #06101B, dark blue-gray #12202F, muted steel #3E6A86 and #7A94AC, ice-blue highlights #C8D8E8, bone-white #E6DED0; one tiny accent colour only.
Card UI style: a flat dark-navy card with a thin 2px cold-steel pixel outline, small stepped pixel-cut corners, one thin 1px inner frame line. Top: an EMPTY blank title strip occupying about 12% of the card height, outlined with a 1px cold-steel line. Bottom: an EMPTY blank effect strip occupying about 14% of the card height, outlined with a 1px cold-steel line. Middle: one square-ish illustration window with a dark navy-black flat background and a 1px cold-steel inner border. No text, no letters, no numbers, no title, no effect text inside any strip. Do not draw an ornate tarot frame, thick stone border, embossed metal frame, marble texture, leaf ornament, gemstones or fantasy scrollwork.
Central illustration: [主体描述]. The object is the only clear focal point, centred in the window, simplified into big readable pixel shapes with a bold silhouette. Use mostly cold navy, steel blue, ice blue and bone-white; limit the accent colour to [强调色] and to less than 10% of the image. Flat front view or slight three-quarter view, no scenery, no human hands, no character, no rain drops, no clouds, no lamps, no readable text. Same restrained, quiet, fatalistic cold-blue mood as the THE LAST BET story comic.
```

### 中文版统一模板

```text
一张竖直游戏技能牌，《THE LAST BET》，宽高比 164:221，按 164×221 像素网格设计（若输出更大，只能用最近邻整数倍放大，保留硬像素边）。复古 16-bit 硬边像素漫画，画风与《THE LAST BET》剧情漫画同一世界。有限色阶，约 16–20 色，像素边清晰，无抗锯齿，无平滑渐变，无厚涂笔触，无 3D 渲染，无写实光追，无柔焦景深，无胶片颗粒，无噪点石纹。
牌面样式：平坦的深夜蓝卡面，2px 冷钢蓝像素细边框，小尺寸阶梯切角，一条 1px 内框线。顶部留一块空白标题栏，约占牌高 12%，1px 冷钢线描边；底部留一块空白效果栏，约占牌高 14%，同样 1px 冷钢线描边。中间是方形插画窗，窗内纯深夜蓝黑，1px 冷钢内边。上下栏必须完全空白，不写标题、效果、字母、数字。不要花哨塔罗框、厚石刻框、浮雕金属边、石头纹理、藤蔓花纹、宝石或奇幻卷草。
中央插画：[主体描述]。物体是唯一焦点，居中，简化为清晰的大像素块和强轮廓；以深蓝、钢蓝、冰蓝和骨白为主；只允许 [强调色] 作为不超过画面 10% 的极小点缀。正面或轻微三分之二角度，不画场景、人手、人物、雨滴、云、灯具或可读文字。整体保持冷、静、克制、宿命感，和《THE LAST BET》剧情漫画完全一致。
```

`[强调色]` 只能是表里给的那一个；不要把火苗、铜光或红色铺满画面。

## 3. 六张牌的主体和强调色

| 卡牌 | `[主体描述]` | `[强调色]` |
|---|---|---|
| 打火机 Peek | a classic Zippo flip-top lighter, brushed old steel rectangular case, lid hinged open, exposed chimney and wick, simplified pixel-art silhouette | a tiny pale amber-white flame |
| 怀表 Shield | an old brass pocket watch, lid open, short chain, a plain shield-shaped protective emblem engraved beside the dial, clear hard pixel dial marks | a small cold cyan glass glint |
| 锉刀 Pressure | a worn steel hand file with diagonal teeth and a brass bullet tip resting beside its scratched edge, simple diagonal composition | a few tiny ice-blue sparks |
| 零钱 Pawn | a small short stack of tarnished brass coins, one coin leaning upright, one worn plain chip behind them | a muted old-brass highlight |
| 契约 Suppress | a folded aged contract paper with blank ruled lines and torn edges, a blood-red wax seal, dark violet ribbon, one small black chain, no legible writing | a small blood-red wax seal and muted violet ribbon |
| 苹果 Apple | one dark red apple with a clean bite taken out, pale exposed flesh and one dark seed, a faint thin pixel ring hovering around it | deep red skin and a faint cold cyan ring (never orange) |

> 符号和物体要一眼认得出。不要为了“细节”塞入大量碎像素；16-bit 像素画优先保证轮廓和色块。

## 4. 统一负向提示词

```text
text, title, effect text, Chinese characters, English letters, numbers, logo, watermark, signature, tarot, tarot number, ornate border, thick stone frame, marble frame, embossed silver frame, metal relief frame, fantasy scrollwork, gemstones, rough stone texture, brushes, painterly, oil painting, engraving, etching, glossy metal, photorealistic, photo, 3D render, CGI, soft shading, smooth gradient, ambient occlusion, blur, depth of field, bloom, lens flare, anti-aliasing, film grain, heavy noise, dusty texture, rainy background, rain drops, clouds, lamp, window light, neon, warm orange glow, extra objects, hands, person, face, multiple cards in one image, modern plastic, bright beige paper, saturated red
```

中文负向：

```text
文字、标题、效果文字、汉字、字母、数字、logo、水印、签名、塔罗、塔罗编号、花哨边框、厚石刻框、大理石框、银浮雕框、金属浮雕框、奇幻卷草、宝石、粗糙石纹、厚涂笔触、油画、版画、雕版、光滑金属、写实照片、3D 渲染、三维、柔光、平滑渐变、环境光遮蔽、模糊、景深、光晕、镜头光晕、抗锯齿、胶片颗粒、重噪点、灰尘纹理、雨景、雨滴、云、灯、窗光、霓虹、暖橙光、多余物件、人手、人物、人脸、同一张图里多张卡、现代塑料、亮米色纸、饱和红
```

## 5. 一次生成 3×2 六卡拼版（可选）

如果工具一次只能出一张图，可以让它生成六卡拼版，但每张都留空且共用同一牌框：

```text
A 3×2 sheet of six vertical THE LAST BET skill cards in one consistent retro 16-bit hard-edge pixel-art style, each card 164:221, flat cold navy palette, thin 2px cold-steel stepped pixel border, blank empty top title strip and blank empty bottom effect strip, flat dark illustration window. Six illustrations in reading order: a steel flip-top lighter with a tiny pale amber flame; an open brass pocket watch with plain shield emblem and cold cyan glint; a steel file with a brass bullet tip and tiny ice-blue sparks; a short stack of brass coins with one upright coin and one plain chip; an aged contract with red wax seal, dark violet ribbon and small black chain; a dark red bitten apple with a faint cold cyan ring. Same scale, same frame, same palette, same flat pixel treatment, narrow dark gaps between cards. No text, no letters, no numbers, no logos, no watermarks, no thick stone border, no painterly rendering, no photos, no 3D, no smooth gradients, no anti-aliasing, no clouds, no rain, no lamps.
```

## 6. 出图设置和验收

- 宽高比锁定 **164:221**；若工具只能出近似比例，生成后裁到 164:221。
- 推荐直接生成 164×221，或生成 328×442 / 656×884 的最近邻整数倍版本；不要用双线性或三线性缩放。
- 标题栏、效果栏必须完全空白，**不要生图文字**；Unity 再叠字。
- 先单独测一张（比如怀表）；确认硬边像素、冷色、细框、空白栏都稳了，再用同一套模板 / seed 出其余五张。
- 出图后缩到 164×221 时检查：轮廓清晰、像素块干净、没有模糊、没有平滑渐变、没有厚石框、没有文字。

