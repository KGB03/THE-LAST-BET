# 实弹 / 空弹枪声试听包 v1（已归档）

> 后续根据反馈调整成“实弹更重更有力、空弹统一闷响”的 v2。  
> `Assets/Audio/Game/Duel/Shot/` 现已被 v2 覆盖；本页的 v1 只在 `ArtSource/Audio/ShotVariants_v1/` 保留用于对比，最新说明见 `ShotVariants_v2_README.md`。

来源：现有剧情枪声录音，未使用新生成的枪声素材。

- 实弹底声：`Assets/Audio/Story/SFX/sfx_gunshot_close_03.mp3`
- 空弹底声：`Assets/Audio/Story/SFX/sfx_gunshot_close_02.mp3`
- 空弹机械层：`sfx_gun_click_02.mp3`、`gun_cock_alt.wav`
- 全部输出：48kHz / 16-bit / 双声道 WAV

## 试听

按文件名顺序试听，四条之间留 0.55 秒空隙：

- 实弹四版：`Audition_Live_ABCD.wav`
- 空弹四版：`Audition_Blank_ABCD.wav`
- 波形总览：`ShotVariants_v1_Overview.png`

文件位于：

- `Assets/Audio/Game/Duel/Shot/`
- `ArtSource/Audio/ShotVariants_v1/`

## 实弹四版（峰值约 -1 dBFS）

1. `GunShot_Live_A_Heavy.wav` — 厚重重击：略降速、补 170Hz 低频、短房间反射、轻微过载。1.65s。
2. `GunShot_Live_B_Tight.wav` — 近场脆响：略提速、提亮高频、短促收尾。0.95s。
3. `GunShot_Live_C_Corridor.wav` — 楼道回响：保留中低频，六次左右交替反射，尾音最长。2.25s。
4. `GunShot_Live_D_Smoky.wav` — 低沉烟嗓：降到约 0.905 倍速，低频更重，轻微过载。1.90s。

## 空弹四版（峰值约 -4 ~ -5.5 dBFS，明显比实弹轻）

1. `GunShot_Blank_A_Pop.wav` — 轻脆空响：230Hz 高通去掉轰头，只剩短促 pop，叠一点枪机轻响。0.62s。
2. `GunShot_Blank_B_Action.wav` — 空弹＋枪机动作：pop 后叠缩短的套筒/击锤机械声。0.75s。
3. `GunShot_Blank_C_Dull.wav` — 闷空弹：降速、低中频略厚、4.8kHz 低通、短尾。0.55s。
4. `GunShot_Blank_D_Snap.wav` — 尖短空响：提速 13%、提 4.5kHz 以上、极短反射。0.52s。

## 使用建议（尚未接入对局逻辑）

- 实弹与空弹使用同一个播放音量；依靠文件本身的峰值和音色拉开差别。
- 接入时可以从 A/B/C/D 中随机；若想要更克制的风格，实弹建议 A/B，空弹建议 A/C。
- 生成脚本：`ArtSource/Audio/ShotVariants_v1/make_shot_variants.py`

这次只交付了声音文件与试听文件，没有改 `GameManager.ProcessShot` 的播放逻辑。
