using System;
using TMPro;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>A bookshelf or sign whose text opens and closes with the interact key.</summary>
    public class ReadableSign : Interactable
    {
        [SerializeField] private TMP_Text messageText;

        private bool isOpen;

        public bool HasBeenRead { get; private set; }
        public event Action Read;

        protected override bool ShowPrompt => !isOpen;

        protected override void Start()
        {
            base.Start();
            PrepareHidden(messageText);
        }

        protected override void Update()
        {
            base.Update();
            FadeTowards(messageText, isOpen);
        }

        protected override void Interact()
        {
            isOpen = !isOpen;
            if (!isOpen || HasBeenRead) return;
            HasBeenRead = true;
            Read?.Invoke();
        }

        protected override void OnPlayerLeft() => isOpen = false;
    }
}
