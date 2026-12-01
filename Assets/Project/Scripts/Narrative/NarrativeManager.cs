
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dissonance.Narrative
{
    public sealed class NarrativeManager : MonoBehaviour
    {
        public static NarrativeManager Instance { get; private set; }

        public event Action<ObjectiveData> ObjectiveChanged;
        public event Action<ObjectiveData> ObjectiveCompleted;

        public ObjectiveData CurrentObjective { get; private set; }

        private bool objectiveCompleted;

        // Keeps a record of objectives completed earlier in the story.
        private readonly HashSet<string> completedObjectiveIds =
            new HashSet<string>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogError(
                    "Only one NarrativeManager should exist in a scene.",
                    this
                );

                enabled = false;
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void SetObjective(ObjectiveData objective)
        {
            CurrentObjective = objective;
            objectiveCompleted = false;

            ObjectiveChanged?.Invoke(CurrentObjective);

            if (CurrentObjective != null)
            {
                Debug.Log(
                    $"New objective: {CurrentObjective.ObjectiveTitle}",
                    this
                );
            }
        }

        public void CompleteObjective(string objectiveId)
        {
            if (CurrentObjective == null || objectiveCompleted)
            {
                return;
            }

            if (CurrentObjective.ObjectiveId != objectiveId)
            {
                return;
            }

            objectiveCompleted = true;

            // Remember this objective permanently for this
            // NarrativeManager instance, even after another
            // objective is assigned.
            completedObjectiveIds.Add(objectiveId);

            ObjectiveCompleted?.Invoke(CurrentObjective);

            Debug.Log(
                $"Objective completed: {CurrentObjective.ObjectiveTitle}",
                this
            );
        }

        // Checks whether the CURRENT objective has been completed.
        public bool IsObjectiveCompleted(string objectiveId)
        {
            return objectiveCompleted &&
                   CurrentObjective != null &&
                   CurrentObjective.ObjectiveId == objectiveId;
        }

        // Checks whether an objective was completed at any earlier
        // point during the current play session.
        public bool HasCompletedObjective(string objectiveId)
        {
            if (string.IsNullOrWhiteSpace(objectiveId))
            {
                return false;
            }

            return completedObjectiveIds.Contains(objectiveId);
        }
    }
}
