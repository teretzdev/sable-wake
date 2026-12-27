// METADATA file_path: `Assets/Junkyard/JunkyardPilot.cs`
// Junkyard Step 1 — placeholder pilot: movement (5 m/s), 100 HP, placeholder pistol
// (20 dmg, 2 shots/s, 30 m, infinite ammo). No project rules; self-contained.
// Hook up: add to a Player capsule, assign pistolTransform & muzzle, add a main camera child.
using UnityEngine;

namespace LLMController.Junkyard
{
    public class JunkyardPilot : MonoBehaviour
    {
        [Header("Movement")]
        [Tooltip("metres per second — design doc: 5 m/s")]
        public float moveSpeed = 5f;
        [Tooltip("cancels salvage hold when moving faster than this")]
        public float holdCancelSpeed = 0.5f;

        [Header("Health")]
        [Tooltip("design doc: 100 HP")]
        public int maxHP = 100;
        [ReadOnly] public int currentHP;

        [Header("Pistol (placeholder)")]
        public Transform pistolTransform;   // the gun visual to aim
        public Transform muzzle;            // projectile spawn point
        [Tooltip("design doc: 20 dmg")]
        public int damage = 20;
        [Tooltip("design doc: 2 shots/s")]
        public float shotsPerSecond = 2f;
        [Tooltip("design doc: 30 m")]
        public float range = 30f;
        [Tooltip("design doc: infinite ammo")]
        public bool infiniteAmmo = true;
        public int ammoInMag = 999;
        public AudioClip shotSfx;
        public AudioClip hitSfx;

        [Header("References")]
        public Camera playerCamera;
        public JunkyardHUD hud;             // optional, assigned by JunkyardManager

        float nextShotTime;
        bool isDead;

        void Awake()
        {
            currentHP = maxHP;
            if (playerCamera == null) playerCamera = Camera.main;
            if (hud == null) hud = FindFirstObjectByType<JunkyardHUD>();
            RefreshHUD();
        }

        void Update()
        {
            if (isDead) return;

            // Movement (WASD + arrows), XZ plane, camera-relative
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Vector3 wish = new Vector3(h, 0f, v).normalized;

            if (wish.sqrMagnitude > 0.0001f && playerCamera != null)
            {
                Vector3 camFwd = playerCamera.transform.forward; camFwd.y = 0f; camFwd.Normalize();
                Vector3 camRight = playerCamera.transform.right; camRight.y = 0f; camRight.Normalize();
                Vector3 worldDir = (camRight * wish.x + camFwd * wish.z).normalized;
                transform.position += worldDir * (moveSpeed * Time.deltaTime);
                transform.rotation = Quaternion.LookRotation(worldDir, Vector3.up);
            }

            // Aim pistol at crosshair / look direction
            if (pistolTransform != null && playerCamera != null)
            {
                Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                if (Physics.Raycast(ray, out var hit, range))
                    pistolTransform.LookAt(hit.point);
                else
                    pistolTransform.LookAt(transform.position + ray.direction * range);
            }

            // Fire
            if (Input.GetButton("Fire1") && Time.time >= nextShotTime)
                TryShoot();
        }

        void TryShoot()
        {
            if (!infiniteAmmo && ammoInMag <= 0) return;
            nextShotTime = Time.time + (1f / shotsPerSecond);

            if (playerCamera != null && Physics.Raycast(playerCamera.transform.position,
                    playerCamera.transform.forward, out var hit, range))
            {
                Debug.Log($"[JunkyardPilot] shot {hit.collider.name} at {hit.point}");
                if (shotSfx != null) AudioSource.PlayClipAtPoint(shotSfx, transform.position);
            }

            if (!infiniteAmmo) ammoInMag--;
            RefreshHUD();
        }

        public void TakeDamage(int amount)
        {
            if (isDead) return;
            currentHP = Mathf.Max(0, currentHP - amount);
            RefreshHUD();
            if (hitSfx != null) AudioSource.PlayClipAtPoint(hitSfx, transform.position);
            if (currentHP <= 0) Die();
        }

        void Die()
        {
            isDead = true;
            Debug.Log("[JunkyardPilot] PILOT DOWN — 100 HP depleted.");
            if (hud != null) hud.ShowMessage("PILOT DOWN — salvage run failed.");
            enabled = false;
        }

        void RefreshHUD()
        {
            if (hud != null) hud.SetHP(currentHP, maxHP);
        }

        public bool IsMovingFast() => wishSpeed() > holdCancelSpeed;

        float wishSpeed()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            return new Vector2(h, v).magnitude;
        }
    }
}
