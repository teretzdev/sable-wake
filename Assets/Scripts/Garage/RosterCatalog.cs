// Roster choice for the Garage configurator: the 46 Ironhold roster mechs in data order.
// Wraps at both ends. Plain C# over IronholdKit; GarageUI fills the picker panel from it.

using System.Globalization;

namespace Breachline.Garage
{
    public sealed class RosterCatalog
    {
        public readonly IronholdKit Kit;
        public int Index { get; private set; }

        public RosterCatalog(IronholdKit kit, int index = 0)
        {
            Kit = kit;
            Index = Wrap(index);
        }

        public int Count => Kit != null && Kit.Roster != null ? Kit.Roster.Count : 0;
        public bool Ready => Count > 0;
        public RosterMech Current => Ready ? Kit.Roster[Index] : null;
        public KitSpec CurrentSpec => Ready ? Kit.SpecForRoster(Index) : null;

        public int Wrap(int index)
        {
            int n = Count;
            if (n <= 0) return 0;
            return ((index % n) + n) % n;
        }

        public int Select(int index)
        {
            Index = Wrap(index);
            return Index;
        }

        public int Next() => Select(Index + 1);
        public int Prev() => Select(Index - 1);

        /// <summary>Picker counter, for example "ROSTER 01 / 46".</summary>
        public string Counter
        {
            get
            {
                if (!Ready) return "";
                return "ROSTER " + (Index + 1).ToString("00", CultureInfo.InvariantCulture)
                    + " / " + Count.ToString("00", CultureInfo.InvariantCulture);
            }
        }

        /// <summary>Uppercase mech name, for example "KNUCKLEBOX".</summary>
        public string Name => Current != null ? Current.Name.ToUpperInvariant() : "";

        /// <summary>Role and numbers line, for example "Boxing brawler · biped · 3.4 m tall · mass 6 · speed 9 · armor 24".</summary>
        public string RoleLine
        {
            get
            {
                RosterMech m = Current;
                if (m == null) return "";
                return m.Role + " · " + m.Rig + " · " + m.Height.ToString("0.0", CultureInfo.InvariantCulture)
                    + " m tall · mass " + m.Mass.ToString("0.#", CultureInfo.InvariantCulture)
                    + " · speed " + m.Speed.ToString("0.#", CultureInfo.InvariantCulture)
                    + " · armor " + m.Armor.ToString("0.#", CultureInfo.InvariantCulture);
            }
        }

        /// <summary>AI loop and weapons line, for example "AI loop brawler · 10 attacks · weapons: piston fists, reinforced forearms".</summary>
        public string DetailLine
        {
            get
            {
                RosterMech m = Current;
                if (m == null) return "";
                string weapons = m.Weapons != null && m.Weapons.Length > 0
                    ? "weapons: " + string.Join(", ", m.Weapons)
                    : "no weapons listed";
                return "AI loop " + m.ProfileId + " · " + m.Attacks.Count + " attacks · " + weapons;
            }
        }

        /// <summary>Design sentence from the roster data.</summary>
        public string DesignLine => Current != null ? Current.Design : "";
    }
}
