// Shared look helpers for the scene builders: Sable/Surface materials, sky, lights, ambient, fog,
// practical lights and the camera grade. Colours come from SablePalette
// (planning/32-decisions-log.md row 30).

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
        public const string HazardShader = "Sable/Hazard";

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
            mat.SetColor("_WearColor", SablePalette.WearSteel);
            mat.SetFloat("_Bump", 0f);
            mat.SetFloat("_Scratch", 0.25f);
            mat.SetFloat("_Rivet", 0.30f);
            mat.SetFloat("_Pulse", 0.12f);
            mat.SetColor("_EmissionColor", emission ?? Color.black);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        public static Material Surface(string file, Color color)
        {
            return Surface(file, color, 0.35f, 0.40f, 2f, 0.55f, 0.14f, 0.40f);
        }

        /// <summary>Hazard-stripe material: diagonal world-space warning stripes with worn paint.</summary>
        public static Material Hazard(string file, Color bright, Color dark, Color emission, float stripeScale = 1.8f)
        {
            Material mat = LoadOrCreate(file, Find(HazardShader));
            mat.SetColor("_ColorA", bright);
            mat.SetColor("_ColorB", dark);
            mat.SetColor("_EmissionColor", emission);
            mat.SetFloat("_StripeScale", stripeScale);
            mat.SetFloat("_StripeWidth", 0.5f);
            mat.SetFloat("_Wear", 0.35f);
            mat.SetFloat("_Metallic", 0.20f);
            mat.SetFloat("_Glossiness", 0.35f);
            mat.SetFloat("_Emission", 1.0f);
            mat.SetFloat("_Pulse", 0.12f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Sky material; the sun disc sits opposite the key light. Also bakes the sky reflection.</summary>
        public static Material Sky(Vector3 keyEuler)
        {
            Material mat = LoadOrCreate("SableSkyMat.mat", Find(SkyShader));
            Vector3 sunDir = -(Quaternion.Euler(keyEuler) * Vector3.forward);
            mat.SetColor("_TopColor", SablePalette.SkyTop);
            mat.SetColor("_MidColor", SablePalette.SkyMid);
            mat.SetColor("_HorizonColor", SablePalette.SkyHorizon);
            mat.SetColor("_GroundColor", SablePalette.SkyGround);
            mat.SetColor("_SunColor", SablePalette.SunDisc);
            mat.SetVector("_SunDir", sunDir);
            mat.SetFloat("_Haze", 0.8f);
            mat.SetFloat("_Stars", 0.35f);
            mat.SetFloat("_Clouds", 0.55f);
            EditorUtility.SetDirty(mat);
            BuildReflection(sunDir);
            return mat;
        }

        /// <summary>Small procedural sky cubemap for metal reflections (Built-in Standard specular).</summary>
        static void BuildReflection(Vector3 sunDir)
        {
            const int size = 16;
            string path = MaterialDir + "/SableReflection.cubemap";
            Cubemap cube = AssetDatabase.LoadAssetAtPath<Cubemap>(path);
            if (cube == null)
            {
                cube = new Cubemap(size, TextureFormat.RGBA32, true);
                AssetDatabase.CreateAsset(cube, path);
            }
            var cols = new Color[size * size];
            for (int face = 0; face < 6; face++)
            {
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float u = (x + 0.5f) / size * 2f - 1f;
                        float v = (y + 0.5f) / size * 2f - 1f;
                        Vector3 d;
                        switch (face)
                        {
                            case 0: d = new Vector3(1f, -v, -u); break;
                            case 1: d = new Vector3(-1f, -v, u); break;
                            case 2: d = new Vector3(u, 1f, v); break;
                            case 3: d = new Vector3(u, -1f, -v); break;
                            case 4: d = new Vector3(u, -v, 1f); break;
                            default: d = new Vector3(-u, -v, -1f); break;
                        }
                        d.Normalize();
                        float up = Mathf.Clamp01(d.y);
                        Color c = Color.Lerp(SablePalette.SkyHorizon, SablePalette.SkyMid, Mathf.SmoothStep(0f, 0.45f, up));
                        c = Color.Lerp(c, SablePalette.SkyTop, Mathf.SmoothStep(0.3f, 1f, up));
                        c = Color.Lerp(c, SablePalette.SkyGround, Mathf.Clamp01(-d.y * 4f));
                        float s = Mathf.Clamp01(Vector3.Dot(d, sunDir));
                        c += SablePalette.SunDisc * (Mathf.Pow(s, 8f) * 0.30f + Mathf.Pow(s, 40f) * 0.45f);
                        c.a = 1f;
                        cols[y * size + x] = c;
                    }
                }
                cube.SetPixels(cols, (CubemapFace)face);
            }
            cube.Apply(true);
            EditorUtility.SetDirty(cube);
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = cube;
            RenderSettings.reflectionIntensity = 0.85f;
        }

        public static Material Grade()
        {
            Material mat = LoadOrCreate("SableGradeMat.mat", Find(GradeShader));
            mat.SetFloat("_Exposure", 1.22f);
            mat.SetFloat("_Contrast", 1.12f);
            mat.SetFloat("_Saturation", 1.18f);
            mat.SetColor("_ShadowTint", SablePalette.ShadowTint);
            mat.SetColor("_HighlightTint", SablePalette.HighlightTint);
            mat.SetFloat("_Vignette", 0.36f);
            mat.SetFloat("_Grain", 0.014f);
            mat.SetFloat("_Bloom", 0.55f);
            mat.SetFloat("_BloomThreshold", 0.90f);
            mat.SetFloat("_Aberration", 0.0025f);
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
            light.shadowStrength = 0.82f;
            light.shadowBias = 0.02f;
            light.shadowNormalBias = 0.15f;
            light.shadowNearPlane = 0.2f;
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

        /// <summary>Cool back rim light that separates silhouettes from the fog, no shadows.</summary>
        public static Light RimLight(Vector3 euler, float intensity)
        {
            var go = new GameObject("Rim Light");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = SablePalette.RimLight;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            go.transform.rotation = Quaternion.Euler(euler);
            return light;
        }

        /// <summary>Point light for a lamp head or practical glow. No shadows (cheap in Built-in).</summary>
        public static Light PointLight(Transform parent, string name, Vector3 pos, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            light.renderMode = LightRenderMode.Auto;
            return light;
        }

        /// <summary>Shadow-casting spot light for a hero pool of light (mech bay, lamp cones).</summary>
        public static Light SpotLight(Transform parent, string name, Vector3 pos, Vector3 target, Color color,
            float intensity, float range, float angle, bool shadows = true)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.LookAt(target);
            var light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.spotAngle = angle;
            light.innerSpotAngle = angle * 0.55f;
            light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            light.shadowStrength = 0.75f;
            light.shadowBias = 0.02f;
            light.shadowNormalBias = 0.15f;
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
            // Keep directional shadows tight: a 150 m shadow distance makes long floor banding.
            QualitySettings.shadowDistance = 45f;
            QualitySettings.shadowCascades = 2;
            QualitySettings.shadowResolution = ShadowResolution.High;
        }

        /// <summary>Show the skybox on the camera and add the Sable/Grade post pass.</summary>
        public static SableGrade AddGrade(Camera cam, Material grade)
        {
            cam.clearFlags = CameraClearFlags.Skybox;
            var effect = cam.gameObject.AddComponent<SableGrade>();
            effect.material = grade;
            if (cam.GetComponent<SableAtmosphere>() == null) cam.gameObject.AddComponent<SableAtmosphere>();
            return effect;
        }
    }
}
