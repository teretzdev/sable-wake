// Raid mission loop (T21). Default map: Mecha Depot. Set mapKey = "goblin-town" for the Goblin
// Town trait (2 side rooms are trader stalls).
// Rolls the room list at raid start, shows the briefing, runs the 18:00 clock, doors and cards,
// the primary vault alarm, loot containers and the 10 loose crates, the 8-slot bag, exfil channels
// (pad colours follow the rolled types), trader stalls, and the save result.
// Scene links come from RaidBootstrap (T20). This script installs itself when the Raid scene has a
// RaidBootstrap and no RaidMission, so no scene file edit is needed.
// Input: hold F to open a door, press F at a container or crate to open the loot panel, press F at
// a trader stall to trade, G drops the last item, M toggles the map overlay. Movement on foot is T10.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Breachline.Data;
using Breachline.Rules;
using Breachline.UI;
using Breachline.World;
using UnityEngine;

namespace Breachline.Raid
{
    public class RaidRoomRuntime
    {
        public int index;
        public bool hasType;
        public RaidRoomType type;
        public string zoneName = "";
        public bool opened;
        public bool containerActive;
        public LootContents loot;
        public Transform bay;
        public Transform skin;
        public Transform doorInner;
        public Transform doorOuter;
        public Transform lootNode;
        public Vector3 innerDoorPos;
        public Vector3 containerPos;
        public readonly HoldAction openHold = new HoldAction();
        public bool traderStall;
        public TraderStall stall;
        public Vector3 stallPos;
    }

    /// <summary>One loose crate on the 14.5 m ring (T33). Loot rolls on the first open.</summary>
    public class RaidCrateRuntime
    {
        public Transform box;
        public LootContents loot;
        public bool opened;
    }

    public class RaidMission : MonoBehaviour
    {
        public const float RoomCentreX = 36f;
        public const float DefaultSpeed = 5f;

        public RaidBootstrap bootstrap;
        public RaidHud hud;
        public Transform player;
        public int seed;
        public bool chargeEntryOnLoad = true;
        public bool autoBringCardsOnStart = true;
        public bool applyLoadoutOnStart = true;
        // RaidMaps key for the map trait. Empty = use RaidBootstrap.mapKey ("mecha-depot" in the
        // built Raid.unity scene; set "goblin-town" on the bootstrap for 2 trader stalls and the
        // low-risk exfil times).
        public string mapKey = "";

        public RaidInventory Inventory => inventory;
        public RaidClock Clock => clock;
        public RaidAlarm Alarm => alarm;
        public MissionRoll Roll => roll;
        public RaidRoomRuntime[] Rooms => rooms;
        public bool Ended => ended;
        public bool Exfiltrated => exfiltrated;
        public RaidStartState StartState => startState;
        public int PlayerHp { get; private set; }
        public int PlayerMaxHp { get; private set; }
        public string WeaponInHand => weaponDef != null ? weaponDef.name : "";
        public string ResultTitle { get; private set; }
        public string ResultBody { get; private set; }
        public string BriefingText { get; private set; }

        Rng rng;
        RaidClock clock;
        RaidAlarm alarm;
        ExfilChannel channel;
        RaidInventory inventory;
        MissionRoll roll;
        RaidRoomRuntime[] rooms = new RaidRoomRuntime[0];
        List<MapSpot> spots = new List<MapSpot>();
        ExfilType[] padTypes = new ExfilType[3];
        Vector3[] padPositions = new Vector3[3];
        bool briefingOpen;
        bool ended;
        bool exfiltrated;
        bool damageReset;
        bool mapVisible;
        RaidMapDef mapDef;
        int traderStallCount;
        RaidCrateRuntime[] crates = new RaidCrateRuntime[0];
        Material[] padMats = new Material[3];   // by ExfilType: Standard, Quiet, Hot
        Material[] lampMats = new Material[3];
        OpenContainer openContainer;
        TraderUI traderUi;
        RaidRoomRuntime traderRoom;
        RaidTraderBridge traderBridge;
        RaidStartState startState;
        PersonalWeaponDef weaponDef;
        RaidWeapon weapon;

        class OpenContainer
        {
            public string title;
            public LootContents loot;
            public RaidCrateRuntime crate; // null for a room container
        }

        static readonly string[] ZoneNames =
        {
            "Crane Bay", "Machine Shop", "Fuel Dock", "Parts Store", "Loading Bay", "Generator Hall",
            "Foundry", "Tool Works", "Paint Shop", "Boiler Room", "Welding Bay", "Supply Depot",
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoInstall()
        {
            if (UnityEngine.Object.FindFirstObjectByType<RaidBootstrap>() == null) return;
            if (UnityEngine.Object.FindFirstObjectByType<RaidMission>() != null) return;
            var go = new GameObject("Raid Mission");
            go.AddComponent<RaidMission>();
        }

        void Awake()
        {
            if (bootstrap == null) bootstrap = UnityEngine.Object.FindFirstObjectByType<RaidBootstrap>();
            if (hud == null) hud = UnityEngine.Object.FindFirstObjectByType<RaidHud>();
        }

        void Start()
        {
            if (bootstrap == null)
            {
                Debug.LogError("[RaidMission] no RaidBootstrap in scene");
                enabled = false;
                return;
            }
            if (hud == null) hud = gameObject.AddComponent<RaidHud>();
            SableData.EnsureLoaded();
            if (player == null) player = bootstrap.playerDrop;

            string key = !string.IsNullOrEmpty(mapKey) ? mapKey : (bootstrap != null ? bootstrap.mapKey : "");
            mapDef = RaidMaps.Get(key);
            if (mapDef == null) mapDef = RaidMaps.MechaDepot;

            spots = LoadSpots();
            int useSeed = seed != 0 ? seed : (int)(DateTime.UtcNow.Ticks & 0x3FFFFFFF);
            rng = new Rng(useSeed);

            SaveData save = LoadSave();
            inventory = new RaidInventory();
            if (chargeEntryOnLoad)
            {
                if (!GarageRules.TryEnterRaid(save))
                    Debug.LogWarning("[RaidMission] save cannot pay the entry (wrecked or no fuel cell); the raid starts without entry cost");
            }
            // Step 14: the rig sets the bag slots, the armor sets the HP, the picked weapon and attachment go in
            // hand, and the worn gear, brought items and picked cards leave the stash for the raid.
            startState = applyLoadoutOnStart ? RaidBringIn.BeginRaid(save, inventory) : new RaidStartState();
            if (autoBringCardsOnStart && startState.cardsBrought == 0)
            {
                // With no card picked in the Garage loadout, bring the first cards in the stash.
                RaidBringIn.AutoBringCards(save, inventory);
            }
            PlayerMaxHp = startState.maxHp;
            PlayerHp = PlayerMaxHp;
            SetupWeaponInHand(startState);
            WriteSave(save);

            roll = RaidMapRules.Roll(spots, rng);
            if (roll == null)
            {
                Debug.LogError("[RaidMission] mission roll failed");
                roll = new MissionRoll { primarySpot = 0 };
            }

            clock = new RaidClock();
            alarm = new RaidAlarm();
            channel = new ExfilChannel();

            ApplyRoll();
            LoadCrates();
            RollExfilPads();

            briefingOpen = true;
            BriefingText = BuildBriefingText();
            if (hud != null)
            {
                hud.SetBriefingTitle(mapDef.name);
                hud.ShowBriefing(BriefingText, OnContinueBriefing);
                UpdateHud();
            }
            Debug.Log("[RaidMission] map=" + mapDef.key + " roll seed=" + useSeed + " primary=" + roll.primarySpot
                + " secondary=" + roll.secondarySpots.Count + " armories=" + roll.armorySpots.Count
                + " motorPools=" + roll.motorPoolSpots.Count + " sideRooms=" + roll.sideRoomSpots.Count
                + " traderStalls=" + traderStallCount + " crates=" + crates.Length);
        }

        // ----- Setup -----

        List<MapSpot> LoadSpots()
        {
            var list = new List<MapSpot>();
            int bays = bootstrap.roomBays != null ? bootstrap.roomBays.Length : 0;
            if (mapDef != null && mapDef != RaidMaps.MechaDepot)
            {
                // Other maps: use the map's ring of candidate spots; the scene bays limit the count.
                MapSpot[] all = RaidMaps.Spots(mapDef);
                int count = bays > 0 ? Math.Min(bays, all.Length) : all.Length;
                if (bays > 0 && all.Length != bays)
                    Debug.LogWarning("[RaidMission] " + mapDef.name + " has " + all.Length + " spots but the scene has "
                        + bays + " bays; using " + count + " spots");
                for (int i = 0; i < count; i++) list.Add(all[i]);
                return list;
            }
            try
            {
                if (SableData.RaidMaps != null && SableData.RaidMaps.mechaDepotSpots != null)
                {
                    for (int i = 0; i < SableData.RaidMaps.mechaDepotSpots.Length; i++)
                    {
                        RaidSpotDef s = SableData.RaidMaps.mechaDepotSpots[i];
                        list.Add(new MapSpot(s.index, s.x, s.z));
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError("[RaidMission] spot load failed: " + e.Message);
            }
            if (list.Count == 0)
            {
                // Fallback ring: 12 spots on a 36 m circle.
                for (int i = 0; i < 12; i++)
                {
                    double a = i * 30.0 * Math.PI / 180.0;
                    list.Add(new MapSpot(i, Math.Cos(a) * 36.0, Math.Sin(a) * 36.0));
                }
            }
            if (bays > 0 && list.Count > bays) list.RemoveRange(bays, list.Count - bays);
            return list;
        }

        static float RoomDepth(RaidRoomType type)
        {
            switch (type)
            {
                case RaidRoomType.PrimaryVault: return 10f;
                case RaidRoomType.SecondaryVault: return 8f;
                case RaidRoomType.Armory: return 7f;
                case RaidRoomType.MotorPool: return 10f;
                default: return 7f;
            }
        }

        static string ZoneName(int index)
        {
            if (index >= 0 && index < ZoneNames.Length) return ZoneNames[index];
            return "Zone " + (index + 1);
        }

        void ApplyRoll()
        {
            int bayCount = bootstrap.roomBays != null ? bootstrap.roomBays.Length : 0;
            var assigned = new RaidRoomType?[bayCount];
            for (int i = 0; i < bayCount; i++) assigned[i] = null;
            if (roll.primarySpot >= 0 && roll.primarySpot < bayCount) assigned[roll.primarySpot] = RaidRoomType.PrimaryVault;
            MarkSpots(assigned, roll.secondarySpots, RaidRoomType.SecondaryVault);
            MarkSpots(assigned, roll.armorySpots, RaidRoomType.Armory);
            MarkSpots(assigned, roll.motorPoolSpots, RaidRoomType.MotorPool);
            MarkSpots(assigned, roll.sideRoomSpots, RaidRoomType.SideRoom);

            List<int> traderSpots = RaidActions.TraderStallRooms(roll.sideRoomSpots, mapDef != null ? mapDef.traderStalls : 0);
            traderStallCount = traderSpots.Count;

            rooms = new RaidRoomRuntime[bayCount];
            for (int i = 0; i < bayCount; i++)
            {
                Transform bay = bootstrap.roomBays[i];
                for (int c = 0; c < bay.childCount; c++) bay.GetChild(c).gameObject.SetActive(false);

                var room = new RaidRoomRuntime { index = i, bay = bay, zoneName = ZoneName(i) };
                if (assigned[i].HasValue)
                {
                    RaidRoomType type = assigned[i].Value;
                    room.hasType = true;
                    room.type = type;
                    Transform skin = bay.Find("Skin_" + type.ToString());
                    if (skin != null)
                    {
                        skin.gameObject.SetActive(true);
                        room.skin = skin;
                        room.doorInner = skin.Find("Door Inner");
                        room.doorOuter = skin.Find("Door Outer");
                        room.lootNode = skin.Find("Loot Node");
                        float innerX = RoomCentreX - RoomDepth(type) * 0.5f;
                        room.innerDoorPos = skin.TransformPoint(new Vector3(innerX, 0f, 0f));
                        room.containerPos = skin.TransformPoint(new Vector3(RoomCentreX, 0f, 0f));
                    }

                    switch (type)
                    {
                        case RaidRoomType.PrimaryVault:
                        case RaidRoomType.SecondaryVault:
                            room.opened = false;
                            room.containerActive = false;
                            if (room.lootNode != null) room.lootNode.gameObject.SetActive(false);
                            room.loot = null; // rolled when the door opens
                            break;
                        case RaidRoomType.Armory:
                            room.opened = false;
                            room.containerActive = room.lootNode != null;
                            room.loot = RaidLootRoller.RollArmory(rng);
                            break;
                        case RaidRoomType.MotorPool:
                            room.opened = false;
                            room.containerActive = room.lootNode != null;
                            room.loot = RaidLootRoller.RollMotorPool(rng);
                            break;
                        default:
                            room.opened = true; // side rooms have open doorways
                            if (traderSpots.Contains(i))
                            {
                                // Goblin Town trait: 2 side rooms are trader stalls (T33).
                                room.traderStall = true;
                                room.containerActive = false;
                                room.loot = null;
                                if (room.lootNode != null) room.lootNode.gameObject.SetActive(false);
                                room.stall = new TraderStall();
                                room.stallPos = room.skin != null
                                    ? room.skin.TransformPoint(new Vector3(37.4f, 0f, 0f))
                                    : room.containerPos;
                                BuildTraderStall(room);
                            }
                            else
                            {
                                room.containerActive = room.lootNode != null;
                                room.loot = RaidLootRoller.RollSideRoom(rng);
                            }
                            break;
                    }
                }
                rooms[i] = room;
            }
        }

        static void MarkSpots(RaidRoomType?[] assigned, List<int> list, RaidRoomType type)
        {
            if (list == null) return;
            for (int i = 0; i < list.Count; i++)
            {
                int s = list[i];
                if (s >= 0 && s < assigned.Length) assigned[s] = type;
            }
        }

        void RollExfilPads()
        {
            padTypes = new ExfilType[3];
            if (bootstrap.exfilPads == null || bootstrap.exfilPads.Length < 3)
            {
                padTypes[0] = ExfilType.Standard;
                padTypes[1] = ExfilType.Quiet;
                padTypes[2] = ExfilType.Hot;
                return;
            }
            CachePadMaterials();
            var pads = new List<MapSpot>();
            for (int i = 0; i < 3; i++)
            {
                Vector3 p = bootstrap.exfilPads[i].position;
                padPositions[i] = p;
                pads.Add(new MapSpot(i, p.x, p.z));
            }
            int[] map = RaidPadRules.RollPadTypes(pads, spots, roll);
            padTypes[map[0]] = ExfilType.Standard;
            padTypes[map[1]] = ExfilType.Quiet;
            padTypes[map[2]] = ExfilType.Hot;
            for (int i = 0; i < 3; i++) SkinPad(i, padTypes[i]);
        }

        // Pad colours follow the rolled types: Standard amber, Quiet teal, Hot orange.
        // The scene builds three pads in fixed colours (Exfil_Standard, Exfil_Quiet, Exfil_Hot);
        // keep one pad + lamp material per type, then re-skin each pad to its rolled type.
        void CachePadMaterials()
        {
            for (int i = 0; i < 3; i++)
            {
                Transform p = bootstrap.exfilPads[i];
                if (p == null) continue;
                ExfilType built = ExfilType.Standard;
                if (p.name.EndsWith("Quiet", StringComparison.Ordinal)) built = ExfilType.Quiet;
                else if (p.name.EndsWith("Hot", StringComparison.Ordinal)) built = ExfilType.Hot;
                Transform padChild = p.Find("Pad");
                Renderer padRenderer = padChild != null ? padChild.GetComponent<Renderer>() : null;
                if (padRenderer != null && padRenderer.sharedMaterial != null) padMats[(int)built] = padRenderer.sharedMaterial;
                Transform lampChild = p.Find("Sign Lamp");
                if (lampChild == null) lampChild = p.Find("Pad Mark 0");
                Renderer lampRenderer = lampChild != null ? lampChild.GetComponent<Renderer>() : null;
                if (lampRenderer != null && lampRenderer.sharedMaterial != null) lampMats[(int)built] = lampRenderer.sharedMaterial;
            }
            for (int t = 0; t < 3; t++)
            {
                Color colour = PadColour((ExfilType)t);
                if (padMats[t] == null) padMats[t] = MakeSurface(Dim(colour, 0.45f), Dim(colour, 0.45f));
                if (lampMats[t] == null) lampMats[t] = MakeSurface(colour, colour);
            }
        }

        void SkinPad(int i, ExfilType type)
        {
            Transform p = bootstrap.exfilPads[i];
            if (p == null) return;
            p.name = "Exfil_" + type;
            Material padMat = padMats[(int)type];
            Material lampMat = lampMats[(int)type];
            for (int c = 0; c < p.childCount; c++)
            {
                Transform child = p.GetChild(c);
                if (child == null) continue;
                Renderer r = child.GetComponent<Renderer>();
                if (r == null) continue;
                if (child.name == "Pad") r.sharedMaterial = padMat;
                else if (child.name == "Sign Lamp" || child.name.StartsWith("Pad Mark", StringComparison.Ordinal)) r.sharedMaterial = lampMat;
            }
        }

        static Color PadColour(ExfilType type)
        {
            switch (type)
            {
                case ExfilType.Standard: return SablePalette.SignalAmber;
                case ExfilType.Quiet: return SablePalette.SignalTeal;
                default: return SablePalette.SignalOrange;
            }
        }

        static Color Dim(Color c, float k)
        {
            return new Color(c.r * k, c.g * k, c.b * k, c.a);
        }

        static Material MakeSurface(Color colour, Color emission)
        {
            Shader shader = Shader.Find("Sable/Surface");
            if (shader == null) shader = Shader.Find("Standard");
            var mat = new Material(shader);
            mat.name = "RaidExfilPadRuntime";
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", colour);
            if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", emission);
            return mat;
        }

        // ----- Briefing -----

        string BuildBriefingText()
        {
            var sb = new StringBuilder();
            if (mapDef != null)
            {
                sb.AppendLine(mapDef.name);
                string trait = RaidMaps.TraitLine(mapDef, 0);
                if (trait.Length > 0) sb.AppendLine(trait);
            }
            int arm = roll.armorySpots.Count;
            int secondary = roll.secondarySpots.Count;
            int pools = roll.motorPoolSpots.Count;
            int sides = roll.sideRoomSpots.Count;
            sb.AppendLine("1 primary vault");
            sb.AppendLine(secondary + (secondary == 1 ? " secondary vault" : " secondary vaults"));
            sb.AppendLine(arm + (arm == 1 ? " armory" : " armories"));
            sb.AppendLine(pools + (pools == 1 ? " motor pool" : " motor pools"));
            sb.AppendLine(sides + (sides == 1 ? " side room" : " side rooms"));
            sb.AppendLine();
            sb.Append("Clock 18:00. Fuel is spent. Unused cards come back on exfil. Death or 18:00 loses the haul.");
            return sb.ToString();
        }

        void OnContinueBriefing()
        {
            briefingOpen = false;
            if (hud != null) hud.HideBriefing();
        }

        // ----- Frame loop -----

        void Update()
        {
            if (ended || briefingOpen) return;
            double dt = Time.deltaTime;
            clock.Tick(dt);
            alarm.Tick(dt);

            if (Input.GetKeyDown(KeyCode.M)) ToggleMap();
            if (Input.GetKeyDown(KeyCode.G) && openContainer == null && !TraderOpen) DropLastItem();

            string prompt = "";
            double holdFraction = 0;
            string holdLabel = null;

            if (TraderOpen)
            {
                prompt = "Trader stall open";
            }
            else if (openContainer != null)
            {
                prompt = "Container open";
            }
            else
            {
                UpdateRooms(ref prompt, ref holdFraction, ref holdLabel);
                if (openContainer == null && prompt.Length == 0) UpdateCrates(ref prompt);
                if (openContainer == null) UpdateExfil(dt, ref prompt, ref holdFraction, ref holdLabel);
            }

            if (hud != null)
            {
                hud.SetPrompt(prompt);
                hud.SetHold(holdFraction, holdLabel);
            }
            if (clock.Ended) Finish(false, "Timer ran out");
            UpdateHud();
        }

        void UpdateHud()
        {
            if (hud == null) return;
            hud.SetClock(clock.TimeLeft);
            hud.SetHp(PlayerHp, PlayerMaxHp);
            hud.SetBag(inventory.bag.used, inventory.bag.capacity);
            hud.SetScrap(inventory.scrap);
            hud.SetSpeed(DefaultSpeed * inventory.SpeedMultiplier);
            hud.SetWeapon(weaponDef != null ? weaponDef.name : "",
                weapon != null && weapon.state != null ? weapon.state.magazine : 0,
                weapon != null && weapon.state != null ? weapon.state.reserveMags : 0);
            hud.SetExfilStatus(BuildExfilStatus());
            if (mapVisible) hud.SetMap(true, BuildMapText());
        }

        // ----- Loadout at raid start (Step 14) -----

        /// <summary>Put the picked personal weapon in the player's hand, with the fitted attachment and the start reserve.</summary>
        void SetupWeaponInHand(RaidStartState start)
        {
            weaponDef = null;
            weapon = null;
            if (start == null || !start.HasWeapon) return;
            PersonalWeaponDef def = PersonalWeapons.Get(start.weaponKey);
            if (def == null) return;
            weaponDef = WithAttachment(def, GearCatalog.Find(start.attachmentKey));
            if (player == null) return;
            weapon = player.GetComponent<RaidWeapon>();
            if (weapon == null) weapon = player.gameObject.AddComponent<RaidWeapon>();
            weapon.Setup(weaponDef);
            if (weapon.state != null) weapon.state.reserveMags = start.reserveMags;
        }

        /// <summary>Copy of the weapon with the fitted attachment: Scope range bonus and Grip fire rate bonus.</summary>
        static PersonalWeaponDef WithAttachment(PersonalWeaponDef d, GearDef attachment)
        {
            if (d == null || attachment == null || attachment.slot != GearSlot.Attachment) return d;
            if (attachment.rangeBonus <= 0 && attachment.fireRateBonus <= 0) return d;
            return new PersonalWeaponDef
            {
                key = d.key, name = d.name, tier = d.tier, damage = d.damage, pellets = d.pellets,
                rate = attachment.fireRateBonus > 0 ? d.rate * (1.0 + attachment.fireRateBonus) : d.rate,
                range = attachment.rangeBonus > 0 ? d.range * (1.0 + attachment.rangeBonus) : d.range,
                magazine = d.magazine, spreadDeg = d.spreadDeg, melee = d.melee, chargeSeconds = d.chargeSeconds,
                projectileSpeed = d.projectileSpeed, unlimitedAmmo = d.unlimitedAmmo, note = d.note,
            };
        }

        Vector3 PlayerPos => player != null ? player.position : Vector3.zero;

        static float DistanceXZ(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        void UpdateRooms(ref string prompt, ref double holdFraction, ref string holdLabel)
        {
            RaidRoomRuntime nearDoor = null;
            float bestDoor = float.MaxValue;
            RaidRoomRuntime nearBox = null;
            float bestBox = float.MaxValue;
            RaidRoomRuntime nearTrader = null;
            float bestTrader = float.MaxValue;
            Vector3 pos = PlayerPos;

            for (int i = 0; i < rooms.Length; i++)
            {
                RaidRoomRuntime room = rooms[i];
                if (room == null || !room.hasType) continue;
                if (!room.opened)
                {
                    float d = DistanceXZ(pos, room.innerDoorPos);
                    if (d <= (float)RaidActions.DoorReachMeters && d < bestDoor) { bestDoor = d; nearDoor = room; }
                }
                if (room.containerActive)
                {
                    float d = DistanceXZ(pos, room.containerPos);
                    if (d <= (float)RaidActions.ContainerReachMeters && d < bestBox) { bestBox = d; nearBox = room; }
                }
                if (room.traderStall)
                {
                    float d = DistanceXZ(pos, room.stallPos);
                    if (d <= (float)RaidActions.ContainerReachMeters && d < bestTrader) { bestTrader = d; nearTrader = room; }
                }
            }

            for (int i = 0; i < rooms.Length; i++)
            {
                RaidRoomRuntime room = rooms[i];
                if (room == null) continue;
                if (room != nearDoor && room.openHold.IsActive) room.openHold.Reset();
            }

            if (nearDoor != null)
            {
                prompt = RaidActions.DoorPrompt(nearDoor.type, inventory);
                bool canOpen = RaidActions.DoorPinged(nearDoor.type, inventory);
                if (canOpen)
                {
                    if (!nearDoor.openHold.IsActive) nearDoor.openHold.Begin(RaidRules.RoomHoldSeconds(nearDoor.type));
                    bool holding = Input.GetKey(KeyCode.F);
                    bool done = nearDoor.openHold.Tick(Time.deltaTime, holding);
                    holdFraction = nearDoor.openHold.Fraction;
                    holdLabel = "OPENING " + RaidActions.RoomLabel(nearDoor.type) + " " + (nearDoor.openHold.progress).ToString("0.0") + " s";
                    if (done) OpenRoom(nearDoor);
                }
                return;
            }

            if (nearTrader != null)
            {
                prompt = "Press F to trade at the trader stall (" + nearTrader.zoneName + ")";
                if (Input.GetKeyDown(KeyCode.F)) OpenTrader(nearTrader);
                return;
            }

            if (nearBox != null)
            {
                prompt = "Press F to open container: " + RaidActions.RoomLabel(nearBox.type) + " (" + nearBox.zoneName + ")";
                if (Input.GetKeyDown(KeyCode.F)) OpenRoomContainer(nearBox);
            }
        }

        void OpenRoom(RaidRoomRuntime room)
        {
            if (room == null || room.opened || !room.hasType) return;
            RaidRoomType type = room.type;
            if (!RaidRules.IsOpenRoom(type))
            {
                if (!RaidRules.TryCardForRoom(type, out CardType card)) return;
                if (!inventory.UseCard(card))
                {
                    if (hud != null) hud.SetMessage("Need " + RaidActions.CardLabel(card));
                    return;
                }
            }
            room.opened = true;
            room.openHold.Reset();
            if (room.doorInner != null) room.doorInner.gameObject.SetActive(false);
            if (room.doorOuter != null) room.doorOuter.gameObject.SetActive(false);

            if (type == RaidRoomType.PrimaryVault)
            {
                bool fired = alarm.Open(type);
                if (fired && hud != null)
                {
                    hud.ShowBanner("ALARM: Primary vault opened — " + room.zoneName, (float)RaidRules.AlarmBannerSeconds);
                    hud.SetMessage("Hot exfil is open. Primary vault loot spawned.", 4f);
                }
                if (room.lootNode != null) room.lootNode.gameObject.SetActive(true);
                room.containerActive = room.lootNode != null;
                room.loot = RaidLootRoller.RollPrimary(rng);
            }
            else if (type == RaidRoomType.SecondaryVault)
            {
                if (room.lootNode != null) room.lootNode.gameObject.SetActive(true);
                room.containerActive = room.lootNode != null;
                if (room.loot == null) room.loot = RaidLootRoller.RollSecondary(rng);
                if (hud != null) hud.SetMessage("Secondary vault open.", 3f);
            }
            else
            {
                if (room.loot == null) room.loot = RaidLootRoller.RollRoom(type, rng);
                if (hud != null) hud.SetMessage(RaidActions.RoomLabel(type) + " open.", 3f);
            }
            Debug.Log("[RaidMission] opened " + type + " at " + room.zoneName + " alarm=" + alarm.fired);
        }

        // ----- Containers (rooms and loose crates) -----

        void OpenRoomContainer(RaidRoomRuntime room)
        {
            if (room == null || room.loot == null) return;
            openContainer = new OpenContainer
            {
                title = RaidActions.RoomLabel(room.type) + " // " + room.zoneName,
                loot = room.loot,
            };
            ShowContainer();
        }

        void ShowContainer()
        {
            OpenContainer box = openContainer;
            if (hud == null || box == null || box.loot == null) return;
            var labels = new List<string>();
            for (int i = 0; i < box.loot.items.Count; i++)
            {
                CarriedItem item = box.loot.items[i];
                labels.Add(item.label + "  [" + item.slots + "]");
            }
            if (labels.Count == 0) labels.Add("(empty)");
            hud.ShowContainer(box.title, labels, box.loot.scrap,
                index =>
                {
                    if (openContainer != box) return;
                    TryTake(box, index);
                    if (openContainer == box) ShowContainer();
                },
                () =>
                {
                    if (openContainer != box) return;
                    TakeScrap(box);
                    if (openContainer == box) ShowContainer();
                },
                () =>
                {
                    if (openContainer != box) return;
                    CloseContainer();
                });
        }

        bool TryTake(OpenContainer box, int itemIndex)
        {
            if (box == null || box.loot == null || itemIndex < 0 || itemIndex >= box.loot.items.Count) return false;
            CarriedItem item = box.loot.items[itemIndex];
            if (!inventory.TryAdd(item, out string message))
            {
                if (hud != null) hud.SetMessage(message);
                return false;
            }
            box.loot.items.RemoveAt(itemIndex);
            if (hud != null) hud.SetMessage("Took " + item.label);
            if (IsLootEmpty(box.loot)) CloseContainer();
            return true;
        }

        void TakeScrap(OpenContainer box)
        {
            if (box == null || box.loot == null) return;
            if (box.loot.scrap <= 0) return;
            inventory.scrap += box.loot.scrap;
            if (hud != null) hud.SetMessage("Took " + box.loot.scrap + " scrap");
            box.loot.scrap = 0;
            if (IsLootEmpty(box.loot)) CloseContainer();
        }

        static bool IsLootEmpty(LootContents loot)
        {
            return loot != null && loot.scrap <= 0 && (loot.items == null || loot.items.Count == 0);
        }

        void CloseContainer()
        {
            OpenContainer box = openContainer;
            openContainer = null;
            if (hud != null) hud.HideContainer();
            if (box == null || box.crate == null) return;
            RaidCrateRuntime crate = box.crate;
            if (!IsLootEmpty(crate.loot)) return;
            crate.opened = true;
            if (crate.box != null) crate.box.gameObject.SetActive(false);
        }

        // ----- Loose crates (10 per map, section 4.2) -----

        void LoadCrates()
        {
            var list = new List<RaidCrateRuntime>();
            GameObject root = GameObject.Find("LooseCrates");
            if (root != null)
            {
                for (int i = 0; i < root.transform.childCount; i++)
                {
                    Transform t = root.transform.GetChild(i);
                    if (t != null) list.Add(new RaidCrateRuntime { box = t });
                }
            }
            int expected = mapDef != null ? mapDef.looseCrates : RaidLootRules.LooseCratesPerMap;
            if (list.Count != expected)
                Debug.LogWarning("[RaidMission] loose crates in scene: " + list.Count + ", expected " + expected);
            crates = list.ToArray();
        }

        void UpdateCrates(ref string prompt)
        {
            Vector3 pos = PlayerPos;
            RaidCrateRuntime near = null;
            float best = (float)RaidActions.ContainerReachMeters;
            for (int i = 0; i < crates.Length; i++)
            {
                RaidCrateRuntime crate = crates[i];
                if (crate == null || crate.opened || crate.box == null) continue;
                float d = DistanceXZ(pos, crate.box.position);
                if (d <= best) { best = d; near = crate; }
            }
            if (near == null) return;
            prompt = "Press F to open loose crate";
            if (Input.GetKeyDown(KeyCode.F)) OpenCrate(near);
        }

        void OpenCrate(RaidCrateRuntime crate)
        {
            if (crate == null || crate.opened) return;
            if (crate.loot == null) crate.loot = RaidLootRoller.RollCrate(rng);
            openContainer = new OpenContainer { title = "Loose Crate", loot = crate.loot, crate = crate };
            ShowContainer();
        }

        // ----- Trader stall (Goblin Town trait, T33) -----

        bool TraderOpen => traderUi != null && traderUi.gameObject.activeSelf;

        void BuildTraderStall(RaidRoomRuntime room)
        {
            // Counter box, keeper box and sign (design doc section 4.2), inside the side-room skin.
            Transform skin = room.skin;
            if (skin == null) return;
            Material baseMat = room.lootNode != null ? room.lootNode.GetComponent<Renderer>().sharedMaterial : null;
            if (baseMat == null) return;
            WorldBuild.Box(skin, "Trader Counter", new Vector3(37.6f, 0.55f, 0f), new Vector3(0.9f, 1.1f, 3.2f), 0f,
                TintMaterial(baseMat, SablePalette.Rust, SablePalette.HazardGlow), Layers.Wall);
            WorldBuild.Box(skin, "Trader Keeper", new Vector3(38.7f, 0.9f, 0f), new Vector3(0.6f, 1.8f, 0.6f), 0f,
                TintMaterial(baseMat, SablePalette.SignalTeal, SablePalette.TealGlow), Layers.Wall);
            WorldBuild.Box(skin, "Trader Sign", new Vector3(37.55f, 2.45f, 0f), new Vector3(0.1f, 0.55f, 2.6f), 0f,
                TintMaterial(baseMat, SablePalette.SignalAmber, SablePalette.SignalAmber), Layers.Debris);
            var textGo = new GameObject("Trader Sign Text");
            textGo.transform.SetParent(skin, false);
            textGo.transform.localPosition = new Vector3(37.48f, 2.45f, 0f);
            // TextMesh reads from its -Z side: point +Z out from the map centre so the player
            // at the inner door reads the sign.
            textGo.transform.rotation = skin.rotation * Quaternion.LookRotation(Vector3.right, Vector3.up);
            var text = textGo.AddComponent<TextMesh>();
            text.text = "TRADER";
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 64;
            text.characterSize = 0.08f;
            text.color = SablePalette.SignalAmber;
            Font font = null;
            try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
            catch (Exception) { font = null; }
            if (font != null)
            {
                text.font = font;
                MeshRenderer meshRenderer = textGo.GetComponent<MeshRenderer>();
                if (meshRenderer != null) meshRenderer.sharedMaterial = font.material;
            }
            else textGo.SetActive(false);
        }

        static Material TintMaterial(Material source, Color colour, Color emission)
        {
            var mat = new Material(source);
            mat.name = source.name + "_Tint";
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", colour);
            if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", emission);
            return mat;
        }

        void OpenTrader(RaidRoomRuntime room)
        {
            if (room == null || room.stall == null) return;
            if (traderUi == null)
            {
                var go = new GameObject("Trader UI");
                traderUi = go.AddComponent<TraderUI>();
                traderUi.onChanged = OnTraderChanged;
            }
            traderRoom = room;
            traderBridge = new RaidTraderBridge(inventory);
            traderUi.stall = room.stall;
            traderUi.haul = traderBridge.Haul;
            traderUi.bag = inventory.bag;
            traderUi.gameObject.SetActive(true);
            traderUi.Refresh();
            if (hud != null) hud.SetMessage("Trader stall open. Carried scrap only.", 3f);
        }

        void OnTraderChanged()
        {
            if (traderBridge == null) return;
            traderBridge.AfterBuy(traderRoom != null ? traderRoom.stall : null);
            UpdateHud();
        }

        void DropLastItem()
        {
            if (inventory.items.Count == 0) return;
            int last = inventory.items.Count - 1;
            string label = inventory.items[last].label;
            if (inventory.Drop(last) && hud != null) hud.SetMessage("Dropped " + label);
        }

        // ----- Exfil -----

        void UpdateExfil(double dt, ref string prompt, ref double holdFraction, ref string holdLabel)
        {
            int pad = NearPad();
            bool inside = false;
            bool open = false;
            ExfilType type = ExfilType.Standard;

            if (pad >= 0)
            {
                type = padTypes[pad];
                open = RaidMaps.ExfilOpen(mapDef, type, clock.time, alarm.fired, 0);
                inside = true;
                if (open)
                {
                    if (!channel.active || channel.type != type)
                    {
                        channel.Start(type);
                        if (type == ExfilType.Hot && hud != null) hud.SetMessage("Hot exfil ping sent (10 s).", 3f);
                    }
                    prompt = "Hold in the " + type + " exfil zone (" + (int)RaidRules.ChannelSeconds(type) + " s)";
                }
                else
                {
                    if (channel.active) channel.Stop();
                    prompt = type == ExfilType.Hot && !alarm.fired && clock.time < RaidRules.HotOpenSeconds
                        ? "Hot exfil LOCKED (opens 12:00 or when the primary vault opens)"
                        : "Exfil CLOSED";
                }
            }
            else if (channel.active)
            {
                channel.Stop();
            }

            if (!channel.active) return;

            bool hit = damageReset;
            damageReset = false;
            bool complete = channel.Tick(dt, inside, hit, open);
            holdFraction = Math.Min(1.0, channel.progress / RaidRules.ChannelSeconds(channel.type));
            holdLabel = "EXFIL " + channel.progress.ToString("0.0") + " / " + (int)RaidRules.ChannelSeconds(channel.type) + " s";
            if (complete) Finish(true, "Exfil complete");
        }

        int NearPad()
        {
            if (bootstrap.exfilPads == null || bootstrap.exfilPads.Length < 3) return -1;
            Vector3 pos = PlayerPos;
            int best = -1;
            float bestDist = (float)RaidActions.ExfilZoneMeters;
            for (int i = 0; i < 3; i++)
            {
                float d = DistanceXZ(pos, padPositions[i]);
                if (d <= bestDist) { bestDist = d; best = i; }
            }
            return best;
        }

        /// <summary>Hook for enemies (T22): a hit resets the exfil hold.</summary>
        public void NotifyPlayerDamaged()
        {
            damageReset = true;
        }

        /// <summary>Hook for enemies (T22): death ends the raid and loses the haul.</summary>
        public void NotifyPlayerDied()
        {
            Finish(false, "Pilot down");
        }

        string ShortStatus(ExfilType type)
        {
            if (clock == null || alarm == null) return "-";
            switch (type)
            {
                case ExfilType.Standard:
                    {
                        double openAt = RaidMaps.StandardOpenTime(mapDef);
                        if (clock.time < openAt) return "CLOSED " + RaidHud.ClockLabel(openAt);
                        return clock.time < RaidMaps.StandardCloseTime(mapDef) ? "OPEN" : "CLOSED";
                    }
                case ExfilType.Quiet:
                    return RaidMaps.ExfilOpen(mapDef, ExfilType.Quiet, clock.time, alarm.fired, 0) ? "OPEN" : "CLOSED";
                default:
                    return RaidMaps.ExfilOpen(mapDef, ExfilType.Hot, clock.time, alarm.fired, 0) ? "OPEN" : "LOCKED 12:00";
            }
        }

        string BuildExfilStatus()
        {
            return "EXFIL  S:" + ShortStatus(ExfilType.Standard)
                + "  Q:" + ShortStatus(ExfilType.Quiet)
                + "  H:" + ShortStatus(ExfilType.Hot);
        }

        // ----- Map overlay -----

        void ToggleMap()
        {
            mapVisible = !mapVisible;
            if (hud != null) hud.SetMap(mapVisible, BuildMapText());
        }

        string BuildMapText()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Bag " + inventory.bag.used + "/" + inventory.bag.capacity + "   Scrap " + inventory.scrap + "   Speed " + (DefaultSpeed * inventory.SpeedMultiplier).ToString("0.0"));
            sb.AppendLine();
            sb.AppendLine("DOOR PINGS (carried cards)");
            bool any = false;
            for (int i = 0; i < rooms.Length; i++)
            {
                RaidRoomRuntime room = rooms[i];
                if (room == null || !room.hasType || room.opened) continue;
                if (!RaidActions.DoorPinged(room.type, inventory)) continue;
                sb.AppendLine("  " + room.zoneName + " - " + RaidActions.RoomLabel(room.type));
                any = true;
            }
            if (!any) sb.AppendLine("  none");
            sb.AppendLine();

            sb.AppendLine("SIDE ROOMS NEAR (20 m)");
            bool near = false;
            Vector3 pos = PlayerPos;
            for (int i = 0; i < rooms.Length; i++)
            {
                RaidRoomRuntime room = rooms[i];
                if (room == null || !room.hasType || room.type != RaidRoomType.SideRoom) continue;
                if (!RaidActions.SideRoomRevealed(DistanceXZ(pos, room.containerPos))) continue;
                string note = room.traderStall ? " (trader)" : (room.loot != null && room.loot.scrap <= 0 && (room.loot.items == null || room.loot.items.Count == 0) ? " (looted)" : "");
                sb.AppendLine("  " + room.zoneName + note);
                near = true;
            }
            if (!near) sb.AppendLine("  none");
            sb.AppendLine();

            sb.AppendLine("EXFILS");
            sb.AppendLine("  Standard: " + ShortStatus(ExfilType.Standard));
            sb.AppendLine("  Quiet: " + ShortStatus(ExfilType.Quiet));
            sb.AppendLine("  Hot: " + ShortStatus(ExfilType.Hot));
            return sb.ToString();
        }

        // ----- Finish -----

        void Finish(bool exfil, string reason)
        {
            if (ended) return;
            ended = true;
            exfiltrated = exfil;
            openContainer = null;
            if (hud != null) hud.HideContainer();
            if (traderUi != null) traderUi.Close();

            SaveData save = LoadSave();
            string detail;
            if (exfil)
            {
                Haul haul = RaidBringIn.BuildHaul(inventory);
                int count = inventory.items.Count;
                detail = "Haul saved. Items " + count + ", scrap " + haul.scrap + ", cards " + haul.cards.Count + ".";
                RaidBringIn.CommitExfil(save, inventory);
            }
            else
            {
                RaidBringIn.CommitLoss(save, inventory);
                detail = "Haul lost (" + reason + "). The stash is not touched.";
            }
            WriteSave(save);

            ResultTitle = exfil ? "EXFIL COMPLETE" : "RAID LOST";
            int parts = save.stash != null && save.stash.parts != null ? save.stash.parts.Count : 0;
            ResultBody = detail + "\n\nScrap " + save.scrap + "   Fuel " + save.fuelCells + "   Stash parts " + parts;
            Debug.Log("[RaidMission] " + ResultTitle + ": " + detail);
            if (hud != null)
            {
                hud.SetPrompt("");
                hud.SetHold(0, null);
                hud.ShowResult(ResultTitle, ResultBody, BackToGarage);
            }
        }

        void BackToGarage()
        {
            SableUi.LoadScene(MainMenuUI.GarageSceneName);
        }

        // ----- Save file (save.json, saveVersion 1) -----

        static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

        static SaveData LoadSave()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    SaveData data = SaveRules.Parse(File.ReadAllText(SavePath));
                    if (data != null) return data;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[RaidMission] save read failed: " + e.Message);
            }
            return SaveRules.NewGame();
        }

        static void WriteSave(SaveData save)
        {
            try
            {
                File.WriteAllText(SavePath, SaveRules.Create(save, DateTime.UtcNow.ToString("o")));
            }
            catch (Exception e)
            {
                Debug.LogError("[RaidMission] save write failed: " + e.Message);
            }
        }
    }
}
