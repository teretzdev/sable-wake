// Guards, noise, collision and hold-E actions for Unity: the same rules as src/game/raid.ts and
// src/data/raid.ts (raidBlocked, raidMakeNoise, tickEnemies, tickRaid, raidActionAt).

using System;
using System.Collections.Generic;

namespace Breachline.Depot
{
    public class RaidEnemy
    {
        public string id;
        public float x, z;
        public float hx, hz;
        public float yaw;
        public string state; // "patrol" | "investigate" | "chase"
        public float stateTime;
        public float lastSeenX, lastSeenZ;
        public float phase;
        public bool active;
        public bool seen;
    }

    public class RaidNoise
    {
        public float x, z, radius, ttl, max;
        public string kind;
    }

    public class RaidAction
    {
        public string kind; // pickup | startOld | boardOld | boardParked | leave | smallExit | heavyExit
        public string key;
        public string label;
        public float seconds;
        public string targetId;
        public string blocked;
    }

    public class RaidBlocker
    {
        public float x, z, hw, hd, rot;
        public bool mechaOnly;
        public string id;
    }

    public static partial class RaidRules
    {
        public const string HeavyExitId = "heavy";

        // ----- Blockers -----

        private static List<RaidBlocker> blockers;
        private static RaidMapFile blockersMap;
        private static RaidConfigFile blockersConfig;
        private static bool oldMechaBlockerOn = true;

        private static void AddRect(List<RaidBlocker> list, float x1, float z1, float x2, float z2, bool mechaOnly = false)
        {
            list.Add(new RaidBlocker
            {
                x = (x1 + x2) / 2, z = (z1 + z2) / 2,
                hw = Math.Abs(x2 - x1) / 2, hd = Math.Abs(z2 - z1) / 2, rot = 0, mechaOnly = mechaOnly,
            });
        }

        private static bool CoverBlocks(string kind)
        {
            return kind == "crates" || kind == "tank" || kind == "pipe" || kind == "brokenwall" || kind == "dummy" || kind == "tower";
        }

        private static List<RaidBlocker> Blockers()
        {
            RaidData.EnsureLoaded();
            if (blockers != null && blockersMap == RaidData.Map && blockersConfig == RaidData.Config) return blockers;
            var list = new List<RaidBlocker>();
            var map = RaidData.Map;
            foreach (var w in map.walls)
            {
                var t = w.tone == "room" ? 0.4f : 0.8f;
                if (MathfApprox(w.z1, w.z2))
                    list.Add(new RaidBlocker { x = (w.x1 + w.x2) / 2, z = w.z1, hw = Math.Abs(w.x2 - w.x1) / 2, hd = t / 2, rot = 0 });
                else
                    list.Add(new RaidBlocker { x = w.x1, z = (w.z1 + w.z2) / 2, hw = t / 2, hd = Math.Abs(w.z2 - w.z1) / 2, rot = 0 });
            }
            // Vent side walls
            AddRect(list, 24.9f, -45f, 25.2f, -29f);
            AddRect(list, 27.0f, -45f, 27.3f, -29f);
            // Reactor core
            list.Add(new RaidBlocker { x = RaidData.Config.reactor.x, z = RaidData.Config.reactor.z, hw = 1.3f, hd = 1.3f, rot = 0 });
            // Old mecha dummy (off while it is driven or parked elsewhere)
            list.Add(new RaidBlocker { x = RaidData.Config.oldMecha.x, z = RaidData.Config.oldMecha.z, hw = 1.2f, hd = 1.2f, rot = 0, id = "oldmecha" });
            // Blocking cover
            foreach (var c in map.cover)
            {
                if (!CoverBlocks(c.kind)) continue;
                list.Add(new RaidBlocker { x = c.x, z = c.z, hw = c.w / 2, hd = c.d / 2, rot = c.rot });
            }
            // Foot-only blockers: the vent tunnel and the two small doorways
            AddRect(list, 24.9f, -45f, 27.3f, -29f, true);
            AddRect(list, -29.6f, 26.5f, -28.4f, 28.5f, true);
            AddRect(list, -19.6f, 27.5f, -18.4f, 29.5f, true);
            blockers = list;
            blockersMap = RaidData.Map;
            blockersConfig = RaidData.Config;
            return blockers;
        }

        private static bool MathfApprox(float a, float b)
        {
            return Math.Abs(a - b) < 0.0001f;
        }

        /// <summary>The old mecha blocks its bay spot only while it stands there.</summary>
        public static void SetOldMechaBlocker(bool on)
        {
            oldMechaBlockerOn = on;
        }

        private static void SyncOldMechaBlocker(RaidState rs)
        {
            oldMechaBlockerOn = rs == null || (!rs.oldBoarded && (rs.parked == null || rs.parked.kind != ParkedKind.Old));
        }

        public static bool RaidBlocked(float x, float z, float r, MoveMode mode)
        {
            var limit = P.mapSizeMeters / 2 - 0.5f - r;
            if (Math.Abs(x) > limit || Math.Abs(z) > limit) return true;
            foreach (var b in Blockers())
            {
                if (b.mechaOnly && mode != MoveMode.Mecha) continue;
                if (b.id == "oldmecha" && !oldMechaBlockerOn) continue;
                var dx = x - b.x;
                var dz = z - b.z;
                var c = (float)Math.Cos(b.rot);
                var s = (float)Math.Sin(b.rot);
                var lx = dx * c - dz * s;
                var lz = dx * s + dz * c;
                var qx = Math.Max(Math.Abs(lx) - b.hw, 0);
                var qz = Math.Max(Math.Abs(lz) - b.hd, 0);
                if (qx * qx + qz * qz < r * r) return true;
            }
            return false;
        }

        // ----- Enemies -----

        public static List<RaidEnemy> MakeEnemies()
        {
            RaidData.EnsureLoaded();
            var list = new List<RaidEnemy>();
            var spawns = RaidData.Loot.enemySpawns;
            for (var i = 0; i < spawns.Length; i++)
            {
                var s = spawns[i];
                list.Add(new RaidEnemy
                {
                    id = s.id, x = s.x, z = s.z, hx = s.x, hz = s.z,
                    yaw = (i * 1.7f) % (float)(Math.PI * 2),
                    state = "patrol", stateTime = 0,
                    lastSeenX = s.x, lastSeenZ = s.z,
                    phase = i * 1.3f, active = false, seen = false,
                });
            }
            return list;
        }

        private static float Hypot(float dx, float dz)
        {
            return (float)Math.Sqrt(dx * dx + dz * dz);
        }

        public static string FormatMMSS(float sec)
        {
            if (sec < 0) sec = 0;
            var total = (int)sec;
            return (total / 60) + ":" + (total % 60).ToString("00");
        }

        // Line of sight: sample the straight line and stop at any wall or high cover.
        private static bool ClearLine(float x1, float z1, float x2, float z2)
        {
            var dx = x2 - x1;
            var dz = z2 - z1;
            var len = Hypot(dx, dz);
            if (len < 0.01f) return true;
            var steps = (int)Math.Ceiling(len / 1.2f);
            for (var i = 1; i < steps; i++)
            {
                var t = (float)i / steps;
                if (RaidBlocked(x1 + dx * t, z1 + dz * t, 0.3f, MoveMode.Foot)) return false;
            }
            return true;
        }

        // Make a noise at (x, z). Every active enemy inside the radius hears it.
        public static void RaidMakeNoise(RaidState rs, float x, float z, float radius, string kind)
        {
            if (rs.phase != RaidPhase.Active) return;
            var ttl = kind == "mecha" || kind == "foot" ? 0.55f : Ai.noiseCircleSeconds;
            rs.noises.Add(new RaidNoise { x = x, z = z, radius = radius, ttl = ttl, max = ttl, kind = kind });
            if (rs.noises.Count > 24) rs.noises.RemoveRange(0, rs.noises.Count - 24);
            foreach (var e in rs.enemies)
            {
                if (!e.active) continue;
                var d = Hypot(x - e.x, z - e.z);
                if (d > radius) continue;
                var close = d <= Ai.closeAlertRadius;
                if (e.state == "chase")
                {
                    if (close)
                    {
                        e.lastSeenX = x;
                        e.lastSeenZ = z;
                    }
                    continue;
                }
                if (close)
                {
                    e.state = "chase";
                    e.stateTime = 0;
                    e.lastSeenX = x;
                    e.lastSeenZ = z;
                }
                else if (e.state != "investigate" || Hypot(x - e.lastSeenX, z - e.lastSeenZ) > 1f)
                {
                    e.state = "investigate";
                    e.stateTime = 0;
                    e.lastSeenX = x;
                    e.lastSeenZ = z;
                }
            }
        }

        private static float MoveEnemy(RaidEnemy e, float tx, float tz, float speed, float dt)
        {
            var dx = tx - e.x;
            var dz = tz - e.z;
            var d = Hypot(dx, dz);
            if (d < 0.05f) return 0;
            e.yaw = (float)Math.Atan2(dx, dz);
            var step = Math.Min(d, speed * dt);
            var nx = e.x + (dx / d) * step;
            var nz = e.z + (dz / d) * step;
            if (!RaidBlocked(nx, nz, Ai.enemyRadius, MoveMode.Foot))
            {
                e.x = nx;
                e.z = nz;
            }
            else if (!RaidBlocked(nx, e.z, Ai.enemyRadius, MoveMode.Foot))
            {
                e.x = nx;
            }
            else if (!RaidBlocked(e.x, nz, Ai.enemyRadius, MoveMode.Foot))
            {
                e.z = nz;
            }
            return d;
        }

        private static void TickEnemies(RaidState rs, float dt, float px, float pz, bool moving)
        {
            // Movement noise: quiet on foot, loud in a mecha.
            if (moving)
            {
                rs.stepTimer += dt;
                var interval = rs.mode == MoveMode.Mecha ? Ai.mechaStepIntervalSeconds : 0.45f;
                if (rs.stepTimer >= interval)
                {
                    rs.stepTimer = 0;
                    if (rs.mode == MoveMode.Mecha) RaidMakeNoise(rs, px, pz, Ai.mechaStepRadius, "mecha");
                    else RaidMakeNoise(rs, px, pz, Ai.footStepRadius, "foot");
                }
            }
            else
            {
                rs.stepTimer = 0;
            }

            // Active set: the closest Ai.maxActive enemies inside activeRadius.
            var order = new List<RaidEnemy>(rs.enemies);
            order.Sort((a, b) => Hypot(a.x - px, a.z - pz).CompareTo(Hypot(b.x - px, b.z - pz)));
            for (var i = 0; i < order.Count; i++)
            {
                var e = order[i];
                e.active = i < Ai.maxActive && Hypot(e.x - px, e.z - pz) <= Ai.activeRadius;
            }

            var vision = rs.mode == MoveMode.Mecha ? Ai.visionRangeMecha : Ai.visionRangeFoot;
            var dps = rs.mode == MoveMode.Mecha ? Ai.attackDpsMecha : Ai.attackDpsFoot;

            foreach (var e in rs.enemies)
            {
                if (!e.active)
                {
                    e.seen = false;
                    if (e.state != "patrol")
                    {
                        e.state = "patrol";
                        e.stateTime = 0;
                    }
                    continue;
                }
                e.stateTime += dt;
                var dx = px - e.x;
                var dz = pz - e.z;
                var dist = Hypot(dx, dz);

                // Senses: sight in a cone (all round at close range), unless a wall or high cover is in the way.
                var sees = false;
                if (dist <= vision)
                {
                    var inCone = dist <= 2.6f || e.state != "patrol" || (dx * (float)Math.Sin(e.yaw) + dz * (float)Math.Cos(e.yaw)) / Math.Max(dist, 0.001f) >= Ai.viewHalfAngleCos;
                    if (inCone && ClearLine(e.x, e.z, px, pz)) sees = true;
                }
                e.seen = sees;
                if (sees && e.state != "chase")
                {
                    e.state = "chase";
                    e.stateTime = 0;
                }
                if (sees)
                {
                    e.lastSeenX = px;
                    e.lastSeenZ = pz;
                }

                if (e.state == "patrol")
                {
                    e.phase += dt * 0.3f;
                    var tx = e.hx + (float)Math.Cos(e.phase) * Ai.patrolRadius;
                    var tz = e.hz + (float)Math.Sin(e.phase) * Ai.patrolRadius;
                    MoveEnemy(e, tx, tz, Ai.patrolSpeed, dt);
                }
                else if (e.state == "investigate")
                {
                    var left = MoveEnemy(e, e.lastSeenX, e.lastSeenZ, Ai.investigateSpeed, dt);
                    if (left < 1.2f && e.stateTime > Ai.searchSeconds)
                    {
                        e.state = "patrol";
                        e.stateTime = 0;
                    }
                }
                else
                {
                    if (!sees && e.stateTime > Ai.loseSightSeconds)
                    {
                        e.state = "investigate";
                        e.stateTime = 0;
                    }
                    else if (dist <= Ai.attackRange)
                    {
                        rs.health = Math.Max(0, rs.health - dps * dt);
                    }
                    else
                    {
                        MoveEnemy(e, e.lastSeenX, e.lastSeenZ, Ai.chaseSpeed, dt);
                    }
                }
            }
        }

        public static int RaidChasers(RaidState rs)
        {
            var n = 0;
            foreach (var e in rs.enemies) if (e.active && e.state == "chase") n++;
            return n;
        }

        /// <summary>Full raid tick with the player: clock, noise fade, exits and guards.</summary>
        public static void TickRaid(RaidState rs, float dt, float px, float pz, bool moving)
        {
            if (rs.phase != RaidPhase.Active) return;
            rs.time += dt;
            for (var i = rs.noises.Count - 1; i >= 0; i--)
            {
                rs.noises[i].ttl -= dt;
                if (rs.noises[i].ttl <= 0) rs.noises.RemoveAt(i);
            }
            // The storm closes the heavy exit: any heavy call in progress is dropped.
            if (HeavyExitState(rs) == "storm" && rs.call != null && rs.call.exitId == HeavyExitId) rs.call = null;
            if (rs.time >= P.raidSecondsFirstTest)
            {
                rs.time = P.raidSecondsFirstTest;
                rs.phase = RaidPhase.Lost;
                rs.lossReason = "time";
                rs.call = null;
                rs.noises.Clear();
                rs.result = new RaidResult();
                return;
            }
            TickEnemies(rs, dt, px, pz, moving);
            if (rs.health <= 0 && rs.phase == RaidPhase.Active)
            {
                rs.health = 0;
                rs.phase = RaidPhase.Lost;
                rs.lossReason = "downed";
                rs.call = null;
                rs.noises.Clear();
                rs.result = new RaidResult();
            }
        }

        // ----- Hold-E action at a point -----

        public static RaidAction RaidActionAt(RaidState rs, float x, float z)
        {
            if (rs.phase != RaidPhase.Active) return null;
            var cands = new List<KeyValuePair<float, RaidAction>>();
            Action<float, RaidAction> add = (d, a) => cands.Add(new KeyValuePair<float, RaidAction>(d, a));

            // Loot
            foreach (var l in RaidData.Loot.loot)
            {
                if (rs.taken.Contains(l.id)) continue;
                var d = Hypot(x - l.x, z - l.z);
                if (d > P.lootPickupRadius) continue;
                var meta = RaidData.Meta(l.kind);
                if (meta == null) continue;
                if (rs.mode == MoveMode.Mecha)
                {
                    if (meta.bag == "heavy")
                    {
                        var full = rs.heavy.Count >= P.bagHeavyInMecha;
                        add(d, new RaidAction
                        {
                            kind = "pickup", key = "loot:" + l.id, targetId = l.id, seconds = P.pickupSeconds,
                            label = "Hold E — Pick up " + meta.name + " (" + P.pickupSeconds + " s)",
                            blocked = full ? "Heavy bag is full (" + rs.heavy.Count + " / " + P.bagHeavyInMecha + ")" : null,
                        });
                    }
                    // Small loot cannot be taken from a mecha: skip it, so the leave-mecha action stays available.
                }
                else if (meta.bag == "small")
                {
                    var full = rs.small.Count >= rs.bagSmallMax;
                    add(d, new RaidAction
                    {
                        kind = "pickup", key = "loot:" + l.id, targetId = l.id, seconds = P.pickupSeconds,
                        label = "Hold E — Pick up " + meta.name + " (" + P.pickupSeconds + " s)",
                        blocked = full ? "Small bag is full (" + rs.small.Count + " / " + rs.bagSmallMax + ")" : null,
                    });
                }
                else
                {
                    add(d, new RaidAction
                    {
                        kind = "pickup", key = "loot:" + l.id, targetId = l.id, seconds = P.pickupSeconds,
                        label = "Hold E — Pick up " + meta.name,
                        blocked = meta.name + " is too heavy to carry on foot — use a mecha",
                    });
                }
            }

            // Exits
            foreach (var e in RaidData.Map.exits)
            {
                var d = Hypot(x - e.x, z - e.z);
                if (e.kind == "small")
                {
                    if (rs.mode != MoveMode.Foot || d > P.smallExitCallRadius) continue;
                    add(d, new RaidAction
                    {
                        kind = "smallExit", key = e.id, targetId = e.id, seconds = P.callSmallExitSeconds,
                        label = "Hold E — Call " + e.name + " (" + P.callSmallExitSeconds + " s)",
                    });
                }
                else if (d <= P.heavyExitCallRadius)
                {
                    if (rs.mode != MoveMode.Mecha)
                    {
                        add(d, new RaidAction
                        {
                            kind = "heavyExit", key = e.id, targetId = e.id, seconds = P.callHeavyExitSeconds,
                            label = "Call " + e.name,
                            blocked = e.name + " needs a mecha — extract on foot at a small exit",
                        });
                        continue;
                    }
                    var st = HeavyExitState(rs);
                    if (st == "closed")
                    {
                        add(d, new RaidAction
                        {
                            kind = "heavyExit", key = e.id, targetId = e.id, seconds = P.callHeavyExitSeconds,
                            label = "Call " + e.name,
                            blocked = e.name + " opens in " + FormatMMSS(P.heavyExitOpensAtSeconds - rs.time),
                        });
                    }
                    else if (st == "storm")
                    {
                        add(d, new RaidAction
                        {
                            kind = "heavyExit", key = e.id, targetId = e.id, seconds = P.callHeavyExitSeconds,
                            label = "Call " + e.name,
                            blocked = e.name + " is closed by the storm",
                        });
                    }
                    else
                    {
                        add(d, new RaidAction
                        {
                            kind = "heavyExit", key = e.id, targetId = e.id, seconds = P.callHeavyExitSeconds,
                            label = "Hold E — Call " + e.name + " (" + P.callHeavyExitSeconds + " s)",
                        });
                    }
                }
            }

            // Old mecha and parked mecha (on foot only)
            if (rs.mode == MoveMode.Foot)
            {
                var oldCfg = RaidData.Config.oldMecha;
                var oldParked = rs.parked != null && rs.parked.kind == ParkedKind.Old ? rs.parked : null;
                if (oldParked != null)
                {
                    var d = Hypot(x - oldParked.x, z - oldParked.z);
                    if (d <= P.boardMechaRadius)
                    {
                        add(d, new RaidAction
                        {
                            kind = "boardOld", key = "board:old", seconds = P.boardMechaSeconds,
                            label = "Hold E — Board the old mecha (" + P.boardMechaSeconds + " s)",
                        });
                    }
                }
                else if (!rs.oldStarted)
                {
                    var d = Hypot(x - oldCfg.x, z - oldCfg.z);
                    if (d <= P.oldMechaRadius)
                    {
                        add(d, new RaidAction
                        {
                            kind = "startOld", key = "old:start", seconds = P.startOldMechaSeconds,
                            label = "Hold E — Start the old mecha (" + P.startOldMechaSeconds + " s, loud)",
                        });
                    }
                }
                else if (!rs.oldBoarded)
                {
                    var d = Hypot(x - oldCfg.x, z - oldCfg.z);
                    if (d <= P.boardMechaRadius)
                    {
                        add(d, new RaidAction
                        {
                            kind = "boardOld", key = "board:old", seconds = P.boardMechaSeconds,
                            label = "Hold E — Board the old mecha (" + P.boardMechaSeconds + " s)",
                        });
                    }
                }
                if (rs.parked != null && rs.parked.kind == ParkedKind.Brought)
                {
                    var d = Hypot(x - rs.parked.x, z - rs.parked.z);
                    if (d <= P.boardMechaRadius)
                    {
                        add(d, new RaidAction
                        {
                            kind = "boardParked", key = "board:brought", seconds = P.boardMechaSeconds,
                            label = "Hold E — Board the mecha (" + P.boardMechaSeconds + " s)",
                        });
                    }
                }
            }

            if (cands.Count == 0)
            {
                if (rs.mode != MoveMode.Mecha) return null;
                return new RaidAction
                {
                    kind = "leave", key = "leave", seconds = P.boardMechaSeconds,
                    label = "Hold E — Leave the mecha (" + P.boardMechaSeconds + " s)",
                };
            }
            cands.Sort((a, b) => a.Key.CompareTo(b.Key));
            return cands[0].Value;
        }
    }
}
