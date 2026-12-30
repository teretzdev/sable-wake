#if UNITY_EDITOR
using UnityEditor;

namespace BardTreeLtd.SaveSystem.Editor
{
    public sealed partial class SaveSettingsDrawer
    {
        public static readonly string[] TabLabels = { "Storage" };

        public void DrawAll()
        {
            serializedObject.Update();
            DrawStorageSection();
            serializedObject.ApplyModifiedProperties();
        }

        public void DrawTab(int tabIndex)
        {
            serializedObject.Update();

            switch (tabIndex)
            {
                case 0:
                    DrawStorageSection();
                    break;
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
