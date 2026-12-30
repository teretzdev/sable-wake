#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    // Handles drawn in GUI space are not clipped to the view, so every shape is cut to it here.
    internal sealed class GizmoCanvas
    {
        const float EDGE_PIXELS = 1f;

        readonly PreviewProjection projection;

        public GizmoCanvas(PreviewProjection projection)
        {
            this.projection = projection;
        }

        public void Line(Vector2 from, Vector2 to, Color colour, float width)
        {
            if (!TryClip(Inset(projection.View, width * 0.5f + EDGE_PIXELS), ref from, ref to))
                return;

            Handles.color = colour;
            Handles.DrawAAPolyLine(width, from, to);
            Handles.color = Color.white;
        }

        public void Polyline(IReadOnlyList<Vector2> points, Color colour, float width)
        {
            Handles.color = colour;

            foreach (var part in ClipPolyline(Inset(projection.View, width * 0.5f + EDGE_PIXELS), points))
                Handles.DrawAAPolyLine(width, part);

            Handles.color = Color.white;
        }

        public void Disc(Vector2 centre, float radius, Color colour)
        {
            if (!Inset(projection.View, radius + EDGE_PIXELS).Contains(centre))
                return;

            Handles.color = colour;
            Handles.DrawSolidDisc(centre, Vector3.forward, radius);
            Handles.color = Color.white;
        }

        public void Circle(Vector2 centre, float radius, Color colour, float width)
        {
            if (!Inset(projection.View, radius + width * 0.5f + EDGE_PIXELS).Contains(centre))
                return;

            Handles.color = colour;
            Handles.DrawWireDisc(centre, Vector3.forward, radius, width);
            Handles.color = Color.white;
        }

        public void Polygon(Color colour, params Vector2[] corners)
        {
            var bounds = Inset(projection.View, EDGE_PIXELS);
            var points = new Vector3[corners.Length];

            for (int i = 0; i < corners.Length; i++)
            {
                if (!bounds.Contains(corners[i]))
                    return;

                points[i] = corners[i];
            }

            Handles.color = colour;
            Handles.DrawAAConvexPolygon(points);
            Handles.color = Color.white;
        }

        public static Rect Inset(Rect rect, float pixels)
        {
            return new Rect(rect.x + pixels, rect.y + pixels, rect.width - pixels * 2f, rect.height - pixels * 2f);
        }

        public static bool TryClip(Rect bounds, ref Vector2 from, ref Vector2 to)
        {
            if (bounds.width <= 0f || bounds.height <= 0f)
                return false;

            var start = from;
            var along = to - from;
            var enter = 0f;
            var leave = 1f;

            if (!Narrow(-along.x, start.x - bounds.xMin, ref enter, ref leave)
                || !Narrow(along.x, bounds.xMax - start.x, ref enter, ref leave)
                || !Narrow(-along.y, start.y - bounds.yMin, ref enter, ref leave)
                || !Narrow(along.y, bounds.yMax - start.y, ref enter, ref leave))
                return false;

            from = start + along * enter;
            to = start + along * leave;
            return true;
        }

        public static List<Vector3[]> ClipPolyline(Rect bounds, IReadOnlyList<Vector2> points)
        {
            var parts = new List<Vector3[]>();
            var run = new List<Vector3>();

            for (int i = 0; i + 1 < points.Count; i++)
            {
                var from = points[i];
                var to = points[i + 1];

                if (!TryClip(bounds, ref from, ref to))
                {
                    Finish(parts, run);
                    continue;
                }

                if (run.Count == 0 || (Vector2)run[run.Count - 1] != from)
                {
                    Finish(parts, run);
                    run.Add(from);
                }

                run.Add(to);
            }

            Finish(parts, run);
            return parts;
        }

        static void Finish(List<Vector3[]> parts, List<Vector3> run)
        {
            if (run.Count > 1)
                parts.Add(run.ToArray());

            run.Clear();
        }

        static bool Narrow(float direction, float room, ref float enter, ref float leave)
        {
            if (Mathf.Approximately(direction, 0f))
                return room >= 0f;

            var at = room / direction;

            if (direction < 0f)
            {
                if (at > leave)
                    return false;

                enter = Mathf.Max(enter, at);
            }
            else
            {
                if (at < enter)
                    return false;

                leave = Mathf.Min(leave, at);
            }

            return true;
        }
    }
}
#endif
