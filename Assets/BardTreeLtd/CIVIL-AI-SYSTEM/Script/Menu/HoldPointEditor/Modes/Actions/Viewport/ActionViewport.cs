#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    internal sealed class ActionViewport
    {
        const float PICK_PIXELS = 9f;
        const float FACING_PIXELS = 36f;

        static readonly Color ActionColour = new Color(1f, 0.6f, 0.2f);
        static readonly Color SeatColour = new Color(0.45f, 1f, 0.5f);
        static readonly Color MountColour = new Color(0.3f, 0.8f, 1f);
        static readonly Color DismountColour = new Color(1f, 0.45f, 0.85f);

        readonly ActionSession session;
        readonly ActionPreview preview;
        readonly GizmoSettings gizmo;
        readonly DragUndoGroup dragUndo = new DragUndoGroup();

        readonly struct Target
        {
            public readonly ActionHandle Handle;
            public readonly string Key;
            public readonly Transform Anchor;
            public readonly Color Colour;
            public readonly string Label;
            public readonly bool Faces;

            public Target(ActionHandle handle, string key, Transform anchor, Color colour, string label, bool faces)
            {
                Handle = handle;
                Key = key;
                Anchor = anchor;
                Colour = colour;
                Label = label;
                Faces = faces;
            }
        }

        public ActionViewport(ActionSession session, ActionPreview preview, GizmoSettings gizmo)
        {
            this.session = session;
            this.preview = preview;
            this.gizmo = gizmo;
        }

        public void OnSceneGUI(PreviewGizmos gizmos)
        {
            var current = Event.current;
            var targets = Targets().ToList();

            if (current.type == EventType.Repaint)
                Draw(gizmos, targets);

            gizmo.HandleShortcuts(gizmos);

            if (gizmo.Tool != GizmoTool.None)
                DoGizmo(gizmos);

            // After the gizmo, which has already taken the click if it was on a handle.
            if (current.type == EventType.MouseDown && current.button == 0 && !current.alt && GUIUtility.hotControl == 0
                && TryPick(gizmos, targets, current.mousePosition, out var picked))
            {
                session.Select(picked.Handle, picked.Key);
                current.Use();
            }
        }

        IEnumerable<Target> Targets()
        {
            var state = session.State;

            foreach (var point in state.LiveActionPoints)
            {
                var anchor = preview.ActionAnchor(point);

                if (anchor != null)
                    yield return new Target(ActionHandle.ActionPoint, point.key, anchor, ActionColour, session.ActionPointLabel(point), true);
            }

            foreach (var seat in state.LiveSeats)
            {
                var anchor = preview.SeatAnchor(seat.key);

                if (anchor == null)
                    continue;

                yield return new Target(ActionHandle.Seat, seat.key, anchor, SeatColour, session.SeatLabel(seat), true);

                var from = preview.LocationAnchor(seat.key, false);

                if (from != null)
                    yield return new Target(ActionHandle.MountFrom, seat.key, from, MountColour, $"{seat.name}  ·  mount from", false);

                var to = preview.LocationAnchor(seat.key, true);

                if (to != null)
                    yield return new Target(ActionHandle.Dismount, seat.key, to, DismountColour, $"{seat.name}  ·  dismount to", false);
            }
        }

        bool IsSelected(Target target)
        {
            var state = session.State;

            if (target.Handle != state.handle)
                return false;

            return target.Handle == ActionHandle.ActionPoint ? target.Key == state.selectedActionPoint : target.Key == state.selectedSeat;
        }

        void Draw(PreviewGizmos gizmos, List<Target> targets)
        {
            Target? hovered = null;

            if (GUIUtility.hotControl == 0 && TryPick(gizmos, targets, Event.current.mousePosition, out var picked))
                hovered = picked;

            foreach (var seat in session.State.LiveSeats)
            {
                var anchor = preview.SeatAnchor(seat.key);

                if (anchor == null)
                    continue;

                var from = preview.LocationAnchor(seat.key, false);
                var to = preview.LocationAnchor(seat.key, true);

                if (from != null)
                    gizmos.DrawLine(from.position, anchor.position, MountColour * new Color(1f, 1f, 1f, 0.6f), 1.5f);

                if (to != null)
                    gizmos.DrawLine(anchor.position, to.position, DismountColour * new Color(1f, 1f, 1f, 0.6f), 1.5f);
            }

            foreach (var target in targets)
            {
                var selected = IsSelected(target);
                var isHovered = hovered.HasValue && hovered.Value.Handle == target.Handle && hovered.Value.Key == target.Key;
                var position = target.Anchor.position;

                if (target.Faces)
                    gizmos.DrawArrow(position, Vector3.ProjectOnPlane(target.Anchor.forward, Vector3.up), FACING_PIXELS, target.Colour);

                if (selected)
                    gizmos.DrawAxes(target.Anchor, 50f);

                gizmos.DrawDot(position, target.Colour, selected ? 4.5f : 3f);

                if (selected)
                    gizmos.DrawCircle(position, Color.white, 7f);

                if (isHovered)
                {
                    gizmos.DrawCircle(position, Handles.preselectionColor, 8.5f);
                    gizmos.DrawLabel(position, target.Label, target.Colour);
                }
            }
        }

        static bool TryPick(PreviewGizmos gizmos, List<Target> targets, Vector2 mouse, out Target picked)
        {
            picked = default;
            var best = PICK_PIXELS;
            var found = false;

            if (!gizmos.InView(mouse))
                return false;

            foreach (var target in targets)
            {
                if (!gizmos.TryToGuiInView(target.Anchor.position, out var gui))
                    continue;

                var distance = Vector2.Distance(gui, mouse);

                // Ties go to the later target: a mount location usually starts on its seat.
                if (distance <= best)
                {
                    best = distance;
                    picked = target;
                    found = true;
                }
            }

            return found;
        }

        void DoGizmo(PreviewGizmos gizmos)
        {
            var state = session.State;
            var wasDragging = gizmos.IsDragging;
            var undoName = gizmo.Tool == GizmoTool.Rotate ? "Rotate Action Point" : "Move Action Point";

            switch (state.handle)
            {
                case ActionHandle.ActionPoint:
                    var point = state.SelectedActionPoint;

                    if (point != null && point.Editable)
                        Handle(gizmos, preview.Marker(ActionHandle.ActionPoint, point.key), undoName, marker => marker.GetLocalPositionAndRotation(out point.localPosition, out point.localRotation));

                    break;

                case ActionHandle.Seat:
                    var seat = state.SelectedSeat;

                    if (seat != null && seat.Editable)
                        Handle(gizmos, preview.Marker(ActionHandle.Seat, seat.key), undoName, marker => marker.GetLocalPositionAndRotation(out seat.localPosition, out seat.localRotation));

                    break;

                default:
                    var owner = state.SelectedSeat;
                    var dismounting = state.handle == ActionHandle.Dismount;
                    var location = owner?.Location(dismounting);

                    if (location != null && location.Editable)
                        Handle(gizmos, preview.Marker(state.handle, owner.key), undoName, marker => marker.GetLocalPositionAndRotation(out location.localPosition, out location.localRotation));

                    break;
            }

            dragUndo.Track(wasDragging, gizmos.IsDragging, undoName);
        }

        void Handle(PreviewGizmos gizmos, Transform marker, string undoName, System.Action<Transform> write)
        {
            if (marker == null || !gizmos.TransformHandle(marker, gizmo, () => session.RecordMove(undoName)))
                return;

            write(marker);
            session.NotifyChanged();
        }
    }
}
#endif
