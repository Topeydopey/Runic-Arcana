using UnityEngine;

namespace RunicArcana
{
    /// <summary>Player preferences. Kept apart from GameProgress so starting a new game never resets them.</summary>
    public static class GameSettings
    {
        private const string VolumeKey = "RunicArcana.Volume";
        private const string LeniencyKey = "RunicArcana.RuneLeniency";

        public static float Volume
        {
            get => PlayerPrefs.GetFloat(VolumeKey, 1f);
            set { PlayerPrefs.SetFloat(VolumeKey, value); AudioListener.volume = value; }
        }

        /// <summary>0 = the original strictness, 1 = very forgiving rune drawing.</summary>
        public static float RuneLeniency
        {
            get => PlayerPrefs.GetFloat(LeniencyKey, 0.25f);
            set => PlayerPrefs.SetFloat(LeniencyKey, value);
        }

        public static void Apply() => AudioListener.volume = Volume;
    }
}
