# VRoid Eye Fixter

[English](README.md) | **日本語** | [简体中文](README.zh-CN.md) | [한국어](README.ko.md)

**VRChatでMMD再生などをしたときに、アバターの目が回ってしまう現象を防ぐ**Unityエディタ拡張です。

MMDワールドなどのアニメーションが目のボーンを直接動かすと、目が上や横に回って白目になることがあります。VRoid Eye Fixterは「VRChatが目を向けたい方向」と「アニメーションが触れる目のボーン」を分けることで、視線追従(Eye Look)はそのままに、目が回らないようにします。

## しくみ
左右の目のボーンごとに、次の処理をします。
1. 目のボーンの親(通常は頭)の下に、空のオブジェクト `Eye_L_fix` / `Eye_R_fix` を作ります。位置は目と同じで、回転は0です。
2. 目のボーンにUnityの **Rotation Constraint** を追加し、fix オブジェクトだけをソースにします。Weight 1、Rest/Offset 0、X/Y/Z、有効化・ロック済みです。
3. **VRC Avatar Descriptor → Eye Look → Left/Right Eye Bone** を fix オブジェクトに設定します。

これで VRChat の Eye Look は fix オブジェクトを回転させ、実際の目のボーンは Constraint で fix に追従するだけになります。目のボーンを動かそうとするアニメーションは Constraint で上書きされます。

## 動作環境
- Unity 2022.3(現在のVRChat対応バージョン)
- VRChat SDK – Avatars 3.5.0 以降
- Humanoidアバター。VRoidアバター(`J_Adj_L_FaceEye` / `J_Adj_R_FaceEye`)はそのまま使えます。その他のアバターは目のボーンを手動で指定できます。

## インストール
**Unity Package Manager(git URL)**
1. `Window → Package Manager → + → Add package from git URL...`
2. `https://github.com/zustuser/vroid-eye-fixter.git` を入力

**手動**
このリポジトリをダウンロードし、プロジェクトの `Packages/com.zustuser.vroid-eye-fixter/` に置きます。

## 使い方
1. `Tools → VRoid Eye Fixter` を開きます。Hierarchyでアバターを選択していれば自動で入ります。
2. 目のボーンは次の順に自動検出されます。手動で指定することもできます。
   - Humanoid の `LeftEye` / `RightEye`
   - Avatar Descriptor に設定されている目のボーン
   - VRoid のボーン名
3. **適用** を押します。Ctrl+Z 一回ですべて元に戻せます。

ショートカット: **VRC Avatar Descriptor** コンポーネントのヘッダーを右クリック → **VRoid Eye Fixter**

### オプション
| オプション | 初期値 | 説明 |
|---|---|---|
| fix オブジェクト名 | `Eye_{0}_fix` | `{0}` は `L` / `R` に置き換わります |
| Descriptor の Eye Bone を fix に設定 | オン | Eye Look の Left/Right Eye Bone を fix にします |
| Constraint をロック | オン | Constraint の Is Locked を設定します |

もう一度実行しても問題ありません。既存の fix オブジェクトと Constraint を再利用して設定し直します。

## 注意
- アバターを直接編集します(非破壊/NDMFツールではありません)。適用前にバックアップかバージョン管理をおすすめします。
- Eye Look の Rotation States(上下左右を見たときの角度)は変更しません。必要に応じて Avatar Descriptor で調整してください。
- UIは 한국어・日本語・English・简体中文 に対応しています。初期言語はシステム言語に合わせます。

## ライセンス
[Apache License 2.0](LICENSE) © 2026 zustuser

このパッケージには他のツールのコードやアセットは含まれていません。Unity API と VRChat SDK のみを使用します。VRChat SDK は VRChat の規約に従って各自でインストールしてください。
