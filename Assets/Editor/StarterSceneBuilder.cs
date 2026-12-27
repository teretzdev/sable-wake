// Builds the starter scene (Assets/Scenes/Main.unity) from code.
// Every block uses WorldBuild.Box, so the mesh and its collider come from the same call
// (planning/31-collider-plan.md). Do not edit Main.unity by hand; change this script and rebuild.
//
// Run headless:
//   Unity.exe -batchmode -nographics -quit -projectPath <repo>
//     -executeMethod Breachline.EditorTools.StarterSceneBuilder.Build -logFile Temp/starter-build.log

using System.IO;
using Breachline.Starter;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class StarterSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Main.unity";
        private const string MaterialDir = "Assets/Materials";

        [MenuItem("Breachline/Build Starter Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory(MaterialDir);
            AssetDatabase.Refresh();

            var groundMat = MakeMat("StarterGroundMat.mat", new Color(0.15f, 0.17f, 0.20f));
            var grayhavenMat = MakeMat("StarterGrayhavenMat.mat", new Color(0.56f, 0.64f, 0.72f));
            var neonGridMat = MakeMat("StarterNeonGridMat.mat", new Color(0.15f, 0.83f, 0.96f));
            var marrowholdMat = MakeMat("StarterMarrowholdMat.mat", new Color(0.85f, 0.64f, 0.29f));
            var playerMat = MakeMat("StarterPlayerMat.mat", new Color(0.25f, 0.50f, 0.88f));

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Ground and the three layer blocks. Mesh and collider share the same size and place.
            WorldBuild.Box(null, "Ground", new Vector3(0f, -0.1f, 0f), new Vector3(60f, 0.2f, 60f), 0f,
                groundMat, Layers.Ground);
            WorldBuild.Box(null, "Grayhaven (Modern)", new Vector3(-7f, 1.6f, 0f), new Vector3(2.6f, 3.2f, 2.6f), 0f,
                grayhavenMat, Layers.Wall);
            WorldBuild.Box(null, "Neon Grid (Sci-fi)", new Vector3(0f, 2.7f, 0f), new Vector3(2.6f, 5.4f, 2.6f), 0f,
                neonGridMat, Layers.Wall);
            WorldBuild.Box(null, "Marrowhold (Fantasy)", new Vector3(7f, 2.1f, 0f), new Vector3(2.6f, 4.2f, 2.6f), 0f,
                marrowholdMat, Layers.Wall);

            var lightGo = new GameObject("Sun");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.6f;
            light.color = new Color(1f, 0.91f, 0.78f);
            lightGo.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.transform.position = new Vector3(0f, 10f, -9f);
            cam.transform.LookAt(new Vector3(0f, 1.5f, 0f));

            // Simple player capsule with a CharacterController (WASD). The camera follows the player.
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.layer = Layers.Character;
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            player.GetComponent<MeshRenderer>().sharedMaterial = playerMat;
            player.transform.position = new Vector3(0f, 0.05f, 6f);
            var cc = player.AddComponent<CharacterController>();
            cc.radius = 0.4f;
            cc.height = 1.8f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            var move = player.AddComponent<StarterPlayer>();
            move.cameraTransform = cam.transform;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Breachline] STARTER SCENE BUILT " + ScenePath);
        }

        private static Material MakeMat(string file, Color color)
        {
            var path = MaterialDir + "/" + file;
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard")) { name = Path.GetFileNameWithoutExtension(file) };
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
