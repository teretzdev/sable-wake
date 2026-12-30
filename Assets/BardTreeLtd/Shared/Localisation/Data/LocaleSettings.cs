using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.Shared.Localisation
{
    [CreateAssetMenu(fileName = "LocaleSettings", menuName = "BardTreeLtd/Localisation/Locale Settings")]
    public class LocaleSettings : ScriptableObject
    {
        [SerializeField] string defaultLocale = string.Empty;
        [SerializeField] List<LocaleEntry> locales = new List<LocaleEntry>();

        public string DefaultLocale => defaultLocale;
        public IReadOnlyList<LocaleEntry> Locales => locales;

        public LocalisationTableData FindTable(string locale)
        {
            for (var i = 0; i < locales.Count; i++)
            {
                if (string.Equals(locales[i].locale, locale, StringComparison.Ordinal))
                    return locales[i].table;
            }

            return null;
        }

        public List<string> GetLocaleIds()
        {
            var ids = new List<string>(locales.Count);
            for (var i = 0; i < locales.Count; i++)
            {
                if (!string.IsNullOrEmpty(locales[i].locale))
                    ids.Add(locales[i].locale);
            }

            return ids;
        }

        [Serializable]
        public struct LocaleEntry
        {
            public string locale;
            public LocalisationTableData table;
        }
    }
}
