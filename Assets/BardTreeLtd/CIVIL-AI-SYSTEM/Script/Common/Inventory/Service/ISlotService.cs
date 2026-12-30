using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;

namespace BardTreeLtd.CivilAiSystem.Common.ItemSystem
{
    public interface ISlotService
    {
        bool PutItemInSlot(Item item, POISearch requiredSlotSearch = null);

        Item GetItem(ItemSearch search);

        Slot GetSlot(ItemSearch search);

        void DestroyCurrentItemInUsingSlot();

        bool MoveItemToAnotherSlot(Item item, POISearch poiSearch, Slot currnetSlot = null);

        bool DropItem(int item);

        bool ConsumeItem(int item);

        bool HasItem(ItemSearch search);

        bool HoldingItem();
    }
}
