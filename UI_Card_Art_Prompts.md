# THE LAST BET · 六张技能牌 · 黑色电影版美术提示词（旧版，已停用）

> 2026-12-20：用户要求卡牌插画与牌框整体回到剧情漫画的硬边像素风，旧版“油画/雕版/石刻框”方向已作废。  
> **不要再从本文件复制卡牌提示词。** 请用 `UI_Card_Art_Prompts_v2_Pixel.md`。

> 当前手牌方向：**黑色电影版**。卡牌约 3:4（UI 为 164×212），建议生成 768×1024 或 1024×1365 后缩放到 164×212。  
> **不要让 AI 画中文、英文、数字**：只生成卡框、插画和留白区，标题与效果文字在 Unity 里叠。  
> 暗色卡面请使用骨白/冷白文字；若仍要原来的浅纸卡，只把卡面描述改为「冷灰旧纸、旧墨字」，画面主题和构图不变。

## 1. 黑色电影卡牌的总体设计

- 主色从「暖旧纸」改为「**黑 / 墨蓝**」：约 70% 黑与墨蓝，20% 冷灰与骨白，10% 以内是每张牌自己的一个强调色。
- 卡面保留旧纸纹理，但不再是亮米色；像一张放在雨夜赌桌上、被压暗的旧塔罗牌。
- 高反差：重黑阴影、冷钢蓝轮廓光、骨白线稿；旧铜只做很小的高光或边角。
- 每张牌只有一个强调色：
  - 打火机：橙黄火苗
  - 怀表：冷青玻璃反光
  - 锉刀：红橙火星
  - 零钱：旧铜币暖光
  - 契约：血红蜡封 + 暗紫丝带
  - 苹果：暗红苹果 + 骨白果肉
- 统一留白：顶部标题栏、底部效果栏都留空，由 UI 叠字。

## 2. 六张完整卡牌的共用模板

把 `[主体描述]` 和 `[强调色]` 换成第 3 节的对应内容。

```text
Vertical 3:4 game UI tarot skill card, THE LAST BET, high-contrast film noir. Near-black and ink-blue card face with aged cool-gray paper grain showing through, a thin worn cold steel-blue border, deep black cast shadows, low-key chiaroscuro lighting, faint cold cyan rim light, bone-white ink linework, desaturated palette, subtle rain stains and worn edges. Keep a blank title strip at the top and a blank effect strip at the bottom. Central illustration: [主体描述]. The only saturated accent is [强调色]. Retro 16-bit pixel-art illustration mixed with an old noir engraving, bold readable silhouette, flat front view, no perspective. No text, no letters, no numbers, no logo, no watermark, no hand, no person, no photorealism, no 3D, no bright cream paper, no neon, no cyberpunk.
```

## 3. 六张牌各自的 `[主体描述]` / `[强调色]`

| 卡 | `[主体描述]` | `[强调色]` |
|---|---|---|
| 打火机 Peek | a classic Zippo flip-top lighter, brushed steel rectangular case, open hinged lid, exposed chimney and wick, worn edge scratches | a small amber-orange flame |
| 怀表 Shield | an antique brass pocket watch, lid open, chain hanging, a plain shield-shaped protective emblem engraved beside the watch face | a small cold cyan glass glint |
| 锉刀 Pressure | a worn steel hand file with diagonal teeth, a brass bullet tip beside it with fresh scratch marks | a few tiny orange-red sparks |
| 零钱 Pawn | a small pile of tarnished brass coins with one coin leaning upright, one worn casino chip behind them | a muted warm brass highlight |
| 契约 Suppress | a folded aged contract paper with blank lines and torn edges, red wax seal, dark violet ribbon and a small black chain motif | a small blood-red wax seal and dark violet ribbon |
| 苹果 Apple | a dark red apple with a bite taken out, pale exposed flesh and one dark seed, a faint ring hovering around it | deep red skin and a faint amber ring |

## 4. 六个手牌图标（透明底，1:1）

图标直接用同一套黑色电影语言：**近黑/墨蓝剪影 + 骨白线稿 + 冷钢蓝轮廓光 + 一个很小的强调色**。透明底，方便叠到卡牌中央。

共用后缀：

```text
Square 1:1 game UI item icon, transparent background, high-contrast film noir, retro 16-bit pixel art, single [主体], near-black ink-blue silhouette with bone-white linework, cold steel-blue rim light, deep black shadows, one tiny accent of [强调色], low-saturation palette, bold readable silhouette, centered, isolated. No card, no frame, no text, no letters, no numbers, no logo, no watermark, no hand, no person, no photorealism, no 3D, no neon, no cyberpunk.
```

六个 `[主体]`：

1. **打火机 Peek**：`classic Zippo flip-top lighter, brushed steel rectangular case, open hinged lid, exposed chimney and wick` / 强调色：`a small amber-orange flame`
2. **怀表 Shield**：`antique brass pocket watch, lid open, chain hanging, plain shield emblem` / 强调色：`a small cold cyan glass glint`
3. **锉刀 Pressure**：`worn steel hand file with diagonal teeth, a brass bullet tip with fresh scratch marks` / 强调色：`a few tiny orange-red sparks`
4. **零钱 Pawn**：`small pile of tarnished brass coins, one leaning upright, one worn casino chip` / 强调色：`a muted warm brass highlight`
5. **契约 Suppress**：`folded aged contract paper with blank lines, torn edges, red wax seal, dark violet ribbon and a small black chain` / 强调色：`blood red and dark violet`
6. **苹果 Apple**：`dark red apple with a bite taken out, pale exposed flesh, one dark seed, faint ring` / 强调色：`deep red and a faint amber ring`

## 5. 一次性做全部六张时的批量提示词

让 AI 一次生成 3×2 的六卡拼版时，可用这段。出图后按等分格裁成六张，再在 Unity 叠标题和效果字。

```text
A 3x2 grid sprite sheet of six vertical 3:4 film-noir tarot game cards, THE LAST BET. All six share the same near-black and ink-blue card frame, worn cold steel-blue border, cool-gray paper grain, heavy black shadows, cold cyan rim light, bone-white ink linework and a bottom blank effect strip. Top row, left to right: classic Zippo lighter with amber flame; antique brass pocket watch with shield emblem and cyan glint; steel file with brass bullet and red-orange sparks. Bottom row, left to right: tarnished brass coins and chip; aged contract with red wax seal and dark violet ribbon; dark red bitten apple with faint amber ring. Each card has a blank top title strip and blank bottom effect strip. High-contrast film noir, low-key chiaroscuro, retro 16-bit pixel-art and old noir engraving, flat straight-on view, no perspective, uniform lighting, narrow black gaps between cards. No text, no letters, no numbers, no logo, no watermark, no hand, no person, no bright cream paper, no neon, no cyberpunk.
```

> 一次出六张容易出现风格摇摆；若需要每张都一样稳，最好用第 2 节模板单独生成六张，这样每张都能重抽。

## 6. 负面提示词

```text
text, Chinese characters, English letters, numbers, logos, watermark, signature, hand, person, photo, photorealistic, 3D render, bright cream paper, warm beige paper, warm brown border, bright blue, saturated neon, cyberpunk, glossy plastic, multiple cards in one cell, cluttered background, blurry, low contrast, perspective, extra objects, extra barrels, modern tactical rail, red dot sight, brand wordmark
```

## 7. 可选：牌背

```text
Vertical 3:4 tarot card back, THE LAST BET, near-black and ink-blue film-noir leather and paper, thin cold steel-blue embossed border, one small central aged-brass emblem combining a die and a bullet silhouette, worn corners, rain stains, low-key chiaroscuro, fine film grain, retro 16-bit pixel-art feel. No text, no letters, no numbers, no logo, no watermark, no person, no hand, no 3D, no photo, no neon.
```

## 8. 在 Unity 里叠加的文字

暗色卡面使用骨白/冷白文字，选中态用暖铜描边和轻微上浮，不要再让 AI 画「选中版」。

| 卡牌 | 标题 | 效果字 |
|---|---|---|
| Peek | 打火机 | 看一格 |
| Shield | 怀表 | 抵消1点伤害（可叠加，对手下次开枪后失效） |
| Pressure | 锉刀 | 本回合伤害 +1 |
| Pawn | 零钱 | +1 筹码 |
| Suppress | 契约 | 强制对手下次朝向自己开枪 |
| Apple | 苹果 | 1 AP 换 1 AP |
