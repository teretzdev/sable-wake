// Raid, camp and net data loaded from StreamingAssets/data (exported from the Three.js project's
// engine-free data by scripts/export-unity-data.ts). Step 6 of the build order (planning/23-raid-basis.md).

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace Breachline.Depot
{
    [Serializable]
    public class Pos
    {
        public float x;
        public float z;
        public float rot;
    }

    [Serializable]
    public class RaidPropsDef
    {
        public float raidSecondsFirstTest;
        public float heavyExitOpensAtSeconds;
        public float stormClosesHeavyExitBeforeEndSeconds;
        public float pickupSeconds;
        public float boardMechaSeconds;
        public float startOldMechaSeconds;
        public float callSmallExitSeconds;
        public float callHeavyExitSeconds;
        public int bagSmallOnFoot;
        public int bagHeavyInMecha;
        public float mapSizeMeters;
        public float footSpeed;
        public float mechaSpeed;
        public float footRadius;
        public float mechaRadius;
        public float lootPickupRadius;
        public float boardMechaRadius;
        public float oldMechaRadius;
        public float smallExitCallRadius;
        public float heavyExitCallRadius;
    }

    [Serializable]
    public class AiDef
    {
        public int maxTotal;
        public int maxActive;
        public float activeRadius;
        public float footHp;
        public float mechaHp;
        public float attackRange;
        public float attackDpsFoot;
        public float attackDpsMecha;
        public float visionRangeFoot;
        public float visionRangeMecha;
        public float viewHalfAngleCos;
        public float footStepRadius;
        public float mechaStepRadius;
        public float pickupNoiseRadius;
        public float gateNoiseRadius;
        public float oldMechaNoiseRadius;
        public float smallExitNoiseRadius;
        public float heavyExitNoiseRadius;
        public float mechaStepIntervalSeconds;
        public float enemyRadius;
        public float patrolRadius;
        public float patrolSpeed;
        public float investigateSpeed;
        public float chaseSpeed;
        public float closeAlertRadius;
        public float loseSightSeconds;
        public float searchSeconds;
        public float noiseCircleSeconds;
    }

    [Serializable]
    public class RaidConfigFile
    {
        public RaidPropsDef props;
        public AiDef ai;
        public Pos oldMecha;
        public Pos reactor;
    }

    [Serializable]
    public class WallDef
    {
        public float x1;
        public float z1;
        public float x2;
        public float z2;
        public float h;
        public string tone;
    }

    [Serializable]
    public class GateDef
    {
        public float x;
        public float z;
        public string along;
        public float width;
    }

    [Serializable]
    public class DoorDef
    {
        public float x;
        public float z;
        public string along;
        public float width;
        public string tone;
    }

    [Serializable]
    public class CoverDef
    {
        public string kind;
        public float x;
        public float z;
        public float rot;
        public float w;
        public float d;
        public float h;
    }

    [Serializable]
    public class RaidMapFile
    {
        public WallDef[] walls;
        public DoorDef[] doors;
        public GateDef[] gates;
        public CoverDef[] cover;
        public SpawnDef[] spawnsFoot;
        public SpawnDef[] spawnsMecha;
        public ExitDef[] exits;
    }

    [Serializable]
    public class SpawnDef
    {
        public float x;
        public float z;
    }

    [Serializable]
    public class ExitDef
    {
        public string id;
        public string kind; // "small" | "heavy"
        public string name;
        public float x;
        public float z;
    }

    [Serializable]
    public class LootDef
    {
        public string id;
        public string kind; // common | rare | heavy | fuel
        public float x;
        public float z;
    }

    [Serializable]
    public class LootMetaDef
    {
        public string kind;
        public string name;
        public string bag; // "small" | "heavy"
    }

    [Serializable]
    public class EnemySpawnDef
    {
        public string id;
        public float x;
        public float z;
        public string zone;
    }

    [Serializable]
    public class RaidLootFile
    {
        public LootDef[] loot;
        public LootMetaDef[] meta;
        public EnemySpawnDef[] enemySpawns;
    }

    [Serializable]
    public class KitDef
    {
        public string id;
        public string name;
        public string blurb;
        public int footHp;
        public float footSpeedBonus;
        public int bagSmallBonus;
    }

    [Serializable]
    public class GoalDef
    {
        public string id;
        public string name;
        public string blurb;
    }

    [Serializable]
    public class CampFile
    {
        public KitDef[] kits;
        public GoalDef[] goals;
    }

    [Serializable]
    public class ModeDef
    {
        public string id;
        public string name;
        public string blurb;
        public int maxHumans;
        public bool isPrivate;
    }

    [Serializable]
    public class NetFile
    {
        public ModeDef[] modes;
        public int teamSize;
        public int maxHumans;
    }

    /// <summary>All exported game data, loaded once from StreamingAssets/data.</summary>
    public static class RaidData
    {
        public static RaidConfigFile Config { get; private set; }
        public static RaidMapFile Map { get; private set; }
        public static RaidLootFile Loot { get; private set; }
        public static CampFile Camp { get; private set; }
        public static NetFile Net { get; private set; }
        public static bool Loaded { get; private set; }

        public static string DefaultDir => Path.Combine(Application.dataPath, "StreamingAssets", "data");

        public static void Load(string dir = null)
        {
            dir = dir ?? DefaultDir;
            Config = Read<RaidConfigFile>(dir, "raid-config.json");
            Map = Read<RaidMapFile>(dir, "raid-map.json");
            Loot = Read<RaidLootFile>(dir, "raid-loot.json");
            Camp = Read<CampFile>(dir, "camp.json");
            Net = Read<NetFile>(dir, "net.json");
            Loaded = true;
        }

        /// <summary>
        /// Load the same files on every platform, WebGL included: there StreamingAssets lives on the web server,
        /// so it must be fetched with UnityWebRequest instead of File.ReadAllText.
        /// </summary>
        public static IEnumerator LoadRoutine(Action<bool> done = null)
        {
            var names = new[] { "raid-config.json", "raid-map.json", "raid-loot.json", "camp.json", "net.json" };
            var texts = new string[names.Length];
            var baseUrl = Application.streamingAssetsPath.TrimEnd('/') + "/data/";
            for (var i = 0; i < names.Length; i++)
            {
                using (var req = UnityWebRequest.Get(baseUrl + names[i]))
                {
                    yield return req.SendWebRequest();
                    if (req.result != UnityWebRequest.Result.Success)
                    {
                        Debug.LogError("[Breachline] Could not load data/" + names[i] + ": " + req.error);
                        done?.Invoke(false);
                        yield break;
                    }
                    texts[i] = req.downloadHandler.text;
                }
            }
            var ok = false;
            try
            {
                Config = JsonUtility.FromJson<RaidConfigFile>(texts[0]);
                Map = JsonUtility.FromJson<RaidMapFile>(texts[1]);
                Loot = JsonUtility.FromJson<RaidLootFile>(texts[2]);
                Camp = JsonUtility.FromJson<CampFile>(texts[3]);
                Net = JsonUtility.FromJson<NetFile>(texts[4]);
                if (Config?.props == null || Map?.walls == null || Loot?.loot == null || Camp?.kits == null || Net?.modes == null)
                    throw new Exception("a data file is empty or malformed");
                Loaded = true;
                ok = true;
                Debug.Log("[Breachline] Data loaded: " + Loot.loot.Length + " loot, " + Map.walls.Length + " walls, " + Loot.enemySpawns.Length + " enemy posts.");
            }
            catch (Exception e)
            {
                Debug.LogError("[Breachline] Bad data: " + e.Message);
            }
            // Call the caller's code outside the try: a view error must not be reported as bad data.
            done?.Invoke(ok);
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

        public static LootDef LootById(string id)
        {
            foreach (var l in Loot.loot)
                if (l.id == id) return l;
            return null;
        }

        public static LootMetaDef Meta(string kind)
        {
            foreach (var m in Loot.meta)
                if (m.kind == kind) return m;
            return null;
        }

        public static ExitDef ExitById(string id)
        {
            foreach (var e in Map.exits)
                if (e.id == id) return e;
            return null;
        }
    }
}
