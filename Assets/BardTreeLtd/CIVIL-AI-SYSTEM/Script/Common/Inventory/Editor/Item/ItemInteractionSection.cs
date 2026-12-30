#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class ItemInteractionSection
    {
        public static VisualElement Create(Item service)
        {
            var element = new VisualElement();
            element.AddClasses("groupBreak");

            var title = TextElements.CreateTextElement(ItemText.ITEM_INTERACTOR_SECTION_NAME);
            title.AddClasses("title02");

            var interactors = InteractorWidget.Create(service.interactors, service.gameObject, service);

            element.Add(title);
            element.Add(interactors);

            return element;
        }

    }
}

#endif