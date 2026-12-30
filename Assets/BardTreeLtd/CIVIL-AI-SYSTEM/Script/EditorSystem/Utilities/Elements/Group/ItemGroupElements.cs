#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Common.POISystem.Editor;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Items;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group
{
    public class ItemGroupElements 
    {
        public static VisualElement CreateItemField(string sectionName,
            int name,
            int type,
            int ownership,
            bool inUse,
            bool reserved,
            bool reset,
            int? slotTypeRequired,
            EventCallback<ChangeEvent<string>> onValueChangedName,
            EventCallback<ChangeEvent<string>> onValueChangedType,
            EventCallback<ChangeEvent<string>> onValueChangedOwnership,
            EventCallback<ChangeEvent<bool>> onValueChangedReserved,
            EventCallback<ChangeEvent<bool>> onValueChangedInUse,
            EventCallback<ChangeEvent<bool>> onValueChangedReset,
            EventCallback<ChangeEvent<string>> onValueChangedSlotTypeRequired,
            IModuleSettings moduleSettings
        )
        {
            VisualElement element = new VisualElement();
            element.name = sectionName;

            var titleField = TextElements.CreateTextElement(sectionName);

            var nameField = ItemElements.CreateItemNameDropdownWithNone(
                name,
                onValueChangedName,
                true
            );

            var typeField = ItemElements.CreateItemTypeDropdownWithNone(
                type,
                onValueChangedType,
                true
            );

            var ownershipField = Element.CreateDropDownField(ownership, "Item Ownership", System.Enum.GetNames(typeof(OWNERSHIP)), onValueChangedOwnership);

            var setReserved = Element.CreateToggle(reserved, "Set Reserved", onValueChangedReserved);

            var setInUse = Element.CreateToggle(inUse, "Set In Use", onValueChangedInUse);

            var setNoResetInUse = Element.CreateToggle(reset, "No Reset of Item in Use", onValueChangedReset);

            var slotType = POIElements.CreateSlotDropdownWithAny(
                slotTypeRequired,
                onValueChangedSlotTypeRequired,
                "Inventory",
                true
            );

            element.Add(titleField);
            element.Add(nameField);
            element.Add(typeField);
            element.Add(ownershipField);
            element.Add(setReserved);
            element.Add(setInUse);
            element.Add(setNoResetInUse);
            element.Add(slotType);

            element.AddToClassList("ds-node__custom-data-container");

            return element;
        }

        public static VisualElement CreateOutputField(
            string name, 
            GameObject item, 
            EventCallback<ChangeEvent<UnityEngine.Object>> onValueChanged,
            bool consumeActiveItem,
            EventCallback<ChangeEvent<bool>> onValueChangedConsumeActiveItem
            )
        {
            VisualElement element = new VisualElement();

            TextElement titleField = TextElements.CreateTextElement(name);

            var objectField = ObjectElements.CreateObjectField(item, typeof(ItemSystem.Item), "Item", onValueChanged);

            var consumeActiveItemField = Element.CreateToggle(consumeActiveItem, "Consume Active Item", onValueChangedConsumeActiveItem);

            element.Add(titleField);
            element.Add(objectField);
            element.Add(consumeActiveItemField);

            element.AddToClassList("ds-node__custom-data-container");

            return element;
        }

        public static VisualElement CreateItemList(
            IBuildingService buildingService,
            string? title = null,
            string? titleTooltip = null,
            bool sceneItemsAllowed = false
        )
        {
            VisualElement element = new VisualElement();
            element.AddStyleSheets("Inspector/stylesheet.uss");

            if (title != null)
            {
                var itemListTitle = TextElements.CreateTextElement(title, null, titleTooltip);
                itemListTitle.AddClasses("title02");
                element.Add(itemListTitle);
            }

            var widget = ItemWidget.Create(buildingService, sceneItemsAllowed);
            widget.AddClasses("ident02");
            element.Add(widget);

            return element;
        }
    }
}
#endif
