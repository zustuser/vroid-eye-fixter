# VRoid Eye Fixter

[English](README.md) | [日本語](README.ja.md) | **简体中文** | [한국어](README.ko.md)

一个 Unity 编辑器工具，**用于防止在 VRChat 中播放 MMD 等动画时模型眼睛乱转的问题。**

当 MMD 世界等动画直接驱动眼睛骨骼时，眼睛可能会向上或向侧面翻转，露出眼白。VRoid Eye Fixter 把"VRChat 想让眼睛看的方向"和"动画能碰到的眼睛骨骼"分开，在保留视线跟随（Eye Look）的同时，让眼睛不再乱转。

## 原理
对左右两个眼睛骨骼分别执行：
1. 在眼睛骨骼的父对象（通常是头部）下创建空对象 `Eye_L_fix` / `Eye_R_fix`。位置与眼睛相同，旋转为 0。
2. 给眼睛骨骼添加 Unity 的 **Rotation Constraint**，只以 fix 对象作为源。Weight 1，Rest/Offset 为 0，X/Y/Z，启用并锁定。
3. 把 **VRC Avatar Descriptor → Eye Look → Left/Right Eye Bone** 设为 fix 对象。

这样 VRChat 的 Eye Look 旋转的是 fix 对象，真正的眼睛骨骼只通过 Constraint 跟随 fix。试图直接移动眼睛骨骼的动画会被 Constraint 覆盖。

## 环境要求
- Unity 2022.3（VRChat 当前使用的版本）
- VRChat SDK – Avatars 3.5.0 及以上
- Humanoid 模型。VRoid 模型（`J_Adj_L_FaceEye` / `J_Adj_R_FaceEye`）可直接使用；其他模型可以手动指定眼睛骨骼。

## 安装
**Unity Package Manager（git URL）**
1. `Window → Package Manager → + → Add package from git URL...`
2. 输入 `https://github.com/zustuser/vroid-eye-fixter.git`

**手动**
下载本仓库，放到项目的 `Packages/com.zustuser.vroid-eye-fixter/`。

## 使用方法
1. 打开 `Tools → VRoid Eye Fixter`。如果在 Hierarchy 中选中了模型，会自动填入。
2. 眼睛骨骼会按以下顺序自动查找，也可以手动指定：
   - Humanoid 的 `LeftEye` / `RightEye`
   - Avatar Descriptor 中当前设置的眼睛骨骼
   - VRoid 骨骼名称
3. 点击 **应用**。按一次 Ctrl+Z 即可全部撤销。

快捷方式：右键点击 **VRC Avatar Descriptor** 组件标题 → **VRoid Eye Fixter**

### 选项
| 选项 | 默认值 | 说明 |
|---|---|---|
| fix 对象名称 | `Eye_{0}_fix` | `{0}` 会被替换为 `L` / `R` |
| 将 Descriptor 的 Eye Bone 设为 fix | 开 | 把 Eye Look 的 Left/Right Eye Bone 设为 fix 对象 |
| 锁定 Constraint | 开 | 设置 Constraint 的 Is Locked |

重复执行也没有问题：会复用并重新设置已有的 fix 对象和 Constraint。

## 注意事项
- 本工具会直接修改模型（不是非破坏性/NDMF 工具）。应用前建议备份项目或使用版本管理。
- 不会修改 Eye Look 的 Rotation States（向上/下/左/右看的角度）。如有需要请在 Avatar Descriptor 中调整。
- 界面支持 한국어、日本語、English、简体中文。初始语言跟随系统语言。

## 许可证
[Apache License 2.0](LICENSE) © 2026 zustuser

本包不包含其他工具的代码或资源，只使用 Unity API 和 VRChat SDK。VRChat SDK 请按照 VRChat 的条款自行安装。
