#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities
{
    /// <summary>
    /// Flags an edit written straight onto an object rather than through a SerializedProperty,
    /// so the editor knows there is something to save.
    /// </summary>
    /// <remarks>
    /// The widgets in this package edit by calling setters on their service objects. None of
    /// that reaches the SerializedObject an inspector holds, so the target is left looking
    /// untouched and the edit reaches disk only when something else happens to dirty it -- which
    /// is why one such edit persists and the next silently disappears. Call this after each one,
    /// naming every object the edit actually touched.
    /// </remarks>
    public static class EditorChangeRecorder
    {
        public static void MarkChanged(params UnityEngine.Object[] targets)
        {
            if (targets == null || Application.isPlaying)
                return;

            foreach (var target in targets)
            {
                if (target == null)
                    continue;

                EditorUtility.SetDirty(target);

                // An object mutated in place is not recorded as an instance override, so without
                // this the edit is dropped the next time the instance is rebuilt from its prefab.
                if (PrefabUtility.IsPartOfPrefabInstance(target))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(target);

                if (target is Component component && component.gameObject.scene.IsValid())
                    EditorSceneManager.MarkSceneDirty(component.gameObject.scene);
            }
        }
    }
}
#endif
