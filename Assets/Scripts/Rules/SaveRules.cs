// Save format (planning/SaveSystem.md): plain JSON with saveVersion 1, flat fields.
// This file uses UnityEngine.JsonUtility for the JSON text.

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Breachline.Rules
{
    [Serializable]
    public class StashData
    {
        public List<string> parts = new List<string>();
        public List<string> cards = new List<string>();
        public List<string> blueprints = new List<string>();
        public List<string> gear = new List<string>();
        public string loadout;
    }

    [Serializable]
    public class SaveData
    {
        public int saveVersion = SaveRules.SaveVersion;
        public int scrap;
        public int fuelCells = SaveRules.StarterFuelCells;
        public int repairKits;
        public bool wrecked;
        public int wreckedLeague = -1;
        public string[] equipped;
        public StashData stash = new StashData();
        public bool championshipWon;
        public string savedAt;
        // HUD chip corners: "topLeft", "topRight", "bottomLeft" or "bottomRight".
        public string raidHudCorner = "topLeft";
        public string junkyardHudCorner = "topLeft";
    }

    public static class SaveRules
    {
        public const int SaveVersion = 1;
        public const int StarterFuelCells = 2;

        public static readonly string[] StarterEquipped =
        {
            "chassis:common", "core:common", "legs:common", "arms:common",
            "weaponL:machine-gun", "weaponR:scatter-cannon"
        };

        /// <summary>Gear keys a new game starts with in the stash (design doc section 7.5): Pistol C + Armor Plate C.</summary>
        public static readonly string[] StarterGear = { "pistol", "armor-plate-c" };

        /// <summary>Starter save: 6 Common parts, rating 12, 2 fuel cells, 0 scrap, 0 kits, not wrecked, Pistol C + Armor Plate C in the stash.</summary>
        public static SaveData NewGame()
        {
            return new SaveData
            {
                saveVersion = SaveVersion,
                scrap = 0,
                fuelCells = StarterFuelCells,
                repairKits = 0,
                wrecked = false,
                wreckedLeague = -1,
                equipped = CopyStarterEquipped(),
                stash = StarterStash(),
                championshipWon = false,
                savedAt = "",
            };
        }

        /// <summary>New stash with the starter gear (Pistol C + Armor Plate C).</summary>
        public static StashData StarterStash()
        {
            var stash = new StashData();
            for (int i = 0; i < StarterGear.Length; i++) stash.gear.Add(StarterGear[i]);
            return stash;
        }

        public static string[] CopyStarterEquipped()
        {
            var copy = new string[StarterEquipped.Length];
            for (int i = 0; i < copy.Length; i++) copy[i] = StarterEquipped[i];
            return copy;
        }

        public static string[] NormalizeEquipped(string[] equipped)
        {
            int count = PartRules.SlotCount;
            var fixedEquipped = new string[count];
            for (int i = 0; i < count; i++)
            {
                string cur = equipped != null && i < equipped.Length ? equipped[i] : null;
                fixedEquipped[i] = string.IsNullOrEmpty(cur) ? StarterEquipped[i] : cur;
            }
            return fixedEquipped;
        }

        public static Mech BuildMech(SaveData save)
        {
            return Mech.FromEquipped(save != null ? save.equipped : null);
        }

        public static Mech StarterMech()
        {
            return BuildMech(NewGame());
        }

        /// <summary>Write the save as JSON with saveVersion 1.</summary>
        public static string Create(SaveData state, string savedAt)
        {
            if (state == null) state = NewGame();
            state.saveVersion = SaveVersion;
            state.savedAt = savedAt ?? "";
            Normalize(state);
            return JsonUtility.ToJson(state, true);
        }

        /// <summary>
        /// Read a save. Returns null for empty text, bad JSON, missing saveVersion or a version other than 1.
        /// Missing fields get defaults (fuel cells 2, starter parts, empty stash lists).
        /// </summary>
        public static SaveData Parse(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;
            if (raw.IndexOf("\"saveVersion\"", StringComparison.Ordinal) < 0) return null;
            try
            {
                SaveData data = JsonUtility.FromJson<SaveData>(raw);
                if (data == null || data.saveVersion != SaveVersion) return null;
                if (raw.IndexOf("\"fuelCells\"", StringComparison.Ordinal) < 0) data.fuelCells = StarterFuelCells;
                if (raw.IndexOf("\"wreckedLeague\"", StringComparison.Ordinal) < 0) data.wreckedLeague = -1;
                Normalize(data);
                return data;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>Load a save. A bad file starts a new save.</summary>
        public static SaveData LoadOrNew(string raw)
        {
            SaveData data = Parse(raw);
            return data ?? NewGame();
        }

        static void Normalize(SaveData data)
        {
            if (data.stash == null) data.stash = new StashData();
            if (data.stash.parts == null) data.stash.parts = new List<string>();
            if (data.stash.cards == null) data.stash.cards = new List<string>();
            if (data.stash.blueprints == null) data.stash.blueprints = new List<string>();
            if (data.stash.gear == null) data.stash.gear = new List<string>();
            if (data.equipped == null || data.equipped.Length != PartRules.SlotCount)
                data.equipped = NormalizeEquipped(data.equipped);
            if (data.wreckedLeague < -1 || data.wreckedLeague >= ArenaRules.Leagues.Length) data.wreckedLeague = -1;
        }
    }
}
