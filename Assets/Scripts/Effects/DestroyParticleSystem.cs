using UnityEngine;

namespace RunicArcana
{
    /// <summary>Removes one-shot particle effects once every particle has died.</summary>
    [RequireComponent(typeof(ParticleSystem))]
    public class DestroyParticleSystem : MonoBehaviour
    {
        private ParticleSystem particles;

        private void Awake() => particles = GetComponent<ParticleSystem>();

        private void Update()
        {
            if (!particles.IsAlive()) Destroy(gameObject);
        }
    }
}
