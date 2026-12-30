#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Agent.Inspector;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Common.Population.Inspector;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class CharacterPoolServiceWidget
    {
        public static ListView Create( // MultiColumnListView
            ICharacterPoolService data,
            List<string> listOfEntries = null,
            CharacterPoolServiceInspector parentInspector = null
        )
        {
            var moduleSettings = SettingsLoader.GetModuleSettings();

            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                ICharacterPoolData[] entries = data.GetAll();

                if (entries == null || (entries.Length - 1) < i)
                    return;

                ICharacterPoolData entry = entries[i];

                CreateRow(e, entry, i);
            };

            var table = new ListView() // MultiColumnListView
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
                data.RemoveAt(PositiveNumberAndZero.From(items.First()));
                EditorChangeRecorder.MarkChanged(data as UnityEngine.Object);
                parentInspector?.RefreshDefaultPoolList();
            };

            table.itemsAdded += (items) => {
                data.Add(moduleSettings.GetDefaultCharacterPoolData());
                EditorChangeRecorder.MarkChanged(data as UnityEngine.Object);
                parentInspector?.RefreshDefaultPoolList();
            };

            void CreateRow(VisualElement element, ICharacterPoolData entry = null, int? index = null)
            {
                element.Clear();
                element.AddStyleSheets("Inspector/stylesheet.uss");
                element.AddClasses("rowLayoutFull");

                var characterGameObject = ObjectElements.CreateObjectField(
                   (CharacterPoolData)entry,
                   typeof(BardTreeLtd.CivilAiSystem.Common.Spawn.CharacterPoolData),
                   $"{CharacterPoolText.CHARACTER_POOL_SERVICE_POOL_DATA_TITLE} {index}",
                   callback =>
                   {
                       if (!index.HasValue)
                           return;

                       data.Set(PositiveNumberAndZero.From(index.Value), (ICharacterPoolData)callback.newValue);

                       if (callback.newValue?.name == null)
                           RemoveEntryList(index.Value);

                       AddOrUpdateEntryList(index.Value, callback.newValue?.name);
                       EditorChangeRecorder.MarkChanged(data as UnityEngine.Object);
                       parentInspector?.RefreshDefaultPoolList();
                   }
                );
                characterGameObject.name = "characterGameObject";

                element.Add(characterGameObject);
            }

            void AddOrUpdateEntryList(int index, string name)
            {
                if (listOfEntries != null)
                {
                    if ((index + 1) < listOfEntries.Count)
                        listOfEntries[(index + 1)] = name;
                    else
                        listOfEntries.Add(name);
                }
            }

            void RemoveEntryList(int index)
            {
                if (listOfEntries != null)
                {
                    int deleteIndex = index + 1;
                    if ((deleteIndex) < listOfEntries.Count)
                        listOfEntries.RemoveAt(deleteIndex);
                }
            }

            return table;
        }
    }
}
#endif
