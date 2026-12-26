using System.Collections;
using UnityEngine;

namespace RunicArcana
{
    [RequireComponent(typeof(AudioSource))]
    public class AmbienceSoundPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip[] ambienceSounds;
        [SerializeField] private float minTimeBetweenSounds = 5f;
        [SerializeField] private float maxTimeBetweenSounds = 15f;

        private IEnumerator Start()
        {
            var source = GetComponent<AudioSource>();
            while (ambienceSounds.Length > 0)
            {
                source.clip = ambienceSounds[Random.Range(0, ambienceSounds.Length)];
                source.Play();
                yield return new WaitForSeconds(source.clip.length + Random.Range(minTimeBetweenSounds, maxTimeBetweenSounds));
            }
        }
    }
}
