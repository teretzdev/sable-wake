using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.Shared.Localisation
{
    public enum LocalisationEntryStatus
    {
        Todo = 0,
        StandIn = 1,
        Done = 2,
    }

    [CreateAssetMenu(fileName = "LocalisationTable", menuName = "BardTreeLtd/Localisation/Localisation Table")]
    public class LocalisationTableData : ScriptableObject
    {
        [SerializeField] string locale = string.Empty;
        [SerializeField] List<LocalisationEntry> entries = new List<LocalisationEntry>();

        public string Locale => locale;

        public IReadOnlyList<LocalisationEntry> Entries => entries;

        public void SetEntries(List<LocalisationEntry> newEntries)
        {
            entries = newEntries ?? new List<LocalisationEntry>();
        }

        [Serializable]
        public struct LocalisationEntry
        {
            public string key;

            // Informational only — not consulted by ILocalisationService at runtime.
            // sourceTree records which ChatTreeData this was last harvested from, so
            // editor tooling can scope harvesting/viewing to specific trees.
            public string sourceTree;
            [TextArea] public string sourceText;
            [TextArea] public string value;
            public AudioClip audioClip;
            public bool hasAudio;
            public LocalisationEntryStatus textStatus;
            public LocalisationEntryStatus audioStatus;
        }
    }
}
