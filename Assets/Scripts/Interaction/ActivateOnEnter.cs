using System.Collections;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>Switches objects on in sequence when the player walks in, like torches lighting along a corridor.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class ActivateOnEnter : MonoBehaviour
    {
        [SerializeField] private GameObject[] targets;
        [SerializeField] private int targetsPerStep = 2;
        [SerializeField] private float stepDelay = 0.5f;

        private bool isTriggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isTriggered || !other.CompareTag("Player")) return;
            isTriggered = true;
            StartCoroutine(Activate());
        }

        private IEnumerator Activate()
        {
            for (int i = 0; i < targets.Length; i++)
            {
                if (i > 0 && i % targetsPerStep == 0) yield return new WaitForSeconds(stepDelay);
                targets[i].SetActive(true);
            }
        }
    }
}
