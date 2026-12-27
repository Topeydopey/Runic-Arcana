using UnityEngine;

namespace RunicArcana
{
    /// <summary>Loads the next scene when the player walks in.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class SceneExitTrigger : MonoBehaviour
    {
        [SerializeField] private string sceneName;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player")) SceneTransition.Load(sceneName);
        }
    }
}
