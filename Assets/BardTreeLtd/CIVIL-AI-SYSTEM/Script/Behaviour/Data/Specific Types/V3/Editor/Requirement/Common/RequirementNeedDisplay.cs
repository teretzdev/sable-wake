#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Menu;
using UnityEngine;
using UnityEngine.UIElements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Items;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class RequirementNeedDisplay : RequirementBaseDisplay
    {

        public RequirementNeedDisplay()
        {
            size = new Vector2(300, 120);
        }

        public override VisualElement Display(UIToolkitFlowchartGraph flowchart, Node currentNode, RequirementData data, RequirementWindow widget)
        {
            RequirementNeed requirementNeed = (RequirementNeed)data;
            requirementNeed.itemType ??= new BardTreeLtd.Shared.Utils.Base.Unity.NullableValueInt(null);
            VisualElement visualElement = new VisualElement();

            Need needData = (Need)currentNode.GetData();

            var range = ElementGroup.CreateTwoSliderGroup(
                requirementNeed.band[0], requirementNeed.band[1], 
                "Within Range",
                "Min",
                needData.range[0],
                needData.range[1],
                "Max",
                needData.range[0],
                needData.range[1],
                callback => { if (Validators.IsWithinBand(callback.newValue, requirementNeed.maxBand)) { requirementNeed.band[0] = callback.newValue; }; },
                callback => { if (Validators.IsWithinBand(callback.newValue, requirementNeed.maxBand)) { requirementNeed.band[1] = callback.newValue; }; }
            );

            var itemTypeCollection = SettingsLoader.GetModuleSettings()?.GetItemTypeCollection();
            VisualElement itemType = ItemElements.CreateItemTypeDropdownWithNone(
                requirementNeed.itemType.HasValue ? requirementNeed.itemType.Value + 1 : 0,
                callback => requirementNeed.itemType = new BardTreeLtd.Shared.Utils.Base.Unity.NullableValueInt(
                    callback.newValue == "None" ? null : itemTypeCollection?.GetId(callback.newValue)
                ),
                false,
                "Item Type"
            );

            VisualElement deleteButton = EditorSystem.Utilities.Elements.Element.CreateButton("Remove Requirement", () => widget.DeleteRequirement());

            visualElement.Add(range);
            visualElement.Add(itemType);
            visualElement.Add(deleteButton);

            return visualElement;
        }

    }
}

#endif
