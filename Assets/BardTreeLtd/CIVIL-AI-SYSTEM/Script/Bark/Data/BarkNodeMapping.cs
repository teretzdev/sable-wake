using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public class BarkNodeMapping : ScriptableObject
    {
        public const string ResourceName = "BarkNodeMapping";
        public const string AssetFileName = ResourceName + ".asset";

        [Serializable]
        public class Entry
        {
            public string nodeId;
            public BarkNodeSettings settings;
        }

        [SerializeField] List<Entry> entries = new List<Entry>();

        public IReadOnlyList<Entry> Entries => entries;

        public BarkNodeSettings GetSettings(string nodeId)
        {
            return FindEntry(nodeId)?.settings;
        }

        public void SetSettings(string nodeId, BarkNodeSettings settings)
        {
            if (string.IsNullOrEmpty(nodeId))
                return;

            var entry = FindEntry(nodeId);
            if (entry == null)
            {
                entry = new Entry { nodeId = nodeId };
                entries.Add(entry);
            }

            entry.settings = settings;
        }

        public void Remove(string nodeId)
        {
            entries.RemoveAll(entry => entry.nodeId == nodeId);
        }

        public void Clear()
        {
            entries.Clear();
        }

        Entry FindEntry(string nodeId)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].nodeId == nodeId)
                    return entries[i];
            }

            return null;
        }
    }
}
