# JumpProMax

使用 Unity `6000.5.4f1` 的 2D 像素风格横板跳跃游戏。

## 打开项目

Unity 项目位于仓库的 `JumpProMax` 子目录。请在 Unity Hub 中添加并打开：

```text
D:\code\unity\Unity\JumpProMax
```

不要打开外层的 `D:\code\unity\Unity`，外层目录不是实际的 Unity 项目。

首次打开时需要等待 Unity 完成资源和 Package 导入。导入完成后打开
`Assets/Scenes/Start.unity`，点击 Play 运行游戏。

## 场景

Build Settings 中的场景顺序如下：

1. `Assets/Scenes/Start.unity`
2. `Assets/Scenes/Level1.unity`
3. `Assets/Scenes/Level2.unity`
4. `Assets/Scenes/End.unity`

## 核心功能

- 角色系统：包含技能管理、移动、射击和生命等功能。
- 技能系统：包含基础、飞行、冲刺、二段跳、滑铲和攀墙等技能。
- 动画系统：覆盖玩家移动、敌人动作和场景交互。
- 关卡系统：包含开始界面、两个游戏关卡和结束界面。

## 版本说明

项目最初使用 Unity `2022.3.59f1c1` 开发，现已升级到 Unity
`6000.5.4f1`。升级后使用的主要兼容包包括 Cinemachine `2.10.7`、
Timeline `1.8.12` 和 Visual Scripting `1.9.11`。
