using UnityEngine;

namespace Dissonance.Narrative
{
    [CreateAssetMenu(
        fileName = "NewObjective",
        menuName = "Dissonance/Narrative/Objective"
    )]
    public sealed class ObjectiveData : ScriptableObject
    {
        [Header("Objective")]
        [SerializeField] private string objectiveId;

        [SerializeField] private string objectiveTitle;

        [TextArea(2, 4)]
        [SerializeField] private string description;

        public string ObjectiveId => objectiveId;
        public string ObjectiveTitle => objectiveTitle;
        public string Description => description;
    }
}