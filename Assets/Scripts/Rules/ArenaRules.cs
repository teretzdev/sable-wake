// Arena rules: leagues, entry, match clock, weapon heat, overdrive, prize rolls.
// Source: planning/Arena.md, planning/Game Design Document.md. Plain C#, no UnityEngine types.

using System;

namespace Breachline.Rules
{
    public enum ArenaEntryBlock { None, IncompleteMech, Wrecked, RatingTooLow, NotEnoughFuel, NotEnoughScrap, InvalidLeague }

    public enum MatchSide { None, Player, Rival, Draw }

    public class LeagueDef
    {
        public string name;
        public int minRating;
        public int prizeMin;
        public int prizeMax;
        public int wager;          // stake at fight load, in scrap
        public int repairCost;     // scrap when this league wrecks the mech
        public double blueprintChance;
        public bool epicBlueprint; // false = Rare blueprint, true = Epic blueprint
        public PartTier prizeTierMin;
        public PartTier prizeTierMax;
        public bool championChassis; // first Championship win gives Champion's Chassis
    }

    public class ArenaPrize
    {
        public int scrap;
        public PartDef part;
        public string blueprint; // blueprint id, null when no blueprint drop
        public bool championChassis;
    }

    public class ArenaMatch
    {
        public double time;
        public int playerHealth;
        public int playerMaxHealth;
        public int rivalHealth;
        public int rivalMaxHealth;

        public ArenaMatch(int playerHealth, int rivalHealth)
            : this(playerHealth, playerHealth, rivalHealth, rivalHealth) { }

        public ArenaMatch(int playerHealth, int playerMaxHealth, int rivalHealth, int rivalMaxHealth)
        {
            this.playerMaxHealth = playerMaxHealth < 1 ? 1 : playerMaxHealth;
            this.rivalMaxHealth = rivalMaxHealth < 1 ? 1 : rivalMaxHealth;
            this.playerHealth = Clamp(playerHealth, 0, this.playerMaxHealth);
            this.rivalHealth = Clamp(rivalHealth, 0, this.rivalMaxHealth);
        }

        public double TimeLeft => Math.Max(0, ArenaRules.MatchSeconds - time);
        public bool ClockDone => time >= ArenaRules.MatchSeconds;

        public MatchSide Result
        {
            get
            {
                if (playerHealth <= 0 || rivalHealth <= 0)
                    return ArenaRules.Decide(playerHealth, playerMaxHealth, rivalHealth, rivalMaxHealth);
                if (!ClockDone) return MatchSide.None;
                return ArenaRules.Decide(playerHealth, playerMaxHealth, rivalHealth, rivalMaxHealth);
            }
        }

        public bool IsOver => Result != MatchSide.None;

        public void Tick(double dt)
        {
            if (dt <= 0 || IsOver) return;
            time += dt;
            if (time > ArenaRules.MatchSeconds) time = ArenaRules.MatchSeconds;
        }

        public void DamageRival(int damage)
        {
            if (damage <= 0 || IsOver) return;
            rivalHealth = Math.Max(0, rivalHealth - damage);
        }

        public void DamagePlayer(int damage)
        {
            if (damage <= 0 || IsOver) return;
            playerHealth = Math.Max(0, playerHealth - damage);
        }

        static int Clamp(int v, int min, int max) => v < min ? min : (v > max ? max : v);
    }

    /// <summary>Heat of one mech weapon (planning/Arena.md section 1.4).</summary>
    public class WeaponHeat
    {
        public const double CoolDelaySeconds = 1.2;
        public const double CoolPerSecond = 10;
        public const double LockedCoolPerSecond = 20;
        public const int LockAt = 100;
        public const int UnlockAt = 40;
        public const double FullLockSeconds = 3; // 100 -> 40 at 20 per second

        public double heat;
        public bool locked;
        public double sinceLastShot;

        /// <summary>Fire one shot. Returns false while locked. Overdrive fires with no heat.</summary>
        public bool Fire(int heatPerShot, bool noHeat = false)
        {
            if (locked) return false;
            sinceLastShot = 0;
            if (noHeat) return true;
            heat += heatPerShot < 0 ? 0 : heatPerShot;
            if (heat >= LockAt)
            {
                heat = LockAt;
                locked = true;
            }
            return true;
        }

        public void Tick(double dt)
        {
            if (dt <= 0) return;
            if (locked)
            {
                double lockTime = (heat - UnlockAt) / LockedCoolPerSecond;
                if (lockTime < 0) lockTime = 0;
                if (dt < lockTime - 1e-9)
                {
                    heat -= LockedCoolPerSecond * dt;
                    return;
                }
                heat = UnlockAt;
                locked = false;
                sinceLastShot = CoolDelaySeconds;
                dt -= lockTime;
                if (dt <= 0) return;
            }
            double wait = CoolDelaySeconds - sinceLastShot;
            if (wait > 0)
            {
                double w = dt < wait ? dt : wait;
                sinceLastShot += w;
                dt -= w;
            }
            if (dt > 0)
            {
                heat -= CoolPerSecond * dt;
                if (heat < 0) heat = 0;
                sinceLastShot += dt;
            }
        }
    }

    public static class ArenaRules
    {
        public const double MatchSeconds = 180;              // 3:00 clock
        public const int FuelPerEntry = 1;
        public const int OverdriveFuel = 2;                  // one extra fuel cell
        public const double OverdriveSeconds = 4;
        public const double OverdriveFireRateMultiplier = 1.4; // +40% fire rate
        public const double OverdriveSpeedMultiplier = 1.25;   // +25% speed
        public const double PunchRange = 4;
        public const double PunchCooldown = 1.5;
        public const double PunchPushMeters = 3;
        public const double JumpEnergy = 15;
        public const double JumpHeight = 1.6;
        public const double DashEnergy = 20;
        public const double DashCooldown = 1.2;
        public const double DashTime = 0.2;
        public const double DashDistance = 8;
        public const int PrizePartKinds = 5; // chassis, core, legs, arms, mech weapon: 20% each

        public static readonly LeagueDef[] Leagues = new LeagueDef[]
        {
            new LeagueDef { name = "Junkyard Bouts", minRating = 0, prizeMin = 150, prizeMax = 300, wager = 50, repairCost = 60, blueprintChance = 0.05, epicBlueprint = false, prizeTierMin = PartTier.Common, prizeTierMax = PartTier.Uncommon, championChassis = false },
            new LeagueDef { name = "Circuit", minRating = 18, prizeMin = 400, prizeMax = 700, wager = 100, repairCost = 120, blueprintChance = 0.15, epicBlueprint = false, prizeTierMin = PartTier.Rare, prizeTierMax = PartTier.Rare, championChassis = false },
            new LeagueDef { name = "Prime Circuit", minRating = 28, prizeMin = 900, prizeMax = 1500, wager = 200, repairCost = 220, blueprintChance = 0.35, epicBlueprint = true, prizeTierMin = PartTier.Epic, prizeTierMax = PartTier.Epic, championChassis = false },
            new LeagueDef { name = "Championship", minRating = 40, prizeMin = 2000, prizeMax = 3000, wager = 500, repairCost = 350, blueprintChance = 0.60, epicBlueprint = true, prizeTierMin = PartTier.Epic, prizeTierMax = PartTier.Epic, championChassis = true },
        };

        public const int JunkyardBouts = 0;
        public const int Circuit = 1;
        public const int PrimeCircuit = 2;
        public const int Championship = 3;

        public static LeagueDef League(int index)
        {
            if (index < 0 || index >= Leagues.Length) return null;
            return Leagues[index];
        }

        public static int FuelCost(bool overdrive) => overdrive ? OverdriveFuel : FuelPerEntry;

        /// <summary>
        /// Check arena entry: full mech, unwrecked, league rating, fuel, and with a wager the stake scrap.
        /// wager = false is the "no wager" choice: no scrap is needed to enter.
        /// </summary>
        public static ArenaEntryBlock CanEnter(Mech mech, int leagueIndex, int fuelCells, int scrap, bool overdrive, bool wrecked, bool wager = true)
        {
            LeagueDef league = League(leagueIndex);
            if (league == null) return ArenaEntryBlock.InvalidLeague;
            if (mech == null || !mech.IsFull) return ArenaEntryBlock.IncompleteMech;
            if (wrecked) return ArenaEntryBlock.Wrecked;
            if (mech.Rating < league.minRating) return ArenaEntryBlock.RatingTooLow;
            if (fuelCells < FuelCost(overdrive)) return ArenaEntryBlock.NotEnoughFuel;
            if (wager && scrap < league.wager) return ArenaEntryBlock.NotEnoughScrap;
            return ArenaEntryBlock.None;
        }

        public static double FireInterval(WeaponDef weapon, bool overdrive)
        {
            if (weapon == null || weapon.rate <= 0) return 0;
            return 1.0 / (weapon.rate * (overdrive ? OverdriveFireRateMultiplier : 1.0));
        }

        public static double MoveSpeed(Mech mech, bool overdrive)
        {
            if (mech == null) return 0;
            return mech.Speed * (overdrive ? OverdriveSpeedMultiplier : 1.0);
        }

        /// <summary>
        /// Decide a match at the clock or at 0 health. Higher health percent wins; equal is a draw.
        /// </summary>
        public static MatchSide Decide(int playerHealth, int playerMaxHealth, int rivalHealth, int rivalMaxHealth)
        {
            if (playerMaxHealth <= 0 || rivalMaxHealth <= 0) return MatchSide.None;
            int ph = playerHealth < 0 ? 0 : playerHealth;
            int rh = rivalHealth < 0 ? 0 : rivalHealth;
            if (ph <= 0 && rh <= 0) return MatchSide.Draw;
            if (ph <= 0) return MatchSide.Rival;
            if (rh <= 0) return MatchSide.Player;
            long left = (long)ph * rivalMaxHealth;
            long right = (long)rh * playerMaxHealth;
            if (left > right) return MatchSide.Player;
            if (right > left) return MatchSide.Rival;
            return MatchSide.Draw;
        }

        public static PartDef RollPart(LeagueDef league, Rng rng)
        {
            if (league == null || rng == null) return null;
            PartTier tier = league.prizeTierMin == league.prizeTierMax
                ? league.prizeTierMin
                : (rng.Chance(0.5) ? league.prizeTierMin : league.prizeTierMax);

            int kind = rng.Range(0, PrizePartKinds);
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

        /// <summary>Roll the arena prize: scrap, one part, part and blueprint chances, Champion's Chassis.</summary>
        public static ArenaPrize RollPrize(int leagueIndex, Rng rng, bool championshipWon)
        {
            var prize = new ArenaPrize();
            LeagueDef league = League(leagueIndex);
            if (league == null || rng == null) return prize;
            prize.scrap = rng.Range(league.prizeMin, league.prizeMax + 1);
            prize.part = RollPart(league, rng);
            PartTier bpTier = league.epicBlueprint ? PartTier.Epic : PartTier.Rare;
            if (rng.Chance(league.blueprintChance))
            {
                BlueprintDef bp = BlueprintRules.Roll(rng, bpTier);
                if (bp != null) prize.blueprint = bp.Id;
            }
            if (league.championChassis && !championshipWon) prize.championChassis = true;
            return prize;
        }
    }
}
