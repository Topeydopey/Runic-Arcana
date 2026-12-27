namespace RunicArcana
{
    /// <summary>Switches flipped by the debug panel. Always off in release builds.</summary>
    public static class DebugCheats
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public static bool Invincible { get; set; }
        public static bool InfiniteMana { get; set; }

        // Statics survive between play sessions when domain reload is disabled in the editor.
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Invincible = InfiniteMana = false;
#else
        public static bool Invincible => false;
        public static bool InfiniteMana => false;
#endif
    }
}
