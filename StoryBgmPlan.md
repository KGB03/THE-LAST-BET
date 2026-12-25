# 剧情 BGM 需求与本地 ACE-Step 变体计划

> 目标：用本地 ACE-Step 1.5（2B turbo）为剧情制作克制、稳定、无 vocals、无 SFX 的 BGM 变体；不再使用之前偏“诡异”的磁带抖动处理。
> 现有 Suno 的 2:58 版本整首保留，作为后期悲挽主题，不做裁剪。
> 2026-12-18 更新：`W_past`、`W_past_low` 已替换为由主菜单中段 60–135 秒衍生出的分层版（72 BPM、3/4、D 小调），`W_past_low` 由同一分层编曲低通压暗得到；`W_tension` 保留原版。回忆段内部现在同拍号、同速度、同调性，进入紧张段时保留原版的节奏抬升。

## 一、需要的 BGM 类型

| 类型 | 输出名 | 气质 / 用途 | 目标长度 | 当前状态 |
|---|---|---|---|---|
| 回忆·轻 | `W_past` | 前期雨夜回忆，孤独、克制、易碎；第 1–4、7 幕 | 60–90s | 已替换为分层版；75 秒，-17.0 LUFS |
| 回忆·低 | `W_past_low` | 更远、更低的回忆底乐；第 5、6、9、11、12 幕 | 60–90s | 已替换为分层版的低通压暗版；75 秒，-18.1 LUFS |
| 家庭·暖 | `W_warm` | 第 15 幕前半，家庭、灯、普通日子 | 60–90s | 已有旧合成版；本地可补做 |
| 紧张·伏击 | `W_tension` | 第 10–13 幕附近的伏击、对峙、高潮；要有压迫感但不是动作片 | 45–60s | 缺失，优先补做 |
| 恶魔·近 | `W_demon` | 第 15 幕末尾、第 16–18 幕，收账、危险、优雅 | 60–90s | 已有旧合成版；本地可补做 |
| 恶魔·远 | `W_demon_far` | 第 19–20 幕，楼顶、终局、宿命感 | 60–90s | 已有旧合成版；本地可补做 |
| 悲挽·完整 | `W_past_elegy` | 后期完整悲挽主题；整首 2:58 保留，不裁前段、不拆高潮 | 2:58 | 已有 Suno 版本，优先保留 |
| 低频/心跳 drone | `D_low` / `D_air` / `D_heart` / `D_rise` | 黑幕、压迫、空屋、气息、心跳、过门 | 60s / 7s | 继续用之前版本，不重做 |

暂不需要：`W_gram`、`W_contract` 单独新曲（当前转场由 `W_warm` 页面切 `W_demon` 完成）。

## 二、逐幕 BGM 映射

| 幕 | 当前 BGM | 备注 / 目标 |
|---|---|---|
| 第 1 幕 雨夜 | `W_past` 极低 | 前 1.5 秒静音后与雨声一起淡入；可换成更稳定的本地变体 |
| 第 2 幕 故事 | `W_past` 低 | 承接第 1 幕 |
| 第 3 幕 我们 | `W_past` | 回忆主题正常音量 |
| 第 4 幕 分歧 | `W_past` | 同上 |
| 第 5 幕 失控 | `W_past_low` | 火焰环境音优先；BGM 压暗 |
| 第 6 幕 心里话 | `W_past_low` + `D_heart` | 黑幕连续感 |
| 第 7 幕 码头 | `W_past` | 雾号环境音叠加 |
| 第 8 幕 决定 | `D_low` | 低频压迫 |
| 第 9 幕 电话 | `W_past_low` | 电话音效为主 |
| 第 10 幕 伏击 | 暂无 BGM | 枪声/电话/日光灯为主；本地 `W_tension` 可考虑放这里或第 12 幕 |
| 第 11 幕 岸边 | `W_past_low` | 雨声、警笛 |
| 第 12 幕 身后 | `W_past_low` + `D_heart` | 枪口对峙 |
| 第 13 幕 对话 | `D_low` + `D_heart` | 对白为主，BGM 必须是底噪 |
| 第 14 幕 枪响 | 无 BGM | 特殊 5.5s 淡黑；不要加配乐抢枪声 |
| 第 15 幕 后来 | `W_warm` → 最后一段切 `W_demon` | 家庭温暖转恶魔契约 |
| 第 16 幕 恶魔 | `W_demon` | — |
| 第 17 幕 空屋 | `W_demon` | 风声环境音优先 |
| 第 18 幕 纸条 | `W_demon` | 纸张音效 |
| 第 19 幕 楼顶 | `W_demon_far` | 雨棚环境音 |
| 第 20 幕 入局 | `W_demon_far` | 终局；2:58 悲挽完整版也可留在这里/后期 |

## 三、本地 ACE-Step 生成设置

- 模型：`acestep-v15-turbo`（2B）+ `acestep-5Hz-lm-0.6B`
- 设备：RTX 5060 Laptop 8GB；自动 CPU offload + INT8；batch = 1
- 纯器乐：开；不允许人声、歌词、合唱、念白
- 参考音频：`D:\dsh\W_past_ref.mp3`（Isolation Waltz 第 15–90 秒）；优先用参考音频/Remix 模式保留动机
- 目标：同一首华尔兹的延续，不另起旋律；稳定速度；不要磁带抖动、倒放、突变调
- 输出：先出 2–3 个候选，保留最贴近原曲、又符合剧情气质的版本
- 采样：D 小调；华尔兹类 72 BPM、3/4（Demon 可 60–66 BPM）；Tension 用 90–96 BPM、4/4

## 四、按类型的本地提示词

### W_past

```text
Instrumental slow noir waltz, 72 BPM, D minor, 3/4. Same bittersweet waltz motif as the reference. Solo upright piano, soft muted cello, sparse violin, warm low strings. Intimate, rain-soaked memory, restrained melancholy with a trace of fragile hope. No vocals, no drums, no tape wobble, no reverse, no sound effects. 60-90 seconds, loop-friendly, steady tempo, no dramatic ending.
```

### W_past_low

```text
Instrumental low-register variation of the same slow minor-key waltz, 60 BPM. Sparse piano fragments, muted cello, low string bed, little high end, distant and hollow. Quiet background score, not a foreground melody. Restrained, lonely, memory fading underwater. No vocals, no drums, no tape wobble, no reverse, no sound effects. 60-90 seconds, loop-friendly.
```

### W_warm

```text
Instrumental slow waltz, 74 BPM, 3/4, same motif reharmonized warmer. Felt piano, warm string quartet, soft upright bass. Domestic, tender, fragile, slightly bittersweet. No drums, no vocals, no tape wobble, no sound effects. 60-90 seconds, loop-friendly, no big ending.
```

### W_tension

```text
Instrumental cinematic noir suspense, 96 BPM, 4/4. Low heartbeat-like pulse, staccato low strings, tremolo violas, restrained low brass, piano ostinato fragments. Slowly rising tension, controlled and elegant, like a rain-soaked ambush. No heavy action drums, no EDM, no choir, no vocals, no tape wobble, no reverse, no sound effects. 45-60 seconds, loop-friendly, no huge final bombast.
```

### W_demon

```text
Dark instrumental noir waltz, 60-66 BPM, same waltz motif in low register. Muted upright piano, low cello, contrabass, sparse viola, very soft sub pulse every bar. Elegant, guilty, predatory, heavy with fate. Restrained and human, not a horror soundtrack; no choir, no shrieking strings, no over-the-top stings. No vocals, no tape wobble, no reverse, no sound effects. 60-90 seconds, loop-friendly.
```

### W_demon_far

```text
Instrumental final-act cue, 54 BPM. The same demon waltz heard from a great distance: low strings, piano fragments, deep sub bass, wide dark space. Minimal, inevitable, exhausted, quietly terrifying. No choir, no drums, no vocals, no tape wobble, no reverse, no sound effects. 60-90 seconds, loop-friendly.
```

## 五、生成后的验收

1. 是否保留 Isolation Waltz 的华尔兹动机，而不是变成另一首曲子；
2. 是否纯器乐、无 vocals、无雨声/枪声/电话等 SFX；
3. 速度是否稳定，无磁带抖动、倒放、突然降调；
4. 循环处是否自然，是否容易截成 60–90s；
5. 与当前按幕音乐相比，是否更克制、更有情感，而不是更“诡异”。

## 六、建议顺序

1. `W_tension`：补当前空档；
2. `W_past` / `W_past_low`：替换前期旧合成版；
3. `W_demon` / `W_demon_far`：补强后段；
4. `W_warm`：最后替换；
5. `W_past_elegy`：保留 Suno 的 2:58 完整版，不改；
6. `D_*`、音效：维持现状。
