#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using System;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.POISystem.Editor
{
    public static class POIWidget<T>
    {
        const string ACTION_SPOT_TOOLTIP =
            "Where an agent stands to perform this action. Leave empty to fall back to the "
            + "item's \"Use Spot\" child, and then to the item itself.";

        public static ListView Create(
            IPOICollectionService data, 
            IPOI newInstance, 
            EditorInspectorInterface<T> editorInspectorInterface,
            string poiCollection
        )
        {
            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                IPOIService entry = null;
                if (i < data.GetAllPOIs().Length)
                    entry = data.GetAllPOIs()[i];

                CreateRow(e, entry, i);
            };

            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = data.GetAllPOIs(),
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = true,
            };

            table.itemsAdded += (items) => {
                data.Add(new POIService(newInstance));
                editorInspectorInterface.MarkChanged();
            };

            table.itemsRemoved += (items) => {
                var entries = data.GetAllPOIs();

                foreach (var entry in items)
                {
                    data.Remove(entries[entry]);
                }
                editorInspectorInterface.MarkChanged();
            };


            void CreateRow(VisualElement element, IPOIService service, int index)
            {
                element.Clear();
                element.style.flexDirection = FlexDirection.Row;
                var types = SettingsLoader
                    .GetModuleSettings()
                    .GetPOITypeGroupRepository()
                    .GetCollection(poiCollection);

                var typeElement = DropdownElements.CreateDropdownElement(
                    CurrentTypeName(types, service),
                    types.GetKeys(),
                    callback =>
                    {
                        var id = types.GetId(callback.newValue);

                        if (id.HasValue)
                        {
                            service.SetType(id.Value);
                            editorInspectorInterface.MarkChanged();
                        }
                    }
                  );
                element.Add(typeElement);

                switch (poiCollection)
                {
                    case "Inventory":
                        typeElement.style.width = Length.Percent(30);
                        CreateSpotField(element, service, 70);
                        break;
                    case "Action":
                        typeElement.style.width = Length.Percent(30);
                        CreateSpotField(element, service, 51, ACTION_SPOT_TOOLTIP);
                        CreateActionElements(element, service, index);
                        break;
                }
            }

            /// <summary>
            /// The name the POI's stored type maps to, so a row opens showing what it holds
            /// rather than whichever entry happens to sit first in the collection.
            /// </summary>
            /// <remarks>
            /// Matched over the keys rather than through GetById, which calls First and so
            /// throws for a type no longer present in the collection -- an id left behind by
            /// a renamed or deleted entry would take the whole inspector down with it.
            /// </remarks>
            string CurrentTypeName(POITypeCollection types, IPOIService service)
            {
                var keys = types.GetKeys();

                if (service != null)
                {
                    var type = service.GetTypeValue();

                    for (var i = 0; i < keys.Length; i++)
                    {
                        if (types.GetId(keys[i]) == type)
                            return keys[i];
                    }
                }

                return keys[0];
            }

            void CreateSpotField(VisualElement element, IPOIService service, int widthPercent, string tooltip = null)
            {
                var transformElement = ObjectElements.CreateObjectField(
                   service?.GetPosition(),
                   Type.GetType("UnityEngine.Transform, UnityEngine"),
                   "",
                   callback =>
                   {
                       var spot = (Transform)callback.newValue;

                       if (spot == null)
                       {
                           // SetPosition rejects null, so there is no way to clear a spot from
                           // here yet. Put the old value back rather than throw at the inspector.
                           (callback.currentTarget as ObjectField)?.SetValueWithoutNotify(service?.GetPosition());
                           return;
                       }

                       service?.SetPosition(spot);
                       editorInspectorInterface.MarkChanged();
                   },
                   true,
                   tooltip
                );
                transformElement.style.width = Length.Percent(widthPercent);
                element.Add(transformElement);
            }

            void CreateActionElements(VisualElement element, IPOIService service, int index)
            {
                var selectButton = Element.CreateButton("select", () =>
                {
                    var view = element.GetFirstAncestorOfType<ListView>();
                    view.SetSelection(index);
                });
                selectButton.style.width = Length.Percent(19);
                element.Add(selectButton);
            }

            return table;
        }

    }
}
#endif
