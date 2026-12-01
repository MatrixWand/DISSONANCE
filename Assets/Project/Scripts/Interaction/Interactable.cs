
using System;
using UnityEngine;
using UnityEngine.Events;
using Dissonance.Dialogue;
using Dissonance.Narrative;

namespace Dissonance.Interaction
{
    [RequireComponent(typeof(Collider))]
    public sealed class Interactable : MonoBehaviour, IInteractable
    {
        [Header("Configuration")]
        [SerializeField] private InteractableData data;

        [Header("Conversation")]
        [SerializeField] private ConversationData conversationData;
        [SerializeField] private ConversationManager conversationManager;

        [Header("Conversation Sequence")]
        [SerializeField] private ConversationStage[] conversationStages;

        [Header("Events")]
        [SerializeField] private UnityEvent onInteractionStarted;
        [SerializeField] private UnityEvent onInteractionCompleted;

        [Header("Objective Completion")]
        [SerializeField] private string completesObjectiveId;

        [SerializeField] private ObjectiveData nextObjectiveToSet;

        private bool hasCompleted;
        private int nextConversationStageIndex;

        [Serializable]
        private class ConversationStage
        {
            [SerializeField] private ConversationData conversation;

            [Tooltip(
                "The player must have completed this objective " +
                "before this conversation becomes available. " +
                "Leave empty for the first conversation."
            )]
            [SerializeField] private string requiredCompletedObjectiveId;

            public ConversationData Conversation => conversation;

            public string RequiredCompletedObjectiveId =>
                requiredCompletedObjectiveId;
        }

        private bool HasConversationSequence =>
            conversationStages != null &&
            conversationStages.Length > 0;

        public bool CanInteract
        {
            get
            {
                if (data == null)
                {
                    return false;
                }

                // NPCs using conversation sequences can be
                // approached again whenever their next stage
                // becomes available.
                if (HasConversationSequence)
                {
                    return CanStartNextConversation();
                }

                // Preserve the original behaviour for
                // ordinary interactable objects.
                return data.CanRepeat || !hasCompleted;
            }
        }

        public string Prompt =>
            data != null ? data.Prompt : string.Empty;

        public string CompletionMessage =>
            data != null &&
            conversationData == null &&
            !HasConversationSequence
                ? data.CompletionMessage
                : string.Empty;

        private void Reset()
        {
            Collider objectCollider = GetComponent<Collider>();

            if (objectCollider != null)
            {
                objectCollider.isTrigger = false;
            }
        }

        private bool CanStartNextConversation()
        {
            if (conversationManager == null)
            {
                return false;
            }

            if (nextConversationStageIndex >= conversationStages.Length)
            {
                return false;
            }

            ConversationStage stage =
                conversationStages[nextConversationStageIndex];

            if (stage == null || stage.Conversation == null)
            {
                return false;
            }

            // The first conversation can have no requirement.
            if (string.IsNullOrWhiteSpace(
                stage.RequiredCompletedObjectiveId))
            {
                return true;
            }

            NarrativeManager narrativeManager =
                NarrativeManager.Instance;

            if (narrativeManager == null)
            {
                return false;
            }

            return narrativeManager.HasCompletedObjective(
                stage.RequiredCompletedObjectiveId
            );
        }

        public void Interact()
        {
            if (!CanInteract)
            {
                return;
            }

            onInteractionStarted?.Invoke();

            hasCompleted = true;

            onInteractionCompleted?.Invoke();

            // Start the next conversation in the sequence.
            if (HasConversationSequence)
            {
                StartNextConversation();
            }
            // Preserve the original single-conversation setup.
            else if (conversationData != null)
            {
                if (conversationManager != null)
                {
                    Debug.Log(
                        $"Starting conversation: {conversationData.name}",
                        this
                    );

                    conversationManager.StartConversation(conversationData);
                }
                else
                {
                    Debug.LogError(
                        $"'{gameObject.name}' has conversation data assigned, " +
                        "but no ConversationManager is assigned.",
                        this
                    );
                }
            }

            // Preserve the original objective completion behaviour.
            if (!string.IsNullOrWhiteSpace(completesObjectiveId))
            {
                NarrativeManager narrativeManager =
                    NarrativeManager.Instance;

                if (narrativeManager != null)
                {
                    narrativeManager.CompleteObjective(
                        completesObjectiveId
                    );

                    if (narrativeManager.IsObjectiveCompleted(
                        completesObjectiveId))
                    {
                        if (nextObjectiveToSet != null)
                        {
                            narrativeManager.SetObjective(
                                nextObjectiveToSet
                            );
                        }
                    }
                }
            }

            Debug.Log(
                $"Interaction completed: {gameObject.name}",
                this
            );
        }

        private void StartNextConversation()
        {
            ConversationStage stage =
                conversationStages[nextConversationStageIndex];

            if (stage == null || stage.Conversation == null)
            {
                Debug.LogError(
                    $"'{gameObject.name}' has an invalid conversation stage.",
                    this
                );

                return;
            }

            Debug.Log(
                $"Starting conversation stage " +
                $"{nextConversationStageIndex + 1}: " +
                $"{stage.Conversation.name}",
                this
            );

            conversationManager.StartConversation(stage.Conversation);

            // Move to the next stage. It will remain unavailable
            // until its required objective has been completed.
            nextConversationStageIndex++;
        }
    }
}
