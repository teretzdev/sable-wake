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

        // AI module inventory (save v2): AI modules owned but not yet equipped to a slot
        public List<string> aiModules = new List<string>();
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

        // AI slot system (save v2): additive fields applied to existing mecha without data loss
        public int aiSlotCount;
        public string[] aiSlotTypes;      // serialized as size keywords: "Small", "Medium", "Large"
        public string[] aiModuleIds;      // moduleId per slot, null = empty
        public bool[] aiModuleActive;     // active flag per slot
        public float aiPowerBudgetWatts;
    }

    public static class SaveRules
    {
        public const int SaveVersion = 2;
        public const int StarterFuelCells = 2;

        public static readonly string[] StarterEquipped =
        {
            "chassis:common", "core:common", "legs:common", "arms:common",
            "weaponL:machine-gun", "weaponR:scatter-cannon"
        };

        public static readonly AISlotSize[] StarterAiSlotTypes = new[] { AISlotSize.Small, AISlotSize.Small };
        public const float StarterAiPowerBudgetWatts = 50f;

        /// <summary>Starter save: 6 Common parts, rating 12, 2 fuel cells, 0 scrap, 0 kits, not wrecked.</summary>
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
                stash = new StashData(),
                championshipWon = false,
                savedAt = "",
                aiSlotCount = StarterAiSlotTypes.Length,
                aiSlotTypes = CopyAiSlotTypes(StarterAiSlotTypes),
                aiModuleIds = null,
                aiModuleActive = null,
                aiPowerBudgetWatts = StarterAiPowerBudgetWatts,
            };
        }

        public static string[] CopyStarterEquipped()
        {
            var copy = new string[StarterEquipped.Length];
            for (int i = 0; i < copy.Length; i++) copy[i] = StarterEquipped[i];
            return copy;
        }

        public static string[] CopyAiSlotTypes(AISlotSize[] types)
        {
            var copy = new string[types.Length];
            for (int i = 0; i < copy.Length; i++) copy[i] = types[i].ToString();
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
            var m = Mech.FromEquipped(save != null ? save.equipped : null);
            if (save != null)
            {
                m.aiSlotCount = save.aiSlotCount;
                m.aiSlotTypes = save.aiSlotTypes != null
                    ? Array.ConvertAll(save.aiSlotTypes, s => (AISlotSize)Enum.Parse(typeof(AISlotSize), s))
                    : new AISlotSize[0];
                m.aiPowerBudgetWatts = save.aiPowerBudgetWatts;
                if (save.aiModuleIds != null && save.aiModuleActive != null)
                {
                    m.aiModules = new AIModule[save.aiModuleIds.Length];
                    for (int i = 0; i < save.aiModuleIds.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(save.aiModuleIds[i]))
                            m.aiModules[i] = new AIModule(save.aiModuleIds[i], i, true, save.aiModuleActive[i]);
                    }
                }
            }
            return m;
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
                if (data == null) return null;

                // Migration: v1 saves lack AI slot fields — upgrade to v2 (additive, no data loss)
                if (data.saveVersion == 1)
                {
                    data.aiSlotCount = 0;
                    data.aiSlotTypes = new string[0];
                    data.aiModuleIds = new string[0];
                    data.aiModuleActive = new bool[0];
                    data.aiPowerBudgetWatts = StarterAiPowerBudgetWatts;
                    data.saveVersion = SaveVersion;
                }
                if (data.saveVersion != SaveVersion) return null;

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

            // AI slot normalization: v1 saves get empty AI slots (additive, no data loss)
            if (data.aiSlotTypes == null) data.aiSlotTypes = new string[0];
            if (data.aiModuleIds == null) data.aiModuleIds = new string[0];
            if (data.aiModuleActive == null) data.aiModuleActive = new bool[0];
            if (data.aiPowerBudgetWatts <= 0) data.aiPowerBudgetWatts = StarterAiPowerBudgetWatts;
        }
    }
}
