// Raid scene bootstrap for the Mecha Depot map (T20).
// Bakes the NavMesh at runtime from the built-in AI module (no extra package): Ground, Wall,
// Cover and Door colliders only, per AGENTS.md. Holds the scene links the raid loop (T21) and
// enemy spawner (T22) need: player drop, 12 room bays, 3 exfil pads and 12 raider spawn anchors.
// The scene itself comes from Assets/Editor/RaidSceneBuilder.cs.

using System.Collections.Generic;
using Breachline.World;
using UnityEngine;
using UnityEngine.AI;

namespace Breachline.Raid
{
    public class RaidBootstrap : MonoBehaviour
    {
        // NavMesh bake mask: Ground, Wall, Cover and Door only (AGENTS.md).
        public const int BakeMask = (1 << Layers.Ground) | (1 << Layers.Wall) | (1 << Layers.Cover) | (1 << Layers.Door);
        public const float FloorHalf = 45f;      // 90 x 90 m floor
        public const float BakeHeight = 12f;

        public Transform playerDrop;
        // RaidMaps key for the map trait: "mecha-depot" (this scene) or "goblin-town"
        // (low-risk exfil times; 2 side rooms are trader stalls).
        public string mapKey = "mecha-depot";
        public Transform[] roomBays = new Transform[0];       // 12 candidate spot bays, each with 5 skins
        public Transform[] exfilPads = new Transform[0];      // Standard, Quiet, Hot
        public Transform[] spawnAnchors = new Transform[0];   // 12 raider spawn points on the outer corridor

        NavMeshDataInstance navInstance;
        NavMeshData navData;

        public bool NavMeshReady => navInstance.valid;

        void Awake()
        {
            WorldPhysics.Setup();
        }

        void Start()
        {
            BakeNavMesh();
        }

        void OnDestroy()
        {
            if (navInstance.valid) NavMesh.RemoveNavMeshData(navInstance);
            if (navData != null) Destroy(navData);
        }

        /// <summary>Collects the scene colliders on the four bake layers and bakes the NavMesh at runtime.</summary>
        public bool BakeNavMesh()
        {
            var bounds = new Bounds(Vector3.zero, new Vector3(FloorHalf * 2f, BakeHeight, FloorHalf * 2f));
            var sources = new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(bounds, BakeMask, NavMeshCollectGeometry.PhysicsColliders, 0,
                new List<NavMeshBuildMarkup>(), sources);

            NavMeshBuildSettings settings = NavMesh.GetSettingsByID(0);
            settings.agentRadius = 0.4f;
            settings.agentHeight = 1.8f;
            settings.agentClimb = 0.4f;
            settings.agentSlope = 45f;

            NavMeshData data = NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
            if (data == null)
            {
                Debug.LogError("[Breachline] RAID NAVMESH BAKE FAILED sources=" + sources.Count);
                return false;
            }
            if (navInstance.valid) NavMesh.RemoveNavMeshData(navInstance);
            if (navData != null) Destroy(navData);

            navData = data;
            navInstance = NavMesh.AddNavMeshData(data);
            Debug.Log("[Breachline] RAID NAVMESH BAKED sources=" + sources.Count);
            return navInstance.valid;
        }
    }
}
