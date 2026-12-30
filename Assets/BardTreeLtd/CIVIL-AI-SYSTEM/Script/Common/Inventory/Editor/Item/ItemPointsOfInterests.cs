#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.Common.POISystem.Editor;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class ItemPointsOfInterests
    {
        public static VisualElement CreateState(EditorInspectorInterface<Item> properties, Item service)
        {
            var element = new VisualElement();
            element.AddClasses("groupBreak");

            var title = TextElements.CreateTextElement(ItemText.ITEM_POINT_OF_INTEREST_SECTION_NAME);
            title.AddClasses("title02");

            element.Add(title);

            var propertyObj = properties.GetObjClass();

            var poiDisplay = new VisualElement();

            if (service.poiCollection == null)
                service.poiCollection = new POICollectionService();

            poiDisplay.Add(CreateInventoryDisplay(properties, service));
            poiDisplay.Add(CreateActionDisplay(properties, service));


            element.Add(title);
            element.Add(poiDisplay);



            return element;
        }

        private static VisualElement CreateInventoryDisplay(EditorInspectorInterface<Item> properties, Item service)
        {
            var element = new VisualElement();
            element.AddClasses("ident02");
            var propertyObj = properties.GetObjClass();

            var poiCollection = properties.GetValue<POICollectionService>(nameof(propertyObj.poiCollection));
            if (poiCollection == null)
            {
                poiCollection = new POICollectionService();
                service.poiCollection = poiCollection;
                properties.UpdateProperty(nameof(propertyObj.poiCollection), poiCollection);
            }

            var poiInventoryDisplay = POIWidget<Item>.Create(
                poiCollection,
                new POI(),
                properties,
                "Inventory"
            );

            var title = TextElements.CreateTextElement("Inventory");
            title.AddClasses("title02");

            element.Add(title);
            element.Add(poiInventoryDisplay);

            return element;
        }

        private static VisualElement CreateActionDisplay(EditorInspectorInterface<Item> properties, Item service)
        {
            var element = new VisualElement();
            element.AddClasses("ident02");
            var propertyObj = properties.GetObjClass();

            var poiActionCollection = properties.GetValue<POICollectionService>(nameof(propertyObj.poiActionCollection));

            if (poiActionCollection == null)
            {
                poiActionCollection = new POICollectionService();
                service.poiActionCollection = poiActionCollection;
                properties.UpdateProperty(nameof(propertyObj.poiActionCollection), poiActionCollection);
            }

            var poiActionDisplay = POIWidget<Item>.Create(
                poiActionCollection,
                new POI(),
                properties,
                "Action"
            );

            var title = TextElements.CreateTextElement("Action");
            title.AddClasses("title02");

            element.Add(title);
            element.Add(poiActionDisplay);

            VisualElement actionEndpointDisplay = new VisualElement();
            actionEndpointDisplay.name = "poiActionEndpointDisplay";

            poiActionDisplay.selectionChanged += entry =>
            {
                CreateActionEndpointDisplay(poiActionCollection, poiActionDisplay, element, service);
            };

            element.Add(actionEndpointDisplay);
            CreateActionEndpointDisplay(poiActionCollection, poiActionDisplay, element, service);


            return element;
        }

        private static void CreateActionEndpointDisplay(POICollectionService poiActionCollection, ListView poiActionDisplay, VisualElement parent, Item service)
        {
            VisualElement element = new VisualElement();
            element.name = "poiActionEndpointDisplay";

            if (poiActionDisplay.selectedIndex < 0 || poiActionDisplay.selectedIndex >= poiActionCollection.GetAllPOIs().Count())
            {
                element.Add(TextElements.CreateTextElement("No Endpoint Selected"));
                EditorDisplayHelper.ReplaceElementUsingName(parent, element.name, element);
                return;
            }

            var selected = poiActionCollection.GetAllPOIs()[poiActionDisplay.selectedIndex];

            if (service != null && service.GetComponent<IMountService>() != null)
            {
                element.Add(BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Element.CreateToggle(
                    selected.IsPerformedStanding(),
                    ItemText.ITEM_POINT_OF_INTEREST_PERFORMED_STANDING_NAME,
                    callback =>
                    {
                        selected.SetPerformedStanding(callback.newValue);
                        EditorUtility.SetDirty(service);
                    },
                    ItemText.ITEM_POINT_OF_INTEREST_PERFORMED_STANDING_DESC));
            }

            var currentEndpointBehaviour = selected.GetEndpointBehaviour();

            var endpointBehaviourGroupDisplay = EndpointBehaviourGroup.CreateEndpointBehaviour(
                currentEndpointBehaviour,
                false
            );
            element.Add(endpointBehaviourGroupDisplay);

            EditorDisplayHelper.ReplaceElementUsingName(parent, element.name, element);
        }
    }
}

#endif
