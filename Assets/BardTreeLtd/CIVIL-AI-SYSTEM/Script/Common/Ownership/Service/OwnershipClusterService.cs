using System;
using System.Collections.Generic;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.CivilAiSystem.Common.Ownership;
using BardTreeLtd.CivilAiSystem.Common.Inventory;

namespace BardTreeLtd.CivilAiSystem.Civil.Ownership
{
    [Serializable]
    public class OwnershipClusterService : IOwnershipClusterService
    {
        [SerializeField] DictionaryOwnership ownershipGroup = new DictionaryOwnership();

        public OwnershipClusterService(DictionaryOwnership dictionaryOwnership = null)
        {
            if (dictionaryOwnership == null)
                ownershipGroup = new DictionaryOwnership();
            else
                ownershipGroup = dictionaryOwnership;
        }

        public List<Item> GetItems(OWNERSHIP ownership, ItemSearch search)
        {
            if (ownership == OWNERSHIP.ALL)
            {
                return LookUpInAllGroups(search);
            }

            if(!ownershipGroup.ContainsKey(ownership))
            {
                // Debug.LogWarning("Ownership Group not found " + ownership.ToString());
                return new List<Item>();
            }

            return ownershipGroup[ownership].GetItems(search);
        }

        public bool RemoveItems(OWNERSHIP ownership, List<Item> items)
        {
            if(!ownershipGroup.ContainsKey(ownership))
            {
                Debug.LogWarning("Ownership Group not found " + ownership.ToString());
                return false;
            }

            ownershipGroup[ownership].RemoveItems(items);
            return true;
        }

        public List<Item> LookUpInAllGroups(ItemSearch search)
        {
            List<Item> candidateList = new List<Item>();

            foreach (var group in ownershipGroup.Values)
            {
                var itemsToAdd = group.GetItems(search);

                if (itemsToAdd != null && itemsToAdd.Count > 0) 
                    candidateList.AddRange(itemsToAdd);
            }

            return candidateList;
        }

        public void Upsert(OWNERSHIP ownership, List<Item> items)
        {
            if (ownership == OWNERSHIP.ALL)
                throw new System.InvalidOperationException();

            bool alreadyExist = this.ownershipGroup.ContainsKey(ownership);

            if(alreadyExist)
            {
                this.ownershipGroup[ownership].AddItems(items.ToArray());
                return;
            }

            IOwnershipGroup ownershipGroup = new OwnershipGroup(items.ToArray());
            this.ownershipGroup.Add(ownership, ownershipGroup);
        }
    }
}