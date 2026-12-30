#if UNITY_EDITOR
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group
{
    public class WeightingGroup
    {
        public static VisualElement CreateWeightingElement(bool showLocalWeighting, float globalValue, float localValue,
            EventCallback<ChangeEvent<float>> onValueChangedGlobal = null,
            EventCallback<ChangeEvent<float>> onValueChangedLocal = null)
        {
            var element = new VisualElement();

            TextElement titleField = TextElements.CreateTextElement("Weighting");

            var global = NumberElements.CreateSlider(globalValue, 0, 1, "Global", onValueChangedGlobal);
            var local = NumberElements.CreateSlider(localValue, 0, 1, "Local", onValueChangedLocal);

            element.Add(titleField);
            element.Add(global);

            if (showLocalWeighting)
            {
                element.Add(local);
            }

            element.AddToClassList("ds-node__custom-data-container");

            return element;
        }
    }
}
#endif