using UnityEngine;

namespace RunicArcana
{
    [RequireComponent(typeof(AudioSource))]
    public class CampfireAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip fireSound;

        private void Start()
        {
            var source = GetComponent<AudioSource>();
            source.clip = fireSound;
            source.loop = true;
            source.Play();
        }
    }
}
