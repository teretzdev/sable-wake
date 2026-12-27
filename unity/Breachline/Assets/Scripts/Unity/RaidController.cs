// Raid slice gameplay for Unity: player movement with the same blockers as the web game,
// hold-E interactions, third-person camera that pulls in at walls, AI guard visuals,
// storm look, HUD and minimap. All rules come from Breachline.Core (RaidRules).

using System.Collections.Generic;
using Breachline.Core;
using UnityEngine;
using Rect = UnityEngine.Rect;

namespace Breachline.UnityRuntime
{
    public sealed class RaidController
    {
        private sealed class AiVis
        {
            public Transform T;
            public Renderer Body;
            public Renderer Head;
        }

        private readonly BreachlineGame _game;
        private RaidState _rs;
        private RaidWorld _world;
        private Transform _root;
        private Transform _playerFoot, _playerMech;
        private float _x, _z, _facingRad;
        private float _camYawDeg = 180f;
        private float _camPitchDeg = 29f;
        private float _camDist = 12.5f;
        private bool _showAvatar = true;
        private float _holdProgress;
        private bool _resultCommitted;
        private string _toast = "";
        private float _toastLeft;
        private readonly List<AiVis> _aiVis = new List<AiVis>();
        private bool _cursorLocked = true;

        private const float CamHeightFoot = 1.75f;
        private const float CamHeightMech = 3.3f;

        public RaidController(BreachlineGame game)
        {
            _game = game;
        }

        public RaidState State => _rs;

        public void Enter(RaidState rs, MoveMode startMode)
        {
            _rs = rs;
            _resultCommitted = false;
            _holdProgress = 0f;
            _toast = "";
            _toastLeft = 0f;
            _cursorLocked = true;

            _root = new GameObject("Raid").transform;
            _root.SetParent(_game.transform, false);
            _world = new RaidWorld();
            _world.Build(_root);

            // Spawn where the web slice puts the first player.
            RaidSpawnDef sp = startMode == MoveMode.Mecha ? RaidData.SpawnsMecha[0] : RaidData.SpawnsFoot[0];
            _x = (float)sp.X;
            _z = (float)sp.Z;
            _facingRad = Mathf.PI; // face the depot (-z)
            _camYawDeg = 180f;
            _camPitchDeg = startMode == MoveMode.Mecha ? 25f : 29f;
            _camDist = startMode == MoveMode.Mecha ? 14f : 12.5f;
            _showAvatar = true;

            BuildPlayerVisuals();
            BuildAiVisuals();

            _game.Cam.fieldOfView = 62f;
            _game.Cam.backgroundColor = Pal.Bg;
            _game.Cam.transform.localPosition = new Vector3(_x, 6f, _z + 10f);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            _world.ApplyLook(_rs, 0.016f, _x, _z);
            _game.Cam.backgroundColor = InStorm ? Pal.StormSky : Pal.Bg;
            PlaceCamera(0.016f);
            UpdatePlayerVisual();
        }

        public void Exit()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (_root != null) Object.Destroy(_root.gameObject);
            _root = null;
            _rs = null;
            _aiVis.Clear();
        }

        private void BuildPlayerVisuals()
        {
            var foot = new GameObject("PlayerFoot");
            foot.transform.SetParent(_root, false);
            Prim.Cyl("Body", foot.transform, new Vector3(0f, 0.85f, 0f), 0.33f, 1.05f, Pal.Hex("#cfd8e0"));
            Prim.Box("Head", foot.transform, new Vector3(0f, 1.6f, 0f), new Vector3(0.42f, 0.42f, 0.42f), Pal.Hex("#e8d7b8"));
            Prim.Box("Pack", foot.transform, new Vector3(0f, 1.12f, -0.32f), new Vector3(0.52f, 0.62f, 0.24f), Pal.Hex("#3d4a56"));
            Prim.Box("Nose", foot.transform, new Vector3(0f, 0.06f, 0.5f), new Vector3(0.2f, 0.06f, 0.5f), Pal.Accent, 0f, 0.4f);
            _playerFoot = foot.transform;

            var kit = MechKit.Instance;
            MechSpec spec = kit != null && kit.Loaded ? kit.SpecById("vanguard") : null;
            GameObject mech = spec != null ? kit.Build(spec, 0.8f, _root, "PlayerMech") : null;
            if (mech == null)
            {
                mech = new GameObject("PlayerMech");
                mech.transform.SetParent(_root, false);
                Prim.Box("Blob", mech.transform, new Vector3(0f, 1.7f, 0f), new Vector3(2.4f, 3.4f, 2.2f), Pal.Hex("#8a959f"));
                Prim.Box("BlobArm", mech.transform, new Vector3(1.4f, 2.0f, 0.3f), new Vector3(0.6f, 1.6f, 0.6f), Pal.Hex("#707a84"));
            }
            _playerMech = mech.transform;
        }

        private void BuildAiVisuals()
        {
            _aiVis.Clear();
            foreach (var a in _rs.Ai)
            {
                bool big = a.Size == RaidAiSize.Big;
                float h = big ? 1.9f : 1.55f;
                float r = big ? 0.55f : 0.36f;
                var go = new GameObject("Guard_" + a.Id);
                go.transform.SetParent(_root, false);
                var body = Prim.Cyl("Body", go.transform, new Vector3(0f, h * 0.5f, 0f), r, h, Pal.Hex("#e8c547"));
                var head = Prim.Box("Visor", go.transform, new Vector3(0f, h - 0.12f, r * 0.75f), new Vector3(r * 1.3f, 0.16f, 0.14f), Pal.Hex("#151a1e"), 0f, 0.6f);
                _aiVis.Add(new AiVis { T = go.transform, Body = body.GetComponent<Renderer>(), Head = head.GetComponent<Renderer>() });
            }
        }

        private void ToggleCursor()
        {
            _cursorLocked = !_cursorLocked;
            Cursor.lockState = _cursorLocked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !_cursorLocked;
        }

        public void Update(float rawDt)
        {
            if (_rs == null) return;
            float dt = Mathf.Min(rawDt, 0.1f);
            _world.ApplyLook(_rs, dt, _x, _z);
            _game.Cam.backgroundColor = InStorm ? Pal.StormSky : Pal.Bg;

            if (_rs.Phase == RaidPhase.Active)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) ToggleCursor();
                if (_cursorLocked)
                {
                    float mx = Input.GetAxisRaw("Mouse X");
                    _camYawDeg += mx * 2.2f;
                    _camPitchDeg = Mathf.Clamp(_camPitchDeg - Input.GetAxisRaw("Mouse Y") * 1.6f, 13f, 66f);
                }
                if (Input.GetKey(KeyCode.LeftArrow)) _camYawDeg -= 130f * dt;
                if (Input.GetKey(KeyCode.RightArrow)) _camYawDeg += 130f * dt;
                if (Input.GetKey(KeyCode.UpArrow)) _camPitchDeg = Mathf.Min(66f, _camPitchDeg + 55f * dt);
                if (Input.GetKey(KeyCode.DownArrow)) _camPitchDeg = Mathf.Max(13f, _camPitchDeg - 55f * dt);

                float camRad = _camYawDeg * Mathf.Deg2Rad;
                Vector3 fwd = new Vector3(Mathf.Sin(camRad), 0f, Mathf.Cos(camRad));
                Vector3 right = new Vector3(-fwd.z, 0f, fwd.x);
                float hIn = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
                float vIn = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
                Vector3 wish = new Vector3(fwd.x * vIn + right.x * hIn, 0f, fwd.z * vIn + right.z * hIn);
                bool moving = wish.sqrMagnitude > 0.001f;
                if (moving) wish.Normalize();

                double speed = _rs.Mode == MoveMode.Foot ? RaidProps.FootSpeed : RaidProps.MechaSpeed;
                double radius = _rs.Mode == MoveMode.Foot ? RaidProps.FootRadius : RaidProps.MechaRadius;
                double nx = _x + wish.x * speed * dt;
                double nz = _z + wish.z * speed * dt;
                bool moved = false;
                if (!RaidData.RaidBlocked(nx, nz, radius, _rs.Mode)) { _x = (float)nx; _z = (float)nz; moved = true; }
                else if (!RaidData.RaidBlocked(nx, _z, radius, _rs.Mode)) { _x = (float)nx; moved = true; }
                else if (!RaidData.RaidBlocked(_x, nz, radius, _rs.Mode)) { _z = (float)nz; moved = true; }
                if (moving) _facingRad = Mathf.Atan2(wish.x, wish.z);

                var action = RaidRules.RaidActionAt(_rs, _x, _z);
                bool holding = Input.GetKey(KeyCode.E);
                if (action != null && action.Blocked == null && holding)
                {
                    _holdProgress += dt;
                    if (_holdProgress >= action.Seconds)
                    {
                        _holdProgress = 0f;
                        CompleteAction(action);
                    }
                }
                else
                {
                    _holdProgress = 0f;
                }

                if (_rs.Phase == RaidPhase.Active)
                {
                    var ctx = new RaidTickContext { X = _x, Z = _z, Moving = moved };
                    RaidRules.TickRaid(_rs, dt, ctx);
                }
                if (_rs.Phase != RaidPhase.Active)
                {
                    _cursorLocked = false;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
                if (_toastLeft > 0f) _toastLeft -= dt;
            }
            else if (!_resultCommitted)
            {
                _resultCommitted = true;
                _cursorLocked = false;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            PlaceCamera(dt);
            UpdatePlayerVisual();
            UpdateAiVisuals();
        }

        private bool InStorm => _rs != null && RaidRules.HeavyExitStateOf(_rs) == HeavyExitState.Storm;

        private void CompleteAction(RaidAction action)
        {
            switch (action.Kind)
            {
                case RaidActionKind.Pickup:
                {
                    if (RaidRules.RaidTakeLoot(_rs, action.TargetId))
                    {
                        var loot = RaidRules.RaidLootById(action.TargetId);
                        Toast(loot != null ? "Picked up " + RaidData.LootMeta[loot.Kind].Name : "Picked up loot");
                    }
                    break;
                }
                case RaidActionKind.StartOld:
                    if (RaidRules.RaidStartOld(_rs))
                    {
                        RaidRules.RaidEmitNoise(_rs, _x, _z, RaidNoiseKind.StartOld);
                        Toast("Old mecha started — every guard heard that");
                    }
                    break;
                case RaidActionKind.BoardOld:
                    if (RaidRules.RaidBoardOld(_rs)) Toast("Boarded the old mecha");
                    break;
                case RaidActionKind.BoardParked:
                    if (RaidRules.RaidBoardParked(_rs)) Toast("Boarded the mecha");
                    break;
                case RaidActionKind.Leave:
                    if (RaidRules.RaidLeaveMecha(_rs, _x, _z, _facingRad)) Toast("Left the mecha");
                    break;
                case RaidActionKind.SmallExit:
                case RaidActionKind.HeavyExit:
                    RaidRules.RaidEscape(_rs, action.Key);
                    break;
            }
        }

        private void Toast(string msg)
        {
            _toast = msg;
            _toastLeft = 2.5f;
        }

        private void UpdatePlayerVisual()
        {
            bool inMech = _rs.Mode == MoveMode.Mecha;
            // Hide the figure when the camera pulls in close (same rule as the web game).
            _playerFoot.gameObject.SetActive(!inMech && _showAvatar);
            _playerFoot.localPosition = new Vector3(_x, 0f, _z);
            _playerFoot.localRotation = Quaternion.Euler(0f, _facingRad * Mathf.Rad2Deg, 0f);
            if (_playerMech != null)
            {
                if (inMech)
                {
                    _playerMech.gameObject.SetActive(_showAvatar);
                    _playerMech.localPosition = new Vector3(_x, 0f, _z);
                    _playerMech.localRotation = Quaternion.Euler(0f, _facingRad * Mathf.Rad2Deg, 0f);
                }
                else if (_rs.Parked != null)
                {
                    _playerMech.gameObject.SetActive(true);
                    _playerMech.localPosition = new Vector3((float)_rs.Parked.X, 0f, (float)_rs.Parked.Z);
                    _playerMech.localRotation = Quaternion.Euler(0f, (float)(_rs.Parked.Rot * Mathf.Rad2Deg), 0f);
                }
                else
                {
                    _playerMech.gameObject.SetActive(false);
                }
            }
        }

        private void UpdateAiVisuals()
        {
            for (int i = 0; i < _rs.Ai.Count && i < _aiVis.Count; i++)
            {
                var a = _rs.Ai[i];
                var v = _aiVis[i];
                v.T.gameObject.SetActive(a.Active);
                if (!a.Active) continue;
                v.T.localPosition = new Vector3((float)a.X, 0f, (float)a.Z);
                v.T.localRotation = Quaternion.Euler(0f, (float)(a.Facing * Mathf.Rad2Deg), 0f);
                Color c;
                float glow;
                switch (a.State)
                {
                    case RaidAiState.Chase: c = Pal.Bad; glow = 1.1f; break;
                    case RaidAiState.Investigate: c = Pal.Warn; glow = 0.7f; break;
                    case RaidAiState.Wait: c = Pal.TextDim; glow = 0.2f; break;
                    case RaidAiState.Return: c = Pal.Cyan; glow = 0.3f; break;
                    default: c = Pal.Hex("#e8c547"); glow = 0.2f; break;
                }
                v.Body.sharedMaterial = Prim.Mat(c, glow);
                v.Head.sharedMaterial = Prim.Mat(a.State == RaidAiState.Chase ? Pal.Hex("#ffe2d8") : Pal.Hex("#151a1e"), a.State == RaidAiState.Chase ? 1.4f : 0.4f);
            }
        }

        private void PlaceCamera(float dt)
        {
            float height = _rs.Mode == MoveMode.Mecha ? CamHeightMech : CamHeightFoot;
            float camRad = _camYawDeg * Mathf.Deg2Rad;
            float pitchRad = _camPitchDeg * Mathf.Deg2Rad;
            float cp = Mathf.Cos(pitchRad);
            float sp = Mathf.Sin(pitchRad);
            Vector3 fwd = new Vector3(Mathf.Sin(camRad), 0f, Mathf.Cos(camRad));
            Vector3 pivot = new Vector3(_x, height, _z);
            float want = _rs.Mode == MoveMode.Mecha ? 14f : 12.5f;
            float maxDist = want;
            // Wall clip along the full camera ray. The ray height lets the camera look over low cover
            // (pipes, crates, tanks) and stops at walls and tall props (same rule as the web game).
            for (float d = 0.3f; d <= want; d += 0.25f)
            {
                float cx = pivot.x - fwd.x * cp * d;
                float cz = pivot.z - fwd.z * cp * d;
                float cy = pivot.y + sp * d;
                if (RaidData.RaidCameraBlocked(cx, cz, cy, 0.3))
                {
                    maxDist = Mathf.Max(0.6f, d - 0.35f);
                    break;
                }
            }
            _camDist = maxDist < _camDist ? maxDist : Mathf.Lerp(_camDist, maxDist, Mathf.Clamp01(dt * 6f));
            _showAvatar = _camDist * cp >= 2.2f;
            Vector3 pos = pivot + new Vector3(-fwd.x * cp, sp, -fwd.z * cp) * _camDist;
            _game.Cam.transform.position = pos;
            _game.Cam.transform.rotation = Quaternion.LookRotation((pivot + Vector3.up * 0.35f) - pos, Vector3.up);
        }

        // ---------- HUD ----------

        public void OnGUI()
        {
            if (_rs == null) return;
            float w = Screen.width, h = Screen.height;
            float stormPulse = 0f;
            if (RaidRules.HeavyExitStateOf(_rs) == HeavyExitState.Storm)
                stormPulse = 0.08f + 0.04f * Mathf.Sin(Time.time * 4f);
            if (stormPulse > 0f) GuiKit.Fill(new Rect(0f, 0f, w, h), Pal.A(Pal.Bad, stormPulse));

            DrawTopLeft();
            DrawMinimap(new Rect(w - 254f, 16f, 238f, 238f));
            DrawBottomLeft(h);
            DrawPrompt(w, h);
            DrawCatchWarning(w, h);
            if (_toastLeft > 0f)
            {
                float tw = 420f;
                GuiKit.Panel(new Rect(w * 0.5f - tw * 0.5f, h - 172f, tw, 34f), Pal.A(Pal.Panel, 0.9f), Pal.Line);
                GuiKit.Text(new Rect(w * 0.5f - tw * 0.5f, h - 172f, tw, 34f), _toast, 16, Pal.Accent, TextAnchor.MiddleCenter, true);
            }
            if (_rs.Phase != RaidPhase.Active) DrawResult(w, h);
        }

        private void DrawTopLeft()
        {
            var rr = new Rect(16f, 16f, 340f, 128f);
            GuiKit.Panel(rr, Pal.A(Pal.Panel, 0.86f), Pal.Line);
            double left = RaidRules.RaidSecondsLeft(_rs);
            Color tc = left <= 60 ? Pal.Bad : left <= 120 ? Pal.Warn : Pal.TextMain;
            GuiKit.Text(new Rect(30f, 22f, 160f, 46f), Clock.FormatMMSS(left), 38, tc, TextAnchor.UpperLeft, true);
            string phase = RaidRules.RaidPhaseLabel(_rs);
            string mode = RaidRules.RaidModeLabel(_rs);
            GuiKit.Text(new Rect(190f, 28f, 160f, 24f), phase, 16, Pal.Accent, TextAnchor.UpperLeft, true);
            GuiKit.Text(new Rect(190f, 50f, 170f, 22f), mode, 15, Pal.TextDim);
            var zone = RaidData.RaidZoneAt(_x, _z);
            GuiKit.Text(new Rect(30f, 76f, 320f, 22f), RaidData.RaidZoneName(zone), 15, Pal.Cyan);
            string spawnTxt = _rs.SpawnProtection > 0 ? "Spawn safe " + Mathf.CeilToInt((float)_rs.SpawnProtection) + " s" : "";
            if (spawnTxt.Length > 0) GuiKit.Text(new Rect(30f, 100f, 320f, 22f), spawnTxt, 14, Pal.TextDim);
        }

        private void DrawBottomLeft(float h)
        {
            var rr = new Rect(16f, h - 168f, 340f, 112f);
            GuiKit.Panel(rr, Pal.A(Pal.Panel, 0.86f), Pal.Line);
            int smallTotal = _rs.Small.Count;
            int smallRare = 0;
            foreach (var k in _rs.Small) if (k == LootKind.Rare) smallRare++;
            GuiKit.Text(new Rect(28f, h - 160f, 320f, 20f),
                "Small bag " + smallTotal + " / " + RaidProps.BagSmallOnFoot + "  (" + (smallTotal - smallRare) + " common, " + smallRare + " rare)",
                14, Pal.TextMain);
            GuiKit.Text(new Rect(28f, h - 138f, 320f, 20f),
                "Heavy bag " + _rs.Heavy.Count + " / " + RaidProps.BagHeavyInMecha + "  (mecha only)",
                14, Pal.TextMain);
            var goal = RaidRules.RaidGoalState(_rs);
            GuiKit.Text(new Rect(28f, h - 112f, 320f, 20f), goal.Def.Name + (goal.Done ? "  [DONE]" : ""), 14, goal.Done ? Pal.Good : Pal.Accent, TextAnchor.UpperLeft, true);
            GuiKit.Text(new Rect(28f, h - 90f, 320f, 20f), goal.Progress, 13, Pal.TextDim);
        }

        private void DrawPrompt(float w, float h)
        {
            var action = RaidRules.RaidActionAt(_rs, _x, _z);
            var rr = new Rect(w * 0.5f - 250f, h - 118f, 500f, 46f);
            if (action != null)
            {
                GuiKit.Panel(rr, Pal.A(Pal.Panel, 0.9f), action.Blocked == null ? Pal.Accent : Pal.Line);
                GuiKit.Text(new Rect(rr.x, rr.y + 2f, rr.width, 24f), action.Blocked ?? action.Label, 16, action.Blocked == null ? Pal.TextMain : Pal.Bad, TextAnchor.MiddleCenter, true);
                if (action.Blocked == null && action.Seconds > 0.6)
                {
                    GuiKit.Bar(new Rect(rr.x + 20f, rr.y + 30f, rr.width - 40f, 8f), _holdProgress / (float)action.Seconds, Pal.Accent, Pal.PanelLight);
                }
            }
            else
            {
                GuiKit.Text(new Rect(rr.x, rr.y + 8f, rr.width, 24f), "WASD move  ·  Mouse / arrows turn & tilt  ·  E interact  ·  Esc free cursor", 13, Pal.TextDim, TextAnchor.MiddleCenter);
            }
        }

        private void DrawCatchWarning(float w, float h)
        {
            if (_rs.CatchWarningId == null || _rs.Phase != RaidPhase.Active) return;
            float pulse = 0.65f + 0.35f * Mathf.Sin(Time.time * 14f);
            var rr = new Rect(w * 0.5f - 260f, 18f, 520f, 66f);
            GuiKit.Panel(rr, Pal.A(Pal.Hex("#6a1512"), 0.92f), Pal.Bad);
            GuiKit.Text(new Rect(rr.x, rr.y + 4f, rr.width, 32f), "SPOTTED — BREAK LINE OF SIGHT", 24, Pal.A(Pal.Hex("#ffe0d8"), pulse), TextAnchor.MiddleCenter, true);
            GuiKit.Bar(new Rect(rr.x + 30f, rr.y + 44f, rr.width - 60f, 10f), 1f - (float)(_rs.CatchWarningElapsed / RaidRules.CatchWarningSeconds), Pal.Bad, Pal.Hex("#2a0d0c"));
        }

        private void DrawMinimap(Rect r)
        {
            GuiKit.Panel(r, Pal.A(Pal.Panel, 0.86f), Pal.Line);
            float pad = 9f;
            float size = r.width - pad * 2f;
            float minX = -58f, maxX = 58f, minZ = -58f, maxZ = 58f;
            Vector2 Map(float x, float z)
            {
                return new Vector2(
                    r.x + pad + (x - minX) / (maxX - minX) * size,
                    r.y + pad + (z - minZ) / (maxZ - minZ) * size);
            }
            // Compound walls and cover.
            foreach (var wl in RaidData.Walls)
            {
                Vector2 a = Map((float)wl.X1, (float)wl.Z1), b = Map((float)wl.X2, (float)wl.Z2);
                float x0 = Mathf.Min(a.x, b.x), y0 = Mathf.Min(a.y, b.y);
                GuiKit.Fill(new Rect(x0 - 0.8f, y0 - 0.8f, Mathf.Abs(b.x - a.x) + 1.6f, Mathf.Abs(b.y - a.y) + 1.6f), wl.Tone == WallTone.Room ? Pal.WallRoom : Pal.Hex("#5d6a77"));
            }
            foreach (var c in RaidData.Cover)
            {
                var p = Map((float)c.X, (float)c.Z);
                GuiKit.Fill(new Rect(p.x - 1.4f, p.y - 1.4f, 2.8f, 2.8f), Pal.Hex("#3b4652"));
            }
            // Loot still on the floor.
            foreach (var l in RaidData.Loot)
            {
                if (_rs.Taken.Contains(l.Id)) continue;
                var p = Map((float)l.X, (float)l.Z);
                GuiKit.Fill(new Rect(p.x - 1.6f, p.y - 1.6f, 3.2f, 3.2f), Pal.Hex(RaidData.LootMeta[l.Kind].Colour));
            }
            // Exits.
            foreach (var e in RaidData.Exits)
            {
                var p = Map((float)e.X, (float)e.Z);
                GuiKit.Fill(new Rect(p.x - 4f, p.y - 4f, 8f, 8f), e.Kind == RaidExitKind.Heavy ? Pal.ExitHeavy : Pal.ExitSmall);
            }
            // Old mecha.
            if (!_rs.OldStarted)
            {
                var p = Map((float)RaidData.OldMechaX, (float)RaidData.OldMechaZ);
                GuiKit.Fill(new Rect(p.x - 3f, p.y - 3f, 6f, 6f), Pal.Hex("#c9b38a"));
            }
            // Guards.
            foreach (var a in _rs.Ai)
            {
                if (!a.Active) continue;
                var p = Map((float)a.X, (float)a.Z);
                float sz = a.Size == RaidAiSize.Big ? 6f : 4.4f;
                Color c = a.State == RaidAiState.Chase ? Pal.Bad : a.State == RaidAiState.Investigate ? Pal.Warn : Pal.Hex("#d8c56a");
                GuiKit.Fill(new Rect(p.x - sz * 0.5f, p.y - sz * 0.5f, sz, sz), c);
            }
            // Player.
            var pp = Map(_x, _z);
            GuiKit.Fill(new Rect(pp.x - 4f, pp.y - 4f, 8f, 8f), Pal.Cyan);
            GuiKit.Frame(new Rect(pp.x - 5f, pp.y - 5f, 10f, 10f), Pal.Bg);
            GuiKit.Text(new Rect(r.x + 8f, r.y + r.height - 22f, r.width - 16f, 18f), "N ^", 11, Pal.TextDim, TextAnchor.UpperCenter);
        }

        private void DrawResult(float w, float h)
        {
            GuiKit.Fill(new Rect(0f, 0f, w, h), Pal.A(Pal.Bg, 0.72f));
            var rr = new Rect(w * 0.5f - 330f, h * 0.5f - 130f, 660f, 260f);
            GuiKit.Panel(rr, Pal.Panel, _rs.Phase == RaidPhase.Escaped ? Pal.Good : Pal.Bad);
            string title = _rs.Phase == RaidPhase.Escaped ? "ESCAPED" : (_rs.LostReason == RaidLostReason.Timer ? "TIME UP" : "CAUGHT");
            GuiKit.Text(new Rect(rr.x, rr.y + 18f, rr.width, 46f), title, 36, _rs.Phase == RaidPhase.Escaped ? Pal.Good : Pal.Bad, TextAnchor.MiddleCenter, true);
            GuiKit.Text(new Rect(rr.x + 30f, rr.y + 78f, rr.width - 60f, 60f), RaidRules.RaidResultLine(_rs), 18, Pal.TextMain, TextAnchor.UpperCenter, false, true);
            if (GuiKit.Btn(new Rect(rr.x + rr.width * 0.5f - 130f, rr.y + 186f, 260f, 48f), "BACK TO CAMP", 18, true))
            {
                _game.FinishRaid(_rs);
            }
        }
    }
}
