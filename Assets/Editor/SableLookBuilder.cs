// Shared look helpers for the scene builders: Sable/Surface materials, sky, lights, ambient, fog
// and the camera grade. Colours come from SablePalette (planning/32-decisions-log.md row 30).

using System.IO;
using Breachline.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Breachline.EditorTools
{
    public static class SableLookBuilder
    {
        public const string MaterialDir = "Assets/Materials";
        public const string SurfaceShader = "Sable/Surface";
        public const string SkyShader = "Sable/Sky";
        public const string GradeShader = "Sable/Grade";

        static Shader Find(string name)
        {
            Shader shader = Shader.Find(name);
            if (shader == null)
            {
                Debug.LogError("[Breachline] shader not found: " + name);
                shader = Shader.Find("Standard");
            }
            return shader;
        }

        static Material LoadOrCreate(string file, Shader shader)
        {
            string path = MaterialDir + "/" + file;
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader) { name = Path.GetFileNameWithoutExtension(file) };
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
            }
            return mat;
        }

        /// <summary>Painted metal: world-space panel seams, tone shifts, grime, rim light and emission.</summary>
        public static Material Surface(string file, Color color, float metallic, float glossiness,
            float panelScale, float panelLine, float panelTone, float grime, Color? emission = null)
        {
            Material mat = LoadOrCreate(file, Find(SurfaceShader));
            mat.SetColor("_Color", color);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", glossiness);
            mat.SetFloat("_PanelScale", panelScale);
            mat.SetFloat("_PanelLine", panelLine);
            mat.SetFloat("_PanelTone", panelTone);
            mat.SetFloat("_Grime", grime);
            mat.SetColor("_GrimeColor", SablePalette.Grime);
            mat.SetColor("_RimColor", SablePalette.Rim);
            mat.SetColor("_EmissionColor", emission ?? Color.black);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        public static Material Surface(string file, Color color)
        {
            return Surface(file, color, 0.35f, 0.40f, 2f, 0.55f, 0.14f, 0.40f);
        }

        /// <summary>Sky material; the sun disc sits opposite the key light.</summary>
        public static Material Sky(Vector3 keyEuler)
        {
            Material mat = LoadOrCreate("SableSkyMat.mat", Find(SkyShader));
            Vector3 sunDir = -(Quaternion.Euler(keyEuler) * Vector3.forward);
            mat.SetColor("_TopColor", SablePalette.SkyTop);
            mat.SetColor("_HorizonColor", SablePalette.SkyHorizon);
            mat.SetColor("_GroundColor", SablePalette.SkyGround);
            mat.SetColor("_SunColor", SablePalette.SunDisc);
            mat.SetVector("_SunDir", sunDir);
            mat.SetFloat("_Haze", 0.8f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        public static Material Grade()
        {
            Material mat = LoadOrCreate("SableGradeMat.mat", Find(GradeShader));
            mat.SetFloat("_Contrast", 1.12f);
            mat.SetFloat("_Saturation", 1.10f);
            mat.SetColor("_ShadowTint", SablePalette.ShadowTint);
            mat.SetColor("_HighlightTint", SablePalette.HighlightTint);
            mat.SetFloat("_Vignette", 0.34f);
            mat.SetFloat("_Grain", 0.018f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Warm key sun with soft shadows, 35-50 degrees up and across the play axis.</summary>
        public static Light KeyLight(Vector3 euler, float intensity)
        {
            var go = new GameObject("Sun");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = SablePalette.KeyLight;
            light.intensity = intensity;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.85f;
            light.shadowBias = 0.05f;
            light.shadowNormalBias = 0.4f;
            go.transform.rotation = Quaternion.Euler(euler);
            return light;
        }

        /// <summary>Cool sky fill from the other side, no shadows.</summary>
        public static Light FillLight(Vector3 euler, float intensity)
        {
            var go = new GameObject("Fill Light");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = SablePalette.FillLight;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            go.transform.rotation = Quaternion.Euler(euler);
            return light;
        }

        /// <summary>Skybox, gradient ambient and tinted fog.</summary>
        public static void ApplyEnvironment(Material sky, float fogDensity)
        {
            RenderSettings.skybox = sky;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = SablePalette.AmbientSky;
            RenderSettings.ambientEquatorColor = SablePalette.AmbientEquator;
            RenderSettings.ambientGroundColor = SablePalette.AmbientGround;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = SablePalette.Fog;
            RenderSettings.fogDensity = fogDensity;
        }

        /// <summary>Show the skybox on the camera and add the Sable/Grade post pass.</summary>
        public static SableGrade AddGrade(Camera cam, Material grade)
        {
            cam.clearFlags = CameraClearFlags.Skybox;
            var effect = cam.gameObject.AddComponent<SableGrade>();
            effect.material = grade;
            return effect;
        }
    }
}
