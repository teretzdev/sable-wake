// Raid rules: port of src/game/raid.ts (engine-free).

using System;
using System.Collections.Generic;
using System.Linq;

namespace Breachline.Core
{
    public static class RaidRules
    {
        public const string HeavyExitId = "heavy";
        public const double CatchWarningSeconds = 1.5;

        public static RaidState CreateRaidState(MoveMode mode, RaidGoalId goal = RaidGoalId.Rare)
        {
            var rs = new RaidState
            {
                Time = 0,
                Phase = RaidPhase.Active,
                StartMode = mode,
                Mode = mode,
                MechaKind = mode == MoveMode.Mecha ? MechaKind.Brought : MechaKind.None,
                Goal = goal,
                SpawnProtection = RaidProps.SpawnProtectionSeconds,
            };
            foreach (var a in RaidData.AiSpawns)
            {
                var route = new Vec2[a.Route.Length + 1];
                route[0] = new Vec2(a.X, a.Z);
                Array.Copy(a.Route, 0, route, 1, a.Route.Length);
                rs.Ai.Add(new RaidAiUnit
                {
                    Id = a.Id,
                    Size = a.Size,
                    X = a.X,
                    Z = a.Z,
                    Home = new Vec2(a.X, a.Z),
                    Route = route,
                    Wp = 0,
                    State = RaidAiState.Patrol,
                    Active = false,
                });
            }
            return rs;
        }

        public static double RaidSecondsLeft(RaidState rs)
            => Math.Max(0, RaidProps.RaidSecondsFirstTest - rs.Time);

        public static HeavyExitState HeavyExitStateOf(RaidState rs)
        {
            if (rs.Time < RaidProps.HeavyExitOpensAtSeconds) return HeavyExitState.Closed;
            if (rs.Time < RaidProps.RaidSecondsFirstTest - RaidProps.StormClosesHeavyExitBeforeEndSeconds) return HeavyExitState.Open;
            return HeavyExitState.Storm;
        }

        public static string RaidPhaseLabel(RaidState rs)
        {
            if (rs.Phase == RaidPhase.Escaped) return "OUT";
            if (rs.Phase == RaidPhase.Lost) return "LOST";
            return HeavyExitStateOf(rs) == HeavyExitState.Storm ? "STORM" : "RAID";
        }

        public static string RaidModeLabel(RaidState rs)
        {
            if (rs.Mode == MoveMode.Foot) return "On foot";
            return rs.MechaKind == MechaKind.Old ? "In the old mecha" : "In a mecha";
        }

        public static RaidLootDef RaidLootById(string id)
        {
            foreach (var l in RaidData.Loot) if (l.Id == id) return l;
            return null;
        }

        public static RaidGoalDef RaidGoalById(RaidGoalId id) => RaidData.GoalDef(id);

        private static int BagCountOf(LootKind kind, List<LootKind> small, List<LootKind> heavy)
            => small.Count(k => k == kind) + heavy.Count(k => k == kind);

        public sealed class GoalState
        {
            public RaidGoalDef Def;
            public bool Done;
            public string Progress;
        }

        public static GoalState RaidGoalState(RaidState rs)
        {
            var def = RaidGoalById(rs.Goal);
            bool escaped = rs.Phase == RaidPhase.Escaped && rs.Result != null;
            var small = escaped ? rs.Result.KeptSmall : rs.Small;
            var heavy = escaped ? rs.Result.KeptHeavy : rs.Heavy;
            var mecha = escaped ? rs.Result.Mecha : rs.MechaKind;
            int have = 0, need = 1;
            if (def.Id == RaidGoalId.Rare)
            {
                have = BagCountOf(LootKind.Rare, small, heavy);
                need = 2;
            }
            else if (def.Id == RaidGoalId.Heavy)
            {
                have = BagCountOf(LootKind.Heavy, small, heavy) + BagCountOf(LootKind.Fuel, small, heavy);
                need = 2;
            }
            else if (def.Id == RaidGoalId.Fuel)
            {
                have = BagCountOf(LootKind.Fuel, small, heavy);
                need = 1;
            }
            else if (def.Id == RaidGoalId.Old)
            {
                return new GoalState
                {
                    Def = def,
                    Done = mecha == MechaKind.Old,
                    Progress = mecha == MechaKind.Old ? "done" : rs.OldStarted ? "old mecha started — get it out" : "not started",
                };
            }
            else
            {
                have = small.Count + heavy.Count;
                need = 1;
            }
            return new GoalState { Def = def, Done = have >= need, Progress = Math.Min(have, need) + " / " + need };
        }

        // ----- Noise -----

        private static double NoiseRadius(RaidNoiseKind kind) => kind switch
        {
            RaidNoiseKind.Pickup => RaidProps.NoisePickup,
            RaidNoiseKind.Board => RaidProps.NoiseBoard,
            RaidNoiseKind.SmallExit => RaidProps.NoiseSmallExit,
            RaidNoiseKind.HeavyExit => RaidProps.NoiseHeavyExit,
            RaidNoiseKind.StartOld => RaidProps.NoiseStartOld,
            _ => RaidProps.NoiseMechaMove,
        };

        public static void RaidEmitNoise(RaidState rs, double x, double z, RaidNoiseKind kind)
        {
            if (rs.Phase != RaidPhase.Active) return;
            double radius = NoiseRadius(kind);
            rs.NoiseSeq++;
            rs.Noises.Add(new RaidNoise
            {
                Id = rs.NoiseSeq,
                X = x,
                Z = z,
                Radius = radius,
                Ttl = RaidProps.NoiseLifeSeconds,
                MaxTtl = RaidProps.NoiseLifeSeconds,
                Kind = kind,
            });
            if (rs.Noises.Count > 24) rs.Noises.RemoveAt(0);
            foreach (var u in rs.Ai)
            {
                if (!u.Active) continue;
                double dist = Math.Sqrt((u.X - x) * (u.X - x) + (u.Z - z) * (u.Z - z));
                if (dist > radius) continue;
                if (u.State == RaidAiState.Chase) continue;
                u.State = RaidAiState.Investigate;
                u.TargetX = x;
                u.TargetZ = z;
                u.WaitLeft = 0;
                u.ChaseLost = 0;
                u.Stuck = 0;
            }
        }

        // ----- Tick -----

        public static void TickRaid(RaidState rs, double dt, RaidTickContext player = null)
        {
            if (rs.Phase != RaidPhase.Active) return;
            rs.Time += dt;
            rs.SpawnProtection = Math.Max(0, rs.SpawnProtection - dt);

            if (HeavyExitStateOf(rs) == HeavyExitState.Storm && rs.CallExitId == HeavyExitId) ClearCall(rs);
            if (rs.Time >= RaidProps.RaidSecondsFirstTest)
            {
                rs.Time = RaidProps.RaidSecondsFirstTest;
                rs.Phase = RaidPhase.Lost;
                rs.LostReason = RaidLostReason.Timer;
                ClearCall(rs);
                rs.Result = new RaidResult();
                return;
            }

            foreach (var n in rs.Noises) n.Ttl -= dt;
            rs.Noises.RemoveAll(n => n.Ttl <= 0);

            if (player == null) return;

            if (player.Moving && rs.Mode == MoveMode.Mecha)
            {
                rs.MechaNoiseClock -= dt;
                if (rs.MechaNoiseClock <= 0)
                {
                    RaidEmitNoise(rs, player.X, player.Z, RaidNoiseKind.MechaMove);
                    rs.MechaNoiseClock = 0.55;
                }
            }
            else if (!player.Moving)
            {
                rs.MechaNoiseClock = Math.Min(rs.MechaNoiseClock, 0.15);
            }

            if (rs.CallExitId != null)
            {
                rs.CallNoiseClock -= dt;
                RaidExitDef exit = null;
                foreach (var e in RaidData.Exits) if (e.Id == rs.CallExitId) exit = e;
                if (rs.CallNoiseClock <= 0 && exit != null)
                {
                    RaidEmitNoise(rs, exit.X, exit.Z, exit.Kind == RaidExitKind.Heavy ? RaidNoiseKind.HeavyExit : RaidNoiseKind.SmallExit);
                    rs.CallNoiseClock = RaidProps.NoiseCallPulseSeconds;
                }
            }

            var sorted = rs.Ai.OrderBy(a => Math.Sqrt((a.X - player.X) * (a.X - player.X) + (a.Z - player.Z) * (a.Z - player.Z))).ToList();
            var activeIds = new HashSet<string>(sorted.Take(RaidProps.EnemyAiActiveAtOnce).Select(a => a.Id));
            foreach (var u in rs.Ai) u.Active = activeIds.Contains(u.Id);

            foreach (var u in rs.Ai)
            {
                if (!u.Active) continue;
                TickRaidAi(rs, u, dt, player);
                if (rs.Phase != RaidPhase.Active) return;
            }

            if (rs.CatchWarningId != null)
            {
                var owner = rs.Ai.FirstOrDefault(a => a.Id == rs.CatchWarningId);
                double catchRadius = rs.Mode == MoveMode.Mecha ? RaidProps.AiCatchRadiusMecha : RaidProps.AiCatchRadiusFoot;
                if (owner == null || !owner.Active || !CanSeePlayer(rs, owner, player) ||
                    Math.Sqrt((player.X - owner.X) * (player.X - owner.X) + (player.Z - owner.Z) * (player.Z - owner.Z)) > catchRadius + 2)
                {
                    rs.CatchWarningId = null;
                    rs.CatchWarningElapsed = 0;
                }
            }
        }

        private static void ClearCall(RaidState rs)
        {
            rs.CallExitId = null;
            rs.CallProgress = 0;
        }

        // ----- AI senses and movement -----

        private static double AiRadius(RaidAiUnit u) => u.Size == RaidAiSize.Big ? RaidProps.AiBigRadius : RaidProps.AiSmallRadius;

        private static MoveMode AiMoveMode(RaidAiUnit u) => u.Size == RaidAiSize.Big ? MoveMode.Mecha : MoveMode.Foot;

        private static bool AiBlocked(RaidAiUnit u, double x, double z) => RaidData.RaidBlocked(x, z, AiRadius(u), AiMoveMode(u));

        private static double SightRadius(RaidState rs) => rs.Mode == MoveMode.Mecha ? RaidProps.AiSightMechaMeters : RaidProps.AiSightFootMeters;

        private static bool LineClear(double x1, double z1, double x2, double z2)
        {
            double dist = Math.Sqrt((x2 - x1) * (x2 - x1) + (z2 - z1) * (z2 - z1));
            int steps = Math.Max(1, (int)Math.Ceiling(dist / 1.2));
            for (int i = 1; i < steps; i++)
            {
                double t = (double)i / steps;
                if (RaidData.RaidBlocked(x1 + (x2 - x1) * t, z1 + (z2 - z1) * t, 0.15, MoveMode.Foot)) return false;
            }
            return true;
        }

        private static bool CanSeePlayer(RaidState rs, RaidAiUnit u, RaidTickContext player)
        {
            if (rs.SpawnProtection > 0) return false;
            double dist = Math.Sqrt((player.X - u.X) * (player.X - u.X) + (player.Z - u.Z) * (player.Z - u.Z));
            if (dist > SightRadius(rs)) return false;
            return LineClear(u.X, u.Z, player.X, player.Z);
        }

        private static bool MoveAiToward(RaidAiUnit u, double tx, double tz, double speed, double dt)
        {
            double dx = tx - u.X;
            double dz = tz - u.Z;
            double dist = Math.Sqrt(dx * dx + dz * dz);
            if (dist < 0.05) return false;
            double step = Math.Min(dist, speed * dt);
            double baseA = Math.Atan2(dx, dz);
            double[] offsets = { 0, 0.35, -0.35, 0.7, -0.7, 1.05, -1.05, 1.4, -1.4, 1.75, -1.75, 2.2, -2.2, Math.PI };
            bool hasBest = false;
            double bx = 0, bz = 0, bdist = 0, bangle = 0;
            foreach (double off in offsets)
            {
                double a = baseA + off;
                double nx = u.X + Math.Sin(a) * step;
                double nz = u.Z + Math.Cos(a) * step;
                if (AiBlocked(u, nx, nz)) continue;
                double nd = Math.Sqrt((tx - nx) * (tx - nx) + (tz - nz) * (tz - nz));
                if (!hasBest || nd < bdist)
                {
                    hasBest = true;
                    bx = nx; bz = nz; bdist = nd; bangle = a;
                }
            }
            if (!hasBest) return false;
            if (bdist >= dist - 0.001 && dist > 1.5) return false;
            u.X = bx;
            u.Z = bz;
            u.Facing = bangle;
            return true;
        }

        private static void SetInvestigate(RaidAiUnit u, double x, double z)
        {
            u.State = RaidAiState.Investigate;
            u.TargetX = x;
            u.TargetZ = z;
            u.WaitLeft = 0;
            u.ChaseLost = 0;
            u.Stuck = 0;
        }

        private static void SetWait(RaidAiUnit u, RaidAiSize size)
        {
            u.State = RaidAiState.Wait;
            u.WaitLeft = size == RaidAiSize.Big ? RaidProps.AiBigWaitSeconds : RaidProps.AiWaitSeconds;
            u.Stuck = 0;
        }

        private static void AiCatch(RaidState rs, RaidAiUnit u)
        {
            rs.Phase = RaidPhase.Lost;
            rs.LostReason = RaidLostReason.Caught;
            rs.CaughtBy = u.Size;
            rs.CatchWarningId = null;
            rs.CatchWarningElapsed = 0;
            ClearCall(rs);
            rs.Result = new RaidResult();
        }

        private static void TickRaidAi(RaidState rs, RaidAiUnit u, double dt, RaidTickContext player)
        {
            bool sees = CanSeePlayer(rs, u, player);
            double catchRadius = rs.Mode == MoveMode.Mecha ? RaidProps.AiCatchRadiusMecha : RaidProps.AiCatchRadiusFoot;
            double dangerRadius = catchRadius + 2;

            if (sees)
            {
                if (u.State != RaidAiState.Chase)
                {
                    u.State = RaidAiState.Chase;
                    u.ChaseLost = 0;
                    u.Stuck = 0;
                }
                u.TargetX = player.X;
                u.TargetZ = player.Z;
                u.ChaseLost = 0;
            }
            else
            {
                if (rs.CatchWarningId == u.Id)
                {
                    rs.CatchWarningId = null;
                    rs.CatchWarningElapsed = 0;
                }
                if (u.State == RaidAiState.Chase)
                {
                    u.ChaseLost += dt;
                    if (u.ChaseLost > RaidProps.AiChaseLoseSeconds)
                        SetInvestigate(u, u.TargetX ?? player.X, u.TargetZ ?? player.Z);
                }
            }

            if (u.State == RaidAiState.Chase)
            {
                // Balance: guards chase a mecha slower than it drives (3.2 m/s), so a mecha is not caught in a chase.
                double speed = rs.Mode == MoveMode.Mecha
                    ? (u.Size == RaidAiSize.Big ? RaidProps.AiBigChaseSpeedMecha : RaidProps.AiSmallChaseSpeedMecha)
                    : (u.Size == RaidAiSize.Big ? RaidProps.AiBigChaseSpeed : RaidProps.AiSmallChaseSpeed);
                double tx = u.TargetX ?? player.X;
                double tz = u.TargetZ ?? player.Z;
                bool moved = MoveAiToward(u, tx, tz, speed, dt);
                if (!moved)
                {
                    u.Stuck += dt;
                    if (u.Stuck > 0.55)
                    {
                        SetWait(u, u.Size);
                        if (u.Size == RaidAiSize.Big)
                        {
                            u.TargetX = tx;
                            u.TargetZ = tz;
                        }
                    }
                }
                else
                {
                    u.Stuck = 0;
                }
                double afterDist = Math.Sqrt((player.X - u.X) * (player.X - u.X) + (player.Z - u.Z) * (player.Z - u.Z));
                // Balance: guards catch only a player on foot. A mecha is too strong to stop without combat yet.
                if (sees && afterDist <= dangerRadius && rs.Mode == MoveMode.Foot)
                {
                    if (rs.CatchWarningId == null)
                    {
                        rs.CatchWarningId = u.Id;
                        rs.CatchWarningElapsed = 0;
                    }
                    if (rs.CatchWarningId == u.Id)
                    {
                        rs.CatchWarningElapsed += dt;
                        if (rs.CatchWarningElapsed >= CatchWarningSeconds)
                        {
                            AiCatch(rs, u);
                            return;
                        }
                    }
                }
                else if (rs.CatchWarningId == u.Id)
                {
                    rs.CatchWarningId = null;
                    rs.CatchWarningElapsed = 0;
                }
                return;
            }

            if (u.State == RaidAiState.Investigate)
            {
                double tx = u.TargetX ?? u.Home.X;
                double tz = u.TargetZ ?? u.Home.Z;
                if (Math.Sqrt((tx - u.X) * (tx - u.X) + (tz - u.Z) * (tz - u.Z)) <= 1.1)
                {
                    SetWait(u, u.Size);
                    u.TargetX = tx;
                    u.TargetZ = tz;
                    return;
                }
                double speed = u.Size == RaidAiSize.Big ? RaidProps.AiBigPatrolSpeed * 1.25 : RaidProps.AiSmallPatrolSpeed * 1.35;
                bool moved = MoveAiToward(u, tx, tz, speed, dt);
                if (!moved)
                {
                    u.Stuck += dt;
                    if (u.Stuck > 0.6) SetWait(u, u.Size);
                }
                else
                {
                    u.Stuck = 0;
                }
                return;
            }

            if (u.State == RaidAiState.Wait)
            {
                u.WaitLeft -= dt;
                if (sees)
                {
                    u.State = RaidAiState.Chase;
                    return;
                }
                if (u.WaitLeft <= 0)
                {
                    u.State = RaidAiState.Return;
                    u.TargetX = null;
                    u.TargetZ = null;
                }
                return;
            }

            // Patrol / return: walk the fixed route.
            var wp = u.Route[u.Wp % u.Route.Length];
            double wtx = wp.X;
            double wtz = wp.Z;
            if (Math.Sqrt((wtx - u.X) * (wtx - u.X) + (wtz - u.Z) * (wtz - u.Z)) <= 1.0)
            {
                if (u.State == RaidAiState.Return) u.State = RaidAiState.Patrol;
                else u.Wp = (u.Wp + 1) % u.Route.Length;
                return;
            }
            double pspeed = u.Size == RaidAiSize.Big ? RaidProps.AiBigPatrolSpeed : RaidProps.AiSmallPatrolSpeed;
            bool pmoved = MoveAiToward(u, wtx, wtz, pspeed, dt);
            if (!pmoved)
            {
                u.Stuck += dt;
                if (u.Stuck > 1.2)
                {
                    u.Wp = (u.Wp + 1) % u.Route.Length;
                    u.Stuck = 0;
                }
            }
            else
            {
                u.Stuck = 0;
            }
        }

        // ----- Hold-E action at a point -----

        public static RaidAction RaidActionAt(RaidState rs, double x, double z)
        {
            if (rs.Phase != RaidPhase.Active) return null;
            var cands = new List<(double dist, int order, RaidAction action)>();
            int order = 0;
            void Add(double dist, RaidAction action) => cands.Add((dist, order++, action));

            // Loot
            foreach (var l in RaidData.Loot)
            {
                if (rs.Taken.Contains(l.Id)) continue;
                double d = Math.Sqrt((x - l.X) * (x - l.X) + (z - l.Z) * (z - l.Z));
                if (d > RaidProps.LootPickupRadius) continue;
                var meta = RaidData.LootMeta[l.Kind];
                if (rs.Mode == MoveMode.Mecha)
                {
                    if (meta.HeavyBag)
                    {
                        bool full = rs.Heavy.Count >= RaidProps.BagHeavyInMecha;
                        Add(d, new RaidAction
                        {
                            Kind = RaidActionKind.Pickup,
                            Key = "loot:" + l.Id,
                            TargetId = l.Id,
                            Seconds = RaidProps.PickupSeconds,
                            Label = $"Hold E — Pick up {meta.Name} ({RaidProps.PickupSeconds} s)",
                            Blocked = full ? $"Heavy bag is full ({rs.Heavy.Count} / {RaidProps.BagHeavyInMecha})" : null,
                        });
                    }
                }
                else if (!meta.HeavyBag)
                {
                    bool full = rs.Small.Count >= RaidProps.BagSmallOnFoot;
                    Add(d, new RaidAction
                    {
                        Kind = RaidActionKind.Pickup,
                        Key = "loot:" + l.Id,
                        TargetId = l.Id,
                        Seconds = RaidProps.PickupSeconds,
                        Label = $"Hold E — Pick up {meta.Name} ({RaidProps.PickupSeconds} s)",
                        Blocked = full ? $"Small bag is full ({rs.Small.Count} / {RaidProps.BagSmallOnFoot})" : null,
                    });
                }
                else
                {
                    Add(d, new RaidAction
                    {
                        Kind = RaidActionKind.Pickup,
                        Key = "loot:" + l.Id,
                        TargetId = l.Id,
                        Seconds = RaidProps.PickupSeconds,
                        Label = $"Hold E — Pick up {meta.Name}",
                        Blocked = $"{meta.Name} is too heavy to carry on foot — use a mecha",
                    });
                }
            }

            // Exits
            foreach (var e in RaidData.Exits)
            {
                double d = Math.Sqrt((x - e.X) * (x - e.X) + (z - e.Z) * (z - e.Z));
                if (e.Kind == RaidExitKind.Small)
                {
                    if (rs.Mode != MoveMode.Foot || d > RaidProps.SmallExitCallRadius) continue;
                    Add(d, new RaidAction
                    {
                        Kind = RaidActionKind.SmallExit,
                        Key = e.Id,
                        TargetId = e.Id,
                        Seconds = RaidProps.CallSmallExitSeconds,
                        Label = $"Hold E — Call {e.Name} ({RaidProps.CallSmallExitSeconds} s)",
                    });
                }
                else if (d <= RaidProps.HeavyExitCallRadius)
                {
                    if (rs.Mode != MoveMode.Mecha)
                    {
                        Add(d, new RaidAction
                        {
                            Kind = RaidActionKind.HeavyExit,
                            Key = e.Id,
                            TargetId = e.Id,
                            Seconds = RaidProps.CallHeavyExitSeconds,
                            Label = $"Call {e.Name}",
                            Blocked = $"{e.Name} needs a mecha — extract on foot at a small exit",
                        });
                        continue;
                    }
                    var st = HeavyExitStateOf(rs);
                    if (st == HeavyExitState.Closed)
                    {
                        Add(d, new RaidAction
                        {
                            Kind = RaidActionKind.HeavyExit,
                            Key = e.Id,
                            TargetId = e.Id,
                            Seconds = RaidProps.CallHeavyExitSeconds,
                            Label = $"Call {e.Name}",
                            Blocked = $"{e.Name} opens in {Clock.FormatMMSS((RaidProps.HeavyExitOpensAtSeconds - rs.Time) / 60)}",
                        });
                    }
                    else if (st == HeavyExitState.Storm)
                    {
                        Add(d, new RaidAction
                        {
                            Kind = RaidActionKind.HeavyExit,
                            Key = e.Id,
                            TargetId = e.Id,
                            Seconds = RaidProps.CallHeavyExitSeconds,
                            Label = $"Call {e.Name}",
                            Blocked = $"{e.Name} is closed by the storm",
                        });
                    }
                    else
                    {
                        Add(d, new RaidAction
                        {
                            Kind = RaidActionKind.HeavyExit,
                            Key = e.Id,
                            TargetId = e.Id,
                            Seconds = RaidProps.CallHeavyExitSeconds,
                            Label = $"Hold E — Call {e.Name} ({RaidProps.CallHeavyExitSeconds} s)",
                        });
                    }
                }
            }

            // Old mecha and parked mecha (on foot only)
            if (rs.Mode == MoveMode.Foot)
            {
                var oldParked = rs.Parked != null && rs.Parked.Kind == ParkedMechaKind.Old ? rs.Parked : null;
                if (oldParked != null)
                {
                    double d = Math.Sqrt((x - oldParked.X) * (x - oldParked.X) + (z - oldParked.Z) * (z - oldParked.Z));
                    if (d <= RaidProps.BoardMechaRadius)
                    {
                        Add(d, new RaidAction
                        {
                            Kind = RaidActionKind.BoardOld,
                            Key = "board:old",
                            Seconds = RaidProps.BoardMechaSeconds,
                            Label = $"Hold E — Board the old mecha ({RaidProps.BoardMechaSeconds} s)",
                        });
                    }
                }
                else if (!rs.OldStarted)
                {
                    double d = Math.Sqrt((x - RaidData.OldMechaX) * (x - RaidData.OldMechaX) + (z - RaidData.OldMechaZ) * (z - RaidData.OldMechaZ));
                    if (d <= RaidProps.OldMechaRadius)
                    {
                        Add(d, new RaidAction
                        {
                            Kind = RaidActionKind.StartOld,
                            Key = "old:start",
                            Seconds = RaidProps.StartOldMechaSeconds,
                            Label = $"Hold E — Start the old mecha ({RaidProps.StartOldMechaSeconds} s, loud)",
                        });
                    }
                }
                else if (!rs.OldBoarded)
                {
                    double d = Math.Sqrt((x - RaidData.OldMechaX) * (x - RaidData.OldMechaX) + (z - RaidData.OldMechaZ) * (z - RaidData.OldMechaZ));
                    if (d <= RaidProps.BoardMechaRadius)
                    {
                        Add(d, new RaidAction
                        {
                            Kind = RaidActionKind.BoardOld,
                            Key = "board:old",
                            Seconds = RaidProps.BoardMechaSeconds,
                            Label = $"Hold E — Board the old mecha ({RaidProps.BoardMechaSeconds} s)",
                        });
                    }
                }
                if (rs.Parked != null && rs.Parked.Kind == ParkedMechaKind.Brought)
                {
                    double d = Math.Sqrt((x - rs.Parked.X) * (x - rs.Parked.X) + (z - rs.Parked.Z) * (z - rs.Parked.Z));
                    if (d <= RaidProps.BoardMechaRadius)
                    {
                        Add(d, new RaidAction
                        {
                            Kind = RaidActionKind.BoardParked,
                            Key = "board:brought",
                            Seconds = RaidProps.BoardMechaSeconds,
                            Label = $"Hold E — Board the mecha ({RaidProps.BoardMechaSeconds} s)",
                        });
                    }
                }
            }

            if (cands.Count == 0)
            {
                if (rs.Mode != MoveMode.Mecha) return null;
                return new RaidAction
                {
                    Kind = RaidActionKind.Leave,
                    Key = "leave",
                    Seconds = RaidProps.BoardMechaSeconds,
                    Label = $"Hold E — Leave the mecha ({RaidProps.BoardMechaSeconds} s)",
                };
            }
            var best = cands.OrderBy(c => c.dist).ThenBy(c => c.order).First();
            return best.action;
        }

        // ----- State changes -----

        public static bool RaidTakeLoot(RaidState rs, string lootId)
        {
            if (rs.Phase != RaidPhase.Active || rs.Taken.Contains(lootId)) return false;
            var loot = RaidLootById(lootId);
            if (loot == null) return false;
            var meta = RaidData.LootMeta[loot.Kind];
            if (rs.Mode == MoveMode.Mecha)
            {
                if (!meta.HeavyBag || rs.Heavy.Count >= RaidProps.BagHeavyInMecha) return false;
                rs.Heavy.Add(loot.Kind);
            }
            else
            {
                if (meta.HeavyBag || rs.Small.Count >= RaidProps.BagSmallOnFoot) return false;
                rs.Small.Add(loot.Kind);
            }
            rs.Taken.Add(lootId);
            return true;
        }

        public static bool RaidStartOld(RaidState rs)
        {
            if (rs.Phase != RaidPhase.Active || rs.OldStarted) return false;
            rs.OldStarted = true;
            return true;
        }

        public static bool RaidBoardOld(RaidState rs)
        {
            if (rs.Phase != RaidPhase.Active || rs.Mode != MoveMode.Foot || !rs.OldStarted) return false;
            rs.Parked = null;
            rs.Mode = MoveMode.Mecha;
            rs.MechaKind = MechaKind.Old;
            rs.OldBoarded = true;
            return true;
        }

        public static bool RaidBoardParked(RaidState rs)
        {
            if (rs.Phase != RaidPhase.Active || rs.Mode != MoveMode.Foot || rs.Parked == null) return false;
            var kind = rs.Parked.Kind;
            rs.Parked = null;
            rs.Mode = MoveMode.Mecha;
            rs.MechaKind = kind == ParkedMechaKind.Old ? MechaKind.Old : MechaKind.Brought;
            if (kind == ParkedMechaKind.Old) rs.OldBoarded = true;
            return true;
        }

        public static bool RaidLeaveMecha(RaidState rs, double x, double z, double rot)
        {
            if (rs.Phase != RaidPhase.Active || rs.Mode != MoveMode.Mecha || rs.MechaKind == MechaKind.None) return false;
            var kind = rs.MechaKind == MechaKind.Old ? ParkedMechaKind.Old : ParkedMechaKind.Brought;
            rs.Parked = new ParkedMecha { X = x, Z = z, Rot = rot, Kind = kind };
            if (kind == ParkedMechaKind.Old) rs.OldBoarded = false;
            rs.Mode = MoveMode.Foot;
            rs.MechaKind = MechaKind.None;
            return true;
        }

        public static bool RaidEscape(RaidState rs, string exitId)
        {
            if (rs.Phase != RaidPhase.Active) return false;
            RaidExitDef exit = null;
            foreach (var e in RaidData.Exits) if (e.Id == exitId) exit = e;
            if (exit == null) return false;
            if (exit.Kind == RaidExitKind.Small && rs.Mode != MoveMode.Foot) return false;
            if (exit.Kind == RaidExitKind.Heavy && rs.Mode != MoveMode.Mecha) return false;
            rs.Phase = RaidPhase.Escaped;
            ClearCall(rs);
            bool inMecha = rs.Mode == MoveMode.Mecha;
            rs.Result = new RaidResult
            {
                KeptSmall = new List<LootKind>(rs.Small),
                KeptHeavy = inMecha ? new List<LootKind>(rs.Heavy) : new List<LootKind>(),
                Mecha = inMecha ? rs.MechaKind : MechaKind.None,
            };
            return true;
        }

        public static string RaidResultLine(RaidState rs)
        {
            var r = rs.Result;
            if (r == null) return "";
            var parts = new List<string>();
            parts.Add($"{r.KeptSmall.Count} small item{(r.KeptSmall.Count == 1 ? "" : "s")}");
            if (r.KeptHeavy.Count > 0 || r.Mecha != MechaKind.None)
                parts.Add($"{r.KeptHeavy.Count} heavy item{(r.KeptHeavy.Count == 1 ? "" : "s")}");
            if (r.Mecha != MechaKind.None) parts.Add(r.Mecha == MechaKind.Old ? "the old mecha" : "a mecha");
            return string.Join(" · ", parts);
        }
    }
}
