using UnityEngine;

namespace RunicArcana
{
    /// <summary>The codex itself. Unlocks the codex screen and teaches the first spell.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class CodexPickup : MonoBehaviour
    {
        [SerializeField] private RuneDefinition firstRune;
        [SerializeField] private AudioClip pickupSound;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            GameProgress.HasCodex = true;
            Toast.Show("Codex Collected", $"Press {GameInput.CodexKey} to read it");
            GameProgress.Learn(firstRune);
            Sfx.Play(pickupSound);
            Destroy(gameObject);
        }
    }
}
