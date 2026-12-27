// Arena combat helpers shared by the match view and the self-tests (T13).
// Plain C#, no UnityEngine types. Numbers: design doc section 5 and Step 2.

using Breachline.Rules;

namespace Breachline.Arena
{
    public static class ArenaCombat
    {
        public const double MachineGunSpreadDegrees = 3;
        public const double ScatterConeDegrees = 10;
        public const double RivalHitChanceBase = 0.7;

        // Body sizes used by the box arena scene (Step 2).
        public const float MechHeight = 3f;
        public const float MechRadius = 1.2f;
        public const float PillarSize = 4f;
        public const float PillarHeight = 8f;
        public const float CatwalkHeight = 5f;
        public const float FloorSize = 80f;
        public const float WallHeight = 2f;
        public const float PlayerSpawnX = -28f;
        public const float RivalSpawnX = 28f;

        // Movement numbers from ArenaRules.
        public static float JumpUpSpeed(float gravity)
        {
            // v = sqrt(2 * g * h): 8 m/s up with gravity 20 gives 1.6 m.
            float g = gravity > 0 ? gravity : 20f;
            return (float)System.Math.Sqrt(2.0 * g * ArenaRules.JumpHeight);
        }

        public const float Gravity = -20f;

        /// <summary>Damage of one shot or all pellets of a weapon at a distance (0 past its range).</summary>
        public static double ShotDamage(WeaponDef def, PartTier tier, double distance)
        {
            if (def == null) return 0;
            if (distance < 0 || distance > def.range) return 0;
            return def.BaseDamagePerShot * PartRules.WeaponMultiplier(tier);
        }

        /// <summary>Shots needed to lock a gun at 100 heat (Machine Gun 3 per shot: 34 shots).</summary>
        public static int ShotsToLock(WeaponDef def)
        {
            if (def == null || def.heatPerShot <= 0) return 0;
            int n = 0;
            int heat = 0;
            while (heat < WeaponHeat.LockAt && n < 10000)
            {
                heat += def.heatPerShot;
                n++;
            }
            return n;
        }

        /// <summary>Full lock time from 100 heat down to 40 at 20 per second: 3 s.</summary>
        public static double LockSeconds()
        {
            return (WeaponHeat.LockAt - WeaponHeat.UnlockAt) / (double)WeaponHeat.LockedCoolPerSecond;
        }

        /// <summary>Full lock time from 100 heat down to 40 at 20 per second: 3 s.</summary>
        public static double FullLockSeconds => LockSeconds();

        /// <summary>Spread half-angle in degrees for the weapon.</summary>
        public static double SpreadDegrees(WeaponDef def)
        {
            if (def == null) return 0;
            if (def.pellets > 1) return ScatterConeDegrees;
            return MachineGunSpreadDegrees;
        }

        public static bool CanJump(double energy) => energy >= ArenaRules.JumpEnergy;
        public static bool CanDash(double energy, double dashCooldown) => energy >= ArenaRules.DashEnergy && dashCooldown <= 0;

        /// <summary>Dash speed in m/s: 8 m in 0.2 s = 40 m/s.</summary>
        public static double DashSpeed() => ArenaRules.DashDistance / ArenaRules.DashTime;

        /// <summary>Punch hits when the target is inside the 4 m range.</summary>
        public static bool PunchInRange(double distance) => distance <= ArenaRules.PunchRange;

        /// <summary>Energy after a jump or dash (clamped at 0).</summary>
        public static double SpendEnergy(double energy, double cost)
        {
            double left = energy - cost;
            return left < 0 ? 0 : left;
        }

        /// <summary>True when the shot direction is inside the weapon spread to the target direction.</summary>
        public static bool InSpread(WeaponDef def, double angleDegrees)
        {
            return System.Math.Abs(angleDegrees) <= SpreadDegrees(def);
        }
    }
}
