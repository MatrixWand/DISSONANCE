using UnityEngine;

namespace Dissonance.Dialogue
{
    [CreateAssetMenu(
        fileName = "NewConversation",
        menuName = "Dissonance/Dialogue/Conversation"
    )]
    public sealed class ConversationData : ScriptableObject
    {
        [SerializeField] private DialogueNodeData startingNode;

        public DialogueNodeData StartingNode => startingNode;
    }
}