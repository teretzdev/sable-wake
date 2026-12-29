// Headless check for the Junkyard scene, run model and HUD (T12).
// Covers the Junkyard.md test checklist: 2.5 s F hold fills 2 slots and the node vanishes,
// 4 common nodes fill 8/8, 5th item gives «Bag full», exit truck hold 5 s pays out the rolled
// haul, crusher slam on section 1 ends the run, scavenger 10 HP/s and 3 pistol hits, step out
// at 3 s of the truck hold resets it, gate closes at 10:00, economy check ~340 scrap / ~0.8
// fuel per 4 common nodes, and no cheat keys. Also checks the scene built from code.
// Run: NODE_OPTIONS= unity run . -- -nographics \
//        -executeMethod Breachline.EditorTools.JunkyardSelfTest.Run -logFile Temp/junkyard-selftest.log
// Prints JUNKYARD ALL PASS and exits 0 when every check passes. Exits 1 on a failure.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Breachline.Junkyard;
using Breachline.Rules;
using Breachline.UI;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class JunkyardSelfTest
    {
        static int failed;

        static readonly JunkyardInput Idle = new JunkyardInput();
        static readonly JunkyardInput HoldF = new JunkyardInput { holdSalvage = true };
        static readonly JunkyardInput HoldExit = new JunkyardInput { holdExit = true };
        static readonly JunkyardInput HoldMount = new JunkyardInput { holdMount = true };
        static readonly JunkyardInput Shoot = new JunkyardInput { shoot = true };

        static void Check(string name, bool cond, string extra = "")
        {
            if (cond) Debug.Log("PASS " + name + (extra.Length > 0 ? " " + extra : ""));
            else { failed++; Debug.LogError("FAIL " + name + (extra.Length > 0 ? " " + extra : "")); }
        }

        static bool Near(double a, double b, double tol = 0.01) => Math.Abs(a - b) <= tol;

        static bool NearColor(Color a, Color b, double tol = 0.01)
        {
            return Near(a.r, b.r, tol) && Near(a.g, b.g, tol) && Near(a.b, b.b, tol);
        }

        static JunkyardInput Move(float x, float z) => new JunkyardInput { moveX = x, moveZ = z };

        static void Step(JunkyardModel m, JunkyardInput input, double seconds, double dt = 0.1)
        {
            int n = (int)Math.Round(seconds / dt);
            for (int i = 0; i < n; i++) m.Tick(dt, input);
        }

        /// <summary>Tick in 0.1 s steps until the run clock reaches targetTime or the run ends.</summary>
        static void RunUntil(JunkyardModel m, JunkyardInput input, double targetTime)
        {
            int guard = 0;
            while (!m.Ended && m.run.time < targetTime - 1e-6 && guard++ < 100000) m.Tick(0.1, input);
        }

        static Color Scaled(float[] rgb, float scale)
        {
            return new Color(rgb[0] * scale, rgb[1] * scale, rgb[2] * scale, 1f);
        }

        /// <summary>Walk to a node, hold F, and return true when the node is taken.</summary>
        static bool SalvageNode(JunkyardModel m, JunkNodeState node)
        {
            m.Warp(node.x, node.z + 1f);
            for (int i = 0; i < 40; i++)
            {
                m.Tick(0.1, HoldF);
                if (node.taken) return true;
                if (m.Ended || m.message == JunkyardRules.BagFullMessage) return false;
            }
            return false;
        }

        static int ScrapTotal(JunkyardModel m)
        {
            int scrap = 0;
            for (int i = 0; i < m.Nodes.Length; i++)
                if (m.Nodes[i].taken && m.Nodes[i].reward != null) scrap += m.Nodes[i].reward.scrap;
            return scrap;
        }

        static int FuelTotal(JunkyardModel m)
        {
            int fuel = 0;
            for (int i = 0; i < m.Nodes.Length; i++)
                if (m.Nodes[i].taken && m.Nodes[i].reward != null) fuel += m.Nodes[i].reward.fuelCells;
            return fuel;
        }

        static int KitTotal(JunkyardModel m)
        {
            int kits = 0;
            for (int i = 0; i < m.Nodes.Length; i++)
                if (m.Nodes[i].taken && m.Nodes[i].reward != null) kits += m.Nodes[i].reward.repairKits;
            return kits;
        }

        /// <summary>True when the haul equals the sum of all taken node rewards.</summary>
        static bool HaulMatchesNodes(JunkyardModel m)
        {
            int parts = 0;
            for (int i = 0; i < m.Nodes.Length; i++)
                if (m.Nodes[i].taken && m.Nodes[i].reward != null && m.Nodes[i].reward.kind == NodeRewardKind.Part) parts++;
            return m.haul.scrap == ScrapTotal(m) && m.haul.fuelCells == FuelTotal(m)
                && m.haul.repairKits == KitTotal(m) && m.haul.parts.Count == parts;
        }

        /// <summary>True when a node reward fits the table row for its section type.</summary>
        static bool RewardValid(JunkNodeState n)
        {
            if (n.reward == null) return false;
            NodeReward r = n.reward;
            JunkyardOutcome[] table = JunkyardRules.TableFor(n.type);
            for (int i = 0; i < table.Length; i++)
            {
                JunkyardOutcome o = table[i];
                if (o.kind != r.kind) continue;
                if (o.kind == NodeRewardKind.Scrap)
                {
                    if (r.scrap >= o.scrapMin && r.scrap <= o.scrapMax && r.fuelCells == 0 && r.repairKits == 0
                        && o.scrapMax >= o.scrapMin) return true;
                }
                else if (o.kind == NodeRewardKind.FuelCell)
                {
                    if (r.fuelCells == o.fuelCells && r.scrap == 0 && r.repairKits == 0) return true;
                }
                else if (o.kind == NodeRewardKind.RepairKit)
                {
                    if (r.repairKits == o.repairKits && r.scrap == 0 && r.fuelCells == 0) return true;
                }
                else if (o.kind == NodeRewardKind.Part)
                {
                    if (r.partTier != o.partTier || n.partId == null) return false;
                    if (!PartRules.TryParsePart(n.partId, out PartDef part)) return false;
                    return part.tier == o.partTier;
                }
            }
            return false;
        }

        public static void Run()
        {
            failed = 0;
            try
            {
                LayoutChecks();
                CoverMovementChecks();
                SalvageChecks();
                ScavengerChecks();
                CrusherChecks();
                TimerAndExitChecks();
                MountChecks();
                PayoutChecks();
                EconomyChecks();
                NoCheatKeyChecks();
                SceneChecks();
            }
            catch (Exception e)
            {
                failed++;
                Debug.LogError("FAIL exception: " + e);
            }
            Debug.Log(failed == 0 ? "JUNKYARD ALL PASS" : failed + " JUNKYARD FAILED");
            EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        // ----- Layout -----

        static void LayoutChecks()
        {
            double[] want = { 10, 35, 60, 85, 110, 135 };
            bool xsOk = JunkyardRules.SectionX.Length == 6;
            for (int i = 0; i < want.Length && xsOk; i++)
                if (!Near(JunkyardRules.SectionX[i], want[i]) || !Near(JunkyardLayout.SectionCenter(i + 1), want[i])) xsOk = false;
            Check("layout: 6 sections at x = 10, 35, 60, 85, 110, 135", xsOk);

            JunkNodeState[] nodes = JunkyardLayout.BuildNodes();
            var perSection = new int[7];
            var perType = new int[3];
            bool nodesOk = nodes.Length == 48 && JunkyardRules.TotalNodes == 48;
            for (int i = 0; i < nodes.Length && nodesOk; i++)
            {
                JunkNodeState n = nodes[i];
                int expectSection = i / JunkyardRules.NodesPerSection + 1;
                JunkyardSectionType expectType = JunkyardRules.SectionType(expectSection);
                int expectSlots = expectType == JunkyardSectionType.Wreck ? 4 : 2;
                if (n.index != i || n.section != expectSection || n.type != expectType || n.slots != expectSlots) nodesOk = false;
                if (!JunkyardLayout.OnPad(expectSection, n.x, n.z) || JunkyardLayout.SectionOf(n.x, n.z) != expectSection) nodesOk = false;
                if (n.taken || n.reward != null) nodesOk = false;
                if (n.section >= 1 && n.section <= 6) perSection[n.section]++;
                perType[(int)n.type]++;
            }
            bool countsOk = true;
            for (int s = 1; s <= 6; s++) if (perSection[s] != 8) countsOk = false;
            Check("layout: 48 junk nodes, 8 on each section pad", nodesOk && countsOk);
            Check("layout: 24 common (1-3), 16 deep (4-5), 8 wreck (6) nodes, 2 slots each and 4 for wreck",
                perType[0] == 24 && perType[1] == 16 && perType[2] == 8
                && JunkyardRules.SalvageSlotsFor(JunkyardSectionType.Common) == 2
                && JunkyardRules.SalvageSlotsFor(JunkyardSectionType.Deep) == 2
                && JunkyardRules.SalvageSlotsFor(JunkyardSectionType.Wreck) == 4);

            Check("layout: SectionOf finds pads 1, 2, 6 and 0 in the gaps and off the pads",
                JunkyardLayout.SectionOf(10f, 0f) == 1 && JunkyardLayout.SectionOf(35f, -11f) == 2
                && JunkyardLayout.SectionOf(135f, 11f) == 6 && JunkyardLayout.SectionOf(22.5f, 0f) == 0
                && JunkyardLayout.SectionOf(10f, 12.5f) == 0 && JunkyardLayout.SectionOf(-15f, 0f) == 0);

            ScavengerState[] sc = JunkyardLayout.BuildScavengers();
            var scPerSection = new int[7];
            bool scOk = sc.Length == 8;
            for (int i = 0; i < sc.Length && scOk; i++)
            {
                ScavengerState s = sc[i];
                if (s.index != i || s.section < 3 || s.section > 6 || !s.alive) scOk = false;
                if (s.health != JunkyardRules.ScavengerHealth || s.maxHealth != 60) scOk = false;
                if (!JunkyardLayout.OnPad(s.section, s.x, s.z)) scOk = false;
                if (s.section >= 1 && s.section <= 6) scPerSection[s.section]++;
            }
            Check("layout: 8 scavengers, 2 per section in sections 3-6, 60 HP, spawn on the pads",
                scOk && scPerSection[1] == 0 && scPerSection[2] == 0 && scPerSection[3] == 2
                && scPerSection[4] == 2 && scPerSection[5] == 2 && scPerSection[6] == 2);

            var m = new JunkyardModel(SaveRules.NewGame(), 11);
            Check("layout: player spawns by the gate, off the pads and away from the truck",
                Near(m.playerX, JunkyardLayout.SpawnX) && Near(m.playerZ, JunkyardLayout.SpawnZ)
                && JunkyardLayout.SectionOf(m.playerX, m.playerZ) == 0 && !m.NearTruck());
            m.Warp(-3f, 0f);
            bool nearTruck = m.NearTruck();
            m.Warp(1f, 0f);
            Check("layout: exit truck reach is 4 m (truck at x = -5)", nearTruck && !m.NearTruck()
                && Near(JunkyardLayout.TruckX, -5) && Near(JunkyardLayout.TruckReach, 4));

            // sable-map-layout: cover walls sit between pads, keep 2 m clear at every node,
            // leave a passage of at least 8 m beside each wall and keep lanes at 25 m or less.
            JunkyardCover[] cover = JunkyardLayout.BuildCover();
            bool coverOk = cover.Length == 11;
            float nearestNode = 999f;
            bool laneOk = true;
            for (int i = 0; i < cover.Length && coverOk; i++)
            {
                JunkyardCover c = cover[i];
                bool barrier = c.sizeZ > 10f;
                if (barrier)
                {
                    if (JunkyardLayout.SectionOf(c.x - c.sizeX * 0.5f, 0f) != 0 || JunkyardLayout.SectionOf(c.x + c.sizeX * 0.5f, 0f) != 0) coverOk = false;
                    float openWidth = JunkyardLayout.GroundHalfZ - (Math.Abs(c.z) + c.sizeZ * 0.5f);
                    if (openWidth < 8f) coverOk = false;
                }
                else if (JunkyardLayout.SectionOf(c.x, c.z) == 0) coverOk = false;
                for (int n = 0; n < nodes.Length; n++)
                {
                    float dx = (float)Math.Max(Math.Abs(nodes[n].x - c.x) - c.sizeX * 0.5f, 0);
                    float dz = (float)Math.Max(Math.Abs(nodes[n].z - c.z) - c.sizeZ * 0.5f, 0);
                    float d = (float)Math.Sqrt(dx * dx + dz * dz);
                    if (d < nearestNode) nearestNode = d;
                    if (d < 2f) coverOk = false;
                }
            }
            // Barriers sit in the pad gaps, so the free centre lane is the 9 m gap or the 16 m pad.
            for (int s = 1; s < JunkyardRules.SectionCount; s++)
            {
                float gap = JunkyardLayout.SectionCenter(s + 1) - JunkyardLayout.SectionCenter(s) - JunkyardLayout.PadHalfX * 2f;
                if (gap > 10f) laneOk = false;
            }
            Check("layout: 5 gap cover walls + 6 pad cover blocks, 2 m clear at nodes, >= 8 m passages, lanes <= 25 m",
                coverOk && nearestNode >= 2f && laneOk, "nearestNode=" + nearestNode.ToString("0.0"));

            Check("bag: base bag has 8 slots; the model takes a bag capacity (Backpack Rig later in T32)",
                m.bag.capacity == 8 && m.bag.used == 0 && new JunkyardModel(null, 12, 12).bag.capacity == 12);

            Check("clock text formats 10:00, 09:05, 00:59 and 00:00",
                JunkyardModel.ClockText(600) == "10:00" && JunkyardModel.ClockText(545) == "09:05"
                && JunkyardModel.ClockText(59) == "00:59" && JunkyardModel.ClockText(0) == "00:00");
        }

        // ----- Cover movement (sable-map-layout rows 39, 40, 43) -----

        static void CoverMovementChecks()
        {
            JunkyardCover[] cover = JunkyardLayout.BuildCover();
            bool allStop = true;
            string bad = "";
            for (int i = 0; i < cover.Length; i++)
            {
                JunkyardCover c = cover[i];
                bool barrier = c.sizeZ > 10f;
                var m = new JunkyardModel(SaveRules.NewGame(), 700 + i);
                float expectX, expectZ;
                if (barrier)
                {
                    // Walk west into the gap wall from the east side.
                    float startX = c.x + c.sizeX * 0.5f + JunkyardLayout.PlayerRadius + 0.6f;
                    m.Warp(startX, c.z);
                    Step(m, Move(-1f, 0f), 1.5, 0.01);
                    expectX = c.x + c.sizeX * 0.5f + JunkyardLayout.PlayerRadius;
                    expectZ = c.z;
                }
                else
                {
                    // Walk into the pad block from the yard side.
                    float side = c.z >= 0f ? 1f : -1f;
                    m.Warp(c.x, c.z + side * (c.sizeZ * 0.5f + JunkyardLayout.PlayerRadius + 0.6f));
                    Step(m, Move(0f, -side), 1.5, 0.01);
                    expectX = c.x;
                    expectZ = c.z + side * (c.sizeZ * 0.5f + JunkyardLayout.PlayerRadius);
                }
                if (!Near(m.playerX, expectX, 0.06) || !Near(m.playerZ, expectZ, 0.06) || m.BlockedAt(m.playerX, m.playerZ))
                {
                    allStop = false;
                    bad += i + "(" + m.playerX.ToString("0.00") + "," + m.playerZ.ToString("0.00") + ") ";
                }
            }
            Check("movement: all 5 gap walls and 6 pad blocks stop the player at their face (no pass through)",
                allStop, bad.Trim());

            // Straight walk along z = 0 stops at the first gap barrier face, it does not reach pad 2.
            var straight = new JunkyardModel(SaveRules.NewGame(), 721);
            straight.Warp(16f, 0f);
            Step(straight, Move(1f, 0f), 5.0, 0.01);
            Check("movement: straight lane along z = 0 is stopped by gap wall 0 at x = 21.5",
                Near(straight.playerX, 21.5, 0.06) && Near(straight.playerZ, 0f, 0.001)
                && !straight.BlockedAt(straight.playerX, straight.playerZ),
                "x=" + straight.playerX.ToString("0.00"));

            // The north opening of gap 0 (z = 20) lets the player walk through to pad 2.
            var open = new JunkyardModel(SaveRules.NewGame(), 722);
            open.Warp(16f, 20f);
            Step(open, Move(1f, 0f), 3.5, 0.01);
            Check("movement: gap 0 north opening lets the player walk from pad 1 to pad 2",
                open.playerX > 26f && Near(open.playerZ, 20f, 0.001)
                && !open.BlockedAt(open.playerX, open.playerZ),
                "x=" + open.playerX.ToString("0.00"));

            // Sliding: a diagonal step into a wall keeps the free axis moving along the wall face.
            var slide = new JunkyardModel(SaveRules.NewGame(), 723);
            slide.Warp(20f, 0f);
            Step(slide, Move(1f, -1f), 2.0, 0.01);
            Check("movement: diagonal step into gap wall 0 slides along the wall face",
                Near(slide.playerX, 21.5, 0.06) && slide.playerZ < -2.0f
                && !slide.BlockedAt(slide.playerX, slide.playerZ),
                "pos=" + slide.playerX.ToString("0.00") + "," + slide.playerZ.ToString("0.00"));
        }

        // ----- Checklist 1-3: salvage, bag full -----

        static void SalvageChecks()
        {
            // 1. Hold F on a node -> 2.5 s -> the node vanishes and 2 slots fill.
            var m = new JunkyardModel(SaveRules.NewGame(), 101);
            JunkNodeState n0 = m.Nodes[0];
            Check("salvage: node 0 is a Common node with 2 slots on the section 1 pad",
                n0.type == JunkyardSectionType.Common && n0.slots == 2 && n0.section == 1
                && JunkyardLayout.OnPad(1, n0.x, n0.z));
            m.Warp(n0.x, n0.z + 1f);
            Step(m, HoldF, 2.4);
            Check("salvage: 2.4 s of F keeps the node, bag still 0/8, hold still active",
                !n0.taken && m.bag.used == 0 && m.hold.active && m.hold.progress > 2.3 && m.hold.progress < 2.5);
            m.Tick(0.1, HoldF);
            Check("salvage: 2.5 s of F takes node 0 and fills 2 slots (bag 2/8)",
                n0.taken && m.bag.used == 2 && m.bag.capacity == 8 && !m.hold.active);
            Check("salvage: reward is from the Common table and matches the haul",
                RewardValid(n0) && n0.reward.kind == NodeRewardKind.Part == (n0.partId != null)
                && HaulMatchesNodes(m) && m.lastReward == n0.reward);
            Check("salvage: message names the reward", m.message.StartsWith("Salvaged ") && m.message.Length > 9, m.message);

            // Release F cancels.
            var rel = new JunkyardModel(SaveRules.NewGame(), 102);
            JunkNodeState rn = rel.Nodes[1];
            rel.Warp(rn.x, rn.z + 1f);
            Step(rel, HoldF, 1.0);
            bool started = rel.hold.active && rel.hold.progress > 0.9;
            rel.Tick(0.1, Idle);
            Check("salvage: release F at 1.0 s cancels with no pickup",
                started && !rel.hold.active && rel.hold.progress == 0 && !rn.taken && rel.bag.used == 0);

            // Move more than 0.5 m cancels.
            var mv = new JunkyardModel(SaveRules.NewGame(), 103);
            JunkNodeState mn = mv.Nodes[2];
            mv.Warp(mn.x, mn.z + 1f);
            Step(mv, HoldF, 1.0);
            mv.Warp(mn.x + 0.6f, mn.z + 1f);
            mv.Tick(0.1, HoldF);
            Check("salvage: move 0.6 m cancels the hold with no pickup",
                !mv.hold.active && !mn.taken && mv.bag.used == 0);

            // Move 0.3 m does not cancel (still under the 0.5 m limit).
            var ok = new JunkyardModel(SaveRules.NewGame(), 104);
            JunkNodeState on = ok.Nodes[3];
            ok.Warp(on.x, on.z + 1f);
            Step(ok, HoldF, 1.0);
            ok.Warp(on.x + 0.3f, on.z + 1f);
            Step(ok, HoldF, 1.5);
            Check("salvage: move 0.3 m does not cancel (node taken at 2.5 s)", on.taken && ok.bag.used == 2);

            // Holding F away from any node does nothing.
            var far = new JunkyardModel(SaveRules.NewGame(), 105);
            far.Warp(JunkyardLayout.SpawnX, JunkyardLayout.SpawnZ);
            Step(far, HoldF, 1.0);
            Check("salvage: holding F away from nodes does nothing", !far.hold.active && far.bag.used == 0);

            // 2. Take 4 common nodes -> 8/8 slots.
            var full = new JunkyardModel(SaveRules.NewGame(), 106);
            int taken = 0;
            bool valid = true;
            for (int i = 0; i < 4; i++)
            {
                JunkNodeState n = full.Nodes[i];
                if (SalvageNode(full, n)) taken++;
                if (n.taken && !RewardValid(n)) valid = false;
            }
            Check("checklist 2: 4 common nodes fill the bag 8/8", taken == 4 && full.bag.used == 8 && full.bag.Free == 0 && valid);
            Check("checklist 2: haul equals the 4 rolled rewards", HaulMatchesNodes(full), "scrap=" + full.haul.scrap
                + " fuel=" + full.haul.fuelCells + " parts=" + full.haul.parts.Count);

            // 3. Try a 5th item -> «Bag full», no pickup.
            JunkNodeState fifth = full.Nodes[4];
            int scrapBefore = full.haul.scrap, fuelBefore = full.haul.fuelCells, partsBefore = full.haul.parts.Count;
            bool gotFifth = SalvageNode(full, fifth);
            Check("checklist 3: 5th node gives «Bag full» and takes nothing",
                !gotFifth && !fifth.taken && fifth.reward == null && full.message == "Bag full"
                && full.bag.used == 8 && full.haul.scrap == scrapBefore && full.haul.fuelCells == fuelBefore
                && full.haul.parts.Count == partsBefore && !full.hold.active && full.hold.progress == 0,
                "message=" + full.message);

            // 3. Too few free slots: a wreck node needs 4, with only 2 free the bag is full.
            var few = new JunkyardModel(SaveRules.NewGame(), 109);
            for (int i = 0; i < 3; i++) SalvageNode(few, few.Nodes[i]);
            int fewScrap = few.haul.scrap, fewFuel = few.haul.fuelCells, fewParts = few.haul.parts.Count;
            JunkNodeState big = few.Nodes[40]; // wreck node, 4 slots
            bool bigTaken = SalvageNode(few, big);
            Check("checklist 3: wreck node needs 4 slots; with 2 free it gives «Bag full» and takes nothing",
                few.bag.used == 6 && big.slots == 4 && !bigTaken && !big.taken && big.reward == null
                && few.message == "Bag full" && !few.hold.active && few.hold.progress == 0
                && few.haul.scrap == fewScrap && few.haul.fuelCells == fewFuel && few.haul.parts.Count == fewParts);

            // Wreck node fills 4 slots; deep node fills 2.
            var wreck = new JunkyardModel(SaveRules.NewGame(), 107);
            JunkNodeState wn = wreck.Nodes[40];
            bool wreckOk = wn.type == JunkyardSectionType.Wreck && wn.slots == 4 && wn.section == 6
                && SalvageNode(wreck, wn) && wreck.bag.used == 4 && RewardValid(wn);
            Check("salvage: wreck node (section 6) fills 4 slots", wreckOk);

            var deep = new JunkyardModel(SaveRules.NewGame(), 108);
            JunkNodeState dn = deep.Nodes[24];
            bool deepOk = dn.type == JunkyardSectionType.Deep && dn.slots == 2 && dn.section == 4
                && SalvageNode(deep, dn) && deep.bag.used == 2 && RewardValid(dn);
            Check("salvage: deep node (section 4) fills 2 slots", deepOk);

            // Part reward ids: 5 kinds, weapon slots and the Phase A families (Machine Gun, Scatter Cannon).
            var rng = new Rng(777);
            var slotsSeen = new HashSet<PartSlot>();
            var familiesSeen = new HashSet<WeaponFamily>();
            bool partsOk = true;
            for (int i = 0; i < 300 && partsOk; i++)
            {
                PartTier tier = i % 2 == 0 ? PartTier.Common : PartTier.Uncommon;
                string id = JunkyardModel.RollPartId(tier, rng);
                if (!PartRules.TryParsePart(id, out PartDef p) || p.tier != tier) { partsOk = false; break; }
                slotsSeen.Add(p.slot);
                if (p.IsWeapon)
                {
                    familiesSeen.Add(p.weapon);
                    if (p.weapon != WeaponFamily.MachineGun && p.weapon != WeaponFamily.ScatterCannon) partsOk = false;
                }
            }
            Check("salvage part roll: all 6 slots, Common and Uncommon tiers, Phase A weapon families",
                partsOk && slotsSeen.Count == 6 && familiesSeen.Count == 2
                && familiesSeen.Contains(WeaponFamily.MachineGun) && familiesSeen.Contains(WeaponFamily.ScatterCannon));
        }

        // ----- Checklist 6: scavengers -----

        static void ScavengerChecks()
        {
            Check("scavenger rules: 60 HP, 3 m/s, 10 dmg/s at 2 m, 3 pistol hits kill",
                JunkyardRules.ScavengerHealth == 60 && Near(JunkyardRules.ScavengerSpeed, 3)
                && Near(JunkyardRules.ScavengerDamagePerSecond, 10) && Near(JunkyardRules.ScavengerRange, 2)
                && JunkyardRules.ShotsToKill(60, 20) == 3 && JunkyardRules.PistolDamage == 20
                && Near(JunkyardRules.PistolShotsPerSecond, 2) && Near(JunkyardRules.PistolRange, 30));

            // Far away: no damage, no movement.
            var far = new JunkyardModel(SaveRules.NewGame(), 201);
            ScavengerState fs = far.Scavengers[0];
            float fsx = fs.x, fsz = fs.z;
            far.Warp(JunkyardLayout.SpawnX, 20f);
            Step(far, Idle, 2.0);
            Check("scavenger: idle far away, player stays at 100 HP and the scavenger does not move",
                Near(far.playerHealth, 100) && Near(fs.x, fsx) && Near(fs.z, fsz));

            // Walks toward the player at 3 m/s within 20 m.
            var m = new JunkyardModel(SaveRules.NewGame(), 202);
            ScavengerState s = m.Scavengers[0];
            m.Warp(s.x - 10f, s.z);
            float sx0 = s.x;
            Step(m, Idle, 1.0);
            Check("scavenger: walks toward the player at 3 m/s (10 m -> 7 m in 1 s)",
                Near(sx0 - s.x, 3.0, 0.05) && Near(m.playerHealth, 100, 0.01));

            // Checklist 6: stand next to a scavenger -> 10 HP/s.
            m.Warp(s.x + 1.5f, s.z);
            Step(m, Idle, 1.0);
            float hp1 = m.playerHealth;
            Step(m, Idle, 1.0);
            Check("checklist 6: next to a scavenger loses 10 HP/s (100 -> 90 -> 80)",
                Near(hp1, 90, 0.05) && Near(m.playerHealth, 80, 0.05),
                "hp1=" + hp1.ToString("0.00") + " hp2=" + m.playerHealth.ToString("0.00"));

            // Death ends the run and loses the haul, stash untouched.
            var dm = new JunkyardModel(SaveRules.NewGame(), 203);
            SalvageNode(dm, dm.Nodes[0]);
            bool hadHaul = dm.bag.used == 2;
            ScavengerState ds = dm.Scavengers[0];
            dm.Warp(ds.x + 1.5f, ds.z);
            Step(dm, Idle, 11.0);
            Check("scavenger death: 0 HP ends the run, haul lost, save untouched",
                hadHaul && dm.dead && dm.Ended && dm.playerHealth == 0 && dm.ResultTitle == "YOU DIED"
                && dm.bag.used == 0 && !dm.HaulSaved && !dm.paidOut && dm.Save.scrap == 0
                && dm.Save.fuelCells == 2 && dm.Save.stash.parts.Count == 0);

            // Pistol: 20 damage, 2 shots per second, 3 hits kill a 60 HP scavenger.
            var sm = new JunkyardModel(SaveRules.NewGame(), 204);
            ScavengerState ss = sm.Scavengers[0];
            sm.Warp(ss.x - 10f, ss.z);
            var hits = new List<int>();
            int prev = ss.health;
            double t1 = -1, t2 = -1, t3 = -1;
            for (int i = 0; i < 60 && ss.alive; i++)
            {
                sm.Tick(0.05, Shoot);
                if (ss.health != prev)
                {
                    if (hits.Count == 0) t1 = (i + 1) * 0.05;
                    else if (hits.Count == 1) t2 = (i + 1) * 0.05;
                    else t3 = (i + 1) * 0.05;
                    hits.Add(ss.health);
                    prev = ss.health;
                }
            }
            Check("pistol: 2 shots/s (shots 0.5 s apart), 3 hits kill a 60 HP scavenger",
                hits.Count == 3 && hits[0] == 40 && hits[1] == 20 && hits[2] == 0 && !ss.alive && ss.health == 0
                && sm.lastShotKilled && Near(t1, 0.05, 0.01) && Near(t2 - t1, 0.5, 0.06) && Near(t3 - t2, 0.5, 0.06),
                "hits=" + string.Join(",", hits.ToArray()) + " t=" + t1.ToString("0.00") + "/" + t2.ToString("0.00") + "/" + t3.ToString("0.00"));

            // Out of range (30 m) and out of the aim cone: no hit.
            var rm = new JunkyardModel(SaveRules.NewGame(), 205);
            ScavengerState rs = rm.Scavengers[0];
            rm.Warp(rs.x - 31f, rs.z);
            Step(rm, Shoot, 0.25, 0.05);
            bool outOfRange = rs.health == 60;
            rm.Warp(rs.x - 10f, rs.z);
            rm.aimX = -1f;
            rm.aimZ = 0f;
            rm.shootCooldown = 0f;
            rm.Tick(0.05, Shoot);
            Check("pistol: no hit beyond 30 m and no hit when aiming away", outOfRange && rs.health == 60 && !rm.lastShotHit);

            // A dead scavenger does not move or hurt.
            var km = new JunkyardModel(SaveRules.NewGame(), 206);
            ScavengerState ks = km.Scavengers[0];
            km.Warp(ks.x - 10f, ks.z);
            for (int i = 0; i < 60 && ks.alive; i++) km.Tick(0.05, Shoot);
            float kx = ks.x, kz = ks.z;
            km.Warp(ks.x + 1.5f, ks.z);
            km.Tick(1.0, Idle);
            Check("scavenger: dead scavenger does not move or hurt",
                !ks.alive && Near(ks.x, kx) && Near(ks.z, kz) && Near(km.playerHealth, 100));
        }

        // ----- Checklist 5: crusher -----

        static void CrusherChecks()
        {
            Check("crusher timing: 90 s per section, 10 s warning, 3 s slam, sections 1 to 6 in order",
                Near(CrusherRules.CycleSeconds, 90) && Near(CrusherRules.WarningSeconds, 10) && Near(CrusherRules.SlamSeconds, 3)
                && Near(JunkyardLayout.CrusherSize, 8) && Near(JunkyardLayout.CrusherHeight, 6) && Near(JunkyardLayout.CrusherHoverY, 10)
                && CrusherRules.SectionAt(0) == 1 && CrusherRules.SectionAt(45) == 1 && CrusherRules.SectionAt(90) == 2
                && CrusherRules.SectionAt(180) == 3 && CrusherRules.SectionAt(270) == 4 && CrusherRules.SectionAt(360) == 5
                && CrusherRules.SectionAt(450) == 6 && CrusherRules.SectionAt(540) == 1);
            Check("crusher warning starts at 80 s and slam at 87 s",
                !CrusherRules.IsWarning(79.9) && CrusherRules.IsWarning(80) && CrusherRules.IsWarning(86.9)
                && !CrusherRules.IsSlam(86.9) && CrusherRules.IsSlam(87) && CrusherRules.IsSlam(89.9));
            Check("crusher Kills: only the on-pad player in the current section at slam",
                CrusherRules.Kills(1, 88, true) && !CrusherRules.Kills(2, 88, true)
                && !CrusherRules.Kills(1, 88, false) && !CrusherRules.Kills(6, 88, true));
            Check("crusher box height: hovers at 10, drops during the 3 s slam, back to 10 next cycle",
                Near(JunkyardRunController.CrusherY(0), 10) && Near(JunkyardRunController.CrusherY(80), 10)
                && Near(JunkyardRunController.CrusherY(86.9), 10) && Near(JunkyardRunController.CrusherY(88.5), 6.75, 0.02)
                && JunkyardRunController.CrusherY(89.9) > 3.5 && JunkyardRunController.CrusherY(89.9) < 4.5
                && Near(JunkyardRunController.CrusherY(90), 10));
            Check("crusher horn: sounds at the start of each 10 s warning (80 s, 170 s), not during it",
                JunkyardRunController.HornStarts(0.0, 0.1) == false && JunkyardRunController.HornStarts(79.9, 80.0)
                && !JunkyardRunController.HornStarts(80.0, 80.1) && !JunkyardRunController.HornStarts(86.9, 87.1)
                && JunkyardRunController.HornStarts(169.9, 170.1));
            AudioClip horn = JunkyardRunController.BuildHornClip();
            Check("crusher horn: code-built 0.6 s mono clip at 44100 Hz",
                horn != null && horn.samples == 26460 && horn.frequency == 44100 && horn.channels == 1);
            UnityEngine.Object.DestroyImmediate(horn);

            // 5. Stand on section 1 during horn -> run ends at slam, haul lost.
            var m = new JunkyardModel(SaveRules.NewGame(), 301);
            SalvageNode(m, m.Nodes[0]);
            float scrapHaul = m.haul.scrap;
            m.Warp(JunkyardLayout.SectionCenter(1), 0f);
            RunUntil(m, Idle, 80.3); // horn starts at 80 s
            bool warningAt80 = !m.Ended && CrusherRules.IsWarning(m.run.time) && !CrusherRules.IsSlam(m.run.time);
            RunUntil(m, Idle, 86.9); // 1 s before the slam
            bool aliveAt86 = !m.Ended && !CrusherRules.IsSlam(m.run.time);
            RunUntil(m, Idle, 87.4); // inside the 3 s slam
            Check("checklist 5: standing on section 1 at the slam ends the run (crusher, haul lost)",
                warningAt80 && aliveAt86 && m.Ended && m.run.end == JunkyardEnd.Crusher
                && m.ResultTitle == "CRUSHER SLAM" && m.bag.used == 0 && !m.paidOut && !m.HaulSaved
                && m.Save.scrap == 0 && m.Save.stash.parts.Count == 0 && Near(m.run.time, 87.0, 0.11),
                "haulScrapWas=" + scrapHaul + " endTime=" + m.run.time.ToString("0.00"));

            // Off the pad at the section 1 slam: safe. On another pad: safe.
            var off = new JunkyardModel(SaveRules.NewGame(), 302);
            off.Warp(0f, 20f);
            Step(off, Idle, 90.5);
            Check("crusher: off the pads at the section 1 slam is safe", !off.Ended && off.run.end == JunkyardEnd.None);

            var other = new JunkyardModel(SaveRules.NewGame(), 303);
            other.Warp(JunkyardLayout.SectionCenter(2), 0f);
            Step(other, Idle, 88.2);
            bool safeOnPad2 = !other.Ended;
            Step(other, Idle, 2.0); // 90.2 s: crusher now over section 2, not slamming yet
            Check("crusher: standing on section 2 while section 1 slams is safe (and at 90 s it moves to section 2)",
                safeOnPad2 && !other.Ended && CrusherRules.SectionAt(other.run.time) == 2);

            // Later slam on section 2 (177 s) kills a player on pad 2.
            RunUntil(other, Idle, 177.4);
            Check("crusher: section 2 slam at 177 s ends the run for a player on pad 2",
                other.Ended && other.run.end == JunkyardEnd.Crusher && Near(other.run.time, 177.0, 0.11),
                "time=" + other.run.time.ToString("0.00"));
        }

        // ----- Checklist 4, 7, 8: clock and exit truck -----

        static void TimerAndExitChecks()
        {
            // Hold exit 5 s at the truck -> escape.
            var m = new JunkyardModel(SaveRules.NewGame(), 401);
            m.Warp(-3f, 0f);
            Check("exit: player at (-3, 0) is near the truck", m.NearTruck());
            Step(m, HoldExit, 4.9);
            bool notYet = !m.Ended && m.run.exitProgress > 4.8 && m.run.exitProgress < 5.0;
            m.Tick(0.1, HoldExit);
            Check("checklist 4: 5 s hold at the truck escapes (ESCAPED, haul saved)",
                notYet && m.Ended && m.run.end == JunkyardEnd.Escaped && m.paidOut && m.HaulSaved
                && m.ResultTitle == "ESCAPED" && m.bag.used == 0);

            // 7. Step out at 3 s of the truck hold -> progress resets.
            var r = new JunkyardModel(SaveRules.NewGame(), 402);
            r.Warp(-3f, 0f);
            Step(r, HoldExit, 3.0);
            bool atThree = !r.Ended && r.run.exitProgress > 2.9 && r.run.exitProgress < 3.1;
            r.Warp(0f, 0f);
            r.Tick(0.1, HoldExit);
            bool reset = r.run.exitProgress == 0 && !r.Ended;
            r.Warp(-3f, 0f);
            Step(r, HoldExit, 4.9);
            bool restarted = !r.Ended && r.run.exitProgress > 4.8;
            r.Tick(0.1, HoldExit);
            Check("checklist 7: step out at 3 s resets the truck hold (then a full 5 s hold escapes)",
                atThree && reset && restarted && r.Ended && r.run.end == JunkyardEnd.Escaped,
                "atThree=" + atThree + " reset=" + reset);

            // Away from the truck the exit key does nothing.
            var away = new JunkyardModel(SaveRules.NewGame(), 403);
            away.Warp(0f, 20f);
            Step(away, HoldExit, 6.0);
            Check("exit: holding E away from the truck does not fill the bar", !away.Ended && away.run.exitProgress == 0);

            // 8. Clock: warning at 60 s left, gate closes at 10:00 (600 s).
            var c = new JunkyardModel(SaveRules.NewGame(), 404);
            c.Warp(0f, 20f);
            Step(c, Idle, 539.5);
            bool noWarn = !c.run.Warning && !c.Ended;
            Step(c, Idle, 0.5); // 540.0 s
            bool warn = c.run.Warning && Near(c.run.SecondsLeft, 60) && !c.Ended;
            Step(c, Idle, 59.0); // 599.0 s
            bool lastSecond = !c.Ended && Near(c.run.SecondsLeft, 1) && c.run.Warning;
            c.Tick(0.5, Idle); // 599.5 s
            bool notClosed = !c.Ended;
            c.Tick(0.5, Idle); // 600.0 s
            Check("checklist 8: 60 s warning at 9:00 and the gate closes at 10:00 (timeout, haul lost)",
                noWarn && warn && lastSecond && notClosed && c.Ended && c.run.end == JunkyardEnd.Timeout
                && Near(c.run.time, 600) && c.ResultTitle == "GATE CLOSED" && c.bag.used == 0 && !c.paidOut
                && c.Save.scrap == 0 && c.Save.fuelCells == 2);

            // Short clock test: ticking the last 8 s in 0.25 s steps closes exactly at 600 s.
            var t = new JunkyardModel(SaveRules.NewGame(), 405);
            t.Warp(0f, 20f);
            Step(t, Idle, 592.0);
            for (int i = 0; i < 31; i++) t.Tick(0.25, Idle); // 599.75 s
            bool openTillEnd = !t.Ended;
            t.Tick(0.25, Idle); // 600.0 s
            Check("checklist 8 (8 s test): still open at 599.75 s, closed at 600 s",
                openTillEnd && t.Ended && t.run.end == JunkyardEnd.Timeout && Near(t.run.time, 600));

            // After the end, ticks and the exit key do nothing.
            t.Tick(1.0, HoldExit);
            Check("exit: after the run ends nothing changes (no payout)", t.run.end == JunkyardEnd.Timeout
                && t.run.exitProgress == 0 && t.Save.scrap == 0 && t.bag.used == 0);
        }

        // ----- Checklist 4: payout matches the rolls -----

        static void PayoutChecks()
        {
            var save = SaveRules.NewGame();
            var m = new JunkyardModel(save, 501);
            for (int i = 0; i < 4; i++) SalvageNode(m, m.Nodes[i]);
            int scrap = ScrapTotal(m), fuel = FuelTotal(m), kits = KitTotal(m);
            var parts = new List<string>();
            for (int i = 0; i < m.Nodes.Length; i++)
                if (m.Nodes[i].taken && m.Nodes[i].partId != null) parts.Add(m.Nodes[i].partId);

            m.Warp(-3f, 0f);
            Step(m, HoldExit, 5.0);
            bool partsOk = save.stash.parts.Count == parts.Count;
            for (int i = 0; partsOk && i < parts.Count; i++) if (save.stash.parts[i] != parts[i]) partsOk = false;
            Check("checklist 4: exit truck pays out exactly the rolled scrap, fuel, kits and parts",
                m.Ended && m.run.end == JunkyardEnd.Escaped && m.paidOut && m.bag.used == 0
                && save.scrap == scrap && save.fuelCells == 2 + fuel && save.repairKits == kits && partsOk,
                "scrap=" + scrap + " fuel=" + fuel + " kits=" + kits + " parts=" + parts.Count);

            List<string> lines = m.SummaryLines();
            Check("summary: 5 lines with the haul numbers and Haul saved to stash",
                lines.Count == 5 && lines[0] == "Scrap " + scrap && lines[1] == "Fuel cells " + fuel
                && lines[2] == "Repair kits " + kits && lines[3].StartsWith("Parts ")
                && lines[4] == "Haul saved to stash.");

            // Payout adds to what the save already holds.
            var old = SaveRules.NewGame();
            old.scrap = 50;
            old.fuelCells = 3;
            old.repairKits = 1;
            old.stash.parts.Add("chassis:common");
            var o = new JunkyardModel(old, 502);
            SalvageNode(o, o.Nodes[0]);
            int oscrap = ScrapTotal(o), ofuel = FuelTotal(o), okits = KitTotal(o);
            int oparts = o.haul.parts.Count;
            o.Warp(-3f, 0f);
            Step(o, HoldExit, 5.0);
            Check("payout: adds to the save (scrap 50+, fuel 3+, kits 1+, old stash kept, bag cleared)",
                o.Ended && o.run.end == JunkyardEnd.Escaped && old.scrap == 50 + oscrap && old.fuelCells == 3 + ofuel
                && old.repairKits == 1 + okits && old.stash.parts.Count == 1 + oparts
                && old.stash.parts[0] == "chassis:common" && o.bag.used == 0);

            // Crusher loss: the stash is not touched and the haul is lost.
            var l = new JunkyardModel(SaveRules.NewGame(), 503);
            l.Warp(l.Nodes[0].x, l.Nodes[0].z + 1f);
            Step(l, HoldF, 2.5);
            bool hadHaul = l.bag.used == 2 && l.haul.scrap + l.haul.fuelCells + l.haul.parts.Count > 0;
            l.Warp(JunkyardLayout.SectionCenter(1), 0f);
            Step(l, Idle, 87.3 - l.run.time);
            List<string> lost = l.SummaryLines();
            Check("payout: crusher ends the run, bag cleared, save untouched, summary says Haul lost",
                hadHaul && l.Ended && l.run.end == JunkyardEnd.Crusher && l.bag.used == 0 && !l.paidOut
                && l.Save.scrap == 0 && l.Save.fuelCells == 2 && l.Save.repairKits == 0 && l.Save.stash.parts.Count == 0
                && lost[4] == "Haul lost.");
        }

        // ----- Checklist 9: economy -----

        static double EvScrap(JunkyardOutcome[] table)
        {
            double ev = 0;
            for (int i = 0; i < table.Length; i++)
                if (table[i].kind == NodeRewardKind.Scrap) ev += table[i].chance * (table[i].scrapMin + table[i].scrapMax) * 0.5;
            return ev;
        }

        static double EvKind(JunkyardOutcome[] table, NodeRewardKind kind)
        {
            double ev = 0;
            for (int i = 0; i < table.Length; i++)
            {
                if (table[i].kind != kind) continue;
                if (kind == NodeRewardKind.FuelCell) ev += table[i].chance * table[i].fuelCells;
                else if (kind == NodeRewardKind.RepairKit) ev += table[i].chance * table[i].repairKits;
                else ev += table[i].chance;
            }
            return ev;
        }

        static double EvPart(JunkyardOutcome[] table, PartTier tier)
        {
            double ev = 0;
            for (int i = 0; i < table.Length; i++)
                if (table[i].kind == NodeRewardKind.Part && table[i].partTier == tier) ev += table[i].chance;
            return ev;
        }

        static void EconomyChecks()
        {
            JunkyardOutcome[] common = JunkyardRules.CommonTable;
            JunkyardOutcome[] deep = JunkyardRules.DeepTable;
            JunkyardOutcome[] wreck = JunkyardRules.WreckTable;
            Check("economy: table chances sum to 1.00 (common, deep, wreck)",
                Near(JunkyardRules.TotalChance(common), 1.0, 1e-9) && Near(JunkyardRules.TotalChance(deep), 1.0, 1e-9)
                && Near(JunkyardRules.TotalChance(wreck), 1.0, 1e-9));
            Check("economy: common node EV 85 scrap, 0.2 fuel, 0.2 Common part",
                Near(EvScrap(common), 85) && Near(EvKind(common, NodeRewardKind.FuelCell), 0.2)
                && Near(EvPart(common, PartTier.Common), 0.2));
            Check("economy: deep node EV 126.25 scrap, 0.4 fuel, 0.25 Uncommon part, 0.05 kit",
                Near(EvScrap(deep), 126.25) && Near(EvKind(deep, NodeRewardKind.FuelCell), 0.4)
                && Near(EvPart(deep, PartTier.Uncommon), 0.25) && Near(EvKind(deep, NodeRewardKind.RepairKit), 0.05));
            Check("economy: wreck node EV 148 scrap, 0.4 fuel, 0.35 Uncommon + 0.08 Rare part",
                Near(EvScrap(wreck), 148) && Near(EvKind(wreck, NodeRewardKind.FuelCell), 0.4)
                && Near(EvPart(wreck, PartTier.Uncommon), 0.35) && Near(EvPart(wreck, PartTier.Rare), 0.08));

            // 9. 4 common nodes -> ~340 scrap, ~0.8 fuel cells in the long run.
            var rng = new Rng(20261226);
            const int blocks = 4000;
            long scrap = 0, fuel = 0;
            bool valid = true;
            for (int b = 0; b < blocks; b++)
            {
                for (int k = 0; k < 4; k++)
                {
                    NodeReward r = JunkyardRules.RollNode(JunkyardSectionType.Common, rng);
                    if (r == null) { valid = false; continue; }
                    scrap += r.scrap;
                    fuel += r.fuelCells;
                }
            }
            double avgScrap = scrap / (double)blocks;
            double avgFuel = fuel / (double)blocks;
            Check("checklist 9: economy check 4 common nodes over 4000 runs -> ~340 scrap, ~0.8 fuel",
                valid && Near(avgScrap, 340, 20) && Near(avgFuel, 0.8, 0.1),
                "avgScrap=" + avgScrap.ToString("0.0") + " avgFuel=" + avgFuel.ToString("0.000"));
        }

        // ----- Checklist 10: no cheat keys, full run works -----

        static void NoCheatKeyChecks()
        {
            string[] files =
            {
                "Assets/Scripts/Junkyard/JunkyardLayout.cs",
                "Assets/Scripts/Junkyard/JunkyardModel.cs",
                "Assets/Scripts/Junkyard/JunkyardRunController.cs",
                "Assets/Scripts/UI/JunkyardHud.cs",
            };
            var allowed = new HashSet<string> { "F", "E", "Space", "Return" };
            var keyRe = new Regex(@"KeyCode\.([A-Za-z0-9_]+)");
            var badRe = new Regex(@"KeyCode\.F\d|AddScrap|AddFuel|AddPart\b|AddKit|GodMode");
            bool filesOk = true, keysOk = true, badOk = true;
            string found = "";
            foreach (string file in files)
            {
                if (!File.Exists(file)) { filesOk = false; continue; }
                string text = File.ReadAllText(file);
                foreach (Match mm in keyRe.Matches(text))
                {
                    string key = mm.Groups[1].Value;
                    if (found.IndexOf(key, StringComparison.Ordinal) < 0) found += key + " ";
                    if (!allowed.Contains(key)) keysOk = false;
                }
                if (badRe.IsMatch(text)) badOk = false;
            }
            Check("checklist 10: junkyard runtime files exist", filesOk);
            Check("checklist 10: key codes are only F, E, Space and Return", keysOk && found.Contains("F"), found.Trim());
            Check("checklist 10: no F1-F12 keys and no free scrap, fuel or part helpers in the junkyard scripts", badOk);

            // Full run with normal play: walk (5 m/s), salvage, hold the truck, payout.
            var save = SaveRules.NewGame();
            var m = new JunkyardModel(save, 601);
            bool took = SalvageNode(m, m.Nodes[0]);
            m.Warp(JunkyardLayout.SpawnX, JunkyardLayout.SpawnZ);
            Step(m, Move(-1f, 0f), 0.6);
            float walked = m.playerX;
            bool walkOk = Near(walked, JunkyardLayout.SpawnX - 5f * 0.6, 0.02) && m.NearTruck() && !m.Ended;
            Step(m, HoldExit, 5.0);
            Check("checklist 10: full run works with no cheat keys (walk 3 m at 5 m/s, salvage, truck hold, payout)",
                took && walkOk && m.Ended && m.run.end == JunkyardEnd.Escaped && m.paidOut
                && save.scrap == m.haul.scrap && save.fuelCells == 2 + m.haul.fuelCells
                && save.repairKits == m.haul.repairKits && save.stash.parts.Count == m.haul.parts.Count
                && (save.scrap > 0 || save.fuelCells > 2 || save.stash.parts.Count > 0)
                && m.bag.used == 0 && m.run.time < 20,
                "walked=" + walked.ToString("0.00") + " scrap=" + save.scrap + " runTime=" + m.run.time.ToString("0.0"));

            // Diagonal input is no faster than 5 m/s.
            var d = new JunkyardModel(SaveRules.NewGame(), 602);
            d.Warp(0f, 0f);
            Step(d, Move(1f, 1f), 1.0);
            double dist = Math.Sqrt(d.playerX * d.playerX + d.playerZ * d.playerZ);
            Check("player on foot: diagonal move is still 5 m/s", Near(dist, 5.0, 0.05), "dist=" + dist.ToString("0.00"));

            // Truck is solid and the walls hold the player in.
            var w = new JunkyardModel(SaveRules.NewGame(), 603);
            w.Warp(0f, 0f);
            Step(w, Move(-1f, 0f), 3.0);
            Check("player: the truck blocks movement (stops beside it at x = -3.0)",
                w.playerX > -3.2f && w.playerX < -2.9f && w.NearTruck(), "x=" + w.playerX.ToString("0.00"));
            w.Warp(JunkyardLayout.GroundMaxX - 0.7f, 0f);
            Step(w, Move(1f, 0f), 1.0);
            Check("player: stays inside the east wall", Near(w.playerX, JunkyardLayout.GroundMaxX - JunkyardLayout.GroundMargin, 0.001));
        }

        // ----- Mount the pilot's mech at the truck bay (T41 follow-up) -----

        static string[] TierIds(PartTier tier)
        {
            Mech mech = Mech.AllTier(tier);
            var ids = new string[PartRules.SlotCount];
            for (int i = 0; i < ids.Length; i++) ids[i] = PartRules.PartId(mech.Get((PartSlot)i));
            return ids;
        }

        static void MountChecks()
        {
            var m = new JunkyardModel(SaveRules.NewGame(), 51);
            float gap = (float)Math.Sqrt((JunkyardModel.MechX - JunkyardLayout.TruckX) * (JunkyardModel.MechX - JunkyardLayout.TruckX)
                + (JunkyardModel.MechZ - JunkyardLayout.TruckZ) * (JunkyardModel.MechZ - JunkyardLayout.TruckZ));
            Check("mount: pilot starts on foot with the mech parked at the truck bay, off the pads and out of the truck reach",
                !m.mounted && !m.NearMech() && Near(m.mechSpeed, 5)
                && JunkyardLayout.SectionOf(JunkyardModel.MechX, JunkyardModel.MechZ) == 0
                && gap > JunkyardLayout.TruckReach + JunkyardModel.MechReach
                && !m.BlockedAt(JunkyardLayout.SpawnX, JunkyardLayout.SpawnZ)
                && !m.BlockedAt(JunkyardModel.MechX, JunkyardModel.MechZ + JunkyardModel.MechHalfZ + JunkyardLayout.PlayerRadius + 0.05f));

            // The parked mech is solid for the pilot on foot.
            m.Warp(JunkyardModel.MechX - 3f, JunkyardModel.MechZ);
            Step(m, Move(1f, 0f), 1.0);
            Check("mount: the pilot on foot is blocked by the parked mech",
                m.playerX > -7.05f && m.playerX < -6.6f && !m.mounted, "x=" + m.playerX.ToString("0.00"));

            // Hold E in reach: the mount hold fills for 1 s; a release resets it; a full hold mounts.
            m.Warp(JunkyardModel.MechX - 2.9f, JunkyardModel.MechZ);
            bool near = m.NearMech();
            for (int i = 0; i < 8; i++) m.Tick(0.1, HoldMount); // 0.8 s
            bool filling = !m.mounted && Near(m.mountProgress, 0.8, 0.001);
            m.Tick(0.1, new JunkyardInput());
            bool reset = !m.mounted && m.mountProgress == 0f;
            for (int i = 0; i < 9; i++) m.Tick(0.1, HoldMount); // 0.9 s
            bool notYet = !m.mounted && Near(m.mountProgress, 0.9, 0.001);
            m.Tick(0.1, HoldMount); // 1.0 s: mounted
            Check("mount: hold E by the mech for 1 s mounts it; earlier the bar fills and a release resets it",
                near && filling && reset && notYet && m.mounted && m.mountProgress == 0f && m.message == "Mech mounted",
                "near=" + near + " filling=" + filling + " reset=" + reset + " notYet=" + notYet + " mounted=" + m.mounted);

            // On foot 5 m/s; mounted speed is the mech legs speed (Uncommon legs: 6 m/s).
            SaveData fast = SaveRules.NewGame();
            fast.equipped = TierIds(PartTier.Uncommon);
            var f = new JunkyardModel(fast, 52);
            f.Warp(JunkyardModel.MechX - 2.9f, JunkyardModel.MechZ);
            Step(f, Move(0f, -1f), 1.0);
            double foot = Math.Abs(f.playerZ - JunkyardModel.MechZ);
            f.Warp(JunkyardModel.MechX - 2.9f, JunkyardModel.MechZ);
            Step(f, HoldMount, 1.1);
            f.Warp(JunkyardModel.MechX - 2.9f, JunkyardModel.MechZ);
            double z0 = f.playerZ;
            Step(f, Move(0f, -1f), 1.0);
            double mechRun = Math.Abs(f.playerZ - z0);
            Check("mount: on foot 5 m/s; mounted speed is the mech legs speed (Uncommon legs 6 m/s)",
                Near(f.mechSpeed, 6) && f.mounted && Near(foot, 5.0, 0.06) && Near(mechRun, 6.0, 0.06),
                "foot=" + foot.ToString("0.00") + " mech=" + mechRun.ToString("0.00") + " speed=" + f.mechSpeed);

            // The same E key near the truck is the exit key only; the exit truck still works while mounted.
            var t = new JunkyardModel(SaveRules.NewGame(), 53);
            t.Warp(-3f, 0f);
            Step(t, HoldMount, 1.1);
            Check("mount: E near the truck does not mount the mech (the truck spots never overlap)",
                !t.mounted && t.mountProgress == 0f && t.run.exitProgress == 0 && t.NearTruck());
            f.Warp(-3f, 0f);
            Step(f, HoldExit, 5.2);
            Check("mount: the exit truck still works while mounted (ESCAPED, haul saved)",
                f.Ended && f.run.end == JunkyardEnd.Escaped && f.paidOut && f.HaulSaved);
        }

        // ----- Scene, HUD and controller -----

        static bool PilotHidden(GameObject player, bool hidden)
        {
            Transform body = player.transform.Find("Body");
            MeshRenderer r = body != null ? body.GetComponent<MeshRenderer>() : null;
            return r != null && r.enabled != hidden;
        }

        static void SceneChecks()
        {
            JunkyardSceneBuilder.Build();
            Check("scene: Junkyard.unity exists on disk", File.Exists(JunkyardSceneBuilder.ScenePath));

            var scene = EditorSceneManager.OpenScene(JunkyardSceneBuilder.ScenePath, OpenSceneMode.Single);
            Check("scene: Junkyard.unity opened with a root object", scene.IsValid() && scene.rootCount > 0);

            GameObject ground = GameObject.Find("Junkyard Ground");
            GameObject west = GameObject.Find("Wall West"), east = GameObject.Find("Wall East");
            GameObject north = GameObject.Find("Wall North"), south = GameObject.Find("Wall South");
            Check("scene: ground and 4 walls on Ground/Wall layers with box colliders",
                ground != null && ground.layer == Layers.Ground && ground.GetComponent<BoxCollider>() != null
                && west != null && west.layer == Layers.Wall && west.GetComponent<BoxCollider>() != null
                && east != null && east.layer == Layers.Wall && north != null && north.layer == Layers.Wall
                && south != null && south.layer == Layers.Wall);

            bool padsOk = true;
            int padCount = 0;
            for (int s = 1; s <= JunkyardRules.SectionCount; s++)
            {
                GameObject pad = GameObject.Find("Section " + s + " Pad");
                if (pad == null) { padsOk = false; continue; }
                padCount++;
                JunkyardSectionType type = JunkyardRules.SectionType(s);
                const float scale = 0.45f; // pad colours are the section colour at 45%
                if (!Near(pad.transform.position.x, JunkyardLayout.SectionCenter(s))
                    || !Near(pad.transform.position.z, 0)) padsOk = false;
                Vector3 size = new Vector3(JunkyardLayout.PadHalfX * 2f, JunkyardLayout.PadHeight, JunkyardLayout.PadHalfZ * 2f);
                if (pad.transform.localScale != size) padsOk = false;
                if (pad.layer != Layers.Interact) padsOk = false;
                BoxCollider col = pad.GetComponent<BoxCollider>();
                if (col == null || !col.isTrigger) padsOk = false;
                MeshRenderer r = pad.GetComponent<MeshRenderer>();
                if (r == null || r.sharedMaterial == null) padsOk = false;
                else
                {
                    float[] rgb = JunkyardLayout.SectionColor(type);
                    Color want = Scaled(rgb, scale);
                    if (!NearColor(r.sharedMaterial.color, want, 0.02)) padsOk = false;
                }
            }
            Check("scene: 6 section pads at x = 10..135 (16 x 24 m), Interact triggers, section colours",
                padsOk && padCount == 6);

            Transform nodesRoot = GameObject.Find("Nodes") != null ? GameObject.Find("Nodes").transform : null;
            JunkNodeState[] layout = JunkyardLayout.BuildNodes();
            bool nodesOk = nodesRoot != null && nodesRoot.childCount == 48;
            for (int i = 0; nodesOk && i < layout.Length; i++)
            {
                Transform t = nodesRoot.Find("Node " + i.ToString("00"));
                if (t == null) { nodesOk = false; break; }
                JunkNodeState n = layout[i];
                if (!Near(t.position.x, n.x) || !Near(t.position.z, n.z) || !Near(t.position.y, JunkyardLayout.NodeSize * 0.5f)) nodesOk = false;
                if (t.gameObject.layer != Layers.Interact) nodesOk = false;
                BoxCollider c = t.GetComponent<BoxCollider>();
                if (c == null || !c.isTrigger) nodesOk = false;
                MeshRenderer r = t.GetComponent<MeshRenderer>();
                Color want = Scaled(JunkyardLayout.SectionColor(n.type), 1f);
                if (r == null || r.sharedMaterial == null || !NearColor(r.sharedMaterial.color, want, 0.02)) nodesOk = false;
            }
            Check("scene: 48 junk nodes under Nodes match the layout (positions, colours, Interact triggers)", nodesOk);

            Transform scavRoot = GameObject.Find("Scavengers") != null ? GameObject.Find("Scavengers").transform : null;
            ScavengerState[] scLayout = JunkyardLayout.BuildScavengers();
            bool scavOk = scavRoot != null && scavRoot.childCount == 8;
            for (int i = 0; scavOk && i < scLayout.Length; i++)
            {
                Transform t = scavRoot.Find("Scavenger " + i);
                if (t == null) { scavOk = false; break; }
                if (!Near(t.position.x, scLayout[i].x) || !Near(t.position.z, scLayout[i].z)) scavOk = false;
                if (t.gameObject.layer != Layers.Character) scavOk = false;
                if (t.GetComponent<CapsuleCollider>() == null) scavOk = false;
                MeshRenderer r = t.GetComponent<MeshRenderer>();
                if (r == null || r.sharedMaterial == null || !NearColor(r.sharedMaterial.color, new Color(0.20f, 0.72f, 0.30f), 0.02)) scavOk = false;
            }
            Check("scene: 8 green scavenger capsules in sections 3-6 on the Character layer", scavOk);

            GameObject crusher = GameObject.Find("Crusher");
            bool crusherOk = crusher != null && crusher.layer == Layers.Debris
                && Near(crusher.transform.position.x, JunkyardLayout.SectionCenter(1))
                && Near(crusher.transform.position.y, JunkyardLayout.CrusherHoverY)
                && Near(crusher.transform.position.z, 0)
                && crusher.transform.localScale == new Vector3(JunkyardLayout.CrusherSize, JunkyardLayout.CrusherHeight, JunkyardLayout.CrusherSize);
            MeshRenderer cr = crusher != null ? crusher.GetComponent<MeshRenderer>() : null;
            Check("scene: crusher is the orange 8 x 6 x 8 box at y = 10 over section 1",
                crusherOk && cr != null && cr.sharedMaterial != null
                && NearColor(cr.sharedMaterial.color, new Color(0.95f, 0.50f, 0.10f), 0.02));

            GameObject truck = GameObject.Find("Exit Truck");
            Check("scene: exit truck at the gate (x = -5) on the Wall layer",
                truck != null && truck.layer == Layers.Wall && Near(truck.transform.position.x, JunkyardLayout.TruckX)
                && Near(truck.transform.position.z, JunkyardLayout.TruckZ)
                && truck.transform.localScale == new Vector3(JunkyardLayout.TruckSizeX, JunkyardLayout.TruckSizeY, JunkyardLayout.TruckSizeZ));

            GameObject cam = GameObject.FindGameObjectWithTag("MainCamera");
            Check("scene: camera (AudioListener), light, and HUD object exist",
                cam != null && cam.GetComponent<Camera>() != null && cam.GetComponent<AudioListener>() != null
                && UnityEngine.Object.FindFirstObjectByType<Light>() != null
                && GameObject.Find("Junkyard HUD") != null);

            GameObject player = GameObject.Find("Player");
            CharacterController cc = player != null ? player.GetComponent<CharacterController>() : null;
            JunkyardRunController run = player != null ? player.GetComponent<JunkyardRunController>() : null;
            Transform body = player != null ? player.transform.Find("Body") : null;
            Renderer pr = body != null ? body.GetComponent<MeshRenderer>() : null;
            Check("scene: Player is a blue capsule body (radius 0.4, height 1.8) on a CharacterController on the Character layer",
                player != null && cc != null && player.layer == Layers.Character && pr != null && body.gameObject.layer == Layers.Character
                && NearColor(pr.sharedMaterial.color, new Color(0.25f, 0.50f, 0.88f), 0.02)
                && Near(cc.radius, JunkyardLayout.PlayerRadius) && Near(cc.height, JunkyardLayout.PlayerHeight)
                && Near(body.localPosition.y, JunkyardLayout.PlayerHeight * 0.5f)
                && body.localScale == new Vector3(JunkyardLayout.PlayerRadius * 2f, JunkyardLayout.PlayerHeight * 0.5f, JunkyardLayout.PlayerRadius * 2f)
                && Near(player.transform.position.x, JunkyardLayout.SpawnX) && Near(player.transform.position.z, JunkyardLayout.SpawnZ)
                && Near(player.transform.position.y, 0f));

            GameObject hudGo = GameObject.Find("Junkyard HUD");
            JunkyardHud hud = hudGo != null ? hudGo.GetComponent<JunkyardHud>() : null;
            Check("scene: JunkyardRunController is wired (camera, hud, 48 nodes, 8 scavengers, crusher)",
                run != null && hud != null && run.cameraTransform == cam.transform && run.hud == hud
                && run.nodeObjects.Length == 48 && run.scavengerObjects.Length == 8
                && run.crusher == (crusher != null ? crusher.transform : null) && run.crusherRenderer == cr);
            Check("scene: JunkyardRunController stores no save in the scene, so the run starts from SaveRules.NewGame (starter mech, 6 parts)",
                run != null && run.save == null);
            if (run == null || hud == null || player == null) return;

            // HUD built from code (edit mode: call BuildUi and Refresh by hand).
            hud.BuildUi();
            var hm = new JunkyardModel(SaveRules.NewGame(), 42);
            hud.Refresh(hm);
            Check("hud: starts at CLOCK 10:00, BAG 0/8, HP 100, CRUSHER: SECTION 1, no bars or result",
                hud.clockText.text == "CLOCK 10:00" && hud.bagText.text == "BAG 0/8" && hud.hpText.text == "HP 100"
                && hud.crusherText.text == "CRUSHER: SECTION 1" && !hud.warningText.gameObject.activeSelf
                && !hud.resultPanel.activeSelf && !hud.progressRoot.activeSelf && hud.messageText.text == ""
                && hud.mountText.text == "");

            // Objectives panel in the upper left: goal and next two steps at run start.
            RectTransform objRect = hud.objectivesPanel != null ? hud.objectivesPanel.GetComponent<RectTransform>() : null;
            Check("hud: objectives panel sits in the upper left and shows the goal and next two steps at run start",
                hud.objectivesPanel != null && hud.objectivesPanel.activeSelf && objRect != null
                && Near(objRect.anchoredPosition.x, 16f) && Near(objRect.anchoredPosition.y, -(SableNav.BarHeight + 52f))
                && objRect.anchorMin == new Vector2(0f, 1f) && objRect.anchorMax == new Vector2(0f, 1f)
                && hud.goalText.text == "Salvage junk and leave by the exit truck"
                && hud.step1Text.text == "1. Walk to a junk pile and hold F for 2.5 s to salvage"
                && hud.step2Text.text == "2. Then hold E at the exit truck for 5 s to leave",
                "goal=\"" + (hud.goalText != null ? hud.goalText.text : "null") + "\" step1=\"" + (hud.step1Text != null ? hud.step1Text.text : "null") + "\"");

            // Mount prompt and mount hold bar near the parked mech.
            var mm = new JunkyardModel(SaveRules.NewGame(), 46);
            mm.Warp(JunkyardModel.MechX - 2.9f, JunkyardModel.MechZ);
            hud.Refresh(mm);
            bool promptOn = hud.mountText.text == "Hold E to mount the mech";
            Step(mm, HoldMount, 0.5);
            hud.Refresh(mm);
            bool barOn = hud.progressRoot.activeSelf && hud.progressText.text == "MOUNTING 50%";
            Step(mm, HoldMount, 0.6);
            hud.Refresh(mm);
            Check("hud: near the mech the mount prompt shows, the hold bar reads MOUNTING 50%, then PILOT IN MECH",
                promptOn && barOn && mm.mounted && hud.mountText.text == "PILOT IN MECH" && !hud.progressRoot.activeSelf,
                "prompt=" + promptOn + " bar=" + barOn + " mounted=" + mm.mounted);

            // Salvage: hold bar at 40%, then bag 2/8 and the reward message.
            JunkNodeState n0 = hm.Nodes[0];
            hm.Warp(n0.x, n0.z + 1f);
            Step(hm, HoldF, 1.0);
            hud.Refresh(hm);
            Check("hud: salvage bar shows SALVAGING 40% after 1.0 s", hud.progressRoot.activeSelf && hud.progressText.text == "SALVAGING 40%");
            Step(hm, HoldF, 1.6);
            hud.Refresh(hm);
            Check("hud: after salvage BAG 2/8, bar hidden, message names the reward",
                hm.bag.used == 2 && hud.bagText.text == "BAG 2/8" && !hud.progressRoot.activeSelf
                && hud.messageText.text.StartsWith("Salvaged "));

            // Bag full message on the HUD.
            var hf = new JunkyardModel(SaveRules.NewGame(), 43);
            for (int i = 0; i < 4; i++) SalvageNode(hf, hf.Nodes[i]);
            SalvageNode(hf, hf.Nodes[4]);
            hud.Refresh(hf);
            Check("hud: BAG 8/8 and «Bag full» message", hud.bagText.text == "BAG 8/8" && hud.messageText.text == "Bag full");
            Check("hud: a full bag changes the objectives to leave by the truck",
                hud.goalText.text == "Leave by the exit truck with your full bag"
                && hud.step1Text.text == "1. Bag is full - walk to the exit truck"
                && hud.step2Text.text == "2. Hold E at the truck for 5 s to leave",
                "goal=\"" + hud.goalText.text + "\" step1=\"" + hud.step1Text.text + "\"");

            // Clock warning at 55 s left.
            hm.run.time = 545;
            hud.Refresh(hm);
            Check("hud: at 55 s left CLOCK 00:55 and GATE CLOSES IN 55 s",
                hud.clockText.text == "CLOCK 00:55" && hud.warningText.gameObject.activeSelf
                && hud.warningText.text == "GATE CLOSES IN 55 s");

            // Exit bar at 50%, then the ESCAPED result panel.
            hm.Warp(-3f, 0f);
            Step(hm, HoldExit, 2.5);
            hud.Refresh(hm);
            Check("hud: exit bar shows LEAVING 50% after 2.5 s", hud.progressRoot.activeSelf && hud.progressText.text == "LEAVING 50%");
            Check("hud: near the truck the objectives say hold E for 5 s to leave",
                hud.step1Text.text == "1. Hold E here for 5 s to leave with the haul"
                && hud.step2Text.text == "2. Or move away and salvage more junk first",
                "step1=\"" + hud.step1Text.text + "\" step2=\"" + hud.step2Text.text + "\"");
            Step(hm, HoldExit, 2.6);
            hud.Refresh(hm);
            Check("hud: escape shows the result panel with ESCAPED, the haul lines and the restart hint",
                hm.Ended && hm.run.end == JunkyardEnd.Escaped && hud.resultPanel.activeSelf
                && hud.resultTitleText.text == "ESCAPED" && hud.resultBodyText.text.Contains("Scrap " + hm.haul.scrap)
                && hud.resultBodyText.text.Contains("Fuel cells " + hm.haul.fuelCells)
                && hud.resultBodyText.text.Contains("Haul saved to stash.") && hud.resultBodyText.text.Contains("Press Enter")
                && !hud.progressRoot.activeSelf);
            Check("hud: after the run ends the objectives panel stays up with the restart hint",
                hud.objectivesPanel.activeSelf && hud.goalText.text == "Run over - press Enter for a new run"
                && hud.step1Text.text == "1. Read the result panel for your haul"
                && hud.step2Text.text == "2. Press Enter to start a new run",
                "goal=\"" + hud.goalText.text + "\"");

            // Crusher warning and slam on the HUD.
            var cm = new JunkyardModel(SaveRules.NewGame(), 44);
            cm.Warp(JunkyardLayout.SectionCenter(1), 0f);
            Step(cm, Idle, 80.5);
            hud.Refresh(cm);
            bool warnOn = !cm.Ended && hud.warningText.gameObject.activeSelf && hud.warningText.text == "CRUSHER WARNING - SECTION 1";
            Step(cm, Idle, 6.4); // 86.9 s
            hud.Refresh(cm);
            bool stillWarn = !cm.Ended && hud.warningText.gameObject.activeSelf && hud.warningText.text == "CRUSHER WARNING - SECTION 1";
            cm.Tick(0.2, Idle); // 87.1 s: slam
            hud.Refresh(cm);
            Check("hud: crusher warning shows, then the slam ends the run with CRUSHER SLAM and Haul lost",
                warnOn && stillWarn && cm.Ended && cm.run.end == JunkyardEnd.Crusher && hud.resultPanel.activeSelf
                && hud.resultTitleText.text == "CRUSHER SLAM" && hud.resultBodyText.text.Contains("Haul lost.")
                && hud.crusherText.text == "CRUSHER: SLAM" && !hud.warningText.gameObject.activeSelf);

            // Controller copies model state to the scene objects (edit mode, no play).
            var vm = new JunkyardModel(SaveRules.NewGame(), 45);
            run.model = vm;
            run.ApplyModel();
            Check("controller: spawn is copied to the Player transform",
                Near(player.transform.position.x, JunkyardLayout.SpawnX) && Near(player.transform.position.z, JunkyardLayout.SpawnZ));
            JunkNodeState vn = vm.Nodes[5];
            SalvageNode(vm, vn);
            vm.Scavengers[0].alive = false;
            vm.Scavengers[0].health = 0;
            vm.Scavengers[1].x += 2f;
            float movedX = vm.Scavengers[1].x;
            run.ApplyModel();
            Check("controller: a taken node is hidden, other nodes stay, a dead scavenger is hidden, a live one moves",
                !run.nodeObjects[5].activeSelf && run.nodeObjects[4].activeSelf && run.nodeObjects[6].activeSelf
                && !run.scavengerObjects[0].activeSelf && run.scavengerObjects[1].activeSelf
                && Near(run.scavengerObjects[1].transform.position.x, movedX));
            Check("controller: the crusher is placed over the current section at the model height",
                Near(run.crusher.position.x, JunkyardLayout.SectionCenter(CrusherRules.SectionAt(vm.run.time)))
                && Near(run.crusher.position.y, JunkyardRunController.CrusherY(vm.run.time)));

            // Pilot mech: built in code from the save, parked at the bay, then carried by the pilot once mounted.
            run.EnsureMech();
            Check("controller: pilot mech is built in code (8 boxes, 4 tier materials, no colliders) and parked at the truck bay",
                run.mechView != null && run.mechView.Boxes.Count == Breachline.Garage.BoxMechView.BoxCount
                && run.mechView.transform.childCount == Breachline.Garage.BoxMechView.BoxCount
                && run.mechView.tierMaterials != null && run.mechView.tierMaterials.Length == 4 && run.mechView.tierMaterials[0] != null
                && Near(run.mechView.transform.position.x, JunkyardModel.MechX) && Near(run.mechView.transform.position.z, JunkyardModel.MechZ)
                && run.mechView.Boxes[0].go.GetComponent<Collider>() == null && PilotHidden(player, false));
            vm.Warp(JunkyardModel.MechX - 2.9f, JunkyardModel.MechZ);
            Step(vm, HoldMount, 1.1);
            run.ApplyModel();
            Check("controller: mounted, the mech moves to the player and the pilot body is hidden",
                vm.mounted && Near(run.mechView.transform.position.x, vm.playerX) && Near(run.mechView.transform.position.z, vm.playerZ)
                && PilotHidden(player, true),
                "mech at " + run.mechView.transform.position.x.ToString("0.00") + "," + run.mechView.transform.position.z.ToString("0.00"));
            var fresh = new JunkyardModel(SaveRules.NewGame(), 47);
            run.model = fresh;
            run.ApplyModel();
            Check("controller: a fresh run is on foot again, the pilot is shown and the mech is parked at the bay",
                !fresh.mounted && PilotHidden(player, false)
                && Near(run.mechView.transform.position.x, JunkyardModel.MechX) && Near(run.mechView.transform.position.z, JunkyardModel.MechZ));

            // Leave no dirty scene behind.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }
    }
}
