using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RunicArcana
{
    /// <summary>Asks before doing something that can't be undone. Pauses the game while it's open; Escape cancels.</summary>
    public class ConfirmDialog : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private TMP_Text confirmLabel;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;

        private static ConfirmDialog instance;
        private Action onConfirm;

        private void Awake()
        {
            instance = this;
            root.SetActive(false);
            confirmButton.onClick.AddListener(Confirm);
            cancelButton.onClick.AddListener(Close);
        }

        private void Update()
        {
            if (root.activeSelf && GameInput.PausePressed) Close();
        }

        public static void Show(string title, string body, string confirm, Action onConfirm)
        {
            instance.titleText.text = title;
            instance.bodyText.text = body;
            instance.confirmLabel.text = confirm;
            instance.onConfirm = onConfirm;
            instance.root.SetActive(true);
            TimeControl.SetPaused(instance, true);
        }

        private void Confirm()
        {
            Close();
            onConfirm?.Invoke();
        }

        private void Close()
        {
            root.SetActive(false);
            TimeControl.SetPaused(this, false);
        }
    }
}
