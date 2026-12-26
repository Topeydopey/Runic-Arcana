using UnityEngine;

namespace RunicArcana
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Fireball : MonoBehaviour
    {
        [SerializeField] private float speed = 50f;
        [SerializeField] private float lifetime = 5f;
        [SerializeField] private int damage = 1;
        [SerializeField] private Animator animator;
        [SerializeField] private AnimationClip explosionAnimationClip;

        private Rigidbody2D body;
        private bool hasExploded;

        private void Awake() => body = GetComponent<Rigidbody2D>();

        public void Initialize(Vector2 direction)
        {
            body.linearVelocity = direction.normalized * speed;
            animator.SetBool("IsFlying", true);
            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasExploded || other.CompareTag("Player") || other.CompareTag("Barrier")) return;

            // Narration and doorway triggers are invisible, so only things that can be hurt or are solid stop the fireball.
            if (SpellHit.TryDamage(other, damage) || !other.isTrigger) Explode();
        }

        private void Explode()
        {
            hasExploded = true;
            body.linearVelocity = Vector2.zero;
            animator.SetBool("IsFlying", false);
            animator.SetTrigger("Explode");
            Destroy(gameObject, explosionAnimationClip.length);
        }
    }
}
