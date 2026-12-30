#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    // Not Unity's Handles, which only hit-test correctly when the view starts at the window's top-left.
    internal sealed class PreviewGizmos
    {
        readonly PreviewProjection projection = new PreviewProjection();
        readonly GizmoCanvas canvas;
        readonly MoveGizmo move;
        readonly RotateGizmo rotate;

        public PreviewGizmos()
        {
            canvas = new GizmoCanvas(projection);
            move = new MoveGizmo(projection, canvas);
            rotate = new RotateGizmo(projection, canvas);
        }

        public bool IsDragging => move.IsDragging || rotate.IsDragging;

        // Call once per GUI event, before anything else here.
        public void Begin(Camera camera, Rect viewRect) => projection.Begin(camera, viewRect);

        public bool TryToGui(Vector3 world, out Vector2 gui) => projection.TryToGui(world, out gui);

        public bool TryToGuiInView(Vector3 world, out Vector2 gui) => projection.TryToGui(world, out gui) && projection.InView(gui);

        public bool InView(Vector2 gui) => projection.InView(gui);

        public Ray GuiToRay(Vector2 gui) => projection.GuiToRay(gui);

        public float PixelsToWorld(Vector3 at, float pixels) => projection.PixelsToWorld(at, pixels);

        public bool MoveHandle(Vector3 position, Quaternion orientation, out Vector3 delta) => move.Do(position, orientation, out delta);

        public bool RotateHandle(Vector3 centre, Quaternion orientation, out Quaternion delta) => rotate.Do(centre, orientation, out delta);

        // Moves or turns the marker itself with the settings' tool; beforeChange runs first, for undo.
        public bool TransformHandle(Transform marker, GizmoSettings settings, System.Action beforeChange)
        {
            if (settings.Tool == GizmoTool.Move && MoveHandle(marker.position, settings.Orient(marker.rotation), out var moved))
            {
                beforeChange();
                marker.position += moved;
                return true;
            }

            if (settings.Tool == GizmoTool.Rotate && RotateHandle(marker.position, settings.Orient(marker.rotation), out var turned))
            {
                beforeChange();
                marker.rotation = turned * marker.rotation;
                return true;
            }

            return false;
        }

        public void DrawLine(Vector3 from, Vector3 to, Color colour, float width = 2f)
        {
            if (!TryToGui(from, out var a) || !TryToGui(to, out var b))
                return;

            canvas.Line(a, b, colour, width);
        }

        public void DrawAxes(Transform transform, float pixels)
        {
            if (transform == null)
                return;

            var position = transform.position;
            var length = PixelsToWorld(position, pixels);

            DrawLine(position, position + transform.right * length, Handles.xAxisColor);
            DrawLine(position, position + transform.up * length, Handles.yAxisColor);
            DrawLine(position, position + transform.forward * length, Handles.zAxisColor);
        }

        public void DrawDot(Vector3 position, Color colour, float radiusPixels)
        {
            if (TryToGui(position, out var centre))
                canvas.Disc(centre, radiusPixels, colour);
        }

        public void DrawCircle(Vector3 position, Color colour, float radiusPixels, float width = 2f)
        {
            if (TryToGui(position, out var centre))
                canvas.Circle(centre, radiusPixels, colour, width);
        }

        public void DrawArrow(Vector3 from, Vector3 direction, float pixels, Color colour)
        {
            var tip = from + direction.normalized * PixelsToWorld(from, pixels);

            if (!TryToGui(from, out var start) || !TryToGui(tip, out var end))
                return;

            canvas.Line(start, end, colour, 2.5f);

            var along = end - start;

            if (along.sqrMagnitude <= 16f)
                return;

            along.Normalize();
            var side = new Vector2(-along.y, along.x);
            canvas.Polygon(colour, end + along * 7f, end + side * 4f, end - side * 4f);
        }

        public void DrawLabel(Vector3 position, string label, Color colour)
        {
            if (string.IsNullOrEmpty(label) || !TryToGuiInView(position, out var at))
                return;

            var content = new GUIContent(label);
            var size = LabelStyle.CalcSize(content);
            var rect = new Rect(at.x + 12f, at.y - size.y - 4f, size.x, size.y);

            // Not a skin style: over a lit preview the skin's grey text all but disappeared.
            EditorGUI.DrawRect(rect, new Color(0.08f, 0.08f, 0.08f, 0.88f));
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, 2f, rect.height), colour);
            GUI.Label(rect, content, LabelStyle);
        }

        static GUIStyle labelStyle;

        static GUIStyle LabelStyle => labelStyle ??= new GUIStyle(EditorStyles.label)
        {
            normal = { textColor = Color.white },
            fontSize = 11,
            padding = new RectOffset(7, 6, 3, 3),
            margin = new RectOffset(0, 0, 0, 0),
            alignment = TextAnchor.MiddleLeft,
            wordWrap = false,
        };
    }
}
#endif
