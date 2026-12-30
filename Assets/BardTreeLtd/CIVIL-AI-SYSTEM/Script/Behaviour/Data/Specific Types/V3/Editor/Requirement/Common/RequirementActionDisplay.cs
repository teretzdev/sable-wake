#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class RequirementActionDisplay : RequirementBaseDisplay
    {

        protected RequirementAction data;

        public RequirementActionDisplay()
        {
            size = new Vector2(300, 80);
        }

        public override VisualElement Display(UIToolkitFlowchartGraph flowchart, Node currentNode, RequirementData data, RequirementWindow widget)
        {
            RequirementAction requirementAction = (RequirementAction)data;
            VisualElement visualElement = new VisualElement();

            var animationElement = ObjectElements.CreateObjectField(requirementAction.customAnimation, new AnimationClip().GetType(), "Animation",
                callback => requirementAction.customAnimation = (AnimationClip)callback.newValue);

            var waitTimeElement = NumberElements.CreateFloatElement(requirementAction.waitTime, "Wait Time",
                callback => requirementAction.waitTime = callback.newValue);

            VisualElement deleteButton = EditorSystem.Utilities.Elements.Element.CreateButton("Remove Requirement", () => widget.DeleteRequirement());

            visualElement.Add(animationElement);
            visualElement.Add(waitTimeElement);
            visualElement.Add(deleteButton);

            return visualElement;
        }
    }
}
#endif