#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class SlotDebug
    {
        VisualElement element;
        Slot slot;

        public VisualElement CreateState(Slot service)
        {
            element = new VisualElement();
            slot = service;
            Create();

            return element;
        }

        public void Create()
        {
            element.AddClasses("groupBreak");

            var title = TextElements.CreateTextElement(SlotText.DEBUG_TITLE);
            title.AddClasses("title02");

            element.Add(title);

            element.Add(ObjectElements.CreateObjectField(
               slot.GetCarriedObj(),
               typeof(Item),
               SlotText.DEBUG_ITEM_TEXT,
               callback => {
                   var currentItem = slot.GetCarriedObj();

                   if(currentItem != null)
                       ObjectManipulation.Destory(currentItem.gameObject);

                   if (callback.newValue == null)
                       return;

                   var itemPrefab = (Item)callback.newValue;
                   var gameObject = GameObject.Instantiate(itemPrefab.gameObject, slot.transform);
                   var itemComponent = gameObject.GetComponent<Item>();

                   slot.SetInUse(itemComponent, new POISearch(slot.slotType)); },
               false,
               SlotText.DEBUG_ITEM_TOOLTIP,
               true
            ));
        }

    }
}

#endif
