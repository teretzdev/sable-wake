#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public static class NodeGroup
    {
        public static VisualElement CreateHeaderTitle(string id, string value)
        {
            VisualElement element = new VisualElement();

            TextElement idField = TextElements.CreateTextElement(id);
            TextElement valueField = TextElements.CreateTextElement(value);
            element.Add(idField);
            element.Add(valueField);

            return element;
        }

        public static VisualElement CreateUIConnections(Node node, UIToolkitFlowchartGraph graphView, bool collapsed = true)
        {
            var element = EditorSystem.Utilities.Elements.Element.CreateFoldout("Connections", collapsed);

            List<FlowchartConnection> data = node.GetConnections();

            ListView widget = OrderWidget.Create(node, graphView, data);

            element.Add(widget);

            return element;
        }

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

            element.AsDataContainer();

            return element;
        }
    }
}
#endif