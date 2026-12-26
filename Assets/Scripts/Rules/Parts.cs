// Mech parts, tiers, stat rules, weapons and the mech build.
// Source: planning/Game Design Document.md, planning/Mechanics_and_Parts.md, planning/Garage.md. Plain C#.

using System;

namespace Breachline.Rules
{
    public enum PartSlot { Chassis = 0, Core = 1, Legs = 2, Arms = 3, WeaponL = 4, WeaponR = 5 }

    public enum PartTier { Common = 0, Uncommon = 1, Rare = 2, Epic = 3 }

    public enum WeaponFamily { MachineGun = 0, Autocannon = 1, ScatterCannon = 2, PlasmaRepeater = 3, RocketPod = 4, RailCannon = 5 }

    public class PartDef
    {
        public PartSlot slot;
        public PartTier tier;
        public WeaponFamily weapon;
        public bool champion; // Champion's Chassis: Epic chassis, rating 8, health 2200

        public PartDef() { }

        public PartDef(PartSlot slot, PartTier tier, WeaponFamily weapon = WeaponFamily.MachineGun, bool champion = false)
        {
            this.slot = slot;
            this.tier = tier;
            this.weapon = weapon;
            this.champion = champion;
        }

        public bool IsWeapon => PartRules.IsWeaponSlot(slot);
        public int Rating => champion ? PartRules.EpicRating : PartRules.TierRating(tier);
        public int Health => champion ? PartRules.ChampionChassisHealth : PartRules.Health(tier);
        public int Energy => PartRules.Energy(tier);
        public int SpeedMetersPerSecond => PartRules.Speed(tier);
        public int Punch => PartRules.Punch(tier);
        public double WeaponMultiplier => PartRules.WeaponMultiplier(tier);
        public string Id => PartRules.PartId(this);
    }

    public static class PartRules
    {
        public const int SlotCount = 6;
        public const int CommonRating = 2;
        public const int UncommonRating = 3;
        public const int RareRating = 5;
        public const int EpicRating = 8;
        public const int BaseHealth = 1000;
        public const int ChampionChassisHealth = 2200;
        public const int BaseEnergy = 60;
        public const int BaseSpeed = 5;
        public const int BasePunch = 40;

        public static int TierRating(PartTier tier)
        {
            switch (tier)
            {
                case PartTier.Common: return CommonRating;
                case PartTier.Uncommon: return UncommonRating;
                case PartTier.Rare: return RareRating;
                default: return EpicRating;
            }
        }

        /// <summary>Chassis health: 1000 / 1250 / 1600 / 2000.</summary>
        public static int Health(PartTier tier)
        {
            switch (tier)
            {
                case PartTier.Common: return 1000;
                case PartTier.Uncommon: return 1250;
                case PartTier.Rare: return 1600;
                default: return 2000;
            }
        }

        /// <summary>Core energy: 60 / 80 / 110 / 150.</summary>
        public static int Energy(PartTier tier)
        {
            switch (tier)
            {
                case PartTier.Common: return 60;
                case PartTier.Uncommon: return 80;
                case PartTier.Rare: return 110;
                default: return 150;
            }
        }

        /// <summary>Legs speed in m/s: 5 / 6 / 7 / 8.</summary>
        public static int Speed(PartTier tier)
        {
            switch (tier)
            {
                case PartTier.Common: return 5;
                case PartTier.Uncommon: return 6;
                case PartTier.Rare: return 7;
                default: return 8;
            }
        }

        /// <summary>Arms punch damage: 40 / 60 / 90 / 130.</summary>
        public static int Punch(PartTier tier)
        {
            switch (tier)
            {
                case PartTier.Common: return 40;
                case PartTier.Uncommon: return 60;
                case PartTier.Rare: return 90;
                default: return 130;
            }
        }

        /// <summary>Weapon damage multiplier: x1.0 / x1.2 / x1.45 / x1.8.</summary>
        public static double WeaponMultiplier(PartTier tier)
        {
            switch (tier)
            {
                case PartTier.Common: return 1.0;
                case PartTier.Uncommon: return 1.2;
                case PartTier.Rare: return 1.45;
                default: return 1.8;
            }
        }

        public static bool IsWeaponSlot(PartSlot slot) => slot == PartSlot.WeaponL || slot == PartSlot.WeaponR;

        public static string SlotKey(PartSlot slot)
        {
            switch (slot)
            {
                case PartSlot.Chassis: return "chassis";
                case PartSlot.Core: return "core";
                case PartSlot.Legs: return "legs";
                case PartSlot.Arms: return "arms";
                case PartSlot.WeaponL: return "weaponL";
                default: return "weaponR";
            }
        }

        public static bool TryParseSlot(string key, out PartSlot slot)
        {
            slot = PartSlot.Chassis;
            if (key == "chassis") { slot = PartSlot.Chassis; return true; }
            if (key == "core") { slot = PartSlot.Core; return true; }
            if (key == "legs") { slot = PartSlot.Legs; return true; }
            if (key == "arms") { slot = PartSlot.Arms; return true; }
            if (key == "weaponL") { slot = PartSlot.WeaponL; return true; }
            if (key == "weaponR") { slot = PartSlot.WeaponR; return true; }
            return false;
        }

        public static string TierKey(PartTier tier)
        {
            switch (tier)
            {
                case PartTier.Common: return "common";
                case PartTier.Uncommon: return "uncommon";
                case PartTier.Rare: return "rare";
                default: return "epic";
            }
        }

        public static bool TryParseTier(string key, out PartTier tier)
        {
            tier = PartTier.Common;
            if (key == "common") { tier = PartTier.Common; return true; }
            if (key == "uncommon") { tier = PartTier.Uncommon; return true; }
            if (key == "rare") { tier = PartTier.Rare; return true; }
            if (key == "epic") { tier = PartTier.Epic; return true; }
            return false;
        }

        /// <summary>
        /// Part id forms: "chassis:common", "core:uncommon", "chassis:champion",
        /// "weaponL:machine-gun" (Common), "weaponL:machine-gun:rare".
        /// </summary>
        public static string PartId(PartDef part)
        {
            if (part == null) return "";
            if (part.champion) return SlotKey(part.slot) + ":champion";
            if (part.IsWeapon)
            {
                string id = SlotKey(part.slot) + ":" + WeaponCatalog.Key(part.weapon);
                if (part.tier != PartTier.Common) id += ":" + TierKey(part.tier);
                return id;
            }
            return SlotKey(part.slot) + ":" + TierKey(part.tier);
        }

        public static PartDef ParsePart(PartSlot slot, PartTier tier, WeaponFamily weapon = WeaponFamily.MachineGun)
        {
            return new PartDef(slot, tier, weapon);
        }

        public static bool TryParsePart(string id, out PartDef part)
        {
            part = null;
            if (string.IsNullOrEmpty(id)) return false;
            string[] bits = id.Split(':');
            if (bits.Length < 2 || bits.Length > 3) return false;
            if (!TryParseSlot(bits[0], out PartSlot slot)) return false;

            if (IsWeaponSlot(slot))
            {
                if (!WeaponCatalog.TryParseKey(bits[1], out WeaponFamily family)) return false;
                PartTier tier = PartTier.Common;
                if (bits.Length == 3 && !TryParseTier(bits[2], out tier)) return false;
                part = new PartDef(slot, tier, family);
                return true;
            }

            if (bits.Length != 2) return false;
            if (slot == PartSlot.Chassis && bits[1] == "champion")
            {
                part = new PartDef(slot, PartTier.Epic, WeaponFamily.MachineGun, true);
                return true;
            }
            if (bits[1] == "champion") return false;
            if (!TryParseTier(bits[1], out PartTier nonWeaponTier)) return false;
            part = new PartDef(slot, nonWeaponTier);
            return true;
        }

        public static PartDef ParsePart(string id)
        {
            return TryParsePart(id, out PartDef part) ? part : null;
        }
    }

    public class WeaponDef
    {
        public WeaponFamily family;
        public string key;
        public string name;
        public double damage; // base damage per pellet or shot
        public int pellets;
        public double rate; // shots per second
        public double range; // metres
        public int heatPerShot;
        public double splashRadius; // metres, 0 when none

        public double BaseDamagePerShot => damage * pellets;
        public double FireInterval => rate > 0 ? 1.0 / rate : 0;
    }

    public static class WeaponCatalog
    {
        public static readonly WeaponDef[] All = new WeaponDef[]
        {
            new WeaponDef { family = WeaponFamily.MachineGun, key = "machine-gun", name = "Machine Gun", damage = 12, pellets = 1, rate = 8, range = 25, heatPerShot = 3, splashRadius = 0 },
            new WeaponDef { family = WeaponFamily.Autocannon, key = "autocannon", name = "Autocannon", damage = 30, pellets = 1, rate = 2, range = 45, heatPerShot = 9, splashRadius = 0 },
            new WeaponDef { family = WeaponFamily.ScatterCannon, key = "scatter-cannon", name = "Scatter Cannon", damage = 18, pellets = 5, rate = 0.8, range = 15, heatPerShot = 22, splashRadius = 0 },
            new WeaponDef { family = WeaponFamily.PlasmaRepeater, key = "plasma-repeater", name = "Plasma Repeater", damage = 45, pellets = 1, rate = 1.2, range = 35, heatPerShot = 15, splashRadius = 0 },
            new WeaponDef { family = WeaponFamily.RocketPod, key = "rocket-pod", name = "Rocket Pod", damage = 80, pellets = 1, rate = 0.5, range = 60, heatPerShot = 25, splashRadius = 4 },
            new WeaponDef { family = WeaponFamily.RailCannon, key = "rail-cannon", name = "Rail Cannon", damage = 180, pellets = 1, rate = 0.4, range = 90, heatPerShot = 40, splashRadius = 0 },
        };

        // Phase A has 24 part assets: 4 slots x 4 tiers plus Machine Gun and Scatter Cannon x 4 tiers.
        public static readonly WeaponFamily[] PhaseAFamilies = { WeaponFamily.MachineGun, WeaponFamily.ScatterCannon };

        public static WeaponDef Get(WeaponFamily family)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].family == family) return All[i];
            return null;
        }

        public static string Key(WeaponFamily family)
        {
            var def = Get(family);
            return def != null ? def.key : "machine-gun";
        }

        public static bool TryParseKey(string key, out WeaponFamily family)
        {
            family = WeaponFamily.MachineGun;
            if (string.IsNullOrEmpty(key)) return false;
            for (int i = 0; i < All.Length; i++)
            {
                if (All[i].key == key)
                {
                    family = All[i].family;
                    return true;
                }
            }
            return false;
        }

        public static bool IsPhaseAFamily(WeaponFamily family)
        {
            return family == WeaponFamily.MachineGun || family == WeaponFamily.ScatterCannon;
        }
    }

    public class Mech
    {
        readonly PartDef[] slots = new PartDef[PartRules.SlotCount];

        public PartDef Get(PartSlot slot) => slots[(int)slot];

        public bool Equip(PartDef part)
        {
            if (part == null) return false;
            if (part.champion && part.slot != PartSlot.Chassis) return false;
            slots[(int)part.slot] = part;
            return true;
        }

        public PartDef Unequip(PartSlot slot)
        {
            PartDef old = slots[(int)slot];
            slots[(int)slot] = null;
            return old;
        }

        public bool IsFull
        {
            get
            {
                for (int i = 0; i < slots.Length; i++) if (slots[i] == null) return false;
                return true;
            }
        }

        public int Rating
        {
            get
            {
                int r = 0;
                for (int i = 0; i < slots.Length; i++) if (slots[i] != null) r += slots[i].Rating;
                return r;
            }
        }

        public int Health => Get(PartSlot.Chassis) != null ? Get(PartSlot.Chassis).Health : 0;
        public int Energy => Get(PartSlot.Core) != null ? Get(PartSlot.Core).Energy : 0;
        public int Speed => Get(PartSlot.Legs) != null ? Get(PartSlot.Legs).SpeedMetersPerSecond : 0;
        public int Punch => Get(PartSlot.Arms) != null ? Get(PartSlot.Arms).Punch : 0;

        /// <summary>Damage of one shot or all pellets of a weapon slot with the tier multiplier.</summary>
        public double WeaponDamagePerShot(PartSlot slot)
        {
            PartDef p = Get(slot);
            if (p == null || !p.IsWeapon) return 0;
            WeaponDef w = WeaponCatalog.Get(p.weapon);
            if (w == null) return 0;
            return w.BaseDamagePerShot * PartRules.WeaponMultiplier(p.tier);
        }

        public static Mech Starter()
        {
            return AllTier(PartTier.Common);
        }

        public static Mech AllTier(PartTier tier)
        {
            var m = new Mech();
            m.Equip(new PartDef(PartSlot.Chassis, tier));
            m.Equip(new PartDef(PartSlot.Core, tier));
            m.Equip(new PartDef(PartSlot.Legs, tier));
            m.Equip(new PartDef(PartSlot.Arms, tier));
            m.Equip(new PartDef(PartSlot.WeaponL, tier, WeaponFamily.MachineGun));
            m.Equip(new PartDef(PartSlot.WeaponR, tier, WeaponFamily.ScatterCannon));
            return m;
        }

        public static Mech FromEquipped(string[] ids)
        {
            var m = new Mech();
            if (ids == null) return m;
            for (int i = 0; i < ids.Length && i < PartRules.SlotCount; i++)
            {
                if (PartRules.TryParsePart(ids[i], out PartDef part)) m.Equip(part);
            }
            return m;
        }
    }
}
