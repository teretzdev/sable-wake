// Personal weapons, gear, attachments and loadout (T32).
// Source: planning/Mechanics_and_Parts.md, planning/LootTables.md, design doc sections 7.1, 7.5, 7.6.
// Plain C#, no UnityEngine types. The loadout is stored as a simple text id list in the save.

using System;
using System.Collections.Generic;
using Breachline.Rules;

namespace Breachline.Data
{
    public class PersonalWeaponDef
    {
        public string key;
        public string name;
        public PartTier tier;
        public double damage;          // damage per pellet or shot
        public int pellets = 1;
        public double rate;            // shots per second
        public double range;           // metres
        public int magazine;           // 0 = melee, no ammo
        public double spreadDegrees;
        public double chargeSeconds;    // rail charge time, 0 when none
        public double projectileSpeed;  // m/s, 0 when hitscan
        public bool melee;

        public double DamagePerShot => damage * (pellets < 1 ? 1 : pellets);
        public bool NoAmmo => magazine <= 0;
    }

    public static class PersonalWeapons
    {
        public static readonly PersonalWeaponDef[] All = new PersonalWeaponDef[]
        {
            new PersonalWeaponDef { key = "pistol", name = "Pistol", tier = PartTier.Common, damage = 20, rate = 2, range = 30, magazine = 12 },
            new PersonalWeaponDef { key = "smg", name = "SMG", tier = PartTier.Common, damage = 12, rate = 8, range = 20, magazine = 30, spreadDegrees = 4 },
            new PersonalWeaponDef { key = "shotgun", name = "Shotgun", tier = PartTier.Uncommon, damage = 8, pellets = 5, rate = 0.9, range = 12, magazine = 6, spreadDegrees = 9 },
            new PersonalWeaponDef { key = "assault-rifle", name = "Assault Rifle", tier = PartTier.Uncommon, damage = 16, rate = 6, range = 35, magazine = 30, spreadDegrees = 2 },
            new PersonalWeaponDef { key = "marksman-rifle", name = "Marksman Rifle", tier = PartTier.Rare, damage = 55, rate = 1.2, range = 60, magazine = 10 },
            new PersonalWeaponDef { key = "rail-rifle", name = "Rail Rifle", tier = PartTier.Rare, damage = 120, rate = 0.35, range = 80, magazine = 5, chargeSeconds = 1.0 },
            new PersonalWeaponDef { key = "plasma-cutter", name = "Plasma Cutter", tier = PartTier.Epic, damage = 70, rate = 1.0, range = 30, magazine = 12, projectileSpeed = 40 },
            new PersonalWeaponDef { key = "siege-hammer", name = "Siege Hammer", tier = PartTier.Epic, damage = 180, rate = 0.7, range = 3, magazine = 0, melee = true },
        };

        public const int ReserveMagazines = 3;
        public const double ReloadSeconds = 1.5;
        public const int AmmoBagMagazines = 2;

        public static PersonalWeaponDef Find(string key)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].key == key) return All[i];
            return null;
        }

        public static PersonalWeaponDef Default => All[0]; // Pistol C
    }

    public enum GearSlot { Attachment, Armor, Rig, Consumable }

    public class GearDef
    {
        public string key;
        public string name;
        public GearSlot slot;
        public PartTier tier;
        public int slots = 1;          // bag slots
        public int armorHp;            // max HP while worn (base 100)
        public int rigSlots;           // extra bag slots while worn
        public double rangeBonus;      // scope
        public double fireRateBonus;   // grip
        public double hearRange;       // suppressor: gunfire heard within this range
        public int healHp;             // medkit
        public double holdSeconds;     // medkit hold
        public int ammoMagazines;      // Ammo C
        public int shieldHp;           // shield belt
        public double shieldRecharge;  // seconds without damage
        public int grenadeDamage;
        public double grenadeRadius;
        public double grenadeFuse;
        public double grenadeSpeed;
    }

    public static class GearCatalog
    {
        public const int BaseHp = 100;
        public const int BaseBag = 8;
        public const double DefaultHearRange = 25;

        public static readonly GearDef[] All = BuildAll();

        static GearDef[] BuildAll()
        {
            var list = new List<GearDef>();
            // Armor plates: max HP 125 / 150 / 180 / 220 (base 100).
            list.Add(Gear("armor-plate-c", "Armor Plate C", GearSlot.Armor, PartTier.Common, 125));
            list.Add(Gear("armor-plate-u", "Armor Plate U", GearSlot.Armor, PartTier.Uncommon, 150));
            list.Add(Gear("armor-plate-r", "Armor Plate R", GearSlot.Armor, PartTier.Rare, 180));
            list.Add(Gear("armor-plate-e", "Armor Plate E", GearSlot.Armor, PartTier.Epic, 220));
            // Backpack rigs: +2 / +3 / +4 bag slots.
            list.Add(Rig("backpack-rig-c", "Backpack Rig C", PartTier.Common, 2));
            list.Add(Rig("backpack-rig-u", "Backpack Rig U", PartTier.Uncommon, 3));
            list.Add(Rig("backpack-rig-r", "Backpack Rig R", PartTier.Rare, 4));
            // Attachments: Scope, Grip, Suppressor at C / U / R.
            double[] scope = { 0.20, 0.35, 0.50 };
            double[] grip = { 0.10, 0.15, 0.20 };
            double[] hear = { 15, 10, 5 };
            PartTier[] tiers = { PartTier.Common, PartTier.Uncommon, PartTier.Rare };
            string[] tierKeys = { "c", "u", "r" };
            string[] tierNames = { "C", "U", "R" };
            for (int i = 0; i < 3; i++)
            {
                var s = Gear("scope-" + tierKeys[i], "Scope " + tierNames[i], GearSlot.Attachment, tiers[i]);
                s.rangeBonus = scope[i];
                list.Add(s);
                var g = Gear("grip-" + tierKeys[i], "Grip " + tierNames[i], GearSlot.Attachment, tiers[i]);
                g.fireRateBonus = grip[i];
                list.Add(g);
                var sup = Gear("suppressor-" + tierKeys[i], "Suppressor " + tierNames[i], GearSlot.Attachment, tiers[i]);
                sup.hearRange = hear[i];
                list.Add(sup);
            }
            // Ammo, medkits, grenade, shield belt.
            var ammo = Gear("ammo-c", "Ammo C", GearSlot.Consumable, PartTier.Common);
            ammo.ammoMagazines = PersonalWeapons.AmmoBagMagazines;
            list.Add(ammo);

            var medC = Gear("medkit-c", "Medkit C", GearSlot.Consumable, PartTier.Common);
            medC.healHp = 50; medC.holdSeconds = 2;
            list.Add(medC);
            var medU = Gear("medkit-u", "Medkit U", GearSlot.Consumable, PartTier.Uncommon);
            medU.healHp = 100; medU.holdSeconds = 2;
            list.Add(medU);

            var grenade = Gear("grenade-u", "Grenade U", GearSlot.Consumable, PartTier.Uncommon);
            grenade.grenadeDamage = 120; grenade.grenadeRadius = 4; grenade.grenadeFuse = 3; grenade.grenadeSpeed = 20;
            list.Add(grenade);

            var shield = Gear("shield-belt-r", "Shield Belt R", GearSlot.Consumable, PartTier.Rare);
            shield.shieldHp = 50; shield.shieldRecharge = 6;
            list.Add(shield);

            return list.ToArray();
        }

        static GearDef Gear(string key, string name, GearSlot slot, PartTier tier, int armorHp = 0)
        {
            return new GearDef { key = key, name = name, slot = slot, tier = tier, armorHp = armorHp };
        }

        static GearDef Rig(string key, string name, PartTier tier, int rigSlots)
        {
            return new GearDef { key = key, name = name, slot = GearSlot.Rig, tier = tier, rigSlots = rigSlots };
        }

        public static GearDef Find(string key)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].key == key) return All[i];
            return null;
        }

        public static int Count => All.Length;

        /// <summary>Attachment fitted to a weapon: matches by prefix (scope / grip / suppressor) and tier.</summary>
        public static GearDef Attachment(string kind, PartTier tier)
        {
            string key = kind + "-" + PartRules.TierKey(tier);
            if (key.EndsWith("common")) key = kind + "-c";
            else if (key.EndsWith("uncommon")) key = kind + "-u";
            else if (key.EndsWith("rare")) key = kind + "-r";
            return Find(key);
        }

        /// <summary>Carry slots of an item kind (design doc section 7.1).</summary>
        public static int SlotSize(string kind)
        {
            switch (kind)
            {
                case "card": return 1;
                case "gear": return 1;
                case "blueprint": return 1;
                case "fuel": return 1;
                case "arms": return 2;
                case "core": return 2;
                case "personal-weapon": return 2;
                case "mech-weapon": return 2;
                case "chassis": return 3;
                case "legs": return 3;
                default: return 1;
            }
        }
    }

    /// <summary>Raid loadout: weapon (1), optional attachment, armor (worn), rig (worn), up to 2 cards, bring list.</summary>
    public class Loadout
    {
        public const int MaxCards = 2;
        public const int MaxBring = 4;

        public string weaponKey;
        public string attachmentKey;
        public string armorKey;
        public string rigKey;
        public List<string> cards = new List<string>();
        public List<string> bring = new List<string>();

        public PersonalWeaponDef Weapon => PersonalWeapons.Find(weaponKey);
        public GearDef Attachment => GearCatalog.Find(attachmentKey);
        public GearDef Armor => GearCatalog.Find(armorKey);
        public GearDef Rig => GearCatalog.Find(rigKey);

        public int MaxHp => Armor != null && Armor.armorHp > 0 ? Armor.armorHp : GearCatalog.BaseHp;
        public int BagCapacity => GearCatalog.BaseBag + (Rig != null ? Rig.rigSlots : 0);
        public double RangeMultiplier => Attachment != null && Attachment.slot == GearSlot.Attachment ? 1.0 + Attachment.rangeBonus : 1.0;
        public double FireRateMultiplier => Attachment != null && Attachment.slot == GearSlot.Attachment ? 1.0 + Attachment.fireRateBonus : 1.0;
        public double HeardRange => Attachment != null && Attachment.hearRange > 0 ? Attachment.hearRange : GearCatalog.DefaultHearRange;

        /// <summary>Default loadout: Pistol C + Armor Plate C when owned (design doc section 7.1).</summary>
        public static Loadout Default()
        {
            return new Loadout { weaponKey = "pistol", armorKey = "armor-plate-c" };
        }

        /// <summary>A raid needs a weapon. Returns the block message, or empty when ready.</summary>
        public string Validate()
        {
            if (Weapon == null) return "Pick a weapon";
            if (cards.Count > MaxCards) return "Too many cards";
            return "";
        }

        public bool IsValid => Validate().Length == 0;

        /// <summary>Loadout text form for the save: key=value pairs joined by ';'.</summary>
        public string ToSaveString()
        {
            var parts = new List<string>();
            if (!string.IsNullOrEmpty(weaponKey)) parts.Add("weapon=" + weaponKey);
            if (!string.IsNullOrEmpty(attachmentKey)) parts.Add("attachment=" + attachmentKey);
            if (!string.IsNullOrEmpty(armorKey)) parts.Add("armor=" + armorKey);
            if (!string.IsNullOrEmpty(rigKey)) parts.Add("rig=" + rigKey);
            if (cards.Count > 0) parts.Add("cards=" + string.Join(",", cards));
            if (bring.Count > 0) parts.Add("bring=" + string.Join(",", bring));
            return string.Join(";", parts);
        }

        public static Loadout FromSaveString(string raw)
        {
            var l = new Loadout();
            if (string.IsNullOrEmpty(raw)) return l;
            string[] bits = raw.Split(';');
            for (int i = 0; i < bits.Length; i++)
            {
                int eq = bits[i].IndexOf('=');
                if (eq <= 0) continue;
                string key = bits[i].Substring(0, eq);
                string val = bits[i].Substring(eq + 1);
                switch (key)
                {
                    case "weapon": l.weaponKey = val; break;
                    case "attachment": l.attachmentKey = val; break;
                    case "armor": l.armorKey = val; break;
                    case "rig": l.rigKey = val; break;
                    case "cards": l.cards.AddRange(SplitList(val)); break;
                    case "bring": l.bring.AddRange(SplitList(val)); break;
                }
            }
            return l;
        }

        static IEnumerable<string> SplitList(string val)
        {
            if (string.IsNullOrEmpty(val)) yield break;
            string[] bits = val.Split(',');
            for (int i = 0; i < bits.Length; i++) if (bits[i].Length > 0) yield return bits[i];
        }
    }
}

namespace Breachline.Garage
{
    using Breachline.Data;

    public class LoadoutModel
    {
        public SaveData state;
        public Loadout loadout;

        public static readonly string[] BringKeys = { "ammo-c", "medkit-c", "medkit-u", "grenade-u", "shield-belt-r" };
        public static readonly CardType[] CardTypes =
        {
            CardType.Armory, CardType.MotorPool, CardType.SecondaryVault, CardType.PrimaryVault,
        };
        public static readonly string[] CardKeys =
        {
            RaidRules.CardKey(CardType.Armory), RaidRules.CardKey(CardType.MotorPool),
            RaidRules.CardKey(CardType.SecondaryVault), RaidRules.CardKey(CardType.PrimaryVault),
        };
        public static readonly string[] CardNames = { "Armory Card", "Motor Pool Card", "Secondary Vault Card", "Primary Vault Card" };

        public LoadoutModel(SaveData save)
        {
            state = save ?? SaveRules.NewGame();
            loadout = LoadFrom(state);
        }

        /// <summary>Saved loadout, or the default (Pistol C + Armor Plate C when owned).</summary>
        public static Loadout LoadFrom(SaveData save)
        {
            Loadout l = null;
            if (save != null && save.stash != null && !string.IsNullOrEmpty(save.stash.loadout))
                l = Loadout.FromSaveString(save.stash.loadout);
            if (l == null) l = new Loadout();
            if (l.Weapon == null)
            {
                bool ownsPistol = HasGear(save, "pistol");
                l.weaponKey = ownsPistol ? "pistol" : "";
            }
            if (string.IsNullOrEmpty(l.armorKey) && HasGear(save, "armor-plate-c")) l.armorKey = "armor-plate-c";
            return l;
        }

        public static bool HasGear(SaveData save, string key)
        {
            return save != null && save.stash != null && save.stash.gear != null && save.stash.gear.Contains(key);
        }

        public static bool HasCard(SaveData save, int cardType)
        {
            return save != null && save.stash != null && save.stash.cards != null
                && save.stash.cards.Contains(RaidRules.CardKey((CardType)cardType));
        }

        public List<string> OwnedWeapons()
        {
            var list = new List<string>();
            for (int i = 0; i < PersonalWeapons.All.Length; i++)
            {
                string key = PersonalWeapons.All[i].key;
                if (key == loadout.weaponKey || HasGear(state, key)) list.Add(key);
            }
            return list;
        }

        public List<string> OwnedAttachments()
        {
            var list = new List<string>();
            for (int i = 0; i < GearCatalog.All.Length; i++)
            {
                GearDef g = GearCatalog.All[i];
                if (g.slot != GearSlot.Attachment) continue;
                if (g.key == loadout.attachmentKey || HasGear(state, g.key)) list.Add(g.key);
            }
            return list;
        }

        public List<string> OwnedArmor()
        {
            var list = new List<string>();
            for (int i = 0; i < GearCatalog.All.Length; i++)
            {
                GearDef g = GearCatalog.All[i];
                if (g.slot != GearSlot.Armor) continue;
                if (g.key == loadout.armorKey || HasGear(state, g.key)) list.Add(g.key);
            }
            return list;
        }

        public List<string> OwnedRigs()
        {
            var list = new List<string>();
            for (int i = 0; i < GearCatalog.All.Length; i++)
            {
                GearDef g = GearCatalog.All[i];
                if (g.slot != GearSlot.Rig) continue;
                if (g.key == loadout.rigKey || HasGear(state, g.key)) list.Add(g.key);
            }
            return list;
        }

        // ----- Pickers (click again to clear an optional slot) -----

        public bool SelectWeapon(string key)
        {
            if (PersonalWeapons.Find(key) == null || !(key == loadout.weaponKey || HasGear(state, key))) return false;
            loadout.weaponKey = key;
            return true;
        }

        public bool SelectAttachment(string key)
        {
            if (loadout.attachmentKey == key) { loadout.attachmentKey = ""; return true; }
            GearDef g = GearCatalog.Find(key);
            if (g == null || g.slot != GearSlot.Attachment) return false;
            if (!(key == loadout.attachmentKey || HasGear(state, key))) return false;
            loadout.attachmentKey = key;
            return true;
        }

        public bool SelectArmor(string key)
        {
            GearDef g = GearCatalog.Find(key);
            if (g == null || g.slot != GearSlot.Armor) return false;
            loadout.armorKey = loadout.armorKey == key ? "" : key;
            return true;
        }

        public bool SelectRig(string key)
        {
            GearDef g = GearCatalog.Find(key);
            if (g == null || g.slot != GearSlot.Rig) return false;
            loadout.rigKey = loadout.rigKey == key ? "" : key;
            return true;
        }

        /// <summary>Card picker: up to 2 cards, only ones owned in the stash.</summary>
        public bool ToggleCard(int index, out string message)
        {
            if (index < 0 || index >= CardTypes.Length) { message = "Unknown card"; return false; }
            CardType cardType = CardTypes[index];
            string key = RaidRules.CardKey(cardType);
            if (loadout.cards.Contains(key))
            {
                loadout.cards.Remove(key);
                message = "Removed " + CardNames[index];
                return true;
            }
            if (!HasCard(state, (int)cardType)) { message = "No " + CardNames[index]; return false; }
            if (loadout.cards.Count >= Loadout.MaxCards) { message = "Bring cards: up to 2"; return false; }
            loadout.cards.Add(key);
            message = "Bringing " + CardNames[index];
            return true;
        }

        public bool ToggleBring(string gearKey, out string message)
        {
            GearDef g = GearCatalog.Find(gearKey);
            if (g == null) { message = "Unknown item"; return false; }
            if (loadout.bring.Contains(gearKey))
            {
                loadout.bring.Remove(gearKey);
                message = "Removed " + g.name;
                return true;
            }
            if (!HasGear(state, gearKey)) { message = "No " + g.name; return false; }
            if (loadout.bring.Count >= Loadout.MaxBring) { message = "Bring list is full"; return false; }
            loadout.bring.Add(gearKey);
            message = "Bringing " + g.name;
            return true;
        }

        public string Status()
        {
            string block = loadout.Validate();
            if (block.Length > 0) return block;
            return "HP " + loadout.MaxHp + "   BAG " + loadout.BagCapacity + "   RANGE x" + loadout.RangeMultiplier.ToString("0.00")
                + "   RATE x" + loadout.FireRateMultiplier.ToString("0.00") + "   HEARD " + loadout.HeardRange + " m";
        }

        public void SaveToStash()
        {
            if (state.stash == null) state.stash = new StashData();
            state.stash.loadout = loadout.ToSaveString();
        }
    }
}
