// Town screen: the 3D town overworld for one layer (Modern, Sci-fi or Fantasy).
// Walk with WASD, turn the camera with the arrow keys, and press E at the shop, the
// zone key crystal or a gate. Gates cross to the other layer after a 4 s channel.
// State and rules live in Breachline.Core (TownState, TownRules).

using System.Collections.Generic;
using Breachline.Core;
using UnityEngine;
using UnityEngine.Rendering;
using Rect = UnityEngine.Rect;

namespace Breachline.UnityRuntime
{
    public sealed partial class TownScreen
    {
        private readonly BreachlineGame _game;
        private Transform _root;
        private Transform _player;
        private readonly Dictionary<string, Renderer> _gateBeacons = new Dictionary<string, Renderer>();
        private readonly Dictionary<string, Transform> _pickupNodes = new Dictionary<string, Transform>();
        private readonly List<KeyPickupDef> _pickupDefs = new List<KeyPickupDef>();
        private float _x, _z, _facingRad;
        private float _camYawDeg;
        private float _camPitchDeg = 29f;
        private float _camDist = 12.5f;
        private float _anim;
        private float _channelLeft;
        private GateDef _channelGate;
        private bool _hasPosition;

        private const float WalkSpeed = 7f;
        private const float ChannelSeconds = 4f;
        private const float PlayerRadius = 0.45f;

        public TownScreen(BreachlineGame game)
        {
            _game = game;
        }

        public void Enter()
        {
            var s = _game.Town;
            if (!_hasPosition)
            {
                _x = (float)WorldData.Spawn.X;
                _z = (float)WorldData.Spawn.Z;
                _camYawDeg = 0f; // camera north of the player, looking south toward the river and shop
                _hasPosition = true;
            }
            _channelGate = null;
            _channelLeft = 0f;
            _facingRad = Mathf.PI;
            BuildWorld();
        }

        public void Exit()
        {
            if (_root != null) Object.Destroy(_root.gameObject);
            _root = null;
            _player = null;
            _gateBeacons.Clear();
            _pickupNodes.Clear();
            _pickupDefs.Clear();
            ClearGuardVisuals();
            _channelGate = null;
        }

        public void Update(float rawDt)
        {
            if (_root == null) return;
            var s = _game.Town;
            float dt = Mathf.Min(rawDt, 0.1f);
            _anim += dt;

            // While downed (R19) the player cannot move, turn the camera, channel or interact.
            bool downed = s.DownedLeft > 0;
            bool moving = false;
            if (!downed)
            {
                if (Input.GetKey(KeyCode.LeftArrow)) _camYawDeg -= 120f * dt;
                if (Input.GetKey(KeyCode.RightArrow)) _camYawDeg += 120f * dt;
                if (Input.GetKey(KeyCode.UpArrow)) _camPitchDeg = Mathf.Min(66f, _camPitchDeg + 55f * dt);
                if (Input.GetKey(KeyCode.DownArrow)) _camPitchDeg = Mathf.Max(10f, _camPitchDeg - 55f * dt);
                // Drag with the left mouse button to turn and tilt the camera.
                if (Input.GetMouseButton(0))
                {
                    _camYawDeg += Input.GetAxisRaw("Mouse X") * 2.2f;
                    _camPitchDeg = Mathf.Clamp(_camPitchDeg - Input.GetAxisRaw("Mouse Y") * 1.6f, 10f, 66f);
                }

                float camRad = _camYawDeg * Mathf.Deg2Rad;
                Vector3 fwd = new Vector3(Mathf.Sin(camRad), 0f, Mathf.Cos(camRad));
                Vector3 right = new Vector3(-fwd.z, 0f, fwd.x);
                float hIn = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
                float vIn = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
                Vector3 wish = new Vector3(fwd.x * vIn + right.x * hIn, 0f, fwd.z * vIn + right.z * hIn);
                moving = wish.sqrMagnitude > 0.001f;
                if (moving) wish.Normalize();

                if (moving)
                {
                    float nx = _x + wish.x * WalkSpeed * dt;
                    float nz = _z + wish.z * WalkSpeed * dt;
                    if (WorldData.CanStand(nx, nz, PlayerRadius)) { _x = nx; _z = nz; }
                    else if (WorldData.CanStand(nx, _z, PlayerRadius)) { _x = nx; }
                    else if (WorldData.CanStand(_x, nz, PlayerRadius)) { _z = nz; }
                    _facingRad = Mathf.Atan2(wish.x, wish.z);
                }

                // Channel a gate: stand still for 4 s.
                if (_channelGate != null)
                {
                    if (moving)
                    {
                        _channelGate = null;
                        TownRules.Message(s, "Crossing cancelled — you moved.");
                    }
                    else
                    {
                        _channelLeft -= dt;
                        if (_channelLeft <= 0f)
                        {
                            GateDef g = _channelGate;
                            _channelGate = null;
                            Zone? arrived = TownRules.CompleteCrossing(s, g);
                            if (arrived.HasValue)
                            {
                                var gp = WorldData.GatePos[g.Id];
                                _x = (float)gp.X;
                                _z = (float)gp.Z;
                                _game.SaveTown();
                                BuildWorld();
                                return;
                            }
                        }
                    }
                }
                else if (Input.GetKeyDown(KeyCode.E))
                {
                    Interact();
                    if (_root == null) return;
                }
            }

            // Clock, then town law: hazard damage, downed timer, heat, guards and chases.
            TownRules.Tick(s, dt);
            double lawX = _x, lawZ = _z;
            LawTickResult ev = TownLaw.Tick(s, ref lawX, ref lawZ, dt, false, _channelGate != null);
            _x = (float)lawX;
            _z = (float)lawZ;
            if (ev.Caught || ev.WentDown)
            {
                _channelGate = null;
                _channelLeft = 0f;
            }
            if (ev.Caught || ev.Woke) _game.SaveTown();

            UpdateWeather(s, dt);
            UpdateAnimated();
            UpdateGuardsView(s);
            PlaceCamera(dt);
            UpdatePlayerVisual(moving && s.DownedLeft <= 0);
            UpdateGateBeacons(s);
        }

        private void Interact()
        {
            var s = _game.Town;
            KeyPickupDef pk = TownRules.NearestKey(s, _x, _z);
            if (pk != null)
            {
                if (TownRules.TakeKey(s, pk.Id))
                {
                    if (_pickupNodes.TryGetValue(pk.Id, out var node) && node != null) node.gameObject.SetActive(false);
                    _game.SaveTown();
                }
                return;
            }
            GateDef g = TownRules.NearestGate(s, _x, _z);
            if (g != null)
            {
                string block = TownRules.CrossBlockReason(s, g);
                if (block != null)
                {
                    TownRules.Message(s, block);
                    return;
                }
                _channelGate = g;
                _channelLeft = ChannelSeconds;
                TownRules.Message(s, "Channeling " + g.Id + " " + g.Name + ". Stand still for " + ChannelSeconds.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + " seconds.");
                return;
            }
            if (TownRules.IsNearShop(s, _x, _z))
            {
                _game.ShowShop();
                return;
            }
            TownRules.Message(s, "Nothing here. Timed: B01, B03, B10. Keyed: B02, B05, B06 (take the key first). Unstable: B07–B09 (always open; the hazard hurts without its ward).");
        }

        // The current interaction prompt, like computePrompt in the web build.
        private string PromptText(TownState s)
        {
            KeyPickupDef pk = TownRules.NearestKey(s, _x, _z);
            if (pk != null) return "E — Take " + pk.Name + " from the " + pk.Source;
            GateDef g = TownRules.NearestGate(s, _x, _z);
            if (g != null) return TownRules.PromptForGate(s, g);
            if (TownRules.IsNearShop(s, _x, _z)) return "E — Enter " + TownRules.ShopName(s.Zone) + " (safe spot)";
            return null;
        }

        private void UpdateAnimated()
        {
            for (int i = 0; i < _pickupDefs.Count; i++)
            {
                var p = _pickupDefs[i];
                if (!_pickupNodes.TryGetValue(p.Id, out var node) || node == null) continue;
                float bob = 0.12f * Mathf.Sin(_anim * 2.2f + i * 1.7f);
                node.localPosition = new Vector3((float)p.X, 0.95f + bob, (float)p.Z);
                node.localRotation = Quaternion.Euler(0f, _anim * 55f + i * 40f, 0f);
            }
        }

        private void UpdateGateBeacons(TownState s)
        {
            foreach (var g in TownData.Gates)
            {
                if (!_gateBeacons.TryGetValue(g.Id, out var r) || r == null) continue;
                var ready = TownRules.GateReadinessAt(s, g);
                Color c;
                float glow;
                if (g.Kind == "timed")
                {
                    c = ready.Open ? Pal.Good : Pal.Warn;
                    glow = ready.Open ? 1.3f : 0.45f;
                }
                else if (g.Kind == "keyed")
                {
                    c = ready.Ready ? Pal.Good : Pal.Bad;
                    glow = ready.Ready ? 1.3f : 0.5f;
                }
                else
                {
                    c = ready.Ready ? Pal.Cyan : Pal.Warn;
                    glow = ready.Ready ? 1.2f : 0.7f;
                }
                r.sharedMaterial = Prim.Mat(c, glow);
            }
        }

        private void UpdatePlayerVisual(bool moving)
        {
            if (_player == null) return;
            // Hide the figure when the camera pulls in close next to a wall or in first person range.
            _player.gameObject.SetActive(_showAvatar);
            float ground = (float)WorldData.GroundHeight(_x, _z);
            if (_game.Town.DownedLeft > 0)
            {
                // Downed (R19): the figure lies on its side until you wake at the shop.
                _player.localPosition = new Vector3(_x, ground + 0.3f, _z);
                _player.localRotation = Quaternion.Euler(0f, _facingRad * Mathf.Rad2Deg, 90f);
                return;
            }
            float bob = moving ? 0.05f * Mathf.Abs(Mathf.Sin(_anim * 11f)) : 0f;
            _player.localPosition = new Vector3(_x, ground + bob, _z);
            _player.localRotation = Quaternion.Euler(0f, _facingRad * Mathf.Rad2Deg, 0f);
        }

        private void PlaceCamera(float dt)
        {
            float camRad = _camYawDeg * Mathf.Deg2Rad;
            float pitchRad = _camPitchDeg * Mathf.Deg2Rad;
            float cp = Mathf.Cos(pitchRad);
            float sp = Mathf.Sin(pitchRad);
            Vector3 fwd = new Vector3(Mathf.Sin(camRad), 0f, Mathf.Cos(camRad));
            Vector3 pivot = new Vector3(_x, 1.5f, _z);
            float want = 12.5f;
            float maxDist = want;
            // Wall clip: pull in when a building, the Hinge front or the Tower is between the camera
            // and the player. The ray height lets the camera look over roofs below the ray.
            for (float d = 0.3f; d <= want; d += 0.25f)
            {
                float cx = pivot.x - fwd.x * cp * d;
                float cz = pivot.z - fwd.z * cp * d;
                float cy = pivot.y + sp * d;
                if (WorldData.CameraBlocked(cx, cz, cy, 0.35))
                {
                    maxDist = Mathf.Max(0.6f, d - 0.3f);
                    break;
                }
            }
            _camDist = maxDist < _camDist ? maxDist : Mathf.Lerp(_camDist, maxDist, Mathf.Clamp01(dt * 6f));
            _showAvatar = _camDist >= 1.4f;
            Vector3 pos = pivot + new Vector3(-fwd.x * cp, sp, -fwd.z * cp) * _camDist;
            _game.Cam.transform.position = pos;
            _game.Cam.transform.rotation = Quaternion.LookRotation(pivot - pos, Vector3.up);
        }
    }
}
