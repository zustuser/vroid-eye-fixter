# VRoid Eye Fixter

[English](README.md) | [日本語](README.ja.md) | [简体中文](README.zh-CN.md) | **한국어**

**VRChat에서 MMD 재생 등을 할 때 아바타의 눈이 돌아가는 현상을 막는** Unity 에디터 툴입니다.

MMD 월드 같은 애니메이션이 눈 본을 직접 움직이면 눈이 위나 옆으로 돌아가 흰자가 보일 수 있습니다. VRoid Eye Fixter는 "VRChat이 눈을 돌리고 싶은 방향"과 "애니메이션이 건드리는 눈 본"을 분리합니다. 그래서 시선 추적(Eye Look)은 그대로 동작하고, 눈은 돌아가지 않습니다.

## 동작 방식
왼쪽과 오른쪽 눈 본마다 다음을 합니다.
1. 눈 본의 부모(보통 머리) 아래에 빈 오브젝트 `Eye_L_fix` / `Eye_R_fix`를 만듭니다. 위치는 눈과 같고 회전은 0입니다.
2. 눈 본에 Unity **Rotation Constraint**를 추가하고, fix 오브젝트 하나만 소스로 지정합니다. Weight 1, Rest/Offset 0, X/Y/Z, 활성화와 잠금을 켭니다.
3. **VRC Avatar Descriptor → Eye Look → Left/Right Eye Bone**을 fix 오브젝트로 지정합니다.

이제 VRChat의 Eye Look은 fix 오브젝트를 회전시키고, 실제 눈 본은 Constraint를 통해 fix만 따라갑니다. 눈 본을 직접 움직이려는 애니메이션은 Constraint가 덮어씁니다.

## 필요 환경
- Unity 2022.3 (현재 VRChat 지원 버전)
- VRChat SDK – Avatars 3.5.0 이상
- Humanoid 아바타. VRoid 아바타(`J_Adj_L_FaceEye` / `J_Adj_R_FaceEye`)는 그대로 쓸 수 있고, 다른 아바타는 눈 본을 직접 지정하면 됩니다.

## 설치
**Unity Package Manager (git URL)**
1. `Window → Package Manager → + → Add package from git URL...`
2. `https://github.com/zustuser/vroid-eye-fixter.git` 입력

**직접 설치**
이 레포를 내려받아 프로젝트의 `Packages/com.zustuser.vroid-eye-fixter/`에 넣습니다.

## 사용법
1. `Tools → VRoid Eye Fixter`를 엽니다. Hierarchy에서 아바타를 선택해 두면 자동으로 채워집니다.
2. 눈 본은 다음 순서로 자동으로 찾습니다. 직접 지정할 수도 있습니다.
   - Humanoid의 `LeftEye` / `RightEye`
   - Avatar Descriptor에 지정된 눈 본
   - VRoid 본 이름
3. **적용**을 누릅니다. Ctrl+Z 한 번으로 모두 되돌릴 수 있습니다.

바로가기: **VRC Avatar Descriptor** 컴포넌트 제목을 우클릭 → **VRoid Eye Fixter**

### 옵션
| 옵션 | 기본값 | 설명 |
|---|---|---|
| fix 오브젝트 이름 | `Eye_{0}_fix` | `{0}`은 `L` / `R`로 바뀝니다 |
| Descriptor의 Eye Bone을 fix로 지정 | 켬 | Eye Look의 Left/Right Eye Bone을 fix 오브젝트로 지정합니다 |
| Constraint 잠금 | 켬 | Constraint의 Is Locked를 켭니다 |

다시 실행해도 괜찮습니다. 있는 fix 오브젝트와 Constraint를 다시 사용해서 설정을 새로 맞춥니다.

## 주의
- 아바타를 직접 수정합니다(비파괴/NDMF 툴이 아님). 적용하기 전에 백업하거나 버전 관리를 해 두세요.
- Eye Look의 Rotation States(위·아래·왼쪽·오른쪽을 볼 때의 각도)는 바꾸지 않습니다. 필요하면 Avatar Descriptor에서 조정하세요.
- UI는 한국어·日本語·English·简体中文을 지원합니다. 처음 언어는 시스템 언어를 따릅니다.

## 라이선스
[Apache License 2.0](LICENSE) © 2026 zustuser

이 패키지에는 다른 툴의 코드나 에셋이 들어 있지 않습니다. Unity API와 VRChat SDK만 사용하며, VRChat SDK는 VRChat 약관에 따라 각자 설치합니다.
