// Repeatable editor check for the Junkyard layout (sable-map-layout, row 39/40 of the decisions log).
// Opens the built Junkyard scene and tests the real colliders with the player capsule:
//   - the 5 gap cover walls and 6 pad cover blocks exist and are solid
//   - each gap between pads has a capsule passable opening of at least 8 m
//   - every one of the 48 junk nodes has a reachable standing cell within salvage reach
//   - the gate -> section 6 route and the exit truck reach zone are reachable by a capsule grid path
// Run headless:
//   NODE_OPTIONS= unity run . -- -nographics \
//     -executeMethod Breachline.EditorTools.JunkyardLayoutSelfTest.Run -logFile Temp/junkyard-layout.log
// Prints JUNKYARD LAYOUT ALL PASS and exits 0 when every check passes. Exits 1 on a failure.

using System;
using System.Collections.Generic;
using System.IO;
using Breachline.Junkyard;
using Breachline.Rules;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class JunkyardLayoutSelfTest
    {
        // Player capsule values match JunkyardLayout and the play-mode walk (root rests at y = 0.08).
        const float CapsuleRadius = JunkyardLayout.PlayerRadius;
        const float CapsuleHeight = JunkyardLayout.PlayerHeight;
        const float RootY = 0.08f;
        const float Cell = 0.5f;
        const float MinGapPassage = 8f; // sable-map-layout: keep 3 m clear at doors, 8 m through gap walls
        const float MaxRouteMetres = 200f; // gate -> section 6 path with cover weave (measured 161.8 m)

        static readonly int SolidMask = (1 << Layers.Wall) | (1 << Layers.Cover) | (1 << Layers.Door) | (1 << Layers.Mech);
        static int failed;

        static void Check(string name, bool cond, string extra = "")
        {
            if (cond) Debug.Log("PASS " + name + (extra.Length > 0 ? " " + extra : ""));
            else { failed++; Debug.LogError("FAIL " + name + (extra.Length > 0 ? " " + extra : "")); }
        }

        /// <summary>True when the player capsule at (x, z) overlaps a solid collider.</summary>
        static bool Blocked(float x, float z)
        {
            Vector3 p1 = new Vector3(x, RootY + CapsuleRadius, z);
            Vector3 p2 = new Vector3(x, RootY + CapsuleHeight - CapsuleRadius, z);
            return Physics.CheckCapsule(p1, p2, CapsuleRadius, SolidMask, QueryTriggerInteraction.Ignore);
        }

        public static void Run()
        {
            failed = 0;
            try
            {
                if (!File.Exists(JunkyardSceneBuilder.ScenePath)) JunkyardSceneBuilder.Build();
                var scene = EditorSceneManager.OpenScene(JunkyardSceneBuilder.ScenePath, OpenSceneMode.Single);
                Check("scene: Junkyard.unity opened", scene.IsValid() && scene.rootCount > 0);
                Physics.SyncTransforms();

                CoverChecks();
                GapChecks();
                RouteAndNodeChecks();
            }
            catch (Exception e)
            {
                failed++;
                Debug.LogError("FAIL exception: " + e);
            }
            Debug.Log(failed == 0 ? "JUNKYARD LAYOUT ALL PASS" : failed + " JUNKYARD LAYOUT FAILED");
            EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        // ----- 1. Cover walls and pad blocks -----

        static void CoverChecks()
        {
            JunkyardCover[] cover = JunkyardLayout.BuildCover();
            int barriers = JunkyardRules.SectionCount - 1;
            bool objectsOk = cover.Length == barriers + JunkyardRules.SectionCount;
            bool solidOk = objectsOk;
            for (int i = 0; i < cover.Length && objectsOk; i++)
            {
                bool barrier = i < barriers;
                string name = barrier ? "Cover Barrier " + i : "Cover Block " + i;
                GameObject go = GameObject.Find(name);
                if (go == null) { objectsOk = false; break; }
                if (go.layer != Layers.Wall) objectsOk = false;
                BoxCollider col = go.GetComponent<BoxCollider>();
                if (col == null || col.isTrigger) objectsOk = false;
                if (go.transform.position != new Vector3(cover[i].x, cover[i].height * 0.5f, cover[i].z)) objectsOk = false;
                if (!Blocked(cover[i].x, cover[i].z)) solidOk = false;
            }
            Check("cover: 5 gap walls and 6 pad cover blocks exist on Wall with solid box colliders", objectsOk);
            Check("cover: every barrier and pad block overlaps the player capsule (solid)", solidOk);
        }

        // ----- 2. Gap openings -----

        /// <summary>Widest contiguous span along z at x where the player capsule is free.</summary>
        static float WidestGapRun(float x, out float runStart)
        {
            float bestStart = 0f, bestLen = 0f, start = 0f;
            bool inRun = false;
            const float step = 0.05f;
            float zMin = -JunkyardLayout.GroundHalfZ + 1.2f;
            float zMax = JunkyardLayout.GroundHalfZ - 1.2f;
            for (float z = zMin; z <= zMax + 1e-4f; z += step)
            {
                bool free = !Blocked(x, z);
                if (free && !inRun) { inRun = true; start = z; }
                if ((!free || z + step > zMax) && inRun)
                {
                    float len = z - start;
                    if (len > bestLen) { bestLen = len; bestStart = start; }
                    inRun = false;
                }
            }
            runStart = bestStart;
            return bestLen;
        }

        static void GapChecks()
        {
            JunkyardCover[] cover = JunkyardLayout.BuildCover();
            int barriers = JunkyardRules.SectionCount - 1;
            bool allWide = true;
            string widths = "";
            for (int i = 0; i < barriers; i++)
            {
                float x = cover[i].x;
                float start;
                float freeCentre = WidestGapRun(x, out start);
                float physical = freeCentre + CapsuleRadius * 2f;
                if (physical < MinGapPassage) allWide = false;
                float zMid = start + freeCentre * 0.5f;
                // The opening floor must also be free from the barrier side through to the yard wall side.
                bool throughFree = freeCentre > 0f && !Blocked(x - 3f, zMid) && !Blocked(x + 3f, zMid);
                if (!throughFree) allWide = false;
                widths += "gap" + i + "=" + physical.ToString("0.0") + "m ";
            }
            Check("gaps: every gap wall has a capsule passable opening of at least 8 m", allWide, widths.Trim());
        }

        // ----- 3. Node reach and the gate -> section 6 route -----

        static void RouteAndNodeChecks()
        {
            float x0 = JunkyardLayout.GroundMinX + 1.0f, x1 = JunkyardLayout.GroundMaxX - 1.0f;
            float z0 = -JunkyardLayout.GroundHalfZ + 1.6f, z1 = JunkyardLayout.GroundHalfZ - 1.6f;
            int nx = Mathf.FloorToInt((x1 - x0) / Cell) + 1;
            int nz = Mathf.FloorToInt((z1 - z0) / Cell) + 1;
            bool[,] free = new bool[nx, nz];
            for (int ix = 0; ix < nx; ix++)
                for (int iz = 0; iz < nz; iz++)
                    free[ix, iz] = !Blocked(x0 + ix * Cell, z0 + iz * Cell);

            int sx = Mathf.Clamp(Mathf.RoundToInt((JunkyardLayout.SpawnX - x0) / Cell), 0, nx - 1);
            int sz = Mathf.Clamp(Mathf.RoundToInt((JunkyardLayout.SpawnZ - z0) / Cell), 0, nz - 1);
            Check("route: spawn cell (0, 0) is free for the player capsule", free[sx, sz]);

            var queue = new Queue<int>();
            var prev = new int[nx, nz];
            for (int ix = 0; ix < nx; ix++) for (int iz = 0; iz < nz; iz++) prev[ix, iz] = -1;
            prev[sx, sz] = sx * 10000 + sz;
            queue.Enqueue(sx * 10000 + sz);
            int[] qdx = { 1, -1, 0, 0 };
            int[] qdz = { 0, 0, 1, -1 };
            int reach = 0;
            while (queue.Count > 0)
            {
                int cur = queue.Dequeue();
                reach++;
                int cx = cur / 10000, cz = cur % 10000;
                for (int k = 0; k < 4; k++)
                {
                    int ax = cx + qdx[k], az = cz + qdz[k];
                    if (ax < 0 || ax >= nx || az < 0 || az >= nz) continue;
                    if (!free[ax, az] || prev[ax, az] != -1) continue;
                    prev[ax, az] = cur;
                    queue.Enqueue(ax * 10000 + az);
                }
            }
            Debug.Log("[JunkyardLayoutSelfTest] grid " + nx + "x" + nz + " cells, reachable from spawn " + reach);

            // All 48 junk nodes: a reachable standing cell within salvage reach.
            JunkNodeState[] nodes = JunkyardLayout.BuildNodes();
            bool nodesOk = nodes.Length == JunkyardRules.TotalNodes;
            float worstNode = 0f;
            string blockedNodes = "";
            for (int i = 0; i < nodes.Length; i++)
            {
                float best = NearestReachable(prev, x0, z0, nx, nz, nodes[i].x, nodes[i].z);
                if (best > JunkyardLayout.NodeReach) { nodesOk = false; blockedNodes += nodes[i].index + " "; }
                if (best > worstNode) worstNode = best;
            }
            Check("nodes: all 48 nodes have a reachable standing cell within 2.5 m salvage reach",
                nodesOk, "worst=" + worstNode.ToString("0.00") + "m" + (blockedNodes.Length > 0 ? " blocked=" + blockedNodes.Trim() : ""));

            // Gate -> section 6 (wreck pad centre). Path length in metres from the BFS parent chain.
            int tx = Mathf.Clamp(Mathf.RoundToInt((JunkyardLayout.SectionCenter(JunkyardRules.SectionCount) - x0) / Cell), 0, nx - 1);
            int tz = Mathf.Clamp(Mathf.RoundToInt((0f - z0) / Cell), 0, nz - 1);
            int bx = -1, bz = -1;
            float bestTarget = 999f;
            for (int ix = tx - 4; ix <= tx + 4; ix++)
                for (int iz = tz - 4; iz <= tz + 4; iz++)
                {
                    if (ix < 0 || ix >= nx || iz < 0 || iz >= nz || prev[ix, iz] == -1) continue;
                    float px = x0 + ix * Cell, pz = z0 + iz * Cell;
                    float d = (float)Math.Sqrt((px - 135f) * (px - 135f) + pz * pz);
                    if (d < bestTarget) { bestTarget = d; bx = ix; bz = iz; }
                }
            bool routeOk = bx >= 0;
            float routeMetres = 0f;
            if (routeOk)
            {
                int cur = bx * 10000 + bz;
                int steps = 0;
                while (steps++ < 100000)
                {
                    int cx = cur / 10000, cz = cur % 10000;
                    int pr = prev[cx, cz];
                    if (pr == cur) break;
                    cur = pr;
                }
                routeMetres = steps * Cell;
            }
            Check("route: gate -> section 6 wreck pad centre is reachable and fits the raid clock budget",
                routeOk && routeMetres <= MaxRouteMetres,
                routeOk ? "targetOff=" + bestTarget.ToString("0.00") + "m path=" + routeMetres.ToString("0.0") + "m timeAt5m/s=" + (routeMetres / 5f).ToString("0.0") + "s" : "no path");

            // Exit truck reach zone: a reachable standing cell at least within TruckReach of the truck.
            int ux = -1, uz = -1;
            float bestTruck = 999f;
            for (int ix = 0; ix < nx; ix++)
                for (int iz = 0; iz < nz; iz++)
                {
                    if (prev[ix, iz] == -1) continue;
                    float px = x0 + ix * Cell, pz = z0 + iz * Cell;
                    float d = (float)Math.Sqrt((px - JunkyardLayout.TruckX) * (px - JunkyardLayout.TruckX) + (pz - JunkyardLayout.TruckZ) * (pz - JunkyardLayout.TruckZ));
                    if (d <= JunkyardLayout.TruckReach && d < bestTruck) { bestTruck = d; ux = ix; uz = iz; }
                }
            Check("route: exit truck reach zone has a reachable standing cell",
                ux >= 0 && bestTruck <= JunkyardLayout.TruckReach,
                ux >= 0 ? "cell=" + (x0 + ux * Cell).ToString("0.0") + "," + (z0 + uz * Cell).ToString("0.0") + " distToTruck=" + bestTruck.ToString("0.00") + "m" : "none");

            // Truck cab trim: grounded, flush with the body rear face, not east of the body, and the
            // straight approach from the gate along z = 0 is free for the player capsule.
            GameObject body = GameObject.Find("Exit Truck");
            GameObject cab = GameObject.Find("Truck Cab");
            GameObject glass = GameObject.Find("Truck Cab Glass");
            bool truckOk = body != null && cab != null && glass != null;
            string truckInfo = "missing truck object";
            if (truckOk)
            {
                Bounds bb = body.GetComponent<BoxCollider>().bounds;
                Bounds cb = cab.GetComponent<BoxCollider>().bounds;
                Bounds gb = glass.GetComponent<BoxCollider>().bounds;
                bool grounded = Mathf.Abs(cb.min.y) < 0.02f;
                bool flushRear = Mathf.Abs(cb.max.x - bb.min.x) < 0.02f;
                bool insideZ = cb.min.z >= bb.min.z - 0.01f && cb.max.z <= bb.max.z + 0.01f;
                bool glassOnCab = Mathf.Abs(gb.max.x - cb.min.x) < 0.08f && gb.min.y >= cb.min.y && gb.max.y <= cb.max.y;
                truckOk = grounded && flushRear && insideZ && glassOnCab;
                truckInfo = "cabX=" + cb.min.x.ToString("0.00") + ".." + cb.max.x.ToString("0.00") + " cabY=" + cb.min.y.ToString("0.00") + ".." + cb.max.y.ToString("0.00") + " bodyX=" + bb.min.x.ToString("0.00") + ".." + bb.max.x.ToString("0.00");
            }
            Check("truck: cab rests on the ground flush with the body rear face; glass sits on the cab face", truckOk, truckInfo);

            bool approachFree = !Blocked(-2.5f, 0f) && !Blocked(-3.05f, 0f);
            float approachCell = NearestReachable(prev, x0, z0, nx, nz, -3.0f, 0f);
            bool approachInReach = Mathf.Abs(-3.0f - JunkyardLayout.TruckX) <= JunkyardLayout.TruckReach;
            Check("truck: straight approach along z = 0 is free for the capsule and inside the truck reach",
                approachFree && approachCell <= Cell && approachInReach,
                "reachCellOff=" + approachCell.ToString("0.00") + "m");
        }

        /// <summary>Distance from (x, z) to the nearest reachable grid cell (0.5 m grid, up to 4 m away).</summary>
        static float NearestReachable(int[,] prev, float x0, float z0, int nx, int nz, float x, float z)
        {
            float best = 999f;
            int cx = Mathf.RoundToInt((x - x0) / Cell);
            int cz = Mathf.RoundToInt((z - z0) / Cell);
            int r = Mathf.CeilToInt(4f / Cell);
            for (int ix = cx - r; ix <= cx + r; ix++)
                for (int iz = cz - r; iz <= cz + r; iz++)
                {
                    if (ix < 0 || ix >= nx || iz < 0 || iz >= nz) continue;
                    if (prev[ix, iz] == -1) continue;
                    float px = x0 + ix * Cell, pz = z0 + iz * Cell;
                    float d = (float)Math.Sqrt((px - x) * (px - x) + (pz - z) * (pz - z));
                    if (d < best) best = d;
                }
            return best;
        }
    }
}
