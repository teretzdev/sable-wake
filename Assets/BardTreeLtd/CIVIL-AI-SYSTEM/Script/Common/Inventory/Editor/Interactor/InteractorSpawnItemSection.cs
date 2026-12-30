#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class InteractorSpawnItemSection
    {
        public static VisualElement Create(EditorInspectorInterface<Interactor> properties)
        {
            var element = new VisualElement();
            element.AddClasses("groupBreak");

            var propertyObj = properties.GetObjClass();

            var title = TextElements.CreateTextElement(InteractorText.INTERACTOR_SPAWN_ITEM_TITLE);
            title.AddClasses("title02");

            var section = new VisualElement();
            section.AddClasses("ident01");

            var desc = TextElements.CreateTextElement(InteractorText.INTERACTOR_SPAWN_ITEM_DESCRIPTION);
            section.Add(desc);

            var enableFeature = Element.CreateToggle(
                    properties.GetValue<bool>(nameof(propertyObj.AllowSetActive)),
                    InteractorText.INTERACTOR_SPAWN_ITEM_ENABLED,
                    callback => {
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
            element.Add(section);

            return element;
        }

        private static void UpdateOnFeatureEnable(bool value, VisualElement root, EditorInspectorInterface<Interactor> properties)
        {
            var propertyObj = properties.GetObjClass();
            var enableFeatureSection = root.Q("Enable Feature");
            EditorDisplayHelper.UpdateElement(value, "Object To Spawn", CreateObjectToSpawnElement(properties, enableFeatureSection.parent), enableFeatureSection.parent);
            EditorDisplayHelper.UpdateElement(value, "Spawn Item On Active Element", CreateSpawnItemOnActiveElement(properties, enableFeatureSection.parent), enableFeatureSection.parent);
        }


        private static VisualElement CreateSpawnItemOnActiveElement(EditorInspectorInterface<Interactor> properties, VisualElement section)
        {
            var propertyObj = properties.GetObjClass();
            var spawnItemOnActiveElement = Element.CreateToggle(
                    properties.GetValue<bool>(nameof(propertyObj.OnActive)),
                    InteractorText.INTERACTOR_SPAWN_ITEM_ON_ACTIVE,
                    callback => { properties.UpdateProperty<bool>(nameof(propertyObj.OnActive), callback.newValue); }
                );
            spawnItemOnActiveElement.name = "Spawn Item On Active Element";

            return spawnItemOnActiveElement;
        }

        private static VisualElement CreateObjectToSpawnElement(EditorInspectorInterface<Interactor> properties, VisualElement section)
        {
            var propertyObj = properties.GetObjClass();
            var objectToSpawn = ObjectElements.CreateObjectField(
               properties.GetValue<GameObject>(nameof(propertyObj.Spawn)),
               Type.GetType("UnityEngine.GameObject, UnityEngine"),
               InteractorText.INTERACTOR_SPAWN_ITEM_ITEM,
                callback => {
                    properties.UpdateProperty<GameObject>(nameof(propertyObj.Spawn), (GameObject)callback.newValue);
                },
               true
            );
            objectToSpawn.name = "Object To Spawn";

            return objectToSpawn;
        }

    }
}

#endif