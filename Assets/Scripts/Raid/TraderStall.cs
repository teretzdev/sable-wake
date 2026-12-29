// Trader stall (T33). Goblin Town side rooms: a counter box, a keeper box and a sign.
// Source: planning/LootTables.md, design doc section 4.2.
// Plain C# rules; the panel view is Assets/Scripts/UI/TraderUI.cs.

using System.Collections.Generic;
using Breachline.Rules;

namespace Breachline.Raid
{
    public class TraderItem
    {
        public string key;      // card key, "fuel-cell" or gear key
        public string name;
        public string kind;     // "card", "fuel", "gear"
        public int price;       // scrap
        public int slots = 1;   // bag slots
        public int stock;
        public int sold;

        public bool SoldOut => sold >= stock;
        public int Left => stock - sold;
    }

    public class TraderStall
    {
        public const string BagFullMessage = "Bag full";
        public const int ArmoryCardPrice = 100;
        public const int MotorPoolCardPrice = 150;
        public const int SecondaryVaultCardPrice = 250;
        public const int PrimaryVaultCardPrice = 500;
        public const int FuelCellPrice = 250;
        public const int FuelCellStock = 2;

        // Gear prices (design doc section 4.2).
        public const int ArmorPlateCPrice = 100;
        public const int ArmorPlateUPrice = 200;
        public const int ShieldBeltRPrice = 350;
        public const int MedkitCPrice = 100;
        public const int AmmoCPrice = 50;
        public const int ScopeCPrice = 80;

        public readonly List<TraderItem> items = new List<TraderItem>();

        public TraderStall()
        {
            BuildStock();
        }

        void BuildStock()
        {
            // 1 of each card.
            items.Add(new TraderItem { key = RaidRules.CardKey(CardType.Armory), name = "Armory Card", kind = "card", price = ArmoryCardPrice, stock = 1 });
            items.Add(new TraderItem { key = RaidRules.CardKey(CardType.MotorPool), name = "Motor Pool Card", kind = "card", price = MotorPoolCardPrice, stock = 1 });
            items.Add(new TraderItem { key = RaidRules.CardKey(CardType.SecondaryVault), name = "Secondary Vault Card", kind = "card", price = SecondaryVaultCardPrice, stock = 1 });
            items.Add(new TraderItem { key = RaidRules.CardKey(CardType.PrimaryVault), name = "Primary Vault Card", kind = "card", price = PrimaryVaultCardPrice, stock = 1 });
            // 2 fuel cells.
            items.Add(new TraderItem { key = "fuel-cell", name = "Fuel cell", kind = "fuel", price = FuelCellPrice, stock = FuelCellStock });
            // 1 of each gear item.
            items.Add(new TraderItem { key = "armor-plate-c", name = "Armor Plate C", kind = "gear", price = ArmorPlateCPrice, stock = 1 });
            items.Add(new TraderItem { key = "armor-plate-u", name = "Armor Plate U", kind = "gear", price = ArmorPlateUPrice, stock = 1 });
            items.Add(new TraderItem { key = "shield-belt-r", name = "Shield Belt R", kind = "gear", price = ShieldBeltRPrice, stock = 1 });
            items.Add(new TraderItem { key = "medkit-c", name = "Medkit C", kind = "gear", price = MedkitCPrice, stock = 1 });
            items.Add(new TraderItem { key = "ammo-c", name = "Ammo C", kind = "gear", price = AmmoCPrice, stock = 1 });
            items.Add(new TraderItem { key = "scope-c", name = "Scope C", kind = "gear", price = ScopeCPrice, stock = 1 });
        }

        public static string NeedMessage(int price)
        {
            return "Need " + price + " scrap";
        }

        public TraderItem Find(string key)
        {
            for (int i = 0; i < items.Count; i++)
                if (items[i].key == key) return items[i];
            return null;
        }

        public TraderItem FindByName(string name)
        {
            for (int i = 0; i < items.Count; i++)
                if (items[i].name == name) return items[i];
            return null;
        }

        /// <summary>
        /// Buy one item. The stall takes carried scrap only. Returns "" on success, else the message:
        /// «Bag full» (no scrap taken) or «Need [price] scrap».
        /// </summary>
        public string Buy(string key, Haul haul, Bag bag)
        {
            TraderItem item = Find(key);
            return Buy(item, haul, bag);
        }

        public string Buy(TraderItem item, Haul haul, Bag bag)
        {
            if (item == null || item.SoldOut) return "";
            if (haul == null) return "";
            if (bag == null || !bag.HasRoom(item.slots)) return BagFullMessage;
            if (haul.scrap < item.price) return NeedMessage(item.price);

            haul.scrap -= item.price;
            bag.Add(item.slots);
            item.sold += 1;

            if (item.kind == "card")
            {
                if (haul.cards == null) haul.cards = new List<string>();
                haul.cards.Add(item.key);
            }
            else if (item.kind == "fuel")
            {
                haul.fuelCells += 1;
            }
            else if (item.kind == "gear")
            {
                if (haul.gear == null) haul.gear = new List<string>();
                haul.gear.Add(item.key);
            }
            return "";
        }
    }

    /// <summary>
    /// Bridges the trader panel (Haul + Bag) to the raid bag (RaidInventory). The stall takes carried
    /// scrap only: the constructor copies it into the haul, and AfterBuy copies the scrap back and
    /// adds each bought item to the raid bag. TraderStall.Buy takes the bag slots on the shared bag.
    /// </summary>
    public class RaidTraderBridge
    {
        readonly RaidInventory inventory;
        readonly Haul haul = new Haul();
        int cardsDone;
        int gearDone;
        int fuelDone;

        public RaidTraderBridge(RaidInventory inventory)
        {
            this.inventory = inventory ?? new RaidInventory();
            haul.scrap = this.inventory.scrap;
        }

        public Haul Haul => haul;

        /// <summary>Call after each buy in the trader panel. stall names the bought gear items.</summary>
        public void AfterBuy(TraderStall stall)
        {
            inventory.scrap = haul.scrap;
            for (; cardsDone < haul.cards.Count; cardsDone++)
            {
                if (RaidRules.TryParseCard(haul.cards[cardsDone], out CardType card))
                    inventory.items.Add(CarriedItem.Card(card));
            }
            for (; gearDone < haul.gear.Count; gearDone++)
            {
                string key = haul.gear[gearDone];
                TraderItem item = stall != null ? stall.Find(key) : null;
                inventory.items.Add(CarriedItem.Gear(key, item != null ? item.name : key));
            }
            for (; fuelDone < haul.fuelCells; fuelDone++) inventory.items.Add(CarriedItem.Fuel());
        }
    }
}
