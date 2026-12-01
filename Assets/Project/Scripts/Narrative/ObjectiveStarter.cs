using UnityEngine;

namespace Dissonance.Narrative
{
    public sealed class ObjectiveStarter : MonoBehaviour
    {
        [SerializeField] private NarrativeManager narrativeManager;
        [SerializeField] private ObjectiveData startingObjective;

        private void Start()
        {
            if (narrativeManager == null || startingObjective == null)
            {
                Debug.LogError(
                    "ObjectiveStarter: Assign the manager and starting objective.",
                    this
                );

                return;
            }

            narrativeManager.SetObjective(startingObjective);
        }
    }
}