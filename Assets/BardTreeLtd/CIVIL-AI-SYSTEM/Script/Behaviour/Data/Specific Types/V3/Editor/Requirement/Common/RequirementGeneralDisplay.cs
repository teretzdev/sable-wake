#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Items;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class RequirementGeneralDisplay : RequirementBaseDisplay
    {
        List<PossibleWorkItem> subNodes = new List<PossibleWorkItem>();
        static List<string> shortHandOp = WorkplaceStateDisplay.GetShortHandOperator();
        int currentSubNode = 0;

        RequirementWindow widget;

        public RequirementGeneralDisplay()
        {
            size = new Vector2(400, 240);
        }

        private void SetupLocalVars(UIToolkitFlowchartGraph flowchart, Node currentNode)
        {
            subNodes = new List<PossibleWorkItem>();
            subNodes.Add(new PossibleWorkItem("", "None"));
            subNodes.AddRange(WorkplaceStateDisplay.GetPossibleWork(flowchart, currentNode));
        }

        public override VisualElement Display(UIToolkitFlowchartGraph flowchart, Node currentNode, RequirementData data, RequirementWindow widget)
        {
            this.widget = widget;

            SetupLocalVars(flowchart, currentNode);

            RequirementGeneral requirementGeneral = (RequirementGeneral)data;
            requirementGeneral.itemNeeded ??= new BardTreeLtd.Shared.Utils.Base.Unity.NullableValueInt(null);

            currentSubNode = subNodes.FindIndex(
                entry => entry.id == requirementGeneral.workPlaceStateRequirment.GetSubNode()?.id
            );

            if(currentSubNode == -1)
            {
                currentSubNode = 0;
            }

            VisualElement element = new VisualElement();

            var timeSection = new VisualElement();

            VisualElement timeToggle = EditorSystem.Utilities.Elements.Element.CreateToggle(requirementGeneral.timeWindow.IsEnabled(), "Enabled",
                callback => requirementGeneral.timeWindow.setEnable(callback.newValue));
            VisualElement checkin = ElementGroup.CreateTwoSliderTimeGroup(
                requirementGeneral.timeWindow.GetStartTime(),
                requirementGeneral.timeWindow.GetEndTime(), 
                "Within", "Start", "End",
                callback => requirementGeneral.timeWindow.SetStartTime((int)callback.newValue),
                callback => requirementGeneral.timeWindow.SetEndTime((int)callback.newValue)
            );

            timeSection.AsDataContainer();
            timeSection.Add(TextElements.CreateTextElement("Time"));
            timeSection.Add(timeToggle);
            timeSection.Add(checkin);


            var itemNameCollection = SettingsLoader.GetModuleSettings()?.GetItemNameCollection();
            VisualElement item = ItemElements.CreateItemNameDropdownWithNone(
                requirementGeneral.itemNeeded.HasValue ? requirementGeneral.itemNeeded.Value + 1 : 0,
                callback => requirementGeneral.itemNeeded = new BardTreeLtd.Shared.Utils.Base.Unity.NullableValueInt(
                    callback.newValue == "None" ? null : itemNameCollection?.GetId(callback.newValue)
                ),
                false
            );
            var list = new List<string>();

            for (int i = 0; i < subNodes.Count; i++)
            {
                list.Add(subNodes[i].name);
            }

            VisualElement workplaceState = WorkplaceGroup.CreateWorkPlaceStateGroup
            (
                "Workplace State",
                requirementGeneral.workPlaceStateRequirment.isEnabled(),
                requirementGeneral.workPlaceStateRequirment.getNumberOfWorkers(),
                (int)requirementGeneral.workPlaceStateRequirment.getOperator() + 2,
                currentSubNode,
                list.ToArray(),
                callback => requirementGeneral.workPlaceStateRequirment.setEnable(callback.newValue),
                callback => requirementGeneral.workPlaceStateRequirment.setNumberOfWorkers(callback.newValue),
                callback => requirementGeneral.workPlaceStateRequirment.setOperator(shortHandOp.IndexOf(callback.newValue) ),
                callback =>
                {
                    for (int index = 0; index < subNodes.Count; index++)
                    {
                        if (subNodes[index].name == callback.newValue)
                        {
                            currentSubNode = index;
                            requirementGeneral.workPlaceStateRequirment.SetSubNode(flowchart.FindNodebyID(subNodes[index].id).GetData());
                            return;
                        }
                    }
                    currentSubNode = 0;
                }
            );

            VisualElement deleteButton = EditorSystem.Utilities.Elements.Element.CreateButton("Remove Requirement", () => widget.DeleteRequirement());

            // Add all to parent
            element.Add(item);
            element.Add(timeSection);
            element.Add(workplaceState);
            element.Add(deleteButton);


            return element;
        }
    }
}

#endif
