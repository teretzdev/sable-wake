#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.SenseSystem.Debug
{
    public static class SenseDebugDrawer
    {
        public static void DrawSense(SenseDefinition sense, Transform origin)
        {
            if (sense == null || origin == null)
                return;

            if (sense is SenseGroup group)
            {
                DrawGroup(group, origin);
                return;
            }

            if (sense is ISenseDebugInfo info)
                DrawSense(info, origin);
        }

        public static void DrawSense(ISenseDebugInfo info, Transform origin)
        {
            if (info == null || origin == null)
                return;

            var prevColor = Gizmos.color;
            var color = info.DebugColor;
            color.a = 0.3f;
            Gizmos.color = color;

            switch (info.Shape)
            {
                case SenseDebugShape.Sphere:
                    DrawSphere(origin.position, info.DebugRange, color);
                    break;
                case SenseDebugShape.Cone:
                    DrawCone(origin, info.DebugRange, info.DebugHalfAngle, color);
                    break;
            }

            Gizmos.color = prevColor;
        }

        static void DrawSphere(Vector3 center, float radius, Color color)
        {
            Gizmos.DrawWireSphere(center, radius);

            var fillColor = color;
            fillColor.a = 0.05f;
            Gizmos.color = fillColor;
            Gizmos.DrawSphere(center, radius);
        }

        static void DrawCone(Transform origin, float range, float halfAngle, Color color)
        {
            var position = origin.position;
            var forward = origin.forward;
            var up = origin.up;
            var right = origin.right;

            var solidColor = color;
            solidColor.a = 0.6f;

            Handles.color = solidColor;
            Handles.DrawWireArc(position, up, forward, halfAngle, range);
            Handles.DrawWireArc(position, up, forward, -halfAngle, range);
            Handles.DrawWireArc(position, right, forward, halfAngle, range);
            Handles.DrawWireArc(position, right, forward, -halfAngle, range);

            var endRadius = Mathf.Tan(halfAngle * Mathf.Deg2Rad) * range;
            var endCenter = position + forward * range;
            Handles.DrawWireDisc(endCenter, forward, endRadius);

            var topDir = Quaternion.AngleAxis(-halfAngle, right) * forward;
            var bottomDir = Quaternion.AngleAxis(halfAngle, right) * forward;
            var leftDir = Quaternion.AngleAxis(halfAngle, up) * forward;
            var rightDir = Quaternion.AngleAxis(-halfAngle, up) * forward;

            Gizmos.color = solidColor;
            Gizmos.DrawRay(position, topDir * range);
            Gizmos.DrawRay(position, bottomDir * range);
            Gizmos.DrawRay(position, leftDir * range);
            Gizmos.DrawRay(position, rightDir * range);
        }

        static void DrawGroup(SenseGroup group, Transform origin)
        {
            if (group.Senses == null)
                return;

            for (var i = 0; i < group.Senses.Count; i++)
            {
                if (group.Senses[i] != null)
                    DrawSense(group.Senses[i], origin);
            }
        }
    }
}
#endif
