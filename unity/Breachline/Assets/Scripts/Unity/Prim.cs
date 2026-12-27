// Shared colours, materials and simple box / cylinder primitives for the Unity scenes.
// Everything is built from code at runtime: no imported models or textures.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Breachline.UnityRuntime
{
    public static class Pal
    {
        public static Color Hex(string hex)
        {
            if (string.IsNullOrEmpty(hex)) return Color.magenta;
            if (hex[0] == '#') hex = hex.Substring(1);
            if (hex.Length == 3)
                hex = new string(new[] { hex[0], hex[0], hex[1], hex[1], hex[2], hex[2] });
            if (hex.Length < 6) return Color.magenta;
            int r = HexPair(hex, 0), g = HexPair(hex, 2), b = HexPair(hex, 4);
            return new Color(r / 255f, g / 255f, b / 255f, 1f);
        }

        private static int HexPair(string s, int i)
        {
            return HexDigit(s[i]) * 16 + HexDigit(s[i + 1]);
        }

        private static int HexDigit(char c)
        {
            if (c >= '0' && c <= '9') return c - '0';
            if (c >= 'a' && c <= 'f') return c - 'a' + 10;
            if (c >= 'A' && c <= 'F') return c - 'A' + 10;
            return 0;
        }

        public static Color A(Color c, float a) => new Color(c.r, c.g, c.b, a);

        // UI
        public static readonly Color Bg = Hex("#0b0f13");
        public static readonly Color Panel = Hex("#141a21");
        public static readonly Color PanelLight = Hex("#1d2630");
        public static readonly Color Line = Hex("#2c3945");
        public static readonly Color TextMain = Hex("#e8eef4");
        public static readonly Color TextDim = Hex("#8fa1b3");
        public static readonly Color Accent = Hex("#f0b23a");
        public static readonly Color Cyan = Hex("#57d6e8");
        public static readonly Color Good = Hex("#58c97a");
        public static readonly Color Bad = Hex("#e2544b");
        public static readonly Color Warn = Hex("#f08a2c");

        // Raid world
        public static readonly Color Ground = Hex("#161c22");
        public static readonly Color YardFloor = Hex("#20262c");
        public static readonly Color WallDepot = Hex("#3d4650");
        public static readonly Color WallRoom = Hex("#4a4238");
        public static readonly Color WallTop = Hex("#5a6570");
        public static readonly Color Door = Hex("#1a1e22");
        public static readonly Color Gate = Hex("#cfa12a");
        public static readonly Color Vent = Hex("#2c3a3a");
        public static readonly Color ExitSmall = Hex("#3fae6a");
        public static readonly Color ExitHeavy = Hex("#d89b2c");
        public static readonly Color ExitLocked = Hex("#4a3a2a");
        public static readonly Color ReactorBody = Hex("#2b353d");
        public static readonly Color ReactorGlow = Hex("#4fe3c1");
        public static readonly Color StormFog = Hex("#7a3b2c");
        public static readonly Color StormAmbient = Hex("#3a1a16");
        public static readonly Color StormSky = Hex("#2a1712");
        public static readonly Color StormFlash = Hex("#c9b6b2");
        public static readonly Color NightAmbient = Hex("#3c4756");
    }

    public static class Prim
    {
        private static Mesh _cube;
        private static Mesh _cyl;
        private static readonly Dictionary<string, Material> Mats = new Dictionary<string, Material>();

        public static Material Mat(Color c, float emissive = 0f, float alpha = 1f)
        {
            string key = Mathf.RoundToInt(c.r * 255) + "_" + Mathf.RoundToInt(c.g * 255) + "_" + Mathf.RoundToInt(c.b * 255)
                + "_" + Mathf.RoundToInt(emissive * 100) + "_" + Mathf.RoundToInt(alpha * 100);
            if (Mats.TryGetValue(key, out var m)) return m;
            var sh = Shader.Find("Standard");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            m = new Material(sh);
            m.color = new Color(c.r, c.g, c.b, alpha);
            if (emissive > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", new Color(c.r, c.g, c.b, 1f) * emissive);
                // Emissive materials also light their own surface in the Sprites fallback.
                m.color = new Color(c.r * 1.15f, c.g * 1.15f, c.b * 1.15f, alpha);
            }
            if (alpha < 1f)
            {
                m.SetFloat("_Mode", 3f);
                m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite", 0f);
                m.EnableKeyword("_ALPHABLEND_ON");
                m.renderQueue = 3000;
            }
            Mats[key] = m;
            return m;
        }

        public static Mesh CubeMesh
        {
            get
            {
                if (_cube == null) _cube = MakeCube();
                return _cube;
            }
        }

        public static Mesh CylMesh
        {
            get
            {
                if (_cyl == null) _cyl = MakeCylinder(20);
                return _cyl;
            }
        }

        private static Mesh MakeCube()
        {
            // Unit cube centred at the origin, 24 vertices with flat normals.
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var t = new List<int>();
            float h = 0.5f;
            Vector3[] normals =
            {
                Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back,
            };
            Vector3[][] faces =
            {
                new[] { new Vector3(h, -h, h), new Vector3(h, -h, -h), new Vector3(h, h, -h), new Vector3(h, h, h) },
                new[] { new Vector3(-h, -h, -h), new Vector3(-h, -h, h), new Vector3(-h, h, h), new Vector3(-h, h, -h) },
                new[] { new Vector3(-h, h, h), new Vector3(h, h, h), new Vector3(h, h, -h), new Vector3(-h, h, -h) },
                new[] { new Vector3(-h, -h, -h), new Vector3(h, -h, -h), new Vector3(h, -h, h), new Vector3(-h, -h, h) },
                new[] { new Vector3(-h, -h, h), new Vector3(h, -h, h), new Vector3(h, h, h), new Vector3(-h, h, h) },
                new[] { new Vector3(h, -h, -h), new Vector3(-h, -h, -h), new Vector3(-h, h, -h), new Vector3(h, h, -h) },
            };
            for (int f = 0; f < 6; f++)
            {
                int i0 = v.Count;
                for (int k = 0; k < 4; k++)
                {
                    v.Add(faces[f][k]);
                    n.Add(normals[f]);
                }
                t.Add(i0); t.Add(i0 + 1); t.Add(i0 + 2);
                t.Add(i0); t.Add(i0 + 2); t.Add(i0 + 3);
            }
            var mesh = new Mesh();
            mesh.name = "BreachlineCube";
            mesh.vertices = v.ToArray();
            mesh.normals = n.ToArray();
            mesh.triangles = t.ToArray();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh MakeCylinder(int segs)
        {
            // Unit cylinder: radius 0.5, from y = -0.5 to y = 0.5, flat side normals.
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var t = new List<int>();
            for (int i = 0; i < segs; i++)
            {
                float a0 = (i / (float)segs) * Mathf.PI * 2f;
                float a1 = ((i + 1) / (float)segs) * Mathf.PI * 2f;
                Vector3 d0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0));
                Vector3 d1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1));
                Vector3 b0 = d0 * 0.5f + Vector3.down * 0.5f;
                Vector3 t0 = d0 * 0.5f + Vector3.up * 0.5f;
                Vector3 b1 = d1 * 0.5f + Vector3.down * 0.5f;
                Vector3 t1 = d1 * 0.5f + Vector3.up * 0.5f;
                int i0 = v.Count;
                v.Add(b0); v.Add(t0); v.Add(t1); v.Add(b1);
                n.Add(d0); n.Add(d0); n.Add(d1); n.Add(d1);
                t.Add(i0); t.Add(i0 + 1); t.Add(i0 + 2);
                t.Add(i0); t.Add(i0 + 2); t.Add(i0 + 3);
                // top cap
                int c0 = v.Count;
                v.Add(Vector3.up * 0.5f); v.Add(t1); v.Add(t0);
                n.Add(Vector3.up); n.Add(Vector3.up); n.Add(Vector3.up);
                t.Add(c0); t.Add(c0 + 1); t.Add(c0 + 2);
                // bottom cap
                int c1 = v.Count;
                v.Add(Vector3.down * 0.5f); v.Add(b0); v.Add(b1);
                n.Add(Vector3.down); n.Add(Vector3.down); n.Add(Vector3.down);
                t.Add(c1); t.Add(c1 + 1); t.Add(c1 + 2);
            }
            var mesh = new Mesh();
            mesh.name = "BreachlineCylinder";
            mesh.vertices = v.ToArray();
            mesh.normals = n.ToArray();
            mesh.triangles = t.ToArray();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Color color, float yawDeg = 0f, float emissive = 0f, float alpha = 1f)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yawDeg, 0f);
            go.transform.localScale = size;
            go.AddComponent<MeshFilter>().sharedMesh = CubeMesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = Mat(color, emissive, alpha);
            r.shadowCastingMode = ShadowCastingMode.On;
            r.receiveShadows = true;
            return go;
        }

        public static GameObject Cyl(string name, Transform parent, Vector3 pos, float radius, float height, Color color, float emissive = 0f, float alpha = 1f, float yawDeg = 0f)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yawDeg, 0f);
            go.transform.localScale = new Vector3(radius * 2f, height, radius * 2f);
            go.AddComponent<MeshFilter>().sharedMesh = CylMesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = Mat(color, emissive, alpha);
            r.shadowCastingMode = ShadowCastingMode.On;
            r.receiveShadows = true;
            return go;
        }
    }
}
