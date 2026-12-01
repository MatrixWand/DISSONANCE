using UnityEngine;

namespace Dissonance.Interaction
{
    [CreateAssetMenu(
        fileName = "NewInteractableData",
        menuName = "Dissonance/Interaction/Interactable Data"
    )]
    public sealed class InteractableData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string interactionId = "new_interaction";

        [Header("Player Prompt")]
        [SerializeField] private string prompt = "Press E to interact";

        [Header("Feedback")]
        [SerializeField] private string completionMessage = "Interaction complete.";

        [Header("Interaction Settings")]
        [SerializeField] private bool canRepeat = true;

        public string InteractionId => interactionId;
        public string Prompt => prompt;
        public string CompletionMessage => completionMessage;
        public bool CanRepeat => canRepeat;
    }
}