#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    public sealed partial class CivilAISettingsDrawer
    {
        void DrawSystemsSection()
        {
            EditorGUILayout.LabelField("Simulation", EditorStyles.boldLabel);

            if (startTimeProperty == null || startDayProperty == null || needSystemEnabledProperty == null)
            {
                EditorGUILayout.HelpBox("Simulation settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            EditorGUILayout.PropertyField(startTimeProperty,
                new GUIContent("Start Time", "The time of day (0-2400) when the simulation begins."));
            EditorGUILayout.PropertyField(startDayProperty,
                new GUIContent("Start Day", "The day number when the simulation begins."));
            EditorGUILayout.PropertyField(needSystemEnabledProperty,
                new GUIContent("Need System Enabled", "Enable the agent need evaluation system."));

            if (needSystemEnabledProperty != null && !needSystemEnabledProperty.boolValue)
            {
                EditorGUILayout.HelpBox(
                    "When disabled, agents will not evaluate or fulfil needs.",
                    MessageType.Info);
            }
        }

        void DrawItemSetupSection()
        {
            EditorGUILayout.LabelField("Items", EditorStyles.boldLabel);

            if (itemNameCollectionProperty == null)
            {
                EditorGUILayout.HelpBox("Item settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            EditorGUILayout.PropertyField(itemNameCollectionProperty,
                new GUIContent("Name Collection", "Collection of available item names."));
            EditorGUILayout.PropertyField(itemTypeCollectionProperty,
                new GUIContent("Type Collection", "Collection of available item types."));
            EditorGUILayout.PropertyField(itemSizeCollectionProperty,
                new GUIContent("Size Collection", "Collection of available item sizes."));
        }

        void DrawPOISection()
        {
            EditorGUILayout.LabelField("Points of Interest", EditorStyles.boldLabel);

            if (poiTypeGroupRepositoryProperty == null)
            {
                EditorGUILayout.HelpBox("POI settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            EditorGUILayout.PropertyField(poiTypeGroupRepositoryProperty,
                new GUIContent("POI Type Group Repository", "Repository defining the available point-of-interest types and groups."));
        }
    }
}
#endif
