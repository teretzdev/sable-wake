// Runtime look helper for the Sable-Wake scenes: keeps shadow distance, cascade count and
// resolution in a sensible range for the built-in pipeline, so floors do not show shadow banding.
// Attached to the camera by SableLookBuilder.AddGrade.

using UnityEngine;

namespace Breachline.World
{
    public class SableAtmosphere : MonoBehaviour
    {
        public float shadowDistance = 45f;
        public int shadowCascades = 2;
        public ShadowResolution shadowResolution = ShadowResolution.High;

        void Awake()
        {
            QualitySettings.shadowDistance = shadowDistance;
            QualitySettings.shadowCascades = shadowCascades;
            QualitySettings.shadowResolution = shadowResolution;
        }
    }
}
