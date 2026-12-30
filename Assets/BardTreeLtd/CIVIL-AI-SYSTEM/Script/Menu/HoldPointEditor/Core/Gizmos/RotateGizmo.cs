#if UNITY_EDITOR
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class RotateGizmo
    {
        const int RING_SEGMENTS = 64;
        const float EDGE_ON_DOT = 0.08f;
        const float DEGREES_PER_PIXEL = 0.5f;

        static readonly int ControlHash = "BardTreeLtd.HoldPointEditor.Rotate".GetHashCode();

        readonly PreviewProjection projection;
        readonly GizmoCanvas canvas;

        int dragPart = -1;
        Vector3 dragOrigin;
        Vector3 dragAxis;
        Vector3 lastRingVector;
        bool hasRingVector;
        Vector2 lastMouse;

        public RotateGizmo(PreviewProjection projection, GizmoCanvas canvas)
        {
            this.projection = projection;
            this.canvas = canvas;
        }

        public bool IsDragging => dragPart >= 0;

        // Returns true on each drag step, with that step's turn.
        public bool Do(Vector3 centre, Quaternion orientation, out Quaternion delta)
        {
            delta = Quaternion.identity;

            var id = GUIUtility.GetControlID(ControlHash, FocusType.Passive);
            var current = Event.current;
            var held = GUIUtility.hotControl == id;
            var axes = GizmoShapes.Axes(orientation);
            var radius = projection.PixelsToWorld(centre, GizmoShapes.HANDLE_PIXELS * 0.85f);
            var hovered = held ? dragPart : (GUIUtility.hotControl == 0 ? PickRing(current.mousePosition, centre, axes, radius) : -1);

            switch (current.GetTypeForControl(id))
            {
                case EventType.MouseDown:
                    if (current.button != 0 || current.alt || GUIUtility.hotControl != 0 || hovered < 0)
                        break;

                    GUIUtility.hotControl = id;
                    dragPart = hovered;
                    dragOrigin = centre;
                    // Fixed for the drag, so the ring being turned does not turn under the mouse.
                    dragAxis = axes[dragPart];
                    hasRingVector = TryRingVector(projection.GuiToRay(current.mousePosition), out lastRingVector);
                    lastMouse = current.mousePosition;
                    current.Use();
                    break;

                case EventType.MouseDrag:
                    if (!held)
                        break;

                    var angle = DragAngle(current.mousePosition);
                    delta = Quaternion.AngleAxis(angle, dragAxis);
                    current.Use();
                    GUI.changed = true;
                    return !Mathf.Approximately(angle, 0f);

                case EventType.MouseUp:
                    if (!held || current.button != 0)
                        break;

                    GUIUtility.hotControl = 0;
                    dragPart = -1;
                    current.Use();
                    break;

                case EventType.Repaint:
                    for (int axis = 0; axis < 3; axis++)
                    {
                        var ringAxis = held && dragPart == axis ? dragAxis : axes[axis];
                        DrawRing(centre, ringAxis, radius, GizmoShapes.PartColour(GizmoShapes.AxisColour(axis), held && dragPart == axis, !held && hovered == axis));
                    }

                    break;
            }

            return false;
        }

        float DragAngle(Vector2 mouse)
        {
            float angle;

            if (hasRingVector && TryRingVector(projection.GuiToRay(mouse), out var ringVector))
            {
                angle = Vector3.SignedAngle(lastRingVector, ringVector, dragAxis);
                lastRingVector = ringVector;
            }
            else
            {
                // Edge on, the ring's plane gives no usable angle, so sideways movement turns it.
                angle = (mouse.x - lastMouse.x) * DEGREES_PER_PIXEL;
                hasRingVector = TryRingVector(projection.GuiToRay(mouse), out lastRingVector);
            }

            lastMouse = mouse;
            return angle;
        }

        bool TryRingVector(Ray ray, out Vector3 vector)
        {
            vector = default;

            if (Mathf.Abs(Vector3.Dot(ray.direction, dragAxis)) < EDGE_ON_DOT)
                return false;

            if (!new Plane(dragAxis, dragOrigin).Raycast(ray, out var enter))
                return false;

            var offset = ray.GetPoint(enter) - dragOrigin;

            if (offset.sqrMagnitude < 1e-8f)
                return false;

            vector = offset.normalized;
            return true;
        }

        Vector2[] RingPoints(Vector3 centre, Vector3 axis, float radius)
        {
            var tangent = Vector3.Cross(axis, Mathf.Abs(Vector3.Dot(axis, Vector3.up)) > 0.9f ? Vector3.right : Vector3.up).normalized;
            var bitangent = Vector3.Cross(axis, tangent);
            var points = new Vector2[RING_SEGMENTS + 1];

            for (int i = 0; i <= RING_SEGMENTS; i++)
            {
                var angle = i * Mathf.PI * 2f / RING_SEGMENTS;
                var world = centre + (tangent * Mathf.Cos(angle) + bitangent * Mathf.Sin(angle)) * radius;

                if (!projection.TryToGui(world, out points[i]))
                    return null;
            }

            return points;
        }

        int PickRing(Vector2 mouse, Vector3 centre, Vector3[] axes, float radius)
        {
            var best = -1;
            var bestDistance = GizmoShapes.PICK_PIXELS;

            if (!projection.InView(mouse))
                return best;

            for (int axis = 0; axis < 3; axis++)
            {
                var points = RingPoints(centre, axes[axis], radius);

                if (points == null)
                    continue;

                for (int i = 0; i < RING_SEGMENTS; i++)
                {
                    var distance = GizmoShapes.DistanceToSegment(mouse, points[i], points[i + 1]);

                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        best = axis;
                    }
                }
            }

            return best;
        }

        void DrawRing(Vector3 centre, Vector3 axis, float radius, Color colour)
        {
            var points = RingPoints(centre, axis, radius);

            if (points != null)
                canvas.Polyline(points, colour, 2.5f);
        }
    }
}
#endif
