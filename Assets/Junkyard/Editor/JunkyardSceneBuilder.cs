// METADATA file_path: `Assets/Junkyard/Editor/JunkyardSceneBuilder.cs`
// Prototype Junkyard scene builder for the LLMController.Junkyard runtime.
// Writes a separate scene (JunkyardPrototype.unity). The official scene is built by
// Breachline.EditorTools.JunkyardSceneBuilder (Menu: Breachline/Build Junkyard Scene).
// Idempotent: skips when Junkyard_Manager already exists. CLI:
//   Unity.exe -batchmode -projectPath <root> -executeMethod LLMController.Junkyard.EditorTools.JunkyardSceneBuilder.BuildFromCommandLine
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LLMController.Junkyard.EditorTools
{
    public static class JunkyardSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/JunkyardPrototype.unity";
        const string PilotPrefabPath = "Assets/Junkyard/Pilot.prefab";
        const string HUDPrefabPath = "Assets/Junkyard/HUD.prefab";

        [MenuItem("LLM Controller/Build Junkyard Prototype Scene")]
        public static void BuildMenu() { Run(); }

        public static void BuildFromCommandLine()
        {
            try
            {
                Run();
                Debug.Log("[JunkyardSceneBuilder] COMPLETE.");
                EditorApplication.Exit(0);
            }
            catch (System.Exception e)
            {
                Debug.LogError("[JunkyardSceneBuilder] FAILED: " + e);
                EditorApplication.Exit(1);
            }
        }

        public static void Run()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // ---- Ground plane ----
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Junkyard_Ground";
            ground.transform.localScale = new Vector3(20f, 1f, 20f);
            var groundCol = ground.GetComponent<Collider>();
            groundCol.material = new PhysicsMaterial { dynamicFriction = 0.4f, staticFriction = 0.4f, bounciness = 0f };
            var groundMat = new Material(Shader.Find("Standard")) { color = new Color(0.18f, 0.16f, 0.14f) };
            ground.GetComponent<Renderer>().material = groundMat;

            // ---- Node materials ----
            var junkMat = new Material(Shader.Find("Standard")) { color = new Color(0.5f, 0.45f, 0.4f) };
            var wreckMat = new Material(Shader.Find("Standard")) { color = new Color(0.35f, 0.25f, 0.2f) };
            var truckMat = new Material(Shader.Find("Standard")) { color = new Color(0.2f, 0.7f, 0.7f) };

            // ---- Manager + HUD ----
            var managerGo = new GameObject("Junkyard_Manager");
            var manager = managerGo.AddComponent<JunkyardManager>();

            var hudGo = new GameObject("Junkyard_HUD");
            var hud = hudGo.AddComponent<JunkyardHUD>();
            manager.hud = hud;

            // ---- Pilot (placeholder) ----
            var pilotGo = new GameObject("Pilot");
            pilotGo.transform.position = new Vector3(0f, 1f, 0f);
            var pilot = pilotGo.AddComponent<JunkyardPilot>();
            pilot.hud = hud;
            var capsule = pilotGo.AddComponent<CapsuleCollider>();
            capsule.height = 1.8f; capsule.radius = 0.4f;
            var rb = pilotGo.AddComponent<Rigidbody>();
            rb.freezeRotation = true; rb.useGravity = true;

            // Camera child
            var camGo = new GameObject("PilotCamera");
            camGo.transform.SetParent(pilotGo.transform);
            camGo.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            camGo.transform.localRotation = Quaternion.Euler(10f, 0f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.tag = "MainCamera";
            pilot.playerCamera = cam;

            // Pistol visual (placeholder cube)
            var pistolGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pistolGo.name = "Placeholder_Pistol";
            pistolGo.transform.SetParent(camGo.transform);
            pistolGo.transform.localPosition = new Vector3(0.4f, -0.2f, 0.6f);
            pistolGo.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
            pistolGo.transform.localScale = new Vector3(0.15f, 0.15f, 0.4f);
            var pistolCol = pistolGo.GetComponent<Collider>();
            Object.DestroyImmediate(pistolCol);
            var pistolRb = pistolGo.AddComponent<Rigidbody>(); pistolRb.isKinematic = true;
            pilot.pistolTransform = pistolGo.transform;

            var muzzleGo = new GameObject("Muzzle");
            muzzleGo.transform.SetParent(pistolGo.transform);
            muzzleGo.transform.localPosition = new Vector3(0f, 0f, 0.5f);
            pilot.muzzle = muzzleGo.transform;

            // ---- Junk nodes (scattered, no perfect X pattern) ----
            var nodeFolder = new GameObject("Junk_Nodes");
            int placed = 0;
            for (int s = 1; s <= manager.sectionCount; s++)
            {
                for (int n = 0; n < manager.nodesPerSection; n++)
                {
                    var ng = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    ng.name = $"JunkNode_S{s}_N{n + 1}";
                    float rx = Random.Range(-22f, 22f);
                    float rz = Random.Range(-22f, 22f);
                    float ry = Random.Range(0f, 360f);
                    float sx = Random.Range(0.6f, 1.4f);
                    float sy = Random.Range(0.6f, 1.6f);
                    float sz = Random.Range(0.6f, 1.4f);
                    ng.transform.position = new Vector3(rx, 0.5f, rz);
                    ng.transform.rotation = Quaternion.Euler(0f, ry, 0f);
                    ng.transform.localScale = new Vector3(sx, sy, sz);
                    ng.transform.SetParent(nodeFolder.transform);
                    var node = ng.AddComponent<JunkNode>();
                    node.kind = Random.value < 0.3f ? JunkNodeKind.Wreck : JunkNodeKind.Junk;
                    var mr = ng.GetComponent<Renderer>();
                    mr.material = node.kind == JunkNodeKind.Wreck ? wreckMat : junkMat;
                    var tag = ng.AddComponent<JunkyardSectionTag>(); tag.section = s;
                    manager.nodes.Add(node);
                    placed++;
                }
            }

            // ---- Exit truck ----
            var truckGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            truckGo.name = "Exit_Truck";
            truckGo.transform.position = new Vector3(0f, 0.5f, 45f);
            truckGo.transform.localScale = new Vector3(4f, 2f, 6f);
            var truckMatInst = new Material(Shader.Find("Standard")) { color = new Color(0.2f, 0.7f, 0.7f) };
            truckGo.GetComponent<Renderer>().material = truckMatInst;
            manager.exitTruck = truckGo.transform;

            var trigGo = new GameObject("Exit_Trigger");
            trigGo.transform.SetParent(truckGo.transform);
            trigGo.transform.localPosition = Vector3.zero;
            var trig = trigGo.AddComponent<BoxCollider>();
            trig.isTrigger = true;
            trig.size = new Vector3(8f, 2f, 10f);
            manager.exitTrigger = trig;

            // ---- Lighting ----
            var lightGo = new GameObject("Sun");
            var sun = lightGo.AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1f; sun.color = Color.white;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[JunkyardSceneBuilder] DONE scene={ScenePath} nodes={placed} pilot={pilot.name} manager={manager.name} hud={hud.name}");
        }
    }
}
