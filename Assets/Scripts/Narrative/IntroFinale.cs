using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

namespace RunicArcana
{
    /// <summary>The codex overwhelms the player: spells erupt around them and the screen fades to white.</summary>
    public class IntroFinale : MonoBehaviour
    {
        [SerializeField] private GameObject[] objectsToInstantiate;
        [SerializeField] private float radius = 5f;
        [SerializeField] private int numberOfObjects = 5;
        [SerializeField] private AudioClip eventSound;
        [FormerlySerializedAs("nextLevelName")]
        [SerializeField] private string sceneName;

        private bool hasBeenTriggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasBeenTriggered || !other.CompareTag("Player")) return;
            hasBeenTriggered = true;
            StartCoroutine(Play(other.gameObject));
        }

        private IEnumerator Play(GameObject player)
        {
            player.GetComponent<PlayerMovement>().enabled = false;
            Sfx.Play(eventSound);

            for (int i = 0; i < numberOfObjects; i++)
            {
                var prefab = objectsToInstantiate[Random.Range(0, objectsToInstantiate.Length)];
                var position = (Vector2)player.transform.position + Random.insideUnitCircle * radius;
                Instantiate(prefab, position, Quaternion.identity);
                yield return new WaitForSeconds(0.1f);
            }
            SceneTransition.Load(sceneName, Color.white, 2f);
        }
    }
}
