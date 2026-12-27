using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RunicArcana
{
    /// <summary>Fades the screen out, loads a scene and fades back in. All scene changes go through here.</summary>
    public class SceneTransition : MonoBehaviour
    {
        [SerializeField] private CanvasGroup overlay;
        [SerializeField] private Image overlayImage;
        [SerializeField] private float defaultFadeDuration = 0.8f;
        [SerializeField] private float soundFadeDuration = 1.2f;

        private static SceneTransition instance;
        private Coroutine routine;

        public static bool IsTransitioning { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => IsTransitioning = false;

        private void Awake()
        {
            instance = this;
            overlay.alpha = 1f;
            overlay.blocksRaycasts = false;
        }

        private void Start() => routine = StartCoroutine(Fade(0f, defaultFadeDuration));

        public static void Load(string sceneName) => Load(sceneName, Color.black, 0f);

        /// <param name="holdSeconds">How long to stay on the solid colour before loading, so sounds can be heard.</param>
        public static void Load(string sceneName, Color color, float holdSeconds)
        {
            if (IsTransitioning) return;
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"Scene '{sceneName}' is not in the build settings.");
                return;
            }
            IsTransitioning = true;
            if (instance.routine != null) instance.StopCoroutine(instance.routine);
            instance.routine = instance.StartCoroutine(instance.LoadRoutine(sceneName, color, holdSeconds));
        }

        /// <summary>Reloads the current scene. The player returns to the last checkpoint if there is one.</summary>
        public static void ReloadCurrent() => Load(SceneManager.GetActiveScene().name);

        private IEnumerator LoadRoutine(string sceneName, Color color, float holdSeconds)
        {
            overlay.blocksRaycasts = true;
            color.a = 1f;
            overlayImage.color = color;

            // Sounds go quiet at the end of the wait, however long they are.
            float wait = defaultFadeDuration + holdSeconds;
            float soundFade = Mathf.Min(soundFadeDuration, wait);
            var silence = Sfx.FadeOut(wait - soundFade, soundFade);

            yield return Fade(1f, defaultFadeDuration);
            if (holdSeconds > 0f) yield return new WaitForSecondsRealtime(holdSeconds);
            yield return silence;

            yield return SceneManager.LoadSceneAsync(sceneName);

            TimeControl.Reset();
            IsTransitioning = false;
            overlay.blocksRaycasts = false;
            yield return Fade(0f, defaultFadeDuration);
        }

        private IEnumerator Fade(float target, float duration)
        {
            while (!Mathf.Approximately(overlay.alpha, target))
            {
                // Cap the step so the hitch right after a load doesn't skip the whole fade.
                float step = Mathf.Min(Time.unscaledDeltaTime, 0.05f) / Mathf.Max(duration, 0.01f);
                overlay.alpha = Mathf.MoveTowards(overlay.alpha, target, step);
                yield return null;
            }
        }
    }
}
