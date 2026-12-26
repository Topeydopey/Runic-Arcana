using TMPro;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>One line at the bottom of the screen saying which key does something here.</summary>
    public class HudPrompt : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;

        private static HudPrompt instance;
        private Component owner;

        private void Awake()
        {
            instance = this;
            text.enabled = false;
        }

        // Destroyed owners count as null, so a prompt never outlives the scene that asked for it.
        private void Update() => text.enabled = owner != null && !TimeControl.IsPaused && !SceneTransition.IsTransitioning;

        public static void Show(Component owner, string message)
        {
            if (instance == null) return;
            instance.owner = owner;
            instance.text.text = message;
        }

        public static void Hide(Component owner)
        {
            if (instance != null && instance.owner == owner) instance.owner = null;
        }
    }
}
