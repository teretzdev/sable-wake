using UnityEngine;
#if UNITY_EDITOR
using System.Collections.Generic;
using BardTreeLtd.Shared.Utils.Editor;
using UnityEditor;
#endif

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public sealed class JobRoleIdAttribute : PropertyAttribute
    {
    }

#if UNITY_EDITOR
    public static class JobRoleIdOptions
    {
        public const string ANY_LABEL = "Any role";

        internal static readonly IdPickerSettings Settings = new IdPickerSettings
        {
            Leading = new IdPickerOption(string.Empty, ANY_LABEL),
            DescribeMissing = id => $"Missing job ({id})",
        };

        public static void Build(JobRoleOption[] roles, string storedId, out string[] labels, out string[] ids, out int selected)
        {
            var choices = IdPickerOptions.Build(Known(roles), storedId, Settings);
            labels = new List<string>(choices.Labels).ToArray();
            ids = new List<string>(choices.Ids).ToArray();
            selected = choices.Selected;
        }

        internal static List<IdPickerOption> Known(JobRoleOption[] roles)
        {
            var known = new List<IdPickerOption>();

            for (int i = 0; roles != null && i < roles.Length; i++)
                known.Add(new IdPickerOption(roles[i].Id, roles[i].Name));

            return known;
        }
    }

    [CustomPropertyDrawer(typeof(JobRoleIdAttribute))]
    sealed class JobRoleIdDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var roles = property.propertyType == SerializedPropertyType.String ? JobRoleResolver.GetWorkOptions() : null;

            if (roles == null)
            {
                EditorGUI.PropertyField(position, property, label);
                return;
            }

            label = EditorGUI.BeginProperty(position, label, property);

            if (IdPickerGUI.Draw(position, label, property.stringValue, JobRoleIdOptions.Known(roles), JobRoleIdOptions.Settings, null, out var picked))
                property.stringValue = picked;

            EditorGUI.EndProperty();
        }
    }
#endif
}
