#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class InteractorSetActiveSection
    {
        public static VisualElement Create(EditorInspectorInterface<Interactor> properties)
        {
            var element = new VisualElement();
            element.AddClasses("groupBreak");

            var propertyObj = properties.GetObjClass();

            var title = TextElements.CreateTextElement(InteractorText.INTERACTOR_SET_ACTIVE_TITLE);
            title.AddClasses("title02");

            var section = new VisualElement();
            section.AddClasses("ident02");

            var desc = TextElements.CreateTextElement(InteractorText.INTERACTOR_SET_ACTIVE_DESCRIPTION);
            desc.AddClasses("ident01");

            var enableFeature = Element.CreateToggle(
                    properties.GetValue<bool>(nameof(propertyObj.AllowSetActive)),
                    InteractorText.INTERACTOR_SET_ACTIVE_ENABLE,
                    callback =>
                    {
                        UpdateOnFeatureEnable(callback.newValue, section, properties);
                        properties.UpdateProperty<bool>(nameof(propertyObj.AllowSetActive), callback.newValue);
                    }
                );
            enableFeature.name = "Enable Feature";


            section.Add(enableFeature);
            UpdateOnFeatureEnable(
                properties.GetValue<bool>(nameof(propertyObj.AllowSetActive)),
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
            EditorDisplayHelper.UpdateElement(value, "Change Once Cycle", CreateChangeOnceElement(properties, enableFeatureSection.parent), enableFeatureSection.parent);


            var enableChangeOnTrue = value == false ? false : properties.GetValue<bool>(nameof(propertyObj.AllowSetActiveOnceAnAction));
            UpdateOnChangeOnceCycle(enableChangeOnTrue, enableFeatureSection.parent, properties);
        }

        private static void UpdateOnChangeOnceCycle(bool value, VisualElement root, EditorInspectorInterface<Interactor> properties)
        {
            var enableFeatureSection = root.Q("Enable Feature");
            EditorDisplayHelper.UpdateElement(value, "Change On True", CreateChangeOnTrueElement(properties), enableFeatureSection.parent);
        }


        private static VisualElement CreateChangeOnceElement(EditorInspectorInterface<Interactor> properties, VisualElement section)
        {
            var propertyObj = properties.GetObjClass();
            var changeOnceCycle = Element.CreateToggle(
                    properties.GetValue<bool>(nameof(propertyObj.AllowSetActiveOnceAnAction)),
                    InteractorText.INTERACTOR_SET_ACTIVE_CHANGE_ONCE_CYCLE,
                    callback => {
                        UpdateOnChangeOnceCycle(callback.newValue, section, properties);
                        properties.UpdateProperty<bool>(nameof(propertyObj.AllowSetActiveOnceAnAction), callback.newValue);
                    }
                );
            changeOnceCycle.name = "Change Once Cycle";

            return changeOnceCycle;
        }

        private static VisualElement CreateChangeOnTrueElement(EditorInspectorInterface<Interactor> properties)
        {
            var propertyObj = properties.GetObjClass();
            var changeOnTrue = Element.CreateToggle(
                   properties.GetValue<bool>(nameof(propertyObj.AllowSetActiveOnceAnActionOnTrue)),
                   InteractorText.INTERACTOR_SET_ACTIVE_CHANGE_ON_TRUE,
                   callback => { properties.UpdateProperty<bool>(nameof(propertyObj.AllowSetActiveOnceAnActionOnTrue), callback.newValue); }
               );
            changeOnTrue.name = "Change On True";

            return changeOnTrue;
        }
    }
}

#endif