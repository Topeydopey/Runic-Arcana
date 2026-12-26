using UnityEngine;
using UnityEngine.SceneManagement;

namespace RunicArcana
{
    /// <summary>A place to rest: heals the player and becomes where they return after dying.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private string message = "You rest a moment";

        private bool isUsed;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isUsed || !other.TryGetComponent<PlayerHealth>(out var health)) return;
            isUsed = true;
            health.Heal(health.MaxHealth);
            GameProgress.SetCheckpoint(SceneManager.GetActiveScene().name, other.transform.position);
            Toast.Show(message, "Progress saved");
        }
    }
}
