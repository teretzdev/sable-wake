#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    internal sealed class HoldViewport
    {
        const float PICK_PIXELS = 9f;
        static readonly Color AgentPointColour = new Color(0.3f, 0.8f, 1f);
        static readonly Color ItemPointColour = Color.yellow;

        readonly HoldSession session;
        readonly HoldPreview preview;
        readonly HoldViewSettings settings;
        readonly DragUndoGroup dragUndo = new DragUndoGroup();

        public HoldViewport(HoldSession session, HoldPreview preview, HoldViewSettings settings)
        {
            this.session = session;
            this.preview = preview;
            this.settings = settings;
        }

        public void OnSceneGUI(PreviewGizmos gizmos)
        {
            var current = Event.current;

            if (current.type == EventType.Repaint)
                DrawPoints(gizmos);

            settings.Gizmo.HandleShortcuts(gizmos);

            if (settings.Gizmo.Tool != GizmoTool.None)
                DoGizmo(gizmos);

            // After the gizmo, which has already taken the click if it was on a handle.
            if (current.type == EventType.MouseDown && current.button == 0 && !current.alt && GUIUtility.hotControl == 0
                && TryPickPoint(gizmos, current.mousePosition, out var key, out var isAgentPoint))
            {
                SelectPoint(key, isAgentPoint);
                current.Use();
            }
        }

        void DoGizmo(PreviewGizmos gizmos)
        {
            var wasDragging = gizmos.IsDragging;
            var undoName = settings.Gizmo.Tool == GizmoTool.Rotate ? "Rotate Hold Point" : "Move Hold Point";

            if (settings.Target == HoldGizmoTarget.AgentPoint)
                AgentPointGizmo(gizmos, undoName);
            else
                ItemPointGizmo(gizmos, undoName);

            dragUndo.Track(wasDragging, gizmos.IsDragging, undoName);
        }

        bool TryPickPoint(PreviewGizmos gizmos, Vector2 mouse, out string key, out bool isAgentPoint)
        {
            key = null;
            isAgentPoint = false;
            var best = PICK_PIXELS;

            if (!gizmos.InView(mouse))
                return false;

            if (settings.ShowAgentPoints)
            {
                foreach (var pair in preview.AgentMarkers)
                {
                    if (pair.Value != null && gizmos.TryToGuiInView(pair.Value.transform.position, out var gui) && Vector2.Distance(gui, mouse) < best)
                    {
                        best = Vector2.Distance(gui, mouse);
                        key = pair.Key;
                        isAgentPoint = true;
                    }
                }
            }

            if (settings.ShowItemPoints)
            {
                foreach (var pair in preview.ItemMarkers)
                {
                    // Ties go to the item point, which sits exactly on the agent point holding it.
                    if (pair.Value != null && gizmos.TryToGuiInView(pair.Value.position, out var gui) && Vector2.Distance(gui, mouse) <= best)
                    {
                        best = Vector2.Distance(gui, mouse);
                        key = pair.Key;
                        isAgentPoint = false;
                    }
                }
            }

            return key != null;
        }

        void SelectPoint(string key, bool isAgentPoint)
        {
            var target = isAgentPoint ? HoldGizmoTarget.AgentPoint : HoldGizmoTarget.ItemPoint;

            if (target != settings.Target)
                settings.SetTarget(target);

            if (isAgentPoint)
                session.SelectAgentPoint(key);
            else
                session.SelectItemPoint(key);
        }

        void DrawPoints(PreviewGizmos gizmos)
        {
            string hovered = null;

            if (GUIUtility.hotControl == 0)
                TryPickPoint(gizmos, Event.current.mousePosition, out hovered, out _);

            var state = session.State;

            if (settings.ShowAgentPoints)
            {
                foreach (var pair in preview.AgentMarkers)
                {
                    if (pair.Value == null)
                        continue;

                    var selected = pair.Key == state.selectedAgentPoint;
                    var draft = state.agentPoints.FirstOrDefault(point => point.key == pair.Key);

                    if (selected)
                        gizmos.DrawAxes(pair.Value.transform, 60f);

                    DrawPoint(gizmos, pair.Value.transform.position, AgentPointColour, selected, pair.Key == hovered, draft != null ? session.AgentPointLabel(draft) : null);
                }
            }

            if (settings.ShowItemPoints)
            {
                foreach (var pair in preview.ItemMarkers)
                {
                    if (pair.Value == null)
                        continue;

                    var selected = pair.Key == state.selectedItemPoint;
                    var draft = state.itemPoints.FirstOrDefault(point => point.key == pair.Key);

                    if (selected)
                        gizmos.DrawAxes(pair.Value, 40f);

                    DrawPoint(gizmos, pair.Value.position, ItemPointColour, selected, pair.Key == hovered, draft != null ? session.ItemPointLabel(draft) : null);
                }
            }
        }

        static void DrawPoint(PreviewGizmos gizmos, Vector3 position, Color colour, bool selected, bool hovered, string label)
        {
            gizmos.DrawDot(position, colour, selected ? 4.5f : 3f);

            if (selected)
                gizmos.DrawCircle(position, Color.white, 7f);

            if (!hovered)
                return;

            gizmos.DrawCircle(position, Handles.preselectionColor, 8.5f);
            gizmos.DrawLabel(position, label, colour);
        }

        void AgentPointGizmo(PreviewGizmos gizmos, string undoName)
        {
            var point = session.State.SelectedAgentPoint;

            if (point == null || !preview.AgentMarkers.TryGetValue(point.key, out var slot) || slot == null)
                return;

            var marker = slot.transform;

            if (gizmos.TransformHandle(marker, settings.Gizmo, () => session.RecordMove(undoName)))
                WritePose(marker, ref point.localPosition, ref point.localRotation);
        }

        void ItemPointGizmo(PreviewGizmos gizmos, string undoName)
        {
            var point = session.State.SelectedItemPoint;

            if (point == null || preview.ItemInstance == null || !preview.ItemMarkers.TryGetValue(point.key, out var marker) || marker == null)
                return;

            if (point.key == preview.HeldItemPoint && preview.HeldSlot != null)
            {
                HeldItemPointGizmo(gizmos, undoName, point, marker);
                return;
            }

            // Any other point moves within the item, which stays put.
            if (gizmos.TransformHandle(marker, settings.Gizmo, () => session.RecordMove(undoName)))
                WritePose(marker, ref point.localPosition, ref point.localRotation);
        }

        // The held point stays on the hand, so moving it moves the item instead.
        void HeldItemPointGizmo(PreviewGizmos gizmos, string undoName, ItemPointDraft point, Transform marker)
        {
            var item = preview.ItemInstance.transform;
            var grip = preview.HeldSlot.transform;

            if (settings.Gizmo.Tool == GizmoTool.Move && gizmos.MoveHandle(grip.position, settings.Gizmo.Orient(grip.rotation), out var moved))
            {
                session.RecordMove(undoName);
                item.position += moved;
            }
            else if (settings.Gizmo.Tool == GizmoTool.Rotate && gizmos.RotateHandle(grip.position, settings.Gizmo.Orient(item.rotation), out var turned))
            {
                session.RecordMove(undoName);
                // Turned about the grip, where the hand closes, not the item's pivot.
                item.position = grip.position + turned * (item.position - grip.position);
                item.rotation = turned * item.rotation;
            }
            else
            {
                return;
            }

            marker.SetPositionAndRotation(grip.position, grip.rotation);
            WritePose(marker, ref point.localPosition, ref point.localRotation);
        }

        void WritePose(Transform marker, ref Vector3 localPosition, ref Quaternion localRotation)
        {
            marker.GetLocalPositionAndRotation(out localPosition, out localRotation);
            session.NotifyChanged();
        }
    }
}
#endif
