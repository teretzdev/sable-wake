using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory
{
    [System.Serializable]
    public class ItemSearch
    {
        [SerializeField] public NullableValueInt NameKey = new();
        [SerializeField] public NullableValueInt TypeKey = new();
        [SerializeField] public NullableValueInt SizeKey = new();
        [SerializeField] public NullableValueBool InUse = new();
        [SerializeField] public NullableValueBool Reserved = new();

        public ItemSearch(int? nameKey = null, int? typeKey = null, int? sizeKey = null, bool? inUse = null, bool? reserved = null)
        {
            this.NameKey = new NullableValueInt(nameKey);
            this.TypeKey = new NullableValueInt(typeKey);
            this.SizeKey = new NullableValueInt(sizeKey);
            this.InUse = new NullableValueBool(inUse);
            this.Reserved = new NullableValueBool(reserved);
        }

        public ItemSearch() { }

        public bool MetsSearch(Item item)
        {
            if (item == null) return false;

            if(NameKey.HasValue && NameKey.Value != item.GetNameKey())
                return false;

            if (TypeKey.HasValue && TypeKey.Value != item.GetTypeKey())
                return false;

            if (SizeKey.HasValue && SizeKey.Value != item.GetSizeKey())
                return false;

            if (InUse.HasValue && InUse.Value != item.IsInUse())
                return false;

            if (Reserved.HasValue && Reserved.Value != item.IsReserved())
                return false;

            return true;
        }

    }
}
