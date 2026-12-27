using System.Collections;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>
    /// Plays one-shot 2D sounds that outlive the object that asked for them. AudioSource.PlayClipAtPoint is 3D,
    /// so with the camera ten units back it comes out almost silent.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class Sfx : MonoBehaviour
    {
        private static Sfx instance;
        private AudioSource source;

        private void Awake()
        {
            instance = this;
            source = GetComponent<AudioSource>();
        }

        public static void Play(AudioClip clip, float volume = 1f)
        {
            if (clip != null && instance != null) instance.source.PlayOneShot(clip, volume);
        }

        /// <summary>Waits, then fades out and stops whatever is playing, so long sounds don't carry on into the next scene.</summary>
        public static Coroutine FadeOut(float delay, float duration) => instance.StartCoroutine(instance.FadeRoutine(delay, duration));

        private IEnumerator FadeRoutine(float delay, float duration)
        {
            yield return new WaitForSecondsRealtime(delay);
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                source.volume = 1f - elapsed / duration;
                yield return null;
            }
            source.Stop();
            source.volume = 1f;
        }
    }
}
