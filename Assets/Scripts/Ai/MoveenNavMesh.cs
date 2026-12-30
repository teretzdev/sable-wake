// Runtime NavMesh fallback for the MoveenSquad demo scene, 30 Dec 2026.
// The level carries its own NavMesh (a NavMeshSurface on the "Nav Mesh" object, baked into
// Assets/Scenes/MoveenSquad_NavMesh.asset by Breachline/Build Moveen Squad Scene). This component
// is the fallback for a scene that has no NavMesh at all: it builds one over the Ground, Wall,
// Cover and Door layers in Awake (execution order -1000, so before any NavMeshAgent on the
// Emerald AI units starts). MoveenSquadSelfTest calls MoveenNavMesh.Ensure() as the fallback.

using System.Collections.Generic;
using Breachline.World;
using UnityEngine;
using UnityEngine.AI;

namespace Breachline.Ai
{
    [DefaultExecutionOrder(-1000)]
    public class MoveenNavMesh : MonoBehaviour
    {
        public Bounds bounds = new Bounds(Vector3.zero, new Vector3(60f, 20f, 60f));
        /// <summary>The "Mech" NavMesh agent type the mechs use (MoveenEmeraldBuilder.EnsureMechAgentType).</summary>
        public int agentTypeID = 1790000001;
        public float agentRadius = 1.0f;
        public float agentHeight = 5.5f;
        public float agentClimb = 0.5f;
        public float agentSlope = 45f;

        NavMeshDataInstance instance;

        void Awake()
        {
            if (HasNavMesh()) return;
            Build();
        }

        void OnDestroy()
        {
            if (instance.valid) instance.Remove();
        }

        /// <summary>True when some NavMesh data is already loaded.</summary>
        public static bool HasNavMesh()
        {
            var tri = NavMesh.CalculateTriangulation();
            return tri.vertices != null && tri.vertices.Length > 0;
        }

        /// <summary>Builds the NavMesh unless one already exists. Returns true when a NavMesh is ready.</summary>
        public static bool Ensure()
        {
            if (HasNavMesh()) return true;
            // No NavMesh in the level: add a bootstrap object (its Awake runs Build right away).
            var go = new GameObject("Nav Mesh Bootstrap");
            var boot = go.AddComponent<MoveenNavMesh>();
            return boot != null && HasNavMesh();
        }

        bool Build()
        {
            var mask = (1 << Layers.Ground) | (1 << Layers.Wall) | (1 << Layers.Cover) | (1 << Layers.Door);
            var sources = new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(bounds, mask, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), sources);
            var settings = NavMesh.GetSettingsByID(agentTypeID);
            if (settings.agentRadius <= 0f) settings = NavMesh.GetSettingsByID(0);
            settings.agentRadius = agentRadius;
            settings.agentHeight = agentHeight;
            settings.agentClimb = agentClimb;
            settings.agentSlope = agentSlope;
            var data = NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
            if (data == null)
            {
                Debug.LogError("[MoveenNavMesh] NavMesh build failed (sources=" + sources.Count + ")");
                return false;
            }
            instance = NavMesh.AddNavMeshData(data);
            Debug.Log("[MoveenNavMesh] NavMesh built (fallback): sources=" + sources.Count + " radius=" + agentRadius + " height=" + agentHeight);
            return instance.valid;
        }
    }
}
