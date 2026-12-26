namespace RunicArcana
{
    public static class GameScenes
    {
        public const string MainMenu = "Main Menu";
        public const string Intro = "Intro Scene";
        public const string Credits = "Credits";

        /// <summary>Menu and credits have no player, no HUD and nothing to save.</summary>
        public static bool IsGameplay(string sceneName) => sceneName != MainMenu && sceneName != Credits;
    }
}
