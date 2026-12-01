using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Dissonance.Dialogue;

namespace Dissonance.Interaction
{
    public sealed class InteractionRaycaster : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private ConversationManager conversationManager;

        [Header("Interaction")]
        [SerializeField, Min(0.1f)] private float interactionRange = 2.25f;
        [SerializeField, Min(0.1f)] private float feedbackDuration = 2f;
        [SerializeField] private LayerMask interactionLayers = ~0;

        private InputAction interactAction;
        private IInteractable currentInteractable;
        private Interactable currentComponent;
        private float feedbackTimer;

        // Banner images (the parents of the TMP texts). Hiding the banner
        // hides its text child too, so no leftover text can remain visible.
        private GameObject promptBanner;
        private GameObject feedbackBanner;

        private void Awake()
        {
            if (playerCamera == null || playerInput == null)
            {
                Debug.LogError(
                    "InteractionRaycaster: Assign the player camera and PlayerInput.",
                    this
                );

                enabled = false;
                return;
            }

            if (playerInput.actions == null)
            {
                Debug.LogError(
                    "InteractionRaycaster: PlayerInput has no Input Actions asset.",
                    this
                );

                enabled = false;
                return;
            }

            interactAction = playerInput.actions.FindAction("Interact", false);

            if (interactAction == null)
            {
                Debug.LogError(
                    "InteractionRaycaster: Add an action named 'Interact' to your Input Actions asset.",
                    this
                );

                enabled = false;
                return;
            }

            if (promptText != null)
            {
                promptBanner = GetBanner(promptText);
            }

            if (feedbackText != null)
            {
                feedbackBanner = GetBanner(feedbackText);
            }

            // Hidden by default.
            HidePrompt();
            HideFeedback();
        }

        // The banner is the Image the text is parented to.
        private static GameObject GetBanner(TMP_Text text)
        {
            Transform parent = text.transform.parent;
            return parent != null ? parent.gameObject : text.gameObject;
        }

        // Activates the banner first, then makes sure the TMP child is
        // active/enabled and rebuilt. (The text component is serialized as
        // disabled in the scene, so it must be enabled here, after the banner
        // is active, rather than while the banner is hidden.)
        private static void ShowBanner(GameObject banner, TMP_Text text, string message)
        {
            // Already showing this message; nothing to do (runs every frame).
            if (banner != null && banner.activeSelf &&
                text.enabled && text.text == message)
            {
                return;
            }

            if (banner != null && !banner.activeSelf)
            {
                banner.SetActive(true);
            }

            if (!text.gameObject.activeSelf)
            {
                text.gameObject.SetActive(true);
            }

            text.enabled = true;
            text.text = message;
            text.ForceMeshUpdate();
        }

        private void ShowPrompt(string message)
        {
            if (promptText == null)
            {
                return;
            }

            ShowBanner(promptBanner, promptText, message);
        }

        private void HidePrompt()
        {
            if (promptText != null && promptText.text.Length > 0)
            {
                promptText.text = string.Empty;
            }

            if (promptBanner != null && promptBanner.activeSelf)
            {
                promptBanner.SetActive(false);
            }
        }

        private void ShowFeedback(string message)
        {
            if (feedbackText == null)
            {
                return;
            }

            ShowBanner(feedbackBanner, feedbackText, message);
        }

        private void HideFeedback()
        {
            feedbackTimer = 0f;

            if (feedbackText != null && feedbackText.text.Length > 0)
            {
                feedbackText.text = string.Empty;
            }

            if (feedbackBanner != null && feedbackBanner.activeSelf)
            {
                feedbackBanner.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (interactAction != null)
            {
                interactAction.performed += OnInteract;
            }
        }

        private void OnDisable()
        {
            if (interactAction != null)
            {
                interactAction.performed -= OnInteract;
            }
        }

        private void Update()
        {
            UpdateTarget();
            UpdateFeedback();
        }

        private void UpdateTarget()
        {
            // Do not show normal interaction prompts during conversations.
            if (conversationManager != null &&
                conversationManager.IsConversationActive)
            {
                currentInteractable = null;
                currentComponent = null;

                HidePrompt();
                HideFeedback();

                return;
            }

            // Find the object the player is looking at.
            currentInteractable = null;
            currentComponent = null;

            if (playerCamera != null &&
                Physics.Raycast(
                    playerCamera.transform.position,
                    playerCamera.transform.forward,
                    out RaycastHit hit,
                    interactionRange,
                    interactionLayers,
                    QueryTriggerInteraction.Ignore))
            {
                currentComponent =
                    hit.collider.GetComponentInParent<Interactable>();

                if (currentComponent != null &&
                    currentComponent.CanInteract)
                {
                    currentInteractable = currentComponent;
                }
            }

            // Feedback is only relevant while the player is still looking at
            // an interactable; hide it immediately once they look away.
            if (currentComponent == null)
            {
                HideFeedback();
            }

            // Display a prompt only when a valid interactable is targeted.
            bool showPrompt =
                currentInteractable != null &&
                !string.IsNullOrWhiteSpace(currentInteractable.Prompt);

            if (showPrompt)
            {
                ShowPrompt(currentInteractable.Prompt);
            }
            else
            {
                HidePrompt();
            }
        }

        private void OnInteract(InputAction.CallbackContext context)
        {
            // The ConversationManager handles E while dialogue is active.
            // Prevent the normal interaction system from starting the NPC again.
            if (conversationManager != null &&
                conversationManager.IsConversationActive)
            {
                return;
            }

            // Nothing to interact with.
            if (currentInteractable == null)
            {
                return;
            }

            // Perform the normal interaction.
            currentInteractable.Interact();

            // Display completion feedback when available.
            if (feedbackText != null && currentComponent != null)
            {
                string message = currentComponent.CompletionMessage;

                if (!string.IsNullOrWhiteSpace(message))
                {
                    ShowFeedback(message);
                    feedbackTimer = feedbackDuration;
                }
                else
                {
                    HideFeedback();
                }
            }
        }

        private void UpdateFeedback()
        {
            if (feedbackBanner == null || !feedbackBanner.activeSelf)
            {
                return;
            }

            feedbackTimer -= Time.deltaTime;

            if (feedbackTimer <= 0f)
            {
                HideFeedback();
            }
        }
    }
}