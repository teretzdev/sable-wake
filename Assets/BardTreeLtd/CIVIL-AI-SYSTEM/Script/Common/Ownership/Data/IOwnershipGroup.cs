using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Common.Ownership
{
    public interface IOwnershipGroup
    {
        List<Item> GetItems(ItemSearch search);

        void AddItems(Item[] items);

        void AddItem(Item item);

        void RemoveItem(Item item);

        void RemoveItems(List<Item> items);
    }
}
