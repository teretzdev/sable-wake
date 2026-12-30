#if UNITY_EDITOR
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    public class SceneV090Update : IUpdateProcessor
    {
        const string name = "Scene V0.8.5 -> V0.9.0";
        IModuleSettings moduleSettings;

        public bool CanBeApplied()
        {
            return true;
        }

        public string GetDescription()
        {
            return "Updates the Scene Items from V0.8.5 to V0.9.0";
        }

        public string GetName()
        {
            return name;
        }

        public bool Process()
        {
            moduleSettings = SettingsLoader.GetModuleSettings();

            Item[] itemsInScene = Resources.FindObjectsOfTypeAll<Item>();

            for(int i = 0; i < itemsInScene.Length; i++)
            {
                UpdateItem(itemsInScene[i]);
            }

            UpdateAgents();

            EditorSceneManager.SaveOpenScenes();

            return true;
        }

        private void UpdateItem(Item item)
        {
            if (item.GetTypeKey() == null)
            {
                item.SetTypeKey(null);
            }
        }

        private void UpdateAgents()
        {
            foreach(var entry in moduleSettings.GetCharacterPoolService().GetAllPossibleEntries(null))
            {
                var slots = entry.Get().GetComponentsInChildren<Slot>();

                for (int i = 0; i < slots.Length; i++)
                {
                    UpdateSlotSize(slots[i]);
                }
            }
        }

        private void UpdateSlotSize(Slot slot)
        {
            if (slot.itemSizeKey < 0)
            {
                slot.itemSizeKey = 0;
            }
        }
    }
}
#endif
