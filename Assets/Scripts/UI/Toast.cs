using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RunicArcana
{
    /// <summary>Short announcements at the top of the screen. Several in a row queue up instead of overlapping.</summary>
    public class Toast : MonoBehaviour
    {
        private readonly struct Message
        {
            public readonly string Title, Body;
            public readonly Sprite Icon;
            public readonly float Duration;
            public Message(string title, string body, Sprite icon, float duration) { Title = title; Body = body; Icon = icon; Duration = duration; }
        }

        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private Image icon;
        [SerializeField] private float fadeDuration = 0.25f;
        [SerializeField] private float displayDuration = 3f;

        private static Toast instance;
        private readonly Queue<Message> queue = new();
        private bool isShowing;

        private void Awake()
        {
            instance = this;
            group.alpha = 0f;
        }

        public static void Show(string title, string body = "", Sprite icon = null)
        {
            if (instance == null) return;
            instance.queue.Enqueue(new Message(title, body, icon, instance.displayDuration));
            if (!instance.isShowing) instance.StartCoroutine(instance.ShowQueued());
        }

        /// <summary>Replaces whatever is showing. For questions the player has a limited time to answer.</summary>
        public static void ShowNow(string title, string body, Sprite icon, float duration)
        {
            if (instance == null) return;
            instance.StopAllCoroutines();
            instance.queue.Clear();
            instance.queue.Enqueue(new Message(title, body, icon, duration));
            instance.StartCoroutine(instance.ShowQueued());
        }

        private IEnumerator ShowQueued()
        {
            isShowing = true;
            while (queue.Count > 0)
            {
                var message = queue.Dequeue();
                titleText.text = message.Title;
                bodyText.text = message.Body;
                bodyText.gameObject.SetActive(message.Body.Length > 0);
                icon.sprite = message.Icon;
                icon.gameObject.SetActive(message.Icon != null);

                yield return Fade(1f);
                // Unscaled, because runes are usually learned in drawing slow motion.
                yield return new WaitForSecondsRealtime(message.Duration);
                yield return Fade(0f);
            }
            isShowing = false;
        }

        private IEnumerator Fade(float target)
        {
            while (!Mathf.Approximately(group.alpha, target))
            {
                group.alpha = Mathf.MoveTowards(group.alpha, target, Time.unscaledDeltaTime / fadeDuration);
                yield return null;
            }
        }
    }
}
