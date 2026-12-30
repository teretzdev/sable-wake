#if UNITY_EDITOR
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEditor;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class SlotSize
    {
        public static VisualElement Create(EditorInspectorInterface<Slot> properties, CivilAIModuleSettings moduleSettings)
        {
            var sizeCollection = moduleSettings.GetItemSizeCollection();

            var element = new VisualElement();

            var title = TextElements.CreateTextElement(SlotText.SLOT_SIZE_TITLE);
            title.AddClasses("title02");

            element.Add(title);

            var propertyObj = properties.GetObjClass();

            var sizeSelection = Element.CreateDropDownField(properties.GetValue<int>(nameof(propertyObj.itemSizeKey)), SlotText.SLOT_SIZE_TEXT, sizeCollection.GetKeys(), callback =>
            {
                int? value = sizeCollection.GetId(callback.newValue);

                if (value.HasValue)
                {
                    properties.UpdateProperty<int>(nameof(propertyObj.itemSizeKey), value.Value);
                }
            }, SlotText.SLOT_SIZE_TOOLTIP);

            var allowSmallerOption = Element.CreateToggle(
                    properties.GetValue<bool>(nameof(propertyObj.allowSmaller)),
                    SlotText.SLOT_SIZE_ALLOW_SMALLER_TEXT,
                    callback => { properties.UpdateProperty<bool>(nameof(propertyObj.allowSmaller), callback.newValue);  },
                    SlotText.SLOT_SIZE_ALLOW_SMALLER_TOOLTIP
                );

           
            element.Add(sizeSelection);
            element.Add(allowSmallerOption);

            return element;
        }

    }
}

#endif
