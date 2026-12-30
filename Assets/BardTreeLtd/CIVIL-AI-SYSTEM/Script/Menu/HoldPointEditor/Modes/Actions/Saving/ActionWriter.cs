#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Animation.Dynamic;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold;
using BardTreeLtd.Shared.Utils.Editor;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    internal static class ActionWriter
    {
        const string UNDO_NAME = "Save Item Actions";

        public static bool NeedsRestructure(ActionDraftState state)
        {
            var item = state.item;

            if (item == null)
                return false;

            return state.actionPoints.Any(point => !point.removed && point.Editable && point.centre == null)
                || state.seats.Any(seat => seat.IsNew ? !seat.removed : seat.removed)
                || state.seats.Any(seat => !seat.removed && (NeedsCreating(seat.mountFrom) || NeedsCreating(seat.dismount)))
                || state.seats.Any(seat => !seat.removed) && !ActionDrafts.HasMount(item)
                || Deletions(state).Any();
        }

        public static (int added, int removed, int changed) CountChanges(ActionSession session)
        {
            var state = session.State;
            var points = state.actionPoints;
            var seats = state.seats;

            return (
                points.Count(point => point.IsNew && !point.removed) + seats.Count(seat => seat.IsNew && !seat.removed),
                points.Count(point => !point.IsNew && point.removed) + seats.Count(seat => !seat.IsNew && seat.removed),
                points.Count(point => !point.IsNew && !point.removed && !point.SameAs(session.ActionBaseline.FirstOrDefault(read => read.sourceIndex == point.sourceIndex)))
                    + seats.Count(seat => !seat.IsNew && !seat.removed && !seat.SameAs(session.SeatBaseline.FirstOrDefault(read => read.source == seat.source))));
        }

        public static HoldPointSaveResult Save(ActionDraftState state)
        {
            var item = state.item;
            var deleteSources = Deletions(state).ToList();

            using var target = new HoldPointEditTarget(item.gameObject, NeedsRestructure(state), UNDO_NAME);
            var result = target.NewResult();

            var targetItem = target.Map(item);
            // Mapped before anything is destroyed, while sibling indices still match the source.
            var deletions = deleteSources.Select(source => MapObject(target, source)).Where(mapped => mapped != null).ToList();

            var centres = WriteActionCentres(target, targetItem, state.actionPoints);
            WriteActionList(target, targetItem, state.actionPoints, centres);
            WriteSeats(target, targetItem, state, result);

            foreach (var mapped in deletions)
                target.Destroy(mapped);

            return result;
        }

        static bool NeedsCreating(LocationDraft location) => location.exists && location.source == null;

        static Object MapObject(HoldPointEditTarget target, Object source)
        {
            switch (source)
            {
                case GameObject gameObject:
                    var mapped = target.Map(gameObject.transform);
                    return mapped != null ? mapped.gameObject : null;
                case SeatService seat:
                    return target.Map(seat);
                default:
                    return null;
            }
        }

        static Dictionary<ActionPointDraft, Transform> WriteActionCentres(HoldPointEditTarget target, Item targetItem, List<ActionPointDraft> drafts)
        {
            var centres = new Dictionary<ActionPointDraft, Transform>();

            foreach (var draft in drafts.Where(draft => !draft.removed && draft.Editable))
            {
                var centre = target.Map(draft.centre);

                if (centre != null)
                {
                    target.Record(centre);
                    centre.SetLocalPositionAndRotation(draft.localPosition, draft.localRotation);

                    if (centre.name != draft.name)
                    {
                        target.Record(centre.gameObject);
                        centre.gameObject.name = draft.name;
                    }
                }
                else
                {
                    var parent = target.Map(draft.parent);
                    centre = target.CreateChild(parent != null ? parent : targetItem.transform, draft.name, draft.localPosition, draft.localRotation).transform;
                }

                centres[draft] = centre;
            }

            return centres;
        }

        static void WriteActionList(HoldPointEditTarget target, Item targetItem, List<ActionPointDraft> drafts, Dictionary<ActionPointDraft, Transform> centres)
        {
            using var serialized = new SerializedObject(targetItem);
            var collection = serialized.FindProperty("poiActionCollection");

            if (collection.managedReferenceValue == null)
            {
                collection.managedReferenceValue = new POICollectionService();
                target.Apply(serialized);
                serialized.Update();
            }

            var services = serialized.FindProperty("poiActionCollection.services");
            var behaviours = new List<(int index, ActionPointDraft draft)>();

            foreach (var draft in drafts.Where(draft => !draft.IsNew && !draft.removed && draft.sourceIndex < services.arraySize))
            {
                var element = services.GetArrayElementAtIndex(draft.sourceIndex);
                var existing = element.FindPropertyRelative("data.centre")?.objectReferenceValue as Transform;
                // A fixed centre is the item itself or outside it, and is left as it is.
                var centre = draft.fixedPose ? existing : CentreFor(draft, centres);

                if (draft.sharesData)
                {
                    // Replaced rather than edited: the data is another POI's too.
                    element.managedReferenceValue = NewPOIService(draft.type, centre, draft.performedStanding);
                }
                else
                {
                    element.FindPropertyRelative("data.type").intValue = draft.type;
                    element.FindPropertyRelative("data.centre").objectReferenceValue = centre;
                    element.FindPropertyRelative("data.performedStanding").boolValue = draft.performedStanding;
                }

                behaviours.Add((draft.sourceIndex, draft));
            }

            foreach (var draft in drafts.Where(draft => draft.IsNew && !draft.removed))
            {
                services.arraySize++;
                services.GetArrayElementAtIndex(services.arraySize - 1).managedReferenceValue = NewPOIService(draft.type, CentreFor(draft, centres), draft.performedStanding);
                behaviours.Add((services.arraySize - 1, draft));
            }

            // New POIs' fields are only reachable once they have been applied.
            target.Apply(serialized);
            serialized.Update();
            services = serialized.FindProperty("poiActionCollection.services");

            foreach (var (index, draft) in behaviours)
            {
                EndpointProperty.Write(services.GetArrayElementAtIndex(index).FindPropertyRelative("data.endpointBehaviour"), draft.behaviour);
            }

            foreach (var index in drafts.Where(draft => !draft.IsNew && draft.removed).Select(draft => draft.sourceIndex).OrderByDescending(index => index))
            {
                if (index < services.arraySize)
                    services.DeleteArrayElementAtIndex(index);
            }

            target.Apply(serialized);
        }

        static Transform CentreFor(ActionPointDraft draft, Dictionary<ActionPointDraft, Transform> centres)
        {
            return draft.ownPoint && centres.TryGetValue(draft, out var centre) ? centre : null;
        }

        static POIService NewPOIService(int type, Transform centre, bool performedStanding)
        {
            var poi = new POI();
            poi.SetType(type);
            poi.SetPosition(centre);
            poi.SetPerformedStanding(performedStanding);
            return new POIService(poi);
        }

        static void WriteSeats(HoldPointEditTarget target, Item targetItem, ActionDraftState state, HoldPointSaveResult result)
        {
            var live = state.seats.Where(seat => !seat.removed).ToList();

            if (live.Count > 0 && targetItem.GetComponentInChildren<MountService>(true) == null)
                target.AddComponent<MountService>(targetItem.gameObject);

            foreach (var seat in live)
            {
                SeatService service;

                if (seat.IsNew)
                {
                    var parent = target.Map(seat.parent);
                    var created = target.CreateChild(parent != null ? parent : targetItem.transform, seat.name, seat.localPosition, seat.localRotation);
                    service = target.AddComponent<SeatService>(created);
                }
                else
                {
                    service = target.Map(seat.source);

                    if (service == null)
                    {
                        result.Warnings.Add($"{seat.name}: its Seat Service could not be found, so it was not saved.");
                        continue;
                    }

                    if (!seat.fixedPose)
                    {
                        target.Record(service.transform);
                        service.transform.SetLocalPositionAndRotation(seat.localPosition, seat.localRotation);

                        if (service.gameObject.name != seat.name)
                        {
                            target.Record(service.gameObject);
                            service.gameObject.name = seat.name;
                        }
                    }
                }

                WriteSeatData(target, service, seat);
            }
        }

        static void WriteSeatData(HoldPointEditTarget target, SeatService service, SeatDraft seat)
        {
            var mountFrom = WriteLocation(target, seat.mountFrom, service.transform, out var writeMountFrom);
            var dismount = WriteLocation(target, seat.dismount, service.transform, out var writeDismount);

            using var serialized = new SerializedObject(service);
            var data = serialized.FindProperty("data");

            if (data.managedReferenceValue == null)
            {
                data.managedReferenceValue = new SeatData(seat.control, null);
                target.Apply(serialized);
                serialized.Update();
            }

            if (writeMountFrom)
                serialized.FindProperty("data.mountFromLocation").objectReferenceValue = mountFrom;

            if (writeDismount)
                serialized.FindProperty("data.dismountLocation").objectReferenceValue = dismount;

            serialized.FindProperty("data.distanceTolerance").floatValue = seat.distanceTolerance;
            serialized.FindProperty("data.hasApplicator").boolValue = seat.control;
            serialized.FindProperty("data.transitionStyle").intValue = (int)seat.transitionStyle;
            serialized.FindProperty("data.transitionLeadIn").floatValue = seat.transitionLeadIn;
            EndpointProperty.Write(serialized.FindProperty("data.mountBehaviour"), seat.mountBehaviour);
            EndpointProperty.Write(serialized.FindProperty("data.dismountBehaviour"), seat.dismountBehaviour);

            target.Apply(serialized);
        }

        // write is false for a fixed location, which is left pointing where it did.
        static Transform WriteLocation(HoldPointEditTarget target, LocationDraft location, Transform seat, out bool write)
        {
            write = !location.fixedPose;

            if (!write)
                return null;

            if (!location.exists)
                return null;

            var existing = target.Map(location.source);

            if (existing != null)
            {
                target.Record(existing);
                existing.SetLocalPositionAndRotation(location.localPosition, location.localRotation);

                if (existing.name != location.name)
                {
                    target.Record(existing.gameObject);
                    existing.gameObject.name = location.name;
                }

                return existing;
            }

            var parent = location.onSeat ? seat : target.Map(location.parent);

            return target.CreateChild(parent != null ? parent : seat, location.name, location.localPosition, location.localRotation).transform;
        }

        // Objects only these drafts used, with nothing else on or under them.
        static IEnumerable<Object> Deletions(ActionDraftState state)
        {
            var item = state.item;

            if (item == null)
                yield break;

            var used = UsedTransforms(state);
            var seen = new HashSet<Object>();

            foreach (var point in state.actionPoints.Where(point => !point.IsNew && point.centre != null && (point.removed || !point.ownPoint)))
            {
                if (Deletable(item, point.centre, used) && seen.Add(point.centre.gameObject))
                    yield return point.centre.gameObject;
            }

            foreach (var seat in state.seats.Where(seat => !seat.IsNew))
            {
                var locations = new[] { seat.mountFrom, seat.dismount }.Where(location => location.source != null).ToList();
                var seatObjectGoes = false;

                if (seat.removed)
                {
                    seatObjectGoes = SeatObjectDeletable(item, seat, locations, used);
                    Object whole = seatObjectGoes ? seat.source.gameObject : seat.source;

                    if (seen.Add(whole))
                        yield return whole;
                }

                foreach (var location in locations.Where(location => seat.removed || !location.exists))
                {
                    // Already going with the seat's object.
                    if (seatObjectGoes && location.source.IsChildOf(seat.source.transform))
                        continue;

                    if (Deletable(item, location.source, used) && seen.Add(location.source.gameObject))
                        yield return location.source.gameObject;
                }
            }
        }

        static HashSet<Transform> UsedTransforms(ActionDraftState state)
        {
            var item = state.item;
            var used = new HashSet<Transform> { item.handlePoint, item.storagePoint, item.useSpot };

            foreach (var point in state.actionPoints.Where(point => !point.removed && point.ownPoint && point.centre != null))
                used.Add(point.centre);

            foreach (var seat in state.seats.Where(seat => !seat.removed))
            {
                if (seat.source != null)
                    used.Add(seat.source.transform);

                foreach (var location in new[] { seat.mountFrom, seat.dismount }.Where(location => location.exists && location.source != null))
                    used.Add(location.source);
            }

            using var serialized = new SerializedObject(item);
            var services = serialized.FindProperty("poiCollection.services");

            if (services != null && services.isArray)
            {
                for (int i = 0; i < services.arraySize; i++)
                {
                    if (services.GetArrayElementAtIndex(i).FindPropertyRelative("data.centre")?.objectReferenceValue is Transform centre)
                        used.Add(centre);
                }
            }

            used.Remove(null);
            return used;
        }

        static bool Deletable(Item item, Transform transform, HashSet<Transform> used)
        {
            return transform != null
                && transform != item.transform
                && transform.IsChildOf(item.transform)
                && !used.Contains(transform)
                && transform.childCount == 0
                && transform.GetComponents<Component>().Length == 1;
        }

        static bool SeatObjectDeletable(Item item, SeatDraft seat, List<LocationDraft> locations, HashSet<Transform> used)
        {
            var transform = seat.source.transform;

            if (transform == item.transform || used.Contains(transform))
                return false;

            var components = transform.GetComponents<Component>();

            if (components.Length != 2 || transform.GetComponents<SeatService>().Length != 1)
                return false;

            var own = new HashSet<Transform>(locations.Select(location => location.source));

            foreach (Transform child in transform)
            {
                if (!own.Contains(child) || !Deletable(item, child, used))
                    return false;
            }

            return true;
        }
    }

    // Field by field rather than boxedValue, which is not relied on inside [SerializeReference] data.
    internal static class EndpointProperty
    {
        public static void Write(SerializedProperty property, EndpointBehaviour behaviour)
        {
            if (property == null || behaviour == null)
                return;

            property.FindPropertyRelative("poiAction").boolValue = behaviour.poiAction;
            property.FindPropertyRelative("actionId").intValue = behaviour.actionId;
            property.FindPropertyRelative("lengthEnforcementMode").intValue = (int)behaviour.lengthEnforcementMode;
            property.FindPropertyRelative("holdLastPose").boolValue = behaviour.holdLastPose;

            var aim = behaviour.GetLengthAim() ?? Array.Empty<float>();
            property.FindPropertyRelative("lengthAim").WriteArray(aim, (element, length) => element.floatValue = length);

            var group = behaviour.dynamicAnimationGroup ?? new DynamicAnimationGroup();
            var groupProperty = property.FindPropertyRelative("dynamicAnimationGroup");
            groupProperty.FindPropertyRelative("clipSelectionMode").intValue = (int)group.clipSelectionMode;
            groupProperty.FindPropertyRelative("rigidSets").boolValue = group.rigidSets;
            groupProperty.FindPropertyRelative("layer").stringValue = group.layer ?? "";

            var sets = group.collections ?? Array.Empty<DynamicAnimationSet>();
            groupProperty.FindPropertyRelative("collections").WriteArray(sets, (element, set) =>
            {
                element.FindPropertyRelative("start").objectReferenceValue = set?.start;
                element.FindPropertyRelative("middle").objectReferenceValue = set?.middle;
                element.FindPropertyRelative("end").objectReferenceValue = set?.end;
            });
        }
    }
}
#endif
