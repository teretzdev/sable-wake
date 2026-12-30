#if UNITY_EDITOR
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Common.Spawn.Inspector;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget.Common;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class CharacterPoolWidget
    {
        public static ListView Create(ICharacterPoolData data)
        {
            var moduleSettings = SettingsLoader.GetModuleSettings();
            AddWidget widget = null;

            List<string> dropdownSelection = new List<string> {
                "Prexisting",
                "New"
            };


            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                IPoolEntry[] entries = data.GetAll();

                if (entries == null || (entries.Length - 1) < i)
                    return;

                IPoolEntry entry = entries[i];

                CreateRow(e, entry);
            };

            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = data.GetAll(),
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = true,
            };

            table.itemsRemoved += (items) => {
                var entries = data.GetAll();

                foreach (var entry in items)
                {
                    var entity = entries[entry];
                    data.RemoveCharacter(entity);
                }

                EditorChangeRecorder.MarkChanged(data as UnityEngine.Object);
            };

            table.itemsAdded += (items) => {
                data.AddCharacter(moduleSettings.GetDefaultCharacter(), null);
                EditorChangeRecorder.MarkChanged(data as UnityEngine.Object);
            };

            void CreateRow(VisualElement element, IPoolEntry position = null)
            {
                element.Clear();
                element.AddStyleSheets("Inspector/stylesheet.uss");
                element.AddClasses("rowLayout");

                var characterGameObject = ObjectElements.CreateObjectField(
                   position.Get(),
                   Type.GetType("UnityEngine.GameObject, UnityEngine"),
                   CharacterPoolText.CHARACTER_POOL_GAMEOBJECT,
                   callback =>
                   {
                       position.Set((GameObject)callback.newValue);
                       EditorChangeRecorder.MarkChanged(data as UnityEngine.Object);
                   }
                );
                characterGameObject.name = "characterGameObject";
                characterGameObject.ElementAt(0).style.minWidth = 5;
                element.Add(characterGameObject);

                var conditionObject = position.GetRequirements().Length == 0 ? null : position.GetRequirements()[0];

                var conditionGameObject = ObjectElements.CreateObjectField(
                   conditionObject,
                   typeof(BardTreeLtd.CivilAiSystem.Common.Spawn.PoolEntryRequirement),
                   CharacterPoolText.CHARACTER_POOL_REQUIREMENT,
                   callback =>
                   {
                       position.SetRequirement(new PoolEntryRequirement[] { (PoolEntryRequirement)callback.newValue});
                       EditorChangeRecorder.MarkChanged(data as UnityEngine.Object);
                   }
                );
                conditionGameObject.name = "conditionGameObject";
                conditionGameObject.ElementAt(0).style.minWidth = 5;
                conditionGameObject.style.maxWidth = 250;
                element.Add(conditionGameObject);

                string conditionText = position.GetRequirements().Length == 0 ? "Add Condition" : "Edit Condition";

                var addSectionCondition = DropdownElements.CreateDropdownElement(conditionText, dropdownSelection, callback =>
                {
                    (callback.target as DropdownField).SetValueWithoutNotify(conditionText);

                    if (widget != null)
                    {
                        widget.Close();
                    }

                    widget = ScriptableObject.CreateInstance<AddWidget>();
                    widget.SetName($"{position.Get().name} - {conditionText}");

                    bool isPrexistingAddType = callback.newValue == "Prexisting";

                    widget.Init(typeof(PoolEntryRequirement), null, isPrexistingAddType, callback =>
                    {
                        if (callback.newValue != null)
                        {
                            bool shouldAdd = true;
                            foreach (var item in position.GetRequirements())
                            {
                                if (item == (PoolEntryRequirement)callback.newValue)
                                {
                                    shouldAdd = false; break;
                                }
                            }

                            if (shouldAdd)
                            {
                                position.SetRequirement(new PoolEntryRequirement[] { (PoolEntryRequirement)callback.newValue });
                                EditorChangeRecorder.MarkChanged(data as UnityEngine.Object);
                                //table.Rebuild();

                            }
                        }
                        widget.Close();

                    }, () => {
                        BardTreeLtd.CivilAiSystem.Common.Spawn.Inspector.ConditionAddWidget.CreateCondition(widget.GetNewItemName(), position);
                        EditorChangeRecorder.MarkChanged(data as UnityEngine.Object);
                        //table.Rebuild();
                        widget.Close();
                    });

                    widget.ShowUtility();
                });
                addSectionCondition.AddStyleSheets("Inspector/stylesheet.uss");
                element.Add(addSectionCondition);

            }
            
            return table;
        }

    }
}
#endif
