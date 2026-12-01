
using System.Collections.Generic;
using UnityEngine;
using Dissonance.Narrative;

namespace Dissonance.Dialogue
{
    [CreateAssetMenu(
        fileName = "NewDialogueNode",
        menuName = "Dissonance/Dialogue/Dialogue Node"
    )]
    public sealed class DialogueNodeData : ScriptableObject
    {
        [SerializeField] private string speakerName;

        [TextArea(3, 8)]
        [SerializeField] private string dialogueText;

        [SerializeField]
        private List<DialogueOptionData> options = new();

        [Header("Optional Story Objective")]
        [SerializeField] private ObjectiveData objectiveToSetOnEnter;

        public string SpeakerName => speakerName;
        public string DialogueText => dialogueText;
        public IReadOnlyList<DialogueOptionData> Options => options;

        public ObjectiveData ObjectiveToSetOnEnter =>
            objectiveToSetOnEnter;
    }
}
