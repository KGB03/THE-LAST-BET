# THE LAST BET

**雨夜天台上的对赌** —— 一个用 Unity 制作的叙事向回合制卡牌对赌游戏。

![THE LAST BET 对赌主界面](docs/screenshot_main_hud.png)

## 项目简介

雨夜的天台上，玩家和恶魔隔桌而坐。双方各有 **9 点生命**，各有一把 **13 发弹匣、其中 4 发实弹** 的左轮。

每回合你会获得行动点、抽技能牌、打出技能牌，然后决定这一枪打向恶魔，还是打向自己。

- 实弹基础造成 **2 点伤害**，会被怀表抵消，也可以被锉刀强化。
- 空弹会让中枪的一方获得 **1 枚筹码**。
- 所以朝自己开枪不一定是坏事，它可能是一次投资。
- 双方都活着但两把弹匣都打空时，本局以平局结束。

游戏包含 **20 幕开场剧情**、完整的卡牌对赌循环、胜利与平局尾声，以及玩家死亡后的重开流程。

## 运行方式

1. 安装 **Unity 2022.3.62f3c1**。
2. 在 Unity Hub 中点击 **Add project from disk**，选择本仓库目录。
3. 打开 `Assets/Scenes/MenuScene.unity`，点击 **Play**。
4. 如果要构建，Build Settings 中的场景顺序为：

```text
MenuScene → StoryScene → SampleScene
```

主对赌场景是 `SampleScene`。主控制脚本是
`Assets/GameManager.cs`；其余运行期脚本位于
`Assets/Settings/Scripts/`。

## 操作

通过屏幕上的 UI 操作：

- 选中一张手牌，然后使用或弃牌；
- 打开兑换面板，用筹码购买卡牌或 AP；
- 点击 **开枪选择**，再选择朝自己或恶魔开枪。

## 目录结构

| 路径 | 内容 |
|---|---|
| `Assets/GameManager*.cs` | `GameManager` 状态机，按职责拆成三个 `partial` 文件 |
| `Assets/Settings/Scripts/` | 运行期脚本：卡牌、弹匣、UI、音频、特效、剧情、结局 |
| `Assets/Scenes/` | MenuScene、StoryScene、SampleScene |
| `Assets/Art/`、`Assets/Audio/`、`Assets/Resources/` | 运行期贴图、音频与资源 |
| `Assets/Shaders/` | 主菜单与对赌画面用到的 2D 水面、雨帘、城市灯光等 Shader |
| `Assets/Editor/` | 开发期编辑器辅助脚本（仅 Editor，不进入构建） |

只要保留 `Assets/`、`Packages/`、`ProjectSettings/` 就可以打开 Unity 工程；`Library/`、`Temp/` 等目录会由 Unity 自动重建。

## 开发说明

- 对赌规则里既有确定约束（例如每把 13 发、4 发实弹，连续 5 回合未出打火机后下一次必出），也有恶魔的规则与概率决策。
- 玩家构建中不包含任何 Editor 脚本。

## 仓库范围

- 仓库只包含打开、运行与构建游戏所需的工程文件和资源；`Library/`、`Temp/`、`Logs/`、`UserSettings/` 和 IDE 生成文件由 [.gitignore](.gitignore) 排除。
- `ArtSource/` 是本地美术工作目录（候选稿、预览、压缩包和旧备份），不参与游戏构建，也不在仓库中。
