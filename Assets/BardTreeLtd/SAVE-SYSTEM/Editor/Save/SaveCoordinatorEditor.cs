#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.SaveSystem.Editor
{
    [CustomEditor(typeof(SaveCoordinator))]
    public sealed class SaveCoordinatorEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var coordinator = (SaveCoordinator)target;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Save Tools", EditorStyles.boldLabel);

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                if (!Application.isPlaying)
                    EditorGUILayout.HelpBox(
                        "Loading is only supported in Play mode.\n" +
                        "Edit-mode loading is a work in progress and is temporarily disabled.",
                        MessageType.Warning);

                if (GUILayout.Button("Save To Default Slot"))
                    coordinator.SaveToSlot();

                using (new EditorGUI.DisabledScope(!Application.isPlaying))
                {
                    if (GUILayout.Button(new GUIContent(
                            "Load From Default Slot",
                            Application.isPlaying ? null : "Enter Play mode to load a save (WIP in edit mode).")))
                        SaveCoordinatorEditorTools.LoadFromSlot(coordinator);
                }

                if (GUILayout.Button("Save To File..."))
                    SaveCoordinatorEditorTools.SaveUsingDialog(coordinator);

                using (new EditorGUI.DisabledScope(!Application.isPlaying))
                {
                    if (GUILayout.Button(new GUIContent(
                            "Load From File...",
                            Application.isPlaying ? null : "Enter Play mode to load a save (WIP in edit mode).")))
                        SaveCoordinatorEditorTools.LoadUsingDialog(coordinator);
                }
            }
        }
    }
}
#endif
