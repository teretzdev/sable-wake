// Shop screen: a small 3D shop interior per layer behind the IMGUI shop panel.
// All prices, ranks, jobs, hints, services and trades come from Breachline.Core (TownRules).

using Breachline.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Breachline.UnityRuntime
{
    public sealed partial class ShopScreen
    {
        private readonly BreachlineGame _game;
        private Transform _root;
        private float _anim;
        private int _tab;
        private static readonly string[] TabNames = { "JOBS", "STOCK", "HINTS", "SERVICES", "TRADE & WAIT" };

        public ShopScreen(BreachlineGame game)
        {
            _game = game;
        }

        public void Enter()
        {
            _tab = 0;
            _anim = 0f;
            var s = _game.Town;
            Zone zone = s.Zone;
            var pal = Palettes.All[zone];
            if (_root != null) Object.Destroy(_root.gameObject);
            _root = new GameObject("Shop_" + Zones.Key(zone)).transform;
            _root.SetParent(_game.transform, false);
            BuildInterior(zone, pal);

            _game.Cam.clearFlags = CameraClearFlags.SolidColor;
            _game.Cam.backgroundColor = Pal.Hex(zone == Zone.Modern ? "#141a20" : zone == Zone.Scifi ? "#050a16" : "#140f0a");
            _game.Cam.fieldOfView = 48f;
            _game.Cam.nearClipPlane = 0.1f;
            _game.Cam.farClipPlane = 120f;
            _game.Cam.transform.position = new Vector3(0.8f, 3.4f, -9.4f);
            _game.Cam.transform.rotation = Quaternion.LookRotation(new Vector3(0f, 1.9f, 0.8f) - _game.Cam.transform.position, Vector3.up);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Exit()
        {
            if (_root != null) Object.Destroy(_root.gameObject);
            _root = null;
        }

        public void Update(float rawDt)
        {
            if (_root == null) return;
            float dt = Mathf.Min(rawDt, 0.1f);
            _anim += dt;
            TownRules.Tick(_game.Town, dt);
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                _game.CloseShop();
                return;
            }
            // Gentle sway on the keeper figure.
            if (_keeper != null) _keeper.localRotation = Quaternion.Euler(0f, 8f * Mathf.Sin(_anim * 0.9f), 0f);
            if (_signGlow != null)
            {
                float pulse = 0.8f + 0.25f * Mathf.Sin(_anim * 2.4f);
                _signGlow.sharedMaterial = Prim.Mat(_signColor, pulse);
            }
        }

        private Transform _keeper;
        private Renderer _signGlow;
        private Color _signColor;

        private void BuildInterior(Zone zone, ZonePalette pal)
        {
            bool scifi = zone == Zone.Scifi;
            bool fantasy = zone == Zone.Fantasy;

            Color floor = Pal.Hex(zone == Zone.Modern ? "#6a6f74" : scifi ? "#12203a" : "#3a2f22");
            Color wall = Pal.Hex(zone == Zone.Modern ? "#4a5058" : scifi ? "#0b1628" : "#2a2318");
            Color counterBody = Pal.Hex(zone == Zone.Modern ? "#7b8288" : scifi ? "#1a2c48" : "#5a3f26");
            Color counterTop = Pal.Hex(zone == Zone.Modern ? "#8a6a4a" : scifi ? "#27435f" : "#7a5a34");
            Color shelfWood = Pal.Hex(zone == Zone.Modern ? "#8a9096" : scifi ? "#1c3552" : "#6a4a2c");
            Color trim = Pal.Hex(pal.ShopFill);

            Prim.Box("ShopFloor", _root, new Vector3(0f, -0.05f, 0f), new Vector3(18f, 0.1f, 13f), floor);
            Prim.Box("ShopBackWall", _root, new Vector3(0f, 2.8f, 4.4f), new Vector3(18f, 5.6f, 0.3f), wall);
            Prim.Box("ShopWallL", _root, new Vector3(-8.4f, 2.8f, 0f), new Vector3(0.3f, 5.6f, 13f), wall);
            Prim.Box("ShopWallR", _root, new Vector3(8.4f, 2.8f, 0f), new Vector3(0.3f, 5.6f, 13f), wall);
            Prim.Box("ShopCeiling", _root, new Vector3(0f, 5.5f, 0f), new Vector3(18f, 0.2f, 13f), Shade(wall, 0.7f));

            // Counter and keeper.
            Prim.Box("Counter", _root, new Vector3(0f, 0.62f, 0.4f), new Vector3(5.4f, 1.2f, 1.3f), counterBody);
            Prim.Box("CounterTop", _root, new Vector3(0f, 1.26f, 0.4f), new Vector3(5.8f, 0.12f, 1.6f), counterTop);
            Prim.Box("CounterStrip", _root, new Vector3(0f, 0.7f, -0.28f), new Vector3(5.2f, 0.08f, 0.05f),
                scifi ? trim : Pal.Hex(pal.Accent), 0f, scifi ? 1.1f : 0.25f);
            var keeper = new GameObject("Keeper");
            keeper.transform.SetParent(_root, false);
            keeper.transform.localPosition = new Vector3(0f, 0f, 2.3f);
            Color coat = Pal.Hex(zone == Zone.Modern ? "#3f6a8a" : scifi ? "#6fb8c8" : "#6a5a3a");
            Prim.Cyl("KeeperBody", keeper.transform, new Vector3(0f, 1.0f, 0f), 0.44f, 1.4f, coat);
            Prim.Box("KeeperHead", keeper.transform, new Vector3(0f, 1.95f, 0f), new Vector3(0.5f, 0.5f, 0.5f),
                Pal.Hex(zone == Zone.Modern ? "#e8d7b8" : scifi ? "#9fd8e8" : "#d8c9a8"));
            if (scifi)
            {
                Prim.Box("KeeperEye", keeper.transform, new Vector3(0f, 1.98f, 0.26f), new Vector3(0.34f, 0.09f, 0.04f), Pal.Cyan, 0f, 1.3f);
            }
            else if (fantasy)
            {
                Prim.Box("KeeperBeard", keeper.transform, new Vector3(0f, 1.72f, 0.22f), new Vector3(0.36f, 0.34f, 0.16f), Pal.Hex("#d8d4cc"));
                Prim.Cyl("KeeperHat", keeper.transform, new Vector3(0f, 2.36f, 0f), 0.34f, 0.3f, Pal.Hex("#4a3a26"));
            }
            else
            {
                Prim.Box("KeeperApron", keeper.transform, new Vector3(0f, 1.05f, 0.4f), new Vector3(0.6f, 0.9f, 0.08f), Pal.Hex("#c8b48a"));
            }
            _keeper = keeper.transform;

            // Back wall sign and shelves.
            var sign = Prim.Box("ShopWallSign", _root, new Vector3(0f, 4.2f, 4.22f), new Vector3(4.6f, 0.8f, 0.14f), trim, 0f, 1.0f);
            _signGlow = sign.GetComponent<Renderer>();
            _signColor = trim;
            BuildShelves(shelfWood, zone, pal);

            // Zone-specific dressing and lights.
            if (scifi)
            {
                Prim.Box("NeonBandA", _root, new Vector3(0f, 5.2f, 4.2f), new Vector3(17f, 0.12f, 0.1f), Pal.Hex("#3fe6ff"), 0f, 1.2f);
                Prim.Box("NeonBandB", _root, new Vector3(-8.2f, 3.0f, 0f), new Vector3(0.1f, 0.12f, 12f), Pal.Hex("#ff4fd8"), 0f, 1.2f);
                Prim.Box("FloatingSignA", _root, new Vector3(-3f, 4.0f, 1.6f), new Vector3(2.2f, 0.5f, 0.1f), Pal.Hex("#3fe6ff"), 0f, 1.1f);
                Prim.Box("FloatingSignB", _root, new Vector3(3f, 4.25f, 1.9f), new Vector3(2.2f, 0.5f, 0.1f), Pal.Hex("#ff4fd8"), 0f, 1.1f);
                AddPointLight("CyanLight", new Vector3(-4f, 3.8f, 0.5f), Pal.Hex("#57d6e8"), 1.9f, 16f);
                AddPointLight("PinkLight", new Vector3(4f, 3.8f, 0.5f), Pal.Hex("#ff4fd8"), 1.7f, 16f);
            }
            else if (fantasy)
            {
                for (int i = -1; i <= 1; i++)
                {
                    Prim.Box("HangBeam", _root, new Vector3(i * 4.4f, 4.9f, 1.2f), new Vector3(0.14f, 0.14f, 4.6f), Pal.Hex("#4a3a26"));
                    for (int k = 0; k < 3; k++)
                    {
                        float hz = 0.0f + k * 1.3f;
                        Prim.Cyl("HangCharm", _root, new Vector3(i * 4.4f, 4.1f - (k % 2) * 0.2f, hz), 0.14f, 0.3f, Pal.Hex(k % 2 == 0 ? "#f0c96a" : "#9fdf80"), 0.8f);
                    }
                }
                for (int i = -1; i <= 1; i += 2)
                    AddPointLight("LanternLight", new Vector3(i * 3.6f, 3.6f, 1.2f), Pal.Hex("#ffb45c"), 2.0f, 15f);
                Prim.Box("Hearth", _root, new Vector3(0f, 0.45f, 3.9f), new Vector3(1.8f, 0.9f, 0.6f), Pal.Hex("#3a2f26"));
                Prim.Box("HearthGlow", _root, new Vector3(0f, 0.7f, 3.58f), new Vector3(1.1f, 0.5f, 0.12f), Pal.Hex("#ff9a3c"), 0f, 1.3f);
            }
            else
            {
                Prim.Box("ClipboardA", _root, new Vector3(-5.8f, 3.5f, 4.2f), new Vector3(0.9f, 1.1f, 0.1f), Pal.Hex("#e8e2d2"));
                Prim.Box("ClipboardB", _root, new Vector3(-4.6f, 3.8f, 4.2f), new Vector3(0.8f, 1.0f, 0.1f), Pal.Hex("#d8d2c2"));
                Prim.Box("ToolBoard", _root, new Vector3(5.4f, 3.1f, 4.22f), new Vector3(3.2f, 1.8f, 0.1f), Pal.Hex("#3a424a"));
                AddPointLight("StoreLightA", new Vector3(-4f, 4.2f, 0.5f), Pal.Hex("#ffe9cc"), 1.7f, 16f);
                AddPointLight("StoreLightB", new Vector3(4f, 4.2f, 0.5f), Pal.Hex("#ffe9cc"), 1.7f, 16f);
            }

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Pal.Hex(zone == Zone.Modern ? "#808a94" : scifi ? "#1c2c4c" : "#5a4f3c");
            RenderSettings.fog = false;
        }

        private void BuildShelves(Color shelf, Zone zone, ZonePalette pal)
        {
            Color[] goods =
            {
                Pal.Hex("#c8a24a"), Pal.Hex("#7fa8c8"), Pal.Hex("#c86a5a"), Pal.Hex("#8fc87a"), Pal.Hex("#d8d2c2"), Pal.Hex("#a78ad0"),
            };
            float[] sideX = { -5.9f, 5.9f };
            foreach (float sx in sideX)
            {
                for (int level = 0; level < 4; level++)
                {
                    float sy = 0.7f + level * 0.85f;
                    Prim.Box("Shelf", _root, new Vector3(sx, sy, 2.9f), new Vector3(2.9f, 0.14f, 1.1f), shelf);
                    for (int k = 0; k < 5; k++)
                    {
                        float gx = sx - 1.05f + k * 0.52f;
                        float gh = 0.28f + ((k + level) % 3) * 0.12f;
                        Color gc = zone == Zone.Fantasy && level % 2 == 0 ? Pal.Hex("#f0c96a") : goods[(k + level * 2) % goods.Length];
                        Prim.Box("Goods", _root, new Vector3(gx, sy + 0.07f + gh * 0.5f, 2.9f), new Vector3(0.36f, gh, 0.52f), gc, 0f, zone == Zone.Scifi ? 0.4f : 0f);
                    }
                }
                Prim.Box("ShelfPost", _root, new Vector3(sx - 1.42f, 2.1f, 2.3f), new Vector3(0.12f, 4.2f, 0.12f), Shade(shelf, 0.8f));
                Prim.Box("ShelfPost", _root, new Vector3(sx + 1.42f, 2.1f, 2.3f), new Vector3(0.12f, 4.2f, 0.12f), Shade(shelf, 0.8f));
                Prim.Box("ShelfPost", _root, new Vector3(sx - 1.42f, 2.1f, 3.5f), new Vector3(0.12f, 4.2f, 0.12f), Shade(shelf, 0.8f));
                Prim.Box("ShelfPost", _root, new Vector3(sx + 1.42f, 2.1f, 3.5f), new Vector3(0.12f, 4.2f, 0.12f), Shade(shelf, 0.8f));
            }
        }

        private void AddPointLight(string name, Vector3 pos, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root, false);
            go.transform.localPosition = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
        }

        private static Color Shade(Color c, float f)
            => new Color(Mathf.Clamp01(c.r * f), Mathf.Clamp01(c.g * f), Mathf.Clamp01(c.b * f), 1f);
    }
}
