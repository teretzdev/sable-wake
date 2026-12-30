#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal static class GizmoShapes
    {
        public const float PICK_PIXELS = 8f;
        public const float HANDLE_PIXELS = 90f;

        public static Color PartColour(Color colour, bool held, bool hovered)
        {
            if (held)
                return Handles.selectedColor;

            return hovered ? Handles.preselectionColor : colour;
        }

        public static Vector3[] Axes(Quaternion orientation)
        {
            return new[] { orientation * Vector3.right, orientation * Vector3.up, orientation * Vector3.forward };
        }

        public static Color AxisColour(int axis)
        {
            return axis == 0 ? Handles.xAxisColor : axis == 1 ? Handles.yAxisColor : Handles.zAxisColor;
        }

        public static float DistanceToSegment(Vector2 point, Vector2 a, Vector2 b)
        {
            var segment = b - a;
            var lengthSquared = segment.sqrMagnitude;

            if (lengthSquared < 1e-6f)
                return Vector2.Distance(point, a);

            var t = Mathf.Clamp01(Vector2.Dot(point - a, segment) / lengthSquared);
            return Vector2.Distance(point, a + segment * t);
        }
    }
}
#endif
