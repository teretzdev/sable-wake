#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    // A slot's type is an Inventory POI type, so both sides share these names.
    internal static class InventoryNames
    {
        const string INVENTORY_POI_COLLECTION = "Inventory";

        static POITypeCollection Types()
        {
            return SettingsLoader.GetModuleSettings()?.GetPOITypeGroupRepository()?.GetCollection(INVENTORY_POI_COLLECTION);
        }

        static ItemSizeCollection Sizes()
        {
            return SettingsLoader.GetModuleSettings()?.GetItemSizeCollection();
        }

        public static List<string> TypeNames()
        {
            return Types()?.GetKeys().ToList() ?? new List<string>();
        }

        public static string TypeName(int id)
        {
            try
            {
                var name = Types()?.GetById(id);

                if (!string.IsNullOrEmpty(name))
                    return name;
            }
            catch (InvalidOperationException)
            {
                // GetById throws for an id the collection does not hold.
            }

            return $"Type {id}";
        }

        public static int TypeId(string name, int fallback)
        {
            var types = Types();

            return types != null && types.GetKeys().Contains(name) ? types.GetId(name) ?? fallback : fallback;
        }

        public static List<string> SizeNames()
        {
            return Sizes()?.GetKeys().ToList() ?? new List<string>();
        }

        public static string SizeName(int id)
        {
            var name = Sizes()?.GetById(id);

            return string.IsNullOrEmpty(name) ? $"Size {id}" : name;
        }

        public static int SizeId(string name, int fallback)
        {
            return Sizes()?.GetId(name) ?? fallback;
        }

        // With Allow Smaller, the largest size takes any item.
        public static int LargestSizeId()
        {
            var sizes = Sizes();

            if (sizes == null)
                return 0;

            var ids = sizes.GetKeys().Select(key => sizes.GetId(key)).Where(id => id.HasValue).Select(id => id.Value).ToList();
            return ids.Count > 0 ? ids.Max() : 0;
        }
    }
}
#endif
