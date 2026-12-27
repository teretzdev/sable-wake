#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using System.Collections.Generic;

namespace LLMController.Junkyard
{
    public static class JunkyardMaterialSetup
    {
        const string URP_LIT_SHADER_GUID = "933532a4fcc9baf4fa0491de14d08ed7";
        const string TEXTURE_DIR = "Assets/Textures";
        const string MATERIAL_DIR = "Assets/Materials/Junkyard";
        const string CLUTTER_ROOT_NAME = "Junk_Clutter";

        [MenuItem("Junkyard/Create Materials")]
        public static void CreateMaterials()
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(
                AssetDatabase.GUIDToAssetPath(URP_LIT_SHADER_GUID));
            if (shader == null)
            {
                Debug.LogError("[JunkyardMaterialSetup] URP Lit shader not found at GUID " + URP_LIT_SHADER_GUID);
                return;
            }

            Directory.CreateDirectory(MATERIAL_DIR);

            var textureMap = new Dictionary<string, string>
            {
                { "JunkMetal",    Path.Combine(TEXTURE_DIR, "JunkMetal.png") },
                { "WreckRust",    Path.Combine(TEXTURE_DIR, "WreckRust.png") },
                { "GroundConcrete", Path.Combine(TEXTURE_DIR, "GroundConcrete.png") },
                { "TruckTeal",    Path.Combine(TEXTURE_DIR, "TruckTeal.png") },
            };

            foreach (var kv in textureMap)
            {
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(kv.Value);
                if (tex == null)
                {
                    Debug.LogWarning("[JunkyardMaterialSetup] Texture not found: " + kv.Value);
                    continue;
                }

                var matPath = Path.Combine(MATERIAL_DIR, kv.Key + ".mat");
                var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                bool created = mat == null;
                if (created) mat = new Material(shader);

                mat.name = kv.Key;
                mat.mainTexture = tex;
                mat.SetColor("_BaseColor", Color.white);
                mat.SetFloat("_Smoothness", 0.25f);
                mat.SetFloat("_Metallic", kv.Key == "JunkMetal" ? 0.8f : 0.3f);

                if (created)
                    AssetDatabase.CreateAsset(mat, matPath);
                else
                    EditorUtility.SetDirty(mat);

                Debug.Log($"[JunkyardMaterialSetup] {(created ? "Created" : "Updated")} material: {matPath}");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        [MenuItem("Junkyard/Apply Materials to Clutter")]
        public static void ApplyMaterialsToClutter()
        {
            var scenePath = "Assets/Scenes/Junkyard.unity";
            var scene = EditorSceneManager.OpenScene(scenePath);
            if (!scene.IsValid())
            {
                Debug.LogError("[JunkyardMaterialSetup] Could not open scene: " + scenePath);
                return;
            }

            var root = GameObject.Find(CLUTTER_ROOT_NAME);
            if (root == null)
            {
                Debug.LogWarning("[JunkyardMaterialSetup] No '" + CLUTTER_ROOT_NAME + "' root found in scene.");
                return;
            }

            var matMap = new Dictionary<string, Material>();
            foreach (var name in new[] { "JunkMetal", "WreckRust" })
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>(
                    Path.Combine(MATERIAL_DIR, name + ".mat"));
                if (mat != null) matMap[name] = mat;
            }

            if (matMap.Count == 0)
            {
                Debug.LogWarning("[JunkyardMaterialSetup] No materials found. Run Create Materials first.");
                return;
            }

            var junkMetal = matMap["JunkMetal"];
            var wreckRust = matMap.ContainsKey("WreckRust") ? matMap["WreckRust"] : junkMetal;

            int applied = 0;
            foreach (var child in root.GetComponentsInChildren<Renderer>(true))
            {
                var go = child.gameObject;
                var name = go.name.ToLowerInvariant();

                Material target;
                if (name.Contains("tire") || name.Contains("wheel"))
                    target = wreckRust;
                else if (name.Contains("debris") && (name.Contains("rust") || name.Contains("wreck")))
                    target = wreckRust;
                else
                    target = junkMetal;

                var mats = new Material[child.materials.Length];
                for (int i = 0; i < mats.Length; i++) mats[i] = target;
                child.materials = mats;

                EditorUtility.SetDirty(child);
                applied++;
            }

            // Apply TruckTeal to Exit_Truck
            var truckMat = AssetDatabase.LoadAssetAtPath<Material>(
                Path.Combine(MATERIAL_DIR, "TruckTeal.mat"));
            var truck = GameObject.Find("Exit_Truck");
            if (truck != null && truckMat != null)
            {
                var truckRenderers = truck.GetComponentsInChildren<Renderer>(true);
                foreach (var r in truckRenderers)
                {
                    var mats = new Material[r.materials.Length];
                    for (int i = 0; i < mats.Length; i++) mats[i] = truckMat;
                    r.materials = mats;
                    EditorUtility.SetDirty(r);
                    applied++;
                }
            }

            // Apply GroundConcrete to ground
            var groundMat = AssetDatabase.LoadAssetAtPath<Material>(
                Path.Combine(MATERIAL_DIR, "GroundConcrete.mat"));
            var ground = GameObject.Find("Ground");
            if (ground != null && groundMat != null)
            {
                var groundRenderers = ground.GetComponentsInChildren<Renderer>(true);
                foreach (var r in groundRenderers)
                {
                    var mats = new Material[r.materials.Length];
                    for (int i = 0; i < mats.Length; i++) mats[i] = groundMat;
                    r.materials = mats;
                    EditorUtility.SetDirty(r);
                    applied++;
                }
            }

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            Debug.Log($"[JunkyardMaterialSetup] Applied materials to {applied} renderers. Scene saved.");
        }
    }
}
#endif