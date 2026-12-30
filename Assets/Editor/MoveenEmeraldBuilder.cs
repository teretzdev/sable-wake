// Moveen squad builder (Dec 29, 2026).
// Builds the robot unit prefabs (player, companion, enemy) and the MoveenSquad test scene.
//
//   Bodies: Mech Constructor Humanoids (owned asset kept on this PC only). Three base mech prefabs
//     are assembled from the pack parts: Mech_Lvl1 (player), Mech_Lvl2 (companion) and Mech_Lvl3
//     (enemy, with a forearm minigun). Each one is a humanoid mech (about 5.8 m tall) with a
//     mounted cockpit (Shuttle / Rhino / Roadhog: pack cockpits with an opening lid and interior),
//     a backpack, MechPose (procedural crouch pose) and an Animator that plays the pack's humanoid
//     walker clips (Idle, Walk, Run, Attack) through Assets/Ai/MechHumanoid.controller. MechBody
//     reads the unit speed and combat target and drives that Animator.
//   Player bot: the Sci-Fi Robots Bundle "Engie" basic bot is what the player controls on foot:
//     Assets/Prefabs/Player_Bot.prefab with a CharacterController, PilotController, BasicBotIdle
//     (idle sway + walk swing), the Emerald AI player bridge, the Player faction and MoveenUnit
//     role Player. PilotController walks and jumps the bot, climbs a parked mech's ladder, docks
//     in the cockpit, drives the mech and dismounts.
//   Parkable mech: Assets/Prefabs/Moveen_Player.prefab is the Lvl1 mech with MechPilotable +
//     CharacterController + BoxCollider (no Emerald AI). Parked state: crouched (MechPose), cockpit
//     lid open (Cockpit_CTRL), boarding ladder out (MechLadder). Piloted state: stands, lid
//     closed, ladder in, MechBody on, CharacterController driven by PilotController.
//   NavMesh: the level carries its own NavMesh. A "Nav Mesh" object with NavMeshSurface (AI
//     Navigation package) bakes the yard into Assets/Scenes/MoveenSquad_NavMesh.asset over the
//     Ground, Wall, Cover and Door layers, using the "Mech" agent type (radius 1.0, height 5.5,
//     climb 0.5, slope 45; added to the project's NavMesh settings on first build). The surface
//     loads that data at scene start, so the scene works without the self-test and without the
//     old runtime MoveenNavMesh build (MoveenNavMesh.Ensure stays as a fallback).
//   Units: Enemy / Companion are copies of Assets/Prefabs/Guard_Humanoid.prefab (Emerald AI 2025
//     guard) with the box-art humanoid body hidden and the mech prefab as the visible body. The
//     companion follows the player bot (EmeraldDetection.SetTargetToFollow). Both are parkable
//     mechs too: MechPilotable, a disabled CharacterController and a parked BoxCollider on the
//     unit root. They start parked (crouched, cockpit open, ladder out; Emerald AI suspended);
//     the bot can board any parked mech. When the pilot dismounts, the mech parks, the bot climbs
//     down, then the AI wakes and takes the mech back.
//   Yard bots: the other three Sci-Fi Robots Bundle bots (Catherine, Paperman, Robert) stand in
//     the scene as idle "Yard Bots" with BasicBotIdle (the bundle bots have no animation clips).
//
// Emerald AI, the Mech Constructor pack and the Sci-Fi Robots Bundle are owned Unity assets kept
// on this PC only, so this script finds their types by name and never names them at compile time.
// The project compiles without those assets; the builder logs an error and stops when the prefabs
// are missing.
// Menu: Breachline/Build Moveen Squad Scene. Rebuilds the mech prefabs, the unit prefabs and
// Assets/Scenes/MoveenSquad.unity.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Breachline.Ai;
using Breachline.World;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Breachline.EditorTools
{
    public static class MoveenEmeraldBuilder
    {
        public const string GuardPrefabPath = "Assets/Prefabs/Guard_Humanoid.prefab";
        public const string EnemyPrefabPath = "Assets/Prefabs/Moveen_Enemy.prefab";
        public const string CompanionPrefabPath = "Assets/Prefabs/Moveen_Companion.prefab";
        public const string PlayerPrefabPath = "Assets/Prefabs/Moveen_Player.prefab";   // parkable player mech
        public const string PlayerBotPrefabPath = "Assets/Prefabs/Player_Bot.prefab";  // basic bot the player walks in
        public const string ScenePath = "Assets/Scenes/MoveenSquad.unity";

        // Mech Constructor Humanoids source assets.
        public const string MechPackDir = "Assets/Mech_Constructor_Humanoids/";
        public const string MechLvl1SourcePath = MechPackDir + "Prefabs/Humanoids/Mech_Humanoid_Lvl1.prefab";
        public const string MechLvl2SourcePath = MechPackDir + "Prefabs/Humanoids/Mech_Humanoid_Lvl2.prefab";
        public const string MechLvl3SourcePath = MechPackDir + "Prefabs/Humanoids/Mech_Humanoid_Lvl3.prefab";
        // Pack cockpits with an opening lid (Cockpit_Base / Cockpit_Lid, used by Cockpit_CTRL). The
        // Cockpit_Humanoid_* heads have no lid and the open / close clips do not drive them.
        public const string MechCockpit1Path = MechPackDir + "Prefabs/Cockpit_Shuttle.prefab";
        public const string MechCockpit2Path = MechPackDir + "Prefabs/Cockpit_Rhino.prefab";
        public const string MechCockpit3Path = MechPackDir + "Prefabs/Cockpit_Roadhog.prefab";
        public const string MechCockpitControllerPath = MechAnimDir + "Cockpit_CTRL.controller";
        public const string MechBackpackBoxPath = MechPackDir + "Prefabs/Backpack_Box.prefab";
        public const string MechBackpackDishPath = MechPackDir + "Prefabs/Backpack_Dish_Lvl2.prefab";
        public const string MechBackpackShieldPath = MechPackDir + "Prefabs/Backpack_Shield_Lvl1.prefab";
        public const string MechMinigunPath = MechPackDir + "Prefabs/Gadgets/Gadget_Weapon_Minigun_Lvl1.prefab";
        public const string MechAnimDir = MechPackDir + "Animations/";
        public const string MechBaseMaterialPath = MechPackDir + "Materials/A_Humanoids_Mat.mat";
        public const string MechDiffuseDir = MechPackDir + "Materials/";
        public const string MechControllerPath = "Assets/Ai/MechHumanoid.controller";
        public const string MechPrefabDir = "Assets/Prefabs/Mechs/";
        public const string BaseMech1Path = MechPrefabDir + "Mech_Lvl1.prefab";
        public const string BaseMech2Path = MechPrefabDir + "Mech_Lvl2.prefab";
        public const string BaseMech3Path = MechPrefabDir + "Mech_Lvl3.prefab";

        // Sci-Fi Robots Bundle: Engie is the player's basic bot; the other three are idle yard bots.
        public const string BotDir = "Assets/Same Gev Dudios/Sci-Fi Robots Bundle/Prefabs/";
        public const string PlayerBotName = "Engie";
        public static readonly string[] BotNames = { "Catherine", "Paperman", "Robert" };
        static readonly Vector3[] BotSpots =
        {
            new Vector3(8f, 0f, -18f), new Vector3(10f, 0f, -20f), new Vector3(12f, 0f, -22f),
        };
        public const float BotScale = 1.25f;
        public const float PlayerBotHeight = 2.5f;
        public const float PlayerBotRadius = 0.45f;

        public const int RedNpcFaction = 0;
        public const int PlayerFaction = 2;
        public const float RobotHeight = 5.8f;      // Mech Constructor humanoid height at scale 1 (about 5.79 m)
        public const float RobotRadius = 1.3f;
        public const float DetectionRadius = 16f;   // same as the guard prefab
        public const float FollowingStoppingDistance = 5f;

        // Sight raycast mask: 0 = every layer can block or be seen, so AI on the Character layer
        // (12) can see other AI and the player (layer 0) can be seen.
        const int SightMask = 0;
        // Overlap sphere layers: Default (player, layer 0) and Character (AI guards, layer 12).
        const int DetectionMask = (1 << 0) | (1 << Layers.Character);
        // Ground layers for the Robot ground raycasts (kept for the base prefab if it carries any).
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

        /// <summary>Builds the base mech prefabs, the Moveen_Enemy, Moveen_Companion and Moveen_Player prefabs.</summary>
        public static bool BuildPrefabs()
        {
            var guard = AssetDatabase.LoadAssetAtPath<GameObject>(GuardPrefabPath);
            if (guard == null)
            {
                Debug.LogError("[MoveenEmerald] Missing " + GuardPrefabPath + " (Emerald AI guard prefab)");
                return false;
            }
            if (!MechSourcesReady()) return false;

            EnsureFolder("Assets/Prefabs");
            EnsureFolder("Assets/Prefabs/Mechs");
            BuildMechController();

            var enemyMat = MechMaterial("MechEnemyMat", "MC_Humanoids_Diffuse_Red.png");
            var companionMat = MechMaterial("MechCompanionMat", "MC_Humanoids_Diffuse_Blue.png");
            var playerMat = MechMaterial("MechPlayerMat", "MC_Humanoids_Diffuse_Yellow.png");

            if (!BuildBaseMech("Mech_Lvl1", MechLvl1SourcePath, MechCockpit1Path, MechBackpackBoxPath, null)) return false;
            if (!BuildBaseMech("Mech_Lvl2", MechLvl2SourcePath, MechCockpit2Path, MechBackpackShieldPath, null)) return false;
            if (!BuildBaseMech("Mech_Lvl3", MechLvl3SourcePath, MechCockpit3Path, MechBackpackDishPath, MechMinigunPath)) return false;

            var tmp = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);

            var enemy = (GameObject)PrefabUtility.InstantiatePrefab(guard, tmp);
            enemy.name = "Moveen Enemy";
            ConfigureEmeraldUnit(enemy, BaseMech3Path, MoveenUnit.UnitRole.Enemy, false, enemyMat);
            PrefabUtility.SaveAsPrefabAsset(enemy, EnemyPrefabPath);
            UnityEngine.Object.DestroyImmediate(enemy);

            var companion = (GameObject)PrefabUtility.InstantiatePrefab(guard, tmp);
            companion.name = "Moveen Companion";
            ConfigureEmeraldUnit(companion, BaseMech2Path, MoveenUnit.UnitRole.Companion, true, companionMat);
            PrefabUtility.SaveAsPrefabAsset(companion, CompanionPrefabPath);
            UnityEngine.Object.DestroyImmediate(companion);

            var playerMech = BuildPlayerMech(tmp, playerMat);
            PrefabUtility.SaveAsPrefabAsset(playerMech, PlayerPrefabPath);
            UnityEngine.Object.DestroyImmediate(playerMech);

            var playerBot = BuildPlayerBot(tmp);
            if (playerBot == null)
            {
                EditorSceneManager.CloseScene(tmp, true);
                return false;
            }
            PrefabUtility.SaveAsPrefabAsset(playerBot, PlayerBotPrefabPath);
            UnityEngine.Object.DestroyImmediate(playerBot);

            EditorSceneManager.CloseScene(tmp, true);
            AssetDatabase.SaveAssets();
            Debug.Log("[MoveenEmerald] PREFABS BUILT " + BaseMech1Path + ", " + BaseMech2Path + ", " + BaseMech3Path
                + ", " + EnemyPrefabPath + ", " + CompanionPrefabPath + ", " + PlayerPrefabPath + ", " + PlayerBotPrefabPath);
            return true;
        }

        static bool MechSourcesReady()
        {
            string[] needed =
            {
                MechLvl1SourcePath, MechLvl2SourcePath, MechLvl3SourcePath,
                MechCockpit1Path, MechCockpit2Path, MechCockpit3Path,
                MechBackpackBoxPath, MechBackpackDishPath, MechBackpackShieldPath, MechMinigunPath,
            };
            var ok = true;
            foreach (var path in needed)
            {
                if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) continue;
                Debug.LogError("[MoveenEmerald] Missing " + path + " (Mech Constructor Humanoids pack)");
                ok = false;
            }
            return ok;
        }

        // ----- Mech Constructor humanoid mechs -----

        /// <summary>Creates Assets/Ai/MechHumanoid.controller from the pack's humanoid walker clips.</summary>
        static void BuildMechController()
        {
            var idle = LoadClip("Mech_Walker@Walker_Idle.fbx", "Walker_Idle");
            var walk = LoadClip("Mech_Walker@Walker_Walk.fbx", "Walker_Walk");
            var run = LoadClip("Mech_Walker@Walker_Run.fbx", "Walker_Run");
            var punch = LoadClip("Mech_Walker@Walker_Punch_R.fbx", "Walker_Punch_R");
            if (idle == null || walk == null || run == null || punch == null)
            {
                Debug.LogError("[MoveenEmerald] Mech walker animations missing (Idle/Walk/Run/Punch); cannot build " + MechControllerPath);
                return;
            }
            if (AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(MechControllerPath) != null)
                AssetDatabase.DeleteAsset(MechControllerPath);

            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(MechControllerPath);
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("Attack", AnimatorControllerParameterType.Trigger);

            var sm = ctrl.layers[0].stateMachine;
            var idleS = sm.AddState("Idle"); idleS.motion = idle;
            var walkS = sm.AddState("Walk"); walkS.motion = walk;
            var runS = sm.AddState("Run"); runS.motion = run;
            var atkS = sm.AddState("Attack"); atkS.motion = punch;
            sm.defaultState = idleS;

            Condition(idleS.AddTransition(walkS), 0.15f, false, AnimatorConditionMode.Greater, 0.3f, "Speed");
            Condition(walkS.AddTransition(idleS), 0.2f, false, AnimatorConditionMode.Less, 0.25f, "Speed");
            Condition(walkS.AddTransition(runS), 0.15f, false, AnimatorConditionMode.Greater, 2.9f, "Speed");
            Condition(runS.AddTransition(walkS), 0.15f, false, AnimatorConditionMode.Less, 2.6f, "Speed");
            foreach (var from in new[] { idleS, walkS, runS })
                Condition(from.AddTransition(atkS), 0.1f, false, AnimatorConditionMode.If, 0f, "Attack");
            var back = atkS.AddTransition(idleS);
            back.hasExitTime = true;
            back.exitTime = 0.85f;
            back.duration = 0.12f;
            back.hasFixedDuration = true;

            EditorUtility.SetDirty(ctrl);
            AssetDatabase.SaveAssets();
        }

        static void Condition(AnimatorStateTransition t, float duration, bool hasExitTime, AnimatorConditionMode mode, float threshold, string parameter)
        {
            t.hasExitTime = hasExitTime;
            t.exitTime = 0f;
            t.duration = duration;
            t.hasFixedDuration = true;
            t.canTransitionToSelf = false;
            t.AddCondition(mode, threshold, parameter);
        }

        static AnimationClip LoadClip(string file, string clipName)
        {
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(MechAnimDir + file))
            {
                var c = o as AnimationClip;
                if (c != null && c.name == clipName) return c;
            }
            return null;
        }

        // Role material: a copy of the pack material with another diffuse colour texture.
        static Material MechMaterial(string name, string diffuseFile)
        {
            EnsureFolder("Assets/Materials");
            var src = AssetDatabase.LoadAssetAtPath<Material>(MechBaseMaterialPath);
            var path = "Assets/Materials/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (src == null)
            {
                Debug.LogError("[MoveenEmerald] Missing " + MechBaseMaterialPath + " (Mech Constructor material)");
                return null;
            }
            if (m == null)
            {
                m = new Material(src);
                AssetDatabase.CreateAsset(m, path);
            }
            else m.CopyPropertiesFromMaterial(src);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(MechDiffuseDir + diffuseFile);
            if (tex != null) m.mainTexture = tex;
            else Debug.LogWarning("[MoveenEmerald] Missing mech diffuse " + diffuseFile + "; " + name + " keeps the base colour");
            EditorUtility.SetDirty(m);
            return m;
        }

        // Assembles a base mech prefab: humanoid body + cockpit + backpack + optional gadget, with
        // the mech Animator controller and MechBody. Uses the pack material as-is (red/grey).
        static bool BuildBaseMech(string name, string bodyPath, string cockpitPath, string backpackPath, string gadgetPath)
        {
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(bodyPath);
            if (source == null)
            {
                Debug.LogError("[MoveenEmerald] Missing " + bodyPath);
                return false;
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(source, scene);
            go.name = name;
            AddMountedPart(go.transform, "Mount_Cockpit", cockpitPath, "Cockpit");
            AddMountedPart(go.transform, "Mount_Backpack", backpackPath, "Backpack");
            AddMountedPart(go.transform, "Mount_Gadget_R", gadgetPath, "Gadget");
            SetupMechAnimator(go);
            PrefabUtility.SaveAsPrefabAsset(go, MechPrefabDir + name + ".prefab");
            EditorSceneManager.CloseScene(scene, true);
            return true;
        }

        static void AddMountedPart(Transform root, string mountName, string partPath, string displayName)
        {
            if (string.IsNullOrEmpty(partPath)) return;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(partPath);
            if (prefab == null)
            {
                Debug.LogWarning("[MoveenEmerald] Missing mech part " + partPath);
                return;
            }
            var mount = FindDeep(root, mountName);
            if (mount == null)
            {
                Debug.LogWarning("[MoveenEmerald] Mech mount not found: " + mountName + " on " + root.name);
                return;
            }
            var part = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.gameObject.scene);
            part.name = displayName;
            part.transform.SetParent(mount, false);
            part.transform.localPosition = Vector3.zero;
            part.transform.localRotation = Quaternion.identity;
            part.transform.localScale = Vector3.one;
            foreach (var t in part.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = root.gameObject.layer;
            if (displayName == "Cockpit") SetupCockpitLid(part);
        }

        // The pack's Cockpit_CTRL.controller opens and closes the cockpit lid (states Open and
        // Close, no parameters; the clip drives Cockpit_Base/Cockpit_Lid). MechPilotable calls
        // Animator.Play("Open" / "Close").
        static void SetupCockpitLid(GameObject cockpit)
        {
            var anim = cockpit.GetComponent<Animator>();
            if (anim == null) anim = cockpit.AddComponent<Animator>();
            var ctrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(MechCockpitControllerPath);
            if (ctrl != null) anim.runtimeAnimatorController = ctrl;
            else Debug.LogWarning("[MoveenEmerald] Missing " + MechCockpitControllerPath + "; cockpit lid will not open");
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }

        static void SetupMechAnimator(GameObject mech)
        {
            var anim = mech.GetComponent<Animator>();
            if (anim == null) anim = mech.AddComponent<Animator>();
            var ctrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(MechControllerPath);
            if (ctrl != null) anim.runtimeAnimatorController = ctrl;
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            var body = mech.GetComponent<MechBody>();
            if (body == null) body = mech.AddComponent<MechBody>();
            body.animator = anim;
            if (mech.GetComponent<MechPose>() == null) mech.AddComponent<MechPose>();
        }

        static void Recolour(GameObject mech, Material roleMat)
        {
            if (roleMat == null) return;
            foreach (var r in mech.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                var changed = false;
                for (var i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null || mats[i].name != "A_Humanoids_Mat") continue;
                    mats[i] = roleMat;
                    changed = true;
                }
                if (changed) r.sharedMaterials = mats;
            }
        }

        static Transform FindDeep(Transform root, string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        /// <summary>Turns a copy of the Emerald AI guard into an enemy or companion with a mech body.</summary>
        static void ConfigureEmeraldUnit(GameObject go, string mechPrefabPath, MoveenUnit.UnitRole role, bool companion, Material bodyMat)
        {
            // Hide the box-art humanoid body; keep it (with its Animator) so Emerald AI animation
            // state changes keep working. The mech is the visible body.
            foreach (var mr in go.GetComponentsInChildren<MeshRenderer>(true)) mr.enabled = false;

            AddMechBody(go.transform, mechPrefabPath, bodyMat);

            // The attack range stays at the guard values (attack 1.8 m, stop 1.5 m): the guard's
            // GuardMeleeAbility only damages targets within 2 m.
            var agent = go.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                agent.radius = RobotRadius;
                agent.height = RobotHeight;
                agent.stoppingDistance = 1.5f;
                // The level NavMesh is baked for the "Mech" agent type (radius 1.0, height 5.5,
                // climb 0.5, slope 45). An agent only walks on NavMesh data of its own agent type.
                agent.agentTypeID = EnsureMechAgentType();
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

            // The companion and enemy mechs are parkable mechs too: MechPilotable on the unit root
            // crouches the mech, opens the cockpit lid, slides the ladder out and suspends the
            // Emerald AI brain while the mech is parked or a pilot drives it.
            MakeParkable(go);
        }

        /// <summary>Makes a mech root pilotable: MechPilotable, a CharacterController (off until a
        /// pilot drives the mech) and the parked footprint BoxCollider (a bit shallower than the
        /// walk capsule so the foot of the ladder and the dismounting bot stand outside it).</summary>
        static void MakeParkable(GameObject go)
        {
            if (go.GetComponent<CharacterController>() == null)
            {
                var cc = go.AddComponent<CharacterController>();
                cc.height = RobotHeight;
                cc.radius = RobotRadius;
                cc.center = new Vector3(0f, RobotHeight * 0.5f, 0f);
                cc.stepOffset = 0.5f;
                cc.slopeLimit = 50f;
                cc.skinWidth = 0.1f;
                cc.enabled = false;
            }
            var box = go.GetComponent<BoxCollider>();
            if (box == null) box = go.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, RobotHeight * 0.5f, 0f);
            box.size = new Vector3(RobotRadius * 2f - 0.2f, RobotHeight, 2f);
            if (go.GetComponent<MechPilotable>() == null) go.AddComponent<MechPilotable>();
        }

        /// <summary>Builds the player's parkable mech: Mech_Lvl1 body (MechPose, MechBody, cockpit lid),
        /// MechPilotable, a disabled CharacterController and a BoxCollider for the parked state.</summary>
        static GameObject BuildPlayerMech(Scene scene, Material bodyMat)
        {
            var go = new GameObject("Moveen Player");
            SceneManager.MoveGameObjectToScene(go, scene);
            // Mech layer (13): Emerald AI's detection mask is Default | Character, so the AI never
            // takes the mech for a damageable target (it logs a warning for a faction-less Default
            // target and throws when a target has no health). Layer 13 still collides with the
            // player bot (Default) and the ground, walls and other units.
            go.layer = Layers.Mech;

            MakeParkable(go);
            AddMechBody(go.transform, BaseMech1Path, bodyMat);

            // The Player faction is kept on the mech as well, to match the player's side.
            var faction = go.GetComponent("FactionExtension");
            if (faction == null) faction = AddEmeraldComponent(go, "EmeraldAI.FactionExtension", null);
            if (faction != null)
            {
                var fso = new SerializedObject(faction);
                SetProp(fso, "CurrentFaction", PlayerFaction);
                fso.ApplyModifiedPropertiesWithoutUndo();
            }

            return go;
        }

        /// <summary>Builds the player's basic bot prefab: Sci-Fi Robots Bundle bot body, CharacterController,
        /// PilotController, Emerald player bridge, Player faction, MoveenUnit role Player.</summary>
        static GameObject BuildPlayerBot(Scene scene)
        {
            var botPath = BotDir + PlayerBotName + ".prefab";
            var botPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(botPath);
            if (botPrefab == null)
            {
                Debug.LogError("[MoveenEmerald] Missing basic bot " + botPath + " (Sci-Fi Robots Bundle)");
                return null;
            }
            var go = new GameObject("Player Bot");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.tag = "Player";
            go.layer = 0; // Default layer, the layer the Emerald AI detection mask expects the player on

            var cc = go.AddComponent<CharacterController>();
            cc.height = PlayerBotHeight;
            cc.radius = PlayerBotRadius;
            cc.center = new Vector3(0f, PlayerBotHeight * 0.5f, 0f);
            cc.stepOffset = 0.4f;
            cc.slopeLimit = 50f;
            cc.skinWidth = 0.05f;

            var body = (GameObject)PrefabUtility.InstantiatePrefab(botPrefab, scene);
            body.name = "Bot Body";
            body.transform.SetParent(go.transform, false);
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = Quaternion.identity;
            body.transform.localScale = Vector3.one * BotScale;
            foreach (var t in body.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 0;
            body.AddComponent<BasicBotIdle>();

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
            go.AddComponent<PilotController>();
            return go;
        }

        /// <summary>Adds the assembled mech prefab as the visible body, recoloured for the role.</summary>
        static GameObject AddMechBody(Transform parent, string mechPrefabPath, Material bodyMat)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(mechPrefabPath);
            if (prefab == null)
            {
                Debug.LogError("[MoveenEmerald] Missing mech prefab " + mechPrefabPath);
                return null;
            }
            // Instantiate into the same scene as the parent (the temp build scene), not the open
            // scene: an instance created in the open MoveenSquad scene can lose its Animator
            // controller when the unit prefab is saved over the old one.
            var robot = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent.gameObject.scene);
            robot.name = "Mech Body";
            robot.transform.SetParent(parent, false);
            robot.transform.localPosition = Vector3.zero;
            robot.transform.localRotation = Quaternion.identity;
            robot.transform.localScale = Vector3.one;
            foreach (var t in robot.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = parent.gameObject.layer;
            Recolour(robot, bodyMat);
            var anim = robot.GetComponent<Animator>();
            if (anim != null)
            {
                var ctrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(MechControllerPath);
                if (ctrl != null) anim.runtimeAnimatorController = ctrl;
                anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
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

        /// <summary>Builds the MoveenSquad test scene: one player, one companion, one enemy, yard bots and the self-test.</summary>
        public static void BuildScene()
        {
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            var playerBotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerBotPrefabPath);
            var companionPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CompanionPrefabPath);
            var enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
            if (playerPrefab == null || playerBotPrefab == null || companionPrefab == null || enemyPrefab == null)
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

            // The player's basic bot stands on the ground. Three mechs are parked around it (the
            // player's, the companion's and the enemy's), each crouched with the cockpit open and
            // the ladder out; the bot starts out of boarding range, so it must walk to one.
            var playerBot = (GameObject)PrefabUtility.InstantiatePrefab(playerBotPrefab);
            playerBot.transform.position = new Vector3(0f, 0.15f, -12f);
            playerBot.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            var pilot = playerBot.GetComponent<PilotController>();
            if (pilot != null) pilot.cameraTransform = camGo.transform;

            var playerMech = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            playerMech.transform.position = new Vector3(5.5f, 0f, -11f);
            playerMech.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            var companion = (GameObject)PrefabUtility.InstantiatePrefab(companionPrefab);
            companion.transform.position = new Vector3(-5f, 0.1f, -16f);
            companion.transform.rotation = Quaternion.Euler(0f, 20f, 0f);
            var companionUnit = companion.GetComponent<MoveenUnit>();
            if (companionUnit != null) companionUnit.leader = playerBot.transform;

            var enemy = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
            enemy.transform.position = new Vector3(18f, 0.1f, -4f);
            enemy.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            SetWaypoints(enemy, new[] { new Vector3(18f, 0.5f, -4f), new Vector3(18f, 0.5f, 8f) });

            // The level's NavMesh: baked here into an asset and loaded by the NavMeshSurface at
            // scene start, so the scene works without the self-test.
            BuildSquadNavMesh(scene);

            BuildYardBots(scene);

            var testGo = new GameObject("Squad SelfTest");
            var testType = FindType("MoveenSquadSelfTest");
            if (testType != null) testGo.AddComponent(testType);
            else Debug.LogWarning("[MoveenEmerald] MoveenSquadSelfTest type not found");

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("[MoveenEmerald] SQUAD SCENE BUILT " + ScenePath);
        }

        // ----- level NavMesh -----

        public const string NavMeshAssetPath = "Assets/Scenes/MoveenSquad_NavMesh.asset";
        public const string MechAgentTypeName = "Mech";
        const int MechAgentTypeID = 1790000001;
        static readonly Vector3 NavMeshBoundsCenter = Vector3.zero;
        static readonly Vector3 NavMeshBoundsSize = new Vector3(60f, 20f, 60f);

        static int NavMeshLayerMask { get { return (1 << Layers.Ground) | (1 << Layers.Wall) | (1 << Layers.Cover) | (1 << Layers.Door); } }

        // The project's NavMesh agent types: returns the id of the "Mech" agent type (radius 1.0,
        // height 5.5, climb 0.5, slope 45), sized for the 5.8 m mechs, and adds it to the project's
        // NavMesh settings (ProjectSettings/NavMeshAreas.asset) on first use. Other agent types
        // stay as they are.
        static int EnsureMechAgentType()
        {
            var objs = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset");
            if (objs == null || objs.Length == 0) return 0;
            var so = new SerializedObject(objs[0]);
            var names = so.FindProperty("m_SettingNames");
            var settings = so.FindProperty("m_Settings");
            if (names == null || settings == null) return 0;
            for (var i = 0; i < names.arraySize; i++)
            {
                if (names.GetArrayElementAtIndex(i).stringValue != MechAgentTypeName || i >= settings.arraySize) continue;
                return settings.GetArrayElementAtIndex(i).FindPropertyRelative("agentTypeID").intValue;
            }
            var idx = names.arraySize;
            names.arraySize = idx + 1;
            names.GetArrayElementAtIndex(idx).stringValue = MechAgentTypeName;
            settings.arraySize = idx + 1;
            var s = settings.GetArrayElementAtIndex(idx);
            var id = s.FindPropertyRelative("agentTypeID"); if (id != null) id.intValue = MechAgentTypeID;
            var radius = s.FindPropertyRelative("agentRadius"); if (radius != null) radius.floatValue = 1.0f;
            var height = s.FindPropertyRelative("agentHeight"); if (height != null) height.floatValue = 5.5f;
            var slope = s.FindPropertyRelative("agentSlope"); if (slope != null) slope.floatValue = 45f;
            var climb = s.FindPropertyRelative("agentClimb"); if (climb != null) climb.floatValue = 0.5f;
            var drop = s.FindPropertyRelative("ledgeDropHeight"); if (drop != null) drop.floatValue = 0f;
            var jump = s.FindPropertyRelative("maxJumpAcrossDistance"); if (jump != null) jump.floatValue = 0f;
            var minArea = s.FindPropertyRelative("minRegionArea"); if (minArea != null) minArea.floatValue = 2f;
            var cell = s.FindPropertyRelative("cellSize"); if (cell != null) cell.floatValue = 0.16666667f;
            var tile = s.FindPropertyRelative("tileSize"); if (tile != null) tile.intValue = 256;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(objs[0]);
            AssetDatabase.SaveAssets();
            Debug.Log("[MoveenEmerald] NavMesh agent type added: " + MechAgentTypeName + " (id " + MechAgentTypeID + ", radius 1.0, height 5.5)");
            return MechAgentTypeID;
        }

        // Bakes the yard into the NavMesh asset and puts a NavMeshSurface on a "Nav Mesh" object
        // in the scene so the level itself carries its NavMesh.
        static void BuildSquadNavMesh(Scene scene)
        {
            var go = new GameObject("Nav Mesh");
            SceneManager.MoveGameObjectToScene(go, scene);
            var surface = go.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Volume;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = NavMeshLayerMask;
            surface.center = NavMeshBoundsCenter;
            surface.size = NavMeshBoundsSize;
            surface.agentTypeID = EnsureMechAgentType();
            surface.BuildNavMesh();
            var data = surface.navMeshData;
            if (data == null)
            {
                Debug.LogError("[MoveenEmerald] NavMesh bake failed (" + NavMeshAssetPath + ")");
                return;
            }
            if (AssetDatabase.LoadAssetAtPath<NavMeshData>(NavMeshAssetPath) != null) AssetDatabase.DeleteAsset(NavMeshAssetPath);
            AssetDatabase.CreateAsset(data, NavMeshAssetPath);
            surface.navMeshData = AssetDatabase.LoadAssetAtPath<NavMeshData>(NavMeshAssetPath);
            EditorUtility.SetDirty(surface);
            EditorUtility.SetDirty(go);
            var tri = NavMesh.CalculateTriangulation();
            Debug.Log("[MoveenEmerald] NavMesh baked: " + NavMeshAssetPath + " (vertices=" + (tri.vertices != null ? tri.vertices.Length : 0) + ", agentType=" + MechAgentTypeName + ")");
        }

        // The other three Sci-Fi Robots Bundle bots: idle "Yard Bots" on the right side of the arena.
        static void BuildYardBots(Scene scene)
        {
            var root = new GameObject("Yard Bots");
            SceneManager.MoveGameObjectToScene(root, scene);
            var lookAt = new Vector3(-4f, 0f, -14f);
            for (var i = 0; i < BotNames.Length && i < BotSpots.Length; i++)
            {
                if (BotNames[i] == PlayerBotName) continue;
                var path = BotDir + BotNames[i] + ".prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null)
                {
                    Debug.LogWarning("[MoveenEmerald] Missing basic bot " + path + " (Sci-Fi Robots Bundle)");
                    continue;
                }
                var bot = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                bot.name = "Yard Bot " + BotNames[i];
                bot.transform.SetParent(root.transform, false);
                bot.transform.position = BotSpots[i];
                var dir = lookAt - BotSpots[i];
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.01f) bot.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
                bot.transform.localScale = Vector3.one * BotScale;
                var idle = bot.AddComponent<BasicBotIdle>();
                idle.phase = i * 1.7f;
            }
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
