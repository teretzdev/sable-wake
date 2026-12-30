#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class ItemProperties
    {
        public static VisualElement Create(EditorInspectorInterface<Item> properties, IModuleSettings moduleSettings)
        {
            var nameCollection = moduleSettings.GetItemNameCollection();
            var typeCollection = moduleSettings.GetItemTypeCollection();
            var sizeCollection = moduleSettings.GetItemSizeCollection();

            var element = new VisualElement();

            var propertyObj = properties.GetObjClass();

            var nameSelection = EditorSystem.Utilities.Elements.Items.ItemElements.CreateItemNameDropdown(
                properties.GetValue<int>(nameof(propertyObj.nameKey)),
                callback => {
                    int? value = nameCollection.GetId(callback.newValue);

                    if (value.HasValue)
                        properties.UpdateProperty(nameof(propertyObj.nameKey), value.Value);
                },
                false,
                ItemText.ITEM_NAME,
                ItemText.ITEM_NAME_DESCRIPTION
            );

            var typeSelectionValue = properties.GetValue<NullableValueInt>(nameof(propertyObj.typeKey));
            if (typeSelectionValue == null && propertyObj.typeKey != null)
            {
                typeSelectionValue = propertyObj.typeKey;
                properties.UpdateProperty(nameof(propertyObj.typeKey), typeSelectionValue);
            }

            var typeOptions = typeCollection.GetKeys().ToList();
            var selectedTypeName = typeSelectionValue != null && typeSelectionValue.HasValue
                ? typeCollection.GetById(typeSelectionValue.Value)
                : null;
            var selectedTypeIndex = selectedTypeName != null
                ? typeOptions.IndexOf(selectedTypeName) + 1
                : 0;

            var typeSelection = EditorSystem.Utilities.Elements.Items.ItemElements.CreateItemTypeDropdownWithNone(
                selectedTypeIndex,
                callback => {
                    if(callback.newValue == "None")
                    {
                        properties.UpdateProperty<NullableValueInt>(nameof(propertyObj.typeKey), new NullableValueInt(null));
                        return;
                    }

                    int? value = typeCollection.GetId(callback.newValue);
                    properties.UpdateProperty<NullableValueInt>(nameof(propertyObj.typeKey), new NullableValueInt(value.Value));
                },
                false,
                ItemText.ITEM_TYPE,
                ItemText.ITEM_TYPE_DESCRIPTION
            );

            var sizeSelection = EditorSystem.Utilities.Elements.Items.ItemElements.CreateItemSizeDropdown(
                properties.GetValue<int>(nameof(propertyObj.sizeKey)),
                callback => {
                    int? value = sizeCollection.GetId(callback.newValue);

                    if (value.HasValue)
                        properties.UpdateProperty<int>(nameof(propertyObj.sizeKey), value.Value);
                },
                false,
                ItemText.ITEM_SIZE_NAME,
                ItemText.ITEM_SIZE_DESCRIPTION
            );

            var quantity = NumberElements.CreateIntElement(
                properties.GetValue<int>(nameof(propertyObj.quanity)), 
                ItemText.ITEM_QUANTITY_NAME, 
                callback => {
                    properties.UpdateProperty(nameof(propertyObj.quanity), callback.newValue);
                }
            );

            // Animator
            var animator = ObjectElements.CreateObjectField(
               properties.GetValue<Animator>(nameof(propertyObj.animator)),
               Type.GetType("UnityEngine.Animator, UnityEngine"),
               ItemText.ITEM_ANIMATOR_NAME,
               callback => {
                   properties.UpdateProperty(nameof(propertyObj.animator), (Animator)callback.newValue);
               },
               true,
               ItemText.ITEM_ANIMATOR_DESCRIPTION
           );

            var useSpot = ObjectElements.CreateObjectField(
               properties.GetValue<Transform>(nameof(propertyObj.useSpot)),
               typeof(Transform),
               ItemText.ITEM_USE_SPOT_NAME,
               callback => {
                   properties.UpdateProperty(nameof(propertyObj.useSpot), (Transform)callback.newValue);
               },
               true,
               ItemText.ITEM_USE_SPOT_DESCRIPTION
           );

            element.Add(nameSelection);
            element.Add(typeSelection);
            element.Add(sizeSelection);
            element.Add(quantity);
            element.Add(animator);
            element.Add(useSpot);

            return element;
        }

    }
}

#endif
