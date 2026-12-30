#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class SlotState
    {
        VisualElement element;
        Slot slot;

        public VisualElement CreateState(Slot service, long refreshRate)
        {
            element = new VisualElement();
            element.schedule.Execute(UpdateState).Every(refreshRate);
            slot = service;

            return element;
        }

        public void Create()
        {
            element.AddClasses("groupBreak");

            var title = TextElements.CreateTextElement(SlotText.STATE_TITLE);
            title.AddClasses("title02");

            element.Add(title);

            element.Add(ObjectElements.CreateObjectField(
               slot.GetCarriedObj(),
               typeof(Item),
               SlotText.STATE_ITEM_TEXT,
               null,
               true,
               SlotText.STATE_ITEM_TOOLTIP,
               false
            ));

            element.Add(NumberElements.CreateIntElement(
                slot.GetTotal(),
                SlotText.STATE_ITEM_TOTAL_TEXT,
                null,
                false
            ));
        }

        private void UpdateState()
        {
            element.Clear();
            Create();
        }

    }
}

#endif
