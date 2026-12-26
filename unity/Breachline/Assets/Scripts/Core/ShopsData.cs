// Shops data: port of src/data/shops.ts. Engine-free.

using System;
using System.Collections.Generic;

namespace Breachline.Core
{
    public sealed class ItemDef
    {
        public string Id;
        public Zone Zone;
        public string Name;
        public string Kind; // stabilizer | finder | ward | anchor | consumable | resource | keycopy | key
        public int Price;
        public string Desc;
        public int Rank;
    }

    public sealed class ShopDef
    {
        public Zone Zone;
        public string Name, Keeper, Front, Look, Voice, Unit;
    }

    public static class ShopsData
    {
        public static readonly Dictionary<string, string> KindLabel = new Dictionary<string, string>
        {
            { "stabilizer", "Stabilizer" }, { "finder", "Gate finder" }, { "ward", "Zone ward" }, { "anchor", "Zone anchor" },
            { "consumable", "Consumable" }, { "resource", "Local resource" }, { "keycopy", "Key copy" }, { "key", "Gate key" },
        };

        public static readonly string[] KindOrder = { "stabilizer", "finder", "consumable", "resource", "ward", "anchor", "keycopy", "key" };

        public static readonly Dictionary<string, string> KeyKinds = new Dictionary<string, string>
        {
            { "keycard", "Modern key card" }, { "cipher", "Sci-fi cipher" }, { "rune", "Fantasy rune" },
        };

        public static readonly Dictionary<string, string> WardKinds = new Dictionary<string, string>
        {
            { "filter-mask", "Filter Mask" }, { "thermal-coat", "Thermal Coat" }, { "rune-ward", "Rune Ward" },
        };

        private static ItemDef I(string id, Zone zone, string name, string kind, int price, int rank, string desc)
            => new ItemDef { Id = id, Zone = zone, Name = name, Kind = kind, Price = price, Rank = rank, Desc = desc };

        public static readonly ItemDef[] Items =
        {
            // Gate keys — found at landmarks, not sold in shops.
            I("keycard", Zone.Modern, "Modern key card", "key", 0, 1, "Opens B02 at the Vault. Recharges 10 min after use (R15)."),
            I("cipher", Zone.Scifi, "Sci-fi cipher", "key", 0, 1, "Opens B05 at the Undercroft server hall. Recharges 10 min after use (R15)."),
            I("rune", Zone.Fantasy, "Fantasy rune", "key", 0, 1, "Opens B06 at Docks pier 4. Recharges 10 min after use (R15)."),

            // Modern — Rift & Co.
            I("phase-band", Zone.Modern, "Phase Band", "stabilizer", 100, 1, "Lets you cross any breach (R11)."),
            I("phase-watch", Zone.Modern, "Phase Watch", "finder", 60, 1, "Shows gates and the next window (R14)."),
            I("filter-mask", Zone.Modern, "Filter Mask", "ward", 50, 3, "Protects from glass dust on unstable gates (R16)."),
            I("anchor-modern", Zone.Modern, "Modern Anchor", "anchor", 250, 3, "One of three anchors for a crew gate (R17)."),
            I("medkit", Zone.Modern, "Medkit", "consumable", 30, 1, "Revives a downed teammate (R19)."),
            I("copper-wire", Zone.Modern, "Copper wire", "resource", 10, 1, "Modern resource. Other zones buy it for 20."),
            I("keycard-copy", Zone.Modern, "Key card copy", "keycopy", 400, 2, "Opens B02 at the Vault in another zone."),

            // Sci-fi — The Gateworks
            I("stabilizer-suit", Zone.Scifi, "Stabilizer Suit", "stabilizer", 100, 1, "Lets you cross any breach (R11)."),
            I("breach-scanner", Zone.Scifi, "Breach Scanner", "finder", 60, 1, "Shows gates and the next window (R14)."),
            I("thermal-coat", Zone.Scifi, "Thermal Coat", "ward", 50, 3, "Protects from cold static on unstable gates (R16)."),
            I("anchor-scifi", Zone.Scifi, "Sci-fi Anchor", "anchor", 250, 3, "One of three anchors for a crew gate (R17)."),
            I("shield-cell", Zone.Scifi, "Shield Cell", "consumable", 30, 1, "Revives a downed teammate (R19)."),
            I("coolant-cell", Zone.Scifi, "Coolant cell", "resource", 10, 1, "Sci-fi resource. Other zones buy it for 20."),
            I("cipher-copy", Zone.Scifi, "Cipher copy", "keycopy", 400, 2, "Opens B05 in the Undercroft in another zone."),

            // Fantasy — The Threshold
            I("ward-charm", Zone.Fantasy, "Ward Charm", "stabilizer", 100, 1, "Lets you cross any breach (R11)."),
            I("riftglass", Zone.Fantasy, "Riftglass", "finder", 60, 1, "Shows gates and the next window (R14)."),
            I("rune-ward", Zone.Fantasy, "Rune Ward", "ward", 50, 3, "Protects from rune heat on unstable gates (R16)."),
            I("anchor-fantasy", Zone.Fantasy, "Fantasy Anchor", "anchor", 250, 3, "One of three anchors for a crew gate (R17)."),
            I("healing-draught", Zone.Fantasy, "Healing Draught", "consumable", 30, 1, "Revives a downed teammate (R19)."),
            I("mana-dust", Zone.Fantasy, "Mana dust", "resource", 10, 1, "Fantasy resource. Other zones buy it for 20."),
            I("rune-copy", Zone.Fantasy, "Rune copy", "keycopy", 400, 2, "Opens B06 at the Docks in another zone."),
        };

        private static Dictionary<string, ItemDef> _itemById;

        public static ItemDef ItemById(string id)
        {
            if (_itemById == null)
            {
                _itemById = new Dictionary<string, ItemDef>();
                foreach (var it in Items) _itemById[it.Id] = it;
            }
            return _itemById.TryGetValue(id, out var d) ? d : null;
        }

        public static readonly string[] SmallKinds = { "resource", "consumable" };

        public static bool IsSmallItem(string id)
        {
            var item = ItemById(id);
            if (item == null) return false;
            return Array.IndexOf(SmallKinds, item.Kind) >= 0;
        }

        public static readonly Dictionary<Zone, ShopDef> Shops = new Dictionary<Zone, ShopDef>
        {
            { Zone.Modern, new ShopDef { Zone = Zone.Modern, Name = "Rift & Co.", Keeper = "Mara Voss, ex-bridge engineer", Front = "Hardware store", Look = "Steel shelves, clipboards", Voice = "Short, busy, dry", Unit = "dollars" } },
            { Zone.Scifi, new ShopDef { Zone = Zone.Scifi, Name = "The Gateworks", Keeper = "CLERK-7, a shopkeeping machine", Front = "Neon kiosk", Look = "Glass counter, floating signs", Voice = "Polite, literal, lists", Unit = "chips" } },
            { Zone.Fantasy, new ShopDef { Zone = Zone.Fantasy, Name = "The Threshold", Keeper = "Old Brannoc, alchemist", Front = "Alchemist shop", Look = "Wood shelves, hanging charms", Voice = "Slow, warm, asks questions", Unit = "crowns" } },
        };

        public static readonly Zone[] ZoneOrder = { Zone.Modern, Zone.Scifi, Zone.Fantasy };

        // Marrow Tonic (Caper 2)
        public const int TonicBatch = 3;
        public const int TonicBatchCost = 30;
        public const int TonicPrice = 20;
        public const int TonicHumAt = 10;

        public const int ExchangeAmount = 50;
        public const double ExchangeFee = 0.1;
        public const int SellResourcePrice = 20;
        public const int KeyRechargePrice = 100;
        public const int HintPrice = 25;

        public static string MoneyLabel(Zone zone, int amount) => zone == Zone.Modern ? "$" + amount : amount + " " + Shops[zone].Unit;
        public static string ShortMoney(Zone zone, int amount) => MoneyLabel(zone, amount);

        public static readonly Dictionary<string, string> KeyCopyForGate = new Dictionary<string, string>
        {
            { "B02", "keycard-copy" }, { "B05", "cipher-copy" }, { "B06", "rune-copy" },
        };
    }
}
