// Animator driver for a Mech Constructor humanoid body on a squad unit (Dec 29, 2026).
// Sits on the "Mech Body" child of a Moveen unit (or on the body of the parkable player mech).
// It reads the real ground speed from the position change (so it works for both NavMeshAgent
// units and a CharacterController-driven mech), sets the Animator "Speed" parameter (Idle / Walk
// / Run) and fires "Attack" when the unit's Emerald AI combat target is in reach. Emerald AI
// still drives the hidden guard animator on the unit root; this component only animates the
// visible mech. While a mech is parked, MechPilotable disables this component and calls
// StopAnimation, so the mech idles under the crouch pose (MechPose).

using UnityEngine;

namespace Breachline.Ai
{
    public class MechBody : MonoBehaviour
    {
        public MoveenUnit unit;
        public Animator animator;
        public float walkSpeed = 0.3f;
        public float runSpeed = 2.9f;
        public float attackRange = 6.5f;
        public float attackCooldown = 1.7f;
        public float speedSmooth = 12f;
        /// <summary>True while a pilot drives the mech: no attack trigger from the old AI target.</summary>
        public bool piloted;

        /// <summary>Smoothed ground speed in metres per second.</summary>
        public float CurrentSpeed { get; private set; }
        /// <summary>How many times the Attack trigger was fired.</summary>
        public int AttackCount { get; private set; }
        /// <summary>Name of the animator state that is playing now (Idle, Walk, Run, Attack).</summary>
        public string StateName
        {
            get
            {
                if (animator == null || animator.runtimeAnimatorController == null) return "";
                var info = animator.GetCurrentAnimatorStateInfo(0);
                if (info.IsName("Attack")) return "Attack";
                if (info.IsName("Run")) return "Run";
                if (info.IsName("Walk")) return "Walk";
                if (info.IsName("Idle")) return "Idle";
                return "";
            }
        }

        Vector3 lastPos;
        float cooldown;

        void Start()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (unit == null) unit = GetComponentInParent<MoveenUnit>();
            lastPos = transform.position;
        }

        void OnEnable()
        {
            lastPos = transform.position;
            CurrentSpeed = 0f;
        }

        /// <summary>Drop the speed to zero and play Idle (used when the mech parks).</summary>
        public void StopAnimation()
        {
            CurrentSpeed = 0f;
            lastPos = transform.position;
            if (animator != null) animator.SetFloat("Speed", 0f);
        }

        void Update()
        {
            var dt = Time.deltaTime;
            if (dt <= 0.0001f) return;
            var moved = transform.position - lastPos;
            lastPos = transform.position;
            moved.y = 0f;
            var raw = moved.magnitude / dt;
            if (moved.magnitude > 4f) raw = 0f; // warp or teleport: do not count it as speed
            CurrentSpeed = Mathf.Lerp(CurrentSpeed, raw, 1f - Mathf.Exp(-speedSmooth * dt));

            if (animator == null) return;
            animator.SetFloat("Speed", CurrentSpeed);

            if (cooldown > 0f) cooldown -= dt;
            var target = unit != null && !piloted ? unit.CombatTarget : null;
            if (target != null && cooldown <= 0f && CurrentSpeed < 0.8f)
            {
                var flat = target.position - transform.position;
                flat.y = 0f;
                if (flat.magnitude <= attackRange)
                {
                    animator.SetTrigger("Attack");
                    AttackCount++;
                    cooldown = attackCooldown;
                }
            }
        }
    }
}
