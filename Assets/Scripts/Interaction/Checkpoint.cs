using UnityEngine;
using UnityEngine.SceneManagement;

namespace RunicArcana
{
    /// <summary>
    /// A place to rest: heals the player and becomes where they return after dying. Enemies keep away while they rest,
    /// otherwise a teleporting slime could wait beside the respawn point.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private string message = "You rest a moment";

        private static Checkpoint resting;
        private bool isUsed;

        public static bool PlayerIsResting => resting != null;

        private void Start()
        {
            // The player respawns before physics runs, so notice them here or the nearest slime gets a free hit.
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null && GetComponent<Collider2D>().OverlapPoint(player.transform.position)) resting = this;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (resting == this && other.CompareTag("Player")) resting = null;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent<PlayerHealth>(out var health)) return;
            resting = this;
            if (isUsed) return;
            isUsed = true;
            health.Heal(health.MaxHealth);

            string scene = SceneManager.GetActiveScene().name;
            // Waking up here after dying isn't news.
            bool isRespawn = GameProgress.TryGetCheckpoint(scene, out var last) && Vector2.Distance(last, transform.position) < 3f;
            GameProgress.SetCheckpoint(scene, other.transform.position);
            if (!isRespawn) Toast.Show(message, "Progress saved");
        }
    }
}
