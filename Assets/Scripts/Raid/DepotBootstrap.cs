// Builds the depot greybox from StreamingAssets/data at runtime and walks a capsule player with WASD.
// The raid rules live in RaidRules.cs; this view is the Unity start of step 6 (planning/23-raid-basis.md).

using System.Collections.Generic;
using UnityEngine;

namespace Breachline.Raid
{
    public class DepotBootstrap : MonoBehaviour
    {
        public float moveSpeed = 6.5f;
        private readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        private Transform player;
        private Camera cam;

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
                // Both windings on each face: the block is lit from either side and needs no backface check.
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
            foreach (var l in RaidData.Loot.loot)
            {
                var key = l.kind == "common" ? "common" : l.kind == "rare" ? "rare" : l.kind == "heavy" ? "heavy" : "fuel";
                Box(root, "loot:" + l.id, Mat(key), new Vector3(l.x, 0.65f, l.z), Vector3.one * 0.6f);
            }

            // Exits
            foreach (var e in map.exits)
            {
                Box(root, "exit:" + e.id, Mat("exit"), new Vector3(e.x, 1.6f, e.z), e.kind == "heavy" ? new Vector3(6, 3.2f, 0.8f) : new Vector3(2.2f, 3.2f, 0.8f));
            }

            // Old mecha at its bay spot
            var oldPos = RaidData.Config.oldMecha;
            Box(root, "oldMecha", Mat("oldMecha"), new Vector3(oldPos.x, 1.8f, oldPos.z), new Vector3(2.2f, 3.6f, 2.2f));

            // Player block
            var p = Box(root, "Player", Mat("player"), new Vector3(map.spawnsFoot[0].x, 1f, map.spawnsFoot[0].z), new Vector3(0.8f, 1.8f, 0.8f));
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
        }

        private void Update()
        {
            if (player == null) return;
            var x = Input.GetAxisRaw("Horizontal");
            var z = Input.GetAxisRaw("Vertical");
            var move = new Vector3(x, 0, z);
            if (move.sqrMagnitude > 0.001f)
            {
                move = move.normalized * (moveSpeed * Time.deltaTime);
                var next = player.position + move;
                // Keep inside the 120 x 120 m map bounds.
                next.x = Mathf.Clamp(next.x, -59f, 59f);
                next.z = Mathf.Clamp(next.z, -59f, 59f);
                player.position = next;
            }
            if (cam != null)
            {
                cam.transform.position = player.position + new Vector3(0, 12, -11);
                cam.transform.LookAt(player.position);
            }
        }
    }
}
