#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;

namespace BardTreeLtd.Shared.Editor.Welcome
{
    /// <summary>
    /// Finds the <see cref="BardTreeProductInfo"/> assets present in the project. One asset
    /// ships per product, so "what is installed" needs no registry file to keep in sync -
    /// importing a package adds its descriptor and that is the whole story.
    /// </summary>
    public static class BardTreeProductRegistry
    {
        public static List<BardTreeProductInfo> FindAll()
        {
            var products = new List<BardTreeProductInfo>();

            foreach (var guid in AssetDatabase.FindAssets("t:" + nameof(BardTreeProductInfo)))
            {
                var product = AssetDatabase.LoadAssetAtPath<BardTreeProductInfo>(
                    AssetDatabase.GUIDToAssetPath(guid));
                if (product != null && !string.IsNullOrEmpty(product.productId))
                    products.Add(product);
            }

            products.Sort((a, b) => string.CompareOrdinal(a.Title, b.Title));
            return products;
        }

        public static List<string> InstalledIds(IEnumerable<BardTreeProductInfo> products)
        {
            var ids = new List<string>();
            if (products == null)
                return ids;

            foreach (var product in products)
            {
                if (product != null && !string.IsNullOrEmpty(product.productId))
                    ids.Add(product.productId);
            }

            return ids;
        }
    }
}
#endif
