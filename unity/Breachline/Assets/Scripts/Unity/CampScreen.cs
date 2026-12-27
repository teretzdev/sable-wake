// Camp screen: 3D campfire hub with the garage rules (build mechas, pick goal and loadout, start a raid).

using Breachline.Core;
using UnityEngine;
using UnityEngine.Rendering;
using Rect = UnityEngine.Rect;

namespace Breachline.UnityRuntime
{
    public sealed class CampScreen
    {
        private readonly BreachlineGame _game;
        private Transform _root;
        private Transform _showMech;
        private float _spin;
        private string _report = "";

        public CampScreen(BreachlineGame game)
        {
            _game = game;
        }

        public void SetReport(string report)
        {
            _report = report ?? "";
        }

        public void Enter()
        {
            _report = _report ?? "";
            _root = new GameObject("Camp").transform;
            _root.SetParent(_game.transform, false);
            _spin = 0f;

            Prim.Box("CampGround", _root, new Vector3(0f, -0.05f, 0f), new Vector3(110f, 0.1f, 110f), Pal.Hex("#151b16"));
            Prim.Box("Path", _root, new Vector3(0f, 0.005f, 2f), new Vector3(3.2f, 0.04f, 20f), Pal.Hex("#292c27"));
            // Campfire
            Prim.Cyl("FireRing", _root, new Vector3(0f, 0.08f, 0f), 1.25f, 0.16f, Pal.Hex("#2a2724"));
            Prim.Box("LogA", _root, new Vector3(-0.35f, 0.28f, 0f), new Vector3(1.25f, 0.22f, 0.22f), Pal.Hex("#4a3524"), 35f);
            Prim.Box("LogB", _root, new Vector3(0.3f, 0.28f, 0.1f), new Vector3(1.25f, 0.22f, 0.22f), Pal.Hex("#3d2c1e"), -40f);
            Prim.Box("Flame", _root, new Vector3(0f, 0.78f, 0f), new Vector3(0.55f, 0.95f, 0.55f), Pal.Hex("#ff9a3c"), 45f, 2.2f);
            AddLight("FireLight", new Vector3(0f, 1.7f, 0f), LightType.Point, Pal.Hex("#ff9a3c"), 2.8f, 16f, LightShadows.Soft);
            // A tent, crates and stones around the fire.
            Prim.Box("Tent", _root, new Vector3(6.4f, 1.4f, -4.6f), new Vector3(4.2f, 2.4f, 3.4f), Pal.Hex("#4c5642"), 18f);
            Prim.Box("CrateA", _root, new Vector3(-5.2f, 0.6f, 1.6f), new Vector3(1.2f, 1.2f, 1.2f), Pal.Hex("#6b5334"), 15f);
            Prim.Box("CrateB", _root, new Vector3(-5.7f, 1.75f, 1.7f), new Vector3(1.0f, 1.0f, 1.0f), Pal.Hex("#5a462c"), -10f);
            Prim.Box("CrateC", _root, new Vector3(4.9f, 0.6f, 1.2f), new Vector3(1.2f, 1.2f, 1.2f), Pal.Hex("#5d6a77"), 30f);
            foreach (var p in new[] { new Vector3(-2.2f, 0.25f, 1.4f), new Vector3(2.4f, 0.22f, 1.1f), new Vector3(1.8f, 0.2f, -1.8f), new Vector3(-1.6f, 0.24f, -1.9f) })
                Prim.Box("Stone", _root, p, new Vector3(0.5f, 0.4f, 0.45f), Pal.Hex("#4c4a45"), 20f);

            // Hangar front and the yard deck where the camp mecha stands.
            Prim.Box("HangarWall", _root, new Vector3(0f, 4.2f, 21f), new Vector3(34f, 8.4f, 0.8f), Pal.Hex("#343c44"));
            Prim.Box("HangarDoorFrameL", _root, new Vector3(-5.2f, 3f, 20.5f), new Vector3(0.7f, 6f, 0.5f), Pal.Hex("#cfa12a"));
            Prim.Box("HangarDoorFrameR", _root, new Vector3(5.2f, 3f, 20.5f), new Vector3(0.7f, 6f, 0.5f), Pal.Hex("#cfa12a"));
            Prim.Box("HangarDoorTop", _root, new Vector3(0f, 6.2f, 20.5f), new Vector3(11.1f, 0.7f, 0.5f), Pal.Hex("#cfa12a"));
            Prim.Box("HangarDark", _root, new Vector3(0f, 2.8f, 20.55f), new Vector3(9.8f, 5.6f, 0.3f), Pal.Hex("#0d1114"));
            Prim.Box("YardDeck", _root, new Vector3(0f, 0.04f, 13f), new Vector3(26f, 0.08f, 13f), Pal.Hex("#232a30"));
            Prim.Box("YardStrip", _root, new Vector3(0f, 0.09f, 13f), new Vector3(22f, 0.02f, 0.35f), Pal.Hex("#cfa12a"));

            AddLight("CampSun", new Vector3(0f, 20f, 0f), LightType.Directional, Pal.Hex("#ffd9b0"), 1.0f, 0f, LightShadows.Soft, Quaternion.Euler(42f, -30f, 0f));
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Pal.Hex("#3a4048");
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Pal.Hex("#1a2226");
            RenderSettings.fogDensity = 0.007f;

            BuildShowMech();
            UpdateShowMech();
            _game.Cam.fieldOfView = 56f;
            _game.Cam.backgroundColor = Pal.Hex("#0a0e12");
            _game.Cam.transform.position = new Vector3(-1.4f, 4.6f, -8.5f);
            _game.Cam.transform.rotation = Quaternion.LookRotation(new Vector3(1.4f, 2.3f, 9f) - _game.Cam.transform.position, Vector3.up);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Exit()
        {
            if (_root != null) Object.Destroy(_root.gameObject);
            _root = null;
            _showMech = null;
        }

        private void AddLight(string name, Vector3 pos, LightType type, Color color, float intensity, float range, LightShadows shadows, Quaternion? rot = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root, false);
            go.transform.localPosition = pos;
            if (rot.HasValue) go.transform.localRotation = rot.Value;
            var l = go.AddComponent<Light>();
            l.type = type;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = shadows;
        }

        private void BuildShowMech()
        {
            var kit = MechKit.Instance;
            string specName = _game.Camp.OldMechas > 0 && _game.Camp.Mechas == 0 ? "champion" : "vanguard";
            MechSpec spec = kit != null && kit.Loaded ? kit.SpecById(specName) : null;
            GameObject go = spec != null ? kit.Build(spec, 0.95f, _root, "CampMech") : null;
            if (go == null)
            {
                go = new GameObject("CampMech");
                go.transform.SetParent(_root, false);
                Prim.Box("Blob", go.transform, new Vector3(0f, 2f, 0f), new Vector3(2.6f, 4f, 2.4f), Pal.Hex("#8a959f"));
                Prim.Box("BlobArm", go.transform, new Vector3(1.5f, 2.4f, 0.3f), new Vector3(0.6f, 1.8f, 0.6f), Pal.Hex("#707a84"));
            }
            _showMech = go.transform;
            _showMech.localPosition = new Vector3(2.8f, 0.08f, 13.4f);
        }

        private void UpdateShowMech()
        {
            if (_showMech == null) return;
            bool has = _game.Camp.Mechas + _game.Camp.OldMechas > 0;
            if (_showMech.gameObject.activeSelf != has) _showMech.gameObject.SetActive(has);
            _showMech.localRotation = Quaternion.Euler(0f, 200f + 20f * Mathf.Sin(_spin * 0.35f), 0f);
        }

        public void Update(float dt)
        {
            _spin += dt;
            UpdateShowMech();
        }

        public void OnGUI()
        {
            var camp = _game.Camp;
            float w = Screen.width, h = Screen.height;

            // Left control panel.
            float px = 24f, py = 24f, pw = 460f;
            float ph = 654f;
            GuiKit.Panel(new Rect(px, py, pw, ph), Pal.A(Pal.Panel, 0.92f), Pal.Line);
            GuiKit.Text(new Rect(px + 18f, py + 12f, pw - 36f, 46f), "BREACHLINE", 40, Pal.Accent, TextAnchor.UpperLeft, true);
            GuiKit.Text(new Rect(px + 20f, py + 58f, pw - 40f, 22f), "CAMP  ·  Unity raid slice", 15, Pal.Cyan);

            float y = py + 92f;
            GuiKit.Text(new Rect(px + 20f, y, pw - 40f, 22f), "STASH", 14, Pal.TextDim, TextAnchor.UpperLeft, true);
            y += 24f;
            DrawStashRow(px + 20f, y, "Common parts", camp.Stash[LootKind.Common], "#e8c547");
            y += 24f;
            DrawStashRow(px + 20f, y, "Rare parts", camp.Stash[LootKind.Rare], "#f08a2a");
            y += 24f;
            DrawStashRow(px + 20f, y, "Heavy parts", camp.Stash[LootKind.Heavy], "#e05a2a");
            y += 24f;
            DrawStashRow(px + 20f, y, "Fuel cells", camp.Stash[LootKind.Fuel], "#ffffff");
            y += 30f;
            GuiKit.Text(new Rect(px + 20f, y, pw - 40f, 22f),
                "Mechas ready: " + camp.Mechas + "   ·   Old mechas: " + camp.OldMechas + "   ·   Raids: " + camp.Raids + "   ·   Escapes: " + camp.Escapes,
                14, Pal.TextMain);
            y += 34f;
            bool canBuild = Camp.CampCanBuild(camp);
            string buildLabel = canBuild ? "BUILD MECHA  —  4 common + 2 rare" : "BUILD MECHA  —  need 4 common + 2 rare";
            if (GuiKit.Btn(new Rect(px + 20f, y, pw - 40f, 42f), buildLabel, 15, canBuild) && canBuild)
            {
                Camp.CampBuildMecha(camp);
                _game.SaveCamp();
            }
            y += 58f;

            GuiKit.Text(new Rect(px + 20f, y, pw - 40f, 22f), "LOADOUT", 14, Pal.TextDim, TextAnchor.UpperLeft, true);
            y += 24f;
            float half = (pw - 50f) * 0.5f;
            bool footSel = camp.Loadout == MoveMode.Foot;
            bool mechSel = camp.Loadout == MoveMode.Mecha;
            if (GuiKit.Btn(new Rect(px + 20f, y, half, 40f), "ON FOOT", 15, footSel))
            {
                camp.Loadout = MoveMode.Foot;
                _game.SaveCamp();
            }
            bool canMech = camp.Mechas + camp.OldMechas > 0;
            if (GuiKit.Btn(new Rect(px + 30f + half, y, half, 40f), "IN A MECHA (" + (camp.Mechas + camp.OldMechas) + ")", 15, mechSel && canMech) && canMech)
            {
                camp.Loadout = MoveMode.Mecha;
                _game.SaveCamp();
            }
            y += 56f;

            GuiKit.Text(new Rect(px + 20f, y, pw - 40f, 22f), "GOAL", 14, Pal.TextDim, TextAnchor.UpperLeft, true);
            y += 24f;
            var goal = RaidData.GoalDef(camp.Goal);
            if (GuiKit.Btn(new Rect(px + 20f, y, pw - 40f, 40f), "GOAL: " + goal.Name.ToUpper() + "   (click to change)", 15))
            {
                var goals = RaidData.Goals;
                for (int i = 0; i < goals.Length; i++)
                {
                    if (goals[i].Id == camp.Goal)
                    {
                        camp.Goal = goals[(i + 1) % goals.Length].Id;
                        break;
                    }
                }
                _game.SaveCamp();
            }
            y += 46f;
            GuiKit.Text(new Rect(px + 20f, y, pw - 40f, 40f), goal.Desc, 13, Pal.TextDim, TextAnchor.UpperLeft, false, true);
            y += 48f;

            Camp.CampNormalizeLoadout(camp);
            string startLabel = "START RAID  —  " + goal.Name + "  as " + (camp.Loadout == MoveMode.Foot ? "foot" : "mecha");
            if (GuiKit.Btn(new Rect(px + 20f, y, pw - 40f, 52f), startLabel, 17, true))
            {
                _game.StartRaid();
            }
            y += 66f;
            GuiKit.Text(new Rect(px + 20f, y, pw - 40f, 20f), "Survive 5:00. Heavy Exit opens at 2:00, storm closes it at 4:00.", 13, Pal.TextDim, TextAnchor.UpperLeft, false, true);

            // Right side buttons.
            float rx = w - 300f;
            if (GuiKit.Btn(new Rect(rx, 24f, 276f, 46f), "ENTER TOWN", 17, true))
            {
                _game.ShowTown();
                return;
            }
            if (GuiKit.Btn(new Rect(rx, 80f, 276f, 40f), "MECHA HANGAR  (46 mechs)", 15))
            {
                _game.ShowHangar();
            }
            if (GuiKit.Btn(new Rect(rx, 130f, 276f, 36f), "RESET SAVE", 13))
            {
                SaveIO.Reset();
                _game.ResetCamp();
            }
            GuiKit.Text(new Rect(rx, 174f, 276f, 54f), "Progress saves to PlayerPrefs after every change. The town has breacher shops, gates and zone keys.", 12, Pal.TextDim, TextAnchor.UpperLeft, false, true);

            if (_report.Length > 0)
            {
                var rr = new Rect(w * 0.5f - 330f, h - 148f, 660f, 118f);
                GuiKit.Panel(rr, Pal.A(Pal.Panel, 0.94f), Pal.Accent);
                GuiKit.Text(new Rect(rr.x + 18f, rr.y + 8f, rr.width - 36f, 22f), "LAST RAID", 13, Pal.Accent, TextAnchor.UpperLeft, true);
                GuiKit.Text(new Rect(rr.x + 18f, rr.y + 32f, rr.width - 36f, 78f), _report, 15, Pal.TextMain, TextAnchor.UpperLeft, false, true);
            }
        }

        private static void DrawStashRow(float x, float y, string label, int count, string hex)
        {
            GuiKit.Fill(new Rect(x, y + 4f, 12f, 12f), Pal.Hex(hex));
            GuiKit.Text(new Rect(x + 22f, y, 240f, 20f), label, 14, Pal.TextMain);
            GuiKit.Text(new Rect(x + 300f, y, 80f, 20f), count.ToString(), 14, Pal.TextMain, TextAnchor.UpperRight, true);
        }
    }
}
