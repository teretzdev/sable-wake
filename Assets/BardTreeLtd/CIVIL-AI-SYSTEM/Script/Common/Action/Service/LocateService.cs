using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.Common.Ownership;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.ObjectRepository;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Common.Inventory;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
      public class LocateService : ILocateSevice
        {
            public LocateService()
            {
                // Module service access has been removed - using ModuleInitializer instead
            }

        public List<Item> GetLocaLItems(Vector3 fromSection, float size, bool careReserved, ItemSearch search)
        {
            if(search == null)
                return new List<Item>();

            ItemSearch effectiveSearch = GetEffectiveSearch(search, careReserved);
            List<Item> items = new List<Item>();
            List<Item> resourceZoneNew = FindWithinDistance(fromSection, size);

            foreach (Item candidate in resourceZoneNew)
            {
                if (MatchesSearch(candidate, effectiveSearch))
                {
                    items.Add(candidate);
                }
            }

            return items;
        }

        public List<Item> GetItems(IAgentService agent, bool careReserved, OWNERSHIP ownership, ItemSearch search)
        {
            List<Item> items = new List<Item>();
            ItemSearch effectiveSearch = search == null ? null : GetEffectiveSearch(search, careReserved);

            if (ownership == OWNERSHIP.LOCAL)
            {
                return GetLocaLItems(agent.transform.position, 150f, careReserved, search);
            }
            
            IOwnershipService ownershipService = agent.GetOwnershipService();

            List<Item> candidateList = ownershipService.AccessItem(ownership, search);

            foreach (var item in candidateList)
            {
                if (item.gameObject.activeInHierarchy && MatchesSearch(item, effectiveSearch))
                {
                    items.Add(item);
                }
            }

            if (ownership == OWNERSHIP.ALL)
            {
                items.AddRange(GetLocaLItems(agent.transform.position, 150f, careReserved, search));
            }

            return items;
        }

        ItemSearch GetEffectiveSearch(ItemSearch search, bool careReserved)
        {
            return new ItemSearch(
                search.NameKey.NullableValue,
                search.TypeKey.NullableValue,
                search.SizeKey.NullableValue,
                search.InUse.HasValue ? search.InUse.Value : false,
                search.Reserved.HasValue ? search.Reserved.Value : (careReserved ? false : null)
            );
        }

        bool MatchesSearch(Item candidate, ItemSearch search)
        {
            return candidate != null && search != null && search.MetsSearch(candidate);
        }

        public List<Item> FindWithinDistance(Vector3 fromSection, float size)
        {
            IObjectRepositoryService<Item> itemRepo = SettingsLoader.GetAgentObjectRepositoryService<Item>();

            if (itemRepo == null)
                return new List<Item>();

            var itemList = itemRepo.Get();

            Item[] candidates = new Item[itemList.Count];
            itemList.CopyTo(candidates, 0);

            List<Item> result = new List<Item>();

            for (int i = 0; i < candidates.Length; i++)
            {
                if (candidates != null)
                {
                    if (candidates[i] != null)
                    {
                        var distance = Vector3.Distance(fromSection, candidates[i].transform.position);

                        if (distance < size)
                        {
                            result.Add(candidates[i]);
                        }
                    }
                }
            }

            result = result.OrderBy(x => Vector3.Distance(x.transform.position, fromSection)).ToList();

            return result;
        }
    }
}
