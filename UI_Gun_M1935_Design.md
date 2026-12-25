# THE LAST BET · 枪械 UI 原型：勃朗宁 M1935

> 状态：已采用用户提供的 M1935 生成图，并切好透明底图标；主视觉已改为「枪械图标 + 下方横排 13 颗竖放小弹头，点击展开竖向大 UI」。  
> 对应 UI 设计：`UI_Panel_Design_v1.md`。

## 1. 原型

- **Browning M1935 / Browning Hi-Power / GP-35 / P-35**
- 1935 年定型的经典勃朗宁大威力手枪。
- **13 发双排弹匣**，正好对应游戏现有的 13 格弹匣。
- UI 使用经典 M1935 轮廓，不画成现代战术手枪；不要导轨、红点、补偿器、消音器、加长弹匣或现代握把贴片。
- 不画持枪的手，不做写实照片质感；保持游戏 UI 的 2D 侧视像素插画。

外形参考：[FN High Power — SALW Guide](https://salw-guide.bicc.de/en/weapon/view/3/fn-high-power#1)

## 2. 必须保留的外形特征

| 部位 | UI 画法 |
|---|---|
| 套筒 | 长而圆滑的深蓝黑钢套筒，枪口端圆弧收尾；后部有简洁防滑齿 |
| 枪管 | 枪口处可见小圆形枪管口/套筒前端的环形结构，不要加长枪管 |
| 击锤 | 外露的经典水滴形/ spur 击锤，位于套筒后下方 |
| 照门 | 低矮的固定前后准星；不要放大成现代高低可调照门 |
| 保险 | 后部左侧小片状拇指保险，不画成现代大拨杆 |
| 抛壳窗 | 套筒右侧的抛壳窗，可加一点冷蓝高光 |
| 扳机 | 单动扳机，圆弧扳机护圈，扳机纤细 |
| 握把 | 深胡桃木或深黑木纹的格纹握把片，带一点暖棕反光 |
| 弹匣 | 双排 13 发；底部略露出弹匣底板 |
| 材质 | 旧蓝黑钢 + 骨白磨损高光 + 深木握把；少量旧铜色只做边缘/刻线 |

## 3. UI 中的枪械与弹匣

- **不再要求 AI 画弹匣剖面的枪身。** 枪身保持完整实心；直接使用用户提供的 M1935 图。已去掉白底和水印，得到透明图标 `ArtSource/UI_Panel_v1/Gun_M1935_Icon.png`。
- **HUD 收拢态：** 枪械图标在右中面板上半；下方横向排列 13 颗小弹头图标；第 1 颗（待发）用暖金框、三角箭头和「待激发」标记。
- **展开态：** 点击枪械图标或横向子弹区，背景压暗，中央展开竖向大 UI；13 发按 1–13 从上到下单列显示，状态文字写在每一发旁边。
- 展开层顶部有「你的弹匣 / 对手弹匣」两个页签；窥探时在这里选择未知格。
- 13 格状态图（展开态：行竖向排列，每行子弹横放；未展开态：子弹形状竖放，横向排成一行）：
  - 未知：整发灰色，弹身打浅灰问号 `?`
  - 空弹：白色弹身 + 灰色小圈
  - 实弹：红色弹身 + 黑色骷髅头图标
  - 已打出：纯黑平面弹身（无高光细节）+ 白色横线 `—`
  - 图标右侧保留中文类型：未知灰色、空弹白色、实弹红色、已打出黑色
  - 打火机选格：暖金描边
- 这套方案不需要 AI 单独画玻璃弹匣剖面；13 颗小弹头和竖向大列表由 UI 直接绘制/叠状态。
- 主视觉：`ArtSource/UI_Panel_v1/UI_Panel_Decision_v2.png`
- 展开视觉：`ArtSource/UI_Panel_v1/UI_Panel_Magazine_Expanded_v2.png`
- 四态子弹素材：`ArtSource/UI_Panel_v1/Bullet_9mm_Unknown.png`、`Bullet_9mm_Blank.png`、`Bullet_9mm_Live.png`、`Bullet_9mm_Played.png`

## 4. 建议素材

| 文件 | 内容 | 尺寸建议 |
|---|---|---|
| `ui_gun_idle.png` | 已采用提供图；版本见 `Gun_M1935_Icon.png` | 原图 1536×1536，切图 1383×945 |
| `ui_gun_m1935_silhouette.png` | 可复用的纯剪影/枪身底图 | 600×400 |
| `ui_magazine_glass.png` | 放大透明弹匣 13 位空壳 | 约 260×720 |
| `Bullet_9mm_Unknown.png` | 未知：灰色弹身 + `?` | 572×204 横向素材，显示时缩放 |
| `Bullet_9mm_Blank.png` | 空弹：白色弹身 + 灰圈 | 572×204 横向素材，显示时缩放 |
| `Bullet_9mm_Live.png` | 实弹：红色弹身 + 黑骷髅 | 572×204 横向素材，显示时缩放 |
| `Bullet_9mm_Played.png` | 已打出：纯黑平面 + 白横线 | 572×204 横向素材，显示时缩放 |
| 可选 `ui_gun_fire.png` | 枪口闪光（UI 版） | 与 idle 同画布 |

## 5. 可直接给美术 AI 的提示词

### 5.1 主枪身（实心握把；当前已不再使用剖面版）

> 建议画幅 3:2，单物体居中，透明背景；武器 3/4 侧视容易变形时改成正交侧视。

```text
Game UI weapon sprite of a classic Browning M1935 Hi-Power / FN P-35 pistol, original 1935 pattern, single-action 9mm, exact orthographic side profile, muzzle pointing right, complete solid pistol with magazine inserted, whole pistol visible with margin. Rounded-top blued-steel slide, low fixed iron sights, exposed spur hammer, small rear thumb safety, rounded trigger guard, slim trigger, closed dark walnut checkered grip panels, normal steel magazine base plate at the bottom. Deep blue-black gunmetal, bone-white worn edge highlights, muted warm brown grip, tiny aged-brass accents. Retro 16-bit pixel-art game UI illustration, clean readable silhouette, limited palette, crisp edges. Centered, evenly lit, isolated on a fully transparent background. No hand, no person, no text, no logo, no watermark. No transparent parts, no cutaway, no x-ray, no glass, no exposed magazine, no bullets.
```

### 5.2 独立透明弹匣（可选；当前设计由 UI 直接绘制）

```text
Game UI prop, enlarged transparent 13-round double-stack pistol magazine for a Browning M1935 Hi-Power, vertical orthographic cutaway, empty with 13 unloaded chamber positions. Smoked dark-teal glass body, cool cyan edge highlights, thin worn brass base plate, subtle scratches, soft internal reflections. The 13 positions are clearly readable, arranged in the authentic staggered double-stack shape. Retro 16-bit pixel-art game UI illustration, clean silhouette, limited palette, centered, isolated on a fully transparent background. No bullets, no numbers, no labels, no text, no hand, no person, no watermark.
```

### 5.3 负面提示词

```text
photograph, 3D render, realistic hand, fingers, person, text, letters, numbers, logo, watermark, frame, modern tactical rail, red dot sight, scope, compensator, suppressor, threaded barrel, extended barrel, tactical stock, modern Mk III styling, 1911, Glock, extra barrels, extra grips, distorted silhouette, bullets loaded in magazine, anime, chibi, neon, cyberpunk, blue glow, oversaturated, blurry, low contrast
```

## 6. 注意事项

- 「Browning M1935」是原型名称，UI 上不需要写枪名；若要刻字，只能用极小、不影响识别的旧铜色刻线。
- 现有游戏场景还没有真正接入新版枪械 UI；以上为设计稿。
- 枪口方向默认向右；若后续「对自己开枪」需要翻转，使用镜像状态即可。
- 如果生成器不允许透明底，先用纯色背景出图，再进行抠图；不要让 AI 直接把半透明玻璃画在场景上。
