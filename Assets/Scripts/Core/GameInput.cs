using UnityEngine;

namespace RunicArcana
{
    /// <summary>
    /// Every key and mouse binding in one place, so rebinding (or moving to the Input System) means editing one file.
    /// Gameplay input reads as "not pressed" while the game is paused or a scene is loading.
    /// </summary>
    public static class GameInput
    {
        public const KeyCode InteractKey = KeyCode.E;
        public const KeyCode ActivateRuneKey = KeyCode.Space;
        public const KeyCode CodexKey = KeyCode.Tab;
        public const KeyCode SwapSpellKey = KeyCode.Q;
        public const KeyCode PauseKey = KeyCode.Escape;
        // Browsers also use Escape to leave fullscreen.
        public const KeyCode AlternatePauseKey = KeyCode.P;

        /// <summary>A web page can't close itself, so quit buttons are hidden there.</summary>
        public static bool CanQuit => Application.platform != RuntimePlatform.WebGLPlayer;

        private static bool GameplayBlocked => TimeControl.IsPaused || SceneTransition.IsTransitioning;

        public static Vector2 Move => GameplayBlocked
            ? Vector2.zero
            : Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);

        public static bool CastPressed => !GameplayBlocked && Input.GetMouseButtonDown(0);
        public static bool DrawHeld => !GameplayBlocked && Input.GetMouseButton(1);
        public static bool InteractPressed => !GameplayBlocked && Input.GetKeyDown(InteractKey);
        public static bool ActivateRunePressed => !GameplayBlocked && Input.GetKeyDown(ActivateRuneKey);
        public static bool SwapSpellPressed => !GameplayBlocked && Input.GetKeyDown(SwapSpellKey);

        /// <summary>+1 to zoom in, -1 to zoom out. Trackpads report fractions, so only the direction counts.</summary>
        public static int ZoomSteps => GameplayBlocked || Mathf.Abs(Input.mouseScrollDelta.y) < 0.1f
            ? 0
            : (int)Mathf.Sign(Input.mouseScrollDelta.y);

        // Menus have to respond while paused.
        public static bool CodexPressed => !SceneTransition.IsTransitioning && Input.GetKeyDown(CodexKey);
        public static bool PausePressed => !SceneTransition.IsTransitioning && (Input.GetKeyDown(PauseKey) || Input.GetKeyDown(AlternatePauseKey));
        public static bool SkipPressed => Input.anyKeyDown;

        public static Vector2 PointerWorldPosition(Camera camera) => camera.ScreenToWorldPoint(Input.mousePosition);
    }
}
