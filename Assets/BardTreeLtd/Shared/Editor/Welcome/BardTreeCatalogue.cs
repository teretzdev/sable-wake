#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.Shared.Editor.Welcome
{
    /// <summary>One product in the Bard Tree Ltd range, installed or not.</summary>
    [Serializable]
    public class BardTreeCatalogueEntry
    {
        public string productId;
        public string displayName;
        [TextArea(2, 4)] public string pitch;
        public string storeUrl;
        public Texture2D banner;

        public string Title => string.IsNullOrEmpty(displayName) ? productId : displayName;
    }

    /// <summary>
    /// The whole product range, shipped inside BardTreeLtd/Shared so that it travels with
    /// every product. That is what lets a customer who owns only one product still see the
    /// rest of the range advertised in the welcome window.
    /// </summary>
    [CreateAssetMenu(fileName = "BardTreeCatalogue", menuName = "BardTree Ltd/Catalogue", order = 1)]
    public class BardTreeCatalogue : ScriptableObject
    {
        [Tooltip("Company mark drawn in the window header.")]
        public Texture2D companyMark;

        public string companyName = "Bard Tree Ltd";
        public string siteUrl;
        public string discordUrl;

        public BardTreeCatalogueEntry[] entries = Array.Empty<BardTreeCatalogueEntry>();

        /// <summary>
        /// Entries the customer does not already own. Pure and static so the filtering can be
        /// tested without an asset; product ids are compared case-insensitively because they
        /// are authored by hand in two different places.
        /// </summary>
        public static List<BardTreeCatalogueEntry> GetNotInstalled(
            IEnumerable<BardTreeCatalogueEntry> entries,
            IEnumerable<string> installedIds)
        {
            var result = new List<BardTreeCatalogueEntry>();
            if (entries == null)
                return result;

            var installed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (installedIds != null)
            {
                foreach (var id in installedIds)
                {
                    if (!string.IsNullOrEmpty(id))
                        installed.Add(id);
                }
            }

            foreach (var entry in entries)
            {
                if (entry == null || string.IsNullOrEmpty(entry.productId))
                    continue;
                if (installed.Contains(entry.productId))
                    continue;

                result.Add(entry);
            }

            return result;
        }

        /// <summary>The catalogue shipped in this project, or null if none was imported.</summary>
        public static BardTreeCatalogue Load()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:" + nameof(BardTreeCatalogue)))
            {
                var catalogue = AssetDatabase.LoadAssetAtPath<BardTreeCatalogue>(
                    AssetDatabase.GUIDToAssetPath(guid));
                if (catalogue != null)
                    return catalogue;
            }

            return null;
        }
    }
}
#endif
