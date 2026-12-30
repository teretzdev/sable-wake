#if UNITY_EDITOR
using UnityEditor;

namespace BardTreeLtd.SaveSystem.Editor
{
    [CustomEditor(typeof(SaveModuleSettings))]
    public sealed class SaveModuleSettingsInspector : UnityEditor.Editor
    {
        SaveSettingsDrawer drawer;

        void OnEnable()
        {
            drawer = new SaveSettingsDrawer();
            drawer.Bind(serializedObject);
        }

        public override void OnInspectorGUI()
        {
            drawer.DrawAll();
        }
    }
}
#endif
