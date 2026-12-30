using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.Shared.Localisation
{
    // Resolves display text by key against the active locale's table, falling back to the
    // authored source text whenever no locale is active or the key has no translation. Keying
    // off explicit ids (rather than the source text itself) means source text can be edited
    // without orphaning existing translations.
    public class LocalisationService : ILocalisationService
    {
        readonly Func<string, LocalisationTableData> tableLoader;
        readonly string resourcePathFormat;
        Dictionary<string, string> activeTextTable;
        Dictionary<string, AudioClip> activeAudioTable;
        string currentLocale = string.Empty;

        /// <param name="tableLoader">Resolves a locale to its table. Defaults to a Resources lookup.</param>
        /// <param name="resourcePathFormat">
        /// Resources path for the default loader, with {0} standing in for the locale, e.g.
        /// "DIALOGUE-SYSTEM/Localisation/{0}". Supplied by the owning module rather than
        /// defaulted here: the service is shared infrastructure, but localisation tables are
        /// content and belong to whichever product authored them. Hardcoding a shared path
        /// meant dialogue tables sat under Resources/Shared and shipped with every product.
        /// </param>
        public LocalisationService(
            Func<string, LocalisationTableData> tableLoader = null,
            string resourcePathFormat = null)
        {
            this.resourcePathFormat = resourcePathFormat;
            this.tableLoader = tableLoader ?? LoadTableFromResources;
        }

        public string CurrentLocale
        {
            get => currentLocale;
            set
            {
                value ??= string.Empty;
                if (currentLocale == value)
                    return;

                currentLocale = value;
                activeTextTable = null;
                activeAudioTable = null;
            }
        }

        public string Resolve(string key, string fallback)
        {
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(currentLocale))
                return fallback;

            EnsureTableLoaded();

            return activeTextTable.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value)
                ? value
                : fallback;
        }

        public AudioClip ResolveAudio(string key)
        {
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(currentLocale))
                return null;

            EnsureTableLoaded();

            return activeAudioTable.TryGetValue(key, out var clip) ? clip : null;
        }

        void EnsureTableLoaded()
        {
            if (activeTextTable != null)
                return;

            activeTextTable = new Dictionary<string, string>();
            activeAudioTable = new Dictionary<string, AudioClip>();

            var table = tableLoader?.Invoke(currentLocale);
            if (table == null)
                return;

            foreach (var entry in table.Entries)
            {
                if (string.IsNullOrEmpty(entry.key))
                    continue;

                activeTextTable[entry.key] = entry.value;
                if (entry.audioClip != null)
                    activeAudioTable[entry.key] = entry.audioClip;
            }
        }

        LocalisationTableData LoadTableFromResources(string locale)
        {
            // No path supplied means the owning module never pointed the service at any
            // content, so there is nothing to load rather than somewhere to guess at.
            return string.IsNullOrEmpty(resourcePathFormat)
                ? null
                : Resources.Load<LocalisationTableData>(string.Format(resourcePathFormat, locale));
        }
    }
}
