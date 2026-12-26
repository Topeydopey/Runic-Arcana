using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

namespace RunicArcana
{
    /// <summary>Looks like treasure. Swallows the player and spits them out in the next scene.</summary>
    public class MimicChest : Interactable
    {
        [SerializeField] private Animator chestAnimator;
        [SerializeField] private string devourTriggerName = "DevourTrigger";
        [SerializeField] private GameObject player;
        [SerializeField] private AudioClip devourSound;
        [Tooltip("How long to watch the mimic chew before the screen fades.")]
        [SerializeField] private float chewDuration = 2.5f;
        [FormerlySerializedAs("nextSceneName")]
        [SerializeField] private string sceneName;

        private bool hasDevoured;

        protected override bool ShowPrompt => !hasDevoured;

        protected override void Interact()
        {
            if (!hasDevoured) StartCoroutine(Devour());
        }

        private IEnumerator Devour()
        {
            hasDevoured = true;
            player.SetActive(false);
            chestAnimator.SetTrigger(devourTriggerName);
            Sfx.Play(devourSound);

            yield return new WaitForSeconds(chewDuration);
            SceneTransition.Load(sceneName);
        }
    }
}
