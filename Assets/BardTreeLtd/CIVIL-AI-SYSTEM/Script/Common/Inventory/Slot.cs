using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.Common.Save;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.ItemSystem
{
    [Serializable]
    public class Slot : MonoBehaviour
    {
        // Frees a dropped item from its carrier without launching it.
        const float DEPENETRATION_SPEED_LIMIT = 1f;

        [SerializeField] public int itemSizeKey = 0;

        [SerializeField] public bool allowSmaller = false;
        [SerializeField] private Item carriedObj = null;

        [SerializeField, Obsolete] public bool isUsingSlot = false;
        [SerializeField] public int slotType = 0;
        [SerializeField] private int total = 0;

        public void SetInUse(Item item, POISearch requiredSlotSearch = null)
        {
            CivilAISaveSetupBridge.EnsureSaveSetup(item);

            Rigidbody rigidbody = item.GetComponent<Rigidbody>();
            if (rigidbody != null) { rigidbody.isKinematic = true; }

            item.transform.SetParent(transform);

            IPOIService poi = FetchCorrectPOI(item.GetInventoryPOICollectionService(), requiredSlotSearch);
            Transform handle = poi?.GetPosition();

            if (handle != null)
            {
                PlaceByHandle(transform, item.transform, handle);
            }
            else
            {
                item.transform.position = transform.position;
            }

            total = 1;

            item.SetReserved(true);
            item.SetInUse(true);

            carriedObj = item;
        }

        public bool Restore(Item item, int stackTotal, POISearch requiredSlotSearch = null)
        {
            if (item == null)
                return false;

            if (carriedObj != null && carriedObj != item)
                ClearForRestore();

            SetInUse(item, requiredSlotSearch);
            total = Mathf.Max(1, stackTotal);
            return true;
        }

        public void Drop()
        {
            if (carriedObj == null)
                return;

            GameObject dropItem = carriedObj.gameObject;

            if (total > 1)
            {
                dropItem = GameObject.Instantiate(dropItem);
            }

            dropItem.transform.SetParent(null);

            ReleasePhysics(dropItem.GetComponent<Rigidbody>());

            total--;

            if (total == 0)
            {
                carriedObj.SetReserved(false);
                carriedObj.SetInUse(false);
                carriedObj = null;
            }
        }

        public void Clear(bool deleteCarriedObj = true)
        {
            if (deleteCarriedObj && carriedObj)
                Destroy(carriedObj.gameObject);

            carriedObj = null;
            total = 0;
        }

        public Item ClearForRestore()
        {
            var item = carriedObj;
            if (item != null)
            {
                item.SetReserved(false);
                item.SetInUse(false);
                item.transform.SetParent(null);

                ReleasePhysics(item.GetComponent<Rigidbody>());
            }

            carriedObj = null;
            total = 0;
            return item;
        }

        public void Consume()
        {
            if (carriedObj == null)
                return;

            if (total > 0)
                total--;

            if (total == 0)
            {
                Destroy(carriedObj.gameObject);
                carriedObj = null;
            }
        }

        public Item GetCarriedObj()
        {
            return carriedObj;
        }

        public bool CanTakeItemSize(int toCheck)
        {
            if (allowSmaller)
                return toCheck <= itemSizeKey;

            return toCheck == itemSizeKey;
        }

        public bool InUse()
        {
            return carriedObj != null;
        }

        public bool IsAUsingSlot()
        {
            return isUsingSlot;
        }

        public void AddTotal()
        {
            total++;
        }

        public int GetTotal()
        {
            return total;
        }

        // Rotate, then close the gap in world space: holds for nested handles and scaled items or slots.
        internal static void PlaceByHandle(Transform slot, Transform itemTransform, Transform handle)
        {
            var handleWithinItem = Quaternion.Inverse(itemTransform.rotation) * handle.rotation;

            itemTransform.rotation = slot.rotation * Quaternion.Inverse(handleWithinItem);
            itemTransform.position += slot.position - handle.position;
        }

        // Velocity is cleared after turning dynamic, as writes to a kinematic body do not take, and
        // depenetration is capped so separating from the carrier does not fling the item.
        private static void ReleasePhysics(Rigidbody rigidbody)
        {
            if (rigidbody == null)
                return;

            rigidbody.isKinematic = false;

            rigidbody.linearVelocity = Vector3.zero;
            rigidbody.angularVelocity = Vector3.zero;

            rigidbody.maxDepenetrationVelocity = DEPENETRATION_SPEED_LIMIT;
        }

        internal IPOIService FetchCorrectPOI(IPOICollectionService poiCollectionService, POISearch requiredSlotSearch = null)
        {
            int type = requiredSlotSearch?.type ?? slotType;

            var poiResults = poiCollectionService.GetAllPOIs(new POISearch(type));
            IPOIService[] poiSecondaryResults = new IPOIService[0];

            if(poiResults.Length == 0)
            {
                switch(type)
                {
                    case 0:
                        poiSecondaryResults = poiCollectionService.GetAllPOIs(new POISearch(1));
                        break;
                    case 1:
                        poiSecondaryResults = poiCollectionService.GetAllPOIs(new POISearch(0));
                        break;
                }
            }

            var poiFirstChoice = poiResults.Length > 0 ? poiResults[0] : null;
            var poiSecondChoice = poiSecondaryResults.Length > 0 ? poiSecondaryResults[0] : null;

            return poiFirstChoice ?? poiSecondChoice;
        }
    }
}
