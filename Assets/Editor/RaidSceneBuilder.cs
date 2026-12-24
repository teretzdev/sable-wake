// Editor menu helper: builds Assets/Scenes/Depot.unity with the depot bootstrap and adds it to the build list.
// Run headless: Unity.exe -batchmode -nographics -quit -projectPath unity/Breachline -executeMethod Breachline.EditorTools.RaidSceneBuilder.CreateDepotScene

using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Breachline.EditorTools
{
    public static class RaidSceneBuilder
    {
        public static void CreateDepotScene()
        {
            // A real material asset in Resources: it pulls the Standard shader into the build so the greybox
            // blocks get colours in WebGL too (Shader.Find alone returns null in a build).
            if (!Directory.Exists("Assets/Resources")) Directory.CreateDirectory("Assets/Resources");
            var matPath = "Assets/Resources/GreyboxMat.mat";
            var greyboxShader = Shader.Find("Standard");
            if (greyboxShader == null) Debug.LogError("[Breachline] Standard shader not found");
            else
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null)
                {
                    mat = new Material(greyboxShader) { name = "GreyboxMat" };
                    AssetDatabase.CreateAsset(mat, matPath);
                }
                else
                {
                    mat.shader = greyboxShader;
                    EditorUtility.SetDirty(mat);
                }
            }
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("Depot");
            go.AddComponent<Breachline.Raid.DepotBootstrap>();
            var dir = "Assets/Scenes";
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            var path = dir + "/Depot.unity";
            EditorSceneManager.SaveScene(scene, path);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("[Breachline] Saved " + path);
        }
    }
}
