// Builds the Garage scene (Assets/Scenes/Garage.unity) from code.
// The box mech uses WorldBuild.Part and the tier materials; GarageUI builds the uGUI screen at runtime.
// Do not edit Garage.unity by hand; change this script and rebuild.
//
// Run headless:
//   NODE_OPTIONS= unity run . -- -nographics \
//     -executeMethod Breachline.EditorTools.GarageSceneBuilder.Build -logFile Temp/garage-build.log

using System.IO;
using Breachline.Garage;
using Breachline.Rules;
using Breachline.UI;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class GarageSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Garage.unity";
        private const string MaterialDir = "Assets/Materials";

        [MenuItem("Breachline/Build Garage Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory(MaterialDir);
            AssetDatabase.Refresh();

            Material floorMat = MakeMat("GarageFloorMat.mat", new Color(0.12f, 0.14f, 0.17f));
            Material common = MakeMat("GarageCommonMat.mat", BoxMechView.ColorForTier(PartTier.Common));
            Material uncommon = MakeMat("GarageUncommonMat.mat", BoxMechView.ColorForTier(PartTier.Uncommon));
            Material rare = MakeMat("GarageRareMat.mat", BoxMechView.ColorForTier(PartTier.Rare));
            Material epic = MakeMat("GarageEpicMat.mat", BoxMechView.ColorForTier(PartTier.Epic));

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            WorldBuild.Box(null, "Garage Floor", new Vector3(0f, -0.1f, 0f), new Vector3(24f, 0.2f, 24f), 0f,
                floorMat, Layers.Ground);

            var lightGo = new GameObject("Garage Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.4f;
            light.color = new Color(0.92f, 0.95f, 1f);
            lightGo.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.06f, 0.08f);
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(0f, 3.2f, -8f);
            camGo.transform.LookAt(new Vector3(0f, 1.9f, 0f));

            var root = new GameObject("GarageRoot");
            var mechGo = new GameObject("Box Mech");
            mechGo.transform.SetParent(root.transform, false);
            var view = mechGo.AddComponent<BoxMechView>();
            view.tierMaterials = new[] { common, uncommon, rare, epic };
            view.Build(SaveRules.StarterMech());

            var ui = root.AddComponent<GarageUI>();
            ui.mechView = view;

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Breachline] GARAGE SCENE BUILT " + ScenePath);
        }

        private static Material MakeMat(string file, Color color)
        {
            string path = MaterialDir + "/" + file;
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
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
