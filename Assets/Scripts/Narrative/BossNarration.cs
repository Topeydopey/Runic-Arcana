using UnityEngine;

namespace RunicArcana
{
    /// <summary>Narration in the Demon Sorcerer's voice: coloured text and a sound.</summary>
    public class BossNarration : NarrationTrigger
    {
        [SerializeField] private AudioClip narrationSound;
        [SerializeField] private Color narrationColor = Color.red;

        protected override Color TextColor => narrationColor;

        protected override void OnShown()
        {
            Sfx.Play(narrationSound);
        }
    }
}
