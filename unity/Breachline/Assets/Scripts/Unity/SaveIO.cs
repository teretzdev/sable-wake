// Camp save in PlayerPrefs using the same versioned JSON shape as the web game (Save/SaveVersion 1,
// parsed by Camp.ParseCampState from Breachline.Core).

using Breachline.Core;
using UnityEngine;

namespace Breachline.UnityRuntime
{
    public static class SaveIO
    {
        private const string Key = "breachline.save.v1";
        private const string TownKey = "breachline.town.v1";

        public static CampState LoadCamp()
        {
            string raw = PlayerPrefs.GetString(Key, "");
            if (raw.Length > 0 && Save.TryParseSave(raw, out var state, out _))
            {
                var camp = Camp.ParseCampState(state);
                if (camp != null)
                {
                    Camp.CampNormalizeLoadout(camp);
                    return camp;
                }
            }
            return Camp.CreateCampState();
        }

        public static void SaveCamp(CampState camp)
        {
            string goal = RaidData.GoalDef(camp.Goal).Key;
            string mode = camp.Loadout == MoveMode.Mecha ? "mecha" : "foot";
            string crawler = camp.CrawlerMode == CrawlerMode.Friend ? "friend" : "solo";
            string json = "{\"saveVersion\":" + Save.SaveVersion
                + ",\"savedAt\":\"" + System.DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ") + "\""
                + ",\"state\":{"
                + "\"stash\":{\"common\":" + camp.Stash[LootKind.Common]
                + ",\"rare\":" + camp.Stash[LootKind.Rare]
                + ",\"heavy\":" + camp.Stash[LootKind.Heavy]
                + ",\"fuel\":" + camp.Stash[LootKind.Fuel] + "},"
                + "\"mechas\":" + camp.Mechas + ",\"oldMechas\":" + camp.OldMechas
                + ",\"raids\":" + camp.Raids + ",\"escapes\":" + camp.Escapes
                + ",\"goal\":\"" + goal + "\",\"loadout\":\"" + mode + "\",\"crawlerMode\":\"" + crawler + "\"}}";
            PlayerPrefs.SetString(Key, json);
            PlayerPrefs.Save();
        }

        public static TownState LoadTown()
        {
            string raw = PlayerPrefs.GetString(TownKey, "");
            if (raw.Length > 0 && Save.TryParseSave(raw, out var state, out _))
            {
                var town = TownState.Parse(state);
                if (town != null) return town;
            }
            return new TownState();
        }

        public static void SaveTown(TownState town)
        {
            string json = "{\"saveVersion\":" + Save.SaveVersion
                + ",\"savedAt\":\"" + System.DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ") + "\""
                + ",\"state\":" + town.ToStateJson() + "}";
            PlayerPrefs.SetString(TownKey, json);
            PlayerPrefs.Save();
        }

        public static void Reset()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.DeleteKey(TownKey);
            PlayerPrefs.Save();
        }
    }
}
