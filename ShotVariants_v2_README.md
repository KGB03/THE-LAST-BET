# 实弹 / 空弹枪声 v2：更有力 + 更闷

## 最终选定（已接进对局）

- 实弹最终版：v2 的 B（Tight）再压响 → `GunShot_Live_B_Tight_Final.wav`，1.15s，峰值 -0.1 dBFS，RMS 0.326。
- 空弹最终版：v2 的 B（Action）纯增益拉到 -0.5 dBFS（保留 1.7kHz 低通闷响）→ `GunShot_Blank_B_Action_Final.wav`，0.68s，RMS 0.176。
- 播放入口：`GameManager.ProcessShot()` 在 `mag.Fire()` 后调用 `shotAudio.PlayShot(isLive)`；实弹/空弹均 1.0 播放。
- 枪声响起时 `DuelMusicController.DuckForShot()` 会把 BGM/雨声/心跳压到 22%，保持 0.32s 后再用 0.55s 恢复，确保枪声盖过配乐。
- 枪声 RMS（实弹 -9.7 dBFS / 空弹 -15.1 dBFS）高于耳鸣；耳鸣音量后来进一步降到 0.30，避免过吵。耳鸣只在玩家被开枪命中时触发，朝对手开枪不再触发。

这一版按反馈调整方向：

- **实弹要重击，还要更有力**：整体降速、低频更厚、用软削波把瞬态压得更密，峰值抬到 -0.5 ~ -0.8 dBFS；四版 RMS 都比 v1 提高约 3~5.5 dB。
- **空弹改为闷响**：全部降速、低通（1.25k ~ 2.6kHz）、去掉脆裂高频；枪机层也一起闷住。峰值 -5 ~ -6 dBFS。

来源仍然是现有剧情录音，没有新造枪声：

- 实弹底声：`sfx_gunshot_close_03.mp3`
- 空弹底声：`sfx_gunshot_close_02.mp3`
- 空弹机械层：`sfx_gun_click_02.mp3`、`gun_cock_alt.wav`
- 全部：48kHz / 16-bit / 双声道 WAV

## 试听

- 实弹四版：`ArtSource/Audio/ShotVariants_v2/Audition_Live_ABCD.wav`
- 空弹四版：`ArtSource/Audio/ShotVariants_v2/Audition_Blank_ABCD.wav`
- 波形总览：`ArtSource/Audio/ShotVariants_v2/ShotVariants_v2_Overview.png`

最新文件已同步覆盖到：`Assets/Audio/Game/Duel/Shot/`

## 实弹（v2）

1. `GunShot_Live_A_Heavy.wav` — 重击：1.95s，低频更厚，短房间反射。
2. `GunShot_Live_B_Tight.wav` — 近场重拳：1.15s，最密的瞬态/中低频，仍保持短促。
3. `GunShot_Live_C_Corridor.wav` — 重击长廊：2.45s，六次左右交替反射，尾音最长。
4. `GunShot_Live_D_Smoky.wav` — 重炮：2.10s，最低、最重、轻过载、老枪烟嗓。

## 空弹（v2，全部闷响）

1. `GunShot_Blank_A_Pop.wav` — 0.55s，2.1kHz 低通。
2. `GunShot_Blank_B_Action.wav` — 0.68s，1.7kHz 低通 + 闷住的枪机动作。
3. `GunShot_Blank_C_Dull.wav` — 0.52s，1.25kHz 低通，最闷。
4. `GunShot_Blank_D_Snap.wav` — 0.46s，2.6kHz 低通，短促闷响。

## 说明

- v1 文件归档保留在 `ArtSource/Audio/ShotVariants_v1/`，可对比。
- 生成脚本：`ArtSource/Audio/ShotVariants_v2/make_shot_variants_v2.py`
- 最终响度脚本：`ArtSource/Audio/ShotVariants_v2/make_final_loud_round2.py`
- 已接入 `GameManager.ProcessShot` 的播放逻辑；`Assets/Audio/Game/Duel/Shot/` 里已是最新版。
