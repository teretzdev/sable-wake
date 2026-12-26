// Mecha component kit: loads StreamingAssets/mech-kit.json and mech-roster.json
// (converted from docs/reference/ironhold-3d-ring by scripts/export-unity-mech-kit.mjs)
// and builds mechs as textured-colour meshes from boxes and cylinders.

using System.Collections.Generic;
using System.IO;
using Breachline.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Breachline.UnityRuntime
{
    public struct BoxDef
    {
        public string Mat;
        public float X, Y, Z, W, H, D, Yaw;
    }

    public struct CylDef
    {
        public string Mat;
        public float X, Z, R, Y0, Y1;
        public int Segs;
    }

    public sealed class PartDef
    {
        public string Id, Group, Name, Gait;
        public float MountY;
        public readonly List<BoxDef> Boxes = new List<BoxDef>();
        public readonly List<CylDef> Cyls = new List<CylDef>();
    }

    public sealed class MechSpec
    {
        public string Name;
        public readonly List<string> SlotNames = new List<string>();
        public readonly List<string> PartIds = new List<string>();

        public bool Has(string slot) => SlotNames.Contains(slot);
    }

    public sealed class MechClassInfo
    {
        public string Id, Name, Role, Note;
        public MechSpec Spec;
    }

    public sealed class RosterAttack
    {
        public string Name, Kind, Band;
        public float Damage, Reach, Cooldown;
    }

    public sealed class RosterMech
    {
        public string Id, Name, Role, Rig, Design, ProfileId;
        public float Height, Mass, Speed, Armor;
        public string[] Weapons;
        public readonly List<RosterAttack> Attacks = new List<RosterAttack>();
    }

    public sealed class MechKit
    {
        public static MechKit Instance;

        private static readonly string[] SlotOrder =
        {
            "legs", "torso", "shoulders", "arms", "back", "shoulderWeapon", "handWeapon", "shield", "extras",
        };

        public readonly Dictionary<string, PartDef> Parts = new Dictionary<string, PartDef>();
        public readonly Dictionary<string, Color> MatColors = new Dictionary<string, Color>();
        private readonly HashSet<string> _emissive = new HashSet<string>();
        private readonly HashSet<string> _glass = new HashSet<string>();
        private readonly Dictionary<string, Material> _mats = new Dictionary<string, Material>();
        public readonly List<MechSpec> Samples = new List<MechSpec>();
        public readonly List<MechSpec> RosterSpecs = new List<MechSpec>();
        public readonly List<MechClassInfo> Classes = new List<MechClassInfo>();
        public readonly List<RosterMech> Roster = new List<RosterMech>();
        public readonly List<MechSpec> Showcase = new List<MechSpec>();
        public bool Loaded;
        public string LoadError;

        public static MechKit Load()
        {
            var kit = new MechKit();
            Instance = kit;
            try
            {
                string dir = Application.streamingAssetsPath;
                var root = MiniJson.ParseObject(File.ReadAllText(Path.Combine(dir, "mech-kit.json")));
                var rosterRoot = MiniJson.ParseObject(File.ReadAllText(Path.Combine(dir, "mech-roster.json")));
                kit.ParseKit(root);
                kit.ParseRoster(rosterRoot);
                kit.Loaded = true;
            }
            catch (System.Exception e)
            {
                kit.LoadError = e.Message;
                Debug.LogError("MechKit load failed: " + e.Message);
            }
            return kit;
        }

        private void ParseKit(Dictionary<string, object> root)
        {
            var colors = root.GetObj("matColors");
            foreach (var kv in colors)
            {
                if (kv.Value is string hex) MatColors[kv.Key] = Pal.Hex(hex);
            }
            foreach (var o in root.GetArr("emissiveMats")) _emissive.Add(J.Str(o));
            foreach (var o in root.GetArr("glassMats")) _glass.Add(J.Str(o));

            var partsObj = root.GetObj("parts");
            foreach (var kv in partsObj)
            {
                var d = J.Obj(kv.Value);
                var p = new PartDef
                {
                    Id = kv.Key,
                    Group = d.GetStr("group"),
                    Name = d.GetStr("name"),
                    Gait = d.GetStr("gait"),
                    MountY = (float)d.GetNum("mountY"),
                };
                foreach (var bo in d.GetArr("boxes"))
                {
                    var b = J.Obj(bo);
                    p.Boxes.Add(new BoxDef
                    {
                        Mat = b.GetStr("mat"), X = (float)b.GetNum("x"), Y = (float)b.GetNum("y"), Z = (float)b.GetNum("z"),
                        W = (float)b.GetNum("w", 0.1), H = (float)b.GetNum("h", 0.1), D = (float)b.GetNum("d", 0.1),
                        Yaw = (float)b.GetNum("yaw"),
                    });
                }
                foreach (var co in d.GetArr("cyls"))
                {
                    var c = J.Obj(co);
                    p.Cyls.Add(new CylDef
                    {
                        Mat = c.GetStr("mat"), X = (float)c.GetNum("x"), Z = (float)c.GetNum("z"), R = (float)c.GetNum("r", 0.1),
                        Y0 = (float)c.GetNum("y0"), Y1 = (float)c.GetNum("y1"), Segs = c.GetInt("segs", 10),
                    });
                }
                Parts[kv.Key] = p;
            }

            int n = 0;
            foreach (var so in root.GetArr("samples"))
            {
                Samples.Add(ParseSpec("sample-" + (n++), J.Obj(so)));
            }
            var rosterObj = root.GetObj("mechRoster");
            foreach (var kv in rosterObj)
            {
                RosterSpecs.Add(ParseSpec(kv.Key, J.Obj(kv.Value)));
            }
            foreach (var co in root.GetArr("mechClasses"))
            {
                var d = J.Obj(co);
                var cls = new MechClassInfo
                {
                    Id = d.GetStr("id"), Name = d.GetStr("name"), Role = d.GetStr("role"), Note = d.GetStr("note"),
                    Spec = ParseSpec(d.GetStr("name"), d.GetObj("spec")),
                };
                Classes.Add(cls);
            }
            // Visual choice for each roster mech: kit roster specs first, then classes, then samples.
            Showcase.AddRange(RosterSpecs);
            foreach (var c in Classes) Showcase.Add(c.Spec);
            Showcase.AddRange(Samples);
        }

        private void ParseRoster(Dictionary<string, object> root)
        {
            foreach (var mo in root.GetArr("mechs"))
            {
                var d = J.Obj(mo);
                var m = new RosterMech
                {
                    Id = d.GetStr("id"), Name = d.GetStr("name"), Role = d.GetStr("role"), Rig = d.GetStr("rig"),
                    Design = d.GetStr("design"), ProfileId = d.GetStr("profileId"),
                    Height = (float)d.GetNum("height"), Mass = (float)d.GetNum("mass"), Speed = (float)d.GetNum("speed"),
                    Armor = (float)d.GetNum("armor"),
                };
                var weapons = d.GetArr("weapons");
                m.Weapons = new string[weapons.Count];
                for (int i = 0; i < weapons.Count; i++) m.Weapons[i] = J.Str(weapons[i]);
                foreach (var ao in d.GetArr("attacks"))
                {
                    var a = J.Obj(ao);
                    m.Attacks.Add(new RosterAttack
                    {
                        Name = a.GetStr("name"), Kind = a.GetStr("kind"), Band = a.GetStr("band"),
                        Damage = (float)a.GetNum("damage"), Reach = (float)a.GetNum("reach"), Cooldown = (float)a.GetNum("cooldown"),
                    });
                }
                Roster.Add(m);
            }
        }

        private static MechSpec ParseSpec(string name, Dictionary<string, object> d)
        {
            var spec = new MechSpec { Name = name };
            foreach (var slot in SlotOrder)
            {
                if (!d.TryGetValue(slot, out var raw)) continue;
                if (raw is string s)
                {
                    if (s.Length == 0) continue;
                    spec.SlotNames.Add(slot);
                    spec.PartIds.Add(s);
                }
                else if (raw is List<object> list)
                {
                    foreach (var item in list)
                    {
                        if (item is string si && si.Length > 0)
                        {
                            spec.SlotNames.Add(slot);
                            spec.PartIds.Add(si);
                        }
                    }
                }
            }
            return spec;
        }

        public MechSpec SpecForRoster(int index)
        {
            if (Showcase.Count == 0) return null;
            return Showcase[((index % Showcase.Count) + Showcase.Count) % Showcase.Count];
        }

        public MechSpec SpecById(string name)
        {
            foreach (var s in RosterSpecs) if (s.Name == name) return s;
            foreach (var c in Classes) if (c.Id == name || c.Name == name) return c.Spec;
            foreach (var s in Samples) if (s.Name == name) return s;
            return RosterSpecs.Count > 0 ? RosterSpecs[0] : null;
        }

        // Height of the legs part in source units (used to place the torso frame).
        public float LegLift(MechSpec spec)
        {
            for (int i = 0; i < spec.PartIds.Count; i++)
            {
                if (spec.SlotNames[i] != "legs") continue;
                if (Parts.TryGetValue(spec.PartIds[i], out var p)) return p.MountY;
            }
            return 0f;
        }

        private Material MatFor(string matName)
        {
            if (_mats.TryGetValue(matName, out var m)) return m;
            Color c = MatColors.TryGetValue(matName, out var col) ? col : new Color(0.6f, 0.62f, 0.65f, 1f);
            m = Prim.Mat(c, _emissive.Contains(matName) ? 1.6f : 0f, _glass.Contains(matName) ? 0.4f : 1f);
            _mats[matName] = m;
            return m;
        }

        private sealed class Geo
        {
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<Vector3> N = new List<Vector3>();
            public readonly List<int> T = new List<int>();
        }

        private static void AddQuad(Geo g, Vector3 center, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal, float yaw, float scale)
        {
            int i0 = g.V.Count;
            float co = Mathf.Cos(yaw), si = Mathf.Sin(yaw);
            Vector3 nn = new Vector3(normal.x * co + normal.z * si, normal.y, -normal.x * si + normal.z * co);
            AddCorner(g, center, a, co, si, scale, nn);
            AddCorner(g, center, b, co, si, scale, nn);
            AddCorner(g, center, c, co, si, scale, nn);
            AddCorner(g, center, d, co, si, scale, nn);
            g.T.Add(i0); g.T.Add(i0 + 1); g.T.Add(i0 + 2);
            g.T.Add(i0); g.T.Add(i0 + 2); g.T.Add(i0 + 3);
        }

        private static void AddCorner(Geo g, Vector3 center, Vector3 corner, float co, float si, float scale, Vector3 normal)
        {
            float x = corner.x * co + corner.z * si;
            float z = -corner.x * si + corner.z * co;
            g.V.Add(center + new Vector3(x, corner.y, z) * scale);
            g.N.Add(normal);
        }

        private static void AddBoxGeometry(Geo g, BoxDef b, float lift, float scale)
        {
            float hx = b.W * 0.5f, hy = b.H * 0.5f, hz = b.D * 0.5f;
            Vector3 center = new Vector3(b.X, b.Y + lift, b.Z) * scale;
            AddQuad(g, center, new Vector3(hx, -hy, hz), new Vector3(hx, -hy, -hz), new Vector3(hx, hy, -hz), new Vector3(hx, hy, hz), Vector3.right, b.Yaw, scale);
            AddQuad(g, center, new Vector3(-hx, -hy, -hz), new Vector3(-hx, -hy, hz), new Vector3(-hx, hy, hz), new Vector3(-hx, hy, -hz), Vector3.left, b.Yaw, scale);
            AddQuad(g, center, new Vector3(-hx, hy, hz), new Vector3(hx, hy, hz), new Vector3(hx, hy, -hz), new Vector3(-hx, hy, -hz), Vector3.up, b.Yaw, scale);
            AddQuad(g, center, new Vector3(-hx, -hy, -hz), new Vector3(hx, -hy, -hz), new Vector3(hx, -hy, hz), new Vector3(-hx, -hy, hz), Vector3.down, b.Yaw, scale);
            AddQuad(g, center, new Vector3(-hx, -hy, hz), new Vector3(hx, -hy, hz), new Vector3(hx, hy, hz), new Vector3(-hx, hy, hz), Vector3.forward, b.Yaw, scale);
            AddQuad(g, center, new Vector3(hx, -hy, -hz), new Vector3(-hx, -hy, -hz), new Vector3(-hx, hy, -hz), new Vector3(hx, hy, -hz), Vector3.back, b.Yaw, scale);
        }

        private static void AddCylGeometry(Geo g, CylDef c, float lift, float scale)
        {
            int segs = Mathf.Max(6, c.Segs);
            float r = c.R * scale;
            float y0 = (c.Y0 + lift) * scale;
            float y1 = (c.Y1 + lift) * scale;
            float cx = c.X * scale, cz = c.Z * scale;
            for (int i = 0; i < segs; i++)
            {
                float a0 = (i / (float)segs) * Mathf.PI * 2f;
                float a1 = ((i + 1) / (float)segs) * Mathf.PI * 2f;
                Vector3 d0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0));
                Vector3 d1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1));
                Vector3 p0 = new Vector3(cx, 0f, cz);
                Vector3 b0 = p0 + d0 * r + Vector3.up * y0;
                Vector3 t0 = p0 + d0 * r + Vector3.up * y1;
                Vector3 b1 = p0 + d1 * r + Vector3.up * y0;
                Vector3 t1 = p0 + d1 * r + Vector3.up * y1;
                // side quad (flat shaded)
                int i0 = g.V.Count;
                g.V.Add(b0); g.V.Add(t0); g.V.Add(t1); g.V.Add(b1);
                g.N.Add(d0); g.N.Add(d0); g.N.Add(d1); g.N.Add(d1);
                g.T.Add(i0); g.T.Add(i0 + 1); g.T.Add(i0 + 2);
                g.T.Add(i0); g.T.Add(i0 + 2); g.T.Add(i0 + 3);
                // top cap
                int c0 = g.V.Count;
                g.V.Add(p0 + Vector3.up * y1); g.V.Add(t1); g.V.Add(t0);
                g.N.Add(Vector3.up); g.N.Add(Vector3.up); g.N.Add(Vector3.up);
                g.T.Add(c0); g.T.Add(c0 + 1); g.T.Add(c0 + 2);
                // bottom cap
                int c1 = g.V.Count;
                g.V.Add(p0 + Vector3.up * y0); g.V.Add(b0); g.V.Add(b1);
                g.N.Add(Vector3.down); g.N.Add(Vector3.down); g.N.Add(Vector3.down);
                g.T.Add(c1); g.T.Add(c1 + 1); g.T.Add(c1 + 2);
            }
        }

        // Build a mech GameObject (one mesh with one submesh per material). Returns null if empty.
        public GameObject Build(MechSpec spec, float scale, Transform parent, string name)
        {
            if (spec == null) return null;
            float lift = LegLift(spec);
            var order = new List<string>();
            var geos = new Dictionary<string, Geo>();
            for (int i = 0; i < spec.PartIds.Count; i++)
            {
                if (!Parts.TryGetValue(spec.PartIds[i], out var part)) continue;
                float oy = spec.SlotNames[i] == "legs" ? 0f : lift;
                for (int b = 0; b < part.Boxes.Count; b++)
                {
                    var box = part.Boxes[b];
                    if (!geos.TryGetValue(box.Mat, out var g)) { g = new Geo(); geos[box.Mat] = g; order.Add(box.Mat); }
                    AddBoxGeometry(g, box, oy, scale);
                }
                for (int c = 0; c < part.Cyls.Count; c++)
                {
                    var cyl = part.Cyls[c];
                    if (!geos.TryGetValue(cyl.Mat, out var g)) { g = new Geo(); geos[cyl.Mat] = g; order.Add(cyl.Mat); }
                    AddCylGeometry(g, cyl, oy, scale);
                }
            }
            if (order.Count == 0) return null;

            var verts = new List<Vector3>();
            var norms = new List<Vector3>();
            var tris = new List<int[]>();
            var mats = new List<Material>();
            foreach (var matName in order)
            {
                var g = geos[matName];
                if (g.V.Count == 0) continue;
                int baseIndex = verts.Count;
                verts.AddRange(g.V);
                norms.AddRange(g.N);
                var t = new int[g.T.Count];
                for (int i = 0; i < t.Length; i++) t[i] = g.T[i] + baseIndex;
                tris.Add(t);
                mats.Add(MatFor(matName));
            }
            if (tris.Count == 0) return null;

            var mesh = new Mesh();
            mesh.name = "Mech_" + spec.Name;
            mesh.vertices = verts.ToArray();
            mesh.normals = norms.ToArray();
            mesh.subMeshCount = tris.Count;
            for (int i = 0; i < tris.Count; i++) mesh.SetTriangles(tris[i], i);
            mesh.RecalculateBounds();

            var root = new GameObject(string.IsNullOrEmpty(name) ? "Mech_" + spec.Name : name);
            if (parent != null) root.transform.SetParent(parent, false);
            root.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = root.AddComponent<MeshRenderer>();
            mr.sharedMaterials = mats.ToArray();
            mr.shadowCastingMode = ShadowCastingMode.On;
            mr.receiveShadows = true;
            return root;
        }
    }
}
