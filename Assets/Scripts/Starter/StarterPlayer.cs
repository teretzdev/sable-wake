// Minimal WASD starter player. Replace it with the real player controller (planning/12, 02).
// Uses the old Input Manager (activeInputHandler: 0 in ProjectSettings.asset), like the rest of
// the current project settings.

using UnityEngine;

namespace Breachline.Starter
{
    [RequireComponent(typeof(CharacterController))]
    public class StarterPlayer : MonoBehaviour
    {
        // planning/27 guess: foot speed 6.5 m/s.
        public float moveSpeed = 6.5f;
        public float gravity = -20f;
        public Transform cameraTransform;
        public Vector3 cameraOffset = new Vector3(0f, 10f, -12f);

        private CharacterController cc;
        private float vertical;

        private void Awake()
        {
            cc = GetComponent<CharacterController>();
        }

        private void Update()
        {
            var x = Input.GetAxisRaw("Horizontal");
            var z = Input.GetAxisRaw("Vertical");
            var move = new Vector3(x, 0f, z);
            if (move.sqrMagnitude > 1f) move.Normalize();
            vertical = cc.isGrounded ? -2f : vertical + gravity * Time.deltaTime;
            cc.Move((move * moveSpeed + Vector3.up * vertical) * Time.deltaTime);
        }

        private void LateUpdate()
        {
            if (cameraTransform == null) return;
            cameraTransform.position = transform.position + cameraOffset;
            cameraTransform.LookAt(transform.position + Vector3.up * 1.2f);
        }
    }
}
