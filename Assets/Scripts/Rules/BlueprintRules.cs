// Blueprint rules: ids, rolls, unlocks. Source: planning/Blueprints.md, planning/SaveSystem.md. Plain C#.

using System;
using System.Collections.Generic;

namespace Breachline.Rules
{
    public class BlueprintDef
    {
        public PartTier tier; // Rare or Epic
        public string kind;   // "chassis", "core", "legs", "arms" or a weapon family key

        public bool IsWeapon => WeaponCatalog.TryParseKey(kind, out _);
        public string Id => BlueprintRules.Id(tier, kind);
        public string Name => BlueprintRules.DisplayName(this);
    }

    public static class BlueprintRules
    {
        public static readonly string[] SlotKinds = { "chassis", "core", "legs", "arms" };

        /// <summary>Blueprint id form: "rare:legs", "epic:rocket-pod".</summary>
        public static string Id(PartTier tier, string kind)
        {
            return PartRules.TierKey(tier) + ":" + kind;
        }

        public static bool TryParse(string id, out BlueprintDef bp)
        {
            bp = null;
            if (string.IsNullOrEmpty(id)) return false;
            string[] bits = id.Split(':');
            if (bits.Length != 2) return false;
            if (!PartRules.TryParseTier(bits[0], out PartTier tier)) return false;
            if (tier != PartTier.Rare && tier != PartTier.Epic) return false;
            string kind = bits[1];
            bool known = false;
            for (int i = 0; i < SlotKinds.Length; i++) if (SlotKinds[i] == kind) known = true;
            if (!known && !WeaponCatalog.TryParseKey(kind, out _)) return false;
            bp = new BlueprintDef { tier = tier, kind = kind };
            return true;
        }

        public static BlueprintDef Parse(string id)
        {
            return TryParse(id, out BlueprintDef bp) ? bp : null;
        }

        public static string DisplayName(BlueprintDef bp)
        {
            if (bp == null) return "";
            string tierName = bp.tier == PartTier.Epic ? "Epic" : "Rare";
            string partName;
            switch (bp.kind)
            {
                case "chassis": partName = "Chassis"; break;
                case "core": partName = "Core"; break;
                case "legs": partName = "Legs"; break;
                case "arms": partName = "Arms"; break;
                default:
                    if (WeaponCatalog.TryParseKey(bp.kind, out WeaponFamily family))
                    {
                        WeaponDef def = WeaponCatalog.Get(family);
                        partName = def != null ? def.name : bp.kind;
                    }
                    else partName = bp.kind;
                    break;
            }
            return tierName + " " + partName + " blueprint";
        }

        /// <summary>Roll a blueprint: 5 kinds (chassis, core, legs, arms, mech weapon), 20% each.</summary>
        public static BlueprintDef Roll(Rng rng, PartTier tier)
        {
            if (rng == null || (tier != PartTier.Rare && tier != PartTier.Epic)) return null;
            int kind = rng.Range(0, 5);
            if (kind < SlotKinds.Length) return new BlueprintDef { tier = tier, kind = SlotKinds[kind] };
            WeaponDef weapon = WeaponCatalog.All[rng.Range(0, WeaponCatalog.All.Length)];
            return new BlueprintDef { tier = tier, kind = weapon.key };
        }

        /// <summary>Unlock a blueprint in the save. Duplicates have no effect (returns false).</summary>
        public static bool Unlock(SaveData save, string blueprintId)
        {
            if (save == null || !TryParse(blueprintId, out _)) return false;
            if (save.stash == null) save.stash = new StashData();
            if (save.stash.blueprints == null) save.stash.blueprints = new List<string>();
            if (save.stash.blueprints.Contains(blueprintId)) return false;
            save.stash.blueprints.Add(blueprintId);
            return true;
        }

        public static bool IsUnlocked(SaveData save, string blueprintId)
        {
            return save != null && save.stash != null && save.stash.blueprints != null
                && save.stash.blueprints.Contains(blueprintId);
        }

        /// <summary>Create the part for a blueprint. Weapons need WeaponL or WeaponR as target slot.</summary>
        public static PartDef CreatePart(BlueprintDef bp, PartSlot targetSlot)
        {
            if (bp == null) return null;
            if (bp.tier != PartTier.Rare && bp.tier != PartTier.Epic) return null;
            if (WeaponCatalog.TryParseKey(bp.kind, out WeaponFamily family))
            {
                if (!PartRules.IsWeaponSlot(targetSlot)) return null;
                return new PartDef(targetSlot, bp.tier, family);
            }
            switch (bp.kind)
            {
                case "chassis": return targetSlot == PartSlot.Chassis ? new PartDef(PartSlot.Chassis, bp.tier) : null;
                case "core": return targetSlot == PartSlot.Core ? new PartDef(PartSlot.Core, bp.tier) : null;
                case "legs": return targetSlot == PartSlot.Legs ? new PartDef(PartSlot.Legs, bp.tier) : null;
                case "arms": return targetSlot == PartSlot.Arms ? new PartDef(PartSlot.Arms, bp.tier) : null;
                default: return null;
            }
        }
    }
}
