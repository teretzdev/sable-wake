#if UNITY_EDITOR

using UnityEditor;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public static class EditorWindowHelper
    {
        public static void FocusInspectorWindow()
        {
            var type = typeof(EditorWindow).Assembly.GetType("UnityEditor.InspectorWindow");
            EditorWindow.GetWindow(type);
        }

        public static void FocusProjectWindow()
        {
            EditorUtility.FocusProjectWindow();
        }
    }
}
#endif