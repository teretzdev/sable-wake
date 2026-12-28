// Garage rules: bench, repair, arena/raid entry, arena result, gear swaps and save transitions.
// Source: planning/Garage.md, planning/Blueprints.md, planning/Arena.md, planning/SaveSystem.md. Plain C#.

using System;
using System.Collections.Generic;

namespace Breachline.Rules
{
    public enum CraftBlock { None, NeedBlueprint, NeedScrap, InvalidPart }

    /// <summary>Items carried out of a run or raid.</summary>
    public class Haul
    {
        public int scrap;
        public int fuelCells;
        public int repairKits;
        public List<string> parts = new List<string>();
        public List<string> cards = new List<string>();
        public List<string> blueprints = new List<string>();
        public List<string> gear = new List<string>();
    }

    public static class GarageRules
    {
        public const int BenchUncommonCost = 200;
        public const int BenchRareCost = 250;
        public const int BenchEpicCost = 500;

        public const string WreckedMessage = "Mech is wrecked";
        public const string NeedBlueprintMessage = "Need blueprint";

        public static int BenchCost(PartTier tier)
        {
            switch (tier)
            {
                case PartTier.Uncommon: return BenchUncommonCost;
                case PartTier.Rare: return BenchRareCost;
                case PartTier.Epic: return BenchEpicCost;
                default: return 0;
            }
        }

        public static string NeedScrapMessage(PartTier tier)
        {
            return "Need " + BenchCost(tier) + " scrap";
        }

        public static void AddPart(SaveData save, PartDef part)
        {
            if (save == null || part == null) return;
            if (save.stash == null) save.stash = new StashData();
            if (save.stash.parts == null) save.stash.parts = new List<string>();
            save.stash.parts.Add(part.Id);
        }

        // ----- Part bench (Garage.md 1.8, Blueprints.md 1.4) -----

        public static CraftBlock CanCraftUncommon(SaveData save)
        {
            if (save == null) return CraftBlock.InvalidPart;
            return save.scrap >= BenchUncommonCost ? CraftBlock.None : CraftBlock.NeedScrap;
        }

        public static bool TryCraftUncommon(SaveData save, PartSlot slot, WeaponFamily family = WeaponFamily.MachineGun)
        {
            if (CanCraftUncommon(save) != CraftBlock.None) return false;
            save.scrap -= BenchUncommonCost;
            var part = new PartDef(slot, PartTier.Uncommon, family);
            AddPart(save, part);
            return true;
        }

        public static CraftBlock CanCraftBlueprint(SaveData save, BlueprintDef bp, PartSlot targetSlot)
        {
            if (save == null || bp == null || BlueprintRules.CreatePart(bp, targetSlot) == null) return CraftBlock.InvalidPart;
            if (!BlueprintRules.IsUnlocked(save, bp.Id)) return CraftBlock.NeedBlueprint;
            return save.scrap >= BenchCost(bp.tier) ? CraftBlock.None : CraftBlock.NeedScrap;
        }

        /// <summary>Craft a Rare or Epic part. The blueprint is not consumed.</summary>
        public static bool TryCraftBlueprint(SaveData save, BlueprintDef bp, PartSlot targetSlot)
        {
            if (CanCraftBlueprint(save, bp, targetSlot) != CraftBlock.None) return false;
            PartDef part = BlueprintRules.CreatePart(bp, targetSlot);
            save.scrap -= BenchCost(bp.tier);
            AddPart(save, part);
            return true;
        }

        // ----- Equipped parts -----

        public static bool TryEquip(SaveData save, string partId)
        {
            if (save == null || save.stash == null || save.stash.parts == null) return false;
            if (!PartRules.TryParsePart(partId, out PartDef part)) return false;
            int at = save.stash.parts.IndexOf(partId);
            if (at < 0) return false;
            if (save.equipped == null || save.equipped.Length != PartRules.SlotCount)
                save.equipped = SaveRules.NormalizeEquipped(save.equipped);
            string old = save.equipped[(int)part.slot];
            save.stash.parts.RemoveAt(at);
            if (!string.IsNullOrEmpty(old)) save.stash.parts.Add(old);
            save.equipped[(int)part.slot] = partId;
            return true;
        }

        public static bool Unequip(SaveData save, PartSlot slot)
        {
            if (save == null || save.equipped == null || save.equipped.Length != PartRules.SlotCount) return false;
            string old = save.equipped[(int)slot];
            if (string.IsNullOrEmpty(old)) return false;
            if (save.stash == null) save.stash = new StashData();
            if (save.stash.parts == null) save.stash.parts = new List<string>();
            save.stash.parts.Add(old);
            save.equipped[(int)slot] = "";
            return true;
        }

        // ----- AI module inventory (save v2) -----

        /// <summary>Add an AI module to the stash inventory. No-op if already present.</summary>
        public static void AddAiModule(SaveData save, string moduleId)
        {
            if (save == null || string.IsNullOrEmpty(moduleId)) return;
            if (save.stash == null) save.stash = new StashData();
            if (save.stash.aiModules == null) save.stash.aiModules = new List<string>();
            if (!save.stash.aiModules.Contains(moduleId)) save.stash.aiModules.Add(moduleId);
        }

        /// <summary>True if the module id is in the stash inventory.</summary>
        public static bool HasAiModule(SaveData save, string moduleId)
        {
            if (save == null || save.stash == null || save.stash.aiModules == null) return false;
            return save.stash.aiModules.Contains(moduleId);
        }

        /// <summary>Remove one copy of the module id from the stash inventory.</summary>
        public static bool RemoveAiModule(SaveData save, string moduleId)
        {
            if (save == null || save.stash == null || save.stash.aiModules == null) return false;
            return save.stash.aiModules.Remove(moduleId);
        }

        /// <summary>Assign an owned AI module from inventory to a slot on the mech.</summary>
        public static CraftBlock CanAssignAiModule(SaveData save, int slotIndex, string moduleId)
        {
            if (save == null) return CraftBlock.InvalidPart;
            AIModuleDef def = AIRegistry.Get(moduleId);
            if (def == null) return CraftBlock.InvalidPart;
            if (!HasAiModule(save, moduleId)) return CraftBlock.InvalidPart;

            Mech mech = SaveRules.BuildMech(save);
            if (slotIndex < 0 || slotIndex >= mech.aiSlotTypes.Length) return CraftBlock.InvalidPart;
            if (def.size != mech.aiSlotTypes[slotIndex]) return CraftBlock.InvalidPart;
            if (mech.aiModules != null && slotIndex < mech.aiModules.Length && mech.aiModules[slotIndex] != null && mech.aiModules[slotIndex].occupied)
                return CraftBlock.InvalidPart;

            float newDraw = mech.TotalAIPowerDraw + def.powerDrawWatts;
            if (newDraw > mech.aiPowerBudgetWatts) return CraftBlock.NeedScrap; // reuse: over power budget
            return CraftBlock.None;
        }

        public static bool TryAssignAiModule(SaveData save, int slotIndex, string moduleId)
        {
            if (CanAssignAiModule(save, slotIndex, moduleId) != CraftBlock.None) return false;
            if (!RemoveAiModule(save, moduleId)) return false;

            // Set the equipped module on the save
            if (save.aiModuleIds == null || slotIndex >= save.aiModuleIds.Length)
            {
                var ids = new string[slotIndex + 1];
                if (save.aiModuleIds != null) System.Array.Copy(save.aiModuleIds, ids, save.aiModuleIds.Length);
                save.aiModuleIds = ids;
            }
            save.aiModuleIds[slotIndex] = moduleId;

            if (save.aiModuleActive == null || slotIndex >= save.aiModuleActive.Length)
            {
                var acts = new bool[slotIndex + 1];
                if (save.aiModuleActive != null) System.Array.Copy(save.aiModuleActive, acts, save.aiModuleActive.Length);
                save.aiModuleActive = acts;
            }
            save.aiModuleActive[slotIndex] = true;
            return true;
        }

        /// <summary>Unassign an AI module from a slot, returning it to the stash inventory.</summary>
        public static bool TryUnassignAiModule(SaveData save, int slotIndex)
        {
            if (save == null || save.aiModuleIds == null || slotIndex < 0 || slotIndex >= save.aiModuleIds.Length) return false;
            string moduleId = save.aiModuleIds[slotIndex];
            if (string.IsNullOrEmpty(moduleId)) return false;

            save.aiModuleIds[slotIndex] = null;
            if (save.aiModuleActive != null && slotIndex < save.aiModuleActive.Length)
                save.aiModuleActive[slotIndex] = false;

            AddAiModule(save, moduleId);
            return true;
        }

        // ----- Repair (Garage.md 1.10) -----

        public static int RepairCost(SaveData save)
        {
            LeagueDef league = save != null ? ArenaRules.League(save.wreckedLeague) : null;
            return league != null ? league.repairCost : ArenaRules.Leagues[0].repairCost;
        }

        /// <summary>Repair a wrecked mech: one repair kit first, else scrap for the league that wrecked it.</summary>
        public static bool TryRepair(SaveData save)
        {
            if (save == null || !save.wrecked) return false;
            if (save.repairKits > 0)
            {
                save.repairKits -= 1;
            }
            else
            {
                int cost = RepairCost(save);
                if (save.scrap < cost) return false;
                save.scrap -= cost;
            }
            save.wrecked = false;
            save.wreckedLeague = -1;
            return true;
        }

        // ----- Arena entry and result -----

        public static bool TryEnterArena(SaveData save, int leagueIndex, bool overdrive, out ArenaEntryBlock block)
        {
            block = ArenaEntryBlock.InvalidLeague;
            LeagueDef league = ArenaRules.League(leagueIndex);
            if (save == null || league == null) return false;
            Mech mech = SaveRules.BuildMech(save);
            block = ArenaRules.CanEnter(mech, leagueIndex, save.fuelCells, save.scrap, overdrive, save.wrecked);
            if (block != ArenaEntryBlock.None) return false;
            save.fuelCells -= ArenaRules.FuelCost(overdrive);
            save.scrap -= league.wager;
            return true;
        }

        /// <summary>
        /// Apply the arena result after the fight load has taken fuel and wager.
        /// Win: 2x wager + prize. Lose: mech wrecked, repair needed. Draw: wager returns.
        /// </summary>
        public static void ApplyArenaResult(SaveData save, int leagueIndex, MatchSide result, ArenaPrize prize)
        {
            LeagueDef league = ArenaRules.League(leagueIndex);
            if (save == null || league == null || result == MatchSide.None) return;

            if (result == MatchSide.Player)
            {
                save.scrap += league.wager * 2;
                if (prize != null)
                {
                    save.scrap += prize.scrap;
                    if (prize.part != null) AddPart(save, prize.part);
                    if (!string.IsNullOrEmpty(prize.blueprint)) BlueprintRules.Unlock(save, prize.blueprint);
                    if (prize.championChassis && !save.championshipWon)
                        AddPart(save, new PartDef(PartSlot.Chassis, PartTier.Epic, WeaponFamily.MachineGun, true));
                }
                if (leagueIndex == ArenaRules.Championship) save.championshipWon = true;
            }
            else if (result == MatchSide.Rival)
            {
                save.wrecked = true;
                save.wreckedLeague = leagueIndex;
            }
            else if (result == MatchSide.Draw)
            {
                save.scrap += league.wager;
            }
        }

        // ----- Raid entry and save transitions (SaveSystem.md 6) -----

        public static bool TryEnterRaid(SaveData save)
        {
            if (save == null || save.fuelCells < RaidRules.EntryFuelCells) return false;
            save.fuelCells -= RaidRules.EntryFuelCells;
            return true;
        }

        /// <summary>Junkyard exit payout: scrap, parts, fuel cells and repair kits go to save; bag is cleared.</summary>
        public static void PayoutJunkyard(SaveData save, Haul haul, Bag bag)
        {
            if (save != null && haul != null)
            {
                save.scrap += haul.scrap;
                save.fuelCells += haul.fuelCells;
                save.repairKits += haul.repairKits;
                if (save.stash == null) save.stash = new StashData();
                if (save.stash.parts == null) save.stash.parts = new List<string>();
                if (haul.parts != null) save.stash.parts.AddRange(haul.parts);
            }
            if (bag != null) bag.Clear();
        }

        /// <summary>Raid exfil: carried items, cards and scrap go to stash; blueprints unlock once; fuel not refunded.</summary>
        public static void ApplyRaidExfil(SaveData save, Haul haul, Bag bag)
        {
            if (save != null && haul != null)
            {
                save.scrap += haul.scrap;
                if (save.stash == null) save.stash = new StashData();
                if (save.stash.parts == null) save.stash.parts = new List<string>();
                if (save.stash.cards == null) save.stash.cards = new List<string>();
                if (save.stash.blueprints == null) save.stash.blueprints = new List<string>();
                if (save.stash.gear == null) save.stash.gear = new List<string>();
                if (haul.parts != null) save.stash.parts.AddRange(haul.parts);
                if (haul.cards != null) save.stash.cards.AddRange(haul.cards);
                if (haul.gear != null) save.stash.gear.AddRange(haul.gear);
                if (haul.blueprints != null)
                {
                    for (int i = 0; i < haul.blueprints.Count; i++) BlueprintRules.Unlock(save, haul.blueprints[i]);
                }
            }
            if (bag != null) bag.Clear();
        }

        /// <summary>Raid death/timeout or junkyard crash: the bag is lost, the stash is not touched.</summary>
        public static void AbandonHaul(Bag bag)
        {
            if (bag != null) bag.Clear();
        }
    }
}
