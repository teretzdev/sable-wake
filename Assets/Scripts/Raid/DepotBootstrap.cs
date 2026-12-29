// Builds the depot greybox from StreamingAssets/data at runtime and runs the raid rules in it:
// WASD movement with collision, hold-E actions (loot pickup, start/board/leave mecha, exit calls),
// guards with patrol/investigate/chase, exits and the HUD (IMGUI). Rules live in RaidRules.cs / RaidAi.cs.

using System.Collections.Generic;
using UnityEngine;

namespace Breachline.Depot
{
    public class DepotBootstrap : MonoBehaviour
    {
        public float moveSpeed = 6.5f;

        private readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        private Transform player;
        private Camera cam;
        private readonly Dictionary<string, GameObject> lootObjs = new Dictionary<string, GameObject>();
        private readonly List<GameObject> guardObjs = new List<GameObject>();
        private GameObject oldMechaObj;
        private GameObject parkObj;
        private Material guardPatrol, guardSearch, guardChase;

        private RaidState rs;
        private float holdTime;
        private string holdKey = "";
        private bool wasMoving;
        private string message = "";

        private static readonly Dictionary<string, Color> Colours = new Dictionary<string, Color>
        {
            { "ground", new Color(0.17f, 0.18f, 0.19f) },
            { "depot", new Color(0.42f, 0.44f, 0.46f) },
            { "room", new Color(0.48f, 0.35f, 0.23f) },
            { "gate", new Color(0.55f, 0.58f, 0.60f) },
            { "crates", new Color(0.49f, 0.42f, 0.31f) },
            { "tank", new Color(0.36f, 0.40f, 0.44f) },
            { "pipe", new Color(0.44f, 0.47f, 0.50f) },
            { "common", new Color(0.93f, 0.78f, 0.25f) },
            { "rare", new Color(0.95f, 0.55f, 0.20f) },
            { "heavy", new Color(0.80f, 0.30f, 0.75f) },
            { "fuel", new Color(1.00f, 0.97f, 0.90f) },
            { "exit", new Color(0.21f, 0.82f, 0.48f) },
            { "oldMecha", new Color(0.56f, 0.54f, 0.49f) },
            { "player", new Color(0.25f, 0.50f, 0.88f) },
            { "guardPatrol", new Color(0.62f, 0.20f, 0.22f) },
            { "guardSearch", new Color(0.92f, 0.58f, 0.16f) },
            { "guardChase", new Color(1.00f, 0.16f, 0.14f) },
        };

        private void Start()
        {
            // Works in the Editor and in the WebGL build (UnityWebRequest reads StreamingAssets in both).
            StartCoroutine(RaidData.LoadRoutine(ok =>
            {
                if (ok) Build();
            }));
        }

        private Material baseMat;

        private Material Mat(string key)
        {
            if (mats.TryGetValue(key, out var m)) return m;
            var col = Colours.TryGetValue(key, out var c) ? c : Color.grey;
            // GreyboxMat lives in Resources so the Standard shader is in the WebGL build too.
            if (baseMat == null)
            {
                baseMat = Resources.Load<Material>("GreyboxMat");
                if (baseMat == null)
                {
                    var sh = Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
                    baseMat = sh != null ? new Material(sh) : new Material(Shader.Find("Hidden/Internal-Colored"));
                }
            }
            m = new Material(baseMat);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
            if (m.HasProperty("_Color")) m.SetColor("_Color", col);
            mats[key] = m;
            return m;
        }

        // One cube mesh for every greybox block. No physics colliders: the WebGL build drops the physics
        // module, and CreatePrimitive would fail on the missing BoxCollider/MeshCollider classes.
        private static Mesh cubeMesh;

        private static Mesh CubeMesh()
        {
            if (cubeMesh != null) return cubeMesh;
            var m = new Mesh { name = "Box" };
            var v = new Vector3[24];
            var n = new Vector3[24];
            var t = new int[36];
            Vector3[] normals =
            {
                Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back,
            };
            for (var f = 0; f < 6; f++)
            {
                var nn = normals[f];
                var u = Mathf.Abs(nn.y) > 0.5f ? Vector3.right : Vector3.up;
                var w = Vector3.Cross(nn, u);
                if (w == Vector3.zero) w = Vector3.right;
                var c = nn * 0.5f;
                v[f * 4 + 0] = c - u * 0.5f - w * 0.5f;
                v[f * 4 + 1] = c + u * 0.5f - w * 0.5f;
                v[f * 4 + 2] = c + u * 0.5f + w * 0.5f;
                v[f * 4 + 3] = c - u * 0.5f + w * 0.5f;
                for (var k = 0; k < 4; k++) n[f * 4 + k] = nn;
                var b = f * 4;
                t[f * 6 + 0] = b;
                t[f * 6 + 1] = b + 1;
                t[f * 6 + 2] = b + 2;
                t[f * 6 + 3] = b;
                t[f * 6 + 4] = b + 2;
                t[f * 6 + 5] = b + 3;
            }
            m.vertices = v;
            m.normals = n;
            m.triangles = t;
            m.RecalculateBounds();
            cubeMesh = m;
            return m;
        }

        private static GameObject Box(Transform parent, string key, Material mat, Vector3 pos, Vector3 scale)
        {
            var go = new GameObject(key);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = CubeMesh();
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        private void Build()
        {
            var root = new GameObject("Depot").transform;
            var map = RaidData.Map;

            // Ground: a flat block.
            Box(root, "ground", Mat("ground"), new Vector3(0, -0.1f, 0), new Vector3(120, 0.2f, 120));

            // Walls
            foreach (var w in map.walls)
            {
                var m = Mat(w.tone == "room" ? "room" : "depot");
                if (Mathf.Approximately(w.z1, w.z2))
                {
                    var len = Mathf.Abs(w.x2 - w.x1);
                    Box(root, "wall", m, new Vector3((w.x1 + w.x2) / 2, w.h / 2, w.z1), new Vector3(len, w.h, w.tone == "room" ? 0.4f : 0.8f));
                }
                else
                {
                    var len = Mathf.Abs(w.z2 - w.z1);
                    Box(root, "wall", m, new Vector3(w.x1, w.h / 2, (w.z1 + w.z2) / 2), new Vector3(w.tone == "room" ? 0.4f : 0.8f, w.h, len));
                }
            }

            // Wide gates: two pillars and a top bar
            foreach (var g in map.gates)
            {
                var half = g.width / 2 + 0.4f;
                if (g.along == "x")
                {
                    Box(root, "gate", Mat("gate"), new Vector3(g.x - half, 2.5f, g.z), new Vector3(0.8f, 5, 1.2f));
                    Box(root, "gate", Mat("gate"), new Vector3(g.x + half, 2.5f, g.z), new Vector3(0.8f, 5, 1.2f));
                    Box(root, "gate", Mat("gate"), new Vector3(g.x, 4.7f, g.z), new Vector3(g.width + 1.6f, 0.6f, 1.0f));
                }
                else
                {
                    Box(root, "gate", Mat("gate"), new Vector3(g.x, 2.5f, g.z - half), new Vector3(1.2f, 5, 0.8f));
                    Box(root, "gate", Mat("gate"), new Vector3(g.x, 2.5f, g.z + half), new Vector3(1.2f, 5, 0.8f));
                    Box(root, "gate", Mat("gate"), new Vector3(g.x, 4.7f, g.z), new Vector3(1.0f, 0.6f, g.width + 1.6f));
                }
            }

            // Cover (crates, tanks, pipes, broken walls and the rest) as greybox blocks
            foreach (var c in map.cover)
            {
                var key = c.kind == "crates" ? "crates" : c.kind == "tank" ? "tank" : c.kind == "pipe" ? "pipe" : "depot";
                var b = Box(root, c.kind, Mat(key), new Vector3(c.x, c.h / 2, c.z), new Vector3(c.w, c.h, c.d));
                b.transform.rotation = Quaternion.Euler(0, c.rot * Mathf.Rad2Deg, 0);
            }

            // Loot
            lootObjs.Clear();
            foreach (var l in RaidData.Loot.loot)
            {
                var key = l.kind == "common" ? "common" : l.kind == "rare" ? "rare" : l.kind == "heavy" ? "heavy" : "fuel";
                lootObjs[l.id] = Box(root, "loot:" + l.id, Mat(key), new Vector3(l.x, 0.65f, l.z), Vector3.one * 0.6f);
            }

            // Exits
            foreach (var e in map.exits)
            {
                Box(root, "exit:" + e.id, Mat("exit"), new Vector3(e.x, 1.6f, e.z), e.kind == "heavy" ? new Vector3(6, 3.2f, 0.8f) : new Vector3(2.2f, 3.2f, 0.8f));
            }

            // Old mecha at its bay spot, and a block for a parked brought mecha
            var oldPos = RaidData.Config.oldMecha;
            oldMechaObj = Box(root, "oldMecha", Mat("oldMecha"), new Vector3(oldPos.x, 1.8f, oldPos.z), new Vector3(2.2f, 3.6f, 2.2f));
            parkObj = Box(root, "parkedMecha", Mat("oldMecha"), Vector3.zero, new Vector3(2.0f, 3.0f, 2.0f));
            parkObj.SetActive(false);

            // Guards at their posts
            guardPatrol = Mat("guardPatrol");
            guardSearch = Mat("guardSearch");
            guardChase = Mat("guardChase");
            guardObjs.Clear();
            foreach (var s in RaidData.Loot.enemySpawns)
            {
                var g = Box(root, "guard:" + s.id, guardPatrol, new Vector3(s.x, 0.9f, s.z), new Vector3(0.9f, 1.8f, 0.9f));
                g.SetActive(false);
                guardObjs.Add(g);
            }

            // Player block
            var spawn = map.spawnsFoot[0];
            var p = Box(root, "Player", Mat("player"), new Vector3(spawn.x, 0.9f, spawn.z), new Vector3(0.8f, 1.8f, 0.8f));
            player = p.transform;

            // Camera and light
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            cam.transform.position = player.position + new Vector3(0, 12, -11);
            cam.transform.LookAt(player.position);
            var lightGo = new GameObject("Sun");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.6f;
            light.color = new Color(1f, 0.9f, 0.78f);
            lightGo.transform.rotation = Quaternion.Euler(45, -30, 0);

            StartRaid(MoveMode.Foot);
        }

        private void StartRaid(MoveMode mode)
        {
            rs = RaidRules.Create(mode);
            holdKey = "";
            holdTime = 0;
            wasMoving = false;
            message = "Raid started. Pick up loot with E. Reach an exit and hold E to leave.";
            RaidRules.SetOldMechaBlocker(true);
            var spawn = RaidData.Map.spawnsFoot[0];
            player.position = new Vector3(spawn.x, 0.9f, spawn.z);
            foreach (var kv in lootObjs) kv.Value.SetActive(true);
            if (parkObj != null) parkObj.SetActive(false);
            if (oldMechaObj != null)
            {
                var o = RaidData.Config.oldMecha;
                oldMechaObj.transform.position = new Vector3(o.x, 1.8f, o.z);
                oldMechaObj.SetActive(true);
            }
            RefreshVisuals();
        }

        private static string ModeLabel(RaidState s)
        {
            if (s.mode == MoveMode.Foot) return "On foot";
            return s.mechaKind == MechaKind.Old ? "In the old mecha" : "In a mecha";
        }

        private void Update()
        {
            if (player == null || rs == null) return;
            if (Input.GetKeyDown(KeyCode.R))
            {
                StartRaid(MoveMode.Foot);
                return;
            }
            var dt = Time.deltaTime;
            if (rs.phase != RaidPhase.Active)
            {
                RefreshVisuals();
                return;
            }

            var px = player.position.x;
            var pz = player.position.z;

            // Guards and the clock first (same order as the Three.js stepRaid).
            RaidRules.TickRaid(rs, dt, px, pz, wasMoving);
            if (rs.phase != RaidPhase.Active)
            {
                EndMessage();
                wasMoving = false;
                RefreshVisuals();
                return;
            }

            // ----- Hold-E actions -----
            var eHeld = Input.GetKey(KeyCode.E);
            var action = RaidRules.RaidActionAt(rs, px, pz);
            var isCall = action != null && (action.kind == "smallExit" || action.kind == "heavyExit");
            var free = action != null && string.IsNullOrEmpty(action.blocked);
            var callable = free && isCall;
            var holdable = free && !isCall;
            var busy = eHeld && free;

            // Exit call: reset when E is released, the zone is left, or the heavy exit closes.
            if (rs.call != null)
            {
                var stillHere = callable && action.key == rs.call.exitId && eHeld;
                var heavyClosed = rs.call.exitId == RaidRules.HeavyExitId && RaidRules.HeavyExitState(rs) != "open";
                if (!stillHere || heavyClosed) rs.call = null;
            }
            // Hold progress: reset on a new action or when E is released.
            if (eHeld && holdable)
            {
                if (holdKey != action.key)
                {
                    holdKey = action.key;
                    holdTime = 0;
                }
            }
            else
            {
                holdKey = "";
                holdTime = 0;
            }

            if (eHeld && holdable)
            {
                holdTime += dt;
                if (holdTime >= action.seconds)
                {
                    holdKey = "";
                    holdTime = 0;
                    FinishAction(action, px, pz);
                }
            }
            else if (eHeld && callable)
            {
                if (rs.call == null || rs.call.exitId != action.key)
                {
                    rs.call = new ExitCall { exitId = action.key, progress = 0 };
                    RaidRules.RaidMakeNoise(rs, px, pz,
                        action.kind == "heavyExit" ? RaidData.Config.ai.heavyExitNoiseRadius : RaidData.Config.ai.smallExitNoiseRadius,
                        "exit");
                    message = "Exit call started: stay here and keep holding E.";
                }
                rs.call.progress += dt;
                if (rs.call.progress >= action.seconds)
                {
                    var exitId = rs.call.exitId;
                    if (RaidRules.Escape(rs, exitId))
                    {
                        var exit = RaidData.ExitById(exitId);
                        message = "";
                        EndMessage();
                        message = "Escaped through " + (exit != null ? exit.name : "the exit") + "! Kept: " + RaidRules.ResultLine(rs) + ". Press R to restart.";
                    }
                    else
                    {
                        rs.call = null;
                    }
                    holdKey = "";
                    holdTime = 0;
                }
            }

            if (rs.phase != RaidPhase.Active)
            {
                wasMoving = false;
                RefreshVisuals();
                return;
            }

            // ----- Movement with collision (axis slide) -----
            var ix = Input.GetAxisRaw("Horizontal");
            var iz = Input.GetAxisRaw("Vertical");
            var dir = new Vector3(ix, 0, iz);
            var moving = false;
            if (!busy && dir.sqrMagnitude > 0.001f)
            {
                var p = RaidData.Config.props;
                var speed = rs.mode == MoveMode.Mecha ? p.mechaSpeed : p.footSpeed;
                var radius = rs.mode == MoveMode.Mecha ? p.mechaRadius : p.footRadius;
                dir = dir.normalized * (speed * dt);
                var nx = px + dir.x;
                var nz = pz + dir.z;
                if (!RaidRules.RaidBlocked(nx, nz, radius, rs.mode))
                {
                    px = nx;
                    pz = nz;
                }
                else if (!RaidRules.RaidBlocked(nx, pz, radius, rs.mode))
                {
                    px = nx;
                }
                else if (!RaidRules.RaidBlocked(px, nz, radius, rs.mode))
                {
                    pz = nz;
                }
                player.position = new Vector3(px, player.position.y, pz);
                moving = true;
            }
            wasMoving = moving;

            if (rs.phase != RaidPhase.Active)
            {
                EndMessage();
                wasMoving = false;
            }
            RefreshVisuals();
        }

        private void EndMessage()
        {
            if (rs.phase == RaidPhase.Escaped)
                message = "ESCAPED - Kept: " + RaidRules.ResultLine(rs) + ". Press R to restart.";
            else if (rs.phase == RaidPhase.Lost)
                message = (rs.lossReason == "downed"
                    ? "DOWNED - the depot guards took you down. Loot lost."
                    : "LOST - the raid timer reached 0. Loot lost.") + " Press R to restart.";
        }

        private void FinishAction(RaidAction action, float px, float pz)
        {
            var ai = RaidData.Config.ai;
            switch (action.kind)
            {
                case "pickup":
                {
                    var loot = action.targetId != null ? RaidData.LootById(action.targetId) : null;
                    if (action.targetId != null && RaidRules.TakeLoot(rs, action.targetId))
                    {
                        RaidRules.RaidMakeNoise(rs, px, pz, ai.pickupNoiseRadius, "pickup");
                        var meta = loot != null ? RaidData.Meta(loot.kind) : null;
                        message = rs.mode == MoveMode.Mecha
                            ? "Picked up " + (meta != null ? meta.name : "loot") + " (heavy bag " + rs.heavy.Count + " / " + RaidData.Config.props.bagHeavyInMecha + ")."
                            : "Picked up " + (meta != null ? meta.name : "loot") + " (small bag " + rs.small.Count + " / " + rs.bagSmallMax + ").";
                    }
                    break;
                }
                case "startOld":
                    if (RaidRules.StartOld(rs))
                    {
                        var o = RaidData.Config.oldMecha;
                        RaidRules.RaidMakeNoise(rs, o.x, o.z, ai.oldMechaNoiseRadius, "old");
                        message = "The old mecha starts: the bay alarm is on. Hold E to board it (" + RaidData.Config.props.boardMechaSeconds + " s).";
                    }
                    break;
                case "boardOld":
                    if (RaidRules.BoardOld(rs)) message = "You board the old mecha. Drive out to the heavy exit.";
                    break;
                case "boardParked":
                    if (RaidRules.BoardParked(rs)) message = rs.mechaKind == MechaKind.Old ? "You board the old mecha." : "You board the mecha.";
                    break;
                case "leave":
                    if (RaidRules.LeaveMecha(rs, px, pz, 0)) message = "You leave the mecha. Your heavy bag stays with it.";
                    break;
            }
        }

        private void RefreshVisuals()
        {
            if (rs == null || player == null) return;
            // Player block: foot size or mecha size.
            var inMecha = rs.mode == MoveMode.Mecha;
            player.localScale = inMecha ? new Vector3(2.2f, 3.0f, 2.2f) : new Vector3(0.8f, 1.8f, 0.8f);
            var pos = player.position;
            pos.y = inMecha ? 1.5f : 0.9f;
            player.position = pos;

            // Loot blocks disappear once taken.
            foreach (var kv in lootObjs)
                if (kv.Value.activeSelf && rs.taken.Contains(kv.Key)) kv.Value.SetActive(false);

            // Old mecha: shown at its bay spot or where it was parked; hidden while driven.
            var oldCfg = RaidData.Config.oldMecha;
            var drivingOld = inMecha && rs.mechaKind == MechaKind.Old;
            if (oldMechaObj != null)
            {
                oldMechaObj.SetActive(!drivingOld);
                if (!drivingOld)
                {
                    if (rs.parked != null && rs.parked.kind == ParkedKind.Old)
                        oldMechaObj.transform.position = new Vector3(rs.parked.x, 1.8f, rs.parked.z);
                    else
                        oldMechaObj.transform.position = new Vector3(oldCfg.x, 1.8f, oldCfg.z);
                }
            }
            if (parkObj != null)
            {
                var broughtParked = rs.parked != null && rs.parked.kind == ParkedKind.Brought;
                parkObj.SetActive(broughtParked);
                if (broughtParked) parkObj.transform.position = new Vector3(rs.parked.x, 1.5f, rs.parked.z);
            }

            // Guards: only active ones (or ones still searching) are shown, colour shows the state.
            for (var i = 0; i < guardObjs.Count && i < rs.enemies.Count; i++)
            {
                var e = rs.enemies[i];
                var show = e.active || e.state != "patrol";
                var g = guardObjs[i];
                if (g.activeSelf != show) g.SetActive(show);
                if (!show) continue;
                g.transform.position = new Vector3(e.x, 0.9f, e.z);
                var mat = e.state == "chase" ? guardChase : e.state == "investigate" ? guardSearch : guardPatrol;
                g.GetComponent<MeshRenderer>().sharedMaterial = mat;
                // Face the direction it looks (block is symmetric, so turn only slightly to read motion).
                g.transform.rotation = Quaternion.Euler(0, -e.yaw * Mathf.Rad2Deg, 0);
            }

            if (cam != null)
            {
                var off = inMecha ? new Vector3(0, 16, -14) : new Vector3(0, 12, -11);
                cam.transform.position = player.position + off;
                cam.transform.LookAt(player.position);
            }
        }

        private void OnGUI()
        {
            if (rs == null) return;
            var k = Screen.height / 640f;
            var fs = Mathf.Clamp((int)(16f * k), 11, 30);
            var lh = fs * 1.5f;
            var x = 14f * k;
            var y = 24f * k;
            var w = Screen.width * 0.46f;

            var rows = new List<KeyValuePair<string, Color>>();
            rows.Add(new KeyValuePair<string, Color>(
                RaidRules.PhaseLabel(rs) + "  " + RaidRules.FormatMMSS(RaidRules.SecondsLeft(rs)) + "  -  " + ModeLabel(rs) + "  -  HP " + Mathf.CeilToInt(rs.health) + " / " + Mathf.CeilToInt(rs.maxHealth),
                Color.white));
            rows.Add(new KeyValuePair<string, Color>(
                "Bag " + rs.small.Count + " / " + rs.bagSmallMax + " small  -  " + rs.heavy.Count + " / " + RaidData.Config.props.bagHeavyInMecha + " heavy",
                Color.white));
            var chasers = RaidRules.RaidChasers(rs);
            if (rs.phase == RaidPhase.Active && chasers > 0)
                rows.Add(new KeyValuePair<string, Color>("Guards chasing: " + chasers, new Color(1f, 0.45f, 0.4f)));

            float bar = -1f;
            if (rs.phase == RaidPhase.Active)
            {
                var action = RaidRules.RaidActionAt(rs, player.position.x, player.position.z);
                if (action != null)
                {
                    if (!string.IsNullOrEmpty(action.blocked))
                    {
                        rows.Add(new KeyValuePair<string, Color>(action.blocked, new Color(1f, 0.85f, 0.4f)));
                    }
                    else
                    {
                        rows.Add(new KeyValuePair<string, Color>(action.label.Replace("—", "-"), new Color(0.6f, 1f, 0.7f)));
                        var isCall = action.kind == "smallExit" || action.kind == "heavyExit";
                        if (isCall && rs.call != null && rs.call.exitId == action.key) bar = rs.call.progress / action.seconds;
                        else if (!isCall && holdKey == action.key && holdTime > 0) bar = holdTime / action.seconds;
                    }
                }
            }
            if (!string.IsNullOrEmpty(message))
                rows.Add(new KeyValuePair<string, Color>(message, new Color(0.95f, 0.95f, 0.85f)));

            var h = rows.Count * lh + (bar >= 0 ? lh : 0) + fs * 0.8f;
            var prev = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.5f);
            GUI.DrawTexture(new Rect(x - 8f, y - 8f, w + 16f, h + 8f), Texture2D.whiteTexture);
            GUI.color = prev;

            var style = new GUIStyle(GUI.skin.label) { fontSize = fs, wordWrap = true, richText = false };
            var cy = y;
            foreach (var row in rows)
            {
                style.normal.textColor = row.Value;
                GUI.Label(new Rect(x, cy, w, lh + fs * 0.3f), row.Key, style);
                cy += lh;
            }
            if (bar >= 0)
            {
                bar = Mathf.Clamp01(bar);
                GUI.color = new Color(0.2f, 0.85f, 0.45f, 0.95f);
                GUI.DrawTexture(new Rect(x, cy + fs * 0.2f, w * bar, lh * 0.5f), Texture2D.whiteTexture);
                GUI.color = prev;
            }
        }
    }
}
