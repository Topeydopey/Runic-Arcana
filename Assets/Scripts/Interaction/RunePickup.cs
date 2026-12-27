using UnityEngine;
using UnityEngine.SceneManagement;

namespace RunicArcana
{
    /// <summary>A glowing rune in the world. Teaches its spell, restores the player and saves their place.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class RunePickup : MonoBehaviour
    {
        [SerializeField] private RuneDefinition rune;
        [SerializeField] private AudioClip pickupSound;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent<PlayerHealth>(out var health)) return;

            // Learning announces itself; this covers the player who already worked the rune out by drawing it.
            if (!GameProgress.Learn(rune)) Toast.Show(rune.DisplayName, "You already knew this one. Its power restores you.", rune.GlowingSprite);

            health.Heal(health.MaxHealth);
            other.GetComponent<SpellManager>().RestoreMana();
            GameProgress.SetCheckpoint(SceneManager.GetActiveScene().name, transform.position);
            Sfx.Play(pickupSound);
            Destroy(gameObject);
        }
    }
}
