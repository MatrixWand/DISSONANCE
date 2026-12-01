
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Dissonance.Dialogue
{
    public sealed class ConversationUI : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private GameObject conversationPanel;

        [Header("Dialogue")]
        [SerializeField] private TMP_Text speakerText;
        [SerializeField] private TMP_Text dialogueText;

        [Header("Options")]
        [SerializeField] private Transform optionsContainer;
        [SerializeField] private TMP_Text optionTextPrefab;

        private readonly List<TMP_Text> optionTexts = new();

        public bool IsVisible =>
            conversationPanel != null &&
            conversationPanel.activeSelf;

        public event Action<int> OptionConfirmed;

        private void Awake()
        {
            Hide();
        }

        public void ShowNode(
            string speaker,
            string dialogue,
            IReadOnlyList<DialogueOptionData> options,
            int selectedIndex)
        {
            if (conversationPanel == null)
            {
                Debug.LogError(
                    "ConversationUI: Conversation Panel is not assigned.",
                    this);
                return;
            }

            conversationPanel.SetActive(true);

            if (speakerText != null)
            {
                speakerText.text = speaker;
            }

            if (dialogueText != null)
            {
                dialogueText.text = dialogue;
            }

            ClearOptions();

            if (optionsContainer == null || optionTextPrefab == null)
            {
                Debug.LogError(
                    "ConversationUI: Options Container or Option Text Prefab is missing.",
                    this);
                return;
            }

            for (int i = 0; i < options.Count; i++)
            {
                TMP_Text optionText = Instantiate(
                    optionTextPrefab,
                    optionsContainer);

                bool isSelected = i == selectedIndex;

                optionText.text =
                    (isSelected ? "> " : "  ") +
                    options[i].OptionText;

                optionText.color = isSelected
                    ? new Color32(214, 183, 123, 255)
                    : new Color32(169, 160, 141, 255);

                optionTexts.Add(optionText);
            }
        }

        public void ShowReply(string speaker, string reply)
        {
            if (conversationPanel == null)
            {
                Debug.LogError(
                    "ConversationUI: Conversation Panel is not assigned.",
                    this);
                return;
            }

            conversationPanel.SetActive(true);

            if (speakerText != null)
            {
                speakerText.text = speaker;
            }

            if (dialogueText != null)
            {
                dialogueText.text = reply;
            }

            // Hide the response options while the NPC replies.
            ClearOptions();
        }

        public void UpdateSelection(int selectedIndex)
        {
            for (int i = 0; i < optionTexts.Count; i++)
            {
                TMP_Text option = optionTexts[i];

                string currentText = option.text;

                if (currentText.StartsWith("> "))
                {
                    currentText = currentText.Substring(2);
                }
                else if (currentText.StartsWith("  "))
                {
                    currentText = currentText.Substring(2);
                }

                bool isSelected = i == selectedIndex;

                option.text =
                    (isSelected ? "> " : "  ") + currentText;

                option.color = isSelected
                    ? new Color32(214, 183, 123, 255)
                    : new Color32(169, 160, 141, 255);
            }
        }

        public void ConfirmSelection(int selectedIndex)
        {
            OptionConfirmed?.Invoke(selectedIndex);
        }

        public void Hide()
        {
            if (conversationPanel != null)
            {
                conversationPanel.SetActive(false);
            }

            ClearOptions();
        }

        private void ClearOptions()
        {
            for (int i = 0; i < optionTexts.Count; i++)
            {
                if (optionTexts[i] != null)
                {
                    Destroy(optionTexts[i].gameObject);
                }
            }

            optionTexts.Clear();
        }
    }
}
