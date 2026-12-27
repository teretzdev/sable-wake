// Rival pilots and the rival brain (T34).
// Source: planning/Arena.md, planning/Game Design Document.md, design doc sections 5.4 and 11.
// Plain C#, no UnityEngine types. The arena view (ArenaMatch) calls Decide about 5 times a second.

using System;
using System.Collections.Generic;
using Breachline.Rules;

namespace Breachline.Arena
{
    public enum RivalStyle { Brawler, Skirmisher, Bombardier, Sniper }

    /// <summary>One rival pilot: name, league, style, mech build and weapons.</summary>
    public class RivalDefinition
    {
        public string name;
        public int league;          // index into ArenaRules.Leagues
        public RivalStyle style;
        public PartTier tier;
        public WeaponFamily weaponL;
        public WeaponFamily weaponR;
        public int rating;

        /// <summary>Build the rival mech: all 6 parts at one tier, with its two weapons.</summary>
        public Mech BuildMech()
        {
            var m = new Mech();
            m.Equip(new PartDef(PartSlot.Chassis, tier));
            m.Equip(new PartDef(PartSlot.Core, tier));
            m.Equip(new PartDef(PartSlot.Legs, tier));
            m.Equip(new PartDef(PartSlot.Arms, tier));
            m.Equip(new PartDef(PartSlot.WeaponL, tier, weaponL));
            m.Equip(new PartDef(PartSlot.WeaponR, tier, weaponR));
            return m;
        }
    }

    /// <summary>League skill row (design doc section 5.4).</summary>
    public class LeagueSkill
    {
        public int league;
        public double reactionDelay;      // s
        public double aimErrorDegrees;    // +/- degrees
        public double heatStopPercent;    // stop firing at this heat (100 = only at overheat)
        public bool usesCover;            // moves to the nearest pillar while cooling
        public bool dodgesHeavyShots;     // Prime Circuit and Championship
        public bool flanksAndKeepsCover;  // Prime Circuit and Championship
        public bool baitsOverheat;        // Championship
        public bool predictsDash;         // Championship
        public bool usesOverdrive;        // Championship
    }

    public class RivalWeapon
    {
        public WeaponDef def;
        public PartTier tier;
        public WeaponHeat heat = new WeaponHeat();
        public double cooldown;   // seconds until the next shot (includes a rail charge)

        public double Damage => def != null ? def.BaseDamagePerShot * PartRules.WeaponMultiplier(tier) : 0;
        public bool Locked => heat.locked;
    }

    /// <summary>Rival state the brain reads and changes (positions are on the XZ floor plane).</summary>
    public class RivalState
    {
        public double x, z;
        public double health, maxHealth;
        public double energy, maxEnergy;
        public double speed;          // legs speed, m/s
        public double punchDamage;
        public RivalWeapon left;
        public RivalWeapon right;
        public double punchCooldown;
        public double dashCooldown;
    }

    /// <summary>What the rival sees of the player and the arena.</summary>
    public class RivalView
    {
        public double playerX, playerZ;
        public double playerVx, playerVz;
        public double playerHealth, playerMaxHealth;
        public bool hasLineOfSight;
        public bool playerHeavyShotIncoming; // rail aim line points at the rival, or a rocket is within 15 m
        public bool playerIsDashing;
        public double playerGunHeat;         // heat of the gun the player is firing (0 when unknown)
        public bool playerGunLocked;
        public bool hasPillar;
        public double pillarX, pillarZ;
        public double sightLine;             // longest sight line from the rival's spot, metres

        public double DistanceTo(RivalState self)
        {
            double dx = playerX - self.x;
            double dz = playerZ - self.z;
            return Math.Sqrt(dx * dx + dz * dz);
        }
    }

    public class RivalDecision
    {
        public double moveX, moveZ;     // desired move direction: length 0 (hold) or 1
        public bool fireL, fireR;
        public bool punch;
        public bool jump, dash;
        public double dashX, dashZ;
        public bool useOverdrive;
        public double aimErrorDegrees;
        public double leadX, leadZ;     // aim lead in metres (velocity x 0.3 s for Championship)
        public bool holdFire;           // bait the player's overheat
    }

    public class RivalBrainState
    {
        public double strafeDir = 1;
        public double strafeTimer;
        public double reactionTimer = -1; // < 0: no danger pending
        public bool dangerActive;
        public bool overdriveUsed;
        public double overdriveLeft;
    }

    public static class RivalRoster
    {
        public static readonly RivalDefinition[] All = new RivalDefinition[]
        {
            new RivalDefinition { name = "Rustfang", league = 0, style = RivalStyle.Brawler, tier = PartTier.Common, weaponL = WeaponFamily.MachineGun, weaponR = WeaponFamily.ScatterCannon, rating = 12 },
            new RivalDefinition { name = "Grease Trap", league = 0, style = RivalStyle.Skirmisher, tier = PartTier.Common, weaponL = WeaponFamily.MachineGun, weaponR = WeaponFamily.ScatterCannon, rating = 12 },
            new RivalDefinition { name = "Soot King", league = 0, style = RivalStyle.Bombardier, tier = PartTier.Common, weaponL = WeaponFamily.RocketPod, weaponR = WeaponFamily.MachineGun, rating = 12 },
            new RivalDefinition { name = "Volt Hound", league = 1, style = RivalStyle.Skirmisher, tier = PartTier.Uncommon, weaponL = WeaponFamily.PlasmaRepeater, weaponR = WeaponFamily.MachineGun, rating = 18 },
            new RivalDefinition { name = "Cinder Jack", league = 1, style = RivalStyle.Brawler, tier = PartTier.Uncommon, weaponL = WeaponFamily.ScatterCannon, weaponR = WeaponFamily.MachineGun, rating = 18 },
            new RivalDefinition { name = "Pylon", league = 1, style = RivalStyle.Sniper, tier = PartTier.Uncommon, weaponL = WeaponFamily.RailCannon, weaponR = WeaponFamily.Autocannon, rating = 18 },
            new RivalDefinition { name = "Longspur", league = 2, style = RivalStyle.Sniper, tier = PartTier.Rare, weaponL = WeaponFamily.RailCannon, weaponR = WeaponFamily.Autocannon, rating = 30 },
            new RivalDefinition { name = "Gutter", league = 2, style = RivalStyle.Skirmisher, tier = PartTier.Rare, weaponL = WeaponFamily.PlasmaRepeater, weaponR = WeaponFamily.MachineGun, rating = 30 },
            new RivalDefinition { name = "Mudslinger", league = 2, style = RivalStyle.Bombardier, tier = PartTier.Rare, weaponL = WeaponFamily.RocketPod, weaponR = WeaponFamily.Autocannon, rating = 30 },
            new RivalDefinition { name = "Big Mama", league = 3, style = RivalStyle.Bombardier, tier = PartTier.Epic, weaponL = WeaponFamily.RocketPod, weaponR = WeaponFamily.PlasmaRepeater, rating = 48 },
            new RivalDefinition { name = "Ironjaw", league = 3, style = RivalStyle.Brawler, tier = PartTier.Epic, weaponL = WeaponFamily.ScatterCannon, weaponR = WeaponFamily.MachineGun, rating = 48 },
            new RivalDefinition { name = "Deadeye", league = 3, style = RivalStyle.Sniper, tier = PartTier.Epic, weaponL = WeaponFamily.RailCannon, weaponR = WeaponFamily.Autocannon, rating = 48 },
            new RivalDefinition { name = "Static", league = 3, style = RivalStyle.Skirmisher, tier = PartTier.Epic, weaponL = WeaponFamily.PlasmaRepeater, weaponR = WeaponFamily.MachineGun, rating = 48 },
        };

        public static RivalDefinition Find(string name)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].name == name) return All[i];
            return null;
        }

        public static List<RivalDefinition> ForLeague(int league)
        {
            var list = new List<RivalDefinition>();
            for (int i = 0; i < All.Length; i++)
                if (All[i].league == league) list.Add(All[i]);
            return list;
        }

        public static RivalDefinition ForLeagueAndStyle(int league, RivalStyle style)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].league == league && All[i].style == style) return All[i];
            return null;
        }

        /// <summary>Pick a random rival of the league (null when the league is unknown).</summary>
        public static RivalDefinition Pick(int league, Rng rng)
        {
            List<RivalDefinition> list = ForLeague(league);
            if (list.Count == 0) return null;
            int index = rng != null ? rng.Range(0, list.Count) : 0;
            return list[index];
        }
    }

    public static class RivalBrain
    {
        /// <summary>The league skill table from design doc section 5.4.</summary>
        public static readonly LeagueSkill[] Skills = new LeagueSkill[]
        {
            new LeagueSkill { league = 0, reactionDelay = 0.8, aimErrorDegrees = 8, heatStopPercent = 100, usesCover = false, dodgesHeavyShots = false, flanksAndKeepsCover = false, baitsOverheat = false, predictsDash = false, usesOverdrive = false },
            new LeagueSkill { league = 1, reactionDelay = 0.55, aimErrorDegrees = 4, heatStopPercent = 85, usesCover = true, dodgesHeavyShots = false, flanksAndKeepsCover = false, baitsOverheat = false, predictsDash = false, usesOverdrive = false },
            new LeagueSkill { league = 2, reactionDelay = 0.35, aimErrorDegrees = 2, heatStopPercent = 80, usesCover = true, dodgesHeavyShots = true, flanksAndKeepsCover = true, baitsOverheat = false, predictsDash = false, usesOverdrive = false },
            new LeagueSkill { league = 3, reactionDelay = 0.25, aimErrorDegrees = 1, heatStopPercent = 75, usesCover = true, dodgesHeavyShots = true, flanksAndKeepsCover = true, baitsOverheat = true, predictsDash = true, usesOverdrive = true },
        };

        public static LeagueSkill Skill(int league)
        {
            if (league < 0 || league >= Skills.Length) return Skills[0];
            return Skills[league];
        }

        public static RivalState MakeState(RivalDefinition rival)
        {
            Mech mech = rival.BuildMech();
            var state = new RivalState
            {
                maxHealth = mech.Health,
                health = mech.Health,
                maxEnergy = mech.Energy,
                energy = mech.Energy,
                speed = mech.Speed,
                punchDamage = mech.Punch,
            };
            state.left = new RivalWeapon { def = WeaponCatalog.Get(rival.weaponL), tier = rival.tier };
            state.right = new RivalWeapon { def = WeaponCatalog.Get(rival.weaponR), tier = rival.tier };
            return state;
        }

        // ----- Style bands (design doc section 5.4) -----

        public const double BrawlerBand = 12;
        public const double SkirmisherHold = 30;
        public const double SkirmisherBackOff = 20;
        public const double SkirmisherDashAway = 12;
        public const double BombardierHold = 40;
        public const double BombardierMinFire = 20;
        public const double SniperMinRange = 55;
        public const double SniperBackOff = 25;
        public const double SniperSightLine = 50;

        /// <summary>
        /// One brain step (call about 5 times a second). Fills the decision for this step and
        /// advances the timers and energy on self and brain.
        /// </summary>
        public static RivalDecision Decide(RivalState self, RivalView view, RivalDefinition rival, LeagueSkill skill,
            RivalBrainState brain, double dt, Rng rng)
        {
            var d = new RivalDecision();
            if (self == null || view == null || rival == null || brain == null) return d;
            if (skill == null) skill = Skill(rival.league);
            if (dt < 0) dt = 0;

            // Advance timers.
            if (self.punchCooldown > 0) self.punchCooldown = Math.Max(0, self.punchCooldown - dt);
            if (self.dashCooldown > 0) self.dashCooldown = Math.Max(0, self.dashCooldown - dt);
            if (brain.overdriveLeft > 0) brain.overdriveLeft = Math.Max(0, brain.overdriveLeft - dt);
            if (self.left != null) TickWeapon(self.left, dt);
            if (self.right != null) TickWeapon(self.right, dt);

            double dx = view.playerX - self.x;
            double dz = view.playerZ - self.z;
            double dist = Math.Sqrt(dx * dx + dz * dz);
            double tx = dist > 1e-6 ? dx / dist : 0;
            double tz = dist > 1e-6 ? dz / dist : 0;
            double px = -tz, pz = tx; // sideways (strafe) direction

            // Strafe direction: changes every 1.5 to 3 seconds. Brawlers never strafe.
            if (rival.style != RivalStyle.Brawler)
            {
                brain.strafeTimer -= dt;
                if (brain.strafeTimer <= 0)
                {
                    brain.strafeTimer = rng != null ? 1.5 + rng.Next01() * 1.5 : 2.0;
                    double pick = rng != null ? rng.Next01() : 0;
                    brain.strafeDir = pick < 0.5 ? -1 : 1;
                }
            }
            else
            {
                brain.strafeDir = 0;
            }

            // ----- Pick a move (design doc 5.4 step 2 and the style rules) -----
            switch (rival.style)
            {
                case RivalStyle.Brawler:
                    if (dist > 4) { d.moveX = tx; d.moveZ = tz; }
                    break;

                case RivalStyle.Skirmisher:
                    if (dist < SkirmisherDashAway && self.dashCooldown <= 0 && self.energy >= ArenaRules.DashEnergy)
                    {
                        d.dash = true;
                        d.dashX = -tx;
                        d.dashZ = -tz;
                        self.energy -= ArenaRules.DashEnergy;
                        self.dashCooldown = ArenaRules.DashCooldown;
                    }
                    if (dist < SkirmisherBackOff)
                    {
                        d.moveX = -tx + px * brain.strafeDir * 0.5;
                        d.moveZ = -tz + pz * brain.strafeDir * 0.5;
                    }
                    else if (dist > SkirmisherHold + 5)
                    {
                        d.moveX = tx * 0.6 + px * brain.strafeDir * 0.6;
                        d.moveZ = tz * 0.6 + pz * brain.strafeDir * 0.6;
                    }
                    else
                    {
                        d.moveX = px * brain.strafeDir;
                        d.moveZ = pz * brain.strafeDir;
                    }
                    break;

                case RivalStyle.Bombardier:
                    if (Cooling(self, skill) && view.hasPillar)
                    {
                        MoveTo(self, view.pillarX, view.pillarZ, d);
                    }
                    else if (dist < 35)
                    {
                        d.moveX = -tx;
                        d.moveZ = -tz;
                    }
                    else if (dist > 50)
                    {
                        d.moveX = tx;
                        d.moveZ = tz;
                    }
                    else
                    {
                        d.moveX = px * brain.strafeDir * 0.5;
                        d.moveZ = pz * brain.strafeDir * 0.5;
                    }
                    break;

                case RivalStyle.Sniper:
                    if (dist < SniperBackOff)
                    {
                        d.moveX = -tx;
                        d.moveZ = -tz;
                    }
                    else if (!view.hasLineOfSight || view.sightLine < SniperSightLine || dist > 75)
                    {
                        d.moveX = tx;
                        d.moveZ = tz;
                    }
                    else
                    {
                        d.moveX = px * brain.strafeDir * 0.35;
                        d.moveZ = pz * brain.strafeDir * 0.35;
                    }
                    break;
            }
            ClampMove(d);

            // ----- Fire (design doc 5.4 steps 3 and 4) -----
            bool bait = skill.baitsOverheat && view.playerGunHeat >= 80 && !view.playerGunLocked && dist <= 20;
            if (bait)
            {
                d.holdFire = true;
            }
            else if (view.hasLineOfSight)
            {
                d.fireL = CanFire(self.left, rival.style, skill, dist, view);
                d.fireR = CanFire(self.right, rival.style, skill, dist, view);
            }

            // ----- React to danger (step 5) -----
            if (view.playerHeavyShotIncoming)
            {
                if (!brain.dangerActive)
                {
                    brain.dangerActive = true;
                    brain.reactionTimer = skill.reactionDelay;
                }
                else if (brain.reactionTimer >= 0)
                {
                    brain.reactionTimer -= dt;
                }

                if (skill.dodgesHeavyShots && brain.reactionTimer <= 0 && brain.reactionTimer > -0.5)
                {
                    if (self.energy >= ArenaRules.DashEnergy && self.dashCooldown <= 0)
                    {
                        d.dash = true;
                        d.dashX = px * brain.strafeDir;
                        d.dashZ = pz * brain.strafeDir;
                        self.energy -= ArenaRules.DashEnergy;
                        self.dashCooldown = ArenaRules.DashCooldown;
                    }
                    else if (self.energy >= ArenaRules.JumpEnergy)
                    {
                        d.jump = true;
                        self.energy -= ArenaRules.JumpEnergy;
                    }
                    brain.reactionTimer = -1; // one reaction per incoming shot
                }
            }
            else
            {
                brain.dangerActive = false;
                brain.reactionTimer = -1;
            }

            // ----- Championship tricks -----
            if (skill.usesOverdrive && !brain.overdriveUsed && self.maxHealth > 0 && self.health <= self.maxHealth * 0.5)
            {
                d.useOverdrive = true;
                brain.overdriveUsed = true;
                brain.overdriveLeft = ArenaRules.OverdriveSeconds;
            }
            if (skill.predictsDash && view.playerIsDashing)
            {
                d.leadX = view.playerVx * 0.3;
                d.leadZ = view.playerVz * 0.3;
            }

            // ----- Punch (step 6) -----
            if (dist <= ArenaRules.PunchRange && self.punchCooldown <= 0)
            {
                d.punch = true;
                self.punchCooldown = ArenaRules.PunchCooldown;
            }

            // Aim error, +/- by league skill.
            d.aimErrorDegrees = rng != null ? (rng.Next01() * 2 - 1) * skill.aimErrorDegrees : 0;
            return d;
        }

        static void TickWeapon(RivalWeapon w, double dt)
        {
            if (w == null || dt <= 0) return;
            if (w.cooldown > 0) w.cooldown = Math.Max(0, w.cooldown - dt);
            if (w.heat != null) w.heat.Tick(dt);
        }

        static void MoveTo(RivalState self, double x, double z, RivalDecision d)
        {
            double dx = x - self.x;
            double dz = z - self.z;
            double len = Math.Sqrt(dx * dx + dz * dz);
            if (len < 0.5) return;
            d.moveX = dx / len;
            d.moveZ = dz / len;
        }

        static void ClampMove(RivalDecision d)
        {
            double len = Math.Sqrt(d.moveX * d.moveX + d.moveZ * d.moveZ);
            if (len > 1) { d.moveX /= len; d.moveZ /= len; }
        }

        static bool Cooling(RivalState self, LeagueSkill skill)
        {
            return IsCooling(self.left, skill) || IsCooling(self.right, skill);
        }

        static bool IsCooling(RivalWeapon w, LeagueSkill skill)
        {
            if (w == null || w.heat == null) return false;
            if (w.heat.locked) return true;
            return skill.heatStopPercent < 100 && w.heat.heat >= skill.heatStopPercent;
        }

        /// <summary>True when this weapon may fire at a target at this distance (range, heat care, style).</summary>
        public static bool CanFire(RivalWeapon w, RivalStyle style, LeagueSkill skill, double dist, RivalView view)
        {
            if (w == null || w.def == null) return false;
            if (w.heat != null && w.heat.locked) return false;
            if (w.cooldown > 0) return false;
            if (dist > w.def.range) return false;

            // Heat care: stop at the league percent. Junkyard Bouts (100) only stops at overheat.
            if (skill.heatStopPercent < 100 && w.heat != null && w.heat.heat >= skill.heatStopPercent) return false;

            // Bombardier fires rockets from 20 m or more.
            if (w.def.family == WeaponFamily.RocketPod && dist < BombardierMinFire) return false;

            return true;
        }
    }
}
