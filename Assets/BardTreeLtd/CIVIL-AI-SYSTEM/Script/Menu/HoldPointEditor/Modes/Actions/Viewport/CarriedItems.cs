#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    internal sealed class CarriedItems
    {
        const string KEY_PREFIX = "Actions.Carried.";

        internal sealed class Entry
        {
            public Slot Source;
            public int Ordinal;
            public string Key;
            public Item Item;
            public GameObject Instance;
        }

        readonly HoldPointEditorContext context;
        readonly List<Entry> entries = new List<Entry>();

        public CarriedItems(HoldPointEditorContext context)
        {
            this.context = context;
        }

        public IReadOnlyList<Entry> Entries => entries;

        public void ReadAgent()
        {
            Clear();
            entries.Clear();

            if (context.AgentSource == null)
                return;

            foreach (var slot in context.AgentSource.GetComponentsInChildren<Slot>(true))
            {
                var ordinal = entries.Count(entry => entry.Source.slotType == slot.slotType);

                entries.Add(new Entry
                {
                    Source = slot,
                    Ordinal = ordinal,
                    Key = $"{KEY_PREFIX}{slot.slotType}.{ordinal}",
                });
            }
        }

        public void Show(Entry entry, Item item)
        {
            Despawn(entry);
            entry.Item = item;

            var slot = entry.Source != null ? context.Scene.MapToInstance(entry.Source.transform) : null;

            if (item == null || slot == null)
                return;

            entry.Instance = context.Scene.Spawn(item.gameObject, mapped: false);

            var copy = entry.Instance.transform;
            copy.SetParent(slot, true);

            var points = entry.Instance.GetComponent<Item>().GetInventoryPOICollectionService();
            var handle = points != null ? entry.Source.FetchCorrectPOI(points)?.GetPosition() : null;

            if (handle != null)
                Slot.PlaceByHandle(slot, copy, handle);
            else
                copy.position = slot.position;
        }

        public void Clear()
        {
            foreach (var entry in entries)
                Despawn(entry);
        }

        void Despawn(Entry entry)
        {
            if (entry.Instance != null)
                context.Scene.Despawn(entry.Instance);

            entry.Instance = null;
        }
    }
}
#endif
