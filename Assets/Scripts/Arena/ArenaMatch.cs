// Arena match view (T13): one 1v1 fight against a rival pilot of the chosen league.
// Box mech on a CharacterController, third-person camera, WASD move, mouse aim, LMB/RMB fire,
// E punch, Space jump, Left Shift dash, R overdrive. Uses the rules in Breachline.Rules and the
// rival brain in Rivals.cs. On a result the prize and repair rules run, the save is written, and
// the Garage loads after 3 s.

using System;
using Breachline.Rules;
using Breachline.Save;
using Breachline.UI;
using Breachline.World;
using UnityEngine;

namespace Breachline.Arena
{
    public class ArenaMatch : MonoBehaviour
    {
        public Transform playerSpawn;
        public Transform rivalSpawn;
        public ArenaHud hud;
        public int leagueIndex = 0;
        public bool overdriveLoaded = false;
        public string forcedRivalName = "";

        // Public read-only state for tests and the HUD.
        public string rivalName = "";
        public string resultLabel = "";
        public bool matchOver { get; private set; }

        SaveData save;
        Mech playerMech;
        RivalDefinition rivalDef;
        RivalState rival;
        RivalBrainState brain;
        LeagueSkill skill;
        Rng rng;
        Rules.ArenaMatch match;

        // Player state.
        GameObject playerRoot;
        CharacterController cc;
        Camera cam;
        float yaw;
        float pitch;
        float verticalSpeed;
        float energy;
        float maxEnergy;
        double health;
        double maxHealth;
        WeaponHeat heatL = new WeaponHeat();
        WeaponHeat heatR = new WeaponHeat();
        double fireCdL;
        double fireCdR;
        float punchCd;
        float dashCd;
        float dashLeft;
        Vector3 dashDir;
        float energyIdle;
        bool dashing;
        bool grounded;
        bool overdriveActive;
        float overdriveLeft;
        bool overdriveUsed;

        // Rival state.
        GameObject rivalRoot;
        RivalDecision decision = new RivalDecision();
        float brainTimer;

        // Result state.
        bool applied;
        float resultTimer;
        const float ResultSeconds = 3f;

        // Visual materials.
        Material matPlayer;
        Material matRival;
        Material matDark;

        void Awake()
        {
            WorldPhysics.Setup();
            save = SaveStore.Load();
            leagueIndex = ArenaSession.HasEntry ? ArenaSession.League : leagueIndex;
            overdriveLoaded = ArenaSession.HasEntry ? ArenaSession.Overdrive : overdriveLoaded;

            playerMech = SaveRules.BuildMech(save);
            if (playerMech == null || !playerMech.IsFull || playerMech.Health <= 0) playerMech = Mech.Starter();

            rivalDef = PickRival();
            rival = RivalBrain.MakeState(rivalDef);
            skill = RivalBrain.Skill(leagueIndex);
            brain = new RivalBrainState();
            rng = new Rng((int)(DateTime.UtcNow.Ticks & 0x7fffffff));
            rivalName = rivalDef.name;

            maxHealth = playerMech.Health;
            health = maxHealth;
            maxEnergy = playerMech.Energy;
            energy = maxEnergy;
            match = new Rules.ArenaMatch(playerMech.Health, rivalDef.BuildMech().Health);
            rival.health = match.rivalHealth;

            MakeMaterials();
            BuildPlayer();
            BuildRival();
            if (hud == null) hud = FindFirstObjectByType<ArenaHud>();
            if (hud == null)
            {
                var hudGo = new GameObject("Arena HUD");
                hud = hudGo.AddComponent<ArenaHud>();
            }
            hud.SetMatch(ArenaRules.League(leagueIndex).name, rivalName);
            lockCursor(true);
        }

        RivalDefinition PickRival()
        {
            if (ArenaSession.HasEntry && ArenaSession.RivalIndex >= 0 && ArenaSession.RivalIndex < RivalRoster.All.Length)
                return RivalRoster.All[ArenaSession.RivalIndex];
            if (!string.IsNullOrEmpty(forcedRivalName))
            {
                RivalDefinition named = RivalRoster.Find(forcedRivalName);
                if (named != null) return named;
            }
            var list = RivalRoster.ForLeague(leagueIndex);
            if (list.Count > 0) return list[0];
            return RivalRoster.All[0];
        }

        void lockCursor(bool on)
        {
            Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !on;
        }

        void OnDisable()
        {
            lockCursor(false);
        }

        // ----- Box visuals -----

        void MakeMaterials()
        {
            matPlayer = MakeMat("ArenaPlayerMat", new Color(0.16f, 0.36f, 0.82f));
            matRival = MakeMat("ArenaRivalMat", new Color(0.74f, 0.16f, 0.14f));
            matDark = MakeMat("ArenaMechDarkMat", new Color(0.16f, 0.17f, 0.20f));
        }

        Material MakeMat(string name, Color color)
        {
            Shader sh = Shader.Find("Standard");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            var m = new Material(sh);
            m.name = name;
            m.color = color;
            return m;
        }

        GameObject AddBox(Transform parent, string name, Vector3 localPos, Vector3 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = size;
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            var r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            return go;
        }

        void BuildPlayer()
        {
            Vector3 pos = playerSpawn != null ? playerSpawn.position : new Vector3(ArenaCombat.PlayerSpawnX, 0.05f, 0f);
            pos.y = 0.05f;
            playerRoot = new GameObject("ArenaPlayer");
            playerRoot.layer = Layers.Character;
            playerRoot.transform.position = pos;
            cc = playerRoot.AddComponent<CharacterController>();
            cc.radius = ArenaCombat.MechRadius;
            cc.height = ArenaCombat.MechHeight;
            cc.center = new Vector3(0f, ArenaCombat.MechHeight * 0.5f, 0f);
            cc.stepOffset = 0.5f;
            cc.slopeLimit = 45f;

            AddBox(playerRoot.transform, "Chassis", new Vector3(0f, 1.75f, 0f), new Vector3(2f, 1.5f, 1.5f), matPlayer);
            AddBox(playerRoot.transform, "LegL", new Vector3(-0.6f, 0.75f, 0f), new Vector3(0.4f, 1.5f, 0.4f), matDark);
            AddBox(playerRoot.transform, "LegR", new Vector3(0.6f, 0.75f, 0f), new Vector3(0.4f, 1.5f, 0.4f), matDark);
            AddBox(playerRoot.transform, "Core", new Vector3(0f, 2.85f, 0f), new Vector3(0.6f, 0.6f, 0.6f), matPlayer);
            AddBox(playerRoot.transform, "ArmsL", new Vector3(-1.2f, 1.75f, 0f), new Vector3(0.4f, 0.8f, 0.4f), matPlayer);
            AddBox(playerRoot.transform, "ArmsR", new Vector3(1.2f, 1.75f, 0f), new Vector3(0.4f, 0.8f, 0.4f), matPlayer);
            AddBox(playerRoot.transform, "WeaponL", new Vector3(-1.2f, 1.9f, 0.9f), new Vector3(0.3f, 0.3f, 1.5f), matDark);
            AddBox(playerRoot.transform, "WeaponR", new Vector3(1.2f, 1.9f, 0.9f), new Vector3(0.3f, 0.3f, 1.5f), matDark);

            // Third-person camera.
            var camGo = new GameObject("Arena Camera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            cam.backgroundColor = new Color(0.05f, 0.06f, 0.08f);
            camGo.AddComponent<AudioListener>();
            yaw = 0f;
            pitch = 8f;
            PlaceCamera();
        }

        void BuildRival()
        {
            Vector3 pos = rivalSpawn != null ? rivalSpawn.position : new Vector3(ArenaCombat.RivalSpawnX, 0f, 0f);
            pos.y = 0f;
            rival.x = pos.x;
            rival.z = pos.z;
            rivalRoot = new GameObject("Rival_" + rivalDef.name);
            rivalRoot.layer = Layers.Mech;
            rivalRoot.transform.position = pos;
            var col = rivalRoot.AddComponent<CapsuleCollider>();
            col.radius = ArenaCombat.MechRadius;
            col.height = ArenaCombat.MechHeight;
            col.center = new Vector3(0f, ArenaCombat.MechHeight * 0.5f, 0f);

            AddBox(rivalRoot.transform, "Chassis", new Vector3(0f, 1.75f, 0f), new Vector3(2f, 1.5f, 1.5f), matRival);
            AddBox(rivalRoot.transform, "LegL", new Vector3(-0.6f, 0.75f, 0f), new Vector3(0.4f, 1.5f, 0.4f), matDark);
            AddBox(rivalRoot.transform, "LegR", new Vector3(0.6f, 0.75f, 0f), new Vector3(0.4f, 1.5f, 0.4f), matDark);
            AddBox(rivalRoot.transform, "Core", new Vector3(0f, 2.85f, 0f), new Vector3(0.6f, 0.6f, 0.6f), matRival);
            AddBox(rivalRoot.transform, "ArmsL", new Vector3(-1.2f, 1.75f, 0f), new Vector3(0.4f, 0.8f, 0.4f), matRival);
            AddBox(rivalRoot.transform, "ArmsR", new Vector3(1.2f, 1.75f, 0f), new Vector3(0.4f, 0.8f, 0.4f), matRival);
            AddBox(rivalRoot.transform, "WeaponL", new Vector3(-1.2f, 1.9f, 0.9f), new Vector3(0.3f, 0.3f, 1.5f), matDark);
            AddBox(rivalRoot.transform, "WeaponR", new Vector3(1.2f, 1.9f, 0.9f), new Vector3(0.3f, 0.3f, 1.5f), matDark);
        }

        void PlaceCamera()
        {
            if (cam == null || playerRoot == null) return;
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 target = playerRoot.transform.position + Vector3.up * 2.2f;
            cam.transform.position = target - rot * Vector3.forward * 9.0f;
            cam.transform.rotation = rot;
        }

        // ----- Update -----

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt > 0.1f) dt = 0.1f;
            if (hud == null) return;

            if (matchOver)
            {
                resultTimer -= dt;
                if (resultTimer <= 0f) SableUi.LoadScene("Garage");
                return;
            }

            if (PauseMenu.IsPaused) return;

            // Mouse aim.
            yaw += Input.GetAxis("Mouse X") * 2.2f;
            pitch -= Input.GetAxis("Mouse Y") * 2.0f;
            pitch = Mathf.Clamp(pitch, -10f, 55f);
            playerRoot.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            PlaceCamera();

            UpdatePlayer(dt);
            UpdateRival(dt);
            match.Tick(dt);

            if (match.IsOver && !applied)
            {
                applied = true;
                matchOver = true;
                ApplyResult();
                resultTimer = ResultSeconds;
            }

            hud.SetClock(match.TimeLeft);
            hud.SetHealth(match.playerHealth, match.playerMaxHealth, match.rivalHealth, match.rivalMaxHealth);
            hud.SetHeatAndEnergy(heatL.heat, heatL.locked, heatR.heat, heatR.locked, energy, maxEnergy);
        }

        void UpdatePlayer(float dt)
        {
            // Overdrive timer.
            if (overdriveActive)
            {
                overdriveLeft -= dt;
                if (overdriveLeft <= 0f) overdriveActive = false;
            }
            if (Input.GetKeyDown(KeyCode.R) && overdriveLoaded && !overdriveUsed)
            {
                overdriveUsed = true;
                overdriveActive = true;
                overdriveLeft = (float)ArenaRules.OverdriveSeconds;
            }

            // Cooldowns and heat.
            if (fireCdL > 0) fireCdL -= dt;
            if (fireCdR > 0) fireCdR -= dt;
            if (punchCd > 0) punchCd -= dt;
            if (dashCd > 0) dashCd -= dt;
            heatL.Tick(dt);
            heatR.Tick(dt);

            // Energy regen: 10 per second after 1.5 s without a dash or jump.
            energyIdle += dt;
            if (energyIdle > 1.5f && energy < maxEnergy)
            {
                energy = Mathf.Min(maxEnergy, energy + 10f * dt);
            }

            // Move input relative to the camera yaw.
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Quaternion yawRot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 wish = yawRot * new Vector3(h, 0f, v);
            if (wish.sqrMagnitude > 1f) wish.Normalize();
            if (wish.sqrMagnitude > 0.0001f)
            {
                float speed = (float)ArenaRules.MoveSpeed(playerMech, overdriveActive);
                if (dashing) speed = (float)ArenaCombat.DashSpeed();
                if (dashing)
                {
                    cc.Move(dashDir * speed * dt);
                    dashLeft -= dt;
                    if (dashLeft <= 0f) dashing = false;
                }
                else
                {
                    cc.Move(wish.normalized * speed * dt);
                }
            }
            else if (dashing)
            {
                cc.Move(dashDir * (float)ArenaCombat.DashSpeed() * dt);
                dashLeft -= dt;
                if (dashLeft <= 0f) dashing = false;
            }

            // Jump (Space): 15 energy, 1.6 m.
            if (Input.GetKeyDown(KeyCode.Space) && cc.isGrounded && ArenaCombat.CanJump(energy))
            {
                energy = (float)ArenaCombat.SpendEnergy(energy, ArenaRules.JumpEnergy);
                verticalSpeed = ArenaCombat.JumpUpSpeed(-ArenaCombat.Gravity);
                energyIdle = 0f;
            }
            verticalSpeed += ArenaCombat.Gravity * dt;
            cc.Move(Vector3.up * verticalSpeed * dt);
            if (cc.isGrounded && verticalSpeed < 0f) verticalSpeed = -1f;

            // Dash (Left Shift): 20 energy, 8 m in 0.2 s, 1.2 s cooldown.
            if (Input.GetKeyDown(KeyCode.LeftShift) && ArenaCombat.CanDash(energy, dashCd))
            {
                energy = (float)ArenaCombat.SpendEnergy(energy, ArenaRules.DashEnergy);
                dashCd = (float)ArenaRules.DashCooldown;
                dashing = true;
                dashLeft = (float)ArenaRules.DashTime;
                dashDir = wish.sqrMagnitude > 0.0001f ? wish.normalized : yawRot * Vector3.forward;
                energyIdle = 0f;
            }

            // Fire weapons.
            if (Input.GetMouseButton(0)) FireWeapon(true);
            if (Input.GetMouseButton(1)) FireWeapon(false);

            // Punch (E): 4 m, 1.5 s cooldown, pushes 3 m.
            if (Input.GetKeyDown(KeyCode.E) && punchCd <= 0f)
            {
                punchCd = (float)ArenaRules.PunchCooldown;
                float dist = Vector3.Distance(playerRoot.transform.position, rivalRoot.transform.position);
                if (ArenaCombat.PunchInRange(dist))
                {
                    match.DamageRival(playerMech.Punch);
                    rival.health = match.rivalHealth;
                    Vector3 push = rivalRoot.transform.position - playerRoot.transform.position;
                    push.y = 0f;
                    if (push.sqrMagnitude > 0.001f)
                    {
                        push = push.normalized * (float)ArenaRules.PunchPushMeters;
                        double lim = ArenaCombat.FloorSize * 0.5 - 2.0;
                        rival.x = Math.Min(lim, Math.Max(-lim, rival.x + push.x));
                        rival.z = Math.Min(lim, Math.Max(-lim, rival.z + push.z));
                        rivalRoot.transform.position = new Vector3((float)rival.x, 0f, (float)rival.z);
                    }
                }
            }
        }

        void FireWeapon(bool left)
        {
            PartSlot slot = left ? PartSlot.WeaponL : PartSlot.WeaponR;
            PartDef part = playerMech.Get(slot);
            if (part == null || !part.IsWeapon) return;
            WeaponDef def = WeaponCatalog.Get(part.weapon);
            if (def == null) return;

            WeaponHeat heat = left ? heatL : heatR;
            double cd = left ? fireCdL : fireCdR;
            if (heat.locked || cd > 0) return;
            bool od = overdriveActive;
            if (!heat.Fire(def.heatPerShot, od)) return;
            double interval = ArenaRules.FireInterval(def, od);
            if (left) fireCdL = interval; else fireCdR = interval;

            // Shot from the crosshair: check the angle from the camera forward to the rival.
            Vector3 aimPoint = rivalRoot.transform.position + Vector3.up * 1.6f;
            Vector3 origin = playerRoot.transform.position + Vector3.up * 2.2f + cam.transform.forward * 2f;
            Vector3 toRival = aimPoint - origin;
            float dist = toRival.magnitude;
            float angle = Vector3.Angle(cam.transform.forward, toRival);

            double spread = ArenaCombat.SpreadDegrees(def);
            int hits = 0;
            if (dist <= def.range + 0.01f && angle <= spread + 0.5f)
            {
                // Cover blocks line of sight (pillars and walls).
                int blockMask = (1 << Layers.Wall) | (1 << Layers.Cover);
                if (!Physics.Linecast(origin, aimPoint, blockMask))
                {
                    if (def.pellets > 1)
                    {
                        // Scatter: pellets land by how close the aim is to the centre of the cone.
                        float share = 1f - Mathf.Clamp01(angle / (float)spread);
                        hits = Mathf.Clamp(Mathf.RoundToInt(def.pellets * share), 1, def.pellets);
                    }
                    else
                    {
                        hits = 1;
                    }
                }
            }
            if (hits > 0)
            {
                double one = def.damage * PartRules.WeaponMultiplier(part.tier);
                int dmg = (int)Math.Round(one * hits);
                if (dmg > 0)
                {
                    match.DamageRival(dmg);
                    rival.health = match.rivalHealth;
                }
            }
        }

        void UpdateRival(float dt)
        {
            if (rivalRoot == null) return;
            Vector3 pPos = playerRoot.transform.position;
            Vector3 rPos = new Vector3((float)rival.x, 0f, (float)rival.z);
            float dist = Vector3.Distance(new Vector3(pPos.x, 0f, pPos.z), rPos);

            brainTimer -= dt;
            if (brainTimer <= 0f)
            {
                brainTimer = 0.2f;
                var view = new RivalView
                {
                    playerX = pPos.x,
                    playerZ = pPos.z,
                    playerHealth = match.playerHealth,
                    playerMaxHealth = match.playerMaxHealth,
                    hasLineOfSight = HasLineOfSight(rPos, pPos),
                    playerHeavyShotIncoming = false,
                    playerIsDashing = dashing,
                    playerGunHeat = Math.Max(heatL.heat, heatR.heat),
                    playerGunLocked = heatL.locked || heatR.locked,
                    hasPillar = true,
                    pillarX = 15.0,
                    pillarZ = 15.0,
                    sightLine = 60.0,
                };
                decision = RivalBrain.Decide(rival, view, rivalDef, skill, brain, 0.2, rng);

                bool od = brain.overdriveLeft > 0;
                if (decision.fireL) RivalFire(rival.left, od, dist);
                if (decision.fireR) RivalFire(rival.right, od, dist);
            }

            // Move.
            double speed = rival.speed * (brain.overdriveLeft > 0 ? ArenaRules.OverdriveSpeedMultiplier : 1.0);
            if (decision.dash)
            {
                rival.x += decision.dashX * ArenaRules.DashDistance;
                rival.z += decision.dashZ * ArenaRules.DashDistance;
                decision.dash = false;
            }
            if (Math.Abs(decision.moveX) > 0.0001 || Math.Abs(decision.moveZ) > 0.0001)
            {
                rival.x += decision.moveX * speed * dt;
                rival.z += decision.moveZ * speed * dt;
            }
            double lim = ArenaCombat.FloorSize * 0.5 - 2.0;
            if (rival.x > lim) rival.x = lim;
            if (rival.x < -lim) rival.x = -lim;
            if (rival.z > lim) rival.z = lim;
            if (rival.z < -lim) rival.z = -lim;
            rivalRoot.transform.position = new Vector3((float)rival.x, 0f, (float)rival.z);
            Vector3 look = pPos - rivalRoot.transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f) rivalRoot.transform.rotation = Quaternion.LookRotation(look.normalized, Vector3.up);

            // Punch.
            if (decision.punch)
            {
                decision.punch = false;
                if (dist <= (float)(ArenaRules.PunchRange + 0.01))
                {
                    match.DamagePlayer((int)Math.Round(rival.punchDamage));
                    Vector3 away = pPos - rivalRoot.transform.position;
                    away.y = 0f;
                    if (away.sqrMagnitude > 0.01f) cc.Move(away.normalized * (float)ArenaRules.PunchPushMeters);
                }
            }
        }

        void RivalFire(RivalWeapon w, bool od, float dist)
        {
            if (w == null || w.def == null) return;
            if (w.cooldown > 0 || w.heat.locked) return;
            if (dist > (float)w.def.range) return;
            if (!w.heat.Fire(w.def.heatPerShot, od)) return;
            w.cooldown = ArenaRules.FireInterval(w.def, od);

            double hitChance = ArenaCombat.RivalHitChanceBase;
            if (skill.aimErrorDegrees >= 8) hitChance = 0.55;
            else if (skill.aimErrorDegrees >= 4) hitChance = 0.65;
            if (!rng.Chance(hitChance)) return;

            double dmg = w.def.BaseDamagePerShot * PartRules.WeaponMultiplier(w.tier);
            // Scatter pellets thin out with range.
            if (w.def.pellets > 1)
            {
                double share = 1.0 - (dist / (double)w.def.range) * 0.5;
                if (share < 0.2) share = 0.2;
                dmg *= share;
            }
            int applied = (int)Math.Round(dmg);
            if (applied > 0) match.DamagePlayer(applied);
        }

        bool HasLineOfSight(Vector3 rivalPos, Vector3 playerPos)
        {
            Vector3 a = rivalPos + Vector3.up * 1.6f;
            Vector3 b = playerPos + Vector3.up * 1.6f;
            int blockMask = (1 << Layers.Wall) | (1 << Layers.Cover);
            return !Physics.Linecast(a, b, blockMask);
        }

        void ApplyResult()
        {
            MatchSide side = match.Result;
            ArenaPrize prize = null;
            if (side == MatchSide.Player)
                prize = ArenaRules.RollPrize(leagueIndex, rng, save.championshipWon);

            bool wager = ArenaSession.HasEntry && ArenaSession.WagerOn; // no entry, no stake
            GarageRules.ApplyArenaResult(save, leagueIndex, side, prize, wager);
            SaveStore.Save(save);
            ArenaSession.Clear();

            if (side == MatchSide.Player) resultLabel = "WIN";
            else if (side == MatchSide.Rival) resultLabel = "LOSE";
            else resultLabel = "DRAW";
            if (hud != null)
            {
                hud.SetResult(resultLabel);
                hud.SetHealth(match.playerHealth, match.playerMaxHealth, match.rivalHealth, match.rivalMaxHealth);
            }
        }
    }
}
