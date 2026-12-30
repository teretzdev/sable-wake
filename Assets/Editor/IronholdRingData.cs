// Loader for Assets/StreamingAssets/data/ironhold-ring.json (Ironhold ring level numbers).
// All positions are world metres. Data source: WorldSmith map item 54 and
// docs/reference/ironhold-3d-ring (ring-viewer.config.mjs, ring-collision.json).
// Used by IronholdRingSceneBuilder and IronholdRingSelfTest.

using System.Collections.Generic;
using System.IO;
using Breachline.Data;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class IronholdRingData
    {
        public class Spawn { public float x, y, z, yaw; }
        public class Walk { public float eye, radius, height, speed, runSpeed; }

        public class RoomDef
        {
            public string id, name, shape, note;
            public int num;
            public float cx, cz, halfX, halfZ, radius;
            public Color color;
        }

        public class ConnDef
        {
            public string id, kind, name, from, to;
            public float x0, x1, z0, z1;
        }

        public class MechDef
        {
            public string name, spec;
            public float x, z, height, baseY, yaw;
        }

        public class LightDef
        {
            public int zone;
            public float x, y, z, weight;
            public Color color;
        }

        public class CamDef
        {
            public string id, label;
            public float x, y, z, lx, ly, lz, fov;
        }

        public class Level
        {
            public string name, source;
            public float wallHeight, wallThickness, doorHeaderY;
            public int stairSteps; public float stairDrop, stairRun;
            public Spawn spawn;
            public Walk walk;
            public readonly List<RoomDef> rooms = new List<RoomDef>();
            public readonly List<ConnDef> connections = new List<ConnDef>();
            public readonly List<MechDef> mechs = new List<MechDef>();
            public readonly List<LightDef> lights = new List<LightDef>();
            public readonly List<CamDef> cams = new List<CamDef>();

            public RoomDef FindRoom(string key)
            {
                if (string.IsNullOrEmpty(key)) return null;
                foreach (var r in rooms) if (r.name == key || r.id == key) return r;
                return null;
            }
        }

        public const string FileName = "ironhold-ring.json";

        static Dictionary<string, object> Obj(Dictionary<string, object> d, string k)
        {
            return d.TryGetValue(k, out var v) && v is Dictionary<string, object> o ? o : new Dictionary<string, object>();
        }

        static List<object> Arr(Dictionary<string, object> d, string k)
        {
            return d.TryGetValue(k, out var v) && v is List<object> l ? l : new List<object>();
        }

        static float Num(Dictionary<string, object> d, string k, float def = 0f)
        {
            return d.TryGetValue(k, out var v) && v is double dv ? (float)dv : def;
        }

        static int Int(Dictionary<string, object> d, string k, int def = 0)
        {
            return d.TryGetValue(k, out var v) && v is double dv ? (int)dv : def;
        }

        static string Str(Dictionary<string, object> d, string k, string def = "")
        {
            return d.TryGetValue(k, out var v) && v is string s ? s : def;
        }

        public static Color Hex(string hex, Color fallback)
        {
            if (string.IsNullOrEmpty(hex)) return fallback;
            string h = hex.StartsWith("#") ? hex.Substring(1) : hex;
            if (h.Length < 6) return fallback;
            int r = System.Convert.ToInt32(h.Substring(0, 2), 16);
            int g = System.Convert.ToInt32(h.Substring(2, 2), 16);
            int b = System.Convert.ToInt32(h.Substring(4, 2), 16);
            return new Color(r / 255f, g / 255f, b / 255f, 1f);
        }

        public static Level Load(string fileName = FileName)
        {
            string path = Path.Combine(Application.streamingAssetsPath, "data", fileName);
            var d = MiniJson.ParseObject(File.ReadAllText(path));
            var L = new Level
            {
                name = Str(d, "name"),
                source = Str(d, "source"),
                wallHeight = Num(d, "wallHeight", 6f),
                wallThickness = Num(d, "wallThickness", 0.45f),
                doorHeaderY = Num(d, "doorHeaderY", 5.3f),
            };

            var sp = Obj(d, "spawn");
            L.spawn = new Spawn { x = Num(sp, "x"), y = Num(sp, "y"), z = Num(sp, "z"), yaw = Num(sp, "yaw", 180f) };
            var wk = Obj(d, "walk");
            L.walk = new Walk { eye = Num(wk, "eye", 1.7f), radius = Num(wk, "radius", 0.38f), height = Num(wk, "height", 1.8f),
                speed = Num(wk, "speed", 4f), runSpeed = Num(wk, "runSpeed", 8f) };

            foreach (var o in Arr(d, "rooms"))
            {
                var r = o as Dictionary<string, object>; if (r == null) continue;
                L.rooms.Add(new RoomDef
                {
                    id = Str(r, "id"), num = Int(r, "num"), name = Str(r, "name"), shape = Str(r, "shape", "rect"),
                    cx = Num(r, "cx"), cz = Num(r, "cz"), halfX = Num(r, "halfX"), halfZ = Num(r, "halfZ"),
                    radius = Num(r, "radius"), color = Hex(Str(r, "color"), Color.white), note = Str(r, "note"),
                });
            }
            foreach (var o in Arr(d, "connections"))
            {
                var c = o as Dictionary<string, object>; if (c == null) continue;
                L.connections.Add(new ConnDef
                {
                    id = Str(c, "id"), kind = Str(c, "kind", "door"), name = Str(c, "name"),
                    from = Str(c, "from"), to = Str(c, "to"),
                    x0 = Num(c, "x0"), x1 = Num(c, "x1"), z0 = Num(c, "z0"), z1 = Num(c, "z1"),
                });
            }
            var st = Obj(d, "stairs");
            L.stairSteps = Int(st, "steps", 5);
            L.stairDrop = Num(st, "drop", 0.55f);
            L.stairRun = Num(st, "stepRun", 2f);
            foreach (var o in Arr(d, "mechs"))
            {
                var m = o as Dictionary<string, object>; if (m == null) continue;
                L.mechs.Add(new MechDef { name = Str(m, "name"), spec = Str(m, "spec"), x = Num(m, "x"), z = Num(m, "z"),
                    height = Num(m, "height"), baseY = Num(m, "baseY"), yaw = Num(m, "yaw") });
            }
            foreach (var o in Arr(d, "lights"))
            {
                var l = o as Dictionary<string, object>; if (l == null) continue;
                L.lights.Add(new LightDef { zone = Int(l, "zone"), x = Num(l, "x"), y = Num(l, "y", 5f), z = Num(l, "z"),
                    weight = Num(l, "weight", 1f), color = Hex(Str(l, "color"), Color.white) });
            }
            foreach (var o in Arr(d, "cams"))
            {
                var c = o as Dictionary<string, object>; if (c == null) continue;
                L.cams.Add(new CamDef { id = Str(c, "id"), label = Str(c, "label"), x = Num(c, "x"), y = Num(c, "y"), z = Num(c, "z"),
                    lx = Num(c, "lx"), ly = Num(c, "ly"), lz = Num(c, "lz"), fov = Num(c, "fov", 60f) });
            }
            return L;
        }
    }
}
