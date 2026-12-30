using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Common.Ownership
{
    public interface IOwnershipData
    {
        public bool HasItem(OWNERSHIP ownership, ItemSearch search);

        public List<Item> AccessItem(OWNERSHIP ownership, ItemSearch search);

        public bool RemoveItem(OWNERSHIP ownership, List<Item> items);

        public bool UpsertItem(OWNERSHIP ownership, List<Item> items);

        public bool Equip(ItemSearch search, POISearch requiredSlotSearch = null);

        public bool PickUp(Item item, POISearch requiredSlotSearch = null);

        public bool Drop(int? item = null);

        public bool Consume(int? item = null);

        public IBuildingService GetBuilding(BUILDING_TYPE type);

        public bool AddBuilding(BUILDING_TYPE type, IBuildingService buildingService);

        public bool AddRoom(IRoomService room, OWNERSHIP ownership);

        public List<IRoomService> GetRooms();
    }
}