#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    [Serializable]
    internal sealed class ActionPointDraft
    {
        public string key = AgentPointDraft.NewKey();

        public int sourceIndex = -1;

        public Transform centre;

        // False: the agent stands at the item's use spot, as it does for a POI with no centre.
        public bool ownPoint;

        // A centre that is the item's root or outside it is kept as it is.
        public bool fixedPose;

        public Transform parent;
        public bool sharesData;
        public string name;
        public int type;
        public bool performedStanding;
        public Vector3 localPosition;
        public Quaternion localRotation = Quaternion.identity;
        public EndpointBehaviour behaviour = new EndpointBehaviour();
        public bool removed;

        public bool IsNew => sourceIndex < 0;

        public bool Editable => ownPoint && !fixedPose;

        public ActionPointDraft Clone()
        {
            var copy = (ActionPointDraft)MemberwiseClone();
            copy.behaviour = EndpointCopy.Clone(behaviour);
            return copy;
        }

        public bool SameAs(ActionPointDraft other)
        {
            return other != null
                && removed == other.removed
                && ownPoint == other.ownPoint
                && parent == other.parent
                && name == other.name
                && type == other.type
                && performedStanding == other.performedStanding
                && (!Editable || HoldPointDrafts.SamePose(localPosition, localRotation, other.localPosition, other.localRotation))
                && EndpointCopy.Same(behaviour, other.behaviour);
        }
    }

    [Serializable]
    internal sealed class LocationDraft
    {
        public bool exists;
        public Transform source;

        // Used when not on the seat: a new seat has no transform to parent to until it is saved.
        public Transform parent;
        public bool onSeat = true;

        public bool fixedPose;
        public string name;
        public Vector3 localPosition;
        public Quaternion localRotation = Quaternion.identity;

        public bool Editable => exists && !fixedPose;

        public LocationDraft Clone() => (LocationDraft)MemberwiseClone();

        public bool SameAs(LocationDraft other)
        {
            return other != null
                && exists == other.exists
                && (!exists || name == other.name && (fixedPose || HoldPointDrafts.SamePose(localPosition, localRotation, other.localPosition, other.localRotation)));
        }
    }

    [Serializable]
    internal sealed class SeatDraft
    {
        public string key = AgentPointDraft.NewKey();

        public SeatService source;

        public Transform parent;

        // A seat on the item's own root cannot move without the item.
        public bool fixedPose;

        public string name;
        public Vector3 localPosition;
        public Quaternion localRotation = Quaternion.identity;

        public LocationDraft mountFrom = new LocationDraft { name = SeatText.MOUNT_SEAT_MOUNT_SLOT };
        public LocationDraft dismount = new LocationDraft { name = SeatText.MOUNT_SEAT_DISMOUNT_SLOT };

        public float distanceTolerance;
        public bool control;
        public MOUNT_TRANSITION_STYLE transitionStyle = MOUNT_TRANSITION_STYLE.BLEND;
        public float transitionLeadIn = 0.25f;
        public EndpointBehaviour mountBehaviour = new EndpointBehaviour { holdLastPose = true };
        public EndpointBehaviour dismountBehaviour = new EndpointBehaviour();

        public bool removed;

        public bool IsNew => source == null;

        public bool Editable => !fixedPose;

        public LocationDraft Location(bool dismounting) => dismounting ? dismount : mountFrom;

        public SeatDraft Clone()
        {
            var copy = (SeatDraft)MemberwiseClone();
            copy.mountFrom = mountFrom.Clone();
            copy.dismount = dismount.Clone();
            copy.mountBehaviour = EndpointCopy.Clone(mountBehaviour);
            copy.dismountBehaviour = EndpointCopy.Clone(dismountBehaviour);
            return copy;
        }

        public bool SameAs(SeatDraft other)
        {
            return other != null
                && removed == other.removed
                && name == other.name
                && (fixedPose || HoldPointDrafts.SamePose(localPosition, localRotation, other.localPosition, other.localRotation))
                && mountFrom.SameAs(other.mountFrom)
                && dismount.SameAs(other.dismount)
                && Mathf.Approximately(distanceTolerance, other.distanceTolerance)
                && control == other.control
                && transitionStyle == other.transitionStyle
                && Mathf.Approximately(transitionLeadIn, other.transitionLeadIn)
                && EndpointCopy.Same(mountBehaviour, other.mountBehaviour)
                && EndpointCopy.Same(dismountBehaviour, other.dismountBehaviour);
        }
    }

    internal enum ActionHandle
    {
        ActionPoint,
        Seat,
        MountFrom,
        Dismount
    }

    // Undo records this rather than the preview copies, which are thrown away and respawned.
    internal sealed class ActionDraftState : ScriptableObject
    {
        public Item item;
        public bool hasMount;

        public List<ActionPointDraft> actionPoints = new List<ActionPointDraft>();
        public string selectedActionPoint = "";

        public List<SeatDraft> seats = new List<SeatDraft>();
        public string selectedSeat = "";

        // Which of the selected things the gizmo moves.
        public ActionHandle handle;

        public ActionPointDraft SelectedActionPoint => actionPoints.FirstOrDefault(point => point.key == selectedActionPoint && !point.removed);

        public SeatDraft SelectedSeat => seats.FirstOrDefault(seat => seat.key == selectedSeat && !seat.removed);

        public IEnumerable<ActionPointDraft> LiveActionPoints => actionPoints.Where(point => !point.removed);

        public IEnumerable<SeatDraft> LiveSeats => seats.Where(seat => !seat.removed);
    }

    internal static class ActionDrafts
    {
        public static List<ActionPointDraft> ReadActionPoints(Item item)
        {
            var drafts = new List<ActionPointDraft>();

            if (item == null)
                return drafts;

            using var serialized = new SerializedObject(item);
            var services = serialized.FindProperty("poiActionCollection.services");

            if (services == null || !services.isArray)
                return drafts;

            var dataIds = new List<long>();

            for (int i = 0; i < services.arraySize; i++)
            {
                var data = services.GetArrayElementAtIndex(i).FindPropertyRelative("data");
                dataIds.Add(data != null && data.propertyType == SerializedPropertyType.ManagedReference ? data.managedReferenceId : -1);
            }

            for (int i = 0; i < services.arraySize; i++)
            {
                var data = services.GetArrayElementAtIndex(i).FindPropertyRelative("data");
                var centre = data?.FindPropertyRelative("centre")?.objectReferenceValue as Transform;
                var type = data?.FindPropertyRelative("type")?.intValue ?? 0;
                var behaviour = (data?.managedReferenceValue as POI)?.GetEndpointBehaviour();
                var owned = centre != null && centre != item.transform && centre.IsChildOf(item.transform);

                var draft = new ActionPointDraft
                {
                    sourceIndex = i,
                    centre = centre,
                    ownPoint = centre != null,
                    fixedPose = centre != null && !owned,
                    parent = owned ? centre.parent : item.transform,
                    sharesData = dataIds[i] >= 0 && dataIds.Count(id => id == dataIds[i]) > 1,
                    name = centre != null ? centre.name : ActionNames.TypeName(type),
                    type = type,
                    performedStanding = data?.FindPropertyRelative("performedStanding")?.boolValue ?? false,
                    behaviour = EndpointCopy.Clone(behaviour),
                };

                if (owned)
                    centre.GetLocalPositionAndRotation(out draft.localPosition, out draft.localRotation);

                drafts.Add(draft);
            }

            return drafts;
        }

        public static List<SeatDraft> ReadSeats(Item item)
        {
            var drafts = new List<SeatDraft>();

            if (item == null)
                return drafts;

            foreach (var seat in item.GetComponentsInChildren<SeatService>(true))
            {
                using var serialized = new SerializedObject(seat);
                var data = serialized.FindProperty("data")?.managedReferenceValue as SeatData;
                var onRoot = seat.transform == item.transform;

                var draft = new SeatDraft
                {
                    source = seat,
                    parent = onRoot ? null : seat.transform.parent,
                    fixedPose = onRoot,
                    name = seat.name,
                };

                if (!onRoot)
                    seat.transform.GetLocalPositionAndRotation(out draft.localPosition, out draft.localRotation);

                if (data != null)
                {
                    draft.distanceTolerance = data.GetDistanceTolerance();
                    draft.control = data.HasApplicator();
                    draft.transitionStyle = data.GetTransitionStyle();
                    draft.transitionLeadIn = data.GetTransitionLeadIn();
                    draft.mountBehaviour = EndpointCopy.Clone(data.GetMountBehaviour());
                    draft.dismountBehaviour = EndpointCopy.Clone(data.GetDismountBehaviour());
                    draft.mountFrom = ReadLocation(data.GetMountFromLocation(), seat.transform, item, SeatText.MOUNT_SEAT_MOUNT_SLOT);
                    draft.dismount = ReadLocation(data.GetDismountLocation(false), seat.transform, item, SeatText.MOUNT_SEAT_DISMOUNT_SLOT);
                }

                drafts.Add(draft);
            }

            return drafts;
        }

        public static bool HasMount(Item item)
        {
            return item != null && item.GetComponentInChildren<MountService>(true) != null;
        }

        static LocationDraft ReadLocation(Transform source, Transform seat, Item item, string defaultName)
        {
            if (source == null)
                return new LocationDraft { name = defaultName };

            var draft = new LocationDraft
            {
                exists = true,
                source = source,
                parent = source.parent,
                onSeat = source.parent == seat,
                fixedPose = source == seat || source == item.transform || !source.IsChildOf(item.transform),
                name = source.name,
            };

            if (!draft.fixedPose)
                source.GetLocalPositionAndRotation(out draft.localPosition, out draft.localRotation);

            return draft;
        }

        public static bool Unchanged(List<ActionPointDraft> drafts, List<ActionPointDraft> baseline)
        {
            return drafts.Count(draft => !(draft.IsNew && draft.removed)) == baseline.Count
                && drafts.All(draft => draft.IsNew ? draft.removed : draft.SameAs(baseline.FirstOrDefault(read => read.sourceIndex == draft.sourceIndex)));
        }

        public static bool Unchanged(List<SeatDraft> drafts, List<SeatDraft> baseline)
        {
            return drafts.Count(draft => !(draft.IsNew && draft.removed)) == baseline.Count
                && drafts.All(draft => draft.IsNew ? draft.removed : draft.SameAs(baseline.FirstOrDefault(read => read.source == draft.source)));
        }
    }
}
#endif
