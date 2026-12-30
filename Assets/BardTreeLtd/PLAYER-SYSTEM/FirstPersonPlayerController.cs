using UnityEngine;
using UnityEngine.InputSystem;

namespace BardTreeLtd.Player
{
    // A first-person character controller that reads every input value from FirstPersonPlayerInput
    // and nothing from the devices directly. That indirection is the whole point: it is what lets
    // the dialogue player-control policy hold the player still during a conversation.
    //
    // Owns the cursor during gameplay -- hidden and locked, as a first-person game wants -- but
    // yields it whenever something else has claimed it through PlayerCursorSuppression. That
    // arbitration is the whole point: the sample controller this replaces re-locked the cursor on
    // any left click unconditionally, which silently defeated the conversation cursor policy the
    // moment a player clicked a dialogue option.
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(FirstPersonPlayerInput))]
    [DisallowMultipleComponent]
    public sealed class FirstPersonPlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] float moveSpeed = 4f;
        [SerializeField, Min(0f)] float sprintSpeed = 7f;
        [SerializeField, Min(0f)] float jumpHeight = 1.2f;
        [SerializeField] float gravity = -9.81f;

        [Header("Look")]
        [SerializeField, Min(0f)] float lookSensitivity = 0.15f;
        [SerializeField, Range(0f, 89f)] float pitchClamp = 80f;

        // Left empty, the first child camera is used. Serialized so a rig with several cameras, or
        // one whose camera is not a child, can say which transform carries the pitch.
        [SerializeField] Transform lookTarget;

        [Header("Cursor")]
        [SerializeField] bool lockCursorDuringGameplay = true;

        CharacterController controller;
        FirstPersonPlayerInput input;
        Transform resolvedLookTarget;
        float verticalVelocity;
        float pitch;

        // Grounded gravity is held slightly negative rather than at zero so the controller keeps
        // reporting grounded on slopes and stair steps instead of chattering.
        public const float GroundedVerticalVelocity = -2f;

        public float Pitch => pitch;

        public float PitchClamp => pitchClamp;

        public float Gravity => gravity;

        public Transform LookTarget => resolvedLookTarget != null ? resolvedLookTarget : resolvedLookTarget = ResolveLookTarget();

        // For something steering the view while this controller is disabled, so control hands back at the same pitch.
        public void SetPitch(float degrees)
        {
            pitch = Mathf.Clamp(degrees, -pitchClamp, pitchClamp);

            if (LookTarget != null)
                LookTarget.localEulerAngles = new Vector3(pitch, 0f, 0f);
        }

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<FirstPersonPlayerInput>();
            resolvedLookTarget = ResolveLookTarget();
        }

        void OnEnable()
        {
            if (ShouldOwnCursor(lockCursorDuringGameplay, PlayerCursorSuppression.IsSuppressed))
                SetCursorLocked(true);
        }

        void Update()
        {
            if (controller == null || input == null)
                return;

            HandleCursor();
            HandleLook();
            HandleMove();
        }

        // Whether this controller may drive the cursor right now. Split out as a pure function
        // because the Cursor write itself cannot be asserted in a headless test run -- lockState is
        // silently ignored under -nographics -- but this decision can.
        public static bool ShouldOwnCursor(bool lockDuringGameplay, bool suppressed)
        {
            return lockDuringGameplay && !suppressed;
        }

        void HandleCursor()
        {
            if (!ShouldOwnCursor(lockCursorDuringGameplay, PlayerCursorSuppression.IsSuppressed))
                return;

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                // Locking hides the cursor as a side effect, but say so explicitly: something else
                // may have set visible while the lock was held.
                if (Cursor.visible)
                    Cursor.visible = false;

                return;
            }

            // Re-locked on a click rather than every frame, so that Escape still frees the cursor in
            // the Editor instead of being fought back within one frame. This is the same gesture the
            // old sample controller used -- the difference is the suppression check above, which
            // stops it stealing the cursor back from a conversation.
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                SetCursorLocked(true);
        }

        static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        void HandleLook()
        {
            var delta = input.Look * lookSensitivity;

            if (delta.sqrMagnitude > 0f)
                transform.Rotate(Vector3.up, delta.x, Space.Self);

            if (resolvedLookTarget == null)
                return;

            pitch = Mathf.Clamp(pitch - delta.y, -pitchClamp, pitchClamp);
            resolvedLookTarget.localEulerAngles = new Vector3(pitch, 0f, 0f);
        }

        void HandleMove()
        {
            var move = input.Move;

            // Normalised for digital input so diagonals are not faster; left raw for analog sticks
            // so partial deflection still means partial speed.
            var planar = input.AnalogMovement
                ? Vector3.ClampMagnitude(new Vector3(move.x, 0f, move.y), 1f)
                : new Vector3(move.x, 0f, move.y).normalized;

            var speed = input.Sprint ? sprintSpeed : moveSpeed;
            var direction = transform.TransformDirection(planar) * speed;

            if (controller.isGrounded)
            {
                if (verticalVelocity < 0f)
                    verticalVelocity = GroundedVerticalVelocity;

                if (input.Jump)
                {
                    verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

                    // Consumed here rather than left for the input component to clear: holding the
                    // key would otherwise re-trigger every frame the controller touches the floor.
                    input.JumpInput(false);
                }
            }
            else
            {
                verticalVelocity += gravity * Time.deltaTime;
            }

            direction.y = verticalVelocity;
            controller.Move(direction * Time.deltaTime);
        }

        Transform ResolveLookTarget()
        {
            if (lookTarget != null)
                return lookTarget;

            var childCamera = GetComponentInChildren<Camera>();
            return childCamera != null ? childCamera.transform : null;
        }
    }
}
