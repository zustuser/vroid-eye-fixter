// Copyright 2026 zustuser
// Licensed under the Apache License, Version 2.0. See LICENSE in the package root.

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Zustuser.VRoidEyeFixter
{
    public enum Lang { Korean = 0, Japanese = 1, English = 2, ChineseSimplified = 3 }

    /// <summary>표시 언어. 첫 실행 시 에디터 언어/OS 언어로 고르고, 선택은 EditorPrefs에 저장.</summary>
    public static class L
    {
        const string PrefKey = "Zustuser.VRoidEyeFixter.Language";
        public static readonly string[] LangNames = { "한국어", "日本語", "English", "简体中文" };

        public static Lang Current
        {
            get => (Lang)Mathf.Clamp(EditorPrefs.GetInt(PrefKey, (int)Guess()), 0, LangNames.Length - 1);
            set => EditorPrefs.SetInt(PrefKey, (int)value);
        }

        static Lang Guess()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Korean: return Lang.Korean;
                case SystemLanguage.Japanese: return Lang.Japanese;
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.ChineseTraditional: return Lang.ChineseSimplified;
                default: return Lang.English;
            }
        }

        public static string Tr(string key, params object[] args)
        {
            if (!Table.TryGetValue(key, out var row)) return key;
            var s = row[(int)Current];
            return args != null && args.Length > 0 ? string.Format(s, args) : s;
        }

        public static bool LanguagePopup()
        {
            var cur = Current;
            var next = (Lang)EditorGUILayout.Popup("Language", (int)cur, LangNames);
            if (next == cur) return false;
            Current = next;
            return true;
        }

        // { 키, { 한국어, 日本語, English, 简体中文 } }
        static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            { "w.help", new[] {
                "VRChat에서 MMD 재생 등을 할 때 눈이 돌아가는 현상을 막습니다.\n눈 본마다 fix 오브젝트와 Rotation Constraint를 만들고, Avatar Descriptor의 Eye Bone을 fix로 바꿉니다.",
                "VRChatでMMD再生などをしたときに目が回ってしまう現象を防ぎます。\n目のボーンごとに fix オブジェクトと Rotation Constraint を作り、Avatar Descriptor の Eye Bone を fix に切り替えます。",
                "Prevents the avatar's eyes from rolling during MMD playback and similar animations in VRChat.\nCreates a fix object and a Rotation Constraint for each eye bone and points the Avatar Descriptor's eye bones at the fix objects.",
                "防止在 VRChat 中播放 MMD 等动画时眼睛乱转的问题。\n为每个眼睛骨骼创建 fix 对象和 Rotation Constraint，并把 Avatar Descriptor 的 Eye Bone 改为 fix。" } },
            { "w.avatar", new[] { "아바타", "アバター", "Avatar", "模型" } },
            { "w.leftEye", new[] { "왼쪽 눈 본", "左目ボーン", "Left eye bone", "左眼骨骼" } },
            { "w.rightEye", new[] { "오른쪽 눈 본", "右目ボーン", "Right eye bone", "右眼骨骼" } },
            { "w.detect", new[] { "자동으로 찾기", "自動検出", "Auto detect", "自动查找" } },
            { "w.detected", new[] { "찾은 위치: {0}", "検出元: {0}", "Found via: {0}", "查找来源：{0}" } },
            { "w.notDetected", new[] { "눈 본을 찾지 못했습니다. 직접 지정해 주세요.", "目のボーンが見つかりません。手動で指定してください。", "Eye bones not found. Please assign them manually.", "未找到眼睛骨骼，请手动指定。" } },
            { "w.options", new[] { "옵션", "オプション", "Options", "选项" } },
            { "w.fixName", new[] { "fix 오브젝트 이름 ({0}=L/R)", "fix オブジェクト名({0}=L/R)", "Fix object name ({0}=L/R)", "fix 对象名称（{0}=L/R）" } },
            { "w.assign", new[] { "Descriptor의 Eye Bone을 fix로 지정", "Descriptor の Eye Bone を fix に設定", "Set Descriptor eye bones to fix", "将 Descriptor 的 Eye Bone 设为 fix" } },
            { "w.lock", new[] { "Constraint 잠금 (Is Locked)", "Constraint をロック(Is Locked)", "Lock constraint (Is Locked)", "锁定 Constraint（Is Locked）" } },
            { "w.apply", new[] { "적용", "適用", "Apply", "应用" } },
            { "w.selectAvatar", new[] { "VRC Avatar Descriptor가 있는 아바타를 지정하세요.", "VRC Avatar Descriptor があるアバターを指定してください。", "Assign an avatar that has a VRC Avatar Descriptor.", "请指定带有 VRC Avatar Descriptor 的模型。" } },
            { "w.undoNote", new[] { "Ctrl+Z 한 번으로 되돌릴 수 있습니다.", "Ctrl+Z 一回で元に戻せます。", "A single Ctrl+Z undoes it.", "按一次 Ctrl+Z 即可撤销。" } },
            { "res.done", new[] {
                "완료: {0} → {1}, {2} → {3}",
                "完了: {0} → {1}, {2} → {3}",
                "Done: {0} → {1}, {2} → {3}",
                "完成：{0} → {1}，{2} → {3}" } },
            { "res.fail", new[] { "실패: {0}", "失敗: {0}", "Failed: {0}", "失败：{0}" } },
            { "err.format", new[] { "fix 오브젝트 이름에 {0}이 들어가야 합니다.", "fix オブジェクト名に {0} を含めてください。", "The fix object name must contain {0}.", "fix 对象名称中必须包含 {0}。" } },
            { "err.noEyes", new[] { "눈 본을 찾지 못했습니다. 직접 지정해 주세요.", "目のボーンが見つかりません。手動で指定してください。", "Eye bones not found. Please assign them manually.", "未找到眼睛骨骼，请手动指定。" } },
            { "err.sameEye", new[] { "왼쪽과 오른쪽 눈 본이 같습니다.", "左右の目のボーンが同じです。", "Left and right eye bones are the same.", "左右眼骨骼相同。" } },
            { "err.notChild", new[] { "눈 본이 아바타 하위에 있지 않습니다.", "目のボーンがアバターの子ではありません。", "Eye bones must be inside the avatar.", "眼睛骨骼必须位于模型内部。" } },
            { "err.noDescriptor", new[] { "{0}에 VRC Avatar Descriptor가 없습니다.", "{0} に VRC Avatar Descriptor がありません。", "{0} has no VRC Avatar Descriptor.", "{0} 没有 VRC Avatar Descriptor。" } },
            { "err.noParent", new[] { "{0}에 부모 오브젝트가 없습니다.", "{0} に親オブジェクトがありません。", "{0} has no parent object.", "{0} 没有父对象。" } },
        };
    }
}
