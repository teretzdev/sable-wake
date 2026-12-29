// Player controller for the Moveen biped robot (Dec 29, 2026).
// WASD moves the robot on the Ground and turns it to face the move direction. A camera behind
// the robot follows it. The robot's own procedural walk script steps the legs from the root
// movement. The object also carries the Emerald AI player bridge and Player faction (built by
// MoveenEmeraldBuilder), so Emerald AI enemies treat it as the player target.

using UnityEngine;

namespace Breachline.Ai
{
    [RequireComponent(typeof(CharacterController))]
    public class MoveenPlayerController : MonoBehaviour
    {
        public float moveSpeed = 5f;
        public float turnSpeed = 300f;
        public float gravity = -25f;
        public Transform cameraTransform;
        public Vector3 cameraOffset = new Vector3(0f, 12f, -22f);
        public float lookAtHeight = 3.5f;
        public bool inputEnabled = true;

        CharacterController cc;
        float vertical;

        public Vector3 MoveInput { get; private set; }

        void Awake()
        {
            cc = GetComponent<CharacterController>();
        }

        void Update()
        {
            float x = inputEnabled ? Input.GetAxisRaw("Horizontal") : 0f;
            float z = inputEnabled ? Input.GetAxisRaw("Vertical") : 0f;
            var move = new Vector3(x, 0f, z);
            if (move.sqrMagnitude > 1f) move.Normalize();
            MoveInput = move;

            if (cc.isGrounded) vertical = -2f;
            else vertical += gravity * Time.deltaTime;

            cc.Move((move * moveSpeed + Vector3.up * vertical) * Time.deltaTime);

            if (move.sqrMagnitude > 0.01f)
            {
                var target = Quaternion.LookRotation(move, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
            }
        }

        void LateUpdate()
        {
            if (cameraTransform == null) return;
            cameraTransform.position = transform.position + cameraOffset;
            var look = transform.position + Vector3.up * lookAtHeight;
            var dir = look - cameraTransform.position;
            if (dir.sqrMagnitude > 0.001f) cameraTransform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        }

        /// <summary>Move the player robot to a new spot (used by cut-screens and the self-test).</summary>
        public void Teleport(Vector3 pos, float yaw)
        {
            bool was = cc.enabled;
            cc.enabled = false;
            transform.position = pos;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            cc.enabled = was;
            vertical = 0f;
        }
    }
}
