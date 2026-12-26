using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

namespace RunicArcana
{
    public class PlayerHealth : MonoBehaviour
    {
        [FormerlySerializedAs("health")]
        [SerializeField] private int maxHealth = 3;
        [Tooltip("Grace period after a hit, so a crowd of slimes can't take every heart at once.")]
        [SerializeField] private float invulnerabilityDuration = 1f;
        [SerializeField] private float respawnDelay = 1.2f;
        [SerializeField] private AudioClip[] damageSounds;
        [SerializeField] private AudioClip deathSound;

        private static readonly int HitTrigger = Animator.StringToHash("Hit");
        private static readonly int DieTrigger = Animator.StringToHash("Die");

        private Animator animator;
        private AudioSource audioSource;
        private SpriteRenderer spriteRenderer;
        private float invulnerableUntil;

        public static bool IsPlayerDead { get; private set; }

        public int Health { get; private set; }
        public int MaxHealth => maxHealth;
        public bool IsDead => Health <= 0;
        public bool IsFull => Health >= maxHealth;

        public event Action HealthChanged;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            audioSource = GetComponent<AudioSource>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            Health = maxHealth;
            IsPlayerDead = false;
        }

        public void TakeDamage(int damage)
        {
            if (IsDead || Time.time < invulnerableUntil || SceneTransition.IsTransitioning || DebugCheats.Invincible) return;

            invulnerableUntil = Time.time + invulnerabilityDuration;
            Health = Mathf.Max(0, Health - damage);
            HealthChanged?.Invoke();

            if (IsDead)
            {
                StartCoroutine(Die());
                return;
            }
            animator.SetTrigger(HitTrigger);
            audioSource.PlayRandom(damageSounds);
            StartCoroutine(BlinkWhileInvulnerable());
        }

        public void Heal(int amount)
        {
            if (IsDead) return;
            Health = Mathf.Min(maxHealth, Health + amount);
            HealthChanged?.Invoke();
        }

        private IEnumerator Die()
        {
            IsPlayerDead = true;
            animator.SetTrigger(DieTrigger);
            if (deathSound != null) audioSource.PlayOneShot(deathSound);
            GetComponent<PlayerMovement>().enabled = false;
            GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;

            yield return new WaitForSeconds(respawnDelay);
            SceneTransition.ReloadCurrent();
        }

        private IEnumerator BlinkWhileInvulnerable()
        {
            var color = spriteRenderer.color;
            while (Time.time < invulnerableUntil && !IsDead)
            {
                color.a = color.a < 1f ? 1f : 0.35f;
                spriteRenderer.color = color;
                yield return new WaitForSeconds(0.1f);
            }
            color.a = 1f;
            spriteRenderer.color = color;
        }
    }
}
