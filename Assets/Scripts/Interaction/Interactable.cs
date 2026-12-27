using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace RunicArcana
{
    /// <summary>Something the player walks up to and uses with the interact key. Handles range and the fading prompt.</summary>
    public abstract class Interactable : MonoBehaviour
    {
        private const float PromptFadeSpeed = 4f;

        [FormerlySerializedAs("interactionPrompt")]
        [SerializeField] private TMP_Text promptText;

        protected bool PlayerInRange { get; private set; }

        /// <summary>Hide the prompt while whatever it offered is already happening.</summary>
        protected virtual bool ShowPrompt => true;

        protected virtual void Start() => PrepareHidden(promptText);

        protected virtual void Update()
        {
            FadeTowards(promptText, PlayerInRange && ShowPrompt);
            if (PlayerInRange && GameInput.InteractPressed) Interact();
        }

        protected abstract void Interact();

        protected virtual void OnPlayerLeft() { }

        protected static void PrepareHidden(TMP_Text text)
        {
            if (text == null) return;
            text.alpha = 0f;
            text.gameObject.SetActive(true);
        }

        protected static void FadeTowards(TMP_Text text, bool visible)
        {
            if (text != null) text.alpha = Mathf.MoveTowards(text.alpha, visible ? 1f : 0f, PromptFadeSpeed * Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player")) PlayerInRange = true;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            PlayerInRange = false;
            OnPlayerLeft();
        }
    }
}
