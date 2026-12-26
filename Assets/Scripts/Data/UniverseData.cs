// Loaders for the Breachline design data in Assets/StreamingAssets/data.
// The JSON files are the data source in this repo (T01, Dec 25, 2026).
// Raid files (raid-config.json, raid-map.json, raid-loot.json) get typed loaders in RaidData.cs (T03).
// Editor and desktop use Load(). WebGL cannot read StreamingAssets with File.ReadAllText:
// use LoadRoutine() there.

using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace Breachline.Data
{
    // ----- Shared value types -----

    [Serializable]
    public class PosXZ
    {
        public float x;
        public float z;
    }

    [Serializable]
    public class KeyValue
    {
        public string key;
        public string value;
    }

    [Serializable]
    public class KeyInt
    {
        public string key;
        public int value;
    }

    [Serializable]
    public class KeyStrings
    {
        public string key;
        public string[] value;
    }

    [Serializable]
    public class KeyPos
    {
        public string key;
        public PosXZ value;
    }

    // ----- town.json -----

    [Serializable]
    public class RectDef
    {
        public float x, y, w, h;
    }

    [Serializable]
    public class MapPanelDef
    {
        public float x, y, w, h, r;
    }

    [Serializable]
    public class DistrictDef
    {
        public string id, name, sub;
        public RectDef rect;
        public bool small;
    }

    [Serializable]
    public class MapPoint
    {
        public float x, y;
    }

    [Serializable]
    public class StreetDef
    {
        public string text;
        public float x, y;
        public string align;
        public float rotate;
    }

    [Serializable]
    public class GateDef
    {
        public string id, name, place;
        public string[] link;
        public MapPoint pos, badge;
        public string kind;
        public float period, window, first;
        public string keyItem, ward, hazard, hazardZone;
        // Crew gates only (B11, B12).
        public int anchors;     // 3 anchors, one from each zone.
        public string to;       // B12: "crossing" (All three <-> The Crossing).
        public string unlock;   // B12: "story".
    }

    [Serializable]
    public class ZoneNoteDef
    {
        public string foundry, undercroft;
    }

    [Serializable]
    public class ZoneNoteEntry
    {
        public string key;
        public ZoneNoteDef value;
    }

    [Serializable]
    public class TownFile
    {
        public DistrictDef[] districts;
        public MapPanelDef mapPanel;
        public string[] roadPaths;
        public string bayPath;
        public string[] bayEdgePaths;
        public string riverPath;
        public string[] riverEdgePaths;
        public string[] waterMarks;
        public MapPoint[] bayPoly;
        public RectDef bridge;
        public MapPoint shopPos, startPos;
        public StreetDef[] streets;
        public GateDef[] gates;
        public ZoneNoteEntry[] zoneNotes;
    }

    // ----- world.json -----

    [Serializable]
    public class HingeSizeDef
    {
        public float w, h, d;
    }

    [Serializable]
    public class BridgeWorldDef
    {
        public float x1, x2, z1, z2, y;
    }

    [Serializable]
    public class RoadStripDef
    {
        public float x1, z1, x2, z2, w;
    }

    [Serializable]
    public class RoadRingDef
    {
        public float cx, cz, rx, rz, w;
    }

    [Serializable]
    public class KeyPickupDef
    {
        public string id, name, zone, source, color;
        public float x, z;
    }

    [Serializable]
    public class BuildingDef
    {
        public float x, z, w, d, h;
        public string district, kind;
    }

    [Serializable]
    public class TreeDef
    {
        public float x, z, s;
    }

    [Serializable]
    public class WorldFile
    {
        public float scale, cx, cy;
        public KeyPos[] landmarks;
        public PosXZ spawn;
        public PosXZ hingeFront;
        public HingeSizeDef hingeSize;
        public PosXZ hingeStaffDoor, hingeStand;
        public KeyPos[] gatePos;
        public BridgeWorldDef bridgeWorld;
        public RoadStripDef[] roadStrips;
        public RoadRingDef[] roadRings;
        public PosXZ[] waterBay, waterRiver;
        public KeyPickupDef[] keyPickups;
        public BuildingDef[] buildings;
        public TreeDef[] trees;
    }

    // ----- lab.json -----

    [Serializable]
    public class LocalPos
    {
        public float lx, lz;
    }

    [Serializable]
    public class CaperJobDef
    {
        public string zone, place, action, where, color;
        public float x, z;
        public int applause;
    }

    [Serializable]
    public class CaperDef
    {
        public string id, title, story, tagline, markerTag, doneLine, rewardLine;
        public int planApplause, finishApplause, charges;
        public CaperJobDef[] jobs;
    }

    [Serializable]
    public class BackDoorDef
    {
        public string id, tag, place;
        public float x, z;
    }

    [Serializable]
    public class LockSocketDef
    {
        public string zone, item, label, color;
    }

    [Serializable]
    public class LabFile
    {
        public string[] dialMarks;
        public KeyValue[] roomNames;
        public PosXZ mapOrigin, theatreOrigin, roomStart;
        public LocalPos roomDoor, roomDoorInside;
        public KeyPos[] roomOrigin;
        public int applauseMax;
        public string[] applauseTitles;
        public int jarCap, vatCharges, vatMinutes, suspicionMax;
        public string[] suspicionTitles;
        public int charityCost;
        public CaperDef[] capers;
        public BackDoorDef[] backDoors;
        public int lockWindowSeconds, lockCooldownMinutes;
        public LockSocketDef[] lockSockets;
        public string lockPlaque;
    }

    // ----- shops.json -----

    [Serializable]
    public class ItemDef
    {
        public string id, zone, name, kind, desc;
        public int price, rank;
    }

    [Serializable]
    public class ShopDef
    {
        public string zone, name, keeper, front, look, voice, unit;
    }

    [Serializable]
    public class ShopsFile
    {
        public ShopDef[] shops;
        public ItemDef[] items;
        public KeyValue[] kindLabel;
        public string[] kindOrder;
        public KeyValue[] keyKinds, wardKinds;
        public int tonicBatch, tonicBatchCost, tonicPrice, tonicHumAt;
        public int exchangeAmount;
        public float exchangeFee;
        public int sellResourcePrice, keyRechargePrice, hintPrice;
        public KeyValue[] keyCopyForGate;
    }

    // ----- jobs.json -----

    [Serializable]
    public class JobDef
    {
        public string id, zone, kind, gateId, gateName, title, desc;
        public int day, reward;
    }

    [Serializable]
    public class JobsFile
    {
        public KeyValue[] kindLabel;
        public KeyInt[] reward;
        public int rank2Jobs, rank3Jobs;
        public KeyValue[] rankTitles;
        public KeyStrings[] hints;
        public JobDef[] jobs;
    }

    // ----- palettes.json -----

    [Serializable]
    public class PaletteIconsDef
    {
        public string bridgeFill, bridgeStroke, bridgeDash;
        public string vaultFill, vaultStroke;
        public string towerRing, towerRingStroke, towerFill, towerStroke, towerWindow, towerTopFill;
        public string foundryFill, foundryStroke, foundryTop;
        public string glassFill, glassStroke, glassTree, glassTrunk;
        public string dockFill, dockStroke;
        public string harborBeam, harborTower, harborStroke, harborLamp;
        public string[] market, marketStroke;
        public string marketInner;
    }

    [Serializable]
    public class ZonePaletteDef
    {
        public string id, title, subtitle;
        public string pageBg, panelBg, panelBorder;
        public string waterFill, waterEdge, waterMark;
        public float waterMarkAlpha;
        public string bayText, riverText;
        public string[] districtFills;
        public string districtStroke, undercroftStroke, undercroftText;
        public string roadCasing, roadFill;
        public bool roadGlow;
        public string streetText, labelText, subText, landmarkText, halo, accent, accent2;
        public string timedFill, timedStroke, gateText, shopFill, shopText, compassFill, compassStroke;
        public bool rain, fixedNight;
        public PaletteIconsDef icons;
    }

    [Serializable]
    public class PalettesFile
    {
        public ZonePaletteDef[] palettes;
    }

    // ----- pinball.json -----

    [Serializable]
    public class FlipperDef
    {
        public string id;
        public float x, z, angle;
        public int side;
    }

    [Serializable]
    public class BumperDef
    {
        public string id, kind, color, label;
        public float x, z, r;
        public int score, xp;
    }

    [Serializable]
    public class QuestDef
    {
        public string id, title;
        public int goal, xp;
        public bool repeatable;
    }

    [Serializable]
    public class UpgradeDef
    {
        public string id, title, desc;
        public int cost;
    }

    [Serializable]
    public class PinballFile
    {
        public int balls;
        public float radius, gravity, friction, bounce, flipperImpulse, plungerSpeed;
        public float stuckSpeed, stuckSeconds, nudgeImpulse, nudgeRisk;
        public float fieldRx, fieldRz, summitHeight, backZ, frontZ;
        public PosXZ spawn;
        public FlipperDef[] flippers;
        public BumperDef[] bumpers;
        public QuestDef[] quests;
        public UpgradeDef[] upgrades;
    }

    // ----- camp.json -----

    [Serializable]
    public class CampKitDef
    {
        public string id, name, blurb;
        public int footHp;
        public float footSpeedBonus;
        public int bagSmallBonus;
    }

    [Serializable]
    public class CampGoalDef
    {
        public string id, name, blurb;
    }

    [Serializable]
    public class GarageCostDef
    {
        public int heavy, rare, fuel;
    }

    [Serializable]
    public class StashDef
    {
        public int common, rare, heavy, fuel, mecha;
    }

    [Serializable]
    public class StashLabelDef
    {
        public string key, label;
    }

    [Serializable]
    public class CampFile
    {
        public CampKitDef[] kits;
        public CampGoalDef[] goals;
        public GarageCostDef garageCost;
        public StashDef starterStash;
        public StashLabelDef[] stashLabel;
    }

    // ----- net.json -----

    [Serializable]
    public class NetModeDef
    {
        public string id, name, blurb;
        public int maxHumans;
        public bool isPrivate;
    }

    [Serializable]
    public class NetLocationDef
    {
        public string id, name, server, scene, blurb;
        public string[] modes;
    }

    [Serializable]
    public class NetDef
    {
        public string prefix;
        public int codeLen;
        public string codeChars;
        public string[] publicSlots;
        public int syncMs, snapshotMs, maxName;
    }

    [Serializable]
    public class FriendlyFireDef
    {
        public bool insideTeam, betweenTeams, solo;
    }

    [Serializable]
    public class NetFile
    {
        public NetModeDef[] modes;
        public NetLocationDef[] locations;
        public NetDef net;
        public int teamSize, maxHumans;
        public FriendlyFireDef friendlyFire;
    }

    /// <summary>All world data loaded once from StreamingAssets/data.</summary>
    public static class UniverseData
    {
        public static TownFile Town { get; private set; }
        public static WorldFile World { get; private set; }
        public static LabFile Lab { get; private set; }
        public static ShopsFile Shops { get; private set; }
        public static JobsFile Jobs { get; private set; }
        public static PalettesFile Palettes { get; private set; }
        public static PinballFile Pinball { get; private set; }
        public static CampFile Camp { get; private set; }
        public static NetFile Net { get; private set; }
        public static bool Loaded { get; private set; }

        public static string DefaultDir
        {
            get
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                return Application.streamingAssetsPath + "/data";
#else
                return Path.Combine(Application.dataPath, "StreamingAssets", "data");
#endif
            }
        }

        /// <summary>Read all files with File.ReadAllText. Works in the Editor and desktop builds.</summary>
        public static void Load(string dir = null)
        {
            dir = dir ?? DefaultDir;
            Town = Read<TownFile>(dir, "town.json");
            World = Read<WorldFile>(dir, "world.json");
            Lab = Read<LabFile>(dir, "lab.json");
            Shops = Read<ShopsFile>(dir, "shops.json");
            Jobs = Read<JobsFile>(dir, "jobs.json");
            Palettes = Read<PalettesFile>(dir, "palettes.json");
            Pinball = Read<PinballFile>(dir, "pinball.json");
            Camp = Read<CampFile>(dir, "camp.json");
            Net = Read<NetFile>(dir, "net.json");
            Validate();
            Loaded = true;
        }

        /// <summary>Read all files with UnityWebRequest. Use this in a WebGL build.</summary>
        public static IEnumerator LoadRoutine(string dir = null)
        {
            dir = dir ?? DefaultDir;
            Loaded = false;
            yield return ReadRoutine<TownFile>(dir, "town.json", v => Town = v);
            yield return ReadRoutine<WorldFile>(dir, "world.json", v => World = v);
            yield return ReadRoutine<LabFile>(dir, "lab.json", v => Lab = v);
            yield return ReadRoutine<ShopsFile>(dir, "shops.json", v => Shops = v);
            yield return ReadRoutine<JobsFile>(dir, "jobs.json", v => Jobs = v);
            yield return ReadRoutine<PalettesFile>(dir, "palettes.json", v => Palettes = v);
            yield return ReadRoutine<PinballFile>(dir, "pinball.json", v => Pinball = v);
            yield return ReadRoutine<CampFile>(dir, "camp.json", v => Camp = v);
            yield return ReadRoutine<NetFile>(dir, "net.json", v => Net = v);
            Validate();
            Loaded = true;
        }

        public static void EnsureLoaded()
        {
            if (!Loaded) Load();
        }

        private static T Read<T>(string dir, string name)
        {
            var text = File.ReadAllText(Path.Combine(dir, name));
            return JsonUtility.FromJson<T>(text);
        }

        private static IEnumerator ReadRoutine<T>(string dir, string name, Action<T> set)
        {
            string path = dir.Contains("://") ? dir.TrimEnd('/') + "/" + name : Path.Combine(dir, name);
            string url = path.Contains("://") ? path : new Uri(Path.GetFullPath(path)).AbsoluteUri;
            using (var req = UnityWebRequest.Get(url))
            {
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success)
                    throw new Exception("cannot read " + name + ": " + req.error);
                var value = JsonUtility.FromJson<T>(req.downloadHandler.text);
                if (value == null) throw new Exception(name + " is empty or malformed");
                set(value);
            }
        }

        private static void Validate()
        {
            if (Town?.districts == null) throw new Exception("town.json is empty or malformed");
            if (World?.buildings == null) throw new Exception("world.json is empty or malformed");
            if (Lab?.capers == null) throw new Exception("lab.json is empty or malformed");
            if (Shops?.items == null) throw new Exception("shops.json is empty or malformed");
            if (Jobs?.jobs == null) throw new Exception("jobs.json is empty or malformed");
            if (Palettes?.palettes == null) throw new Exception("palettes.json is empty or malformed");
            if (Pinball?.bumpers == null) throw new Exception("pinball.json is empty or malformed");
            if (Camp?.kits == null) throw new Exception("camp.json is empty or malformed");
            if (Net?.modes == null) throw new Exception("net.json is empty or malformed");
        }

        public static KeyValue Find(KeyValue[] list, string key)
        {
            if (list == null) return null;
            foreach (var kv in list) if (kv.key == key) return kv;
            return null;
        }

        public static string Value(KeyValue[] list, string key, string fallback = "")
        {
            var kv = Find(list, key);
            return kv != null ? kv.value : fallback;
        }

        public static DistrictDef District(string id)
        {
            if (Town?.districts == null) return null;
            foreach (var d in Town.districts) if (d.id == id) return d;
            return null;
        }

        public static ItemDef Item(string id)
        {
            if (Shops?.items == null) return null;
            foreach (var i in Shops.items) if (i.id == id) return i;
            return null;
        }

        public static ZonePaletteDef Palette(string zone)
        {
            if (Palettes?.palettes == null) return null;
            foreach (var p in Palettes.palettes) if (p.id == zone) return p;
            return null;
        }

        public static GateDef Gate(string id)
        {
            if (Town?.gates == null) return null;
            foreach (var g in Town.gates) if (g.id == id) return g;
            return null;
        }

        public static PosXZ GatePos(string id)
        {
            if (World?.gatePos == null) return null;
            foreach (var p in World.gatePos) if (p.key == id) return p.value;
            return null;
        }

        public static PosXZ Landmark(string key)
        {
            if (World?.landmarks == null) return null;
            foreach (var l in World.landmarks) if (l.key == key) return l.value;
            return null;
        }
    }
}
