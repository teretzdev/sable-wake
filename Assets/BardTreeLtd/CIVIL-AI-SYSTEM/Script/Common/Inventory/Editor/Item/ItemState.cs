#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class ItemState
    {
        VisualElement element;
        Item item;

        public VisualElement CreateState(Item service, long refreshRate)
        {
            element = new VisualElement();
            element.schedule.Execute(UpdateState).Every(refreshRate);
            item = service;

            return element;
        }

        public void Create()
        {
            element.AddClasses("groupBreak");

            var title = TextElements.CreateTextElement(ItemText.ITEM_STATE_SECTION_NAME);
            title.AddClasses("title02");

            element.Add(title);

            element.Add(EditorSystem.Utilities.Elements.Element.CreateToggle(
                    item.IsInUse(),
                    ItemText.ITEM_STATE_IN_USE_NAME,
                    callback => { item.SetInUse(callback.newValue); },
                    ItemText.ITEM_STATE_IN_USE_DESCRIPTION,
                    false
                ));

            element.Add(EditorSystem.Utilities.Elements.Element.CreateToggle(
                    item.IsReserved(),
                    ItemText.ITEM_STATE_RESERVED_NAME,
                    callback => { item.SetReserved(callback.newValue); },
                    ItemText.ITEM_STATE_RESERVED_DESCRIPTION,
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