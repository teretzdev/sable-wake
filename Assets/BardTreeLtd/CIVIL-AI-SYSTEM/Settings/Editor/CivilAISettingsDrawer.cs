#if UNITY_EDITOR
using UnityEditor;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    public sealed partial class CivilAISettingsDrawer
    {
        public static readonly string[] TabLabels = { "Simulation", "Navigation", "Entities", "Performance", "Animation", "Barks" };

        public void DrawAll()
        {
            serializedObject.Update();

            DrawSystemsSection();
            EditorGUILayout.Space();
            DrawBehaviourTreesSection();
            EditorGUILayout.Space();
            DrawInterruptSection();
            EditorGUILayout.Space();
            DrawNavAgentSection();
            EditorGUILayout.Space();
            DrawCharacterPoolSection();
            EditorGUILayout.Space();
            DrawItemSetupSection();
            EditorGUILayout.Space();
            DrawPOISection();
            EditorGUILayout.Space();
            DrawCullingSection();
            EditorGUILayout.Space();
            DrawTickRatesSection();
            EditorGUILayout.Space();
            DrawNpcGroupingDistanceSection();
            EditorGUILayout.Space();
            DrawAnimationSection();
            EditorGUILayout.Space();
            DrawBarkSection();

            serializedObject.ApplyModifiedProperties();
        }

        public void DrawTab(int tabIndex)
        {
            serializedObject.Update();

            switch (tabIndex)
            {
                case 0:
                    DrawSystemsSection();
                    EditorGUILayout.Space();
                    DrawBehaviourTreesSection();
                    EditorGUILayout.Space();
                    DrawInterruptSection();
                    break;
                case 1:
                    DrawNavAgentSection();
                    break;
                case 2:
                    DrawCharacterPoolSection();
                    EditorGUILayout.Space();
                    DrawItemSetupSection();
                    EditorGUILayout.Space();
                    DrawPOISection();
                    break;
                case 3:
                    DrawCullingSection();
                    EditorGUILayout.Space();
                    DrawTickRatesSection();
                    EditorGUILayout.Space();
                    DrawNpcGroupingDistanceSection();
                    break;
                case 4:
                    DrawAnimationSection();
                    break;
                case 5:
                    DrawBarkSection();
                    break;
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
