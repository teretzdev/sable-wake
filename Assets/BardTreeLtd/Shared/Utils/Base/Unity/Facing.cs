using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    public static class Facing
    {
        public const float FlatDirectionEpsilon = 0.0001f;

        public static bool TryFlatDirection(Vector3 direction, out Vector3 flat)
        {
            flat = new Vector3(direction.x, 0f, direction.z);
            if (flat.sqrMagnitude <= FlatDirectionEpsilon)
            {
                flat = Vector3.zero;
                return false;
            }

            flat.Normalize();
            return true;
        }

        public static bool TryFlatLookRotation(Vector3 direction, out Quaternion rotation)
        {
            if (!TryFlatDirection(direction, out var flat))
            {
                rotation = Quaternion.identity;
                return false;
            }

            rotation = Quaternion.LookRotation(flat, Vector3.up);
            return true;
        }

        public static bool TryFlatLookRotation(Vector3 from, Vector3 to, out Quaternion rotation)
        {
            return TryFlatLookRotation(to - from, out rotation);
        }

        // True once the transform is within the tolerance of facing the point, where it is snapped exactly onto it.
        public static bool TurnTowards(Transform transform, Vector3 point, float maxDegrees, float toleranceDegrees)
        {
            if (!TryFlatLookRotation(transform.position, point, out var desired))
                return true;

            transform.rotation = Quaternion.RotateTowards(transform.rotation, desired, maxDegrees);
            if (Quaternion.Angle(transform.rotation, desired) > toleranceDegrees)
                return false;

            transform.rotation = desired;
            return true;
        }

        public static bool IsFacing(Transform transform, Vector3 point, float toleranceDegrees)
        {
            return !TryFlatLookRotation(transform.position, point, out var desired)
                || Quaternion.Angle(transform.rotation, desired) <= toleranceDegrees;
        }

        public static void SnapTowards(Transform transform, Vector3 point)
        {
            if (TryFlatLookRotation(transform.position, point, out var desired))
                transform.rotation = desired;
        }
    }
}
