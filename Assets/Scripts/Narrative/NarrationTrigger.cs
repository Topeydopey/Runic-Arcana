using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>Shows a line of narration the first time the player walks through.</summary>
    public class NarrationTrigger : MonoBehaviour
    {
        // Several triggers share one text object, so a new line has to cut off whichever is still showing.
        private static readonly Dictionary<TMP_Text, NarrationTrigger> showing = new();

        private const float TextHeightOnScreen = 0.05f;
        private const float MaxWidthOnScreen = 0.62f;

        [SerializeField] private TextMeshProUGUI narrationText;
        [SerializeField, TextArea] private string message;
        [SerializeField] private float fadeDuration = 1f;
        [SerializeField] private float displayDuration = 3f;

        private bool hasBeenTriggered;

        protected virtual Color TextColor => Color.white;

        protected virtual void Start()
        {
            if (!showing.ContainsKey(narrationText)) narrationText.alpha = 0f;
        }

        private void OnDestroy()
        {
            if (showing.TryGetValue(narrationText, out var current) && current == this) showing.Remove(narrationText);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasBeenTriggered || !other.CompareTag("Player")) return;
            hasBeenTriggered = true;

            if (showing.TryGetValue(narrationText, out var current) && current != null) current.StopAllCoroutines();
            showing[narrationText] = this;
            StartCoroutine(Display());
        }

        protected virtual void OnShown() { }

        private IEnumerator Display()
        {
            OnShown();
            narrationText.text = message;
            narrationText.color = TextColor;
            FitToScreen();
            yield return Fade(0f, 1f);
            yield return new WaitForSeconds(displayDuration);
            yield return Fade(1f, 0f);
            showing.Remove(narrationText);
        }

        /// <summary>
        /// The text floats in the world above the player, but cameras are zoomed differently per level.
        /// Sizes it against the view so it always looks the same and wraps instead of running off the screen.
        /// </summary>
        private void FitToScreen()
        {
            var view = Camera.main;
            float viewHeight = view.orthographicSize * 2f;
            var rect = narrationText.rectTransform;
            rect.pivot = new Vector2(0.5f, 0f);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, viewHeight * view.aspect * MaxWidthOnScreen / rect.lossyScale.x);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, viewHeight / rect.lossyScale.y);
            narrationText.margin = Vector4.zero;
            narrationText.fontSize = viewHeight * TextHeightOnScreen / rect.lossyScale.y;
            narrationText.textWrappingMode = TextWrappingModes.Normal;
            // Extra lines grow upwards, away from the player.
            narrationText.alignment = TextAlignmentOptions.Bottom;
        }

        private IEnumerator Fade(float from, float to)
        {
            for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
            {
                narrationText.alpha = Mathf.Lerp(from, to, t / fadeDuration);
                yield return null;
            }
            narrationText.alpha = to;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => showing.Clear();
    }
}
