# VRoid Eye Fixter

**English** | [日本語](README.ja.md) | [简体中文](README.zh-CN.md) | [한국어](README.ko.md)

A Unity editor tool that **stops a VRChat avatar's eyes from rolling during MMD playback and similar animations.**

When an MMD world (or another animation) drives the eye bones directly, the eyes can roll up or sideways and show their whites. VRoid Eye Fixter separates "where VRChat wants the eyes to look" from the bones the animation can reach, so that eye tracking keeps working and the eyes no longer roll.

## How it works
For each eye bone (left and right), the tool:
1. Creates an empty `Eye_L_fix` / `Eye_R_fix` object under the eye bone's parent (usually the head), at the same position with zero rotation.
2. Adds a Unity **Rotation Constraint** to the eye bone with the fix object as its only source. Weight 1, rest/offset 0, X/Y/Z, active and locked.
3. Sets the **VRC Avatar Descriptor → Eye Look → Left/Right Eye Bone** to the fix objects.

VRChat's Eye Look now rotates the fix objects, and the real eye bones only follow them through the constraint. Animations that try to move the eye bones are overridden by the constraint.

## Requirements
- Unity 2022.3 (VRChat's current Unity version)
- VRChat SDK – Avatars 3.5.0 or later
- A humanoid avatar. VRoid avatars work out of the box (`J_Adj_L_FaceEye` / `J_Adj_R_FaceEye`); for other avatars you can assign the eye bones yourself.

## Installation
**Unity Package Manager (git URL)**
1. `Window → Package Manager → + → Add package from git URL...`
2. Enter `https://github.com/zustuser/vroid-eye-fixter.git`

**Manual**
Download this repository and put the folder in your project's `Packages/` folder as `Packages/com.zustuser.vroid-eye-fixter/`.

## Usage
1. Open `Tools → VRoid Eye Fixter`. If an avatar is selected in the Hierarchy, it is filled in automatically.
2. The eye bones are detected automatically, in this order:
   - the Humanoid `LeftEye` / `RightEye` bones
   - the eye bones currently set in the Avatar Descriptor
   - the VRoid bone names
   You can also assign them yourself.
3. Press **Apply**. A single Ctrl+Z undoes everything.

Shortcut: right-click the **VRC Avatar Descriptor** component header → **VRoid Eye Fixter**.

### Options
| Option | Default | Description |
|---|---|---|
| Fix object name | `Eye_{0}_fix` | `{0}` is replaced with `L` / `R` |
| Set Descriptor eye bones to fix | On | Points Eye Look's Left/Right Eye Bone at the fix objects |
| Lock constraint | On | Sets the constraint's Is Locked |

Running it again is safe: existing fix objects and constraints are reused and reset.

## Notes
- The tool edits the avatar directly (it is not a non-destructive/NDMF tool). Back up your project or use version control before applying.
- Eye Look rotation states (look up/down/left/right) are not changed. Adjust them in the Avatar Descriptor if needed.
- The UI is available in 한국어, 日本語, English and 简体中文. The initial language follows your system language.

## License
[Apache License 2.0](LICENSE) © 2026 zustuser

This package does not include code or assets from other tools. It only uses the Unity API and the VRChat SDK, and you install the VRChat SDK yourself under the VRChat terms.
