// Raid enemies and AI (T22). No Emerald AI: simple box enemies on the existing rules.
// Stats come from Breachline.Rules.RaidRules.Enemy(kind) (planning/Raid.md section 1.7):
//   Raider / Goblin 60 HP, 3 m/s, 10 dmg/s at 2 m; Klown 60 HP, 4 m/s; Creature 90 HP, 4 m/s;
//   Turret 40 HP, 20 m, 10 dmg every 0.8 s, 90 deg/s turn; Boss 500 HP, 4 m/s, 20 dmg every 1.5 s at 3 m.
// Alert rule: 25 m sight with clear line of sight, or a shot within 25 m. Klowns and the boss chase
// from raid start. Turrets always use their 20 m line of sight.
// The decision math is plain C# (RaidAiRules) so it can be checked without Unity.

using System;
using Breachline.Rules;
using Breachline.World;
using UnityEngine;

namespace Breachline.Raid
{
    public interface IRaidDamageable
    {
        void TakeRaidDamage(float amount);
    }

    /// <summary>Enemy AI math shared by the Unity enemy and the headless tests.</summary>
    public static class RaidAiRules
    {
        public static double SightRange(EnemyDef def)
        {
            if (def == null) return RaidRules.SightRange;
            return def.kind == EnemyKind.Turret ? def.range : RaidRules.SightRange;
        }

        public static bool ChasesFromStart(EnemyKind kind)
        {
            return kind == EnemyKind.Klown || kind == EnemyKind.Boss;
        }

        public static bool UsesSightOnly(EnemyKind kind)
        {
            return kind == EnemyKind.Turret || kind == EnemyKind.Klown || kind == EnemyKind.Boss;
        }

        public static bool HearsShot(EnemyDef def, double distance)
        {
            if (def == null || UsesSightOnly(def.kind)) return false;
            return distance <= RaidRules.ShotNoiseRange + 1e-9;
        }

        /// <summary>True when the enemy is active: sight, shot noise, or chase-from-start.</summary>
        public static bool Alerted(EnemyDef def, double distance, bool lineOfSight, bool shotHeard)
        {
            if (def == null) return false;
            if (ChasesFromStart(def.kind)) return true;
            if (def.kind == EnemyKind.Turret) return lineOfSight && distance <= def.range + 1e-9;
            if (lineOfSight && distance <= RaidRules.SightRange + 1e-9) return true;
            return shotHeard && HearsShot(def, distance);
        }

        /// <summary>Continuous contact damage of raiders, goblins, klowns and creatures.</summary>
        public static double ContactDamage(EnemyDef def, double distance, double dt)
        {
            if (def == null || def.damagePerSecond <= 0 || dt <= 0) return 0;
            if (distance > def.range + 1e-9) return 0;
            return def.damagePerSecond * dt;
        }

        /// <summary>Turret shot: 10 damage every 0.8 s inside 20 m with line of sight.</summary>
        public static double TurretTick(EnemyDef def, double distance, bool lineOfSight, ref double cooldown, double dt)
        {
            if (def == null || def.kind != EnemyKind.Turret) return 0;
            if (cooldown > 0) cooldown = Math.Max(0, cooldown - Math.Max(0, dt));
            if (!lineOfSight || distance > def.range + 1e-9) return 0;
            if (cooldown > 0) return 0;
            cooldown = def.intervalSeconds;
            return def.attackDamage;
        }

        /// <summary>Dungeon boss hit: 20 damage every 1.5 s within 3 m.</summary>
        public static double BossTick(EnemyDef def, double distance, ref double cooldown, double dt)
        {
            if (def == null || def.kind != EnemyKind.Boss) return 0;
            if (cooldown > 0) cooldown = Math.Max(0, cooldown - Math.Max(0, dt));
            if (distance > def.range + 1e-9) return 0;
            if (cooldown > 0) return 0;
            cooldown = def.intervalSeconds;
            return def.attackDamage;
        }

        /// <summary>Move a point toward a target at speed, stopping at stopDistance.</summary>
        public static void StepToward(ref double x, ref double z, double targetX, double targetZ,
            double speed, double stopDistance, double dt)
        {
            if (speed <= 0 || dt <= 0) return;
            double dx = targetX - x;
            double dz = targetZ - z;
            double dist = Math.Sqrt(dx * dx + dz * dz);
            if (dist <= stopDistance + 1e-9 || dist < 1e-9) return;
            double step = speed * dt;
            if (step > dist - stopDistance) step = dist - stopDistance;
            x += dx / dist * step;
            z += dz / dist * step;
        }
    }

    /// <summary>
    /// Box enemy in a raid scene: raider, goblin, klown, creature, turret or boss.
    /// The raid mission (T21) or a spawner calls Setup(kind, target) when it creates the enemy.
    /// </summary>
    public class RaidEnemy : MonoBehaviour, IRaidDamageable
    {
        public EnemyKind kind = EnemyKind.Raider;
        public Transform target;
        public float health = 60f;
        public bool alerted;
        public bool IsDead { get; private set; }
        public EnemyDef Def { get; private set; }

        double cooldown;
        bool facingKnown;
        float facingYaw;

        public void Setup(EnemyKind enemyKind, Transform playerTarget, float startingHealth = -1f)
        {
            kind = enemyKind;
            target = playerTarget;
            Def = RaidRules.Enemy(kind);
            health = startingHealth >= 0f ? startingHealth : Def.health;
            alerted = RaidAiRules.ChasesFromStart(kind);
            IsDead = false;
            gameObject.layer = Layers.Character;
            if (GetComponentInChildren<Collider>() == null)
            {
                var col = gameObject.AddComponent<CapsuleCollider>();
                col.radius = 0.4f;
                col.height = 1.8f;
                col.center = new Vector3(0f, 0.9f, 0f);
            }
        }

        /// <summary>Alert every enemy that can hear this shot (25 m, not turrets, klowns or the boss).</summary>
        public static void NotifyShot(Vector3 shotPosition)
        {
            RaidEnemy[] enemies = UnityEngine.Object.FindObjectsByType<RaidEnemy>(FindObjectsSortMode.None);
            for (int i = 0; i < enemies.Length; i++)
            {
                RaidEnemy e = enemies[i];
                if (e == null || e.IsDead || e.Def == null) continue;
                if (!RaidAiRules.HearsShot(e.Def, Vector3.Distance(e.transform.position, shotPosition))) continue;
                e.alerted = true;
            }
        }

        void Update()
        {
            if (IsDead || Def == null || target == null) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            Vector3 self = transform.position;
            Vector3 toTarget = target.position - self;
            toTarget.y = 0f;
            double dist = toTarget.magnitude;
            bool lineOfSight = HasLineOfSight(self, target.position);

            if (!alerted)
                alerted = RaidAiRules.Alerted(Def, dist, lineOfSight, false);
            if (!alerted) return;

            if (kind == EnemyKind.Turret)
            {
                if (dist > 1e-4f) TurnToward(toTarget, Def.turnDegreesPerSecond, dt);
                double shot = RaidAiRules.TurretTick(Def, dist, lineOfSight, ref cooldown, dt);
                if (shot > 0) DealDamage(shot);
                return;
            }

            // Move toward the player until inside attack range.
            double stop = Math.Max(0.5, Def.range - 0.3);
            if (dist > stop)
            {
                double nx = self.x, nz = self.z;
                RaidAiRules.StepToward(ref nx, ref nz, target.position.x, target.position.z, Def.speed, stop, dt);
                transform.position = new Vector3((float)nx, self.y, (float)nz);
                if (dist > 1e-4f) TurnToward(toTarget, 360.0, dt);
            }

            if (kind == EnemyKind.Boss)
            {
                double hit = RaidAiRules.BossTick(Def, dist, ref cooldown, dt);
                if (hit > 0) DealDamage(hit);
            }
            else
            {
                double contact = RaidAiRules.ContactDamage(Def, dist, dt);
                if (contact > 0) DealDamage(contact);
            }
        }

        bool HasLineOfSight(Vector3 from, Vector3 toPos)
        {
            Vector3 eye = from + Vector3.up * 1.2f;
            Vector3 aim = toPos + Vector3.up * 1.0f;
            return !Physics.Linecast(eye, aim, Layers.SolidMask, QueryTriggerInteraction.Ignore);
        }

        void TurnToward(Vector3 direction, double degreesPerSecond, float dt)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 1e-6f) return;
            float want = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            if (!facingKnown)
            {
                facingKnown = true;
                facingYaw = want;
            }
            facingYaw = Mathf.MoveTowardsAngle(facingYaw, want, (float)degreesPerSecond * dt);
            transform.rotation = Quaternion.Euler(0f, facingYaw, 0f);
        }

        void DealDamage(double amount)
        {
            if (amount <= 0 || target == null) return;
            IRaidDamageable victim = target.GetComponentInParent<IRaidDamageable>();
            if (victim != null) victim.TakeRaidDamage((float)amount);
        }

        public void TakeRaidDamage(float amount)
        {
            if (IsDead || amount <= 0f) return;
            alerted = true;
            health -= amount;
            if (health <= 0f) Die();
        }

        void Die()
        {
            IsDead = true;
            health = 0f;
            Destroy(gameObject);
        }
    }
}
