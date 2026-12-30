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
    public interface IOwnershipService
    {
        bool HasItem(OWNERSHIP ownership, ItemSearch search);

        List<Item> AccessItem(OWNERSHIP ownership, ItemSearch search);

        bool RenoveItem(OWNERSHIP ownership, List<Item> items);

        bool UpsertItem(OWNERSHIP ownership, List<Item> items);

        bool PickUp(Item item, POISearch requiredSlotSearch = null);

        bool PickUp(GameObject item, POISearch requiredSlotSearch = null);

        bool Drop(int? name = null);

        bool Consume(int? name = null);

        bool Equip(ItemSearch search, POISearch requiredSlotSearch = null);

        IBuildingService GetBuilding(BUILDING_TYPE type);

        bool AddBuilding(BUILDING_TYPE type, IBuildingService building);

        bool AddRoom(IRoomService room, OWNERSHIP ownership);

        List<IRoomService> GetRooms();
    }
}