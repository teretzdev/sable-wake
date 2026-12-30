using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.Civil;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Common.ItemSystem;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.POISystem;

namespace BardTreeLtd.CivilAiSystem.Common.Ownership
{
    public class OwnershipData : IOwnershipData
    {
        readonly IOwnershipClusterService ownershipManager;
        readonly List<IRoomService> rooms;
        readonly ISlotService slotService;
        readonly Dictionary<BUILDING_TYPE, IBuildingService> building;

        public OwnershipData(IOwnershipClusterService ownershipManager, List<IRoomService> rooms, ISlotService slotSystem, Dictionary<BUILDING_TYPE, IBuildingService> building)
        {
            this.ownershipManager = ownershipManager;
            this.rooms = rooms == null ? new List<IRoomService>() : rooms;
            this.slotService = slotSystem;
            this.building = building == null ? new Dictionary<BUILDING_TYPE, IBuildingService>() : building;
        }

        public List<Item> AccessItem(OWNERSHIP ownership, ItemSearch search)
        {
            var items = new List<Item>();

            if (CheckCarrying(search))
            {
                Item item = slotService.GetItem(search);
                items = new List<Item> { item };
                return items;
            }

            items.AddRange(ownershipManager.GetItems(ownership, search));
            items.AddRange(GetItemInBuilding(ownership, search));
            return items;
        }

        public bool RemoveItem(OWNERSHIP ownership, List<Item> items)
        {
            ownershipManager.RemoveItems(ownership, items);
            return true;
        }

        public bool UpsertItem(OWNERSHIP ownership, List<Item> items)
        {
            ownershipManager.Upsert(ownership, items);
            return true;
        }

        // TODO: This might need more Unit Tests
        public bool Equip(ItemSearch search, POISearch requiredSlotSearch = null)
        {
            Item item = null;
            Slot slot = null;

            if (CheckCarrying(search))
            {
                item = slotService.GetItem(search);
                slot = slotService.GetSlot(search);
            }

            if (!item)
                return false;

            return slotService.MoveItemToAnotherSlot(item, requiredSlotSearch, slot);
        }

        public bool Consume(int? item = null)
        {
            if (!item.HasValue)
                return true;

            return slotService.ConsumeItem(item.Value);
        }

        public bool Drop(int? item = null)
        {
            if (!item.HasValue)
                return true;

            return slotService.DropItem(item.Value);
        }

        public bool HasItem(OWNERSHIP ownership, ItemSearch search)
        {
            if (ownership == OWNERSHIP.SELF)
            {
                return CheckCarrying(search);
            }

            if (ownership == OWNERSHIP.PERSONAL)
            {
                bool result = CheckCarrying(search);

                if (result)
                    return true;

                if (ownershipManager.GetItems(ownership, search).Count == 0)
                    return false;

                return GetItemInBuilding(ownership, search).Count() > 0;
            }

            if (ownership == OWNERSHIP.WORK)
            {
                if (CheckCarrying(search))
                    return true;

                return GetItemInBuilding(ownership, search).Count() > 0;
            }

            return false;
        }

        public bool PickUp(Item item, POISearch requiredSlotSearch = null)
        {
            return slotService.PutItemInSlot(item, requiredSlotSearch);
        }

        public IBuildingService GetBuilding(BUILDING_TYPE type)
        {
            return building[type];
        }

        public bool AddBuilding(BUILDING_TYPE type, IBuildingService buildingService)
        {
            building[type] = buildingService;
            return true;
        }

        public bool AddRoom(IRoomService room, OWNERSHIP ownership)
        {
            rooms.Add(room);
            ownershipManager.Upsert(ownership, room.GetItems().ToList());
            return true;
        }

        public List<IRoomService> GetRooms()
        {
            return rooms;
        }

        private bool CheckCarrying(ItemSearch search)
        {
            if (search.NameKey == null && search.TypeKey == null && search.SizeKey == null)
                return !slotService.HoldingItem();

            return slotService.HasItem(search);
        }

        private Item[] GetItemInBuilding(OWNERSHIP ownership, ItemSearch search)
        {
            var itemList = new List<Item>();

            switch (ownership)
            {
                case OWNERSHIP.WORK:
                    return building[BUILDING_TYPE.WORKPLACE]?.GetItems(search).ToArray();
                case OWNERSHIP.HOME:
                    return building[BUILDING_TYPE.HOUSE]?.GetItems(search).ToArray();
                case OWNERSHIP.PERSONAL:
                    foreach (var room in rooms)
                    {
                        itemList.AddRange(room.GetItems(search));
                    }
                    return itemList.ToArray();

                case OWNERSHIP.ALL:
                    itemList.AddRange(building[BUILDING_TYPE.WORKPLACE]?.GetItems(search));
                    itemList.AddRange(building[BUILDING_TYPE.HOUSE]?.GetItems(search));
                    foreach (var room in rooms)
                    {
                        itemList.AddRange(room.GetItems(search));
                    }
                    return itemList.ToArray();
                default:
                    return null;
            }
        }
    }
}
