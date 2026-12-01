
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Dissonance.Player;
using Dissonance.Narrative;

namespace Dissonance.Dialogue
{
    public sealed class ConversationManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private ConversationUI conversationUI;

        [Header("Input")]
        [SerializeField] private float scrollThreshold = 0.1f;

        [Header("Reply Settings")]
        [SerializeField, Min(0f)] private float minimumReplyDuration = 2f;
        [SerializeField, Min(0f)] private float maximumReplyDuration = 5f;
        [SerializeField, Min(0f)] private float secondsPerReplyCharacter = 0.045f;

        private InputAction lookAction;
        private InputAction interactAction;

        private ConversationData currentConversation;
        private DialogueNodeData currentNode;

        private int selectedIndex;
        private bool conversationActive;
        private bool showingReply;

        private Coroutine replyCoroutine;

        public bool IsConversationActive => conversationActive;

        private void Awake()
        {
            if (playerInput == null ||
                playerController == null ||
                conversationUI == null)
            {
                Debug.LogError(
                    "ConversationManager: Assign all required references.",
                    this
                );

                enabled = false;
                return;
            }

            if (playerInput.actions == null)
            {
                Debug.LogError(
                    "ConversationManager: PlayerInput has no Input Actions asset.",
                    this
                );

                enabled = false;
                return;
            }

            lookAction = playerInput.actions.FindAction("Look", false);
            interactAction = playerInput.actions.FindAction("Interact", false);

            if (lookAction == null || interactAction == null)
            {
                Debug.LogError(
                    "ConversationManager: Look and Interact actions are required.",
                    this
                );

                enabled = false;
                return;
            }
        }

        private void OnEnable()
        {
            if (conversationUI != null)
            {
                conversationUI.OptionConfirmed += OnOptionConfirmed;
            }

            if (interactAction != null)
            {
                interactAction.performed += OnInteract;
            }
        }

        private void OnDisable()
        {
            if (conversationUI != null)
            {
                conversationUI.OptionConfirmed -= OnOptionConfirmed;
            }

            if (interactAction != null)
            {
                interactAction.performed -= OnInteract;
            }

            EndConversation();
        }

        private void Update()
        {
            if (!conversationActive ||
                showingReply ||
                currentNode == null)
            {
                return;
            }

            HandleOptionScrolling();
        }

        public void StartConversation(ConversationData conversation)
        {
            if (conversationActive)
            {
                return;
            }

            if (conversation == null ||
                conversation.StartingNode == null)
            {
                Debug.LogWarning(
                    "ConversationManager: Conversation has no starting node.",
                    this
                );

                return;
            }

            currentConversation = conversation;
            currentNode = conversation.StartingNode;

            selectedIndex = 0;
            conversationActive = true;
            showingReply = false;

            playerController.SetMovementLocked(true);
            playerController.BeginConversationLook();

            DisplayCurrentNode();
        }

        private void OnInteract(InputAction.CallbackContext context)
        {
            if (!conversationActive ||
                showingReply ||
                currentNode == null)
            {
                return;
            }

            if (currentNode.Options.Count == 0)
            {
                return;
            }

            conversationUI.ConfirmSelection(selectedIndex);
        }

        private void HandleOptionScrolling()
        {
            if (currentNode.Options.Count == 0)
            {
                return;
            }

            if (Mouse.current == null)
            {
                return;
            }

            float scrollY = Mouse.current.scroll.ReadValue().y;

            if (scrollY > scrollThreshold)
            {
                ChangeSelection(-1);
            }
            else if (scrollY < -scrollThreshold)
            {
                ChangeSelection(1);
            }
        }

        private void ChangeSelection(int direction)
        {
            int count = currentNode.Options.Count;

            if (count == 0)
            {
                return;
            }

            selectedIndex =
                (selectedIndex + direction + count) % count;

            conversationUI.UpdateSelection(selectedIndex);
        }

        private void DisplayCurrentNode()
        {
            if (currentNode == null)
            {
                EndConversation();
                return;
            }

            selectedIndex = 0;

            // Assign this node's objective, if one is configured.
            if (currentNode.ObjectiveToSetOnEnter != null)
            {
                NarrativeManager narrativeManager =
                    NarrativeManager.Instance;

                if (narrativeManager != null)
                {
                    narrativeManager.SetObjective(
                        currentNode.ObjectiveToSetOnEnter
                    );
                }
                else
                {
                    Debug.LogWarning(
                        "ConversationManager: Cannot set the dialogue objective " +
                        "because no NarrativeManager exists in the scene.",
                        this
                    );
                }
            }

            conversationUI.ShowNode(
                currentNode.SpeakerName,
                currentNode.DialogueText,
                currentNode.Options,
                selectedIndex
            );
        }

        private void OnOptionConfirmed(int index)
        {
            if (!conversationActive ||
                showingReply ||
                currentNode == null ||
                index < 0 ||
                index >= currentNode.Options.Count)
            {
                return;
            }

            DialogueOptionData option = currentNode.Options[index];

            // An advancing option moves to the next dialogue node.
            if (option.AdvancesConversation)
            {
                if (option.NextNode != null)
                {
                    currentNode = option.NextNode;
                    DisplayCurrentNode();
                }
                else
                {
                    EndConversation();
                }

                return;
            }

            // A non-advancing option displays its reply.
            replyCoroutine = StartCoroutine(ShowLoopReply(option));
        }

        private IEnumerator ShowLoopReply(DialogueOptionData option)
        {
            showingReply = true;

            conversationUI.ShowReply(
                currentNode.SpeakerName,
                option.ReplyText
            );

            float displayDuration = Mathf.Clamp(
                option.ReplyText.Length * secondsPerReplyCharacter,
                minimumReplyDuration,
                maximumReplyDuration
            );

            yield return new WaitForSecondsRealtime(displayDuration);

            // Return to the original dialogue choices.
            if (conversationActive && currentNode != null)
            {
                conversationUI.ShowNode(
                    currentNode.SpeakerName,
                    currentNode.DialogueText,
                    currentNode.Options,
                    selectedIndex
                );
            }

            showingReply = false;
            replyCoroutine = null;
        }

        public void EndConversation()
        {
            if (replyCoroutine != null)
            {
                StopCoroutine(replyCoroutine);
                replyCoroutine = null;
            }

            showingReply = false;

            if (!conversationActive)
            {
                return;
            }

            conversationActive = false;

            playerController.EndConversationLook();
            playerController.SetMovementLocked(false);

            if (conversationUI != null)
            {
                conversationUI.Hide();
            }

            currentConversation = null;
            currentNode = null;
            selectedIndex = 0;
        }
    }
}
