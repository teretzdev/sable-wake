#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class HoldPointEditorWindow : EditorWindow
    {
        HoldPointEditorView view;

        [MenuItem("BardTreeLtd/Civil AI/Item Setup", false, 4)]
        public static void Open()
        {
            var window = GetWindow<HoldPointEditorWindow>();
            window.minSize = new Vector2(640f, 360f);
        }

        public void CreateGUI()
        {
            // Here as well as on opening: a docked window keeps the tab title it was saved with.
            titleContent = new GUIContent("Item Setup", EditorGUIUtility.IconContent("AnimationClip Icon").image);
            wantsMouseMove = true;

            view = new HoldPointEditorView(rootVisualElement);
        }

        // A docked tab behind another stays attached, so playback would go on sampling for a view nobody sees.
        void OnBecameInvisible()
        {
            view?.Pause();
        }

        void OnDisable()
        {
            view?.Dispose();
            view = null;
        }
    }
}
#endif
