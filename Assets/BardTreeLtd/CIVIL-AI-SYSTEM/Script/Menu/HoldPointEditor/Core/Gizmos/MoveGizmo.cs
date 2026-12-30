#if UNITY_EDITOR
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class MoveGizmo
    {
        const float CENTRE_PIXELS = 7f;
        const int FREE_MOVE = 3;

        static readonly int ControlHash = "BardTreeLtd.HoldPointEditor.Move".GetHashCode();

        readonly PreviewProjection projection;
        readonly GizmoCanvas canvas;

        int dragPart = -1;
        Vector3 dragOrigin;
        Vector3 dragAxis;
        float lastAxisParam;
        Vector3 lastPlaneHit;
        Vector3 visualOffset;

        public MoveGizmo(PreviewProjection projection, GizmoCanvas canvas)
        {
            this.projection = projection;
            this.canvas = canvas;
        }

        public bool IsDragging => dragPart >= 0;

        // Returns true on each drag step, with that step's movement.
        public bool Do(Vector3 position, Quaternion orientation, out Vector3 delta)
        {
            delta = Vector3.zero;

            var id = GUIUtility.GetControlID(ControlHash, FocusType.Passive);
            var current = Event.current;
            var held = GUIUtility.hotControl == id;
            var axes = GizmoShapes.Axes(orientation);
            // While held, the arrows follow the mouse although the point they belong to is held still.
            var origin = held ? dragOrigin + visualOffset : position;
            var length = projection.PixelsToWorld(origin, GizmoShapes.HANDLE_PIXELS);
            var hovered = held ? dragPart : (GUIUtility.hotControl == 0 ? PickPart(current.mousePosition, origin, axes, length) : -1);

            switch (current.GetTypeForControl(id))
            {
                case EventType.MouseDown:
                    if (current.button != 0 || current.alt || GUIUtility.hotControl != 0 || hovered < 0)
                        break;

                    GUIUtility.hotControl = id;
                    BeginDrag(hovered, position, axes, projection.GuiToRay(current.mousePosition));
                    current.Use();
                    break;

                case EventType.MouseDrag:
                    if (!held)
                        break;

                    delta = DragStep(projection.GuiToRay(current.mousePosition));
                    current.Use();
                    GUI.changed = true;
                    return delta != Vector3.zero;

                case EventType.MouseUp:
                    if (!held || current.button != 0)
                        break;

                    GUIUtility.hotControl = 0;
                    dragPart = -1;
                    current.Use();
                    break;

                case EventType.Repaint:
                    for (int axis = 0; axis < 3; axis++)
                        DrawArrow(origin, axes[axis] * length, GizmoShapes.PartColour(GizmoShapes.AxisColour(axis), held && dragPart == axis, !held && hovered == axis));

                    DrawCentreSquare(origin, GizmoShapes.PartColour(Color.white, held && dragPart == FREE_MOVE, !held && hovered == FREE_MOVE));
                    break;
            }

            return false;
        }

        void BeginDrag(int part, Vector3 position, Vector3[] axes, Ray ray)
        {
            dragPart = part;
            dragOrigin = position;
            visualOffset = Vector3.zero;

            if (part == FREE_MOVE)
            {
                lastPlaneHit = PlaneHit(ray, dragOrigin, projection.CameraForward, dragOrigin);
            }
            else
            {
                dragAxis = axes[part];
                lastAxisParam = AxisParam(ray, dragOrigin, dragAxis, 0f);
            }
        }

        Vector3 DragStep(Ray ray)
        {
            Vector3 delta;

            if (dragPart == FREE_MOVE)
            {
                var hit = PlaneHit(ray, dragOrigin, projection.CameraForward, lastPlaneHit);
                delta = hit - lastPlaneHit;
                lastPlaneHit = hit;
            }
            else
            {
                var param = AxisParam(ray, dragOrigin, dragAxis, lastAxisParam);
                delta = dragAxis * (param - lastAxisParam);
                lastAxisParam = param;
            }

            visualOffset += delta;
            return delta;
        }

        int PickPart(Vector2 mouse, Vector3 origin, Vector3[] axes, float length)
        {
            if (!projection.InView(mouse) || !projection.TryToGui(origin, out var centre))
                return -1;

            if (Vector2.Distance(mouse, centre) <= CENTRE_PIXELS + 2f)
                return FREE_MOVE;

            var best = -1;
            var bestDistance = GizmoShapes.PICK_PIXELS;

            for (int axis = 0; axis < 3; axis++)
            {
                if (!projection.TryToGui(origin + axes[axis] * length, out var tip))
                    continue;

                var distance = GizmoShapes.DistanceToSegment(mouse, centre, tip);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = axis;
                }
            }

            return best;
        }

        void DrawArrow(Vector3 origin, Vector3 shaft, Color colour)
        {
            if (!projection.TryToGui(origin, out var start) || !projection.TryToGui(origin + shaft, out var tip))
                return;

            canvas.Line(start, tip, colour, 3f);

            var direction = tip - start;

            if (direction.sqrMagnitude <= 16f)
                return;

            direction.Normalize();
            var side = new Vector2(-direction.y, direction.x);
            canvas.Polygon(colour, tip + direction * 10f, tip + side * 5f, tip - side * 5f);
        }

        void DrawCentreSquare(Vector3 origin, Color colour)
        {
            if (!projection.TryToGui(origin, out var centre))
                return;

            var r = CENTRE_PIXELS;

            canvas.Polyline(new[]
            {
                centre + new Vector2(-r, -r), centre + new Vector2(r, -r),
                centre + new Vector2(r, r), centre + new Vector2(-r, r),
                centre + new Vector2(-r, -r),
            }, colour, 2f);
        }

        static float AxisParam(Ray ray, Vector3 origin, Vector3 axis, float fallback)
        {
            var toOrigin = origin - ray.origin;
            var along = Vector3.Dot(axis, ray.direction);
            var denominator = 1f - along * along;

            if (denominator < 1e-4f)
                return fallback;

            return (along * Vector3.Dot(ray.direction, toOrigin) - Vector3.Dot(axis, toOrigin)) / denominator;
        }

        static Vector3 PlaneHit(Ray ray, Vector3 point, Vector3 normal, Vector3 fallback)
        {
            return new Plane(normal, point).Raycast(ray, out var enter) ? ray.GetPoint(enter) : fallback;
        }
    }
}
#endif
