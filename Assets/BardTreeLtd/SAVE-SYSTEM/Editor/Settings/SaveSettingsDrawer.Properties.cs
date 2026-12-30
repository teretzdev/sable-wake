#if UNITY_EDITOR
using UnityEditor;

namespace BardTreeLtd.SaveSystem.Editor
{
    public sealed partial class SaveSettingsDrawer
    {
        SerializedObject serializedObject;

        SerializedProperty editorSaveDirectoryProperty;
        SerializedProperty runtimeSaveDirectoryProperty;

        public void Bind(SerializedObject so)
        {
            serializedObject = so;
            editorSaveDirectoryProperty = so.FindProperty("editorSaveDirectory");
            runtimeSaveDirectoryProperty = so.FindProperty("runtimeSaveDirectory");
        }
    }
}
#endif
