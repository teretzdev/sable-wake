// Moveen + Emerald AI unit builder (Dec 29, 2026).
// Builds the enemy, companion and player robot units and the MoveenSquad test scene.
//
//   Enemy / Companion: copies of Assets/Prefabs/Guard_Humanoid.prefab (Emerald AI 2025 guard:
//     EmeraldSystem, detection, combat, behaviors, movement, health, sounds, sound detector)
//     with the box-art humanoid body hidden and the "2 leg robot" Moveen prefab as the visible
//     body. The robot's procedural walk scripts step the legs from the NavMeshAgent movement.
//     The companion uses the Player faction (2) and is turned into a follower at runtime by
//     MoveenUnit (EmeraldDetection.SetTargetToFollow).
//   Player: the "2 leg robot" Moveen body, a CharacterController moved by MoveenPlayerController,
//     the Emerald AI player bridge (EmeraldGeneralTargetBridge) and the Player faction (2).
//
// Emerald AI and the procedural walk asset are owned Unity assets kept on this PC only, so this
// script finds their types by name and never names them at compile time. The project compiles
// without those assets; the builder logs an error and stops when the prefabs are missing.
// Menu: Breachline/Build Moveen Squad Scene. Rebuilds the prefabs and Assets/Scenes/MoveenSquad.unity.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Breachline.Ai;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Breachline.EditorTools
{
    public static class MoveenEmeraldBuilder
    {
        public const string GuardPrefabPath = "Assets/Prefabs/Guard_Humanoid.prefab";
        public const string RobotPrefabPath = "Assets/Procedural Walk Animation/Prefabs/robots prefabs/2 leg robot.prefab";
        public const string RobotTexturePath = "Assets/Procedural Walk Animation/Materials/texturies/2 leg robot/robot2n_DefaultMaterial_BaseColor.png";
        public const string EnemyPrefabPath = "Assets/Prefabs/Moveen_Enemy.prefab";
        public const string CompanionPrefabPath = "Assets/Prefabs/Moveen_Companion.prefab";
        public const string PlayerPrefabPath = "Assets/Prefabs/Moveen_Player.prefab";
        public const string ScenePath = "Assets/Scenes/MoveenSquad.unity";

        public const int RedNpcFaction = 0;
        public const int PlayerFaction = 2;
        public const float RobotHeight = 6.0f;      // 2 leg robot prefab height at scale 1 (about 6.04 m)
        public const float RobotRadius = 1.3f;
        public const float DetectionRadius = 16f;   // same as the guard prefab
        public const float FollowingStoppingDistance = 5f;

        // Sight raycast mask: 0 = every layer can block or be seen, so AI on the Character layer
        // (12) can see other AI and the player (layer 0) can be seen.
        const int SightMask = 0;
        // Overlap sphere layers: Default (player, layer 0) and Character (AI guards, layer 12).
        const int DetectionMask = (1 << 0) | (1 << Layers.Character);
        // Ground layers for the Moveen foot raycasts.
        const int GroundMask = (1 << Layers.Ground);

        [MenuItem("Breachline/Build Moveen Squad Scene")]
        public static void BuildAll()
        {
            if (!BuildPrefabs()) return;
            BuildScene();
        }

        [MenuItem("Breachline/Units/Build Moveen Unit Prefabs")]
        public static void BuildPrefabsMenu()
        {
            BuildPrefabs();
        }

        /// <summary>Builds Moveen_Enemy, Moveen_Companion and Moveen_Player prefabs.</summary>
        public static bool BuildPrefabs()
        {
            var guard = AssetDatabase.LoadAssetAtPath<GameObject>(GuardPrefabPath);
            var robot = AssetDatabase.LoadAssetAtPath<GameObject>(RobotPrefabPath);
            if (guard == null)
            {
                Debug.LogError("[MoveenEmerald] Missing " + GuardPrefabPath + " (Emerald AI guard prefab)");
                return false;
            }
            if (robot == null)
            {
                Debug.LogError("[MoveenEmerald] Missing " + RobotPrefabPath + " (Moveen 2 leg robot prefab)");
                return false;
            }

            EnsureFolder("Assets/Prefabs");
            var tmp = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);

            var enemyMat = RobotMaterial("MoveenEnemyMat", new Color(1f, 0.55f, 0.45f));
            var companionMat = RobotMaterial("MoveenCompanionMat", new Color(0.55f, 0.88f, 1f));
            var playerMat = RobotMaterial("MoveenPlayerMat", new Color(1f, 0.92f, 0.72f));

            var enemy = (GameObject)PrefabUtility.InstantiatePrefab(guard, tmp);
            enemy.name = "Moveen Enemy";
            ConfigureEmeraldUnit(enemy, robot, MoveenUnit.UnitRole.Enemy, false, enemyMat);
            PrefabUtility.SaveAsPrefabAsset(enemy, EnemyPrefabPath);
            UnityEngine.Object.DestroyImmediate(enemy);

            var companion = (GameObject)PrefabUtility.InstantiatePrefab(guard, tmp);
            companion.name = "Moveen Companion";
            ConfigureEmeraldUnit(companion, robot, MoveenUnit.UnitRole.Companion, true, companionMat);
            PrefabUtility.SaveAsPrefabAsset(companion, CompanionPrefabPath);
            UnityEngine.Object.DestroyImmediate(companion);

            var player = BuildPlayer(robot, tmp, playerMat);
            PrefabUtility.SaveAsPrefabAsset(player, PlayerPrefabPath);
            UnityEngine.Object.DestroyImmediate(player);

            EditorSceneManager.CloseScene(tmp, true);
            AssetDatabase.SaveAssets();
            Debug.Log("[MoveenEmerald] PREFABS BUILT " + EnemyPrefabPath + ", " + CompanionPrefabPath + ", " + PlayerPrefabPath);
            return true;
        }

        /// <summary>Turns a copy of the Emerald AI guard into an enemy or companion with the Moveen robot body.</summary>
        static void ConfigureEmeraldUnit(GameObject go, GameObject robotPrefab, MoveenUnit.UnitRole role, bool companion, Material bodyMat)
        {
            // Hide the box-art humanoid body; keep it (with its Animator) so Emerald AI animation
            // state changes keep working. The Moveen robot is the visible body.
            foreach (var mr in go.GetComponentsInChildren<MeshRenderer>(true)) mr.enabled = false;

            AddRobotBody(go.transform, robotPrefab, bodyMat);

            // Collider and agent sized to the robot.
            var box = go.GetComponent<BoxCollider>();
            if (box != null)
            {
                box.center = new Vector3(0f, RobotHeight * 0.5f, 0f);
                box.size = new Vector3(RobotRadius * 2f, RobotHeight, RobotRadius * 2f);
            }
            // The attack range stays at the guard values (attack 1.8 m, stop 1.5 m): the guard's
            // GuardMeleeAbility only damages targets within 2 m.
            var agent = go.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                agent.radius = RobotRadius;
                agent.height = RobotHeight;
                agent.stoppingDistance = 1.5f;
            }

            TuneEmerald(go, "EmeraldMovement", so =>
            {
                SetProp(so, "WalkSpeed", 2.2f);
                SetProp(so, "RunSpeed", 4.0f);
                SetProp(so, "StoppingDistance", 1.5f);
            });
            TuneEmerald(go, "EmeraldDetection", so =>
            {
                SetProp(so, "DetectionRadius", DetectionRadius);
                var det = so.FindProperty("DetectionLayerMask");
                if (det != null) det.intValue = DetectionMask;
                var obs = so.FindProperty("ObstructionDetectionLayerMask");
                if (obs != null) obs.intValue = SightMask;
                if (companion)
                {
                    // Friendly to the player's faction (2); hostile to Red NPC (0), like the player.
                    SetProp(so, "CurrentFaction", PlayerFaction);
                    var rel = so.FindProperty("FactionRelationsList");
                    if (rel != null && rel.isArray)
                    {
                        rel.arraySize = 1;
                        var el = rel.GetArrayElementAtIndex(0);
                        var fi = el.FindPropertyRelative("FactionIndex");
                        if (fi != null) fi.intValue = RedNpcFaction;
                        var rt = el.FindPropertyRelative("RelationType");
                        if (rt != null) rt.intValue = 0; // RelationTypes.Enemy
                    }
                }
            });
            if (companion)
            {
                TuneEmerald(go, "EmeraldBehaviors", so => SetProp(so, "FollowingStoppingDistance", FollowingStoppingDistance));
            }

            var unit = go.GetComponent<MoveenUnit>();
            if (unit == null) unit = go.AddComponent<MoveenUnit>();
            unit.role = role;
        }

        /// <summary>Builds the player robot prefab: Moveen body, CharacterController, Emerald player bridge, Player faction.</summary>
        static GameObject BuildPlayer(GameObject robotPrefab, Scene scene, Material bodyMat)
        {
            var go = new GameObject("Moveen Player");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.tag = "Player";
            go.layer = 0; // Default layer, the layer the Emerald AI detection mask expects the player on

            var cc = go.AddComponent<CharacterController>();
            cc.height = RobotHeight;
            cc.radius = RobotRadius;
            cc.center = new Vector3(0f, RobotHeight * 0.5f, 0f);
            cc.stepOffset = 0.6f;
            cc.slopeLimit = 50f;
            cc.skinWidth = 0.1f;

            AddRobotBody(go.transform, robotPrefab, bodyMat);

            // The bridge has RequireComponent(FactionExtension and TargetPositionModifier), so the
            // faction extension already exists after the bridge is added; reuse it (no duplicate).
            AddEmeraldComponent(go, "EmeraldAI.EmeraldGeneralTargetBridge", so => SetProp(so, "StartingHealth", 100));
            var faction = go.GetComponent("FactionExtension");
            if (faction == null) faction = AddEmeraldComponent(go, "EmeraldAI.FactionExtension", null);
            if (faction != null)
            {
                var fso = new SerializedObject(faction);
                SetProp(fso, "CurrentFaction", PlayerFaction);
                fso.ApplyModifiedPropertiesWithoutUndo();
            }
            // TargetPositionModifier (also added by the bridge) wants a TransformSource to avoid a
            // play-mode error; point it at the robot root.
            var tpm = go.GetComponent("TargetPositionModifier");
            if (tpm != null)
            {
                var tso = new SerializedObject(tpm);
                var src = tso.FindProperty("TransformSource");
                if (src != null)
                {
                    src.objectReferenceValue = go.transform;
                    tso.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            var unit = go.AddComponent<MoveenUnit>();
            unit.role = MoveenUnit.UnitRole.Player;
            go.AddComponent<MoveenPlayerController>();
            return go;
        }

        /// <summary>Adds the Moveen "2 leg robot" prefab as the visible body and points its ground raycasts at the Ground layer.</summary>
        static GameObject AddRobotBody(Transform parent, GameObject robotPrefab, Material bodyMat)
        {
            var robot = (GameObject)PrefabUtility.InstantiatePrefab(robotPrefab);
            robot.name = "Moveen Body";
            robot.transform.SetParent(parent, false);
            robot.transform.localPosition = Vector3.zero;
            robot.transform.localRotation = Quaternion.identity;
            robot.transform.localScale = Vector3.one;
            foreach (var t in robot.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = parent.gameObject.layer;

            // The robot prefab uses URP materials (Universal Render Pipeline/Lit) and shows
            // magenta in this Built-in project, so every renderer takes the Standard material.
            foreach (var mr in robot.GetComponentsInChildren<MeshRenderer>(true))
                if (mr != null) mr.sharedMaterial = bodyMat;

            foreach (var mb in robot.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null) continue;
                var tn = mb.GetType().Name;
                if (tn == "proceduralAnimation" || tn == "GroundAlliment")
                {
                    var f = mb.GetType().GetField("layerMask", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                    if (f != null) f.SetValue(mb, (LayerMask)GroundMask);
                }
                if (tn == "proceduralAnimation")
                {
                    var g = mb.GetType().GetField("showGizmoz", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    if (g != null && g.FieldType == typeof(bool)) g.SetValue(mb, false);
                }
            }
            return robot;
        }

        static void TuneEmerald(GameObject go, string typeName, Action<SerializedObject> change)
        {
            var c = go.GetComponent(typeName);
            if (c == null)
            {
                Debug.LogWarning("[MoveenEmerald] " + typeName + " not found on " + go.name);
                return;
            }
            var so = new SerializedObject(c);
            change(so);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static Component AddEmeraldComponent(GameObject go, string fullName, Action<SerializedObject> setup)
        {
            var t = FindType(fullName);
            if (t == null)
            {
                Debug.LogWarning("[MoveenEmerald] Emerald AI type not found: " + fullName);
                return null;
            }
            var c = go.AddComponent(t);
            if (c == null) return null;
            if (setup != null)
            {
                var so = new SerializedObject(c);
                setup(so);
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            return c;
        }

        static void SetProp(SerializedObject so, string name, float value)
        {
            var p = so.FindProperty(name);
            if (p == null) return;
            if (p.propertyType == SerializedPropertyType.Float) p.floatValue = value;
            else if (p.propertyType == SerializedPropertyType.Integer) p.intValue = Mathf.RoundToInt(value);
        }

        static void SetProp(SerializedObject so, string name, int value)
        {
            var p = so.FindProperty(name);
            if (p == null) return;
            if (p.propertyType == SerializedPropertyType.Integer) p.intValue = value;
            else if (p.propertyType == SerializedPropertyType.Float) p.floatValue = value;
        }

        static Type FindType(string fullName)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                var t = asm.GetType(fullName);
                if (t != null) return t;
            }
            return null;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            var name = System.IO.Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, name);
        }

        /// <summary>Builds the MoveenSquad test scene: one player, one companion, one enemy and the self-test.</summary>
        public static void BuildScene()
        {
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            var companionPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CompanionPrefabPath);
            var enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
            if (playerPrefab == null || companionPrefab == null || enemyPrefab == null)
            {
                Debug.LogError("[MoveenEmerald] Unit prefabs are missing; run Build Moveen Unit Prefabs first");
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            WorldPhysics.Setup();

            var floorMat = MakeMaterial("MoveenFloorMat", new Color(0.22f, 0.25f, 0.28f));
            var wallMat = MakeMaterial("MoveenWallMat", new Color(0.32f, 0.34f, 0.36f));
            WorldBuild.Box(null, "Ground", new Vector3(0f, -0.5f, 0f), new Vector3(60f, 1f, 60f), 0f, floorMat, Layers.Ground);
            WorldBuild.Box(null, "Wall A", new Vector3(-12f, 1.5f, 4f), new Vector3(8f, 3f, 1f), 0f, wallMat, Layers.Wall);
            WorldBuild.Box(null, "Wall B", new Vector3(10f, 1.5f, 14f), new Vector3(1f, 3f, 10f), 0f, wallMat, Layers.Wall);

            var sun = new GameObject("Sun");
            var light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.color = new Color(1f, 0.96f, 0.88f);
            sun.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(0f, 11f, -30f);
            camGo.transform.rotation = Quaternion.LookRotation(new Vector3(4f, 3f, -8f) - camGo.transform.position, Vector3.up);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.transform.position = new Vector3(0f, 0.1f, -12f);
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            var controller = player.GetComponent<MoveenPlayerController>();
            if (controller != null) controller.cameraTransform = camGo.transform;

            var companion = (GameObject)PrefabUtility.InstantiatePrefab(companionPrefab);
            companion.transform.position = new Vector3(-5f, 0.1f, -16f);
            companion.transform.rotation = Quaternion.Euler(0f, 20f, 0f);
            var companionUnit = companion.GetComponent<MoveenUnit>();
            if (companionUnit != null) companionUnit.leader = player.transform;

            var enemy = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
            enemy.transform.position = new Vector3(18f, 0.1f, -4f);
            enemy.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            SetWaypoints(enemy, new[] { new Vector3(18f, 0.5f, -4f), new Vector3(18f, 0.5f, 8f) });

            var testGo = new GameObject("Squad SelfTest");
            var testType = FindType("MoveenSquadSelfTest");
            if (testType != null) testGo.AddComponent(testType);
            else Debug.LogWarning("[MoveenEmerald] MoveenSquadSelfTest type not found");

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("[MoveenEmerald] SQUAD SCENE BUILT " + ScenePath);
        }

        static void SetWaypoints(GameObject unit, Vector3[] points)
        {
            var mov = unit.GetComponent("EmeraldMovement");
            if (mov == null)
            {
                Debug.LogWarning("[MoveenEmerald] EmeraldMovement not found on " + unit.name);
                return;
            }
            var so = new SerializedObject(mov);
            var list = so.FindProperty("WaypointsList");
            if (list != null && list.isArray)
            {
                list.arraySize = points.Length;
                for (var i = 0; i < points.Length; i++) list.GetArrayElementAtIndex(i).vector3Value = points[i];
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            else Debug.LogWarning("[MoveenEmerald] WaypointsList not found on " + unit.name);
        }

        // Standard (Built-in) material with the robot base texture and a role tint.
        static Material RobotMaterial(string name, Color tint)
        {
            EnsureFolder("Assets/Materials");
            var path = "Assets/Materials/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(m, path);
            }
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(RobotTexturePath);
            if (tex != null) m.mainTexture = tex;
            m.color = tint;
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.4f);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material MakeMaterial(string name, Color color)
        {
            EnsureFolder("Assets/Materials");
            var path = "Assets/Materials/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.color = color;
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
