// Mecha hangar showcase: pages through the 46 roster mechs (built from the component kit)
// and shows their stats and 10 attack loops each.

using System.Collections.Generic;
using Breachline.Core;
using UnityEngine;
using UnityEngine.Rendering;
using Rect = UnityEngine.Rect;

namespace Breachline.UnityRuntime
{
    public sealed class HangarScreen
    {
        private const int PerPage = 12;
        private const int Cols = 4;
        private const int Rows = 3;

        private readonly BreachlineGame _game;
        private Transform _root;
        private Transform _mechsRoot;
        private readonly List<Transform> _shown = new List<Transform>();
        private readonly List<GameObject> _pageObjects = new List<GameObject>();
        private int _page;
        private int _selected;
        private float _time;

        public HangarScreen(BreachlineGame game)
        {
            _game = game;
        }

        public void Enter()
        {
            _root = new GameObject("Hangar").transform;
            _root.SetParent(_game.transform, false);
            _page = 0;
            _selected = 0;
            _time = 0f;

            Prim.Box("HallFloor", _root, new Vector3(0f, -0.05f, 2f), new Vector3(64f, 0.1f, 44f), Pal.Hex("#1b2127"));
            Prim.Box("HallBack", _root, new Vector3(0f, 6f, 15f), new Vector3(64f, 12f, 0.6f), Pal.Hex("#232b33"));
            Prim.Box("HallLeft", _root, new Vector3(-17f, 5f, 0f), new Vector3(0.6f, 10f, 30f), Pal.Hex("#20262d"));
            Prim.Box("HallRight", _root, new Vector3(17f, 5f, 0f), new Vector3(0.6f, 10f, 30f), Pal.Hex("#20262d"));
            Prim.Box("FloorStripe", _root, new Vector3(0f, 0.02f, 8.6f), new Vector3(32f, 0.04f, 0.35f), Pal.Hex("#cfa12a"));
            Prim.Box("FloorStripe2", _root, new Vector3(0f, 0.02f, -5.2f), new Vector3(32f, 0.04f, 0.35f), Pal.Hex("#cfa12a"));
            for (int i = -1; i <= 1; i++)
            {
                var go = new GameObject("HallLight");
                go.transform.SetParent(_root, false);
                go.transform.localPosition = new Vector3(i * 10f, 9.5f, 3f);
                var l = go.AddComponent<Light>();
                l.type = LightType.Point;
                l.color = Pal.Hex("#cfe2ff");
                l.range = 30f;
                l.intensity = 2.0f;
                l.shadows = LightShadows.None;
            }
            var sunGo = new GameObject("HangarFill");
            sunGo.transform.SetParent(_root, false);
            sunGo.transform.localRotation = Quaternion.Euler(55f, -25f, 0f);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = Pal.Hex("#dfe8ff");
            sun.intensity = 0.65f;
            sun.shadows = LightShadows.Soft;

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Pal.Hex("#3a434d");
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Pal.Hex("#0d1217");
            RenderSettings.fogDensity = 0.006f;

            _mechsRoot = new GameObject("ShowcaseMechs").transform;
            _mechsRoot.SetParent(_root, false);
            BuildPage();

            _game.Cam.fieldOfView = 52f;
            _game.Cam.backgroundColor = Pal.Hex("#0a0e12");
            _game.Cam.transform.position = new Vector3(0f, 4.9f, -13.2f);
            _game.Cam.transform.rotation = Quaternion.LookRotation(new Vector3(0f, 2.6f, 3f) - _game.Cam.transform.position, Vector3.up);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Exit()
        {
            if (_root != null) Object.Destroy(_root.gameObject);
            _root = null;
            _mechsRoot = null;
            _shown.Clear();
            _pageObjects.Clear();
        }

        private void BuildPage()
        {
            foreach (var go in _pageObjects) if (go != null) Object.Destroy(go);
            _pageObjects.Clear();
            _shown.Clear();
            var kit = MechKit.Instance;
            var roster = kit != null ? kit.Roster : null;
            if (roster == null) return;
            int start = _page * PerPage;
            for (int i = 0; i < PerPage; i++)
            {
                int idx = start + i;
                if (idx >= roster.Count) break;
                var m = roster[idx];
                int col = i % Cols;
                int row = i / Cols;
                float x = (col - (Cols - 1) * 0.5f) * 7.4f;
                float z = 7.2f - row * 5.6f;
                var platform = Prim.Box("Pad_" + m.Id, _mechsRoot, new Vector3(x, 0.06f, z), new Vector3(3.6f, 0.12f, 3.6f),
                    idx == _selected ? Pal.Hex("#3a3324") : Pal.Hex("#252d35"));
                _pageObjects.Add(platform);

                MechSpec spec = kit.SpecForRoster(idx);
                float scale = 0.72f * (m.Height / 3.6f);
                GameObject go = kit.Build(spec, scale, _mechsRoot, "Show_" + m.Id);
                if (go == null)
                {
                    go = new GameObject("Show_" + m.Id);
                    go.transform.SetParent(_mechsRoot, false);
                    Prim.Box("Blob", go.transform, new Vector3(0f, 1.4f, 0f), new Vector3(1.8f, 2.8f, 1.6f), Pal.Hex("#8a959f"));
                    _pageObjects.Add(go);
                }
                go.transform.localPosition = new Vector3(x, 0.12f, z);
                // Models face +z; turn them to face the camera at -z and give each a light sway.
                go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                _shown.Add(go.transform);
            }
        }

        public void Update(float dt)
        {
            _time += dt;
            for (int i = 0; i < _shown.Count; i++)
            {
                if (_shown[i] == null) continue;
                float sway = 10f * Mathf.Sin(_time * 0.5f + i * 1.3f);
                _shown[i].localRotation = Quaternion.Euler(0f, 180f + sway, 0f);
            }
        }

        public void OnGUI()
        {
            float w = Screen.width, h = Screen.height;
            var kit = MechKit.Instance;
            if (kit == null || !kit.Loaded)
            {
                GuiKit.Panel(new Rect(24f, 24f, 700f, 160f), Pal.Panel, Pal.Bad);
                GuiKit.Text(new Rect(40f, 40f, 660f, 40f), "Mech kit data did not load.", 24, Pal.Bad, TextAnchor.UpperLeft, true);
                GuiKit.Text(new Rect(40f, 86f, 660f, 80f), kit != null ? kit.LoadError : "MechKit.Instance is null", 16, Pal.TextMain, TextAnchor.UpperLeft, false, true);
                if (GuiKit.Btn(new Rect(40f, 132f, 160f, 38f), "BACK TO CAMP", 15)) _game.ShowCamp();
                return;
            }

            // Top bar.
            if (GuiKit.Btn(new Rect(16f, 16f, 150f, 40f), "< CAMP", 15)) _game.ShowCamp();
            GuiKit.Panel(new Rect(180f, 16f, 560f, 40f), Pal.A(Pal.Panel, 0.9f), Pal.Line);
            GuiKit.Text(new Rect(190f, 16f, 540f, 40f),
                "MECHA HANGAR  ·  " + kit.Roster.Count + " roster mechs  ·  10 attacks each  ·  " + kit.Parts.Count + " kit parts",
                15, Pal.TextMain, TextAnchor.MiddleLeft, true);

            var roster = kit.Roster;
            if (roster.Count == 0) return;
            if (_selected >= roster.Count) _selected = 0;

            // Left: mech buttons for the current page.
            int pages = (roster.Count + PerPage - 1) / PerPage;
            int start = _page * PerPage;
            GuiKit.Panel(new Rect(16f, 68f, 280f, 452f), Pal.A(Pal.Panel, 0.9f), Pal.Line);
            GuiKit.Text(new Rect(28f, 74f, 260f, 20f), "PAGE " + (_page + 1) + " / " + pages, 12, Pal.TextDim, TextAnchor.UpperLeft, true);
            for (int i = 0; i < PerPage; i++)
            {
                int idx = start + i;
                if (idx >= roster.Count) break;
                var m = roster[idx];
                if (GuiKit.Btn(new Rect(26f, 96f + i * 34f, 260f, 30f), m.Name + "  -  " + m.Role, 13, idx == _selected))
                    _selected = idx;
            }
            if (GuiKit.Btn(new Rect(16f, 530f, 132f, 38f), "< PREV", 14) && _page > 0)
            {
                _page--;
                BuildPage();
            }
            if (GuiKit.Btn(new Rect(164f, 530f, 132f, 38f), "NEXT >", 14) && _page < pages - 1)
            {
                _page++;
                BuildPage();
            }

            // Right: selected mech details.
            var sel = roster[_selected];
            var rr = new Rect(w - 386f, 68f, 370f, Mathf.Min(620f, h - 96f));
            GuiKit.Panel(rr, Pal.A(Pal.Panel, 0.93f), Pal.Line);
            float x = rr.x + 16f, y = rr.y + 12f, tw = rr.width - 32f;
            GuiKit.Text(new Rect(x, y, tw, 34f), sel.Name.ToUpper(), 26, Pal.Accent, TextAnchor.UpperLeft, true);
            y += 36f;
            GuiKit.Text(new Rect(x, y, tw, 20f), sel.Role + "  ·  " + sel.Rig, 14, Pal.Cyan);
            y += 26f;
            GuiKit.Text(new Rect(x, y, tw, 20f),
                "Height " + sel.Height.ToString("0.0") + " m  ·  Mass " + sel.Mass.ToString("0") + "  ·  Speed " + sel.Speed.ToString("0") + "  ·  Armor " + sel.Armor.ToString("0"),
                13, Pal.TextMain);
            y += 22f;
            GuiKit.Text(new Rect(x, y, tw, 20f), "AI loop: " + sel.ProfileId + "  ·  " + sel.Attacks.Count + " attacks", 13, Pal.TextDim);
            y += 26f;
            if (sel.Weapons != null && sel.Weapons.Length > 0)
            {
                GuiKit.Text(new Rect(x, y, tw, 20f), "Weapons: " + string.Join(", ", sel.Weapons), 13, Pal.TextMain, TextAnchor.UpperLeft, false, true);
                y += 24f;
            }
            GuiKit.Text(new Rect(x, y, tw, 44f), sel.Design, 13, Pal.TextDim, TextAnchor.UpperLeft, false, true);
            y += 50f;
            GuiKit.Fill(new Rect(x, y, tw, 1f), Pal.Line);
            y += 8f;
            GuiKit.Text(new Rect(x, y, tw, 20f), "ATTACK LOOP", 12, Pal.TextDim, TextAnchor.UpperLeft, true);
            y += 22f;
            for (int i = 0; i < sel.Attacks.Count && y < rr.y + rr.height - 24f; i++)
            {
                var a = sel.Attacks[i];
                string line = (i + 1).ToString("00") + "  " + a.Name + "  [" + a.Kind + "]  dmg " + a.Damage.ToString("0.#") + "  reach " + a.Reach.ToString("0.#") + " m";
                GuiKit.Text(new Rect(x, y, tw, 19f), line, 12, Pal.TextMain);
                y += 19f;
            }

            GuiKit.Text(new Rect(w * 0.5f - 220f, h - 32f, 440f, 20f), "The 46 roster mechs assemble from the 374-part kit (boxes + cylinders).", 12, Pal.TextDim, TextAnchor.MiddleCenter);
        }
    }
}
