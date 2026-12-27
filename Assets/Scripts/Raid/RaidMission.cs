// Raid mission loop for the Mecha Depot map (T21).
// Rolls the room list at raid start, shows the briefing, runs the 18:00 clock, doors and cards,
// the primary vault alarm, loot containers, the 8-slot bag, exfil channels, and the save result.
// Scene links come from RaidBootstrap (T20). This script installs itself when the Raid scene has a
// RaidBootstrap and no RaidMission, so no scene file edit is needed.
// Input: hold F to open a door, press F at a container to open the loot panel, G drops the last
// item, M toggles the map overlay. Movement on foot is T10.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Breachline.Data;
using Breachline.Rules;
using Breachline.UI;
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

        public RaidInventory Inventory => inventory;
        public RaidClock Clock => clock;
        public RaidAlarm Alarm => alarm;
        public MissionRoll Roll => roll;
        public RaidRoomRuntime[] Rooms => rooms;
        public bool Ended => ended;
        public bool Exfiltrated => exfiltrated;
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
        RaidRoomRuntime containerRoom;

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

            spots = LoadSpots();
            int useSeed = seed != 0 ? seed : (int)(DateTime.UtcNow.Ticks & 0x3FFFFFFF);
            rng = new Rng(useSeed);

            SaveData save = LoadSave();
            inventory = new RaidInventory();
            if (chargeEntryOnLoad)
            {
                if (!GarageRules.TryEnterRaid(save))
                    Debug.LogWarning("[RaidMission] save has no fuel cell; the raid starts without entry cost");
            }
            if (autoBringCardsOnStart) RaidBringIn.AutoBringCards(save, inventory);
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
            RollExfilPads();

            briefingOpen = true;
            BriefingText = BuildBriefingText();
            if (hud != null)
            {
                hud.SetClock(RaidRules.RaidSeconds);
                hud.SetBag(0, inventory.bag.capacity);
                hud.SetScrap(0);
                hud.SetSpeed(DefaultSpeed);
                hud.SetExfilStatus(BuildExfilStatus());
                hud.ShowBriefing(BriefingText, OnContinueBriefing);
            }
            Debug.Log("[RaidMission] roll seed=" + useSeed + " primary=" + roll.primarySpot
                + " secondary=" + roll.secondarySpots.Count + " armories=" + roll.armorySpots.Count
                + " motorPools=" + roll.motorPoolSpots.Count + " sideRooms=" + roll.sideRoomSpots.Count);
        }

        // ----- Setup -----

        List<MapSpot> LoadSpots()
        {
            var list = new List<MapSpot>();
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
                            room.containerActive = room.lootNode != null;
                            room.loot = RaidLootRoller.RollSideRoom(rng);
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
        }

        // ----- Briefing -----

        string BuildBriefingText()
        {
            var sb = new StringBuilder();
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
            if (Input.GetKeyDown(KeyCode.G) && containerRoom == null) DropLastItem();

            string prompt = "";
            double holdFraction = 0;
            string holdLabel = null;

            if (containerRoom != null)
            {
                prompt = "Container open";
            }
            else
            {
                UpdateRooms(ref prompt, ref holdFraction, ref holdLabel);
                if (containerRoom == null) UpdateExfil(dt, ref prompt, ref holdFraction, ref holdLabel);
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
            hud.SetBag(inventory.bag.used, inventory.bag.capacity);
            hud.SetScrap(inventory.scrap);
            hud.SetSpeed(DefaultSpeed * inventory.SpeedMultiplier);
            hud.SetExfilStatus(BuildExfilStatus());
            if (mapVisible) hud.SetMap(true, BuildMapText());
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

            if (nearBox != null)
            {
                prompt = "Press F to open container: " + RaidActions.RoomLabel(nearBox.type) + " (" + nearBox.zoneName + ")";
                if (Input.GetKeyDown(KeyCode.F)) OpenContainer(nearBox);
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

        // ----- Container -----

        void OpenContainer(RaidRoomRuntime room)
        {
            if (room == null || room.loot == null) return;
            containerRoom = room;
            ShowContainer(room);
        }

        void ShowContainer(RaidRoomRuntime room)
        {
            if (hud == null || room == null || room.loot == null) return;
            var labels = new List<string>();
            for (int i = 0; i < room.loot.items.Count; i++)
            {
                CarriedItem item = room.loot.items[i];
                labels.Add(item.label + "  [" + item.slots + "]");
            }
            if (labels.Count == 0) labels.Add("(empty)");
            hud.ShowContainer(RaidActions.RoomLabel(room.type) + " // " + room.zoneName, labels, room.loot.scrap,
                index =>
                {
                    if (containerRoom != room) return;
                    TryTake(room, index);
                    if (containerRoom == room) ShowContainer(room);
                },
                () =>
                {
                    if (containerRoom != room) return;
                    TakeScrap(room);
                    ShowContainer(room);
                },
                () =>
                {
                    containerRoom = null;
                    if (hud != null) hud.HideContainer();
                });
        }

        bool TryTake(RaidRoomRuntime room, int itemIndex)
        {
            if (room == null || room.loot == null || itemIndex < 0 || itemIndex >= room.loot.items.Count) return false;
            CarriedItem item = room.loot.items[itemIndex];
            if (!inventory.TryAdd(item, out string message))
            {
                if (hud != null) hud.SetMessage(message);
                return false;
            }
            room.loot.items.RemoveAt(itemIndex);
            if (hud != null) hud.SetMessage("Took " + item.label);
            return true;
        }

        void TakeScrap(RaidRoomRuntime room)
        {
            if (room == null || room.loot == null) return;
            if (room.loot.scrap <= 0) return;
            inventory.scrap += room.loot.scrap;
            if (hud != null) hud.SetMessage("Took " + room.loot.scrap + " scrap");
            room.loot.scrap = 0;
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
                open = RaidRules.ExfilOpen(type, clock.time, alarm.fired);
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
                    if (clock.time < RaidRules.StandardOpenSeconds) return "CLOSED 03:00";
                    return clock.time < RaidRules.StandardCloseSeconds ? "OPEN" : "CLOSED";
                case ExfilType.Quiet:
                    return "OPEN";
                default:
                    return RaidRules.ExfilOpen(ExfilType.Hot, clock.time, alarm.fired) ? "OPEN" : "LOCKED 12:00";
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
                sb.AppendLine("  " + room.zoneName + (room.loot != null && room.loot.scrap <= 0 && (room.loot.items == null || room.loot.items.Count == 0) ? " (looted)" : ""));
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
            containerRoom = null;
            if (hud != null) hud.HideContainer();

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
