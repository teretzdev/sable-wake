#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    // Each point has an anchor in the preview: a marker for an editable pose, the item's own transform for a fixed one.
    // Where the playback puts the agent; the preview's markers, or plain transforms in a test.
    internal interface IActionAnchors
    {
        Transform UseSpot { get; }

        Transform ActionAnchor(ActionPointDraft point);

        Transform SeatAnchor(string key);

        Transform LocationAnchor(string seatKey, bool dismounting);
    }

    internal sealed class ActionPreview : IActionAnchors
    {
        const string MARKER_NAME = "Action Marker";

        readonly HoldPointEditorContext context;

        readonly Dictionary<string, Transform> actionMarkers = new Dictionary<string, Transform>();
        readonly Dictionary<string, Transform> seatMarkers = new Dictionary<string, Transform>();
        readonly Dictionary<string, Transform> mountMarkers = new Dictionary<string, Transform>();
        readonly Dictionary<string, Transform> dismountMarkers = new Dictionary<string, Transform>();

        readonly Dictionary<string, Transform> actionAnchors = new Dictionary<string, Transform>();
        readonly Dictionary<string, Transform> seatAnchors = new Dictionary<string, Transform>();
        readonly Dictionary<string, Transform> mountAnchors = new Dictionary<string, Transform>();
        readonly Dictionary<string, Transform> dismountAnchors = new Dictionary<string, Transform>();

        public ActionPreview(HoldPointEditorContext context)
        {
            this.context = context;
        }

        public GameObject ItemInstance { get; private set; }

        // Where an action with no point of its own is used from.
        public Transform UseSpot { get; private set; }

        public IReadOnlyDictionary<string, Transform> ActionAnchors => actionAnchors;

        public IReadOnlyDictionary<string, Transform> SeatAnchors => seatAnchors;

        public Transform ActionAnchor(ActionPointDraft point)
        {
            if (point == null)
                return null;

            return point.ownPoint && actionAnchors.TryGetValue(point.key, out var anchor) && anchor != null ? anchor : UseSpot;
        }

        public Transform SeatAnchor(string key) => Lookup(seatAnchors, key);

        public Transform LocationAnchor(string seatKey, bool dismounting) => Lookup(dismounting ? dismountAnchors : mountAnchors, seatKey);

        public Transform Marker(ActionHandle handle, string key)
        {
            switch (handle)
            {
                case ActionHandle.ActionPoint:
                    return Lookup(actionMarkers, key);
                case ActionHandle.Seat:
                    return Lookup(seatMarkers, key);
                case ActionHandle.MountFrom:
                    return Lookup(mountMarkers, key);
                default:
                    return Lookup(dismountMarkers, key);
            }
        }

        public void RespawnItem(Item item)
        {
            DespawnItem();

            if (item == null || context.AgentInstance == null)
                return;

            ItemInstance = context.Scene.Spawn(item.gameObject);
            ItemInstance.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            var spot = item.useSpot != null ? item.useSpot : item.transform.Find(Common.POISystem.UseSpot.CHILD_NAME);
            UseSpot = context.Scene.MapToInstance(spot) ?? ItemInstance.transform;
        }

        public void Clear()
        {
            DespawnItem();
        }

        public void Sync(ActionDraftState state)
        {
            if (ItemInstance == null)
            {
                ClearMarkers();
                return;
            }

            SyncActionPoints(state);
            SyncSeats(state);
        }

        void SyncActionPoints(ActionDraftState state)
        {
            var live = state.LiveActionPoints.Where(point => point.ownPoint).ToList();
            RemoveStale(actionMarkers, actionAnchors, live.Select(point => point.key));

            foreach (var point in live)
            {
                if (point.fixedPose)
                    actionAnchors[point.key] = context.Scene.MapToInstance(point.centre);
                else
                    actionAnchors[point.key] = PlaceMarker(actionMarkers, point.key, MapParent(point.parent), point.localPosition, point.localRotation);
            }
        }

        void SyncSeats(ActionDraftState state)
        {
            var live = state.LiveSeats.ToList();
            var keys = live.Select(seat => seat.key).ToList();

            // Locations first: their markers can sit under a seat marker being replaced.
            RemoveStale(mountMarkers, mountAnchors, live.Where(seat => seat.mountFrom.exists).Select(seat => seat.key));
            RemoveStale(dismountMarkers, dismountAnchors, live.Where(seat => seat.dismount.exists).Select(seat => seat.key));
            RemoveStale(seatMarkers, seatAnchors, keys);

            foreach (var seat in live)
            {
                var anchor = seat.fixedPose
                    ? context.Scene.MapToInstance(seat.source.transform)
                    : PlaceMarker(seatMarkers, seat.key, MapParent(seat.parent), seat.localPosition, seat.localRotation);

                seatAnchors[seat.key] = anchor;

                SyncLocation(mountMarkers, mountAnchors, seat.key, seat.mountFrom, anchor);
                SyncLocation(dismountMarkers, dismountAnchors, seat.key, seat.dismount, anchor);
            }
        }

        void SyncLocation(Dictionary<string, Transform> markers, Dictionary<string, Transform> anchors, string key, LocationDraft location, Transform seatAnchor)
        {
            if (!location.exists)
                return;

            if (location.fixedPose)
            {
                anchors[key] = context.Scene.MapToInstance(location.source);
                return;
            }

            var parent = location.onSeat ? seatAnchor : MapParent(location.parent);
            anchors[key] = PlaceMarker(markers, key, parent, location.localPosition, location.localRotation);
        }

        Transform MapParent(Transform source)
        {
            return context.Scene.MapToInstance(source) ?? ItemInstance.transform;
        }

        static Transform PlaceMarker(Dictionary<string, Transform> markers, string key, Transform parent, Vector3 localPosition, Quaternion localRotation)
        {
            if (parent == null)
                return null;

            if (!markers.TryGetValue(key, out var marker) || marker == null)
            {
                marker = new GameObject(MARKER_NAME) { hideFlags = HideFlags.HideAndDontSave }.transform;
                markers[key] = marker;
            }

            if (marker.parent != parent)
                marker.SetParent(parent, false);

            marker.SetLocalPositionAndRotation(localPosition, localRotation);
            return marker;
        }

        static void RemoveStale(Dictionary<string, Transform> markers, Dictionary<string, Transform> anchors, IEnumerable<string> liveKeys)
        {
            var live = new HashSet<string>(liveKeys);

            foreach (var key in markers.Keys.Where(key => !live.Contains(key)).ToList())
            {
                if (markers[key] != null)
                    Object.DestroyImmediate(markers[key].gameObject);

                markers.Remove(key);
            }

            foreach (var key in anchors.Keys.Where(key => !live.Contains(key)).ToList())
                anchors.Remove(key);
        }

        static Transform Lookup(Dictionary<string, Transform> anchors, string key)
        {
            return key != null && anchors.TryGetValue(key, out var anchor) && anchor != null ? anchor : null;
        }

        void ClearMarkers()
        {
            foreach (var markers in new[] { mountMarkers, dismountMarkers, seatMarkers, actionMarkers })
            {
                foreach (var marker in markers.Values.Where(marker => marker != null))
                    Object.DestroyImmediate(marker.gameObject);

                markers.Clear();
            }

            actionAnchors.Clear();
            seatAnchors.Clear();
            mountAnchors.Clear();
            dismountAnchors.Clear();
        }

        void DespawnItem()
        {
            ClearMarkers();

            if (ItemInstance != null)
                context.Scene.Despawn(ItemInstance);

            ItemInstance = null;
            UseSpot = null;
        }
    }
}
#endif
