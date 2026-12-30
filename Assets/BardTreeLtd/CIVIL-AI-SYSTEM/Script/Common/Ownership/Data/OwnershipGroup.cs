using System;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Common.Ownership;
using BardTreeLtd.CivilAiSystem.Common.Inventory;

namespace BardTreeLtd.CivilAiSystem.Civil.Ownership
{
    [Serializable]
    public class OwnershipGroup : IOwnershipGroup
    {
        [SerializeField]List<Item> items = new List<Item>();

        public OwnershipGroup(Item[] items = null)
        {
            if (items == null)
                return;
            
            foreach(Item item in items)
            {
                AddItem(item);
            }
        }

        public List<Item> GetItems(ItemSearch search)
        {
            if(search.TypeKey == null)
            {
                Lookup<int, Item> lookupItemsType = (Lookup<int, Item>)items.ToLookup(
                    i => i.GetNameKey(),
                    i => i
                );

                return lookupItemsType[search.NameKey.Value].ToList();
            }

            if(search.NameKey == null)
            {
                Lookup<int, Item> lookupItemsName = (Lookup<int, Item>)items.ToLookup(
                    i => i.GetTypeKey(),
                    i => i
                );

                return lookupItemsName[search.NameKey.Value].ToList();
            }

            Tuple<int?, int> candidate = new Tuple<int?, int>(search.TypeKey.Value, search.NameKey.Value);
            var keyItemsByTypeAndName = items.ToLookup(x => Tuple.Create(x.GetTypeKey(), x.GetNameKey()));

            return keyItemsByTypeAndName[candidate].ToList();
        }

        public void AddItems(Item[] items)
        {
            foreach (Item item in items)
            {
                AddItem(item);
            }
        }

        public void AddItem(Item item)
        {
            items.Add(item);
        }

        public void RemoveItem(Item item)
        {
            items.Remove(item);
        }

        public void RemoveItems(List<Item> items)
        {
            foreach (Item item in items)
            {
                this.items.Remove(item);
            }
        }
    }
}