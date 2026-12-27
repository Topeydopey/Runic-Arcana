using System.Collections;
using TMPro;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>Fades through the credits and returns to the menu. Any key skips.</summary>
    public class CreditsSequence : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI creditsText;
        [SerializeField] private TextMeshProUGUI thankYouText;
        [SerializeField] private float fadeDuration = 2f;
        [SerializeField] private float displayDuration = 2f;

        private IEnumerator Start()
        {
            creditsText.alpha = 0f;
            thankYouText.alpha = 0f;
            thankYouText.text += GameProgress.IsRuneMaster
                ? "\n\n<size=60%>Rune master: you deciphered every rune</size>"
                : $"\n\n<size=60%>Runes deciphered: {GameProgress.KnownCount} of {RuneDatabase.Instance.Runes.Count}</size>";
            yield return Show(creditsText);
            yield return Show(thankYouText);
            SceneTransition.Load(GameScenes.MainMenu);
        }

        private void Update()
        {
            if (!SceneTransition.IsTransitioning && Time.timeSinceLevelLoad > 1f && GameInput.SkipPressed)
                SceneTransition.Load(GameScenes.MainMenu);
        }

        private IEnumerator Show(TMP_Text text)
        {
            yield return Fade(text, 0f, 1f);
            yield return new WaitForSeconds(displayDuration);
            yield return Fade(text, 1f, 0f);
        }

        private IEnumerator Fade(TMP_Text text, float from, float to)
        {
            for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
            {
                text.alpha = Mathf.Lerp(from, to, t / fadeDuration);
                yield return null;
            }
            text.alpha = to;
        }
    }
}
