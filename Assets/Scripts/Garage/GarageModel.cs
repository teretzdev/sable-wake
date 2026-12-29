// Garage screen model: state and actions for the Garage (planning/Garage.md).
// Plain C# on top of the core rules; no scene objects. The view is GarageUI.

using System.Collections.Generic;
using Breachline.Rules;
using UnityEngine;

namespace Breachline.Garage
{
    public class LeagueButton
    {
        public int index;
        public string name;
        public string label;
        public string reason;
        public bool locked;   // rating below the league gate
        public bool enabled;  // can enter now
        public int minRating;
        public int fuelCost;
    }

    public class StashEntry
    {
        public string partId;
        public string label;
        public int rating;
    }

    public class GarageModel
    {
        public SaveData State { get; private set; }

        int testSlot;

        public GarageModel() : this(null) { }

        public GarageModel(SaveData state)
        {
            State = state ?? SaveRules.NewGame();
        }

        public Mech Mech => SaveRules.BuildMech(State);
        public int Rating => Mech.Rating;
        public int Scrap => State.scrap;
        public int FuelCells => State.fuelCells;
        public int RepairKits => State.repairKits;
        public bool Wrecked => State.wrecked;

        public void NewGame()
        {
            State = SaveRules.NewGame();
            testSlot = 0;
        }

        // ----- League buttons (Garage.md 1.9) -----

        public List<LeagueButton> LeagueButtons(bool overdrive = false)
        {
            var list = new List<LeagueButton>();
            int rating = Rating;
            int fuelCost = ArenaRules.FuelCost(overdrive);
            for (int i = 0; i < ArenaRules.Leagues.Length; i++)
            {
                LeagueDef lg = ArenaRules.Leagues[i];
                bool locked = rating < lg.minRating;
                bool enabled = ArenaRules.CanEnter(Mech, i, State.fuelCells, State.scrap, overdrive, State.wrecked) == ArenaEntryBlock.None;

                string label = lg.name;
                if (locked) label += " LOCKED (" + lg.minRating + "+)";
                else if (State.wrecked) label += " - " + GarageRules.WreckedMessage;
                else label += " (" + fuelCost + " fuel)";

                string reason = "";
                if (locked) reason = "LOCKED " + lg.minRating + "+";
                else if (State.wrecked) reason = GarageRules.WreckedMessage;
                else if (State.fuelCells < fuelCost) reason = "Need " + fuelCost + " fuel cell" + (fuelCost == 1 ? "" : "s");
                else if (State.scrap < lg.wager) reason = "Need " + lg.wager + " scrap";

                list.Add(new LeagueButton
                {
                    index = i,
                    name = lg.name,
                    label = label,
                    reason = reason,
                    locked = locked,
                    enabled = enabled,
                    minRating = lg.minRating,
                    fuelCost = fuelCost,
                });
            }
            return list;
        }

        public bool TryEnterLeague(int index, bool overdrive, out string message)
        {
            ArenaEntryBlock block;
            if (GarageRules.TryEnterArena(State, index, overdrive, out block))
            {
                message = "Enter " + ArenaRules.League(index).name;
                return true;
            }
            LeagueDef lg = ArenaRules.League(index);
            int fuelCost = ArenaRules.FuelCost(overdrive);
            switch (block)
            {
                case ArenaEntryBlock.IncompleteMech: message = "Mech needs all 6 parts"; break;
                case ArenaEntryBlock.Wrecked: message = GarageRules.WreckedMessage; break;
                case ArenaEntryBlock.RatingTooLow: message = "LOCKED: need rating " + (lg != null ? lg.minRating : 0); break;
                case ArenaEntryBlock.NotEnoughFuel: message = "Need " + fuelCost + " fuel cell" + (fuelCost == 1 ? "" : "s"); break;
                case ArenaEntryBlock.NotEnoughScrap: message = "Need " + (lg != null ? lg.wager : 0) + " scrap"; break;
                default: message = "Cannot enter"; break;
            }
            return false;
        }

        // ----- Part bench (Garage.md 1.8) -----

        public static readonly PartSlot[] BenchSlots =
        {
            PartSlot.Chassis, PartSlot.Core, PartSlot.Legs, PartSlot.Arms, PartSlot.WeaponL, PartSlot.WeaponR,
        };

        public bool BenchEnabled => GarageRules.CanCraftUncommon(State) == CraftBlock.None;
        public string BenchMessage => BenchEnabled ? "" : GarageRules.NeedScrapMessage(PartTier.Uncommon);

        public static string BenchSlotLabel(PartSlot slot)
        {
            switch (slot)
            {
                case PartSlot.Chassis: return "Chassis";
                case PartSlot.Core: return "Core";
                case PartSlot.Legs: return "Legs";
                case PartSlot.Arms: return "Arms";
                case PartSlot.WeaponL: return "Weapon L - Machine Gun";
                default: return "Weapon R - Scatter Cannon";
            }
        }

        /// <summary>Phase A bench family for each weapon slot (Garage.md 1.3).</summary>
        public static WeaponFamily BenchFamily(PartSlot slot)
        {
            return slot == PartSlot.WeaponR ? WeaponFamily.ScatterCannon : WeaponFamily.MachineGun;
        }

        public bool TryCraftUncommon(PartSlot slot)
        {
            return GarageRules.TryCraftUncommon(State, slot, BenchFamily(slot));
        }

        public CraftBlock CanCraftBlueprint(string blueprintId, PartSlot slot)
        {
            if (!BlueprintRules.TryParse(blueprintId, out BlueprintDef bp)) return CraftBlock.InvalidPart;
            return GarageRules.CanCraftBlueprint(State, bp, slot);
        }

        public bool TryCraftBlueprint(string blueprintId, PartSlot slot)
        {
            if (!BlueprintRules.TryParse(blueprintId, out BlueprintDef bp)) return false;
            return GarageRules.TryCraftBlueprint(State, bp, slot);
        }

        public static string CraftBlockMessage(CraftBlock block, PartTier tier)
        {
            switch (block)
            {
                case CraftBlock.NeedBlueprint: return GarageRules.NeedBlueprintMessage;
                case CraftBlock.NeedScrap: return GarageRules.NeedScrapMessage(tier);
                case CraftBlock.InvalidPart: return "Cannot craft that part";
                default: return "";
            }
        }

        // ----- Repair (Garage.md 1.10) -----

        public bool ShowRepair => State.wrecked;
        public int RepairCost => GarageRules.RepairCost(State);

        public string RepairLabel
        {
            get
            {
                if (State.repairKits > 0) return "Repair (1 kit)";
                return "Repair (" + RepairCost + " scrap)";
            }
        }

        public bool TryRepair() => GarageRules.TryRepair(State);

        // ----- Stash and equip -----

        public List<StashEntry> StashEntries()
        {
            var list = new List<StashEntry>();
            if (State.stash == null || State.stash.parts == null) return list;
            for (int i = 0; i < State.stash.parts.Count; i++)
            {
                string id = State.stash.parts[i];
                if (!PartRules.TryParsePart(id, out PartDef part)) continue;
                list.Add(new StashEntry { partId = id, label = PartLabel(part), rating = part.Rating });
            }
            return list;
        }

        public bool TryEquip(string partId) => GarageRules.TryEquip(State, partId);

        public static string PartLabel(PartDef part)
        {
            if (part == null) return "";
            if (part.champion) return "Champion's Chassis (Epic)";
            string tier = part.tier == PartTier.Common ? "Common"
                : part.tier == PartTier.Uncommon ? "Uncommon"
                : part.tier == PartTier.Rare ? "Rare" : "Epic";
            if (part.IsWeapon) return tier + " " + WeaponCatalog.Get(part.weapon).name + " (" + PartRules.SlotKey(part.slot) + ")";
            return tier + " " + part.slot;
        }

        // ----- Phase A test keys (Garage.md 1.11; T14 removes them later) -----

        public void AddScrap(int amount)
        {
            if (amount > 0) State.scrap += amount;
        }

        public void AddFuel(int amount)
        {
            if (amount > 0) State.fuelCells += amount;
        }

        /// <summary>F1: add one Uncommon part, cycling through the 6 slots.</summary>
        public PartDef AddTestUncommonPart()
        {
            PartSlot slot = BenchSlots[testSlot % BenchSlots.Length];
            testSlot++;
            var part = new PartDef(slot, PartTier.Uncommon, BenchFamily(slot));
            GarageRules.AddPart(State, part);
            return part;
        }

        // ----- AI slot system (save v2) -----

        public int AiSlotCount => Mech.aiSlotCount;
        public AISlotSize[] AiSlotTypes => Mech.aiSlotTypes;
        public float AiPowerBudgetWatts => Mech.aiPowerBudgetWatts;
        public float TotalAiPowerDraw => Mech.TotalAIPowerDraw;
        public bool AiOverBudget => Mech.AIOverBudget;

        public AIModule[] aiModules => Mech.aiModules;

        public List<AiStashEntry> AiStashEntries()
        {
            var list = new List<AiStashEntry>();
            if (State.stash == null || State.stash.aiModules == null) return list;
            for (int i = 0; i < State.stash.aiModules.Count; i++)
            {
                string id = State.stash.aiModules[i];
                AIModuleDef def = AIRegistry.Get(id);
                if (def == null) continue;
                list.Add(new AiStashEntry { moduleId = id, label = def.name, type = def.type, size = def.size, powerDrawWatts = def.powerDrawWatts });
            }
            return list;
        }

        public string AiModuleLabel(string moduleId)
        {
            AIModuleDef def = AIRegistry.Get(moduleId);
            return def != null ? def.name : moduleId;
        }

        public CraftBlock CanAssignAiModule(int slotIndex, string moduleId) =>
            GarageRules.CanAssignAiModule(State, slotIndex, moduleId);

        public bool TryAssignAiModule(int slotIndex, string moduleId) =>
            GarageRules.TryAssignAiModule(State, slotIndex, moduleId);

        public bool TryUnassignAiModule(int slotIndex) =>
            GarageRules.TryUnassignAiModule(State, slotIndex);

        public bool SetAiModuleActive(int slotIndex, bool active) =>
            Mech.SetAIModuleActive(slotIndex, active);

        /// <summary>Add an AI module to the stash inventory (test key / acquisition path).</summary>
        public void AddAiModule(string moduleId) => GarageRules.AddAiModule(State, moduleId);

        // ----- Phase A test keys (Garage.md 1.11; T14 removes them later) -----

        /// <summary>F4: add a random AI module to the stash inventory.</summary>
        public void AddTestAiModule()
        {
            AIModuleDef def = AIRegistry.All[UnityEngine.Random.Range(0, AIRegistry.All.Length)];
            AddAiModule(def.moduleId);
        }
    }

    public class AiStashEntry
    {
        public string moduleId;
        public string label;
        public AIModuleType type;
        public AISlotSize size;
        public float powerDrawWatts;
    }
}
