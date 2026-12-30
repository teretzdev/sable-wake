using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    public static class RingGeometry
    {
        // Neighbours on the ring stand `gap` apart.
        public static float RadiusFor(int count, float gap)
        {
            return count < 2 ? 0f : gap / (2f * Mathf.Sin(Mathf.PI / count));
        }
    }
}
