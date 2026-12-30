#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    // Markers carry a real Slot and POIs, so placement runs the runtime's own code.
    internal sealed class HoldPreview
    {
        const string MARKER_NAME = "Hold Point Marker";

        readonly HoldPointEditorContext context;
        readonly Dictionary<string, Slot> agentMarkers = new Dictionary<string, Slot>();
        readonly Dictionary<string, Transform> itemMarkers = new Dictionary<string, Transform>();

        public HoldPreview(HoldPointEditorContext context)
        {
            this.context = context;
        }

        public GameObject ItemInstance { get; private set; }

        public IReadOnlyDictionary<string, Slot> AgentMarkers => agentMarkers;

        public IReadOnlyDictionary<string, Transform> ItemMarkers => itemMarkers;

        public Slot HeldSlot { get; private set; }

        public string HeldItemPoint { get; private set; }

        public bool HeldByOtherHand { get; private set; }

        // The agent copy has been destroyed, and its markers with it; the item may have been in one.
        public void OnAgentReplaced()
        {
            UnparentItem();
            agentMarkers.Clear();
        }

        public void RespawnItem(Item item)
        {
            DespawnItem();

            if (item != null && context.AgentInstance != null)
                ItemInstance = context.Scene.Spawn(item.gameObject);
        }

        public void Clear()
        {
            DespawnItem();
            DestroyMarkers(agentMarkers.Values.Select(slot => slot != null ? slot.transform : null));
            agentMarkers.Clear();
            HeldSlot = null;
        }

        public void Sync(HoldPointDraftState state)
        {
            SyncAgentMarkers(state);
            SyncItemMarkers(state);
            PlaceItem(state);
        }

        // Where the item is gripped now, as a pose within the item.
        public bool TryGetGripInItem(out Vector3 localPosition, out Quaternion localRotation)
        {
            localPosition = Vector3.zero;
            localRotation = Quaternion.identity;

            if (HeldSlot == null || ItemInstance == null)
                return false;

            var itemRoot = ItemInstance.transform;
            localPosition = itemRoot.InverseTransformPoint(HeldSlot.transform.position);
            localRotation = Quaternion.Inverse(itemRoot.rotation) * HeldSlot.transform.rotation;
            return true;
        }

        void DespawnItem()
        {
            if (ItemInstance != null)
                context.Scene.Despawn(ItemInstance);

            ItemInstance = null;
            itemMarkers.Clear();
        }

        void UnparentItem()
        {
            if (ItemInstance != null)
                ItemInstance.transform.SetParent(null, true);
        }

        void SyncAgentMarkers(HoldPointDraftState state)
        {
            var live = context.AgentInstance != null ? state.LiveAgentPoints.ToList() : new List<AgentPointDraft>();
            var liveKeys = new HashSet<string>(live.Select(point => point.key));

            foreach (var key in agentMarkers.Keys.Where(key => !liveKeys.Contains(key) || agentMarkers[key] == null).ToList())
                RemoveAgentMarker(key);

            foreach (var point in live)
            {
                var parent = context.Scene.MapToInstance(point.parent);

                if (parent == null)
                {
                    RemoveAgentMarker(point.key);
                    continue;
                }

                if (!agentMarkers.TryGetValue(point.key, out var marker))
                {
                    marker = CreateMarker(parent).gameObject.AddComponent<Slot>();
                    agentMarkers[point.key] = marker;
                }

                if (marker.transform.parent != parent)
                    marker.transform.SetParent(parent, false);

                marker.transform.SetLocalPositionAndRotation(point.localPosition, point.localRotation);
                marker.slotType = point.slotType;
                marker.itemSizeKey = point.itemSizeKey;
                marker.allowSmaller = point.allowSmaller;
            }
        }

        void RemoveAgentMarker(string key)
        {
            if (!agentMarkers.TryGetValue(key, out var marker))
                return;

            DestroyMarkers(new[] { marker != null ? marker.transform : null });
            agentMarkers.Remove(key);
        }

        void SyncItemMarkers(HoldPointDraftState state)
        {
            var live = ItemInstance != null ? state.LiveItemPoints.ToList() : new List<ItemPointDraft>();
            var liveKeys = new HashSet<string>(live.Select(point => point.key));

            foreach (var key in itemMarkers.Keys.Where(key => !liveKeys.Contains(key) || itemMarkers[key] == null).ToList())
            {
                DestroyMarkers(new[] { itemMarkers[key] });
                itemMarkers.Remove(key);
            }

            foreach (var point in live)
            {
                var parent = context.Scene.MapToInstance(point.parent);

                if (parent == null)
                    continue;

                if (!itemMarkers.TryGetValue(point.key, out var marker))
                {
                    marker = CreateMarker(parent);
                    itemMarkers[point.key] = marker;
                }

                if (marker.parent != parent)
                    marker.SetParent(parent, false);

                marker.SetLocalPositionAndRotation(point.localPosition, point.localRotation);
            }
        }

        static Transform CreateMarker(Transform parent)
        {
            var marker = new GameObject(MARKER_NAME) { hideFlags = HideFlags.HideAndDontSave };
            marker.transform.SetParent(parent, false);
            return marker.transform;
        }

        void DestroyMarkers(IEnumerable<Transform> markers)
        {
            foreach (var marker in markers)
            {
                if (marker == null)
                    continue;

                if (ItemInstance != null && ItemInstance.transform.IsChildOf(marker))
                    UnparentItem();

                Object.DestroyImmediate(marker.gameObject);
            }
        }

        void PlaceItem(HoldPointDraftState state)
        {
            HeldItemPoint = null;
            HeldByOtherHand = false;

            var selected = state.SelectedAgentPoint;
            HeldSlot = selected != null && agentMarkers.TryGetValue(selected.key, out var slot) ? slot : null;

            if (ItemInstance == null)
                return;

            var item = ItemInstance.transform;

            if (HeldSlot == null)
            {
                item.SetParent(null, false);
                item.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                return;
            }

            var collection = new POICollectionService();
            var pointOf = new Dictionary<IPOIService, string>();

            foreach (var point in state.LiveItemPoints)
            {
                if (!itemMarkers.TryGetValue(point.key, out var marker))
                    continue;

                var poi = new POI();
                poi.SetType(point.type);
                poi.SetPosition(marker);

                var service = new POIService(poi);
                collection.Add(service);
                pointOf[service] = point.key;
            }

            var chosen = string.IsNullOrEmpty(state.heldBy)
                ? HeldSlot.FetchCorrectPOI(collection)
                : pointOf.FirstOrDefault(entry => entry.Value == state.heldBy).Key ?? HeldSlot.FetchCorrectPOI(collection);

            item.SetParent(HeldSlot.transform, true);

            if (chosen == null)
            {
                item.position = HeldSlot.transform.position;
                return;
            }

            HeldItemPoint = pointOf[chosen];
            HeldByOtherHand = chosen.GetTypeValue() != HeldSlot.slotType;
            Slot.PlaceByHandle(HeldSlot.transform, item, chosen.GetPosition());
        }
    }
}
#endif
