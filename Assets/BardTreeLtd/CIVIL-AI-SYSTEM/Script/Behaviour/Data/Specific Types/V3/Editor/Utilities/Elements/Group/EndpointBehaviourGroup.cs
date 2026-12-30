#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public static class EndpointBehaviourGroup
    {
        public static VisualElement CreateEndpointBehaviour(ActionNode node,
            UIToolkitFlowchartGraph graphView,
            EndpointBehaviour data,
            bool collapsed = true
            )
        {
            var element = new VisualElement();
            element.name = "endpointElement";

            var titleField = TextElements.CreateTextElement("Endpoint Behaviour");
            var poiActionBehaviour = EditorSystem.Utilities.Elements.Element.CreateToggle(
                data.poiAction,
                "POI Action", 
                callback => {
                    data.poiAction = callback.newValue;

                    if (callback.previousValue != callback.newValue)
                    {
                        if (element == null || element.parent == null)
                            return;

                        EditorDisplayHelper.ReplaceElementUsingName(
                            element.parent, 
                            element.name, 
                            CreateEndpointBehaviour(node, graphView, data, collapsed)
                        );
                    }
                }
            );

            element.Add(titleField);
            element.Add(poiActionBehaviour);

            if (data.poiAction)
            {
                POIActionDisplay(element, data);
            }
            else
            {
                EndpointBehaviourDisplay(element, data, collapsed, node, graphView);
            }

            element.AsDataContainer();

            return element;
        }

        public static VisualElement CreateEndpointBehaviour(
            EndpointBehaviour data,
            bool collapsed = true
            )
        {
            var element = new VisualElement();

            var titleField = TextElements.CreateTextElement("Endpoint Behaviour");
            var lengthSetElement = new VisualElement();
            var animations = AnimationGroup.CreateAnimationGroup(data.dynamicAnimationGroup, collapsed);

            element.Add(titleField);
            EndpointBehaviourDisplay(element, data, collapsed);

            element.AsDataContainer();

            return element;
        }

        public static void CreateLengthSetElement(
            EndpointBehaviour data,
            VisualElement parent,
            int elementToReplace
        )
        {
            if (parent.ElementAt(elementToReplace) != null)
            {
                parent.RemoveAt(elementToReplace);
            }

            var lengthEnforcement = data.GetLengthEnforcementMode();
            var element = new VisualElement();
            VisualElement forcedLengthRange = null;
            VisualElement lengthInput = null;

            forcedLengthRange = EditorSystem.Utilities.Elements.Element.CreateDropDownField(
                (int)lengthEnforcement, 
                "Length Enforce Mode", 
                System.Enum.GetNames(typeof(LENGTH_ENFORCEMENT_MODE)),
                callback => {
                    LENGTH_ENFORCEMENT_MODE newValue = (LENGTH_ENFORCEMENT_MODE)System.Enum.Parse(typeof(LENGTH_ENFORCEMENT_MODE), callback.newValue);
                    switch (newValue)
                    {
                        case LENGTH_ENFORCEMENT_MODE.POINT:
                            data.SetLengthAim(0);
                            break;
                        case LENGTH_ENFORCEMENT_MODE.RANGE:
                            data.SetLengthAim(0, 0);
                            break;
                        case LENGTH_ENFORCEMENT_MODE.FREE:
                            data.ClearSetLengthAim();
                            break;
                    }

                    data.lengthEnforcementMode = newValue;

                    CreateLengthSetElement(data, parent, elementToReplace);
                });
            forcedLengthRange.tooltip = "Free: Length dictated by clips \nPoint: Length aimed for a certain length \nRange: Length aimed to be within a certain band";

            switch (lengthEnforcement)
            {
                case LENGTH_ENFORCEMENT_MODE.POINT:
                    lengthInput = NumberElements.CreateFloatElement(data.GetLengthAim()[0], "Exact Length",
                        callback => {
                            data.SetLengthAim(callback.newValue);
                        }
                    );
                    break;
                case LENGTH_ENFORCEMENT_MODE.RANGE:
                    lengthInput = NumberElements.CreateSliderMinMax(0f, 0f, 0, 500, "Range Length",
                        callback => {
                            data.SetLengthAim(callback.newValue.x, callback.newValue.y);
                        }
                     );
                    break;
            }

            element.Add(forcedLengthRange);
            element.Add(lengthInput);

            parent.Insert(elementToReplace, element);
        }

        private static void EndpointBehaviourDisplay(
            VisualElement element,
            EndpointBehaviour data,
            bool collapsed = true,
            ActionNode node = null,
            UIToolkitFlowchartGraph graphView = null
        )
        {
            var lengthSetElement = new VisualElement();
            var animations = AnimationGroup.CreateAnimationGroup(data.dynamicAnimationGroup, collapsed, node, graphView);

            element.Add(lengthSetElement);
            CreateLengthSetElement(data, element, element.childCount - 1);
            element.Add(animations);
        }

        private static void POIActionDisplay(
             VisualElement element,
             EndpointBehaviour data
        )
        {
            var poiAction = SettingsLoader.GetModuleSettings().GetPOITypeGroupRepository().GetCollection("Action");

            var dropdownActionMenu = EditorSystem.Utilities.Elements.Element.CreateDropDownField(
                data.actionId,
                "Action",
                poiAction.GetKeys(),
                callback => {
                    data.actionId = poiAction.GetId(callback.newValue).Value;
                },
                "Will use the Item POI (point of interest) endpoint behaviour"
            );

            element.Add(dropdownActionMenu);
        }
    }
}
#endif
