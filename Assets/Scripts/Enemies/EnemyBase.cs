using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RunicArcana
{
    /// <summary>
    /// Shared slime behaviour: wander until the player comes close, hurt them on contact, take damage and die.
    /// Subclasses only describe what happens when the player is in range.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(AudioSource))]
    public abstract class EnemyBase : MonoBehaviour, IDamageable
    {
        [SerializeField] protected float detectionRange = 5f;
        [SerializeField] protected float moveSpeed = 1f;
        [SerializeField] private int maxHealth = 2;
        [SerializeField] private int contactDamage = 1;
        [SerializeField] private float wanderInterval = 2f;

        private static readonly int TakeDamageTrigger = Animator.StringToHash("TakeDamage");
        private static readonly int DieTrigger = Animator.StringToHash("Die");
        private static readonly Color HitFlash = new(1f, 0.45f, 0.45f);

        private SpriteRenderer spriteRenderer;
        private Vector2 wanderDirection;
        private float nextWanderTime;
        private int health;
        private bool isDying;
        private bool isAttacking;

        protected Transform Player { get; private set; }
        protected Animator Animator { get; private set; }
        protected Rigidbody2D Body { get; private set; }
        protected AudioSource Audio { get; private set; }

        public event Action<EnemyBase> Died;

        protected virtual void Awake()
        {
            Animator = GetComponent<Animator>();
            Body = GetComponent<Rigidbody2D>();
            Audio = GetComponent<AudioSource>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            Body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            health = maxHealth;
        }

        protected virtual void Start()
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) Player = player.transform;
        }

        private void FixedUpdate()
        {
            if (isDying || isAttacking) return;

            if (CanSeePlayer() && CanAttack()) StartCoroutine(AttackRoutine());
            else Wander();
        }

        /// <summary>One full attack, including any recovery time. The enemy does nothing else until it finishes.</summary>
        protected abstract IEnumerator Attack();

        /// <summary>Checked once the player is in range. While false the enemy keeps wandering.</summary>
        protected virtual bool CanAttack() => true;

        protected abstract void PlayHurtSound();

        /// <summary>Called every physics step while wandering.</summary>
        protected virtual void OnWander() { }

        protected void Move(Vector2 direction, float speed) =>
            Body.MovePosition(Body.position + direction * (speed * Time.fixedDeltaTime));

        protected IEnumerator Charge(Vector2 direction, float speed, float duration)
        {
            var step = new WaitForFixedUpdate();
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.fixedDeltaTime)
            {
                Move(direction, speed);
                yield return step;
            }
        }

        protected Vector2 DirectionToPlayer() => ((Vector2)(Player.position - transform.position)).normalized;

        protected void Face(float horizontal)
        {
            if (Mathf.Approximately(horizontal, 0f)) return;
            var scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(horizontal);
            transform.localScale = scale;
        }

        public void TakeDamage(int damage)
        {
            if (isDying) return;

            health -= damage;
            PlayHurtSound();
            if (health > 0)
            {
                Animator.SetTrigger(TakeDamageTrigger);
                StartCoroutine(Flash());
            }
            else
            {
                StopAllCoroutines();
                StartCoroutine(Die());
            }
        }

        private bool CanSeePlayer() => Player != null && Player.gameObject.activeInHierarchy && !PlayerHealth.IsPlayerDead
            && !Checkpoint.PlayerIsResting
            && Vector2.Distance(transform.position, Player.position) < detectionRange;

        private IEnumerator AttackRoutine()
        {
            isAttacking = true;
            yield return Attack();
            isAttacking = false;
        }

        private void Wander()
        {
            bool keepAway = Checkpoint.PlayerIsResting && Vector2.Distance(transform.position, Player.position) < detectionRange;
            if (keepAway || Time.time >= nextWanderTime)
            {
                nextWanderTime = Time.time + wanderInterval;
                wanderDirection = keepAway ? -DirectionToPlayer() : Random.insideUnitCircle.normalized;
                Face(wanderDirection.x);
            }
            Move(wanderDirection, moveSpeed);
            OnWander();
        }

        private void OnCollisionEnter2D(Collision2D collision) => HurtPlayer(collision);
        private void OnCollisionStay2D(Collision2D collision) => HurtPlayer(collision);

        // The player's own grace period limits how often this lands.
        private void HurtPlayer(Collision2D collision)
        {
            if (!isDying && !Checkpoint.PlayerIsResting && collision.gameObject.TryGetComponent<PlayerHealth>(out var player))
                player.TakeDamage(contactDamage);
        }

        private IEnumerator Flash()
        {
            spriteRenderer.color = HitFlash;
            yield return new WaitForSeconds(0.12f);
            spriteRenderer.color = Color.white;
        }

        private IEnumerator Die()
        {
            isDying = true;
            spriteRenderer.color = Color.white;
            Animator.SetTrigger(DieTrigger);
            foreach (var hitbox in GetComponents<Collider2D>()) hitbox.enabled = false;
            Body.linearVelocity = Vector2.zero;
            Died?.Invoke(this);

            // Wait for the transition into the death animation before asking how long it is.
            yield return new WaitForSeconds(0.1f);
            yield return new WaitForSeconds(Animator.GetCurrentAnimatorStateInfo(0).length);
            Destroy(gameObject);
        }
    }
}
