// Junkyard run model (planning/Junkyard.md 1.2-1.9): player on foot, junk nodes, scavengers,
// crusher, 10:00 clock, exit truck and payout. Plain C#, no UnityEngine types.
// The view is JunkyardRunController (scene objects and input) and JunkyardHud (uGUI).
// Guesses: see planning/32-decisions-log.md (T12 rows).

using System;
using System.Collections.Generic;
using Breachline.Garage;
using Breachline.Rules;

namespace Breachline.Junkyard
{
    public struct JunkyardInput
    {
        public float moveX;
        public float moveZ;
        public bool holdSalvage;
        public bool holdExit;
        public bool holdMount; // the same E key as holdExit; the model picks the truck or the mech
        public bool shoot;
    }

    public class JunkyardModel
    {
        public const double ShotConeDegrees = 30.0; // guess: pistol hits within 30 degrees of the aim
        public const double MessageSeconds = 4.0;   // how long a message stays on the HUD

        // Mount rule (guess, T41 follow-up): the pilot starts on foot and may mount the pilot's mech
        // parked north of the exit truck bay. Hold E within reach for 1 s; mounting is one way and the
        // rest of the run is played in the mech at the mech's legs speed. The mech is parked off the
        // truck reach, so the same E key never exits and mounts at once.
        public const double MountHoldSeconds = 1.0;
        public const float MechReach = 3.5f;
        public const float MechX = -5f;
        public const float MechZ = 8f;
        public const float MechHalfX = 1.5f;
        public const float MechHalfZ = 1.5f;
        public const float MountedPadding = 0.8f; // a mounted mech keeps more space from walls, cover and the truck

        public readonly JunkyardRun run = new JunkyardRun();
        public readonly Bag bag;
        public readonly Haul haul = new Haul();
        public readonly SalvageHold hold = new SalvageHold();
        public readonly SaveData Save;

        public readonly JunkNodeState[] Nodes;
        public readonly ScavengerState[] Scavengers;
        public readonly JunkyardCover[] Cover;
        public readonly Rng Rng;

        public float playerX;
        public float playerZ;
        public float aimX = 1f;
        public float aimZ = 0f;
        public float playerHealth = JunkyardRules.PlayerHealth;
        public float shootCooldown;
        public bool mounted;       // pilot is in the mech: mech legs speed and mech body size
        public float mountProgress; // seconds of hold E by the mech, 0..MountHoldSeconds
        public float mechSpeed;    // legs speed of the save's mech (5 / 6 / 7 / 8 m/s)
        public bool dead;
        public bool paidOut;
        public bool lastShotHit;
        public bool lastShotKilled;
        public string message = "";
        public double messageAt = -100;
        public JunkNodeState holdNode;
        public JunkNodeState lastNode;
        public NodeReward lastReward;

        float holdStartX;
        float holdStartZ;

        public JunkyardModel(SaveData save, int seed, int bagCapacity = Bag.BaseSlots)
        {
            Save = save ?? SaveRules.NewGame();
            Rng = new Rng(seed);
            bag = new Bag(bagCapacity);
            Nodes = JunkyardLayout.BuildNodes();
            Scavengers = JunkyardLayout.BuildScavengers();
            Cover = JunkyardLayout.BuildCover();
            playerX = JunkyardLayout.SpawnX;
            playerZ = JunkyardLayout.SpawnZ;
            playerHealth = JunkyardRules.PlayerHealth;
            mechSpeed = SaveRules.BuildMech(Save).Speed;
        }

        public bool Ended => run.Ended || dead;
        public bool HaulSaved => run.end == JunkyardEnd.Escaped;
        public int PlayerHealthInt => (int)Math.Ceiling(playerHealth - 1e-4);

        public string ResultTitle
        {
            get
            {
                if (run.end == JunkyardEnd.Escaped) return "ESCAPED";
                if (run.end == JunkyardEnd.Crusher) return "CRUSHER SLAM";
                if (run.end == JunkyardEnd.Timeout) return "GATE CLOSED";
                if (dead) return "YOU DIED";
                return "";
            }
        }

        // ----- Objective panel (upper left of the HUD, always shown while the scene is loaded) -----

        /// <summary>The current goal line for the objectives panel.</summary>
        public string GoalText()
        {
            if (Ended) return "Run over - press Enter for a new run";
            if (bag.used >= bag.capacity) return "Leave by the exit truck with your full bag";
            return "Salvage junk and leave by the exit truck";
        }

        /// <summary>The next step line for the objectives panel.</summary>
        public string NextStep1()
        {
            if (Ended) return "Read the result panel for your haul";
            if (NearTruck()) return "Hold E here for 5 s to leave with the haul";
            if (bag.used >= bag.capacity) return "Bag is full - walk to the exit truck";
            if (hold.active) return "Keep holding F to finish salvaging";
            if (NearestNode() != null) return "Hold F for 2.5 s to salvage this junk pile";
            if (!mounted && NearMech()) return "Hold E for 1 s to mount the mech (optional)";
            return "Walk to a junk pile and hold F for 2.5 s to salvage";
        }

        /// <summary>The second next step line for the objectives panel.</summary>
        public string NextStep2()
        {
            if (Ended) return "Press Enter to start a new run";
            if (NearTruck()) return bag.used >= bag.capacity
                ? "Your bag is full - leave now to keep the haul"
                : "Or move away and salvage more junk first";
            if (bag.used >= bag.capacity) return "Hold E at the truck for 5 s to leave";
            return "Then hold E at the exit truck for 5 s to leave";
        }

        public List<string> SummaryLines()
        {
            var lines = new List<string>();
            lines.Add("Scrap " + haul.scrap);
            lines.Add("Fuel cells " + haul.fuelCells);
            lines.Add("Repair kits " + haul.repairKits);
            lines.Add("Parts " + (haul.parts.Count == 0 ? "none" : string.Join(", ", haul.parts.ToArray())));
            lines.Add(HaulSaved ? "Haul saved to stash." : "Haul lost.");
            return lines;
        }

        /// <summary>Place the player body (tests). Keeps it inside the walls.</summary>
        public void Warp(float x, float z)
        {
            playerX = x;
            playerZ = z;
            ClampPlayer();
        }

        public bool NearTruck()
        {
            float dx = playerX - JunkyardLayout.TruckX;
            float dz = playerZ - JunkyardLayout.TruckZ;
            return dx * dx + dz * dz <= JunkyardLayout.TruckReach * JunkyardLayout.TruckReach;
        }

        /// <summary>True when the pilot is within mount reach of the parked mech.</summary>
        public bool NearMech()
        {
            float dx = playerX - MechX;
            float dz = playerZ - MechZ;
            return dx * dx + dz * dz <= MechReach * MechReach;
        }

        /// <summary>Move speed: mech legs speed when mounted, 5 m/s on foot.</summary>
        public float MoveSpeed
        {
            get { return mounted && mechSpeed > 0f ? mechSpeed : (float)JunkyardRules.PlayerSpeed; }
        }

        /// <summary>Advance the run by dt seconds with the given input.</summary>
        public void Tick(double dt, JunkyardInput input)
        {
            if (dt < 0) dt = 0;
            if (Ended) return;

            // 1. Run clock: the gate closes at 10:00.
            run.Tick(dt);
            if (run.end == JunkyardEnd.Timeout)
            {
                GarageRules.AbandonHaul(bag);
                return;
            }

            // 2. Player: 5 m/s on foot, mech legs speed once mounted.
            float mx = input.moveX;
            float mz = input.moveZ;
            double len = Math.Sqrt(mx * (double)mx + mz * (double)mz);
            if (len > 1.0) { mx = (float)(mx / len); mz = (float)(mz / len); len = 1.0; }
            if (len > 0.001)
            {
                aimX = (float)(mx / len);
                aimZ = (float)(mz / len);
                float step = (float)(MoveSpeed * dt);
                MovePlayer(mx / (float)len * step, mz / (float)len * step);
            }

            // 3. Crusher slam on its section pad ends the run.
            int playerSection = JunkyardLayout.SectionOf(playerX, playerZ);
            if (run.OnCrusherSlam(playerSection, playerSection != 0))
            {
                EndHold();
                GarageRules.AbandonHaul(bag);
                return;
            }

            // 4. Scavengers: walk toward the player, 10 HP/s within 2 m.
            TickScavengers(dt);
            if (playerHealth <= 0)
            {
                playerHealth = 0;
                dead = true;
                EndHold();
                GarageRules.AbandonHaul(bag);
                return;
            }

            // 5. Pistol: 20 damage, 2 shots per second, 30 m range.
            if (shootCooldown > 0) shootCooldown -= (float)dt;
            if (input.shoot && shootCooldown <= 0)
            {
                shootCooldown = (float)(1.0 / JunkyardRules.PistolShotsPerSecond);
                Shoot();
            }

            // 6. Salvage hold: F for 2.5 s, cancel on release or on a move of more than 0.5 m.
            TickSalvage(dt, input.holdSalvage);

            // 6b. Mount: hold E within reach of the mech for 1 s. One way for the rest of the run.
            TickMount(dt, input.holdMount);

            // 7. Exit truck: hold 5 s near the truck.
            if (input.holdExit && NearTruck())
            {
                if (run.HoldExit(dt, true))
                {
                    EndHold();
                    GarageRules.PayoutJunkyard(Save, haul, bag);
                    paidOut = true;
                }
            }
            else
            {
                run.HoldExit(dt, false);
            }
        }

        // ----- Player movement -----

        void MovePlayer(float dx, float dz)
        {
            // Move one axis at a time: a solid cover wall, pad block or the truck blocks that axis,
            // so the player stops at its face and can still slide along it.
            float nx = playerX + dx;
            if (!BlockedAt(nx, playerZ)) playerX = nx;
            float nz = playerZ + dz;
            if (!BlockedAt(playerX, nz)) playerZ = nz;
            ClampPlayer();
        }

        /// <summary>True when the player body (radius 0.4) at (x, z) overlaps a solid truck or cover box.</summary>
        public bool BlockedAt(float x, float z)
        {
            if (InsideTruck(x, z)) return true;
            if (!mounted && InsideParkedMech(x, z)) return true;
            float r = JunkyardLayout.PlayerRadius + (mounted ? MountedPadding : 0f);
            for (int i = 0; i < Cover.Length; i++)
            {
                JunkyardCover c = Cover[i];
                float dx = Math.Abs(x - c.x) - c.sizeX * 0.5f;
                float dz = Math.Abs(z - c.z) - c.sizeZ * 0.5f;
                if (dx < 0f) dx = 0f;
                if (dz < 0f) dz = 0f;
                if (dx * dx + dz * dz < r * r) return true;
            }
            return false;
        }

        void ClampPlayer()
        {
            float m = JunkyardLayout.GroundMargin + (mounted ? MountedPadding : 0f);
            if (playerX < JunkyardLayout.GroundMinX + m) playerX = JunkyardLayout.GroundMinX + m;
            if (playerX > JunkyardLayout.GroundMaxX - m) playerX = JunkyardLayout.GroundMaxX - m;
            if (playerZ < -JunkyardLayout.GroundHalfZ + m) playerZ = -JunkyardLayout.GroundHalfZ + m;
            if (playerZ > JunkyardLayout.GroundHalfZ - m) playerZ = JunkyardLayout.GroundHalfZ - m;
        }

        bool InsideTruck(float x, float z)
        {
            float pad = JunkyardLayout.PlayerRadius + (mounted ? MountedPadding : 0f);
            float halfX = JunkyardLayout.TruckSizeX * 0.5f + pad;
            float halfZ = JunkyardLayout.TruckSizeZ * 0.5f + pad;
            return Math.Abs(x - JunkyardLayout.TruckX) < halfX && Math.Abs(z - JunkyardLayout.TruckZ) < halfZ;
        }

        /// <summary>The parked mech is solid for the pilot on foot.</summary>
        static bool InsideParkedMech(float x, float z)
        {
            float halfX = MechHalfX + JunkyardLayout.PlayerRadius;
            float halfZ = MechHalfZ + JunkyardLayout.PlayerRadius;
            return Math.Abs(x - MechX) < halfX && Math.Abs(z - MechZ) < halfZ;
        }

        // ----- Mount -----

        void TickMount(double dt, bool holding)
        {
            if (mounted)
            {
                mountProgress = 0f;
                return;
            }
            if (!holding || !NearMech() || NearTruck())
            {
                mountProgress = 0f;
                return;
            }
            mountProgress += (float)dt;
            if (mountProgress < MountHoldSeconds - 0.0001f) return; // float sums of 0.1 s ticks land at 0.99999994
            mounted = true;
            mountProgress = 0f;
            SetMessage("Mech mounted");
        }

        // ----- Scavengers -----

        void TickScavengers(double dt)
        {
            for (int i = 0; i < Scavengers.Length; i++)
            {
                ScavengerState s = Scavengers[i];
                if (!s.alive) continue;
                float dx = playerX - s.x;
                float dz = playerZ - s.z;
                float d = (float)Math.Sqrt(dx * dx + dz * dz);
                if (d <= 0.0001f) continue;
                if (d <= (float)JunkyardRules.ScavengerRange + 1e-4f)
                    playerHealth -= (float)(JunkyardRules.ScavengerDamagePerSecond * dt);
                if (d > JunkyardLayout.ScavengerStopRange && d <= JunkyardLayout.ScavengerAggroRange)
                {
                    float step = (float)(JunkyardRules.ScavengerSpeed * dt);
                    float room = d - JunkyardLayout.ScavengerStopRange;
                    if (step > room) step = room;
                    s.x += dx / d * step;
                    s.z += dz / d * step;
                }
            }
        }

        /// <summary>Fire one pistol shot at the nearest living scavenger in range and in the aim cone.</summary>
        public bool Shoot()
        {
            double cone = Math.Cos(ShotConeDegrees * Math.PI / 180.0);
            ScavengerState best = null;
            float bestD = float.MaxValue;
            for (int i = 0; i < Scavengers.Length; i++)
            {
                ScavengerState s = Scavengers[i];
                if (!s.alive) continue;
                float dx = s.x - playerX;
                float dz = s.z - playerZ;
                float d = (float)Math.Sqrt(dx * dx + dz * dz);
                if (d > JunkyardRules.PistolRange) continue;
                if (d > 0.0001f)
                {
                    double dot = (dx / d) * aimX + (dz / d) * aimZ;
                    if (dot < cone) continue;
                }
                if (d < bestD) { bestD = d; best = s; }
            }
            lastShotHit = best != null;
            lastShotKilled = false;
            if (best == null) return false;
            best.health -= JunkyardRules.PistolDamage;
            if (best.health <= 0)
            {
                best.health = 0;
                best.alive = false;
                lastShotKilled = true;
            }
            return true;
        }

        // ----- Salvage -----

        void TickSalvage(double dt, bool holding)
        {
            if (!hold.active)
            {
                if (!holding) return;
                JunkNodeState node = NearestNode();
                if (node == null) return;
                hold.Start(node.slots);
                holdNode = node;
                holdStartX = playerX;
                holdStartZ = playerZ;
            }

            float dx = playerX - holdStartX;
            float dz = playerZ - holdStartZ;
            bool movedTooFar = Math.Sqrt(dx * dx + dz * dz) > JunkyardRules.SalvageCancelMove + 1e-5;

            SalvageResult result = hold.Tick(dt, holding, movedTooFar, bag);
            if (result == SalvageResult.InProgress) return;

            JunkNodeState current = holdNode;
            holdNode = null;
            if (result == SalvageResult.Done && current != null)
            {
                CompleteSalvage(current);
            }
            else if (result == SalvageResult.BagFull)
            {
                SetMessage(JunkyardRules.BagFullMessage);
            }
        }

        JunkNodeState NearestNode()
        {
            JunkNodeState best = null;
            float bestD = float.MaxValue;
            float reach = JunkyardLayout.NodeReach;
            for (int i = 0; i < Nodes.Length; i++)
            {
                JunkNodeState n = Nodes[i];
                if (n.taken) continue;
                float dx = n.x - playerX;
                float dz = n.z - playerZ;
                float d = (float)Math.Sqrt(dx * dx + dz * dz);
                if (d <= reach && d < bestD) { bestD = d; best = n; }
            }
            return best;
        }

        void CompleteSalvage(JunkNodeState node)
        {
            NodeReward reward = JunkyardRules.RollNode(node.type, Rng);
            node.taken = true;
            node.reward = reward;
            haul.scrap += reward.scrap;
            haul.fuelCells += reward.fuelCells;
            haul.repairKits += reward.repairKits;
            string partId = null;
            if (reward.kind == NodeRewardKind.Part)
            {
                partId = RollPartId(reward.partTier, Rng);
                node.partId = partId;
                haul.parts.Add(partId);
            }
            lastNode = node;
            lastReward = reward;
            SetMessage("Salvaged " + RewardLabel(reward, partId));
        }

        /// <summary>Part reward roll: 5 kinds at 20% each; weapon slot and Phase A family 50/50 (T02 row 16).</summary>
        public static string RollPartId(PartTier tier, Rng rng)
        {
            int kind = rng.Range(0, ArenaRules.PrizePartKinds);
            PartDef part;
            switch (kind)
            {
                case 0: part = new PartDef(PartSlot.Chassis, tier); break;
                case 1: part = new PartDef(PartSlot.Core, tier); break;
                case 2: part = new PartDef(PartSlot.Legs, tier); break;
                case 3: part = new PartDef(PartSlot.Arms, tier); break;
                default:
                    PartSlot slot = rng.Chance(0.5) ? PartSlot.WeaponL : PartSlot.WeaponR;
                    WeaponFamily family = rng.Chance(0.5) ? WeaponFamily.MachineGun : WeaponFamily.ScatterCannon;
                    part = new PartDef(slot, tier, family);
                    break;
            }
            return part.Id;
        }

        public static string RewardLabel(NodeReward reward, string partId)
        {
            switch (reward.kind)
            {
                case NodeRewardKind.Scrap: return reward.scrap + " scrap";
                case NodeRewardKind.FuelCell: return reward.fuelCells + (reward.fuelCells == 1 ? " fuel cell" : " fuel cells");
                case NodeRewardKind.RepairKit: return reward.repairKits + (reward.repairKits == 1 ? " repair kit" : " repair kits");
                case NodeRewardKind.Part:
                    if (PartRules.TryParsePart(partId, out PartDef part)) return GarageModel.PartLabel(part);
                    return "part";
                default: return "";
            }
        }

        // ----- Messages and run end -----

        void SetMessage(string text)
        {
            message = text;
            messageAt = run.time;
        }

        /// <summary>Message shown on the HUD: empty when old or when the result panel is up.</summary>
        public string VisibleMessage()
        {
            if (Ended || message.Length == 0) return "";
            return run.time - messageAt <= MessageSeconds ? message : "";
        }

        void EndHold()
        {
            hold.active = false;
            hold.progress = 0;
            holdNode = null;
        }

        public static string ClockText(double secondsLeft)
        {
            int s = (int)Math.Ceiling(secondsLeft - 1e-9);
            if (s < 0) s = 0;
            return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        }
    }
}
