using UnityEngine;
using UnityEngine.InputSystem;

namespace Dissonance.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInput))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterController characterController;
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private Transform cameraPivot;

        [Header("Movement")]
        [SerializeField, Min(0.1f)] private float walkSpeed = 1.8f;
        [SerializeField, Min(0f)] private float gravity = 20f;

        [Header("Look")]
        [SerializeField, Min(0.01f)] private float mouseSensitivity = 0.12f;
        [SerializeField, Min(0.01f)] private float controllerSensitivity = 120f;
        [SerializeField] private bool invertLookY = false;
        [SerializeField] private float minimumPitch = -80f;
        [SerializeField] private float maximumPitch = 80f;

        [Header("Cursor")]
        [SerializeField] private bool lockCursorOnStart = true;

        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction pauseAction;

        private Vector2 moveInput;
        private Vector2 lookInput;

        private float verticalVelocity;
        private float pitch;

        private bool cursorLocked;

        private bool movementLocked;
        private bool conversationLookActive;

        private Quaternion conversationStartingRotation;

        private float conversationYaw;
        private float conversationPitch;

        private float conversationMinimumYaw = -90f;
        private float conversationMaximumYaw = 90f;

        private float conversationMinimumPitch = -80f;
        private float conversationMaximumPitch = 80f;

        private void Reset()
        {
            characterController = GetComponent<CharacterController>();
            playerInput = GetComponent<PlayerInput>();
        }

        private void Awake()
        {
            if (characterController == null)
            {
                characterController = GetComponent<CharacterController>();
            }

            if (playerInput == null)
            {
                playerInput = GetComponent<PlayerInput>();
            }

            if (cameraPivot == null)
            {
                Debug.LogError(
                    "FirstPersonController: Assign the Camera Pivot in the Inspector.",
                    this
                );

                enabled = false;
                return;
            }

            if (playerInput.actions == null)
            {
                Debug.LogError(
                    "FirstPersonController: Assign an Input Actions asset to PlayerInput.",
                    this
                );

                enabled = false;
                return;
            }

            moveAction = playerInput.actions.FindAction("Move", false);
            lookAction = playerInput.actions.FindAction("Look", false);
            pauseAction = playerInput.actions.FindAction("Pause", false);

            if (moveAction == null || lookAction == null)
            {
                Debug.LogError(
                    "FirstPersonController: The Input Actions asset must contain " +
                    "'Move' and 'Look' actions.",
                    this
                );

                enabled = false;
                return;
            }

            // Preserve the camera's existing horizontal orientation.
            pitch = cameraPivot.localEulerAngles.x;

            if (pitch > 180f)
            {
                pitch -= 360f;
            }

            pitch = Mathf.Clamp(pitch, minimumPitch, maximumPitch);
        }

        private void OnEnable()
        {
            if (playerInput == null || playerInput.actions == null)
            {
                return;
            }

            moveAction ??= playerInput.actions.FindAction("Move", false);
            lookAction ??= playerInput.actions.FindAction("Look", false);
            pauseAction ??= playerInput.actions.FindAction("Pause", false);

            if (moveAction != null)
            {
                moveAction.performed += OnMove;
                moveAction.canceled += OnMove;
            }

            if (lookAction != null)
            {
                lookAction.performed += OnLook;
                lookAction.canceled += OnLook;
            }

            if (pauseAction != null)
            {
                pauseAction.performed += OnPause;
            }
        }

        private void OnDisable()
        {
            if (moveAction != null)
            {
                moveAction.performed -= OnMove;
                moveAction.canceled -= OnMove;
            }

            if (lookAction != null)
            {
                lookAction.performed -= OnLook;
                lookAction.canceled -= OnLook;
            }

            if (pauseAction != null)
            {
                pauseAction.performed -= OnPause;
            }
        }

        private void Start()
        {
            if (lockCursorOnStart)
            {
                SetCursorLocked(true);
            }
        }

        private void Update()
        {
            if (conversationLookActive)
            {
                HandleConversationLook();
                return;
            }

            HandleMovement();
            HandleLook();
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
        }

        private void OnLook(InputAction.CallbackContext context)
        {
            lookInput = context.ReadValue<Vector2>();
        }

        private void OnPause(InputAction.CallbackContext context)
        {
            // Stage 1 behaviour: release or recapture the mouse.
            // A full pause menu can replace this behaviour in a later stage.
            SetCursorLocked(!cursorLocked);
        }

        private void HandleMovement()
        {
            if (movementLocked)
            {
                return;
            }

            Vector3 moveDirection =
                transform.right * moveInput.x +
                transform.forward * moveInput.y;

            moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

            if (characterController.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }
            else
            {
                verticalVelocity -= gravity * Time.deltaTime;
            }

            Vector3 velocity =
                moveDirection * walkSpeed +
                Vector3.up * verticalVelocity;

            characterController.Move(velocity * Time.deltaTime);
        }

        private void HandleLook()
        {
            if (!cursorLocked || lookInput.sqrMagnitude <= 0f)
            {
                return;
            }

            bool usingMouse = Mouse.current != null &&
                              Mouse.current.delta.IsActuated();

            float horizontalLook;
            float verticalLook;

            if (usingMouse)
            {
                // Mouse delta is already measured per frame.
                horizontalLook = lookInput.x * mouseSensitivity;
                verticalLook = lookInput.y * mouseSensitivity;
            }
            else
            {
                // A stick is a rate of rotation, so scale it by frame time.
                horizontalLook =
                    lookInput.x * controllerSensitivity * Time.deltaTime;

                verticalLook =
                    lookInput.y * controllerSensitivity * Time.deltaTime;
            }

            float yDirection = invertLookY ? 1f : -1f;

            transform.Rotate(
                Vector3.up,
                horizontalLook,
                Space.World
            );

            pitch += verticalLook * yDirection;
            pitch = Mathf.Clamp(pitch, minimumPitch, maximumPitch);

            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void SetCursorLocked(bool locked)
        {
            cursorLocked = locked;

            Cursor.lockState = locked
                ? CursorLockMode.Locked
                : CursorLockMode.None;

            Cursor.visible = !locked;

            if (!locked)
            {
                moveInput = Vector2.zero;
                lookInput = Vector2.zero;
            }
        }

        /// <summary>
        /// Allows a settings menu to change mouse sensitivity.
        /// </summary>
        public void SetMouseSensitivity(float sensitivity)
        {
            mouseSensitivity = Mathf.Max(0.01f, sensitivity);
        }

        /// <summary>
        /// Allows a settings menu to change controller sensitivity.
        /// </summary>
        public void SetControllerSensitivity(float sensitivity)
        {
            controllerSensitivity = Mathf.Max(0.01f, sensitivity);
        }

        /// <summary>
        /// Allows a settings menu to enable or disable vertical inversion.
        /// </summary>
        public void SetInvertLookY(bool inverted)
        {
            invertLookY = inverted;
        }

        /// <summary>
        /// Allows another system to lock or release the mouse cursor.
        /// </summary>
        public void SetLookEnabled(bool enabled)
        {
            SetCursorLocked(enabled);
        }

        public void SetMovementLocked(bool locked)
        {
            movementLocked = locked;
            moveInput = Vector2.zero;

            if (locked)
            {
                verticalVelocity = 0f;
            }
        }

        // Starts restricted camera-look mode for conversations.
        public void BeginConversationLook()
        {
            conversationLookActive = true;

            moveInput = Vector2.zero;
            lookInput = Vector2.zero;

            // Reset the horizontal camera offset.
            conversationYaw = 0f;

            // Preserve the direction the player was facing.
            conversationStartingRotation = transform.rotation;

            // Preserve the camera's current vertical angle.
            conversationPitch = pitch;

            SetCursorLocked(true);
        }

        // Ends restricted camera-look mode.
        public void EndConversationLook()
        {
            conversationLookActive = false;
            lookInput = Vector2.zero;

            // Restore the camera's normal local rotation.
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        // Allows the conversation system to configure camera limits.
        public void SetConversationLookLimits(
            float minimumYaw,
            float maximumYaw,
            float minimumPitch,
            float maximumPitch)
        {
            conversationMinimumYaw = minimumYaw;
            conversationMaximumYaw = maximumYaw;

            conversationMinimumPitch = minimumPitch;
            conversationMaximumPitch = maximumPitch;
        }

        // Handles camera rotation while a conversation is active.
        private void HandleConversationLook()
        {
            if (!cursorLocked || lookInput.sqrMagnitude <= 0f)
            {
                return;
            }

            bool usingMouse = Mouse.current != null &&
                              Mouse.current.delta.IsActuated();

            float horizontalLook;
            float verticalLook;

            if (usingMouse)
            {
                horizontalLook = lookInput.x * mouseSensitivity;
                verticalLook = lookInput.y * mouseSensitivity;
            }
            else
            {
                horizontalLook =
                    lookInput.x * controllerSensitivity * Time.deltaTime;

                verticalLook =
                    lookInput.y * controllerSensitivity * Time.deltaTime;
            }

            // Preserve the controller's existing Y-axis inversion setting.
            float yDirection = invertLookY ? 1f : -1f;

            conversationYaw += horizontalLook;
            conversationPitch += verticalLook * yDirection;

            // Restrict the camera's horizontal and vertical movement.
            conversationYaw = Mathf.Clamp(
                conversationYaw,
                conversationMinimumYaw,
                conversationMaximumYaw);

            conversationPitch = Mathf.Clamp(
                conversationPitch,
                conversationMinimumPitch,
                conversationMaximumPitch);

            // Keep the player's body facing the original direction.
            transform.rotation = conversationStartingRotation;

            // Rotate the camera relative to that original direction.
            cameraPivot.localRotation = Quaternion.Euler(
                conversationPitch,
                conversationYaw,
                0f);
        }
    }
}
