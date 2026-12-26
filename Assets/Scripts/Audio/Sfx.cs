using UnityEngine;

namespace RunicArcana
{
    /// <summary>
    /// Plays one-shot 2D sounds that outlive the object or scene that asked for them. AudioSource.PlayClipAtPoint is 3D,
    /// so with the camera ten units back it comes out almost silent.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class Sfx : MonoBehaviour
    {
        private static AudioSource source;

        private void Awake() => source = GetComponent<AudioSource>();

        public static void Play(AudioClip clip, float volume = 1f)
        {
            if (clip != null && source != null) source.PlayOneShot(clip, volume);
        }
    }
}
