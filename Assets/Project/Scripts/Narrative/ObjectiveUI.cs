
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dissonance.Narrative
{
    public sealed class ObjectiveUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TMP_Text objectiveText;
        [SerializeField] private NarrativeManager narrativeManager;

        private Image objectiveBannerImage;

        private void Start()
        {
            // Find the manager reference if it wasn't assigned.
            // This runs once, not every frame.
            if (narrativeManager == null)
            {
                narrativeManager = NarrativeManager.Instance;
            }

            if (narrativeManager == null)
            {
                Debug.LogError(
                    "ObjectiveUI: No NarrativeManager found. " +
                    "Assign one in the Inspector.",
                    this
                );

                return;
            }

            if (objectiveText == null)
            {
                Debug.LogError(
                    "ObjectiveUI: Objective Text is not assigned.",
                    this
                );

                return;
            }

            // Find the Image component on the objective banner.
            // We disable the Image, not its GameObject,
            // so this script can continue listening for updates.
            if (objectiveText.transform.parent != null)
            {
                objectiveBannerImage =
                    objectiveText.transform.parent.GetComponent<Image>();
            }

            // Subscribe to objective changes.
            narrativeManager.ObjectiveChanged += OnObjectiveChanged;
            narrativeManager.ObjectiveCompleted += OnObjectiveCompleted;

            // Display the current objective immediately.
            RefreshObjective();
        }

        private void OnDestroy()
        {
            if (narrativeManager == null)
            {
                return;
            }

            narrativeManager.ObjectiveChanged -= OnObjectiveChanged;
            narrativeManager.ObjectiveCompleted -= OnObjectiveCompleted;
        }

        private void RefreshObjective()
        {
            ObjectiveData objective = narrativeManager.CurrentObjective;

            // Hide the task if there is no active objective
            // or if the current objective has been completed.
            if (objective == null ||
                narrativeManager.IsObjectiveCompleted(objective.ObjectiveId))
            {
                objectiveText.text = string.Empty;
                objectiveText.enabled = false;

                if (objectiveBannerImage != null)
                {
                    objectiveBannerImage.enabled = false;
                }

                return;
            }

            // Display the current objective.
            objectiveText.text = objective.ObjectiveTitle;
            objectiveText.enabled = true;

            if (objectiveBannerImage != null)
            {
                objectiveBannerImage.enabled = true;
            }
        }

        private void OnObjectiveChanged(ObjectiveData objective)
        {
            RefreshObjective();
        }

        private void OnObjectiveCompleted(ObjectiveData objective)
        {
            RefreshObjective();
        }
    }
}
