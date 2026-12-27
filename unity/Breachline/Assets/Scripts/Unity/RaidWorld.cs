// Builds the raid depot in 3D from the engine-free raid data (RaidData) and keeps its
// visuals in step with the raid state: loot, exits, old mecha, reactor pulse and storm.

using System.Collections.Generic;
using Breachline.Core;
using UnityEngine;

namespace Breachline.UnityRuntime
{
    public sealed class RaidWorld
    {
        public Transform Root;
        private readonly Dictionary<string, GameObject> _loot = new Dictionary<string, GameObject>();
        private GameObject _oldMecha;
        private Renderer _reactorCore;
        private Renderer _reactorBase;
        private Light _sun;
        private Light _reactorLight;
        private readonly Renderer[] _exitBeacons = new Renderer[3];
        private readonly Renderer[] _exitPads = new Renderer[3];
        private int _lastExitState = -1;
        private int _lastStorm = -1;
        private RainFx _rain;
        private Material _glassMat;

        private static readonly Color[] CoverColours =
        {
            Pal.Hex("#6b5334"), // Crates
            Pal.Hex("#46525e"), // Tank
            Pal.Hex("#5a6570"), // Pipe
            Pal.Hex("#575047"), // BrokenWall
            Pal.Hex("#8a7a62"), // Dummy
            Pal.Hex("#3d454e"), // Tower
            Pal.Hex("#48525c"), // Catwalk
            Pal.Hex("#5f564c"), // Ramp
        };

        private static Color CoverColour(CoverKind k) => CoverColours[(int)k];

        private static float R(float v) => (float)v;
        private static Vector3 V(double x, double y, double z) => new Vector3((float)x, (float)y, (float)z);

        public void Build(Transform parent)
        {
            Root = new GameObject("RaidWorld").transform;
            Root.SetParent(parent, false);

            Prim.Box("Ground", Root, new Vector3(0f, -0.06f, 0f), new Vector3(170f, 0.12f, 170f), Pal.Ground);
            Prim.Box("CompoundFloor", Root, new Vector3(0f, -0.01f, 0f), new Vector3(76.2f, 0.06f, 72.2f), Pal.YardFloor);
            // Hangar bays look: darker strips under the three bays on x < -18.
            Prim.Box("HangarFloor", Root, new Vector3(-28f, 0.015f, 0f), new Vector3(19.6f, 0.05f, 72.2f), Pal.Hex("#1d2329"));
            // Vent tunnel floor.
            Prim.Box("VentTunnel", Root, new Vector3(26.1f, 0.02f, -40f), new Vector3(2.4f, 0.05f, 10f), Pal.Vent);

            foreach (var w in RaidData.Walls) AddWall(w);
            foreach (var d in RaidData.Doors) AddDoor(d);
            foreach (var g in RaidData.Gates) AddGate(g);
            foreach (var v in RaidData.Vents) AddVent(v);
            for (int i = 0; i < RaidData.Cover.Length; i++) AddCover(RaidData.Cover[i], i);
            BuildExits();
            BuildReactor();
            BuildOldMecha();
            BuildLoot();

            // Night lighting; ApplyLook changes it during the storm.
            var sunGo = new GameObject("RaidSun");
            sunGo.transform.SetParent(Root, false);
            sunGo.transform.localRotation = Quaternion.Euler(52f, -32f, 0f);
            _sun = sunGo.AddComponent<Light>();
            _sun.type = LightType.Directional;
            _sun.color = Pal.Hex("#a8bcd6");
            _sun.intensity = 1.05f;
            _sun.shadows = LightShadows.Soft;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = Pal.NightAmbient;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            _rain = new RainFx(Root, "StormRain", Pal.Hex("#d7e2f2"), 0.52f, 26f, 14f);
            ApplyLook(null);
        }

        private void AddWall(RaidWallDef w)
        {
            float t = (float)(w.Tone == WallTone.Room ? 0.4 : 0.8);
            float h = (float)w.H;
            Color c = w.Tone == WallTone.Room ? Pal.WallRoom : Pal.WallDepot;
            bool alongX = w.Z1 == w.Z2;
            Vector3 pos, size;
            if (alongX)
            {
                pos = new Vector3((float)((w.X1 + w.X2) * 0.5), h * 0.5f, (float)w.Z1);
                size = new Vector3((float)System.Math.Abs(w.X2 - w.X1), h, t);
            }
            else
            {
                pos = new Vector3((float)w.X1, h * 0.5f, (float)((w.Z1 + w.Z2) * 0.5));
                size = new Vector3(t, h, (float)System.Math.Abs(w.Z2 - w.Z1));
            }
            Prim.Box("Wall", Root, pos, size, c);
            Prim.Box("WallCap", Root, new Vector3(pos.x, h + 0.05f, pos.z), new Vector3(size.x + 0.06f, 0.1f, size.z + 0.06f), Pal.WallTop);
        }

        private void AddDoor(RaidDoorDef d)
        {
            bool alongX = d.Along == "x";
            float h = d.Tone == WallTone.Room ? 2.8f : 4.4f;
            float t = d.Tone == WallTone.Room ? 0.55f : 0.95f;
            Vector3 size = alongX ? new Vector3((float)d.Width, h, t) : new Vector3(t, h, (float)d.Width);
            Prim.Box("Door", Root, new Vector3((float)d.X, h * 0.5f, (float)d.Z), size, Pal.Door);
            // Frame posts either side of the door.
            if (alongX)
            {
                Prim.Box("DoorFrameL", Root, new Vector3((float)d.X - (float)d.Width * 0.5f - 0.12f, h * 0.5f, (float)d.Z), new Vector3(0.24f, h + 0.3f, t + 0.14f), Pal.WallTop);
                Prim.Box("DoorFrameR", Root, new Vector3((float)d.X + (float)d.Width * 0.5f + 0.12f, h * 0.5f, (float)d.Z), new Vector3(0.24f, h + 0.3f, t + 0.14f), Pal.WallTop);
            }
            else
            {
                Prim.Box("DoorFrameL", Root, new Vector3((float)d.X, h * 0.5f, (float)d.Z - (float)d.Width * 0.5f - 0.12f), new Vector3(t + 0.14f, h + 0.3f, 0.24f), Pal.WallTop);
                Prim.Box("DoorFrameR", Root, new Vector3((float)d.X, h * 0.5f, (float)d.Z + (float)d.Width * 0.5f + 0.12f), new Vector3(t + 0.14f, h + 0.3f, 0.24f), Pal.WallTop);
            }
        }

        private void AddGate(RaidGateDef g)
        {
            bool alongX = g.Along == "x";
            float h = 4.6f;
            float t = 0.5f;
            Vector3 size = alongX ? new Vector3((float)g.Width, h, t) : new Vector3(t, h, (float)g.Width);
            Prim.Box("Gate", Root, new Vector3((float)g.X, h * 0.5f, (float)g.Z), size, Pal.Gate);
            // Vertical bars for the wide gates.
            int bars = 6;
            for (int i = 0; i < bars; i++)
            {
                float f = (i + 0.5f) / bars - 0.5f;
                Vector3 bp = alongX
                    ? new Vector3((float)g.X + f * (float)g.Width, h * 0.5f, (float)g.Z)
                    : new Vector3((float)g.X, h * 0.5f, (float)g.Z + f * (float)g.Width);
                Vector3 bs = alongX ? new Vector3(0.16f, h + 0.1f, t + 0.14f) : new Vector3(t + 0.14f, h + 0.1f, 0.16f);
                Prim.Box("GateBar", Root, bp, bs, Pal.Hex("#8a6c1c"));
            }
        }

        private void AddVent(RaidVentDef v)
        {
            float len = (float)System.Math.Abs(v.Z2 - v.Z1);
            Prim.Box("VentGrate", Root, new Vector3((float)v.X, 0.14f, (float)((v.Z1 + v.Z2) * 0.5)), new Vector3(2.3f, 0.12f, len), Pal.Vent);
            // Low side walls of the vent tunnel.
            Prim.Box("VentWallL", Root, new Vector3((float)v.X - 1.35f, 0.9f, (float)((v.Z1 + v.Z2) * 0.5)), new Vector3(0.3f, 1.8f, len), Pal.Hex("#243230"));
            Prim.Box("VentWallR", Root, new Vector3((float)v.X + 1.35f, 0.9f, (float)((v.Z1 + v.Z2) * 0.5)), new Vector3(0.3f, 1.8f, len), Pal.Hex("#243230"));
        }

        private void AddCover(RaidCoverDef c, int index)
        {
            float h = Mathf.Max((float)c.H, 0.25f);
            Color col = CoverColour(c.Kind);
            float yaw = (float)(c.Rot * Mathf.Rad2Deg);
            if (c.Kind == CoverKind.Tank || c.Kind == CoverKind.Pipe)
            {
                // Round-looking cover: a cylinder core with a darker cap.
                Prim.Cyl("Cover_" + c.Kind + "_" + index, Root, new Vector3((float)c.X, h * 0.5f, (float)c.Z), Mathf.Min((float)c.W, (float)c.D) * 0.5f, h, col, 0f, 1f, yaw);
                Prim.Box("CoverBase_" + index, Root, new Vector3((float)c.X, 0.08f, (float)c.Z), new Vector3((float)c.W + 0.3f, 0.16f, (float)c.D + 0.3f), Pal.Hex("#2a323a"), yaw);
            }
            else if (c.Kind == CoverKind.Catwalk || c.Kind == CoverKind.Ramp)
            {
                Prim.Box("Cover_" + c.Kind + "_" + index, Root, new Vector3((float)c.X, h * 0.5f, (float)c.Z), new Vector3((float)c.W, h, (float)c.D), col, yaw);
            }
            else
            {
                Prim.Box("Cover_" + c.Kind + "_" + index, Root, new Vector3((float)c.X, h * 0.5f, (float)c.Z), new Vector3((float)c.W, h, (float)c.D), col, yaw);
                Prim.Box("CoverTop_" + index, Root, new Vector3((float)c.X, h + 0.03f, (float)c.Z), new Vector3((float)c.W + 0.06f, 0.06f, (float)c.D + 0.06f), new Color(col.r * 1.2f, col.g * 1.2f, col.b * 1.2f, 1f), yaw);
            }
        }

        private void BuildExits()
        {
            for (int i = 0; i < RaidData.Exits.Length && i < 3; i++)
            {
                var e = RaidData.Exits[i];
                bool heavy = e.Kind == RaidExitKind.Heavy;
                float padSize = heavy ? 6f : 3.2f;
                var pad = Prim.Box("ExitPad_" + e.Id, Root, new Vector3((float)e.X, 0.05f, (float)e.Z), new Vector3(padSize, 0.1f, padSize), Pal.ExitSmall);
                var beacon = Prim.Cyl("ExitBeacon_" + e.Id, Root, new Vector3((float)e.X, 1.1f, (float)e.Z), 0.35f, 1.8f, Pal.ExitSmall, 1.2f);
                _exitPads[i] = pad.GetComponent<Renderer>();
                _exitBeacons[i] = beacon.GetComponent<Renderer>();
                if (heavy)
                {
                    Prim.Box("ExitArchL", Root, new Vector3((float)e.X - 3.2f, 2f, (float)e.Z), new Vector3(0.5f, 4f, 0.5f), Pal.Hex("#3d444c"));
                    Prim.Box("ExitArchR", Root, new Vector3((float)e.X + 3.2f, 2f, (float)e.Z), new Vector3(0.5f, 4f, 0.5f), Pal.Hex("#3d444c"));
                    Prim.Box("ExitArchTop", Root, new Vector3((float)e.X, 4.1f, (float)e.Z), new Vector3(6.9f, 0.5f, 0.6f), Pal.Hex("#4a525c"));
                }
            }
        }

        private void BuildReactor()
        {
            float rx = (float)RaidData.ReactorX, rz = (float)RaidData.ReactorZ;
            _reactorBase = Prim.Cyl("ReactorBase", Root, new Vector3(rx, 0.25f, rz), 2.5f, 0.5f, Pal.ReactorBody).GetComponent<Renderer>();
            _reactorCore = Prim.Cyl("ReactorCore", Root, new Vector3(rx, 2.1f, rz), 1.45f, 3.0f, Pal.ReactorGlow, 1.2f).GetComponent<Renderer>();
            Prim.Cyl("ReactorTop", Root, new Vector3(rx, 3.85f, rz), 2.3f, 0.4f, Pal.ReactorBody);
            Prim.Box("ReactorPylonA", Root, new Vector3(rx - 2.2f, 2.1f, rz - 2.2f), new Vector3(0.5f, 4.2f, 0.5f), Pal.ReactorBody);
            Prim.Box("ReactorPylonB", Root, new Vector3(rx + 2.2f, 2.1f, rz - 2.2f), new Vector3(0.5f, 4.2f, 0.5f), Pal.ReactorBody);
            Prim.Box("ReactorPylonC", Root, new Vector3(rx - 2.2f, 2.1f, rz + 2.2f), new Vector3(0.5f, 4.2f, 0.5f), Pal.ReactorBody);
            Prim.Box("ReactorPylonD", Root, new Vector3(rx + 2.2f, 2.1f, rz + 2.2f), new Vector3(0.5f, 4.2f, 0.5f), Pal.ReactorBody);
            var lg = new GameObject("ReactorLight");
            lg.transform.SetParent(Root, false);
            lg.transform.localPosition = new Vector3(rx, 3.2f, rz);
            _reactorLight = lg.AddComponent<Light>();
            _reactorLight.type = LightType.Point;
            _reactorLight.color = Pal.ReactorGlow;
            _reactorLight.range = 18f;
            _reactorLight.intensity = 2.4f;
        }

        private void BuildOldMecha()
        {
            var kit = MechKit.Instance;
            var spec = kit != null && kit.Loaded ? kit.SpecById("vanguard") : null;
            if (spec != null) _oldMecha = kit.Build(spec, 0.85f, Root, "OldMecha");
            if (_oldMecha == null)
                _oldMecha = Prim.Box("OldMechaFallback", Root, new Vector3((float)RaidData.OldMechaX, 1.6f, (float)RaidData.OldMechaZ), new Vector3(2.2f, 3.2f, 2.0f), Pal.Hex("#6e6455"));
            _oldMecha.transform.localPosition = new Vector3((float)RaidData.OldMechaX, 0f, (float)RaidData.OldMechaZ);
            _oldMecha.transform.localRotation = Quaternion.Euler(0f, (float)(RaidData.OldMechaRot * Mathf.Rad2Deg), 0f);
            // Old bay lift and a tarp frame so the spot reads from far away.
            Prim.Box("OldBayPad", Root, new Vector3((float)RaidData.OldMechaX, 0.03f, (float)RaidData.OldMechaZ), new Vector3(5.5f, 0.06f, 5.5f), Pal.Hex("#3a3226"));
            Prim.Box("OldBayPostL", Root, new Vector3((float)RaidData.OldMechaX - 3.4f, 2.4f, (float)RaidData.OldMechaZ), new Vector3(0.35f, 4.8f, 0.35f), Pal.Hex("#4a4034"));
            Prim.Box("OldBayPostR", Root, new Vector3((float)RaidData.OldMechaX + 3.4f, 2.4f, (float)RaidData.OldMechaZ), new Vector3(0.35f, 4.8f, 0.35f), Pal.Hex("#4a4034"));
            Prim.Box("OldBayBeam", Root, new Vector3((float)RaidData.OldMechaX, 4.9f, (float)RaidData.OldMechaZ), new Vector3(7.2f, 0.35f, 0.4f), Pal.Hex("#4a4034"));
        }

        private void BuildLoot()
        {
            foreach (var l in RaidData.Loot)
            {
                Color col = Pal.Hex(RaidData.LootMeta[l.Kind].Colour);
                GameObject go;
                if (l.Kind == LootKind.Fuel)
                {
                    go = Prim.Cyl(l.Id, Root, V(l.X, 0.75, l.Z), 0.42f, 1.3f, col, 1.6f);
                    Prim.Cyl(l.Id + "_cap", go.transform, new Vector3(0f, 0.62f, 0f), 0.25f, 0.2f, Pal.Hex("#3a4248"));
                }
                else if (l.Kind == LootKind.Heavy)
                {
                    go = Prim.Box(l.Id, Root, V(l.X, 0.55, l.Z), new Vector3(1.2f, 0.85f, 1.0f), col, 20f, 0.35f);
                    Prim.Box(l.Id + "_stripe", go.transform, new Vector3(0f, 0.1f, 0f), new Vector3(1.04f, 0.18f, 1.04f), Pal.Hex("#2a2520"));
                }
                else if (l.Kind == LootKind.Rare)
                {
                    go = Prim.Box(l.Id, Root, V(l.X, 0.5, l.Z), new Vector3(0.62f, 0.62f, 0.62f), col, 45f, 0.9f);
                    Prim.Cyl(l.Id + "_base", Root, V(l.X, 0.06, l.Z), 0.7f, 0.12f, Pal.Hex("#2c343c"));
                }
                else
                {
                    go = Prim.Box(l.Id, Root, V(l.X, 0.32, l.Z), new Vector3(0.5f, 0.5f, 0.5f), col, 30f, 0.3f);
                }
                _loot[l.Id] = go;
            }
        }

        // Update visuals for the current raid state. Call once per frame.
        public void ApplyLook(RaidState rs, float dt = 0.016f, float px = 0f, float pz = 0f)
        {
            if (rs != null)
            {
                foreach (var l in RaidData.Loot)
                {
                    if (_loot.TryGetValue(l.Id, out var go))
                    {
                        bool active = !rs.Taken.Contains(l.Id);
                        if (go.activeSelf != active) go.SetActive(active);
                    }
                }
                if (_oldMecha != null)
                {
                    bool showOld = !rs.OldStarted;
                    if (_oldMecha.activeSelf != showOld) _oldMecha.SetActive(showOld);
                }
                int exitState = -1;
                if (rs.Mode == MoveMode.Mecha)
                {
                    var hs = RaidRules.HeavyExitStateOf(rs);
                    exitState = hs == HeavyExitState.Open ? 1 : hs == HeavyExitState.Storm ? 2 : 0;
                }
                if (exitState != _lastExitState)
                {
                    _lastExitState = exitState;
                    Color heavyCol = exitState == 1 ? Pal.ExitHeavy : exitState == 2 ? Pal.Hex("#8a2f28") : Pal.ExitLocked;
                    Color smallCol = Pal.ExitSmall;
                    for (int i = 0; i < RaidData.Exits.Length && i < 3; i++)
                    {
                        bool heavy = RaidData.Exits[i].Kind == RaidExitKind.Heavy;
                        Color c = heavy ? heavyCol : smallCol;
                        if (_exitPads[i] != null) _exitPads[i].sharedMaterial = Prim.Mat(c, heavy ? (exitState == 1 ? 0.7f : 0f) : 0.4f);
                        if (_exitBeacons[i] != null) _exitBeacons[i].sharedMaterial = Prim.Mat(c, exitState == 2 && heavy ? 0.6f : 1.4f);
                    }
                }
            }
            var hstate = rs != null ? RaidRules.HeavyExitStateOf(rs) : HeavyExitState.Closed;
            int storm = hstate == HeavyExitState.Storm ? 1 : 0;
            if (storm != _lastStorm)
            {
                _lastStorm = storm;
                if (storm == 1)
                {
                    RenderSettings.ambientLight = Pal.StormAmbient;
                    RenderSettings.fogColor = Pal.StormFog;
                    RenderSettings.fogDensity = 0.022f;
                    if (_sun != null) { _sun.color = Pal.Hex("#ff9b73"); _sun.intensity = 0.95f; }
                }
                else
                {
                    RenderSettings.ambientLight = Pal.NightAmbient;
                    RenderSettings.fogColor = Pal.Hex("#0e151c");
                    RenderSettings.fogDensity = 0.011f;
                    if (_sun != null) { _sun.color = Pal.Hex("#a8bcd6"); _sun.intensity = 1.05f; }
                }
            }
            float pulse = 0.75f + 0.45f * Mathf.Sin(Time.time * (storm == 1 ? 9f : 3f));
            if (storm == 1)
            {
                // Lightning: a short bright pulse every few seconds.
                float beat = Mathf.Sin(Time.time * 0.7f);
                float flash = beat > 0.965f ? (beat - 0.965f) / 0.035f : 0f;
                if (_sun != null) _sun.intensity = 0.95f + flash * 1.6f;
                RenderSettings.ambientLight = flash > 0.55f ? Pal.StormFlash : Pal.StormAmbient;
            }
            if (_reactorCore != null) _reactorCore.sharedMaterial = Prim.Mat(Pal.ReactorGlow, (pulse + 0.5f) * (storm == 1 ? 1.7f : 1f));
            if (_reactorLight != null) _reactorLight.intensity = (storm == 1 ? 3.4f : 2.2f) + pulse * 1.2f;
            if (_rain != null)
            {
                _rain.SetVisible(storm == 1);
                if (storm == 1) _rain.Update(dt, px, pz);
            }
        }
    }
}
