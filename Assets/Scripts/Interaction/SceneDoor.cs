using UnityEngine;
using UnityEngine.Serialization;

namespace RunicArcana
{
    /// <summary>A door, or a bed, that takes the player to another scene.</summary>
    public class SceneDoor : Interactable
    {
        [FormerlySerializedAs("nextSceneName")]
        [SerializeField] private string sceneName;
        [SerializeField] private AudioClip useSound;

        protected override bool ShowPrompt => !SceneTransition.IsTransitioning;

        protected override void Interact()
        {
            Sfx.Play(useSound);
            SceneTransition.Load(sceneName, Color.black, useSound != null ? Mathf.Max(0f, useSound.length - 1f) : 0f);
        }
    }
}
