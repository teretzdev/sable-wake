// Loaders for the Sable-Wake design data in Assets/StreamingAssets/data (T01).
// The JSON files are the data source in this repo. The plain C# rules in Assets/Scripts/Rules are the
// gameplay twin; DataSelfTest checks that the JSON tables and the rules agree.
// Editor and desktop use Load(). WebGL cannot read StreamingAssets with File.ReadAllText:
// use LoadRoutine() there.

using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace Breachline.Data
{
    // ----- parts.json -----

    [Serializable]
    public class SlotDef
    {
        public string key, name, stat;
    }

    [Serializable]
    public class TierDef
    {
        public string key, name;
        public int rating, health, energy, speed, punch;
        public double weaponMultiplier;
    }

    [Serializable]
    public class PartEntry
    {
        public string id, name, slot, tier, weapon; // slot "weapon" holds a mech weapon family part
        public int rating;
    }

    [Serializable]
    public class ChampionChassisDef
    {
        public string id, name, slot, tier;
        public int rating, health;
    }

    [Serializable]
    public class BenchCostDef
    {
        public string tier;
        public int scrap;
        public bool needsBlueprint;
    }

    [Serializable]
    public class PartsFile
    {
        public SlotDef[] slots;
        public TierDef[] tiers;
        public PartEntry[] parts;
        public ChampionChassisDef championChassis;
        public BenchCostDef[] benchCosts;
    }

    // ----- weapons.json -----

    [Serializable]
    public class MechWeaponDef
    {
        public string key, name;
        public double damage;
        public int pellets;
        public double rate, range;
        public int heatPerShot;
        public double splashRadius;
    }

    [Serializable]
    public class WeaponsFile
    {
        public MechWeaponDef[] mechWeapons;
        public string[] phaseAFamilies;
    }

    // ----- leagues.json -----

    [Serializable]
    public class LeagueDataDef
    {
        public string key, name;
        public int minRating, prizeMin, prizeMax, wager, repairCost;
        public double blueprintChance;
        public string blueprintTier, prizeTierMin, prizeTierMax;
        public bool championChassis;
    }

    [Serializable]
    public class LeaguesFile
    {
        public LeagueDataDef[] leagues;
        public int prizePartKinds;
    }

    // ----- junkyard.json -----

    [Serializable]
    public class JunkyardOutcomeDef
    {
        public double chance;
        public string kind; // "scrap", "part", "fuelCell", "repairKit"
        public int scrapMin, scrapMax, fuelCells, repairKits;
        public string partTier;
    }

    [Serializable]
    public class JunkyardTableDef
    {
        public string kind, name, sections;
        public JunkyardOutcomeDef[] outcomes;
    }

    [Serializable]
    public class JunkyardFile
    {
        public JunkyardTableDef[] tables;
    }

    // ----- loot-tables.json (Phase B tables from Raid.md section 2) -----

    [Serializable]
    public class LootEntryDef
    {
        public string id;
        public double chance;    // weight out of 100
        public double rareShare; // blueprint entries only: Rare share, 0..1
    }

    [Serializable]
    public class LootVaultDef
    {
        public string id, name;
        public int topRolls, bonusRolls, fillRolls, scrapMin, scrapMax;
        public LootEntryDef[] top, bonus, main, fill;
    }

    [Serializable]
    public class ArmoryPlaceholderDef
    {
        public int scrapMin, scrapMax;
        public string[] items;
    }

    [Serializable]
    public class MotorPoolPlaceholderDef
    {
        public int scrapMin, scrapMax;
        public double partUncommon, partRare, partEpic;
        public int fuelCells;
    }

    [Serializable]
    public class SideRoomPlaceholderDef
    {
        public int scrapMin, scrapMax;
        public double cardChance;
    }

    [Serializable]
    public class LootTablesFile
    {
        public LootVaultDef[] vaults;
        public ArmoryPlaceholderDef armoryPlaceholder;
        public MotorPoolPlaceholderDef motorPoolPlaceholder;
        public SideRoomPlaceholderDef sideRoomPlaceholder;
    }

    // ----- blueprints.json -----

    [Serializable]
    public class BlueprintBenchDef
    {
        public string tier;
        public int scrap;
        public bool needsBlueprint;
    }

    [Serializable]
    public class BlueprintSourceDef
    {
        public string source, name;
        public double chance, rareShare, epicShare;
    }

    [Serializable]
    public class BlueprintsFile
    {
        public string[] tierKeys, kinds;
        public int carrySlots;
        public BlueprintBenchDef[] bench;
        public BlueprintSourceDef[] sources;
    }

    // ----- cards.json -----

    [Serializable]
    public class CardDef
    {
        public string key, name, room, drops, risk;
    }

    [Serializable]
    public class CardsFile
    {
        public int bringInCap, cardSlots;
        public CardDef[] cards;
    }

    // ----- raid-maps.json -----

    [Serializable]
    public class RaidMapDef
    {
        public string key, name, enemies, trait;
        public int floorWidth, floorDepth, spots, armorySpots, motorPoolSpots;
    }

    [Serializable]
    public class RaidSpotDef
    {
        public int index;
        public double x, z;
    }

    [Serializable]
    public class RaidMapsFile
    {
        public double minSpotSpacing, vaultMinDistance, cyberpunkVaultMinDistance, raiderSpawnMinDistance;
        public int raiderSpawns;
        public RaidMapDef[] maps;
        public RaidSpotDef[] mechaDepotSpots;
    }

    // ----- save-defaults.json -----

    [Serializable]
    public class SaveStashDef
    {
        public string[] parts, cards, blueprints, gear;
        public string loadout;
    }

    [Serializable]
    public class SaveDefaultsFile
    {
        public int saveVersion, starterRating, scrap, fuelCells, repairKits;
        public bool wrecked;
        public string[] equipped;
        public SaveStashDef stash;
    }

    /// <summary>All Sable-Wake data loaded once from StreamingAssets/data.</summary>
    public static class SableData
    {
        public const string PartsFile = "parts.json";
        public const string WeaponsFile = "weapons.json";
        public const string LeaguesFile = "leagues.json";
        public const string JunkyardFile = "junkyard.json";
        public const string LootTablesFile = "loot-tables.json";
        public const string BlueprintsFile = "blueprints.json";
        public const string CardsFile = "cards.json";
        public const string RaidMapsFile = "raid-maps.json";
        public const string SaveDefaultsFile = "save-defaults.json";

        public static readonly string[] FileNames =
        {
            PartsFile, WeaponsFile, LeaguesFile, JunkyardFile, LootTablesFile,
            BlueprintsFile, CardsFile, RaidMapsFile, SaveDefaultsFile,
        };

        public static PartsFile Parts { get; private set; }
        public static WeaponsFile Weapons { get; private set; }
        public static LeaguesFile Leagues { get; private set; }
        public static JunkyardFile Junkyard { get; private set; }
        public static LootTablesFile LootTables { get; private set; }
        public static BlueprintsFile Blueprints { get; private set; }
        public static CardsFile Cards { get; private set; }
        public static RaidMapsFile RaidMaps { get; private set; }
        public static SaveDefaultsFile SaveDefaults { get; private set; }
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
            Parts = Read<PartsFile>(dir, PartsFile);
            Weapons = Read<WeaponsFile>(dir, WeaponsFile);
            Leagues = Read<LeaguesFile>(dir, LeaguesFile);
            Junkyard = Read<JunkyardFile>(dir, JunkyardFile);
            LootTables = Read<LootTablesFile>(dir, LootTablesFile);
            Blueprints = Read<BlueprintsFile>(dir, BlueprintsFile);
            Cards = Read<CardsFile>(dir, CardsFile);
            RaidMaps = Read<RaidMapsFile>(dir, RaidMapsFile);
            SaveDefaults = Read<SaveDefaultsFile>(dir, SaveDefaultsFile);
            Validate();
            Loaded = true;
        }

        /// <summary>Read all files with UnityWebRequest. Use this in a WebGL build.</summary>
        public static IEnumerator LoadRoutine(string dir = null)
        {
            dir = dir ?? DefaultDir;
            Loaded = false;
            yield return ReadRoutine<PartsFile>(dir, PartsFile, v => Parts = v);
            yield return ReadRoutine<WeaponsFile>(dir, WeaponsFile, v => Weapons = v);
            yield return ReadRoutine<LeaguesFile>(dir, LeaguesFile, v => Leagues = v);
            yield return ReadRoutine<JunkyardFile>(dir, JunkyardFile, v => Junkyard = v);
            yield return ReadRoutine<LootTablesFile>(dir, LootTablesFile, v => LootTables = v);
            yield return ReadRoutine<BlueprintsFile>(dir, BlueprintsFile, v => Blueprints = v);
            yield return ReadRoutine<CardsFile>(dir, CardsFile, v => Cards = v);
            yield return ReadRoutine<RaidMapsFile>(dir, RaidMapsFile, v => RaidMaps = v);
            yield return ReadRoutine<SaveDefaultsFile>(dir, SaveDefaultsFile, v => SaveDefaults = v);
            Validate();
            Loaded = true;
        }

        public static void EnsureLoaded()
        {
            if (!Loaded) Load();
        }

        static T Read<T>(string dir, string name)
        {
            string text = File.ReadAllText(Path.Combine(dir, name));
            T value = JsonUtility.FromJson<T>(text);
            if (value == null) throw new Exception(name + " is empty or malformed");
            return value;
        }

        static IEnumerator ReadRoutine<T>(string dir, string name, Action<T> set)
        {
            string path = dir.Contains("://") ? dir.TrimEnd('/') + "/" + name : Path.Combine(dir, name);
            string url = path.Contains("://") ? path : new Uri(Path.GetFullPath(path)).AbsoluteUri;
            using (var req = UnityWebRequest.Get(url))
            {
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success)
                    throw new Exception("cannot read " + name + ": " + req.error);
                T value = JsonUtility.FromJson<T>(req.downloadHandler.text);
                if (value == null) throw new Exception(name + " is empty or malformed");
                set(value);
            }
        }

        static void Validate()
        {
            if (Parts?.slots == null || Parts.tiers == null || Parts.parts == null
                || Parts.championChassis == null || Parts.benchCosts == null)
                throw new Exception(PartsFile + " is empty or malformed");
            if (Weapons?.mechWeapons == null || Weapons.phaseAFamilies == null)
                throw new Exception(WeaponsFile + " is empty or malformed");
            if (Leagues?.leagues == null) throw new Exception(LeaguesFile + " is empty or malformed");
            if (Junkyard?.tables == null) throw new Exception(JunkyardFile + " is empty or malformed");
            if (LootTables?.vaults == null || LootTables.armoryPlaceholder == null
                || LootTables.motorPoolPlaceholder == null || LootTables.sideRoomPlaceholder == null)
                throw new Exception(LootTablesFile + " is empty or malformed");
            if (Blueprints?.bench == null || Blueprints.sources == null || Blueprints.tierKeys == null || Blueprints.kinds == null)
                throw new Exception(BlueprintsFile + " is empty or malformed");
            if (Cards?.cards == null) throw new Exception(CardsFile + " is empty or malformed");
            if (RaidMaps?.maps == null || RaidMaps.mechaDepotSpots == null)
                throw new Exception(RaidMapsFile + " is empty or malformed");
            if (SaveDefaults?.equipped == null || SaveDefaults.stash == null)
                throw new Exception(SaveDefaultsFile + " is empty or malformed");
        }

        // ----- Lookup helpers -----

        public static SlotDef Slot(string key)
        {
            if (Parts?.slots == null) return null;
            foreach (SlotDef s in Parts.slots) if (s.key == key) return s;
            return null;
        }

        public static TierDef Tier(string key)
        {
            if (Parts?.tiers == null) return null;
            foreach (TierDef t in Parts.tiers) if (t.key == key) return t;
            return null;
        }

        public static PartEntry Part(string id)
        {
            if (Parts?.parts == null) return null;
            foreach (PartEntry p in Parts.parts) if (p.id == id) return p;
            return null;
        }

        public static BenchCostDef BenchCost(string tier)
        {
            if (Parts?.benchCosts == null) return null;
            foreach (BenchCostDef b in Parts.benchCosts) if (b.tier == tier) return b;
            return null;
        }

        public static MechWeaponDef Weapon(string key)
        {
            if (Weapons?.mechWeapons == null) return null;
            foreach (MechWeaponDef w in Weapons.mechWeapons) if (w.key == key) return w;
            return null;
        }

        public static LeagueDataDef League(string key)
        {
            if (Leagues?.leagues == null) return null;
            foreach (LeagueDataDef l in Leagues.leagues) if (l.key == key) return l;
            return null;
        }

        public static JunkyardTableDef JunkyardTable(string kind)
        {
            if (Junkyard?.tables == null) return null;
            foreach (JunkyardTableDef t in Junkyard.tables) if (t.kind == kind) return t;
            return null;
        }

        public static LootVaultDef LootVault(string id)
        {
            if (LootTables?.vaults == null) return null;
            foreach (LootVaultDef v in LootTables.vaults) if (v.id == id) return v;
            return null;
        }

        public static BlueprintSourceDef BlueprintSource(string source)
        {
            if (Blueprints?.sources == null) return null;
            foreach (BlueprintSourceDef s in Blueprints.sources) if (s.source == source) return s;
            return null;
        }

        public static CardDef Card(string key)
        {
            if (Cards?.cards == null) return null;
            foreach (CardDef c in Cards.cards) if (c.key == key) return c;
            return null;
        }

        public static RaidMapDef Map(string key)
        {
            if (RaidMaps?.maps == null) return null;
            foreach (RaidMapDef m in RaidMaps.maps) if (m.key == key) return m;
            return null;
        }
    }
}
