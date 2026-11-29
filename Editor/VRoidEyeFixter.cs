// Copyright 2026 zustuser
// Licensed under the Apache License, Version 2.0. See LICENSE in the package root.

using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using VRC.SDK3.Avatars.Components;

namespace Zustuser.VRoidEyeFixter
{
    /// <summary>
    /// 눈 본마다 fix 오브젝트를 만들고(눈 본의 부모 아래, 같은 위치, 회전 0)
    /// 눈 본에 Unity RotationConstraint(Source = fix, 잠금)를 건 뒤,
    /// VRC Avatar Descriptor의 Left/Right Eye Bone을 fix로 지정한다.
    /// → VRChat Eye Look은 fix를 회전시키고, 실제 눈 본은 Constraint로 fix만 따라간다.
    ///   MMD 등 다른 애니메이션이 눈 본을 직접 움직여도 Constraint가 덮어써서 눈이 돌아가지 않는다.
    /// </summary>
    public static class EyeFixter
    {
        public const string DefaultFixNameFormat = "Eye_{0}_fix"; // {0} = L / R

        public class Options
        {
            /// <summary>null이면 자동으로 찾는다.</summary>
            public Transform leftEye, rightEye;
            public string fixNameFormat = DefaultFixNameFormat;
            public bool assignDescriptorEyes = true;
            public bool lockConstraint = true;
        }

        public class Result
        {
            public Transform leftEye, rightEye, leftFix, rightFix;
            public override string ToString() =>
                L.Tr("res.done", Name(leftEye), Name(leftFix), Name(rightEye), Name(rightFix));
        }

        static string Name(Transform t) => t != null ? t.name : "-";

        // ---------- 눈 본 찾기 ----------
        /// <summary>
        /// 1) Humanoid Animator의 LeftEye/RightEye 2) Descriptor의 Eye Bone(이미 fix면 그 fix를 따르는 본)
        /// 3) VRoid 이름 J_Adj_L/R_FaceEye 순서로 찾는다.
        /// </summary>
        public static bool TryFindEyes(GameObject avatar, string fixNameFormat, out Transform left, out Transform right, out string source)
        {
            left = right = null; source = null;
            if (avatar == null) return false;

            var animator = avatar.GetComponent<Animator>();
            if (animator != null && animator.isHuman)
            {
                left = animator.GetBoneTransform(HumanBodyBones.LeftEye);
                right = animator.GetBoneTransform(HumanBodyBones.RightEye);
                if (left != null && right != null) { source = "Humanoid"; return true; }
            }

            var d = avatar.GetComponent<VRCAvatarDescriptor>();
            if (d != null)
            {
                var e = d.customEyeLookSettings;
                left = ResolveFromDescriptor(avatar.transform, e.leftEye, fixNameFormat, "L");
                right = ResolveFromDescriptor(avatar.transform, e.rightEye, fixNameFormat, "R");
                if (left != null && right != null) { source = "Descriptor"; return true; }
            }

            left = FindDeep(avatar.transform, "J_Adj_L_FaceEye");
            right = FindDeep(avatar.transform, "J_Adj_R_FaceEye");
            if (left != null && right != null) { source = "VRoid"; return true; }
            left = right = null;
            return false;
        }

        // Descriptor에 이미 fix가 지정돼 있으면, 그 fix를 Source로 쓰는 Constraint가 붙은 실제 눈 본을 찾는다.
        static Transform ResolveFromDescriptor(Transform root, Transform eye, string fmt, string side)
        {
            if (eye == null) return null;
            if (eye.name != string.Format(fmt, side)) return eye;
            foreach (var c in root.GetComponentsInChildren<RotationConstraint>(true))
                for (int i = 0; i < c.sourceCount; i++)
                    if (c.GetSource(i).sourceTransform == eye) return c.transform;
            return null;
        }

        static Transform FindDeep(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform c in t) { var r = FindDeep(c, name); if (r != null) return r; }
            return null;
        }

        // ---------- 적용 ----------
        public static Result Apply(GameObject avatar, Options o = null)
        {
            if (avatar == null) throw new ArgumentNullException(nameof(avatar));
            o ??= new Options();
            if (string.IsNullOrEmpty(o.fixNameFormat) || !o.fixNameFormat.Contains("{0}")) throw new ArgumentException(L.Tr("err.format"));

            var left = o.leftEye; var right = o.rightEye;
            if (left == null || right == null)
            {
                if (!TryFindEyes(avatar, o.fixNameFormat, out var fl, out var fr, out _)) throw new InvalidOperationException(L.Tr("err.noEyes"));
                if (left == null) left = fl;
                if (right == null) right = fr;
            }
            if (left == right) throw new InvalidOperationException(L.Tr("err.sameEye"));
            if (!left.IsChildOf(avatar.transform) || !right.IsChildOf(avatar.transform)) throw new InvalidOperationException(L.Tr("err.notChild"));

            var d = avatar.GetComponent<VRCAvatarDescriptor>();
            if (o.assignDescriptorEyes && d == null) throw new InvalidOperationException(L.Tr("err.noDescriptor", avatar.name));

            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName("VRoid Eye Fixter");
            int group = Undo.GetCurrentGroup();

            var res = new Result { leftEye = left, rightEye = right };
            res.leftFix = Setup(left, string.Format(o.fixNameFormat, "L"), o.lockConstraint);
            res.rightFix = Setup(right, string.Format(o.fixNameFormat, "R"), o.lockConstraint);

            if (o.assignDescriptorEyes)
            {
                Undo.RecordObject(d, "Eye bones");
                var e = d.customEyeLookSettings; // struct이므로 수정 후 다시 대입
                e.leftEye = res.leftFix; e.rightEye = res.rightFix;
                d.customEyeLookSettings = e;
                MarkDirty(d);
            }

            Undo.CollapseUndoOperations(group);
            return res;
        }

        static Transform Setup(Transform eye, string fixName, bool lockConstraint)
        {
            var parent = eye.parent;
            if (parent == null) throw new InvalidOperationException(L.Tr("err.noParent", eye.name));

            var fix = parent.Find(fixName);
            if (fix == null)
            {
                fix = new GameObject(fixName).transform;
                Undo.RegisterCreatedObjectUndo(fix.gameObject, "Eye fix");
                fix.SetParent(parent, false);
            }
            Undo.RecordObject(fix, "Eye fix");
            fix.localPosition = eye.localPosition;
            fix.localRotation = Quaternion.identity;
            fix.localScale = Vector3.one;

            var c = eye.GetComponent<RotationConstraint>();
            if (c == null) c = Undo.AddComponent<RotationConstraint>(eye.gameObject); // ?? 는 Unity의 가짜 null을 못 걸러서 쓰지 않는다
            Undo.RecordObject(c, "Eye constraint");
            c.locked = false;
            while (c.sourceCount > 0) c.RemoveSource(0);
            c.weight = 1f;
            c.rotationAtRest = Vector3.zero;
            c.rotationOffset = Vector3.zero;
            c.rotationAxis = Axis.X | Axis.Y | Axis.Z;
            c.AddSource(new ConstraintSource { sourceTransform = fix, weight = 1f });
            c.constraintActive = true;
            c.locked = lockConstraint;
            MarkDirty(c);
            MarkDirty(fix);
            return fix;
        }

        static void MarkDirty(UnityEngine.Object obj)
        {
            EditorUtility.SetDirty(obj);
            if (PrefabUtility.IsPartOfPrefabInstance(obj)) PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
        }

        // ---------- 인스펙터 우클릭 메뉴 ----------
        [MenuItem("CONTEXT/VRCAvatarDescriptor/VRoid Eye Fixter")]
        static void FromContext(MenuCommand cmd)
        {
            var d = (VRCAvatarDescriptor)cmd.context;
            try
            {
                var r = Apply(d.gameObject);
                Debug.Log("[VRoid Eye Fixter] " + r);
            }
            catch (Exception e)
            {
                EditorUtility.DisplayDialog("VRoid Eye Fixter", e.Message, "OK");
            }
        }
    }
}
