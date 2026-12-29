// Raid loop helpers (T21): carried items, the bag, door holds, map pings, loot rolls and pad types.
// Plain C# on top of Assets/Scripts/Rules (no UnityEngine types). RaidMission and RaidHud are the view.

using System;
using System.Collections.Generic;
using Breachline.Data;
using Breachline.Garage;
using Breachline.Rules;

namespace Breachline.Raid
{
    public enum RaidItemKind { Part, Card, Gear, Blueprint, FuelCell, Weapon }

    /// <summary>One item in the raid bag. slots is the bag cost; heavy parts slow the pilot.</summary>
    public class CarriedItem
    {
        public string id;
        public string label;
        public int slots = 1;
        public bool heavy;
        public RaidItemKind kind;
        public string cardKey;
        public string partId;
        public string gearId;
        public string blueprintId;

        public static CarriedItem Card(CardType type)
        {
            return new CarriedItem
            {
                id = RaidRules.CardKey(type),
                label = RaidActions.CardLabel(type),
                slots = RaidRules.CardSlots,
                kind = RaidItemKind.Card,
                cardKey = RaidRules.CardKey(type),
            };
        }

        public static CarriedItem Part(PartDef part)
        {
            if (part == null) return null;
            string id = PartRules.PartId(part);
            return new CarriedItem
            {
                id = id,
                label = RaidActions.PartLabel(part),
                slots = RaidActions.PartSlots(part.slot),
                heavy = RaidActions.PartHeavy(part.slot),
                kind = RaidItemKind.Part,
                partId = id,
            };
        }

        public static CarriedItem Blueprint(BlueprintDef bp)
        {
            if (bp == null) return null;
            return new CarriedItem
            {
                id = bp.Id,
                label = bp.Name,
                slots = 1,
                kind = RaidItemKind.Blueprint,
                blueprintId = bp.Id,
            };
        }

        public static CarriedItem Gear(string id, string label)
        {
            return new CarriedItem
            {
                id = id,
                label = label,
                slots = 1,
                kind = RaidItemKind.Gear,
                gearId = id,
            };
        }

        public static CarriedItem Weapon(string id, string label)
        {
            return new CarriedItem
            {
                id = id,
                label = label,
                slots = 2,
                kind = RaidItemKind.Weapon,
                gearId = id,
            };
        }

        public static CarriedItem Fuel()
        {
            return new CarriedItem
            {
                id = "fuel-cell",
                label = "Fuel cell",
                slots = 1,
                kind = RaidItemKind.FuelCell,
            };
        }
    }

    /// <summary>Carried items, scrap and the 8-slot bag (Raid.md, LootTables.md).</summary>
    public class RaidInventory
    {
        public const string BagFullMessage = "Bag full";

        public readonly Bag bag = new Bag();
        public readonly List<CarriedItem> items = new List<CarriedItem>();
        public int scrap;
        public RaidKit kit;

        public int HeavyCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < items.Count; i++) if (items[i] != null && items[i].heavy) n++;
                return n;
            }
        }

        /// <summary>Raid move speed multiplier from heavy parts (8% each).</summary>
        public double SpeedMultiplier => RaidRules.MoveSpeedMultiplier(HeavyCount);

        public bool TryAdd(CarriedItem item, out string message)
        {
            message = "";
            if (item == null) { message = "Nothing to take"; return false; }
            if (!bag.Add(item.slots))
            {
                message = BagFullMessage;
                return false;
            }
            items.Add(item);
            return true;
        }

        public bool Drop(int index)
        {
            if (index < 0 || index >= items.Count) return false;
            CarriedItem item = items[index];
            items.RemoveAt(index);
            bag.Remove(item.slots);
            return true;
        }

        public bool HasCard(CardType type)
        {
            string key = RaidRules.CardKey(type);
            for (int i = 0; i < items.Count; i++)
                if (items[i].kind == RaidItemKind.Card && items[i].cardKey == key) return true;
            return false;
        }

        public List<CardType> Cards()
        {
            var list = new List<CardType>();
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].kind != RaidItemKind.Card) continue;
                if (RaidRules.TryParseCard(items[i].cardKey, out CardType t)) list.Add(t);
            }
            return list;
        }

        /// <summary>Use one matching card for a door. Returns false when the card is not carried.</summary>
        public bool UseCard(CardType type)
        {
            string key = RaidRules.CardKey(type);
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].kind == RaidItemKind.Card && items[i].cardKey == key)
                {
                    Drop(i);
                    return true;
                }
            }
            return false;
        }

        public void Clear()
        {
            items.Clear();
            bag.Clear();
            scrap = 0;
        }
    }

    /// <summary>Hold-to-open progress for one door (hold F). Release resets the hold.</summary>
    public class HoldAction
    {
        public double required;
        public double progress;

        public bool IsActive => required > 0;
        public double Fraction => required > 0 ? Math.Min(1.0, progress / required) : 0;

        public void Begin(double seconds)
        {
            required = seconds < 0 ? 0 : seconds;
            progress = 0;
        }

        public void Reset()
        {
            required = 0;
            progress = 0;
        }

        /// <summary>Advance the hold. Returns true on the call that completes it; then it resets.</summary>
        public bool Tick(double dt, bool holding)
        {
            if (required <= 0) return false;
            if (!holding)
            {
                progress = 0;
                return false;
            }
            if (dt > 0) progress += dt;
            if (progress >= required - 1e-9)
            {
                required = 0;
                progress = 0;
                return true;
            }
            return false;
        }
    }

    /// <summary>Rolled contents of one loot container.</summary>
    public class LootContents
    {
        public readonly List<CarriedItem> items = new List<CarriedItem>();
        public int scrap;
    }

    public static class RaidActions
    {
        public const double ContainerReachMeters = 3.0;
        public const double DoorReachMeters = 2.8;
        public const double ExfilZoneMeters = 3.0;
        public const double SideRoomRevealMeters = 20.0;

        public static string CardLabel(CardType type)
        {
            switch (type)
            {
                case CardType.PrimaryVault: return "Primary Vault Card";
                case CardType.SecondaryVault: return "Secondary Vault Card";
                case CardType.Armory: return "Armory Card";
                default: return "Motor Pool Card";
            }
        }

        public static string RoomLabel(RaidRoomType type)
        {
            switch (type)
            {
                case RaidRoomType.PrimaryVault: return "Primary Vault";
                case RaidRoomType.SecondaryVault: return "Secondary Vault";
                case RaidRoomType.Armory: return "Armory";
                case RaidRoomType.MotorPool: return "Motor Pool";
                default: return "Side Room";
            }
        }

        /// <summary>Goblin Town trait: 2 side rooms are always trader stalls. Takes the first stallCount rolled side rooms.</summary>
        public static List<int> TraderStallRooms(IList<int> sideRoomSpots, int stallCount)
        {
            var list = new List<int>();
            if (sideRoomSpots == null || stallCount <= 0) return list;
            for (int i = 0; i < sideRoomSpots.Count && list.Count < stallCount; i++) list.Add(sideRoomSpots[i]);
            return list;
        }

        /// <summary>Bag slot cost by mech part slot (Mechanics_and_Parts.md, Raid.md).</summary>
        public static int PartSlots(PartSlot slot)
        {
            switch (slot)
            {
                case PartSlot.Chassis: return 3;
                case PartSlot.Legs: return 3;
                case PartSlot.Arms: return 2;
                case PartSlot.Core: return 2;
                default: return 2; // weapon L / R
            }
        }

        /// <summary>Heavy mech parts slow the pilot by 8% each.</summary>
        public static bool PartHeavy(PartSlot slot)
        {
            return slot == PartSlot.Chassis || slot == PartSlot.Legs
                || slot == PartSlot.WeaponL || slot == PartSlot.WeaponR;
        }

        public static string PartLabel(PartDef part)
        {
            if (part == null) return "";
            string tier;
            switch (part.tier)
            {
                case PartTier.Common: tier = "Common"; break;
                case PartTier.Uncommon: tier = "Uncommon"; break;
                case PartTier.Rare: tier = "Rare"; break;
                default: tier = "Epic"; break;
            }
            if (part.IsWeapon)
            {
                WeaponDef def = WeaponCatalog.Get(part.weapon);
                return tier + " " + (def != null ? def.name : "Weapon");
            }
            switch (part.slot)
            {
                case PartSlot.Chassis: return tier + " Chassis";
                case PartSlot.Core: return tier + " Core";
                case PartSlot.Legs: return tier + " Legs";
                default: return tier + " Arms";
            }
        }

        public static double DoorHoldSeconds(RaidRoomType type)
        {
            return RaidRules.RoomHoldSeconds(type);
        }

        /// <summary>Prompt for a closed door: "Need [card]" or "Hold F to open".</summary>
        public static string DoorPrompt(RaidRoomType type, RaidInventory inv)
        {
            if (RaidRules.IsOpenRoom(type)) return "";
            if (!RaidRules.TryCardForRoom(type, out CardType card)) return "";
            if (inv == null || !inv.HasCard(card)) return "Need " + CardLabel(card);
            return "Hold F to open " + RoomLabel(type) + " (" + (int)RaidRules.RoomHoldSeconds(type) + " s)";
        }

        /// <summary>A carried card pings every matching closed door (section 4.3).</summary>
        public static bool DoorPinged(RaidRoomType type, RaidInventory inv)
        {
            if (inv == null || RaidRules.IsOpenRoom(type)) return false;
            if (!RaidRules.TryCardForRoom(type, out CardType card)) return false;
            return inv.HasCard(card);
        }

        public static bool SideRoomRevealed(double distanceMeters)
        {
            return distanceMeters <= SideRoomRevealMeters + 1e-9;
        }
    }

    /// <summary>Exfil pad types rolled at mission start (Step 9): hot nearest the vault, quiet farthest, standard third.</summary>
    public static class RaidPadRules
    {
        /// <summary>Returns int[3] = { standardPadIndex, quietPadIndex, hotPadIndex }.</summary>
        public static int[] RollPadTypes(IList<MapSpot> pads, IList<MapSpot> spots, MissionRoll roll)
        {
            int[] result = { 0, 1, 2 };
            if (pads == null || pads.Count < 3 || spots == null || roll == null) return result;
            if (roll.primarySpot < 0 || roll.primarySpot >= spots.Count) return result;
            MapSpot primary = spots[roll.primarySpot];
            MapSpot secondary = roll.secondarySpots.Count > 0 ? spots[roll.secondarySpots[0]] : primary;

            int hot = 0;
            double hotDistance = double.MaxValue;
            for (int i = 0; i < 3; i++)
            {
                double d = RaidMapRules.Distance(pads[i], primary);
                if (d < hotDistance) { hotDistance = d; hot = i; }
            }

            int quiet = -1;
            double quietScore = -1;
            for (int i = 0; i < 3; i++)
            {
                if (i == hot) continue;
                double d1 = RaidMapRules.Distance(pads[i], primary);
                double d2 = RaidMapRules.Distance(pads[i], secondary);
                double score = Math.Min(d1, d2); // farthest from both vaults
                if (score > quietScore) { quietScore = score; quiet = i; }
            }

            int standard = 3 - hot - quiet;
            result[0] = standard;
            result[1] = quiet;
            result[2] = hot;
            return result;
        }
    }

    /// <summary>Loot rolls for the Phase B raid rooms (T21, LootTables.md section 7.4 and placeholders).</summary>
    public static class RaidLootRoller
    {
        // Bonus scrap value is not given in the table: these ranges are a guess.
        public const int PrimaryBonusScrapMin = 100;
        public const int PrimaryBonusScrapMax = 200;
        public const int SecondaryFillScrapMin = 50;
        public const int SecondaryFillScrapMax = 100;

        public static LootContents RollRoom(RaidRoomType type, Rng rng)
        {
            if (rng == null) return new LootContents();
            switch (type)
            {
                case RaidRoomType.PrimaryVault: return RollPrimary(rng);
                case RaidRoomType.SecondaryVault: return RollSecondary(rng);
                case RaidRoomType.Armory: return RollArmory(rng);
                case RaidRoomType.MotorPool: return RollMotorPool(rng);
                default: return RollSideRoom(rng);
            }
        }

        public static LootContents RollPrimary(Rng rng)
        {
            var c = new LootContents();
            LootEntry top = RaidLootRules.PrimaryTop.Roll(rng);
            if (top != null) ApplyPrimaryTop(top.id, rng, c);
            for (int i = 0; i < RaidLootRules.PrimaryBonusRolls; i++)
            {
                LootEntry e = RaidLootRules.PrimaryBonus.Roll(rng);
                if (e != null) ApplyPrimaryBonus(e.id, rng, c);
            }
            c.scrap = RaidLootRules.RollPrimaryScrap(rng);
            return c;
        }

        public static LootContents RollSecondary(Rng rng)
        {
            var c = new LootContents();
            LootEntry main = RaidLootRules.SecondaryMain.Roll(rng);
            if (main != null) ApplySecondaryMain(main.id, rng, c);
            for (int i = 0; i < RaidLootRules.SecondaryFillRolls; i++)
            {
                LootEntry e = RaidLootRules.SecondaryFill.Roll(rng);
                if (e != null) ApplySecondaryFill(e.id, rng, c);
            }
            c.scrap = RaidLootRules.RollSecondaryScrap(rng);
            return c;
        }

        public static LootContents RollArmory(Rng rng)
        {
            var c = new LootContents();
            for (int i = 0; i < RaidLootRules.ArmoryPlaceholderArmorCount; i++)
                c.items.Add(CarriedItem.Gear("armor-plate:uncommon", "Armor Plate U"));
            for (int i = 0; i < RaidLootRules.ArmoryPlaceholderCardCount; i++)
                c.items.Add(CarriedItem.Card(CardType.Armory));
            c.scrap = rng.Range(RaidLootRules.ArmoryPlaceholderScrapMin, RaidLootRules.ArmoryPlaceholderScrapMax + 1);
            return c;
        }

        public static LootContents RollMotorPool(Rng rng)
        {
            var c = new LootContents();
            PartTier tier = RollMotorPoolTier(rng);
            c.items.Add(CarriedItem.Part(RandomMechPart(rng, tier)));
            c.items.Add(CarriedItem.Fuel());
            c.scrap = rng.Range(RaidLootRules.MotorPoolPlaceholderScrapMin, RaidLootRules.MotorPoolPlaceholderScrapMax + 1);
            return c;
        }

        public static LootContents RollSideRoom(Rng rng)
        {
            var c = new LootContents();
            c.scrap = rng.Range(RaidLootRules.SideRoomPlaceholderScrapMin, RaidLootRules.SideRoomPlaceholderScrapMax + 1);
            if (rng.Chance(RaidLootRules.SideRoomPlaceholderCardChance))
                c.items.Add(CarriedItem.Card((CardType)rng.Range(0, RaidRules.CardTypeCount)));
            return c;
        }

        /// <summary>Loose crate (section 4.2): 30-80 scrap, 30% Ammo C, 15% common gear, 3% any card.</summary>
        public static LootContents RollCrate(Rng rng)
        {
            var c = new LootContents();
            if (rng == null) return c;
            c.scrap = rng.Range(RaidLootRules.CrateScrapMin, RaidLootRules.CrateScrapMax + 1);
            if (rng.Chance(RaidLootRules.CrateAmmoChance)) c.items.Add(CarriedItem.Gear("ammo-c", "Ammo C"));
            if (rng.Chance(RaidLootRules.CrateCommonGearChance)) c.items.Add(RollCommonGear(rng));
            if (rng.Chance(RaidLootRules.CrateCardChance)) c.items.Add(CarriedItem.Card((CardType)rng.Range(0, RaidRules.CardTypeCount)));
            return c;
        }

        /// <summary>Common gear roll: Armor Plate C 50%; else Scope C, Suppressor C or Grip C at equal odds.</summary>
        public static CarriedItem RollCommonGear(Rng rng)
        {
            if (rng == null) return null;
            if (rng.Chance(RaidLootRules.CommonGearArmorPlateShare)) return CarriedItem.Gear("armor-plate-c", "Armor Plate C");
            switch (rng.Range(0, 3))
            {
                case 0: return CarriedItem.Gear("scope-c", "Scope C");
                case 1: return CarriedItem.Gear("suppressor-c", "Suppressor C");
                default: return CarriedItem.Gear("grip-c", "Grip C");
            }
        }

        public static PartTier RollMotorPoolTier(Rng rng)
        {
            double r = rng.Next01();
            if (r < RaidLootRules.MotorPoolPlaceholderUncommon) return PartTier.Uncommon;
            if (r < RaidLootRules.MotorPoolPlaceholderUncommon + RaidLootRules.MotorPoolPlaceholderRare) return PartTier.Rare;
            return PartTier.Epic;
        }

        /// <summary>Random mech part: chassis, core, legs, arms or mech weapon at equal odds.</summary>
        public static PartDef RandomMechPart(Rng rng, PartTier tier)
        {
            int kind = rng.Range(0, 5);
            switch (kind)
            {
                case 0: return new PartDef(PartSlot.Chassis, tier);
                case 1: return new PartDef(PartSlot.Core, tier);
                case 2: return new PartDef(PartSlot.Legs, tier);
                case 3: return new PartDef(PartSlot.Arms, tier);
                default:
                    PartSlot slot = rng.Chance(0.5) ? PartSlot.WeaponL : PartSlot.WeaponR;
                    WeaponFamily family = rng.Chance(0.5) ? WeaponFamily.MachineGun : WeaponFamily.ScatterCannon;
                    return new PartDef(slot, tier, family);
            }
        }

        static void ApplyPrimaryTop(string id, Rng rng, LootContents c)
        {
            switch (id)
            {
                case "blueprint":
                    {
                        PartTier tier = RaidLootRules.RollBlueprintTier(rng, RaidLootRules.BlueprintTopRareShare);
                        BlueprintDef bp = BlueprintRules.Roll(rng, tier);
                        if (bp != null) c.items.Add(CarriedItem.Blueprint(bp));
                        break;
                    }
                case "epic-core-chassis":
                    {
                        PartSlot slot = rng.Chance(0.5) ? PartSlot.Core : PartSlot.Chassis;
                        c.items.Add(CarriedItem.Part(new PartDef(slot, PartTier.Epic)));
                        break;
                    }
                case "epic-personal-weapon":
                    {
                        bool plasma = rng.Chance(0.5);
                        c.items.Add(CarriedItem.Weapon(plasma ? "plasma-cutter" : "siege-hammer",
                            plasma ? "Plasma Cutter E" : "Siege Hammer E"));
                        break;
                    }
                case "primary-card":
                    c.items.Add(CarriedItem.Card(CardType.PrimaryVault));
                    break;
            }
        }

        static void ApplyPrimaryBonus(string id, Rng rng, LootContents c)
        {
            switch (id)
            {
                case "rare-mech-part":
                    c.items.Add(CarriedItem.Part(RandomMechPart(rng, PartTier.Rare)));
                    break;
                case "rare-personal-weapon":
                    c.items.Add(CarriedItem.Weapon("marksman-rifle", "Marksman Rifle R"));
                    break;
                case "rare-gear":
                    c.items.Add(CarriedItem.Gear("shield-belt:rare", "Shield Belt R"));
                    break;
                case "primary-card":
                    c.items.Add(CarriedItem.Card(CardType.PrimaryVault));
                    break;
                case "secondary-card":
                    c.items.Add(CarriedItem.Card(CardType.SecondaryVault));
                    break;
                case "scrap":
                    c.scrap += rng.Range(PrimaryBonusScrapMin, PrimaryBonusScrapMax + 1);
                    break;
            }
        }

        static void ApplySecondaryMain(string id, Rng rng, LootContents c)
        {
            switch (id)
            {
                case "rare-mech-part":
                    c.items.Add(CarriedItem.Part(RandomMechPart(rng, PartTier.Rare)));
                    break;
                case "rare-weapon":
                    c.items.Add(CarriedItem.Weapon("marksman-rifle", "Marksman Rifle R"));
                    break;
                case "rare-gear":
                    c.items.Add(CarriedItem.Gear("shield-belt:rare", "Shield Belt R"));
                    break;
                case "secondary-card":
                    c.items.Add(CarriedItem.Card(CardType.SecondaryVault));
                    break;
            }
        }

        static void ApplySecondaryFill(string id, Rng rng, LootContents c)
        {
            switch (id)
            {
                case "uncommon-gear":
                    c.items.Add(CarriedItem.Gear("armor-plate:uncommon", "Armor Plate U"));
                    break;
                case "uncommon-weapon":
                    c.items.Add(CarriedItem.Weapon("shotgun", "Shotgun U"));
                    break;
                case "fuel-cell":
                    c.items.Add(CarriedItem.Fuel());
                    break;
                case "secondary-card":
                    c.items.Add(CarriedItem.Card(CardType.SecondaryVault));
                    break;
                case "scrap":
                    c.scrap += rng.Range(SecondaryFillScrapMin, SecondaryFillScrapMax + 1);
                    break;
            }
        }
    }

    /// <summary>Save transitions for a raid: entry, bring-in cards, exfil and loss (SaveSystem.md, Raid.md).</summary>
    public static class RaidBringIn
    {
        /// <summary>Spend 1 fuel cell and bring up to 2 cards from the stash into the bag.</summary>
        public static bool TryEnterRaid(SaveData save, RaidInventory inv, IList<CardType> bringCards, out string message)
        {
            message = "";
            if (save == null) { message = "No save"; return false; }
            if (!GarageRules.TryEnterRaid(save))
            {
                message = "Need " + RaidRules.EntryFuelCells + " fuel cell";
                return false;
            }
            if (inv == null) return true;
            if (bringCards != null)
            {
                int brought = 0;
                for (int i = 0; i < bringCards.Count && brought < RaidRules.MaxBringInCards; i++)
                {
                    if (BringCard(save, bringCards[i], inv)) brought++;
                }
            }
            return true;
        }

        public static bool BringCard(SaveData save, CardType type, RaidInventory inv)
        {
            if (save == null || save.stash == null || save.stash.cards == null || inv == null) return false;
            string key = RaidRules.CardKey(type);
            int at = save.stash.cards.IndexOf(key);
            if (at < 0) return false;
            if (inv.Cards().Count >= RaidRules.MaxBringInCards) return false;
            if (!inv.TryAdd(CarriedItem.Card(type), out _)) return false;
            save.stash.cards.RemoveAt(at);
            return true;
        }

        /// <summary>Bring the cards picked in the Garage loadout (loadout.cards, up to 2) from the stash into the bag.</summary>
        public static int BringLoadoutCards(SaveData save, RaidInventory inv)
        {
            int count = 0;
            if (save == null || inv == null) return 0;
            Loadout loadout = LoadoutModel.LoadFrom(save);
            for (int i = 0; i < loadout.cards.Count && count < RaidRules.MaxBringInCards; i++)
            {
                if (!RaidRules.TryParseCard(loadout.cards[i], out CardType type)) continue;
                if (BringCard(save, type, inv)) count++;
            }
            return count;
        }

        /// <summary>Take up to two cards from the stash, in fixed type order.</summary>
        public static int AutoBringCards(SaveData save, RaidInventory inv)
        {
            int count = 0;
            for (int i = 0; i < RaidRules.CardTypeCount && count < RaidRules.MaxBringInCards; i++)
            {
                CardType type = (CardType)i;
                while (count < RaidRules.MaxBringInCards && BringCard(save, type, inv)) count++;
            }
            return count;
        }

        public static Haul BuildHaul(RaidInventory inv)
        {
            var haul = new Haul();
            if (inv == null) return haul;
            haul.scrap = inv.scrap;
            for (int i = 0; i < inv.items.Count; i++)
            {
                CarriedItem item = inv.items[i];
                if (item == null) continue;
                switch (item.kind)
                {
                    case RaidItemKind.Part:
                        haul.parts.Add(item.partId);
                        break;
                    case RaidItemKind.Card:
                        haul.cards.Add(item.cardKey);
                        break;
                    case RaidItemKind.Blueprint:
                        haul.blueprints.Add(item.blueprintId);
                        break;
                    case RaidItemKind.FuelCell:
                        haul.fuelCells++;
                        break;
                    default:
                        haul.gear.Add(item.gearId != null ? item.gearId : item.id);
                        break;
                }
            }
            return haul;
        }

        /// <summary>Exfil: carried items, cards and scrap go to the stash; blueprints unlock; fuel is not refunded.
        /// Worn and fitted loadout gear returns with the haul.</summary>
        public static void CommitExfil(SaveData save, RaidInventory inv)
        {
            Haul haul = BuildHaul(inv);
            if (inv != null) RaidLoadoutRules.AddKitToHaul(inv.kit, haul);
            GarageRules.ApplyRaidExfil(save, haul, inv != null ? inv.bag : null);
            if (inv != null) inv.Clear();
        }

        /// <summary>Death or 18:00: carried items and cards are lost; the stash is not touched.</summary>
        public static void CommitLoss(SaveData save, RaidInventory inv)
        {
            GarageRules.AbandonHaul(inv != null ? inv.bag : null);
            if (inv != null) inv.Clear();
        }
    }

    /// <summary>Loadout taken into a raid: worn and fitted gear that left the stash, plus start values.</summary>
    public class RaidKit
    {
        public Loadout loadout;
        public string weaponKey = "";
        public string attachmentKey = "";
        public string armorKey = "";
        public string rigKey = "";
        public int maxHp = GearCatalog.BaseHp;
        public int bagCapacity = GearCatalog.BaseBag;
        public int reserveMagazines = PersonalWeapons.ReserveMagazines;
        public bool shieldBelt;
    }

    /// <summary>Step 14 raid loadout rules: gear leaves the stash at raid start and returns on exfil.</summary>
    public static class RaidLoadoutRules
    {
        public const string PickWeaponMessage = "Pick a weapon";

        /// <summary>
        /// Take the saved Garage loadout into a raid. Worn and fitted gear leaves the stash; brought
        /// consumables go into the bag. Bag capacity comes from the rig, max HP from the armor,
        /// reserve magazines from base plus Ammo C, and the shield belt flag from a brought belt.
        /// Returns false with a message when the kit cannot be taken (no weapon, or bag too small);
        /// the save and the bag are then not changed.
        /// </summary>
        public static bool Prepare(SaveData save, RaidInventory inv, out string message)
        {
            message = "";
            if (save == null || inv == null) { message = "No save"; return false; }
            if (save.stash == null) save.stash = new StashData();
            if (save.stash.gear == null) save.stash.gear = new List<string>();
            if (save.stash.cards == null) save.stash.cards = new List<string>();

            Loadout loadout = LoadoutModel.LoadFrom(save);

            Breachline.Data.PersonalWeaponDef weapon = loadout.Weapon;
            if (weapon == null || !HasKey(save, weapon.key)) weapon = null;
            GearDef attachment = loadout.Attachment;
            if (attachment == null || attachment.slot != GearSlot.Attachment || !HasKey(save, attachment.key)) attachment = null;
            GearDef armor = loadout.Armor;
            if (armor == null || armor.slot != GearSlot.Armor || !HasKey(save, armor.key)) armor = null;
            GearDef rig = loadout.Rig;
            if (rig == null || rig.slot != GearSlot.Rig || !HasKey(save, rig.key)) rig = null;

            if (weapon == null) { message = PickWeaponMessage; return false; }

            // Cards that RaidBringIn.BringLoadoutCards will bring (owned picks, up to 2).
            int plannedCards = 0;
            for (int i = 0; i < loadout.cards.Count && plannedCards < RaidRules.MaxBringInCards; i++)
            {
                if (RaidRules.TryParseCard(loadout.cards[i], out CardType type)
                    && save.stash.cards.Contains(RaidRules.CardKey(type)))
                    plannedCards++;
            }

            // Brought consumables: each needs its own copy in the stash gear list.
            var bring = new List<GearDef>();
            var claimed = new List<string>();
            for (int i = 0; i < loadout.bring.Count; i++)
            {
                GearDef g = GearCatalog.Find(loadout.bring[i]);
                if (g == null || g.slot != GearSlot.Consumable) continue;
                int already = 0;
                for (int j = 0; j < claimed.Count; j++) if (claimed[j] == g.key) already++;
                if (already >= CountOf(save, g.key)) continue;
                claimed.Add(g.key);
                bring.Add(g);
            }

            int capacity = GearCatalog.BaseBag + (rig != null ? rig.rigSlots : 0);
            if (inv.bag.used + plannedCards + bring.Count > capacity)
            {
                message = RaidInventory.BagFullMessage;
                return false;
            }

            // All checks passed: take the gear out of the stash.
            var kit = new RaidKit
            {
                loadout = loadout,
                bagCapacity = capacity,
                maxHp = armor != null && armor.armorHp > 0 ? armor.armorHp : GearCatalog.BaseHp,
            };
            kit.weaponKey = weapon.key;
            RemoveOne(save, weapon.key);
            if (attachment != null) { kit.attachmentKey = attachment.key; RemoveOne(save, attachment.key); }
            if (armor != null) { kit.armorKey = armor.key; RemoveOne(save, armor.key); }
            if (rig != null) { kit.rigKey = rig.key; RemoveOne(save, rig.key); }

            inv.bag.capacity = capacity;
            for (int i = 0; i < bring.Count; i++)
            {
                RemoveOne(save, bring[i].key);
                inv.TryAdd(CarriedItem.Gear(bring[i].key, bring[i].name), out _);
                kit.reserveMagazines += bring[i].ammoMagazines;
                if (bring[i].shieldHp > 0) kit.shieldBelt = true;
            }
            inv.kit = kit;
            message = "";
            return true;
        }

        /// <summary>
        /// Exfil: worn and fitted gear goes back into the haul, so it returns to the stash.
        /// Brought consumables are already in the bag and come back with the haul.
        /// On loss nothing is added, so the kit is lost with the bag.
        /// </summary>
        public static void AddKitToHaul(RaidKit kit, Haul haul)
        {
            if (kit == null || haul == null) return;
            if (haul.gear == null) haul.gear = new List<string>();
            if (!string.IsNullOrEmpty(kit.weaponKey)) haul.gear.Add(kit.weaponKey);
            if (!string.IsNullOrEmpty(kit.attachmentKey)) haul.gear.Add(kit.attachmentKey);
            if (!string.IsNullOrEmpty(kit.armorKey)) haul.gear.Add(kit.armorKey);
            if (!string.IsNullOrEmpty(kit.rigKey)) haul.gear.Add(kit.rigKey);
        }

        static bool HasKey(SaveData save, string key)
        {
            return save.stash.gear != null && save.stash.gear.Contains(key);
        }

        static int CountOf(SaveData save, string key)
        {
            int n = 0;
            if (save.stash.gear == null) return 0;
            for (int i = 0; i < save.stash.gear.Count; i++) if (save.stash.gear[i] == key) n++;
            return n;
        }

        static void RemoveOne(SaveData save, string key)
        {
            int at = save.stash.gear.IndexOf(key);
            if (at >= 0) save.stash.gear.RemoveAt(at);
        }
    }
}
