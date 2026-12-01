using System;
using UnityEngine;

namespace Dissonance.Dialogue
{
    [Serializable]
    public sealed class DialogueOptionData
    {
        [SerializeField] private string optionText;
        [TextArea(2, 4)]
        [SerializeField] private string replyText;

        [SerializeField] private bool advancesConversation;

        [SerializeField] private DialogueNodeData nextNode;

        public string OptionText => optionText;
        public string ReplyText => replyText;
        public bool AdvancesConversation => advancesConversation;
        public DialogueNodeData NextNode => nextNode;
    }
}