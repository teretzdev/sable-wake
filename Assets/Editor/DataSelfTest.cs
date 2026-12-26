// Headless check for the design data in Assets/StreamingAssets/data (T01).
// Run: NODE_OPTIONS= unity run . -- -nographics \
//        -executeMethod Breachline.EditorTools.DataSelfTest.Run -logFile Temp/data-selftest.log
// Prints DATA ALL PASS and exits 0 when every check passes. Exits 1 on a failure.

using System;
using System.IO;
using Breachline.Data;
using UnityEditor;
using UnityEngine;

namespace Breachline.EditorTools
{
    // Small shapes for raid-config.json, raid-map.json and raid-loot.json.
    // T03 adds the full RaidData.cs loader; these checks only read counts and key values.

    [Serializable]
    public class RaidPropsCheck
    {
        public int humansPerSession, teamsPerSession, teamSize;
        public int raidSecondsFirstTest, heavyExitOpensAtSeconds, stormClosesHeavyExitBeforeEndSeconds;
        public int pickupSeconds, startOldMechaSeconds, boardMechaSeconds, callSmallExitSeconds, callHeavyExitSeconds;
        public int bagSmallOnFoot, bagHeavyInMecha, mapSizeMeters;
        public int commonLootBoxes, rareLootBoxes, heavyLootSpots, fuelCells, oldMechas;
        public int enemyAi, enemyAiActiveAtOnce, smallExits, heavyExits, spawnPointsFoot, spawnPointsMecha;
    }

    [Serializable]
    public class RaidAiCheck
    {
        public int maxTotal, maxActive, footHp, mechaHp;
    }

    [Serializable]
    public class RaidPosCheck
    {
        public float x, z;
    }

    [Serializable]
    public class RaidOldMechaCheck
    {
        public float x, z, rot;
    }

    [Serializable]
    public class RaidConfigCheck
    {
        public RaidPropsCheck props;
        public RaidAiCheck ai;
        public RaidOldMechaCheck oldMecha;
        public RaidPosCheck reactor;
    }

    [Serializable]
    public class RaidWallCheck { public float x1, z1, x2, z2, h; public string tone; }
    [Serializable] public class RaidDoorCheck { public float x, z, width; public string along, tone; }
    [Serializable] public class RaidGateCheck { public float x, z, width; public string along; }
    [Serializable] public class RaidVentCheck { public float x, z1, z2; }
    [Serializable] public class RaidCoverCheck { public string kind; public float x, z, rot, w, d, h; }
    [Serializable] public class RaidRectCheck { public float x1, z1, x2, z2; }
    [Serializable] public class RaidZoneCheck { public string id, name; public RaidRectCheck[] rects; }
    [Serializable] public class RaidExitCheck { public string id, kind, name; public float x, z; }
    [Serializable] public class RaidSpawnCheck { public string id, zone; public float x, z; }

    [Serializable]
    public class RaidMapCheck
    {
        public RaidWallCheck[] walls;
        public RaidDoorCheck[] doors;
        public RaidGateCheck[] gates;
        public RaidVentCheck[] vents;
        public RaidCoverCheck[] cover;
        public RaidZoneCheck[] zones;
        public RaidExitCheck[] exits;
        public RaidSpawnCheck[] spawnsFoot, spawnsMecha;
    }

    [Serializable] public class RaidLootCheck { public string id, kind; public float x, z; }
    [Serializable] public class RaidLootMetaCheck { public string kind, name, bag; }

    [Serializable]
    public class RaidLootFileCheck
    {
        public RaidLootCheck[] loot;
        public RaidLootMetaCheck[] meta;
        public RaidSpawnCheck[] enemySpawns;
    }

    public static class DataSelfTest
    {
        static int failed;

        static void Check(string name, bool cond, string extra = "")
        {
            if (cond) Debug.Log("PASS " + name + (extra.Length > 0 ? " " + extra : ""));
            else { failed++; Debug.LogError("FAIL " + name + (extra.Length > 0 ? " " + extra : "")); }
        }

        static bool Near(float a, float b) => Mathf.Abs(a - b) < 0.001f;

        static int CountKind(GateDef[] gates, string kind)
        {
            int n = 0;
            foreach (var g in gates) if (g.kind == kind) n++;
            return n;
        }

        static T ReadRaid<T>(string name)
        {
            return JsonUtility.FromJson<T>(File.ReadAllText(Path.Combine(UniverseData.DefaultDir, name)));
        }

        public static void Run()
        {
            failed = 0;
            try
            {
                UniverseData.Load();
                var town = UniverseData.Town;
                var world = UniverseData.World;
                var lab = UniverseData.Lab;
                var shops = UniverseData.Shops;
                var jobs = UniverseData.Jobs;
                var palettes = UniverseData.Palettes;
                var pinball = UniverseData.Pinball;
                var camp = UniverseData.Camp;
                var net = UniverseData.Net;

                Debug.Log("[DataSelfTest] town: districts=" + town.districts.Length + " gates=" + town.gates.Length + " streets=" + town.streets.Length + " roads=" + town.roadPaths.Length);
                Debug.Log("[DataSelfTest] world: buildings=" + world.buildings.Length + " trees=" + world.trees.Length + " landmarks=" + world.landmarks.Length + " gatePos=" + world.gatePos.Length + " keyPickups=" + world.keyPickups.Length + " roadStrips=" + world.roadStrips.Length);
                Debug.Log("[DataSelfTest] lab: capers=" + lab.capers.Length + " backDoors=" + lab.backDoors.Length + " lockSockets=" + lab.lockSockets.Length + " dialMarks=" + lab.dialMarks.Length);
                Debug.Log("[DataSelfTest] shops: shops=" + shops.shops.Length + " items=" + shops.items.Length + " kindLabel=" + shops.kindLabel.Length);
                Debug.Log("[DataSelfTest] jobs: jobs=" + jobs.jobs.Length + " hints=" + jobs.hints.Length + " rankTitles=" + jobs.rankTitles.Length);
                Debug.Log("[DataSelfTest] palettes: palettes=" + palettes.palettes.Length + " districtFills=" + palettes.palettes[0].districtFills.Length);
                Debug.Log("[DataSelfTest] pinball: flippers=" + pinball.flippers.Length + " bumpers=" + pinball.bumpers.Length + " quests=" + pinball.quests.Length + " upgrades=" + pinball.upgrades.Length);
                Debug.Log("[DataSelfTest] camp: kits=" + camp.kits.Length + " goals=" + camp.goals.Length + " stashLabel=" + camp.stashLabel.Length);
                Debug.Log("[DataSelfTest] net: modes=" + net.modes.Length + " locations=" + net.locations.Length + " teamSize=" + net.teamSize + " maxHumans=" + net.maxHumans);

                // ----- Town and breaches (planning/03) -----
                Check("town 8 districts", town.districts.Length == 8);
                Check("town 12 gates B01..B12 in order", gateIdsOk(town.gates));
                Check("town gate kinds 4 timed, 3 keyed, 3 unstable, 2 crew",
                    CountKind(town.gates, "timed") == 4 && CountKind(town.gates, "keyed") == 3
                    && CountKind(town.gates, "unstable") == 3 && CountKind(town.gates, "crew") == 2);

                var b01 = UniverseData.Gate("B01");
                var b03 = UniverseData.Gate("B03");
                var b04 = UniverseData.Gate("B04");
                var b10 = UniverseData.Gate("B10");
                Check("timed gates: B01 12/1.5/0, B03 20/2/6, B04 30/1/12, B10 15/0.75/9",
                    b01 != null && Near(b01.period, 12f) && Near(b01.window, 1.5f) && Near(b01.first, 0f)
                    && b03 != null && Near(b03.period, 20f) && Near(b03.window, 2f) && Near(b03.first, 6f)
                    && b04 != null && Near(b04.period, 30f) && Near(b04.window, 1f) && Near(b04.first, 12f)
                    && b10 != null && Near(b10.period, 15f) && Near(b10.window, 0.75f) && Near(b10.first, 9f));

                var b02 = UniverseData.Gate("B02");
                var b05 = UniverseData.Gate("B05");
                var b06 = UniverseData.Gate("B06");
                Check("keyed gates: B02 keycard, B05 cipher, B06 rune",
                    b02 != null && b02.keyItem == "keycard" && b05 != null && b05.keyItem == "cipher"
                    && b06 != null && b06.keyItem == "rune");

                var b07 = UniverseData.Gate("B07");
                var b08 = UniverseData.Gate("B08");
                var b09 = UniverseData.Gate("B09");
                Check("unstable gates: B07 thermal-coat, B08 rune-ward, B09 filter-mask",
                    b07 != null && b07.ward == "thermal-coat" && b08 != null && b08.ward == "rune-ward"
                    && b09 != null && b09.ward == "filter-mask");
                Check("unstable gates carry hazard and hazard zone",
                    b07 != null && b07.hazard == "cold static" && b07.hazardZone == "scifi"
                    && b08 != null && b08.hazard == "rune heat" && b08.hazardZone == "fantasy"
                    && b09 != null && b09.hazard == "glass dust" && b09.hazardZone == "modern");

                var b11 = UniverseData.Gate("B11");
                var b12 = UniverseData.Gate("B12");
                Check("B11 crew, 3 anchors, M<->S, open 3 min",
                    b11 != null && b11.kind == "crew" && b11.anchors == 3 && Near(b11.window, 3f)
                    && b11.link != null && b11.link.Length == 2);
                Check("B12 crew, all three to Crossing, story unlock, 6 min, any ward",
                    b12 != null && b12.kind == "crew" && b12.anchors == 3 && Near(b12.window, 6f)
                    && b12.to == "crossing" && b12.unlock == "story" && b12.ward == "any"
                    && b12.link != null && b12.link.Length == 3);

                bool linksOk = true;
                foreach (var g in town.gates)
                {
                    if (g.link == null || g.link.Length == 0) { linksOk = false; continue; }
                    foreach (var z in g.link)
                        if (z != "modern" && z != "scifi" && z != "fantasy") linksOk = false;
                }
                Check("all gate links use modern / scifi / fantasy", linksOk);

                Check("town 3 zone notes", town.zoneNotes.Length == 3);
                Check("town bay polygon", town.bayPoly.Length > 10);
                Check("town 10 streets, 10 road paths", town.streets.Length == 10 && town.roadPaths.Length == 10);

                // ----- World (planning/03, 10) -----
                Check("world has buildings", world.buildings.Length > 50, "n=" + world.buildings.Length);
                Check("world 20 trees", world.trees.Length == 20);
                bool landmarkKeysOk = world.landmarks.Length == 8;
                foreach (var want in new[] { "bridge", "vault", "tower", "glasshouse", "market", "shop", "docks", "harbor" })
                {
                    bool found = false;
                    foreach (var l in world.landmarks) if (l.key == want && l.value != null) found = true;
                    if (!found) landmarkKeysOk = false;
                }
                Check("world 8 landmarks with coords", landmarkKeysOk);
                var tower = UniverseData.Landmark("tower");
                Check("landmark tower coords parse", tower != null && Near(tower.x, -15.5f) && Near(tower.z, -22.6f),
                    tower == null ? "null" : "(" + tower.x + ", " + tower.z + ")");

                bool gatePosOk = world.gatePos.Length == 12;
                foreach (var g in town.gates)
                {
                    var p = UniverseData.GatePos(g.id);
                    if (p == null) { gatePosOk = false; continue; }
                    float wx = (g.pos.x - world.cx) * world.scale;
                    float wz = (g.pos.y - world.cy) * world.scale;
                    if (Mathf.Abs(wx - p.x) > 0.15f || Mathf.Abs(wz - p.z) > 0.15f) gatePosOk = false;
                }
                Check("world 12 gate positions match the town map", gatePosOk);

                bool keyZonesOk = world.keyPickups.Length == 3;
                foreach (var want in new[] { "modern", "scifi", "fantasy" })
                {
                    bool found = false;
                    foreach (var k in world.keyPickups) if (k.zone == want) found = true;
                    if (!found) keyZonesOk = false;
                }
                Check("world 3 key pickups, one per zone", keyZonesOk);
                Check("world 8 road strips, 2 road rings", world.roadStrips.Length == 8 && world.roadRings.Length == 2);
                Check("world hinge front", Near(world.hingeFront.x, 18.5f) && Near(world.hingeFront.z, -9.8f),
                    "(" + world.hingeFront.x + ", " + world.hingeFront.z + ")");

                // ----- Lab (planning/13) -----
                Check("lab 2 capers with 3 jobs each", lab.capers.Length == 2 && lab.capers[0].jobs.Length == 3 && lab.capers[1].jobs.Length == 3);
                Check("lab 8 back doors", lab.backDoors.Length == 8);
                Check("lab 3 lock sockets", lab.lockSockets.Length == 3);
                Check("lab 7 suspicion titles, 5 dial marks, 6 applause titles",
                    lab.suspicionTitles.Length == 7 && lab.dialMarks.Length == 5 && lab.applauseTitles.Length == 6);
                Check("lab lock window 30 s, cooldown 2 min", lab.lockWindowSeconds == 30 && lab.lockCooldownMinutes == 2);
                Check("lab room origins parse", lab.roomOrigin.Length == 2 && lab.roomOrigin[0].value != null
                    && Near(lab.roomOrigin[0].value.x, 60f) && Near(lab.roomOrigin[0].value.z, -230f));

                // ----- Shops and items (planning/04) -----
                Check("shops 3 shops", shops.shops.Length == 3);
                Check("shops 24 items", shops.items.Length == 24, "n=" + shops.items.Length);
                Check("shops 3 key kinds + 3 ward kinds", shops.keyKinds.Length == 3 && shops.wardKinds.Length == 3);
                Check("shops exchange 1:1 with 10% fee, 50 at a time", shops.exchangeAmount == 50 && Near(shops.exchangeFee, 0.1f));

                // ----- Jobs (planning/04) -----
                Check("jobs 18 (3 zones x 2 days x 3)", jobs.jobs.Length == 18, "n=" + jobs.jobs.Length);
                Check("jobs 3 hints per zone", jobs.hints.Length == 3 && jobs.hints[0].value.Length == 3);
                Check("jobs ranks: rank 2 at 3 jobs, rank 3 at 8 jobs", jobs.rank2Jobs == 3 && jobs.rank3Jobs == 8);

                // ----- Palettes (planning/10) -----
                Check("palettes 3 zones, 8 district fills each", palettes.palettes.Length == 3
                    && palettes.palettes[0].districtFills.Length == 8 && palettes.palettes[1].districtFills.Length == 8
                    && palettes.palettes[2].districtFills.Length == 8);
                Check("palette modern pageBg", UniverseData.Palette("modern").pageBg == "#fbf8f1");
                Check("palette icons market 3", palettes.palettes[0].icons.market.Length == 3);

                // ----- Pinball -----
                Check("pinball 2 flippers, 8 bumpers, 4 quests, 4 upgrades",
                    pinball.flippers.Length == 2 && pinball.bumpers.Length == 8 && pinball.quests.Length == 4 && pinball.upgrades.Length == 4);
                Check("pinball 3 balls, field 20 x 28", pinball.balls == 3 && Near(pinball.fieldRx, 20f) && Near(pinball.fieldRz, 28f));

                // ----- Camp and net (planning/23, 27, 29) -----
                Check("camp 3 kits, 3 goals, 5 stash labels",
                    camp.kits.Length == 3 && camp.goals.Length == 3 && camp.stashLabel.Length == 5);
                Check("camp garage cost 2/2/1 and starter stash 1 mecha",
                    camp.garageCost.heavy == 2 && camp.garageCost.rare == 2 && camp.garageCost.fuel == 1
                    && camp.starterStash.mecha == 1 && camp.kits[0].id == "scout" && Near(camp.kits[1].footSpeedBonus, -0.5f));
                Check("net 3 modes, 3 locations, 2 teams of 3, 6 humans",
                    net.modes.Length == 3 && net.locations.Length == 3 && net.teamSize == 3 && net.maxHumans == 6);
                Check("net friendly fire defaults: off inside, on between, off solo",
                    !net.friendlyFire.insideTeam && net.friendlyFire.betweenTeams && !net.friendlyFire.solo);
                Check("net room code prefix and 6 public slots",
                    net.net.prefix == "blw-" && net.net.codeLen == 4 && net.net.publicSlots.Length == 6);

                // ----- Raid files (counts from planning/23, 27, 29) -----
                var cfg = ReadRaid<RaidConfigCheck>("raid-config.json");
                var map = ReadRaid<RaidMapCheck>("raid-map.json");
                var loot = ReadRaid<RaidLootFileCheck>("raid-loot.json");

                Check("raid config: 5:00 clock, 120 m map, 24 AI / 12 active",
                    cfg.props.raidSecondsFirstTest == 300 && cfg.props.mapSizeMeters == 120
                    && cfg.props.enemyAi == 24 && cfg.props.enemyAiActiveAtOnce == 12
                    && cfg.ai.maxTotal == 24 && cfg.ai.maxActive == 12);
                Check("raid config: 60/12/8/3 loot, 1 old mecha, 2 small + 1 heavy exit",
                    cfg.props.commonLootBoxes == 60 && cfg.props.rareLootBoxes == 12 && cfg.props.heavyLootSpots == 8
                    && cfg.props.fuelCells == 3 && cfg.props.oldMechas == 1 && cfg.props.smallExits == 2
                    && cfg.props.heavyExits == 1 && cfg.props.spawnPointsFoot == 6 && cfg.props.spawnPointsMecha == 2);
                Check("raid config: hold times 1/2/30/10/25 s and bags 10/4",
                    cfg.props.pickupSeconds == 1 && cfg.props.boardMechaSeconds == 2 && cfg.props.startOldMechaSeconds == 30
                    && cfg.props.callSmallExitSeconds == 10 && cfg.props.callHeavyExitSeconds == 25
                    && cfg.props.bagSmallOnFoot == 10 && cfg.props.bagHeavyInMecha == 4);
                Check("raid config: heavy exit opens at 2:00, storm closes it 60 s before end",
                    cfg.props.heavyExitOpensAtSeconds == 120 && cfg.props.stormClosesHeavyExitBeforeEndSeconds == 60);
                Check("raid config: two teams of 3, 6 humans per session",
                    cfg.props.humansPerSession == 6 && cfg.props.teamsPerSession == 2 && cfg.props.teamSize == 3);
                Check("raid config: old mecha (29, -22), reactor (27, 23)",
                    Near(cfg.oldMecha.x, 29f) && Near(cfg.oldMecha.z, -22f) && Near(cfg.reactor.x, 27f) && Near(cfg.reactor.z, 23f));

                Check("raid map: 30 walls, 2 doors, 7 gates, 1 vent, 61 cover, 7 zones",
                    map.walls.Length == 30 && map.doors.Length == 2 && map.gates.Length == 7
                    && map.vents.Length == 1 && map.cover.Length == 61 && map.zones.Length == 7);
                int smallExits = 0, heavyExits = 0;
                foreach (var e in map.exits)
                {
                    if (e.kind == "small") smallExits++;
                    else if (e.kind == "heavy") heavyExits++;
                }
                Check("raid map: 2 small + 1 heavy exit, 6 foot + 2 mecha spawns",
                    map.exits.Length == 3 && smallExits == 2 && heavyExits == 1
                    && map.spawnsFoot.Length == 6 && map.spawnsMecha.Length == 2);

                int cCommon = 0, cRare = 0, cHeavy = 0, cFuel = 0;
                foreach (var l in loot.loot)
                {
                    if (l.kind == "common") cCommon++;
                    else if (l.kind == "rare") cRare++;
                    else if (l.kind == "heavy") cHeavy++;
                    else if (l.kind == "fuel") cFuel++;
                }
                Check("raid loot: 83 spots (60 common, 12 rare, 8 heavy, 3 fuel)",
                    loot.loot.Length == 83 && cCommon == 60 && cRare == 12 && cHeavy == 8 && cFuel == 3);
                Check("raid loot: 4 meta kinds, 24 enemy spawns",
                    loot.meta.Length == 4 && loot.enemySpawns.Length == 24);

                // ----- Lookup helpers -----
                Check("lookup helpers",
                    UniverseData.District("docklands") != null && UniverseData.Item("medkit") != null
                    && UniverseData.Palette("modern") != null && UniverseData.Value(shops.kindLabel, "stabilizer") == "Stabilizer"
                    && UniverseData.Gate("B12").kind == "crew" && UniverseData.GatePos("B04") != null);
            }
            catch (Exception e)
            {
                failed++;
                Debug.LogError("FAIL exception: " + e);
            }
            Debug.Log(failed == 0 ? "DATA ALL PASS" : failed + " DATA FAILED");
            EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        static bool gateIdsOk(GateDef[] gates)
        {
            if (gates == null || gates.Length != 12) return false;
            for (int i = 0; i < gates.Length; i++)
                if (gates[i].id != "B" + (i + 1).ToString("00")) return false;
            return true;
        }
    }
}
