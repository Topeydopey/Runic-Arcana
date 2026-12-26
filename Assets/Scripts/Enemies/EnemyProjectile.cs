using System.Collections;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>Fire slime and boss fireball. Hangs for a moment so the player can react, then flies.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class EnemyProjectile : MonoBehaviour
    {
        [SerializeField] private float speed = 10f;
        [SerializeField] private float lifetime = 5f;
        [SerializeField] private int damage = 1;
        [SerializeField] private float launchDelay = 0.2f;
        [SerializeField] private Animator animator;
        [SerializeField] private AnimationClip explosionAnimationClip;

        private Rigidbody2D body;
        private Collider2D hitbox;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            hitbox = GetComponent<Collider2D>();
            hitbox.enabled = false;
        }

        public void Launch(Vector2 direction) => Launch(direction, speed);

        public void Launch(Vector2 direction, float launchSpeed)
        {
            direction.Normalize();
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            animator.SetBool("IsFlying", true);
            Destroy(gameObject, lifetime);
            StartCoroutine(Fly(direction * launchSpeed));
        }

        private IEnumerator Fly(Vector2 velocity)
        {
            yield return new WaitForSeconds(launchDelay);
            hitbox.enabled = true;
            body.linearVelocity = velocity;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<PlayerHealth>(out var player)) player.TakeDamage(damage);
            else if (other.TryGetComponent<Barrier>(out var barrier)) barrier.Block();
            else if (!Cover.Blocks(other)) return;

            Explode();
        }

        private void Explode()
        {
            hitbox.enabled = false;
            body.linearVelocity = Vector2.zero;
            animator.SetBool("IsFlying", false);
            animator.SetTrigger("Explode");
            Destroy(gameObject, explosionAnimationClip.length);
        }
    }
}
