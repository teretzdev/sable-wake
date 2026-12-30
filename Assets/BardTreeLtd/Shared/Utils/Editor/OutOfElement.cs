#if UNITY_EDITOR

using UnityEditor;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public class OutOfElement
    {
        public static VisualElement CreateOutOfElement(
            int current, 
            int max, 
            bool changeCurrent,
            bool changeMax,
            string label = null, 
            string tooltip = null,
            EventCallback<ChangeEvent<int>> onValueChangedCurrent = null,
            EventCallback<ChangeEvent<int>> onValueChangedMax = null
            )
        {
            VisualElement element = new VisualElement();

            VisualElement currentSection = changeCurrent ? NumberElements.CreateIntElement(current, null, onValueChangedCurrent) : TextElements.CreateTextElement(current.ToString());
            var middleSection = TextElements.CreateTextElement("/");
            VisualElement maxSection = changeMax ? NumberElements.CreateIntElement(max, null, onValueChangedMax) : TextElements.CreateTextElement(max.ToString());

            if(label != null)
                element.Add(TextElements.CreateTextElement(label));

            var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Inspector/stylesheet.uss");

            VisualElement subSection = new VisualElement();
            subSection.Add(currentSection);
            subSection.Add(middleSection);
            subSection.Add(maxSection);
            subSection.AddToClassList("rowLayout");
            subSection.AddToClassList("formatSize");
            if (styleSheet != null)
                subSection.styleSheets.Add(styleSheet);

            element.Add(subSection);
            element.AddToClassList("rowLayout");
            element.AddToClassList("formatSize");
            if (styleSheet != null)
                element.styleSheets.Add(styleSheet);

            if(tooltip != null)
                element.tooltip = tooltip;

            return element;
        }

        
    }
}

#endif
