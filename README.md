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

## 操作方式

- `A` / `D` 或方向键：水平移动。
- `Space` 或 `C`：跳跃。
- `Tab`：打开或关闭技能界面，界面打开时游戏暂停。
- `Esc`：打开或关闭暂停菜单。
- `Left Shift`：使用已解锁的冲刺技能。
- 鼠标左键：使用已解锁的射击技能。

## 角色配置

角色移动、跳跃、冲刺和爬墙等基础参数位于：

```text
JumpProMax/Assets/Scripts/Player/PlayerConfig.asset
```

运行时技能只修改角色实例的临时物理参数，不会修改共享的
`PlayerConfig.asset`。技能面板中的开关会同步实际技能解锁状态。

Level1 中保留了一套未启用的旧 `HeroControl` 原型，当前两个正式关卡均使用
`PlayerMovement`，维护角色逻辑时应以 `PlayerMovement` 为准。

雷达图当前仅用于展示数据，尚未建立攻击、防御、体力等完整角色属性模型，
因此雷达图数值不会修改实际战斗和移动参数。

## 版本说明

项目最初使用 Unity `2022.3.59f1c1` 开发，现已升级到 Unity
`6000.5.4f1`。升级后使用的主要兼容包包括 Cinemachine `2.10.7` 和
Timeline `1.8.12`。

项目已使用 Unity `6000.5.4f1` 执行批处理导入和脚本编译验证。
