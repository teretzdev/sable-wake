// Town law: guards and chases, the cross-zone warrant, unstable-gate hazard damage and the downed state.
// Port of src/game/heat.ts rules and the guard / hazard code in src/main.ts (R8, R16, R19, R20, R22, R29).
// Engine-free: guard movement uses WorldData.CanStand, so CoreCheck can play it.

using System;
using System.Collections.Generic;
using System.Globalization;

namespace Breachline.Core
{
    public sealed class TownGuard
    {
        public Zone Zone;
        public double X, Z;
        public int Wp;
        public bool Alert;
        public bool Active = true;
        public double Facing;
        public double WalkPhase;
        // Navigation: the current path, the next point on it, and the goal it was made for.
        public List<Poi> Path;
        public int PathIdx;
        public double GoalX = double.NaN, GoalZ = double.NaN;
        public double RepathIn;

        public void TurnTo(double tx, double tz, double dt)
        {
            double dx = tx - X, dz = tz - Z;
            if (Math.Sqrt(dx * dx + dz * dz) < 0.05) return;
            double target = Math.Atan2(dx, dz);
            double diff = target - Facing;
            diff = Math.Atan2(Math.Sin(diff), Math.Cos(diff));
            Facing += diff * Math.Min(1.0, dt * 10.0);
        }

        public void Step(double dt) => WalkPhase += dt * 9.0;

        public void Rest(double dt) => WalkPhase *= Math.Max(0, 1.0 - dt * 8.0);
    }

    // What happened in one TownLaw.Tick call. The Unity screen uses it to cancel a channel and redraw.
    public sealed class LawTickResult
    {
        public bool WentDown;
        public bool Woke;
        public bool Caught;
        public bool HazardNew;
        public GateDef Hazard;
        public bool ChaseStarted;
        public bool ChaseEnded;
    }

    public static class TownLaw
    {
        public const double ShopWakeZOffset = 2.2; // wake at shop.x, shop.z + 2.2 (R20)
        public const double GuardRadius = 0.45;
        public const double PatrolReach = 1.1;
        private const double RepathSeconds = 1.0; // plan again at least this often while the target moves
        private const double GoalMove = 1.0; // metres the target must move before a new path
        private const double WaypointReach = 0.35; // metres: close enough to a path point to take the next one
        private static readonly double[] SlideOffsets = { 0, 0.45, -0.45, 0.95, -0.95, 1.55, -1.55 };

        // Rule R8: two patrol routes in the town shape (same in all three layers, R1). Same numbers as src/main.ts.
        public static readonly Poi[][] PatrolRoutes = BuildRoutes();

        private static Poi[][] BuildRoutes()
        {
            var b01 = WorldData.GatePos["B01"];
            var spawn = WorldData.Spawn;
            var shop = WorldData.LandmarkPos["shop"];
            return new[]
            {
                new[]
                {
                    new Poi(b01.X + 1.2, b01.Z + 1.2),
                    new Poi(spawn.X + 1.2, spawn.Z + 1.2),
                    new Poi(shop.X - 1.8, shop.Z + 2.4),
                },
                new[]
                {
                    new Poi(shop.X + 1.8, shop.Z + 2.4),
                    new Poi(spawn.X - 1.2, spawn.Z + 1.2),
                    new Poi(b01.X - 1.2, b01.Z + 1.2),
                },
            };
        }

        private static double Dist(double ax, double az, double bx, double bz)
        {
            double dx = ax - bx, dz = az - bz;
            return Math.Sqrt(dx * dx + dz * dz);
        }

        public static TownGuard[] GuardsFor(TownState s, Zone zone)
        {
            if (!s.Guards.TryGetValue(zone, out var units) || units == null)
            {
                units = new TownGuard[PatrolRoutes.Length];
                for (int i = 0; i < units.Length; i++)
                {
                    units[i] = new TownGuard { Zone = zone, X = PatrolRoutes[i][0].X, Z = PatrolRoutes[i][0].Z, Wp = 0 };
                }
                s.Guards[zone] = units;
            }
            return units;
        }

        public static string LawName(Zone zone) => Heat.LawNames.TryGetValue(zone, out var n) ? n : "Guards";

        public static bool WarrantActive(TownState s) => s.WarrantUntil > 0 && s.Elapsed < s.WarrantUntil;

        // R22: a breacher shop and its doorstep are a safe spot. Guards will not enter.
        public static bool IsSafeSpot(TownState s, double x, double z, bool shopOpen)
        {
            if (shopOpen) return true;
            var shop = WorldData.LandmarkPos["shop"];
            return Dist(x, z, shop.X, shop.Z) <= Heat.ShopSafeRadius;
        }

        // R16: an unstable gate's hazard hurts in its own zone near the gate, unless the ward is in the bag.
        public static GateDef HazardExposure(TownState s, double x, double z, bool shopOpen)
        {
            if (s.DownedLeft > 0 || shopOpen) return null;
            foreach (var g in TownData.Gates)
            {
                if (g.Kind != "unstable" || string.IsNullOrEmpty(g.Hazard) || !g.HazardZone.HasValue) continue;
                if (g.HazardZone.Value != s.Zone || TownRules.HasWard(s, g)) continue;
                var p = WorldData.GatePos[g.Id];
                if (Dist(x, z, p.X, p.Z) <= Clock.HazardRadius) return g;
            }
            return null;
        }

        // R19: no teammate nearby yet. You go down and wake at the shop after 30 s.
        public static void GoDown(TownState s, GateDef g)
        {
            if (s.DownedLeft > 0) return;
            s.Health = 0;
            if (!string.IsNullOrEmpty(s.ChaseZone)) EndChase(s, null, null);
            s.DownedLeft = Clock.DownedSeconds;
            TownRules.Message(s, "You are downed by " + g.Hazard + ". No teammate nearby: you wake at the shop in " +
                Clock.DownedSeconds.ToString("0", CultureInfo.InvariantCulture) + " s (R19–R20).");
        }

        // R20: wake at the breacher shop of the zone where you fell. Keep the bag, lose 10% of that zone's money.
        public static void WakeAtShop(TownState s, ref double x, ref double z)
        {
            Zone zone = s.Zone;
            int loss = (int)Math.Floor(s.Currencies[zone] * Clock.FallCurrencyLoss);
            s.Currencies[zone] -= loss;
            s.DownedLeft = 0;
            s.HazardGate = "";
            s.Health = Clock.MaxHealth;
            var shop = WorldData.LandmarkPos["shop"];
            x = shop.X;
            z = shop.Z + ShopWakeZOffset;
            TownRules.Message(s, "You wake at " + TownRules.ShopName(zone) + " in " + Zones.Title(zone) + ". Lost " +
                ShopsData.MoneyLabel(zone, loss) + " (10%) and kept your bag (R20).");
        }

        // ----- Rule R8: local heat, chases, guards, and the cross-zone warrant -----

        // Heat is local to the zone. At 5 (Crackdown) the law posts a cross-zone warrant for 8 game hours.
        public static bool AddHeat(TownState s, Zone zone, double amount, string why)
        {
            double before = s.Heat[zone];
            double after = Heat.ClampHeat(before + amount);
            if (after != before)
            {
                s.Heat[zone] = after;
                s.HeatCool[zone] = 0;
                TownRules.Message(s, "Heat in " + Zones.Title(zone) + ": " + after.ToString("0", CultureInfo.InvariantCulture) + " / " +
                    Heat.HeatMax + " (" + Heat.HeatTitle(after) + ") — " + why + ".");
                if (after >= Heat.HeatChaseAt && before < Heat.HeatChaseAt)
                    TownRules.Message(s, LawName(zone) + " take notice. At " + Heat.HeatChaseAt + " / " + Heat.HeatMax + " they start a chase (R8).");
            }
            // Another offence at heat 5 posts a new warrant once the old one has run out.
            if (after >= Heat.HeatWarrantAt && !WarrantActive(s))
            {
                s.WarrantUntil = s.Elapsed + Heat.WarrantMinutes;
                TownRules.Message(s, "Cross-zone warrant posted: the law hunts you in all three zones for " + Heat.WarrantGameHours + " game hours (R8).");
            }
            return after != before;
        }

        // Heat cools over time. It pauses inside a safe shop (R22), while downed, and while a chase is on.
        // dtMinutes is in the same game-minute unit as TownState.Elapsed.
        public static void TickHeat(TownState s, double x, double z, double dtMinutes, bool shopOpen)
        {
            foreach (var z0 in Zones.Order)
            {
                if (s.Heat[z0] <= 0) continue;
                if (z0 == s.Zone)
                {
                    if (s.DownedLeft > 0) continue;
                    if (IsSafeSpot(s, x, z, shopOpen)) continue;
                    if (s.ChaseZone == Zones.Key(z0)) continue;
                }
                s.HeatCool[z0] += dtMinutes;
                if (s.HeatCool[z0] < Heat.HeatCoolMinutes) continue;
                double steps = Math.Floor(s.HeatCool[z0] / Heat.HeatCoolMinutes);
                s.HeatCool[z0] -= steps * Heat.HeatCoolMinutes;
                double before = s.Heat[z0];
                s.Heat[z0] = Heat.ClampHeat(before - steps);
                if (s.Heat[z0] != before)
                    TownRules.Message(s, "Heat cools in " + Zones.Title(z0) + ": " + s.Heat[z0].ToString("0", CultureInfo.InvariantCulture) +
                        " / " + Heat.HeatMax + " (" + Heat.HeatTitle(s.Heat[z0]) + ").");
            }
            if (s.WarrantUntil > 0 && s.Elapsed >= s.WarrantUntil)
            {
                s.WarrantUntil = 0;
                TownRules.Message(s, "The cross-zone warrant has expired (8 game hours, R8).");
            }
        }

        public static void EndChase(TownState s, string reason, LawTickResult r)
        {
            if (string.IsNullOrEmpty(s.ChaseZone) && s.ChaseGuard < 0) return;
            s.ChaseZone = "";
            s.ChaseGuard = -1;
            s.ChaseLinger = 0;
            foreach (var z in Zones.Order)
                foreach (var u in GuardsFor(s, z)) u.Alert = false;
            if (r != null) r.ChaseEnded = true;
            if (!string.IsNullOrEmpty(reason)) TownRules.Message(s, reason);
        }

        // Caught: fine (20% of the zone's money), heat -1, and you are put at the shop door (R22).
        public static void CaughtByLaw(TownState s, Zone zone, ref double x, ref double z, LawTickResult r)
        {
            int fine = (int)Math.Floor(s.Currencies[zone] * Heat.HeatFineRate);
            s.Currencies[zone] -= fine;
            s.Heat[zone] = Heat.ClampHeat(s.Heat[zone] - 1);
            s.HeatCool[zone] = 0;
            var shop = WorldData.LandmarkPos["shop"];
            x = shop.X;
            z = shop.Z + ShopWakeZOffset;
            TownRules.Message(s, "Caught by the " + LawName(zone) + ". Fine " + ShopsData.MoneyLabel(zone, fine) + " (" +
                ((int)Math.Round(Heat.HeatFineRate * 100)).ToString(CultureInfo.InvariantCulture) + "%) and heat −1. You are at " +
                TownRules.ShopName(zone) + " (R8, R22).");
            EndChase(s, null, r);
            if (r != null) r.Caught = true;
        }

        // Walk toward a target along a planned path around buildings (TownNav.cs, same as moveGuard in
        // src/scene/guards.ts). A guard pushed inside a block edge steps out to the free path point first;
        // the old slide angles remain as a fallback when a step is blocked.
        public static bool MoveGuard(TownGuard u, double tx, double tz, double speed, double dt)
        {
            double dgx = tx - u.X, dgz = tz - u.Z;
            if (Math.Sqrt(dgx * dgx + dgz * dgz) < 1e-4)
            {
                u.Rest(dt);
                return false;
            }
            u.RepathIn -= dt;
            bool goalMoved = double.IsNaN(u.GoalX) || Math.Sqrt((tx - u.GoalX) * (tx - u.GoalX) + (tz - u.GoalZ) * (tz - u.GoalZ)) > GoalMove;
            if (u.RepathIn <= 0 || goalMoved)
            {
                u.Path = TownNav.FindPath(u.X, u.Z, tx, tz);
                u.PathIdx = 0;
                u.GoalX = tx;
                u.GoalZ = tz;
                u.RepathIn = RepathSeconds;
            }
            // Aim at the next path point; when the path is done, aim at the target itself.
            double ax = tx, az = tz;
            while (u.PathIdx < u.Path.Count &&
                   Math.Sqrt((u.Path[u.PathIdx].X - u.X) * (u.Path[u.PathIdx].X - u.X) + (u.Path[u.PathIdx].Z - u.Z) * (u.Path[u.PathIdx].Z - u.Z)) < WaypointReach)
                u.PathIdx++;
            if (u.PathIdx < u.Path.Count)
            {
                ax = u.Path[u.PathIdx].X;
                az = u.Path[u.PathIdx].Z;
            }
            double dx = ax - u.X, dz = az - u.Z;
            double dist = Math.Sqrt(dx * dx + dz * dz);
            if (dist < 1e-4)
            {
                u.Rest(dt);
                return false;
            }
            double step = Math.Min(dist, speed * dt);
            double baseA = Math.Atan2(dx, dz);
            bool wedged = !WorldData.CanStand(u.X, u.Z, TownNav.Radius);
            int offsets = wedged ? 1 : SlideOffsets.Length;
            for (int oi = 0; oi < offsets; oi++)
            {
                double a = baseA + SlideOffsets[oi];
                double nx = u.X + Math.Sin(a) * step;
                double nz = u.Z + Math.Cos(a) * step;
                if (wedged || WorldData.CanStand(nx, nz, TownNav.Radius))
                {
                    u.X = nx;
                    u.Z = nz;
                    u.Step(dt);
                    u.TurnTo(ax, az, dt);
                    return true;
                }
            }
            // No way through: wait a moment, then plan again from here.
            u.PathIdx = u.Path.Count;
            u.RepathIn = 0.25;
            u.Rest(dt);
            u.TurnTo(tx, tz, dt);
            return false;
        }

        // One unit per patrol slot: 2 by day, 1 at night (R29). A chase starts at heat 3 (Wanted) or during a warrant.
        // A safe shop pauses the chase (R22): the guard gives up after 8 s. Crossing zones ends the chase (R8).
        public static void UpdateGuards(TownState s, ref double x, ref double z, double dt, bool shopOpen, LawTickResult r)
        {
            Zone zone = s.Zone;
            string zoneKey = Zones.Key(zone);
            int active = Heat.PatrolCount(Clock.IsDark(s.Elapsed));
            var units = GuardsFor(s, zone);
            bool warrant = WarrantActive(s);

            if (s.ChaseZone.Length > 0 && s.ChaseZone != zoneKey)
            {
                string leftName = Zones.TryParse(s.ChaseZone, out var left) ? Zones.Title(left) : s.ChaseZone;
                EndChase(s, "You left " + leftName + ". The chase ends (R8).", r);
            }
            // The warrant has run out and local heat is under Wanted: the chase stops.
            if (s.ChaseZone == zoneKey && !warrant && s.Heat[zone] < Heat.HeatChaseAt)
                EndChase(s, "The law loses interest. The chase ends (R8).", r);

            bool safe = IsSafeSpot(s, x, z, shopOpen);
            if (s.ChaseZone.Length == 0 && !safe && s.DownedLeft <= 0 && (warrant || s.Heat[zone] >= Heat.HeatChaseAt))
            {
                int best = -1;
                double bestD = double.MaxValue;
                for (int i = 0; i < active && i < units.Length; i++)
                {
                    double d = Dist(units[i].X, units[i].Z, x, z);
                    if (d < bestD) { bestD = d; best = i; }
                }
                if (best >= 0)
                {
                    s.ChaseZone = zoneKey;
                    s.ChaseGuard = best;
                    s.ChaseLinger = 0;
                    if (r != null) r.ChaseStarted = true;
                    TownRules.Message(s, "A chase starts in " + Zones.Title(zone) + ": the " + LawName(zone) + " want you (" +
                        (warrant ? "cross-zone warrant" : "heat " + s.Heat[zone].ToString("0", CultureInfo.InvariantCulture) + " / " + Heat.HeatMax) +
                        "). Reach " + TownRules.ShopName(zone) + " or leave the zone (R8, R22).");
                }
            }
            if (s.ChaseZone == zoneKey && safe)
            {
                s.ChaseLinger += dt;
                if (s.ChaseLinger >= Heat.GuardLingerSeconds)
                    EndChase(s, "The law gives up and goes back to patrol.", r);
            }

            bool chaseHere = s.ChaseZone == zoneKey;
            for (int i = 0; i < units.Length; i++)
            {
                var u = units[i];
                if (i >= active)
                {
                    u.Active = false;
                    u.Alert = false;
                    continue;
                }
                u.Active = true;
                if (chaseHere && s.ChaseGuard == i)
                {
                    u.Alert = true;
                    if (safe || s.DownedLeft > 0)
                    {
                        u.Rest(dt);
                        u.TurnTo(x, z, dt);
                        continue;
                    }
                    if (Dist(x, z, u.X, u.Z) <= Heat.GuardCatchRadius)
                    {
                        CaughtByLaw(s, zone, ref x, ref z, r);
                        return;
                    }
                    MoveGuard(u, x, z, Heat.GuardSpeed, dt);
                }
                else
                {
                    u.Alert = false;
                    var route = PatrolRoutes[i];
                    if (Dist(u.X, u.Z, route[u.Wp].X, route[u.Wp].Z) < PatrolReach) u.Wp = (u.Wp + 1) % route.Length;
                    var next = route[u.Wp];
                    MoveGuard(u, next.X, next.Z, Heat.GuardPatrolSpeed, dt);
                }
            }
        }

        // One fixed step of town law. Call it once per frame with the same dt used for TownRules.Tick.
        // shopOpen: the breacher shop screen is open (safe spot). channeling: a gate channel is running
        // (R13: hazard damage does not apply during a channel; a guard catch still cancels it).
        public static LawTickResult Tick(TownState s, ref double x, ref double z, double dt, bool shopOpen = false, bool channeling = false)
        {
            var r = new LawTickResult();
            if (dt <= 0) return r;
            if (s.DownedLeft > 0)
            {
                s.DownedLeft -= dt;
                if (s.DownedLeft <= 0)
                {
                    WakeAtShop(s, ref x, ref z);
                    r.Woke = true;
                }
            }
            else if (!channeling)
            {
                GateDef hz = HazardExposure(s, x, z, shopOpen);
                if (hz != null)
                {
                    r.Hazard = hz;
                    if (s.HazardGate != hz.Id)
                    {
                        s.HazardGate = hz.Id;
                        r.HazardNew = true;
                        TownRules.Message(s, "Hazard: " + hz.Hazard + "! You have no " + TownRules.WardName(hz) + ". You lose " +
                            Clock.HazardDps.ToString("0.#", CultureInfo.InvariantCulture) + " health a second.");
                    }
                    s.Health = Math.Max(0, s.Health - Clock.HazardDps * dt);
                    if (s.Health <= 0)
                    {
                        GoDown(s, hz);
                        r.WentDown = true;
                        r.Hazard = null;
                    }
                }
                else if (s.HazardGate.Length > 0)
                {
                    s.HazardGate = "";
                }
            }
            TickHeat(s, x, z, dt, shopOpen);
            UpdateGuards(s, ref x, ref z, dt, shopOpen, r);
            return r;
        }
    }
}
