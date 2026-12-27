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
        [SerializeField] private AudioClip impactSound;
        [SerializeField, Range(0f, 1f)] private float impactVolume = 0.5f;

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
            if (!hasExploded && (SpellHit.TryDamage(other, damage) || Cover.Blocks(other))) Explode();
        }

        private void Explode()
        {
            hasExploded = true;
            Sfx.Play(impactSound, impactVolume);
            body.linearVelocity = Vector2.zero;
            animator.SetBool("IsFlying", false);
            animator.SetTrigger("Explode");
            Destroy(gameObject, explosionAnimationClip.length);
        }
    }
}
