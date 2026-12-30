// Ironhold mech kit: 374-part component kit (mech-kit.json) and the 46 roster mechs with their
// attack loops (mech-roster.json), converted from docs/reference/ironhold-3d-ring by
// scripts/export-unity-mech-kit.mjs. Ported from unity/Breachline/Assets/Scripts/Unity/MechKit.cs.
// Loads from StreamingAssets/data and builds a mech as one mesh with one submesh per kit material
// (boxes and cylinders only; no downloaded art). Data and mesh code only; the Garage bay shows
// the rigged Moveen robot (MoveenAttackRig) and plays the roster attack loops.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Breachline.Data;
using Breachline.World;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering;

namespace Breachline.Garage
{
    public struct KitBoxDef
    {
        public string Mat;
        public float X, Y, Z, W, H, D, Yaw;
    }

    public struct KitCylDef
    {
        public string Mat;
        public float X, Z, R, Y0, Y1;
        public int Segs;
    }

    public sealed class KitPartDef
    {
        public string Id, Group, Name, Gait;
        public float MountY;
        public readonly List<KitBoxDef> Boxes = new List<KitBoxDef>();
        public readonly List<KitCylDef> Cyls = new List<KitCylDef>();

        public int ShapeCount => Boxes.Count + Cyls.Count;
        public bool HasGeometry => Boxes.Count > 0 || Cyls.Count > 0;
    }

    public sealed class KitGroupDef
    {
        public string Id, Label;
    }

    public sealed class KitSpec
    {
        public string Name;
        public readonly List<string> SlotNames = new List<string>();
        public readonly List<string> PartIds = new List<string>();

        public bool Has(string slot) => SlotNames.Contains(slot);
    }

    public sealed class KitClassInfo
    {
        public string Id, Name, Role, Note;
        public KitSpec Spec;
    }

    public sealed class RosterAttack
    {
        public string Key, Name, Kind, Band;
        public float Damage, Reach, Cooldown, Duration, HitAt, Arc;
        // Attack loop data for the Moveen attack rig (item 2): timing frames and the hit event.
        public string Target, EventType, AbilityName, AbilityCategory, RootMotion;
        public int Fps, Windup, Active, Recover, EventFrame, HitboxEnableFrame, HitboxDisableFrame;
        public float EventTime;
        public bool Loop;

        /// <summary>Total loop length in frames (windup + active + recover).</summary>
        public int TotalFrames => Windup + Active + Recover;
    }

    public sealed class RosterMech
    {
        public string Id, Name, Role, Rig, Design, ProfileId;
        public float Height, Mass, Speed, Armor;
        public string[] Weapons;
        public readonly List<RosterAttack> Attacks = new List<RosterAttack>();
    }

    public sealed class IronholdKit
    {
        public const string KitFile = "mech-kit.json";
        public const string RosterFile = "mech-roster.json";

        // The roster mechs in data order (README of the Ironhold kit lists them as 46 mechs):
        // 17 kit roster specs, 8 mech classes, 14 kit samples and 6 runner classes build 45
        // different models, so each roster mech is paired with the model that fits its role.
        // This pairing is a guess. Ids not in the table fall back to the kit order.
        private static readonly string[] RosterSpecPairs =
        {
            "knucklebox=hammermill", "takedown=class:ripper", "aimline=sample:Vanguard-7",
            "tumblejack=sample:Arena Duelist", "peacock=specter", "lurch=class:juggernaut",
            "spin-kicker=phantom", "pitch=display", "counterpunch=class:guardian",
            "thresher=sawfiend", "sabre-dancer=challenger", "aerialist=sample:Reaper Frame",
            "crouchline=stripped", "copycat=sample:Arena Duelist", "breaker=sawfiend",
            "lockstep=sample:Firestorm Prime", "allrounder=challenger", "longstrider=sample:Bulwark Bastion",
            "freestyle=class:brawler", "polecat=phantom", "moodshift=sample:Reaper Frame",
            "lethargy=training", "instructor=class:guardian", "pacesetter=sample:Scorpion Trike",
            "spearhead=phantom", "scramble=class:brawler", "ribbonstorm=challenger",
            "pirouette=specter", "updraft=hammermill", "quakestep=champion",
            "mixmaster=sample:Firestorm Prime", "hardpoint=sample:Warlord Prime",
            "oathblade=sample:Bulwark Bastion", "quickdraw=arena", "twinloop=sample:Arena Duelist",
            "breacher=phantom", "lopehound=chimera", "iron-monk=simian", "greeter=class:guardian",
            "anchorite=sample:Venom Crawler", "skitter=runner:skitter", "springhare=runner:springhare",
            "scissorstep=runner:scissorstep", "pistonjack=runner:pistonjack",
            "needlefoot=runner:needlefoot", "blinkstep=runner:blinkstep",
        };

        private static readonly Dictionary<string, string> RosterSpecMap = BuildRosterSpecMap();

        private static readonly string[] SlotOrder =
        {
            "legs", "torso", "shoulders", "arms", "back", "shoulderWeapon", "handWeapon", "shield", "extras",
        };

        public static IronholdKit Instance { get; private set; }

        /// <summary>True when the last load (Load or LoadRoutine) finished without an error.</summary>
        public static bool Loaded => Instance != null && Instance.IsLoaded;

        public bool IsLoaded { get; private set; }
        public string LoadError { get; private set; }

        public readonly Dictionary<string, KitPartDef> Parts = new Dictionary<string, KitPartDef>();
        public readonly Dictionary<string, Color> MatColors = new Dictionary<string, Color>();
        public readonly Dictionary<string, Color> EmissiveColors = new Dictionary<string, Color>();
        public readonly List<KitGroupDef> Groups = new List<KitGroupDef>();
        public readonly List<KitSpec> RosterSpecs = new List<KitSpec>();     // mechRoster (17)
        public readonly List<KitSpec> Samples = new List<KitSpec>();          // kit samples (14)
        public readonly List<KitSpec> RunnerSpecs = new List<KitSpec>();      // runner classes (6)
        public readonly List<KitClassInfo> Classes = new List<KitClassInfo>(); // mech classes (8)
        public readonly Dictionary<string, KitSpec> SpecsByKey = new Dictionary<string, KitSpec>();
        public readonly List<KitSpec> Showcase = new List<KitSpec>();         // roster + classes + samples (39)
        public readonly List<RosterMech> Roster = new List<RosterMech>();     // 46 roster mechs
        public int AttackCount { get; private set; }
        public int MappedSpecCount { get; private set; }
        public int GroupCount => Groups.Count;

        private readonly HashSet<string> glass = new HashSet<string>();
        private readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        private Material baseMat;
        public float emissionBoost = 1.6f;

        private static Dictionary<string, string> BuildRosterSpecMap()
        {
            var map = new Dictionary<string, string>();
            for (int i = 0; i < RosterSpecPairs.Length; i++)
            {
                string pair = RosterSpecPairs[i];
                int cut = pair.IndexOf('=');
                if (cut > 0) map[pair.Substring(0, cut)] = pair.Substring(cut + 1);
            }
            return map;
        }

        /// <summary>Kit spec key paired with a roster mech id, or null.</summary>
        public static string SpecKeyForRoster(string mechId)
        {
            if (string.IsNullOrEmpty(mechId)) return null;
            return RosterSpecMap.TryGetValue(mechId, out string key) ? key : null;
        }

        // ----- Loading -----

        /// <summary>Read both files with File.ReadAllText (Editor and desktop builds).</summary>
        public static IronholdKit Load(string dir = null)
        {
            var kit = new IronholdKit();
            try
            {
                dir = dir ?? SableData.DefaultDir;
                Dictionary<string, object> root = MiniJson.ParseObject(File.ReadAllText(Path.Combine(dir, KitFile)));
                Dictionary<string, object> rosterRoot = MiniJson.ParseObject(File.ReadAllText(Path.Combine(dir, RosterFile)));
                kit.ParseKit(root);
                kit.ParseRoster(rosterRoot);
                kit.IsLoaded = true;
            }
            catch (Exception e)
            {
                kit.LoadError = e.Message;
                kit.IsLoaded = false;
                Debug.LogError("[Breachline] Ironhold kit load failed: " + e.Message);
            }
            Instance = kit;
            return kit;
        }

        /// <summary>
        /// Read both files on every platform, WebGL included: there StreamingAssets lives on the
        /// web server, so UnityWebRequest is used (same pattern as SableData.LoadRoutine).
        /// </summary>
        public static IEnumerator LoadRoutine(string dir = null, Action<IronholdKit> done = null)
        {
            dir = dir ?? SableData.DefaultDir;
            string[] names = { KitFile, RosterFile };
            string[] texts = new string[names.Length];
            bool ok = true;
            for (int i = 0; i < names.Length; i++)
            {
                string path = dir.Contains("://") ? dir.TrimEnd('/') + "/" + names[i] : Path.Combine(dir, names[i]);
                string url = path.Contains("://") ? path : new Uri(Path.GetFullPath(path)).AbsoluteUri;
                using (var req = UnityWebRequest.Get(url))
                {
                    yield return req.SendWebRequest();
                    if (req.result != UnityWebRequest.Result.Success)
                    {
                        Debug.LogError("[Breachline] Could not load data/" + names[i] + ": " + req.error);
                        ok = false;
                        break;
                    }
                    texts[i] = req.downloadHandler.text;
                }
            }
            var kit = new IronholdKit();
            if (ok)
            {
                try
                {
                    kit.ParseKit(MiniJson.ParseObject(texts[0]));
                    kit.ParseRoster(MiniJson.ParseObject(texts[1]));
                    kit.IsLoaded = true;
                }
                catch (Exception e)
                {
                    kit.LoadError = e.Message;
                    Debug.LogError("[Breachline] Ironhold kit load failed: " + e.Message);
                }
            }
            else
            {
                kit.LoadError = "data files not found";
            }
            Instance = kit;
            done?.Invoke(kit);
        }

        public static IronholdKit EnsureLoaded()
        {
            if (!Loaded) return Load();
            return Instance;
        }

        private void ParseKit(Dictionary<string, object> root)
        {
            foreach (var kv in root.GetObj("matColors"))
            {
                if (kv.Value is string hex) MatColors[kv.Key] = ParseHex(hex);
            }
            foreach (var kv in root.GetObj("emissiveMats"))
            {
                if (kv.Value is string hex) EmissiveColors[kv.Key] = ParseHex(hex);
            }
            foreach (object o in root.GetArr("glassMats")) glass.Add(J.Str(o));
            foreach (object go in root.GetArr("groups"))
            {
                Dictionary<string, object> g = J.Obj(go);
                Groups.Add(new KitGroupDef { Id = g.GetStr("id"), Label = g.GetStr("label") });
            }

            foreach (var kv in root.GetObj("parts"))
            {
                Dictionary<string, object> d = J.Obj(kv.Value);
                var p = new KitPartDef
                {
                    Id = kv.Key,
                    Group = d.GetStr("group"),
                    Name = d.GetStr("name"),
                    Gait = d.GetStr("gait"),
                    MountY = (float)d.GetNum("mountY"),
                };
                foreach (object bo in d.GetArr("boxes"))
                {
                    Dictionary<string, object> b = J.Obj(bo);
                    p.Boxes.Add(new KitBoxDef
                    {
                        Mat = b.GetStr("mat"), X = (float)b.GetNum("x"), Y = (float)b.GetNum("y"), Z = (float)b.GetNum("z"),
                        W = (float)b.GetNum("w", 0.1), H = (float)b.GetNum("h", 0.1), D = (float)b.GetNum("d", 0.1),
                        Yaw = (float)b.GetNum("yaw"),
                    });
                }
                foreach (object co in d.GetArr("cyls"))
                {
                    Dictionary<string, object> c = J.Obj(co);
                    p.Cyls.Add(new KitCylDef
                    {
                        Mat = c.GetStr("mat"), X = (float)c.GetNum("x"), Z = (float)c.GetNum("z"), R = (float)c.GetNum("r", 0.1),
                        Y0 = (float)c.GetNum("y0"), Y1 = (float)c.GetNum("y1"), Segs = c.GetInt("segs", 10),
                    });
                }
                Parts[kv.Key] = p;
            }

            int n = 0;
            foreach (object so in root.GetArr("samples"))
            {
                Dictionary<string, object> d = J.Obj(so);
                string name = d.GetStr("name", "sample-" + n);
                n++;
                KitSpec spec = ParseSpec(name, d);
                Samples.Add(spec);
                SpecsByKey["sample:" + name] = spec;
            }
            foreach (var kv in root.GetObj("mechRoster"))
            {
                KitSpec spec = ParseSpec(kv.Key, J.Obj(kv.Value));
                RosterSpecs.Add(spec);
                SpecsByKey[kv.Key] = spec;
            }
            foreach (object co in root.GetArr("mechClasses"))
            {
                Dictionary<string, object> d = J.Obj(co);
                string id = d.GetStr("id");
                KitSpec spec = ParseSpec(d.GetStr("name"), d.GetObj("spec"));
                var cls = new KitClassInfo
                {
                    Id = id, Name = d.GetStr("name"), Role = d.GetStr("role"), Note = d.GetStr("note"), Spec = spec,
                };
                Classes.Add(cls);
                SpecsByKey["class:" + id] = spec;
            }
            foreach (object co in root.GetArr("runnerClasses"))
            {
                Dictionary<string, object> d = J.Obj(co);
                string id = d.GetStr("id");
                KitSpec spec = ParseSpec(id, d.GetObj("spec"));
                RunnerSpecs.Add(spec);
                SpecsByKey["runner:" + id] = spec;
            }

            Showcase.AddRange(RosterSpecs);
            foreach (KitClassInfo c in Classes) Showcase.Add(c.Spec);
            Showcase.AddRange(Samples);

            if (Parts.Count == 0) throw new FormatException(KitFile + " has no kit parts");
            if (Showcase.Count == 0) throw new FormatException(KitFile + " has no mech specs");
        }

        private void ParseRoster(Dictionary<string, object> root)
        {
            foreach (object mo in root.GetArr("mechs"))
            {
                Dictionary<string, object> d = J.Obj(mo);
                var m = new RosterMech
                {
                    Id = d.GetStr("id"), Name = d.GetStr("name"), Role = d.GetStr("role"), Rig = d.GetStr("rig"),
                    Design = d.GetStr("design"), ProfileId = d.GetStr("profileId"),
                    Height = (float)d.GetNum("height"), Mass = (float)d.GetNum("mass"), Speed = (float)d.GetNum("speed"),
                    Armor = (float)d.GetNum("armor"),
                };
                List<object> weapons = d.GetArr("weapons");
                m.Weapons = new string[weapons.Count];
                for (int i = 0; i < weapons.Count; i++) m.Weapons[i] = J.Str(weapons[i]);
                foreach (object ao in d.GetArr("attacks"))
                {
                    Dictionary<string, object> a = J.Obj(ao);
                    Dictionary<string, object> ev = a.GetObj("event");
                    Dictionary<string, object> ab = a.GetObj("ability");
                    Dictionary<string, object> tm = a.GetObj("timing");
                    Dictionary<string, object> hb = a.GetObj("hitbox");
                    m.Attacks.Add(new RosterAttack
                    {
                        Key = a.GetStr("key"), Name = a.GetStr("name"), Kind = a.GetStr("kind"), Band = a.GetStr("band"),
                        Damage = (float)a.GetNum("damage"), Reach = (float)a.GetNum("reach"), Cooldown = (float)a.GetNum("cooldown"),
                        Duration = (float)a.GetNum("duration"), HitAt = (float)a.GetNum("hitAt"), Arc = (float)a.GetNum("arc"),
                        Target = ev.GetStr("target"), EventType = ev.GetStr("type"),
                        AbilityName = ab.GetStr("name"), AbilityCategory = ab.GetStr("category"),
                        RootMotion = a.GetStr("rootMotion"),
                        Fps = a.GetInt("fps", 30), Windup = tm.GetInt("windup"), Active = tm.GetInt("active"), Recover = tm.GetInt("recover"),
                        EventFrame = ev.GetInt("frame"), EventTime = (float)ev.GetNum("time"),
                        HitboxEnableFrame = hb.GetInt("enableFrame"), HitboxDisableFrame = hb.GetInt("disableFrame"),
                        Loop = a.GetBool("loop", true),
                    });
                }
                Roster.Add(m);
                AttackCount += m.Attacks.Count;
                string key = SpecKeyForRoster(m.Id);
                if (key != null && SpecsByKey.ContainsKey(key)) MappedSpecCount++;
            }
            if (Roster.Count == 0) throw new FormatException(RosterFile + " has no roster mechs");
        }

        private static KitSpec ParseSpec(string name, Dictionary<string, object> d)
        {
            var spec = new KitSpec { Name = name };
            foreach (string slot in SlotOrder)
            {
                if (!d.TryGetValue(slot, out object raw)) continue;
                if (raw is string s)
                {
                    if (s.Length == 0) continue;
                    spec.SlotNames.Add(slot);
                    spec.PartIds.Add(s);
                }
                else if (raw is List<object> list)
                {
                    foreach (object item in list)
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

        private static Color ParseHex(string hex)
        {
            Color fallback = new Color(0.6f, 0.62f, 0.65f, 1f);
            if (string.IsNullOrEmpty(hex)) return fallback;
            string s = hex[0] == '#' ? hex.Substring(1) : hex;
            if (s.Length < 6) return fallback;
            if (!int.TryParse(s.Substring(0, 6), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int rgb)) return fallback;
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
        }

        // ----- Spec lookup -----

        public KitSpec SpecByKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            return SpecsByKey.TryGetValue(key, out KitSpec spec) ? spec : null;
        }

        /// <summary>Kit spec shown for roster mech index (wraps at both ends).</summary>
        public KitSpec SpecForRoster(int index)
        {
            if (Roster.Count == 0) return null;
            int i = ((index % Roster.Count) + Roster.Count) % Roster.Count;
            RosterMech mech = Roster[i];
            if (mech != null)
            {
                string key = SpecKeyForRoster(mech.Id);
                if (key != null && SpecsByKey.TryGetValue(key, out KitSpec mapped)) return mapped;
            }
            if (Showcase.Count == 0) return null;
            return Showcase[i % Showcase.Count];
        }

        // Height of the legs part in source units (used to place the torso frame).
        public float LegLift(KitSpec spec)
        {
            if (spec == null) return 0f;
            for (int i = 0; i < spec.PartIds.Count; i++)
            {
                if (spec.SlotNames[i] != "legs") continue;
                if (Parts.TryGetValue(spec.PartIds[i], out KitPartDef p)) return p.MountY;
            }
            return 0f;
        }

        // ----- Materials -----

        private Material MatFor(string matName)
        {
            if (mats.TryGetValue(matName, out Material m)) return m;
            Color c = MatColors.TryGetValue(matName, out Color col) ? col : new Color(0.6f, 0.62f, 0.65f, 1f);
            // GreyboxMat lives in Resources so the Standard shader is in the WebGL build too.
            if (baseMat == null)
            {
                baseMat = Resources.Load<Material>("GreyboxMat");
                if (baseMat == null)
                {
                    Shader shader = Shader.Find("Standard");
                    if (shader == null) shader = Shader.Find("Sprites/Default");
                    baseMat = new Material(shader);
                }
            }
            m = new Material(baseMat) { name = "Ironhold_" + matName };
            m.SetColor("_Color", c);
            if (EmissiveColors.TryGetValue(matName, out Color em))
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", em * emissionBoost);
            }
            m.hideFlags = HideFlags.DontSave;
            mats[matName] = m;
            return m;
        }

        // ----- Mesh building -----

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

        private static void AddBoxGeometry(Geo g, KitBoxDef b, float lift, float scale)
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

        private static void AddCylGeometry(Geo g, KitCylDef c, float lift, float scale)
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
                // Side quad (flat shaded).
                int i0 = g.V.Count;
                g.V.Add(b0); g.V.Add(t0); g.V.Add(t1); g.V.Add(b1);
                g.N.Add(d0); g.N.Add(d0); g.N.Add(d1); g.N.Add(d1);
                g.T.Add(i0); g.T.Add(i0 + 1); g.T.Add(i0 + 2);
                g.T.Add(i0); g.T.Add(i0 + 2); g.T.Add(i0 + 3);
                // Top cap.
                int c0 = g.V.Count;
                g.V.Add(p0 + Vector3.up * y1); g.V.Add(t1); g.V.Add(t0);
                g.N.Add(Vector3.up); g.N.Add(Vector3.up); g.N.Add(Vector3.up);
                g.T.Add(c0); g.T.Add(c0 + 1); g.T.Add(c0 + 2);
                // Bottom cap.
                int c1 = g.V.Count;
                g.V.Add(p0 + Vector3.up * y0); g.V.Add(b0); g.V.Add(b1);
                g.N.Add(Vector3.down); g.N.Add(Vector3.down); g.N.Add(Vector3.down);
                g.T.Add(c1); g.T.Add(c1 + 1); g.T.Add(c1 + 2);
            }
        }

        /// <summary>Build a mech as one GameObject: one mesh, one submesh per kit material. Null if empty.</summary>
        public GameObject Build(KitSpec spec, float scale, Transform parent, string name)
        {
            if (spec == null) return null;
            float lift = LegLift(spec);
            var order = new List<string>();
            var geos = new Dictionary<string, Geo>();
            for (int i = 0; i < spec.PartIds.Count; i++)
            {
                if (!Parts.TryGetValue(spec.PartIds[i], out KitPartDef part)) continue;
                float oy = spec.SlotNames[i] == "legs" ? 0f : lift;
                for (int b = 0; b < part.Boxes.Count; b++)
                {
                    KitBoxDef box = part.Boxes[b];
                    if (!geos.TryGetValue(box.Mat, out Geo g)) { g = new Geo(); geos[box.Mat] = g; order.Add(box.Mat); }
                    AddBoxGeometry(g, box, oy, scale);
                }
                for (int c = 0; c < part.Cyls.Count; c++)
                {
                    KitCylDef cyl = part.Cyls[c];
                    if (!geos.TryGetValue(cyl.Mat, out Geo g)) { g = new Geo(); geos[cyl.Mat] = g; order.Add(cyl.Mat); }
                    AddCylGeometry(g, cyl, oy, scale);
                }
            }
            if (order.Count == 0) return null;

            var verts = new List<Vector3>();
            var norms = new List<Vector3>();
            var tris = new List<int[]>();
            var mats = new List<Material>();
            foreach (string matName in order)
            {
                Geo g = geos[matName];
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

            var mesh = new Mesh { name = "Ironhold_" + spec.Name };
            mesh.vertices = verts.ToArray();
            mesh.normals = norms.ToArray();
            mesh.subMeshCount = tris.Count;
            for (int i = 0; i < tris.Count; i++) mesh.SetTriangles(tris[i], i);
            mesh.RecalculateBounds();

            var root = new GameObject(string.IsNullOrEmpty(name) ? "Ironhold_" + spec.Name : name);
            if (parent != null) root.transform.SetParent(parent, false);
            root.layer = Layers.Mech;
            root.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = root.AddComponent<MeshRenderer>();
            mr.sharedMaterials = mats.ToArray();
            mr.shadowCastingMode = ShadowCastingMode.On;
            mr.receiveShadows = true;
            return root;
        }
    }
}
