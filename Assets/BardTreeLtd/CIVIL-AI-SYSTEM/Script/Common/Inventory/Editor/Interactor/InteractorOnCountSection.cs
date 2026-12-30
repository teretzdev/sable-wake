#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class InteractorOnCountSection
    {
        public static VisualElement Create(EditorInspectorInterface<Interactor> properties)
        {
            var element = new VisualElement();
            element.AddClasses("groupBreak");

            var propertyObj = properties.GetObjClass();

            var title = TextElements.CreateTextElement(InteractorText.INTERACTOR_ON_COUNT_TITLE);
            title.AddClasses("title02");

            var section = new VisualElement();
            section.AddClasses("ident02");

            var desc = TextElements.CreateTextElement(InteractorText.INTERACTOR_ON_COUNT_DESCRIPTION);
            desc.AddClasses("ident01");


            var enableFeatue = Element.CreateToggle(
                    properties.GetValue<bool>(nameof(propertyObj.OnCount)),
                    InteractorText.INTERACTOR_SET_ACTIVE_ENABLE,
                    callback => {
                        UpdateOnFeatureEnable(callback.newValue, section, properties);
                        properties.UpdateProperty<bool>(nameof(propertyObj.OnCount), callback.newValue); 
                    }
                );
            enableFeatue.name = "Enable Feature";

            section.Add(enableFeatue);
            UpdateOnFeatureEnable(
                properties.GetValue<bool>(nameof(propertyObj.OnCount)),
                section,
                properties
             );

            element.Add(title);
            element.Add(desc);
            element.Add(section);

            return element;
        }

        private static void UpdateOnFeatureEnable(bool value, VisualElement root, EditorInspectorInterface<Interactor> properties)
        {
            var propertyObj = properties.GetObjClass();
            var enableFeatureSection = root.Q("Enable Feature");
            EditorDisplayHelper.UpdateElement(value, "Count to Trigger", CreateCountToTriggerElement(properties, enableFeatureSection.parent), enableFeatureSection.parent);
        }


        private static VisualElement CreateCountToTriggerElement(EditorInspectorInterface<Interactor> properties, VisualElement section)
        {
            var propertyObj = properties.GetObjClass();
            var countToTrigger = NumberElements.CreateIntElement(
                    properties.GetValue<int>(nameof(propertyObj.CountToTrigger)),
                    InteractorText.INTERACTOR_ON_COUNT_COUNT_TO_TRIGGER,
                    callback => { properties.UpdateProperty<int>(nameof(propertyObj.CountToTrigger), callback.newValue); }
                );
            countToTrigger.name = "Count to Trigger";

            return countToTrigger;
        }

    }
}

#endif