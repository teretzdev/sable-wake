using BardTreeLtd.CivilAiSystem.Civil;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Ownership
{
    public class OwnershipService : IOwnershipService
    {
        readonly IOwnershipData data;

        public OwnershipService(IOwnershipData data)
        {
            this.data = data;
        }

        public List<Item> AccessItem(OWNERSHIP ownership, ItemSearch search)
        {
            return data.AccessItem(ownership, search);
        }

        public bool RenoveItem(OWNERSHIP ownership, List<Item> items)
        {
            return data.RemoveItem(ownership, items);
        }

        public bool UpsertItem(OWNERSHIP ownership, List<Item> items)
        {
            return data.UpsertItem(ownership, items);
        }

        public bool Consume(int? name = null)
        {
            return data.Consume(name);
        }

        public bool Drop(int? name = null)
        {
            return data.Drop(name);
        }

        public bool HasItem(OWNERSHIP ownership, ItemSearch search)
        {
            return data.HasItem(ownership, search);
        }

        public bool PickUp(Item item, POISearch requiredSlotSearch = null)
        {
            return data.PickUp(item, requiredSlotSearch);
        }

        public bool PickUp(GameObject item, POISearch requiredSlotSearch = null)
        {
            Item itemComp = item.GetComponent<Item>();

            if(!itemComp)
                return false;

            return data.PickUp(itemComp, requiredSlotSearch);
        }

        public bool Equip(ItemSearch search, POISearch requiredSlotSearch = null)
        {
            return data.Equip(search, requiredSlotSearch);
        }

        public bool AddBuilding(BUILDING_TYPE type, IBuildingService building)
        {
            return data.AddBuilding(type, building);
        }

        public IBuildingService GetBuilding(BUILDING_TYPE type)
        {
            return data.GetBuilding(type);
        }

        public bool AddRoom(IRoomService room, OWNERSHIP ownership)
        {
            return data.AddRoom(room, ownership);
        }

        public List<IRoomService> GetRooms()
        {
            return data.GetRooms();
        }
    }
}