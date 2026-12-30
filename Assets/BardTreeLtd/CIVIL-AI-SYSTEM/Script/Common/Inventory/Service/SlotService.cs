using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.ObjectRepository;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.ItemSystem
{
    public class SlotService : ISlotService
    {
        [SerializeField] Slot[] slots;
        private readonly IObjectRepositoryService<Item> itemRepositorySerivce;

        public SlotService(GameObject character, IObjectRepositoryService<Item> itemRepositoryService)
        {
            slots = character.gameObject.GetComponentsInChildren<Slot>();
            this.itemRepositorySerivce = itemRepositoryService;
        }

        public bool PutItemInSlot(Item item, POISearch requiredSlotSearch = null)
        {
            // With no slot type asked for, a free slot the item has a POI labelled for comes
            // before the first free slot in the hierarchy, so an item authored for the off
            // hand goes to the off hand when the agent has one.
            if (requiredSlotSearch?.type == null)
            {
                foreach (var slot in slots)
                {
                    if (!slot.InUse() && slot.CanTakeItemSize(item.GetSizeKey()) && HasPOIFor(item, slot))
                    {
                        slot.SetInUse(item, requiredSlotSearch);
                        return true;
                    }
                }
            }

            foreach (var slot in slots)
            {
                if (requiredSlotSearch == null
                    || (requiredSlotSearch.type == null)
                    || (requiredSlotSearch.type.HasValue && slot.slotType == requiredSlotSearch.type.Value))
                {
                    if (!slot.InUse())
                    {
                        if (slot.CanTakeItemSize(item.GetSizeKey()))
                        {
                            slot.SetInUse(item, requiredSlotSearch);
                            return true;
                        }
                    }
                    else
                    {
                        if (MoveItemToAnotherSlot(slot.GetCarriedObj(), new POISearch(3), slot)
                            || MoveItemToAnotherSlot(slot.GetCarriedObj(), new POISearch(2), slot))
                        {
                            slot.SetInUse(item);
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public Item GetItem(ItemSearch search)
        {
            foreach (var slot in slots)
            {
                if (slot.InUse())
                {
                    if (search.MetsSearch(slot.GetCarriedObj()))
                    {
                        return slot.GetCarriedObj();
                    }
                }
            }

            return null;
        }

        public Slot GetSlot(ItemSearch search)
        {
            foreach (var slot in slots)
            {
                if (slot.InUse())
                {
                    if (search.MetsSearch(slot.GetCarriedObj()))
                    {
                        return slot;
                    }
                }
            }

            return null;
        }

        public void DestroyCurrentItemInUsingSlot()
        {
            foreach (var slot in slots)
            {
                if (slot.IsAUsingSlot())
                {
                    if (slot.InUse())
                    {
                        var carried = slot.GetCarriedObj();
                        slot.Drop();
                        itemRepositorySerivce.Remove(carried.GetComponent<Item>().GetId());
                        break;
                    }
                }
            }
        }

        public bool MoveItemToAnotherSlot(Item item, POISearch requiredSlotSearch = null, Slot currentSlot = null)
        {
            // Same preference as PutItemInSlot: untyped, a slot the item is labelled for wins.
            if (requiredSlotSearch?.type == null)
            {
                foreach (var slot in slots)
                {
                    if (HasPOIFor(item, slot) && TryMoveInto(slot, item, currentSlot))
                        return true;
                }
            }

            foreach (var slot in slots)
            {
                if (requiredSlotSearch?.type != null && slot.slotType != requiredSlotSearch.type.Value)
                    continue;

                if (TryMoveInto(slot, item, currentSlot))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Stacks <paramref name="item"/> onto <paramref name="slot"/> when it carries the same
        /// item, or moves it in when the slot is free, clearing <paramref name="currentSlot"/>.
        /// </summary>
        private static bool TryMoveInto(Slot slot, Item item, Slot currentSlot)
        {
            if (currentSlot != null && slot == currentSlot)
                return false;

            if (slot.InUse())
            {
                if (slot.GetCarriedObj().nameKey != item.nameKey)
                    return false;

                slot.AddTotal();
                currentSlot?.Clear();
                return true;
            }

            slot.SetInUse(item);
            currentSlot?.Clear(false);
            return true;
        }

        /// <summary>Whether the item declares an inventory POI labelled with the slot's type.</summary>
        private static bool HasPOIFor(Item item, Slot slot)
        {
            return item.GetInventoryPOICollectionService()?.GetAllPOIs(new POISearch(slot.slotType)).Length > 0;
        }


        public bool DropItem(int item)
        {
            foreach (var slot in slots)
            {
                if (slot.InUse() && slot.GetCarriedObj().GetNameKey() == item)
                {
                    slot.Drop();
                    return true;
                }

            }

            return false;
        }

        public bool ConsumeItem(int item)
        {
            foreach (var slot in slots)
            {
                if (slot.InUse() && slot.GetCarriedObj().GetNameKey() == item)
                {
                    slot.Consume();
                    return true;
                }

            }

            return false;
        }

        public bool HasItem(ItemSearch search)
        {
            foreach (var slot in slots)
            {
                if (slot.InUse())
                {
                    if (search.NameKey.HasValue && search.NameKey.Value == slot.GetCarriedObj().GetNameKey())
                        return true;

                    if (search.TypeKey.HasValue && search.TypeKey.Value == slot.GetCarriedObj().GetTypeKey())
                        return true;

                    if (search.SizeKey.HasValue && search.SizeKey.Value == slot.GetCarriedObj().GetSizeKey())
                        return true;
                }
            }

            return false;
        }

        public bool HoldingItem()
        {
            foreach (var slot in slots)
            {
                if (slot.InUse())
                {
                    return true;
                }
            }
            return false;
        }
    }
}
