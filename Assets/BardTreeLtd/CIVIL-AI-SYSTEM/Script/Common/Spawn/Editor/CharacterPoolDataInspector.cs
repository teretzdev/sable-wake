#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Population.Inspector
{
    [CustomEditor(typeof(CharacterPoolData))]
    public class CharacterPoolDataInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;

        public override VisualElement CreateInspectorGUI()
        {
            CharacterPoolData data = (CharacterPoolData)target;

            if (inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new VisualElement();
                inspector.Add(body);
                DisplayBody(data);
            }

            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(data);
            }

            return inspector;
        }


        void DisplayBody(ICharacterPoolData data)
        {
            var title = TextElements.CreateTextElement(CharacterPoolText.CHARACTER_POOL_TITLE);
            title.AddClasses("title01");
            title.AddStyleSheets("Inspector/stylesheet.uss"); 

            var list = CharacterPoolWidget.Create(data);

            body.Add(title);
            body.Add(list);
        }
    }
}
#endif
