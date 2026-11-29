// Copyright 2026 zustuser
// Licensed under the Apache License, Version 2.0. See LICENSE in the package root.

using System;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;

namespace Zustuser.VRoidEyeFixter
{
    /// <summary>Tools/VRoid Eye Fixter</summary>
    public class VRoidEyeFixterWindow : EditorWindow
    {
        [SerializeField] GameObject avatar;
        [SerializeField] Transform leftEye, rightEye;
        [SerializeField] string fixNameFormat = EyeFixter.DefaultFixNameFormat;
        [SerializeField] bool assignDescriptorEyes = true;
        [SerializeField] bool lockConstraint = true;
        string message, detectedFrom;
        MessageType messageType = MessageType.None;

        [MenuItem("Tools/VRoid Eye Fixter")]
        public static void Open()
        {
            var w = GetWindow<VRoidEyeFixterWindow>("VRoid Eye Fixter");
            var sel = Selection.activeGameObject;
            if (sel != null)
            {
                var d = sel.GetComponentInParent<VRCAvatarDescriptor>();
                if (d != null) { w.avatar = d.gameObject; w.Detect(); }
            }
        }

        void OnGUI()
        {
            EditorGUILayout.LabelField("VRoid Eye Fixter", EditorStyles.boldLabel);
            if (L.LanguagePopup()) message = null;
            EditorGUILayout.HelpBox(L.Tr("w.help"), MessageType.None);

            EditorGUI.BeginChangeCheck();
            avatar = (GameObject)EditorGUILayout.ObjectField(L.Tr("w.avatar"), avatar, typeof(GameObject), true);
            if (EditorGUI.EndChangeCheck()) { leftEye = rightEye = null; message = null; if (avatar != null) Detect(); }

            bool valid = avatar != null && avatar.GetComponent<VRCAvatarDescriptor>() != null;
            if (!valid) { EditorGUILayout.HelpBox(L.Tr("w.selectAvatar"), MessageType.Info); return; }

            EditorGUILayout.Space();
            leftEye = (Transform)EditorGUILayout.ObjectField(L.Tr("w.leftEye"), leftEye, typeof(Transform), true);
            rightEye = (Transform)EditorGUILayout.ObjectField(L.Tr("w.rightEye"), rightEye, typeof(Transform), true);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(detectedFrom != null ? L.Tr("w.detected", detectedFrom) : (leftEye == null || rightEye == null ? L.Tr("w.notDetected") : ""), EditorStyles.miniLabel);
                if (GUILayout.Button(L.Tr("w.detect"), GUILayout.ExpandWidth(false))) Detect();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField(L.Tr("w.options"), EditorStyles.miniBoldLabel);
            fixNameFormat = EditorGUILayout.TextField(L.Tr("w.fixName"), fixNameFormat);
            assignDescriptorEyes = EditorGUILayout.Toggle(L.Tr("w.assign"), assignDescriptorEyes);
            lockConstraint = EditorGUILayout.Toggle(L.Tr("w.lock"), lockConstraint);

            EditorGUILayout.Space();
            using (new EditorGUI.DisabledScope(leftEye == null || rightEye == null))
                if (GUILayout.Button(L.Tr("w.apply"), GUILayout.Height(30))) Apply();
            EditorGUILayout.LabelField(L.Tr("w.undoNote"), EditorStyles.centeredGreyMiniLabel);

            if (!string.IsNullOrEmpty(message)) EditorGUILayout.HelpBox(message, messageType);
        }

        void Detect()
        {
            detectedFrom = null;
            if (EyeFixter.TryFindEyes(avatar, fixNameFormat, out var l, out var r, out var src))
            {
                leftEye = l; rightEye = r; detectedFrom = src;
            }
        }

        void Apply()
        {
            try
            {
                var res = EyeFixter.Apply(avatar, new EyeFixter.Options
                {
                    leftEye = leftEye, rightEye = rightEye, fixNameFormat = fixNameFormat,
                    assignDescriptorEyes = assignDescriptorEyes, lockConstraint = lockConstraint,
                });
                message = res.ToString(); messageType = MessageType.Info;
            }
            catch (Exception e)
            {
                message = L.Tr("res.fail", e.Message); messageType = MessageType.Error;
                Debug.LogException(e);
            }
        }
    }
}
