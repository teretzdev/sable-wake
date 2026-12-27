// Raid map layout builder (T23). Builds the floor, outer walls, room spot pads, exfil candidate
// pads and fixed enemies of any RaidMapDef from code with WorldBuild (mesh and collider in one
// call). Mecha Depot keeps its hand-tuned scene in Assets/Editor/RaidSceneBuilder.cs; the other
// six maps use this builder so all seven share one data path.
// NOTE: this is a new helper file beside the four files owned by T22/T23 (RaidMaps.cs,
// Weapon.cs, RaidAi.cs, Assets/Editor/RaidMapSelfTest.cs).

using System.Collections.Generic;
using Breachline.Rules;
using Breachline.World;
using UnityEngine;

namespace Breachline.Raid
{
    public static class RaidMapLayout
    {
        public const float WallHeight = 5f;
        public const float SpotPadSize = 6f;
        public const float ExfilPadSize = 6f;

        public class Layout
        {
            public GameObject root;
            public MapSpot[] spots;
            public Transform[] spotPads;
            public Transform[] exfilPads;
            public Transform[] enemies;
        }

        /// <summary>Build floor, four outer walls, one flat pad per candidate spot, three exfil candidate pads.</summary>
        public static Layout Build(RaidMapDef map, Material floorMat, Material wallMat, Material spotMat, Material exfilMat)
        {
            var layout = new Layout();
            if (map == null) return layout;

            var root = new GameObject("RaidMap_" + map.key);
            layout.root = root;
            Transform t = root.transform;
            float hw = map.floorWidth * 0.5f;
            float hd = map.floorDepth * 0.5f;

            WorldBuild.Box(t, "Ground", new Vector3(0f, -0.1f, 0f),
                new Vector3(map.floorWidth, 0.2f, map.floorDepth), 0f, floorMat, Layers.Ground);
            WorldBuild.Box(t, "Wall North", new Vector3(0f, WallHeight * 0.5f, hd + 0.5f),
                new Vector3(map.floorWidth + 2f, WallHeight, 1f), 0f, wallMat, Layers.Wall);
            WorldBuild.Box(t, "Wall South", new Vector3(0f, WallHeight * 0.5f, -(hd + 0.5f)),
                new Vector3(map.floorWidth + 2f, WallHeight, 1f), 0f, wallMat, Layers.Wall);
            WorldBuild.Box(t, "Wall East", new Vector3(hw + 0.5f, WallHeight * 0.5f, 0f),
                new Vector3(1f, WallHeight, map.floorDepth + 2f), 0f, wallMat, Layers.Wall);
            WorldBuild.Box(t, "Wall West", new Vector3(-(hw + 0.5f), WallHeight * 0.5f, 0f),
                new Vector3(1f, WallHeight, map.floorDepth + 2f), 0f, wallMat, Layers.Wall);

            MapSpot[] spots = RaidMaps.Spots(map);
            layout.spots = spots;
            layout.spotPads = new Transform[spots.Length];
            for (int i = 0; i < spots.Length; i++)
            {
                GameObject pad = WorldBuild.Box(t, "Spot_" + i.ToString("00"),
                    new Vector3((float)spots[i].x, 0.03f, (float)spots[i].z),
                    new Vector3(SpotPadSize, 0.06f, SpotPadSize), 0f, spotMat, Layers.Interact, true, true);
                layout.spotPads[i] = pad.transform;
            }

            // Three exfil candidate spots: standard in the middle, quiet in the far corner,
            // hot on the other far corner. The mission roll picks their types at raid start (T21).
            layout.exfilPads = new Transform[3];
            Vector3[] exfil =
            {
                new Vector3(0f, 0.03f, 0f),
                new Vector3(hw - 4f, 0.03f, hd - 4f),
                new Vector3(-(hw - 4f), 0.03f, -(hd - 4f)),
            };
            string[] names = { "Exfil_Standard", "Exfil_Quiet", "Exfil_Hot" };
            for (int i = 0; i < 3; i++)
            {
                GameObject pad = WorldBuild.Box(t, names[i], exfil[i],
                    new Vector3(ExfilPadSize, 0.06f, ExfilPadSize), 0f, exfilMat, Layers.Interact, true, true);
                layout.exfilPads[i] = pad.transform;
            }
            return layout;
        }

        /// <summary>
        /// Spawn the fixed enemies of a map as box enemies on RaidEnemy. The Dungeon boss is not
        /// spawned here: it spawns in the primary vault room when the door opens (T21).
        /// </summary>
        public static Transform[] BuildEnemies(RaidMapDef map, Transform root, Transform playerTarget, Material enemyMat, Material turretMat)
        {
            var list = new List<Transform>();
            if (map == null) return list.ToArray();
            List<RaidSpawn> spawns = RaidMaps.EnemySpawns(map);
            for (int i = 0; i < spawns.Count; i++)
            {
                RaidSpawn s = spawns[i];
                bool turret = s.kind == EnemyKind.Turret;
                var go = new GameObject("Enemy_" + s.kind + "_" + i.ToString("00"));
                if (root != null) go.transform.SetParent(root, false);
                go.transform.position = new Vector3((float)s.x, turret ? 1.5f : 0.9f, (float)s.z);
                Material mat = turret ? turretMat : enemyMat;
                WorldBuild.Box(go.transform, "Body", Vector3.zero,
                    turret ? new Vector3(1.5f, 1.5f, 1.5f) : new Vector3(0.8f, 1.8f, 0.8f),
                    0f, mat, Layers.Character, false);
                var enemy = go.AddComponent<RaidEnemy>();
                enemy.Setup(s.kind, playerTarget);
                list.Add(go.transform);
            }
            return list.ToArray();
        }
    }
}
