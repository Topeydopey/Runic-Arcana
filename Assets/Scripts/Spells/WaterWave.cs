using UnityEngine;

namespace RunicArcana
{
    /// <summary>Rolls left or right, hitting everything it passes through.</summary>
    public class WaterWave : MonoBehaviour
    {
        [SerializeField] private float speed = 5f;
        [SerializeField] private int damage = 10;
        [SerializeField] private float lifetime = 3.2f;

        private Vector3 velocity;

        public void Initialize(Vector2 direction)
        {
            velocity = direction * speed;
            var scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction.x);
            transform.localScale = scale;
            Destroy(gameObject, lifetime);
        }

        private void Update() => transform.position += velocity * Time.deltaTime;

        private void OnTriggerEnter2D(Collider2D other) => SpellHit.TryDamage(other, damage);
    }
}
