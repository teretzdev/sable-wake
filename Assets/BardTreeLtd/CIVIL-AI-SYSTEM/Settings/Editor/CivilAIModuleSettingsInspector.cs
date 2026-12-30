#if UNITY_EDITOR
using UnityEditor;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    [CustomEditor(typeof(CivilAIModuleSettings))]
    public sealed class CivilAIModuleSettingsInspector : UnityEditor.Editor
    {
        CivilAISettingsDrawer drawer;

        void OnEnable()
        {
            drawer = new CivilAISettingsDrawer();
            drawer.Bind(serializedObject);
        }

        public override void OnInspectorGUI()
        {
            drawer.DrawAll();
        }
    }
}
#endif
