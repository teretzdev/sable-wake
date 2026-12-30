#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.Shared.Utils.Editor.Unity;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class ColliderWidget
    {
        public static ListView Create(List<Collider> colliders, GameObject gameObject, UnityEngine.Object owner = null)
        {

            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                if (colliders == null || colliders.Count < i+1)
                    return;

                Collider entry = colliders[i];
                CreateRow(e, entry);
            };

            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = colliders,
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = true,
            };

            table.itemsRemoved += (items) => {
                
                foreach (var entry in items)
                {
                    var entity = colliders[entry];

                    ObjectManipulation.Destory(entity);
                }

                EditorChangeRecorder.MarkChanged(gameObject, owner);
            };

            table.itemsAdded += (items) => {
                var newItem = gameObject.AddComponent<BoxCollider>();
                colliders[colliders.Count - 1] = newItem;
                EditorChangeRecorder.MarkChanged(newItem, gameObject, owner);
            };

            void CreateRow(VisualElement element, Collider entry = null)
            {
                element.AddStyleSheets("Inspector/stylesheet.uss");
                element.AddClasses("rowLayoutFull");

                // Collider Type
                var typeSelection = Element.CreateDropDownField(
                    0,
                    BuildingText.ROOM_SELECT_TYPE,
                    getColliderSupportTypes(), callback =>
                    {
                        if (callback.previousValue == callback.newValue)
                            return;

                        ObjectManipulation.Destory(entry);
                        entry = CreateCollider(callback.newValue);
                        EditorChangeRecorder.MarkChanged(entry, gameObject, owner);
                    });
                typeSelection.name = "typeSelection";

                element.Insert(0, typeSelection);

                // Position
                var vector3 = Vector3Elements.CreateVector3(
                    entry.transform.position,
                    true,
                    callback => {
                        entry.transform.position = callback.newValue;
                        EditorChangeRecorder.MarkChanged(entry.transform, gameObject, owner);
                    }
                );

                // Select
                var selectionButton = Element.CreateButton("Select", () => {
                    Selection.activeGameObject = entry.gameObject;
                    SceneView.FrameLastActiveSceneView();
                });
                selectionButton.AddStyleSheets("Inspector/stylesheet.uss");

                element.Insert(1, selectionButton);
            }

            string[] getColliderSupportTypes()
            {
                return new string[] { "Box Collider", "Sphere Collider" };
            }

            Collider CreateCollider(string type)
            {
                string[] types = getColliderSupportTypes();

                switch (type)
                {
                    case "Box Collider":
                        return gameObject.AddComponent<BoxCollider>();
                    case "Sphere Collider":
                        return gameObject.AddComponent<SphereCollider>();
                    default:
                        throw new NotImplementedException();
                }
            }

            return table;
        }
    }
}
#endif
