using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Civil.Ownership
{
    public interface IOwnershipClusterService
    {
        List<Item> GetItems(OWNERSHIP ownership, ItemSearch search);

        bool RemoveItems(OWNERSHIP ownership, List<Item> items);

        List<Item> LookUpInAllGroups(ItemSearch search);

        void Upsert(OWNERSHIP ownership, List<Item> items);
    }
}
