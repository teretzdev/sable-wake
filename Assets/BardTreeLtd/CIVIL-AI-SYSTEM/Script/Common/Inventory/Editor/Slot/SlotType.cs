#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Common.POISystem.Editor;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class SlotType
    {
        public static VisualElement Create(EditorInspectorInterface<Slot> properties, CivilAIModuleSettings moduleSettings)
        {
            var element = new VisualElement();

            var title = TextElements.CreateTextElement(SlotText.SLOT_TYPE_TITLE);
            title.AddClasses("title02");

            element.Add(title);

            var propertyObj = properties.GetObjClass();

            var slotType = POIElements.CreateSlotDropdown(
                properties.GetValue<int>(nameof(propertyObj.slotType)),
                callback => {
                    var poiTypeCollection = SettingsLoader
                        .GetModuleSettings()
                        .GetPOITypeGroupRepository()
                        .GetCollection("Inventory");
                    var id = poiTypeCollection.GetId(callback.newValue);

                    if(id.HasValue)
                        properties.UpdateProperty<int>(nameof(propertyObj.slotType), id.Value); 
                },
                "Inventory"
            );

            element.Add(slotType);

            return element;
        }

    }
}

#endif
