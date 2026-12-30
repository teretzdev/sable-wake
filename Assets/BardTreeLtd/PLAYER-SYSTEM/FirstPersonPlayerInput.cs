using UnityEngine;
using UnityEngine.InputSystem;

namespace BardTreeLtd.Player
{
    // Holds the player's current input values, separated from the controller that consumes them so
    // that another system can suppress input without knowing anything about locomotion. The dialogue
    // module's player-control policy drives exactly these setters every frame to hold the player
    // still during a conversation; nothing here knows that dialogue exists.
    //
    // The setter-per-value shape is deliberate rather than incidental: it is what lets a suppressor
    // overwrite a value after the Input System has written it, in the same frame, without racing
    // callback order.
    //
    // Reads first so a suppressor ordered after it can overwrite the values before the controller and animators consume them.
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(ExecutionOrder)]
    public sealed class FirstPersonPlayerInput : MonoBehaviour
    {
        public const int ExecutionOrder = -200;

        const string DefaultAssetPath = "PLAYER-SYSTEM/Input/PlayerInputActions";
        const string DefaultActionMap = "Player";

        [Header("Actions")]
        [SerializeField] InputActionAsset playerInputActions;
        [SerializeField] string actionMapName = DefaultActionMap;

        [Header("Values")]
        [SerializeField] bool analogMovement;
        [SerializeField] bool cursorInputForLook = true;

        InputActionMap actionMap;
        InputAction moveAction;
        InputAction lookAction;
        InputAction jumpAction;
        InputAction sprintAction;

        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public bool Jump { get; private set; }
        public bool Sprint { get; private set; }
        public bool AnalogMovement => analogMovement;

        // Gates whether look input is accepted at all. A suppressor flips this off and restores the
        // previous value when it is done, rather than fighting the per-frame value.
        public bool CursorInputForLook
        {
            get => cursorInputForLook;
            set => cursorInputForLook = value;
        }

        public void MoveInput(Vector2 value) => Move = value;

        public void LookInput(Vector2 value) => Look = value;

        public void JumpInput(bool value) => Jump = value;

        public void SprintInput(bool value) => Sprint = value;

        void OnEnable()
        {
            if (!TryResolveActions())
                return;

            actionMap.Enable();
        }

        void OnDisable()
        {
            actionMap?.Disable();

            // Anything mid-press when the component goes away would otherwise be latched forever.
            Move = Vector2.zero;
            Look = Vector2.zero;
            Jump = false;
            Sprint = false;
        }

        void Update()
        {
            if (actionMap == null)
                return;

            MoveInput(moveAction?.ReadValue<Vector2>() ?? Vector2.zero);

            // Read through the same gate the suppressor uses, so a disabled look does not
            // accumulate a delta that snaps the camera the moment it is re-enabled.
            LookInput(cursorInputForLook ? lookAction?.ReadValue<Vector2>() ?? Vector2.zero : Vector2.zero);

            JumpInput(jumpAction?.IsPressed() ?? false);
            SprintInput(sprintAction?.IsPressed() ?? false);
        }

        // Serialized asset first, then Resources, mirroring how DialogueInputService resolves its
        // own asset. A missing asset warns once and leaves the component inert rather than throwing
        // every frame.
        bool TryResolveActions()
        {
            if (actionMap != null)
                return true;

            var asset = playerInputActions != null
                ? playerInputActions
                : Resources.Load<InputActionAsset>(DefaultAssetPath);

            if (asset == null)
            {
                Debug.LogWarning(
                    $"No player input actions assigned and none found at Resources/{DefaultAssetPath}. " +
                    $"{nameof(FirstPersonPlayerInput)} on '{name}' will not read any input.", this);
                return false;
            }

            var mapName = string.IsNullOrWhiteSpace(actionMapName) ? DefaultActionMap : actionMapName;
            actionMap = asset.FindActionMap(mapName);

            if (actionMap == null)
            {
                Debug.LogWarning(
                    $"Player input actions '{asset.name}' has no '{mapName}' action map, so " +
                    $"{nameof(FirstPersonPlayerInput)} on '{name}' will not read any input.", this);
                return false;
            }

            moveAction = actionMap.FindAction("Move");
            lookAction = actionMap.FindAction("Look");
            jumpAction = actionMap.FindAction("Jump");
            sprintAction = actionMap.FindAction("Sprint");

            return true;
        }
    }
}
