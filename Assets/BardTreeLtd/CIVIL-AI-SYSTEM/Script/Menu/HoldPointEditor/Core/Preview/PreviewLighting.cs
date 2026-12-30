#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class PreviewLighting
    {
        const string HDRP_LIGHT_DATA_TYPE = "UnityEngine.Rendering.HighDefinition.HDAdditionalLightData, Unity.RenderPipelines.HighDefinition.Runtime";

        readonly Light[] lights;
        float intensity;
        bool corrected;

        public PreviewLighting(Light[] lights)
        {
            this.lights = lights;

            // The model inspector's light rig.
            lights[0].transform.rotation = Quaternion.Euler(40f, 40f, 0f);
            lights[1].transform.rotation = Quaternion.Euler(340f, 218f, 177f);

            PrepareForPipeline();
            Intensity = DefaultIntensity;
        }

        // HDRP reads intensity in physical units; at the built-in pipeline's 1.4 the agent is barely lit.
        public static float DefaultIntensity => IsHDRP ? 10f : 1.4f;

        static bool IsHDRP =>
            GraphicsSettings.currentRenderPipeline != null
            && GraphicsSettings.currentRenderPipeline.GetType().Name.StartsWith("HDRenderPipeline", StringComparison.Ordinal);

        public float Intensity
        {
            get => intensity;
            set
            {
                intensity = value;

                foreach (var light in lights)
                    light.intensity = value;
            }
        }

        // HDRP resets a light missing this data to 100,000 lux on its first render. By type name: no HDRP reference here.
        void PrepareForPipeline()
        {
            if (!IsHDRP)
                return;

            var lightData = Type.GetType(HDRP_LIGHT_DATA_TYPE);

            foreach (var light in lights)
            {
                if (lightData != null && light.GetComponent(lightData) == null)
                    light.gameObject.AddComponent(lightData);

                // HDRP's default for a directional light, which the Light slider's range was tuned against.
                light.lightUnit = LightUnit.Lux;
            }
        }

        // True when a render reset the lights and they were restored. Once only, so a pipeline resetting lights every render cannot loop the redraw.
        public bool RestoreIfReset()
        {
            if (corrected || lights.All(light => Mathf.Approximately(light.intensity, intensity)))
                return false;

            corrected = true;
            Intensity = intensity;
            return true;
        }
    }
}
#endif
