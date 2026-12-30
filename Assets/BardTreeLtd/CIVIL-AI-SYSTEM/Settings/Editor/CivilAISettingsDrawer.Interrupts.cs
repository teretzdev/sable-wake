#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    public sealed partial class CivilAISettingsDrawer
    {
        void DrawInterruptSection()
        {
            EditorGUILayout.LabelField("Interrupts", EditorStyles.boldLabel);

            if (interruptSettingsProperty == null)
            {
                EditorGUILayout.HelpBox("Interrupt settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            EditorGUILayout.PropertyField(interruptSettingsProperty,
                new GUIContent("Interrupt Settings", "How agents are pulled off what they are doing by interest spots, service points and other interrupt sources."),
                true);
        }
    }
}
#endif
