// Raid weapons (T22): the personal weapon table (planning/Mechanics_and_Parts.md section 7.5 /
// SCRAPYARD_CIRCUIT_RAID_DESIGN.md section 7.5), the ammo and reload state, and a small hitscan
// helper for the Unity layer. Mech weapons stay in Breachline.Rules.WeaponCatalog.
// The table and the state are plain C#, no UnityEngine types.

using System;
using Breachline.Rules;
using Breachline.World;
using UnityEngine;

namespace Breachline.Raid
{
    public class PersonalWeaponDef
    {
        public string key;
        public string name;
        public PartTier tier;
        public double damage;      // per pellet or shot
        public int pellets = 1;
        public double rate;        // shots per second
        public double range;       // metres
        public int magazine;       // 0 for melee
        public double spreadDeg;
        public bool melee;
        public double chargeSeconds;   // rail rifle 1.0 s, else 0
        public double projectileSpeed; // plasma cutter 40 m/s, else 0 (hitscan)
        public bool unlimitedAmmo;     // junkyard placeholder pistol
        public string note;
    }

    public static class PersonalWeapons
    {
        public const int ReserveMagazines = 3;
        public const double ReloadSeconds = 1.5;
        public const int AmmoPerPack = 2;

        public static readonly PersonalWeaponDef Pistol = new PersonalWeaponDef
        {
            key = "pistol", name = "Pistol", tier = PartTier.Common,
            damage = 20, pellets = 1, rate = 2, range = 30, magazine = 12, spreadDeg = 0,
        };

        public static readonly PersonalWeaponDef Smg = new PersonalWeaponDef
        {
            key = "smg", name = "SMG", tier = PartTier.Common,
            damage = 12, pellets = 1, rate = 8, range = 20, magazine = 30, spreadDeg = 4,
        };

        public static readonly PersonalWeaponDef Shotgun = new PersonalWeaponDef
        {
            key = "shotgun", name = "Shotgun", tier = PartTier.Uncommon,
            damage = 8, pellets = 5, rate = 0.9, range = 12, magazine = 6, spreadDeg = 9,
        };

        public static readonly PersonalWeaponDef AssaultRifle = new PersonalWeaponDef
        {
            key = "assault-rifle", name = "Assault Rifle", tier = PartTier.Uncommon,
            damage = 16, pellets = 1, rate = 6, range = 35, magazine = 30, spreadDeg = 2,
        };

        public static readonly PersonalWeaponDef MarksmanRifle = new PersonalWeaponDef
        {
            key = "marksman-rifle", name = "Marksman Rifle", tier = PartTier.Rare,
            damage = 55, pellets = 1, rate = 1.2, range = 60, magazine = 10, spreadDeg = 0,
        };

        public static readonly PersonalWeaponDef RailRifle = new PersonalWeaponDef
        {
            key = "rail-rifle", name = "Rail Rifle", tier = PartTier.Rare,
            damage = 120, pellets = 1, rate = 0.35, range = 80, magazine = 5, spreadDeg = 0,
            chargeSeconds = 1.0, note = "Charge 1.0 s with aim line; dash or jump cancels",
        };

        public static readonly PersonalWeaponDef PlasmaCutter = new PersonalWeaponDef
        {
            key = "plasma-cutter", name = "Plasma Cutter", tier = PartTier.Epic,
            damage = 70, pellets = 1, rate = 1.0, range = 30, magazine = 12, spreadDeg = 0,
            projectileSpeed = 40, note = "Ball at 40 m/s",
        };

        public static readonly PersonalWeaponDef SiegeHammer = new PersonalWeaponDef
        {
            key = "siege-hammer", name = "Siege Hammer", tier = PartTier.Epic,
            damage = 180, pellets = 1, rate = 0.7, range = 3, magazine = 0, spreadDeg = 0,
            melee = true, note = "Melee, no ammo",
        };

        // Junkyard placeholder pistol: 20 damage, 2 shots per second, 30 m, no ammo limit.
        public static readonly PersonalWeaponDef JunkyardPistol = new PersonalWeaponDef
        {
            key = "junkyard-pistol", name = "Pistol", tier = PartTier.Common,
            damage = 20, pellets = 1, rate = 2, range = 30, magazine = 0, spreadDeg = 0,
            unlimitedAmmo = true,
        };

        public static readonly PersonalWeaponDef[] All =
        {
            Pistol, Smg, Shotgun, AssaultRifle, MarksmanRifle, RailRifle, PlasmaCutter, SiegeHammer,
        };

        public static PersonalWeaponDef Get(string key)
        {
            for (int i = 0; i < All.Length; i++) if (All[i].key == key) return All[i];
            if (key == JunkyardPistol.key) return JunkyardPistol;
            return null;
        }

        /// <summary>Total damage of one shot when every pellet hits (personal weapons have no tier multiplier).</summary>
        public static double DamagePerShot(PersonalWeaponDef def)
        {
            return def == null ? 0 : def.damage * def.pellets;
        }

        /// <summary>True when the target is inside the weapon range; no hit past the range.</summary>
        public static bool InRange(PersonalWeaponDef def, double distance)
        {
            return def != null && distance <= def.range + 1e-6;
        }

        public static double HitDamage(PersonalWeaponDef def, double distance, int pelletsHit)
        {
            if (def == null || !InRange(def, distance) || pelletsHit <= 0) return 0;
            int cap = pelletsHit > def.pellets ? def.pellets : pelletsHit;
            return def.damage * cap;
        }
    }

    /// <summary>Magazine, reserve, fire cooldown and reload timer of one personal weapon.</summary>
    public class PersonalWeaponState
    {
        public PersonalWeaponDef def;
        public int magazine;
        public int reserveMags;
        public double cooldown;
        public bool reloading;
        public double reloadLeft;

        public PersonalWeaponState(PersonalWeaponDef def)
        {
            this.def = def ?? PersonalWeapons.Pistol;
            magazine = this.def.melee ? 0 : this.def.magazine;
            reserveMags = (this.def.melee || this.def.unlimitedAmmo) ? 0 : PersonalWeapons.ReserveMagazines;
        }

        public bool HasAmmo => def.unlimitedAmmo || def.melee || magazine > 0;
        public bool CanFire => !reloading && cooldown <= 0 && HasAmmo;
        public int ReserveRounds => def.magazine * reserveMags;

        /// <summary>Fire one shot. Returns false while cooling, reloading or empty.</summary>
        public bool TryFire()
        {
            if (!CanFire) return false;
            cooldown = def.rate > 0 ? 1.0 / def.rate : 0;
            if (!def.unlimitedAmmo && !def.melee) magazine--;
            return true;
        }

        public bool StartReload()
        {
            if (def.unlimitedAmmo || def.melee || reloading) return false;
            if (reserveMags <= 0 || magazine >= def.magazine) return false;
            reloading = true;
            reloadLeft = PersonalWeapons.ReloadSeconds;
            return true;
        }

        /// <summary>Add one Ammo C pack: 2 magazines to the reserve.</summary>
        public void AddAmmo()
        {
            if (def.unlimitedAmmo || def.melee) return;
            reserveMags += PersonalWeapons.AmmoPerPack;
        }

        public void Tick(double dt)
        {
            if (dt <= 0) return;
            if (cooldown > 0)
            {
                cooldown -= dt;
                if (cooldown < 0) cooldown = 0;
            }
            if (reloading)
            {
                reloadLeft -= dt;
                if (reloadLeft <= 1e-6)
                {
                    reloadLeft = 0;
                    reloading = false;
                    if (reserveMags > 0)
                    {
                        reserveMags--;
                        magazine = def.magazine;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Small Unity hitscan weapon on top of PersonalWeaponState. Calls IRaidDamageable on a hit.
    /// Shots can hit the other body on the shot mask only.
    /// </summary>
    public class RaidWeapon : MonoBehaviour
    {
        public PersonalWeaponDef def;
        public PersonalWeaponState state;

        public void Setup(PersonalWeaponDef weapon)
        {
            def = weapon ?? PersonalWeapons.Pistol;
            state = new PersonalWeaponState(def);
        }

        void Update()
        {
            if (state != null) state.Tick(Time.deltaTime);
        }

        /// <summary>Fire one shot from origin along direction. Returns the total damage dealt.</summary>
        public float Fire(Vector3 origin, Vector3 direction)
        {
            if (state == null) Setup(def);
            if (!state.TryFire()) return 0f;
            float total = 0f;
            for (int i = 0; i < def.pellets; i++)
            {
                Vector3 dir = Spread(direction, def.spreadDeg);
                if (Physics.Raycast(origin, dir, out RaycastHit hit, (float)def.range, Layers.ShotMask, QueryTriggerInteraction.Ignore))
                {
                    IRaidDamageable target = hit.collider.GetComponentInParent<IRaidDamageable>();
                    if (target != null)
                    {
                        target.TakeRaidDamage((float)def.damage);
                        total += (float)def.damage;
                    }
                }
            }
            return total;
        }

        static Vector3 Spread(Vector3 direction, double spreadDeg)
        {
            if (spreadDeg <= 0) return direction;
            float half = (float)spreadDeg * 0.5f;
            float yaw = UnityEngine.Random.Range(-half, half);
            float pitch = UnityEngine.Random.Range(-half, half);
            return Quaternion.Euler(pitch, yaw, 0f) * direction;
        }
    }
}
