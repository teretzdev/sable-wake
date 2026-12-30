#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    internal sealed class ActionSession : IDisposable
    {
        public event Action Changed;

        public ActionSession()
        {
            State = ScriptableObject.CreateInstance<ActionDraftState>();
            State.hideFlags = HideFlags.HideAndDontSave;
        }

        public ActionDraftState State { get; private set; }

        public List<ActionPointDraft> ActionBaseline { get; private set; } = new List<ActionPointDraft>();

        public List<SeatDraft> SeatBaseline { get; private set; } = new List<SeatDraft>();

        // Left as typed: reading Euler angles back turns -10 into 350 mid-edit.
        public bool EditingFields { get; private set; }

        public bool ItemChanged => State.item != null
            && (!ActionDrafts.Unchanged(State.actionPoints, ActionBaseline) || !ActionDrafts.Unchanged(State.seats, SeatBaseline));

        public void LoadItem(Item item)
        {
            State.item = item;
            State.actionPoints = ActionDrafts.ReadActionPoints(item);
            State.seats = ActionDrafts.ReadSeats(item);
            ReloadBaseline();
            State.selectedActionPoint = State.actionPoints.FirstOrDefault()?.key ?? "";
            State.selectedSeat = State.seats.FirstOrDefault()?.key ?? "";
            State.handle = State.actionPoints.Count == 0 && State.seats.Count > 0 ? ActionHandle.Seat : ActionHandle.ActionPoint;
        }

        public void ReloadBaseline()
        {
            State.hasMount = ActionDrafts.HasMount(State.item);
            ActionBaseline = ActionDrafts.ReadActionPoints(State.item);
            SeatBaseline = ActionDrafts.ReadSeats(State.item);
        }

        public void Edit(string undoName, Action change)
        {
            Undo.RecordObject(State, undoName);
            change();
            Changed?.Invoke();
        }

        // For a gizmo that moves a marker itself, then writes its pose back.
        public void RecordMove(string undoName)
        {
            Undo.RecordObject(State, undoName);
        }

        public void NotifyChanged()
        {
            Changed?.Invoke();
        }

        // Kept in the drafts so undo returns to it, but not an undo step of its own.
        public void Select(ActionHandle handle, string key)
        {
            State.handle = handle;

            if (handle == ActionHandle.ActionPoint)
                State.selectedActionPoint = key;
            else
                State.selectedSeat = key;

            Changed?.Invoke();
        }

        public void EditActionPoint(string undoName, Action<ActionPointDraft> change)
        {
            var point = State.SelectedActionPoint;

            if (point != null)
                Edit(undoName, () => change(point));
        }

        public void EditSeat(string undoName, Action<SeatDraft> change)
        {
            var seat = State.SelectedSeat;

            if (seat != null)
                Edit(undoName, () => change(seat));
        }

        public void EditFields(Action edit)
        {
            EditingFields = true;
            edit();
            EditingFields = false;
        }

        public void AddActionPoint(int type, Vector3 localPosition, Quaternion localRotation)
        {
            Edit("Add Action Point", () =>
            {
                var point = new ActionPointDraft
                {
                    parent = State.item.transform,
                    name = ActionNames.TypeName(type),
                    type = type,
                    ownPoint = true,
                    localPosition = localPosition,
                    localRotation = localRotation,
                };

                State.actionPoints.Add(point);
                State.selectedActionPoint = point.key;
                State.handle = ActionHandle.ActionPoint;
            });
        }

        public void RemoveActionPoint()
        {
            var point = State.SelectedActionPoint;

            if (point == null)
                return;

            Edit("Remove Action Point", () =>
            {
                State.selectedActionPoint = Neighbour(State.LiveActionPoints.ToList(), point, draft => draft.key);

                if (point.IsNew)
                    State.actionPoints.Remove(point);
                else
                    point.removed = true;
            });
        }

        // Standing somewhere of its own starts where the item's use spot is, so nothing jumps.
        public void SetOwnPoint(bool ownPoint, Vector3 useSpotPosition, Quaternion useSpotRotation)
        {
            EditActionPoint("Change Action Point", point =>
            {
                point.ownPoint = ownPoint;

                if (!ownPoint || point.centre != null)
                    return;

                point.parent = State.item.transform;
                point.localPosition = useSpotPosition;
                point.localRotation = useSpotRotation;
            });
        }

        public void AddSeat(Vector3 localPosition, Quaternion localRotation)
        {
            Edit("Add Seat", () =>
            {
                var seat = new SeatDraft
                {
                    parent = State.item.transform,
                    name = $"Seat {State.LiveSeats.Count() + 1}",
                    localPosition = localPosition,
                    localRotation = localRotation,
                };

                // Stepped back from the seat, facing it, so there is somewhere to walk to straight away.
                seat.mountFrom.exists = true;
                seat.mountFrom.localPosition = Vector3.back * 0.6f;

                State.seats.Add(seat);
                State.selectedSeat = seat.key;
                State.handle = ActionHandle.Seat;
            });
        }

        public void RemoveSeat()
        {
            var seat = State.SelectedSeat;

            if (seat == null)
                return;

            Edit("Remove Seat", () =>
            {
                State.selectedSeat = Neighbour(State.LiveSeats.ToList(), seat, draft => draft.key);

                if (seat.IsNew)
                    State.seats.Remove(seat);
                else
                    seat.removed = true;

                if (State.handle != ActionHandle.ActionPoint && State.SelectedSeat == null)
                    State.handle = ActionHandle.ActionPoint;
            });
        }

        public void SetLocation(bool dismounting, bool exists)
        {
            EditSeat(dismounting ? "Change Dismount Location" : "Change Mount Location", seat =>
            {
                var location = seat.Location(dismounting);
                location.exists = exists;

                if (exists && location.source == null)
                {
                    location.onSeat = true;
                    location.localPosition = Vector3.back * 0.6f;
                    location.localRotation = Quaternion.identity;
                }

                var handle = dismounting ? ActionHandle.Dismount : ActionHandle.MountFrom;

                if (exists)
                    State.handle = handle;
                else if (State.handle == handle)
                    State.handle = ActionHandle.Seat;
            });
        }

        public void EditBehaviour(string undoName, Func<EndpointBehaviour> behaviour, Action<EndpointBehaviour> change)
        {
            var target = behaviour();

            if (target != null)
                Edit(undoName, () => change(target));
        }

        public void Revert()
        {
            Edit("Revert Item Actions", () =>
            {
                var selectedPoint = State.SelectedActionPoint?.sourceIndex ?? -1;
                var selectedSeat = State.SelectedSeat?.source;

                State.actionPoints = ActionBaseline.Select(point => point.Clone()).ToList();
                State.seats = SeatBaseline.Select(seat => seat.Clone()).ToList();

                State.selectedActionPoint = (State.actionPoints.FirstOrDefault(point => point.sourceIndex == selectedPoint) ?? State.actionPoints.FirstOrDefault())?.key ?? "";
                State.selectedSeat = (State.seats.FirstOrDefault(seat => seat.source == selectedSeat) ?? State.seats.FirstOrDefault())?.key ?? "";
            });
        }

        public void ClearUndo()
        {
            Undo.ClearUndo(State);
        }

        public string ActionPointLabel(ActionPointDraft point)
        {
            var baseline = point.IsNew ? null : ActionBaseline.FirstOrDefault(read => read.sourceIndex == point.sourceIndex);
            var where = point.ownPoint ? point.name : "item use spot";

            return $"{ActionNames.TypeName(point.type)}  ·  {where}{ChangeMark(point.IsNew, point.SameAs(baseline))}";
        }

        public string SeatLabel(SeatDraft seat)
        {
            var baseline = seat.IsNew ? null : SeatBaseline.FirstOrDefault(read => read.source == seat.source);
            var control = seat.control ? "  ·  control" : "";

            return $"{seat.name}{control}{ChangeMark(seat.IsNew, seat.SameAs(baseline))}";
        }

        static string ChangeMark(bool isNew, bool unchanged)
        {
            return isNew ? "  (new)" : unchanged ? "" : "  *";
        }

        static string Neighbour<T>(List<T> live, T removing, Func<T, string> key)
        {
            var index = live.IndexOf(removing);
            live.Remove(removing);

            return live.Count > 0 ? key(live[Mathf.Clamp(index, 0, live.Count - 1)]) : "";
        }

        public void Dispose()
        {
            if (State == null)
                return;

            // Its steps would otherwise stay on the undo stack doing nothing.
            Undo.ClearUndo(State);
            Object.DestroyImmediate(State);
            State = null;
        }
    }
}
#endif
