using UnityEngine;

namespace RunicArcana
{
    public static class AudioExtensions
    {
        /// <summary>Plays a random clip and returns it, or does nothing and returns null if there are none.</summary>
        public static AudioClip PlayRandom(this AudioSource source, AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0) return null;
            var clip = clips[Random.Range(0, clips.Length)];
            source.PlayOneShot(clip);
            return clip;
        }
    }
}
