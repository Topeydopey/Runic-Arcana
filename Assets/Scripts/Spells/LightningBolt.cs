using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace RunicArcana
{
    public class LightningBolt : MonoBehaviour
    {
        [SerializeField] private float lifetime = 0.14f;
        [SerializeField] private int damage = 1;
        [SerializeField] private Light2D lightningLight;
        [SerializeField] private float maxIntensity = 1f;

        private float timer;

        private void Start()
        {
            lightningLight.intensity = 0f;
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            timer += Time.deltaTime;
            // Up to full brightness halfway through, then back down.
            lightningLight.intensity = maxIntensity * Mathf.PingPong(timer * 2f / lifetime, 1f);
        }

        private void OnTriggerEnter2D(Collider2D other) => SpellHit.TryDamage(other, damage);
    }
}
