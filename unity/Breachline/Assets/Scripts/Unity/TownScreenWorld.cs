// Town overworld base: ground, water, districts, roads, buildings, trees, lighting and the player figure.

using System.Collections.Generic;
using Breachline.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Breachline.UnityRuntime
{
    public sealed partial class TownScreen
    {
        private static Vector3 V(double x, double y, double z) => new Vector3((float)x, (float)y, (float)z);

        private static Color Shade(Color c, float f)
            => new Color(Mathf.Clamp01(c.r * f), Mathf.Clamp01(c.g * f), Mathf.Clamp01(c.b * f), 1f);

        private Color _baseAmbient, _baseFog, _baseSky;
        private float _baseFogDensity, _baseSunIntensity;
        private Light _sun;
        private RainFx _rain;
        private int _lastStorm = -1;
        private bool _showAvatar = true;

        private void BuildWorld()
        {
            if (_root != null) Object.Destroy(_root.gameObject);
            Zone zone = _game.Town.Zone;
            _root = new GameObject("Town_" + Zones.Key(zone)).transform;
            _root.SetParent(_game.transform, false);
            _gateBeacons.Clear();
            _pickupNodes.Clear();
            _pickupDefs.Clear();

            var pal = Palettes.All[zone];
            bool scifi = zone == Zone.Scifi;
            var districtIndex = new Dictionary<string, int>();
            for (int i = 0; i < TownData.Districts.Length; i++) districtIndex[TownData.Districts[i].Id] = i;

            // Ground and water.
            Prim.Box("Ground", _root, new Vector3(0f, -0.06f, 0f), new Vector3(190f, 0.12f, 150f), Pal.Hex(pal.Ground));
            Color water = Pal.Hex(pal.WaterFill);
            Prim.Box("River", _root, new Vector3(-12f, 0.02f, 3.2f), new Vector3(128f, 0.04f, 11.2f), water, 0f, 0f, 0.92f);
            // The bay sits on the east side. The harbor light point is a land tongue inside it.
            Prim.Box("BayNorth", _root, new Vector3(64.8f, 0.02f, -14.1f), new Vector3(30.4f, 0.04f, 71.8f), water, 0f, 0f, 0.92f);
            Prim.Box("BaySouth", _root, new Vector3(64.8f, 0.02f, 43.2f), new Vector3(30.4f, 0.04f, 23.6f), water, 0f, 0f, 0.92f);
            Prim.Box("BayWest", _root, new Vector3(50.6f, 0.02f, 26.6f), new Vector3(2.0f, 0.04f, 9.6f), water, 0f, 0f, 0.92f);
            Prim.Box("BayEast", _root, new Vector3(77.3f, 0.02f, 26.6f), new Vector3(5.4f, 0.04f, 9.6f), water, 0f, 0f, 0.92f);

            // District ground patches.
            for (int i = 0; i < TownData.Districts.Length; i++)
            {
                var d = TownData.Districts[i];
                WorldRect r = WorldData.DistrictRect(d.Id);
                float cx = (float)((r.X1 + r.X2) * 0.5);
                float cz = (float)((r.Z1 + r.Z2) * 0.5);
                float w = (float)(r.X2 - r.X1) - 0.3f;
                float dd = (float)(r.Z2 - r.Z1) - 0.3f;
                Color fill = Pal.Hex(pal.DistrictFills[i % pal.DistrictFills.Length]);
                Prim.Box("District_" + d.Id, _root, new Vector3(cx, 0.012f, cz), new Vector3(w, 0.03f, dd), fill);
            }

            // Roads from the street strips and the two rings.
            Color casing = Pal.Hex(pal.RoadCasing);
            Color road = Pal.Hex(pal.RoadFill);
            float roadGlow = scifi ? 0.4f : 0f;
            foreach (var st in WorldData.RoadStrips)
            {
                double dx = st.X2 - st.X1, dz = st.Z2 - st.Z1;
                bool alongX = System.Math.Abs(dx) >= System.Math.Abs(dz);
                float len = (float)System.Math.Sqrt(dx * dx + dz * dz);
                float w = (float)st.W;
                float cx = (float)((st.X1 + st.X2) * 0.5);
                float cz = (float)((st.Z1 + st.Z2) * 0.5);
                Vector3 sizeCase = alongX ? new Vector3(len + w, 0.04f, w + 0.14f) : new Vector3(w + 0.14f, 0.04f, len + w);
                Vector3 sizeFill = alongX ? new Vector3(len + w, 0.04f, w) : new Vector3(w, 0.04f, len + w);
                Prim.Box("RoadCase", _root, new Vector3(cx, 0.035f, cz), sizeCase, casing);
                Prim.Box("Road", _root, new Vector3(cx, 0.05f, cz), sizeFill, road, 0f, roadGlow);
            }
            foreach (var ring in WorldData.RoadRings)
            {
                int segs = 28;
                for (int i = 0; i < segs; i++)
                {
                    double a0 = i / (double)segs * System.Math.PI * 2;
                    double a1 = (i + 1) / (double)segs * System.Math.PI * 2;
                    double am = (a0 + a1) * 0.5;
                    float px = (float)(ring.Cx + System.Math.Cos(am) * ring.Rx);
                    float pz = (float)(ring.Cz + System.Math.Sin(am) * ring.Rz);
                    float segLen = (float)(System.Math.PI * (ring.Rx + ring.Rz) / segs);
                    double tx = -System.Math.Sin(am) * ring.Rx;
                    double tz = System.Math.Cos(am) * ring.Rz;
                    float yaw = -(float)(System.Math.Atan2(tz, tx) * 57.2957795);
                    float w = (float)ring.W;
                    Prim.Box("RingCase", _root, new Vector3(px, 0.035f, pz), new Vector3(segLen * 1.12f, 0.04f, w + 0.14f), casing, yaw);
                    Prim.Box("RingRoad", _root, new Vector3(px, 0.05f, pz), new Vector3(segLen * 1.16f, 0.04f, w), road, yaw, roadGlow);
                }
            }

            BuildBridgeBase(pal, zone);

            // Buildings from the world data, tinted by district fill.
            int bandCounter = 0;
            Color accent = Pal.Hex(pal.Accent);
            foreach (var b in WorldData.Buildings)
            {
                int idx = districtIndex.TryGetValue(b.District, out var di) ? di : 0;
                Color fill = Pal.Hex(pal.DistrictFills[idx % pal.DistrictFills.Length]);
                float h = (float)b.H, w = (float)b.W, d = (float)b.D;
                Color body = scifi ? Shade(fill, 1.08f) : Shade(fill, 0.84f);
                Color roof = scifi ? Shade(fill, 0.7f) : Shade(fill, 0.62f);
                Prim.Box("B", _root, V(b.X, h * 0.5, b.Z), new Vector3(w, h, d), body);
                Prim.Box("Roof", _root, V(b.X, h + 0.1, b.Z), new Vector3(w + 0.22f, 0.22f, d + 0.22f), roof);
                if (scifi && h > 4f && bandCounter % 2 == 0)
                {
                    Prim.Box("NeonBand", _root, V(b.X, h * 0.62, b.Z), new Vector3(w + 0.05f, 0.14f, d + 0.05f), accent, 0f, 0.8f);
                }
                bandCounter++;
            }

            BuildTrees(pal, zone);
            BuildPlaces(pal, zone);

            // Lighting and look for the layer.
            var sunGo = new GameObject("TownSun");
            sunGo.transform.SetParent(_root, false);
            var sun = sunGo.AddComponent<Light>();
            _sun = sun;
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            if (zone == Zone.Modern)
            {
                sun.color = Pal.Hex("#fff0d2");
                sun.intensity = 1.25f;
                sunGo.transform.localRotation = Quaternion.Euler(48f, -35f, 0f);
            }
            else if (zone == Zone.Scifi)
            {
                sun.color = Pal.Hex("#8ec4ff");
                sun.intensity = 0.65f;
                sunGo.transform.localRotation = Quaternion.Euler(52f, -30f, 0f);
            }
            else
            {
                sun.color = Pal.Hex("#ffd79c");
                sun.intensity = 1.1f;
                sunGo.transform.localRotation = Quaternion.Euler(42f, 35f, 0f);
            }
            _rain = new RainFx(_root, "TownRain", Pal.Hex("#d7e2f2"), 0.5f, 24f, 14f);
            _lastStorm = -1;
            ApplyLook(zone, pal);

            BuildPlayerVisual();
            UpdatePlayerVisual(false);
            BuildGuardVisuals(zone);
            UpdateGuardsView(_game.Town);
        }

        private void ApplyLook(Zone zone, ZonePalette pal)
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Pal.Hex(zone == Zone.Modern ? "#8a97a3" : zone == Zone.Scifi ? "#283a5c" : "#6b6450");
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Pal.Hex(pal.Fog);
            RenderSettings.fogDensity = zone == Zone.Modern ? 0.0028f : zone == Zone.Scifi ? 0.0052f : 0.0042f;
            _game.Cam.clearFlags = CameraClearFlags.SolidColor;
            _game.Cam.backgroundColor = Pal.Hex(zone == Zone.Modern ? pal.SkyBottom : zone == Zone.Scifi ? pal.SkyTop : pal.SkyBottom);
            _game.Cam.fieldOfView = 55f;
            _game.Cam.nearClipPlane = 0.1f;
            _game.Cam.farClipPlane = 260f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            _baseAmbient = RenderSettings.ambientLight;
            _baseFog = RenderSettings.fogColor;
            _baseFogDensity = RenderSettings.fogDensity;
            _baseSky = _game.Cam.backgroundColor;
            _baseSunIntensity = _sun != null ? _sun.intensity : 1f;
            _lastStorm = -1;
        }

        // Storm window of the layer (Clock.StormWindowAt): rain, darker sky and thicker fog.
        // Sci-fi keeps its steady rain all day.
        private void UpdateWeather(TownState s, float dt)
        {
            Zone zone = s.Zone;
            bool storm = Clock.StormWindowAt(zone, s.Elapsed);
            bool rain = storm || zone == Zone.Scifi;
            if (storm != (_lastStorm == 1))
            {
                _lastStorm = storm ? 1 : 0;
                if (storm)
                {
                    RenderSettings.ambientLight = Shade(_baseAmbient, 0.55f);
                    RenderSettings.fogColor = Shade(_baseFog, 0.55f);
                    RenderSettings.fogDensity = _baseFogDensity * 1.55f;
                    _game.Cam.backgroundColor = Shade(_baseSky, 0.42f);
                    if (_sun != null) _sun.intensity = _baseSunIntensity * 0.72f;
                }
                else
                {
                    RenderSettings.ambientLight = _baseAmbient;
                    RenderSettings.fogColor = _baseFog;
                    RenderSettings.fogDensity = _baseFogDensity;
                    _game.Cam.backgroundColor = _baseSky;
                    if (_sun != null) _sun.intensity = _baseSunIntensity;
                }
            }
            if (_rain != null)
            {
                _rain.SetVisible(rain);
                if (rain) _rain.Update(dt, _x, _z);
            }
        }

        private void BuildBridgeBase(ZonePalette pal, Zone zone)
        {
            var br = WorldData.BridgeWorld;
            float cx = (float)((br.X1 + br.X2) * 0.5);
            float cz = (float)((br.Z1 + br.Z2) * 0.5);
            float w = (float)(br.X2 - br.X1);
            float len = (float)(br.Z2 - br.Z1);
            Color deck = Pal.Hex(zone == Zone.Modern ? "#c8c0b0" : zone == Zone.Scifi ? "#39526e" : "#9a8a6a");
            Color rail = Shade(deck, 0.7f);
            Prim.Box("BridgeDeck", _root, new Vector3(cx, 0.14f, cz), new Vector3(w, 0.18f, len), deck);
            Prim.Box("BridgeCurbL", _root, new Vector3((float)br.X1 + 0.18f, 0.34f, cz), new Vector3(0.24f, 0.5f, len), rail);
            Prim.Box("BridgeCurbR", _root, new Vector3((float)br.X2 - 0.18f, 0.34f, cz), new Vector3(0.24f, 0.5f, len), rail);
            Color post = Shade(deck, 0.5f);
            for (int i = 0; i < 7; i++)
            {
                float pz = (float)br.Z1 + 0.6f + i * ((len - 1.2f) / 6f);
                Prim.Box("BridgePostL", _root, new Vector3((float)br.X1 + 0.18f, 0.78f, pz), new Vector3(0.3f, 0.5f, 0.3f), post);
                Prim.Box("BridgePostR", _root, new Vector3((float)br.X2 - 0.18f, 0.78f, pz), new Vector3(0.3f, 0.5f, 0.3f), post);
            }
            // Piers under the deck at both river banks.
            Prim.Box("BridgePierN", _root, new Vector3(cx, 0.12f, (float)br.Z1 + 0.6f), new Vector3(w + 0.4f, 0.4f, 0.8f), post);
            Prim.Box("BridgePierS", _root, new Vector3(cx, 0.12f, (float)br.Z2 - 0.6f), new Vector3(w + 0.4f, 0.4f, 0.8f), post);
        }

        private void BuildTrees(ZonePalette pal, Zone zone)
        {
            Color trunk = Pal.Hex("#4a3826");
            Color leaf = Pal.Hex(zone == Zone.Scifi ? "#1d5a5a" : zone == Zone.Fantasy ? "#3f6b2f" : "#4b7a44");
            foreach (var t in WorldData.Trees)
            {
                float x = (float)t.X, z = (float)t.Z, sc = (float)t.S;
                Prim.Cyl("Trunk", _root, new Vector3(x, 0.7f * sc, z), 0.18f * sc, 1.4f * sc, trunk);
                Prim.Cyl("Leaf1", _root, new Vector3(x, 1.8f * sc, z), 1.25f * sc, 1.1f * sc, leaf);
                Prim.Cyl("Leaf2", _root, new Vector3(x, 2.6f * sc, z), 0.95f * sc, 1.0f * sc, Shade(leaf, 1.1f));
                Prim.Cyl("Leaf3", _root, new Vector3(x, 3.3f * sc, z), 0.62f * sc, 0.9f * sc, Shade(leaf, 1.2f));
            }
        }

        private void BuildPlayerVisual()
        {
            var foot = new GameObject("TownPlayer");
            foot.transform.SetParent(_root, false);
            Prim.Cyl("Body", foot.transform, new Vector3(0f, 0.85f, 0f), 0.33f, 1.05f, Pal.Hex("#cfd8e0"));
            Prim.Box("Head", foot.transform, new Vector3(0f, 1.6f, 0f), new Vector3(0.42f, 0.42f, 0.42f), Pal.Hex("#e8d7b8"));
            Prim.Box("Pack", foot.transform, new Vector3(0f, 1.12f, -0.32f), new Vector3(0.52f, 0.62f, 0.24f), Pal.Hex("#3d4a56"));
            Prim.Box("Nose", foot.transform, new Vector3(0f, 0.06f, 0.5f), new Vector3(0.2f, 0.06f, 0.5f), Pal.Accent, 0f, 0.4f);
            _player = foot.transform;
        }
    }
}
