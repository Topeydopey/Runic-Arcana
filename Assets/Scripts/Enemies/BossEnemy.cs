using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RunicArcana
{
    /// <summary>
    /// The Demon Sorcerer. Phase one trades fireballs and summons minions. At half health, or once enough minions
    /// have fallen, he devours the rest and fills the arena with bullet patterns and blood beams instead.
    /// </summary>
    [RequireComponent(typeof(Animator), typeof(AudioSource))]
    public class BossEnemy : MonoBehaviour, IDamageable
    {
        [Header("Fight")]
        [SerializeField] private string displayName = "Demon Sorcerer";
        [SerializeField] private int maxHealth = 30;
        [Tooltip("The fight starts once the player is this close.")]
        [SerializeField] private float engageDistance = 12f;
        [SerializeField] private float introDelay = 1.5f;
        [SerializeField] private float fireballCooldown = 1f;
        [SerializeField] private float summonCooldown = 10f;
        [SerializeField] private int minionsToDefeat = 5;
        [SerializeField] private int maxMinionsAlive = 5;
        [SerializeField] private GameObject fireballPrefab;
        [SerializeField] private GameObject[] slimePrefabs;
        [SerializeField] private Transform[] fireballSpawnPoints;

        [Header("Bullet hell")]
        [SerializeField] private float patternSpeed = 4.5f;
        [SerializeField] private float patternCooldown = 1.8f;
        [SerializeField] private int ringBullets = 12;
        [SerializeField] private int spiralBullets = 28;

        [Header("Second phase")]
        [SerializeField] private BloodBeam beamPrefab;
        [SerializeField] private Vector2 beamOrigin = new(0f, 0.4f);
        [SerializeField] private int beamsPerAttack = 3;
        [Tooltip("Hearts the player gets back between phases.")]
        [SerializeField] private int heartsBetweenPhases = 1;
        [SerializeField] private AudioClip enrageSound;

        [Header("Ending")]
        [SerializeField] private string endCreditSceneName = GameScenes.Credits;
        [SerializeField] private float fadeDuration = 2f;
        [SerializeField] private AudioSource backgroundMusic;

        [Header("Sounds")]
        [SerializeField] private AudioClip castingSound;
        [SerializeField] private AudioClip summonSound;
        [SerializeField, Range(0f, 1f)] private float summonVolume = 0.6f;
        [SerializeField] private AudioClip[] hitSounds;
        [SerializeField] private AudioClip deathSound;

        private static readonly int CastTrigger = Animator.StringToHash("Cast");
        private static readonly Color HitFlash = new(1f, 0.45f, 0.45f);

        private Animator animator;
        private AudioSource audioSource;
        private SpriteRenderer spriteRenderer;
        private Transform player;
        private int minionsAlive;
        private int minionsDefeated;
        private bool isDying;

        public string DisplayName => displayName;
        public int Health { get; private set; }
        public int MaxHealth => maxHealth;
        public bool IsEnraged { get; private set; }
        public bool HasEngaged { get; private set; }

        /// <summary>Raised when the fight starts, on every hit, and when he becomes enraged.</summary>
        public event Action StateChanged;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            audioSource = GetComponent<AudioSource>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            Health = maxHealth;
        }

        private void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
            StartCoroutine(Fight());
        }

        public void TakeDamage(int damage)
        {
            if (isDying) return;

            Health = Mathf.Max(0, Health - damage);
            StateChanged?.Invoke();
            audioSource.PlayRandom(hitSounds);

            if (Health > 0)
            {
                StartCoroutine(Flash());
                return;
            }
            isDying = true;
            StopAllCoroutines();
            StartCoroutine(Die());
        }

        private IEnumerator Fight()
        {
            // Sniping him from the corridor starts the fight too.
            while (Health == maxHealth && Vector2.Distance(player.position, transform.position) > engageDistance) yield return null;
            HasEngaged = true;
            StateChanged?.Invoke();
            yield return new WaitForSeconds(introDelay);

            while (!ShouldEnrage())
            {
                yield return Cast(AimedVolley);
                yield return new WaitForSeconds(fireballCooldown);
                if (ShouldEnrage()) break;

                yield return Cast(SummonMinions);
                for (float waited = 0f; waited < summonCooldown && !ShouldEnrage(); waited += Time.deltaTime)
                    yield return null;
            }

            yield return Enrage();
            for (int pattern = 0; ; pattern++)
            {
                switch (pattern % 4)
                {
                    case 0: yield return Cast(null); yield return Rings(); break;
                    case 1: yield return Cast(null); yield return Beams(); break;
                    case 2: yield return Cast(null); yield return Spiral(); break;
                    default: yield return Cast(AimedVolley); yield return Cast(AimedVolley); break;
                }
                yield return new WaitForSeconds(patternCooldown);
            }
        }

        private bool ShouldEnrage() => Health <= maxHealth / 2 || minionsDefeated >= minionsToDefeat;

        /// <summary>The turn of the fight: the arena clears, and the player gets a breath before the hard part.</summary>
        private IEnumerator Enrage()
        {
            IsEnraged = true;
            StateChanged?.Invoke();
            if (enrageSound != null) audioSource.PlayOneShot(enrageSound);

            foreach (var minion in FindObjectsByType<EnemyBase>(FindObjectsSortMode.None)) minion.TakeDamage(int.MaxValue);
            if (player.TryGetComponent<PlayerHealth>(out var health)) health.Heal(heartsBetweenPhases);
            Toast.Show("He devours his own", "You catch your breath");
            yield return new WaitForSeconds(patternCooldown);
        }

        /// <summary>Plays the cast animation and performs the action when the arms come up.</summary>
        private IEnumerator Cast(Action action)
        {
            animator.SetTrigger(CastTrigger);
            if (castingSound != null) audioSource.PlayOneShot(castingSound);
            yield return new WaitForSeconds(0.5f);
            action?.Invoke();
            yield return new WaitForSeconds(0.5f);
        }

        private void AimedVolley()
        {
            foreach (var spawnPoint in fireballSpawnPoints)
                Shoot(spawnPoint.position).Launch(player.position - spawnPoint.position);
        }

        private void SummonMinions()
        {
            if (summonSound != null) audioSource.PlayOneShot(summonSound, summonVolume);
            for (int i = minionsAlive; i < maxMinionsAlive; i++)
            {
                var position = (Vector2)transform.position + Random.insideUnitCircle * 3f;
                var minion = Instantiate(slimePrefabs[Random.Range(0, slimePrefabs.Length)], position, Quaternion.identity);
                minion.GetComponent<EnemyBase>().Died += OnMinionDied;
                minionsAlive++;
            }
        }

        private void OnMinionDied(EnemyBase minion)
        {
            minionsAlive--;
            minionsDefeated++;
        }

        /// <summary>Three expanding rings. Each is turned half a gap, so standing still never works twice.</summary>
        private IEnumerator Rings()
        {
            float gap = 360f / ringBullets;
            for (int ring = 0; ring < 3; ring++)
            {
                for (int i = 0; i < ringBullets; i++) ShootPattern((i + ring * 0.5f) * gap);
                yield return new WaitForSeconds(0.7f);
            }
        }

        private IEnumerator Spiral()
        {
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < spiralBullets; i++)
            {
                ShootPattern(start + i * 25f);
                ShootPattern(start + i * 25f + 180f);
                yield return new WaitForSeconds(0.09f);
            }
        }

        private IEnumerator Beams()
        {
            for (int i = 0; i < beamsPerAttack; i++)
            {
                var beam = Instantiate(beamPrefab, transform.position + (Vector3)beamOrigin, Quaternion.identity);
                yield return beam.Fire(player);
            }
        }

        private void ShootPattern(float angle)
        {
            var direction = (Vector2)(Quaternion.Euler(0f, 0f, angle) * Vector2.right);
            Shoot(transform.position).Launch(direction, patternSpeed);
        }

        private EnemyProjectile Shoot(Vector3 position) =>
            Instantiate(fireballPrefab, position, Quaternion.identity).GetComponent<EnemyProjectile>();

        private IEnumerator Flash()
        {
            spriteRenderer.color = HitFlash;
            yield return new WaitForSeconds(0.12f);
            spriteRenderer.color = Color.white;
        }

        private IEnumerator Die()
        {
            spriteRenderer.color = Color.white;
            if (deathSound != null) audioSource.PlayOneShot(deathSound);

            // Winning should be final: clear whatever could still hit the player.
            foreach (var projectile in FindObjectsByType<EnemyProjectile>(FindObjectsSortMode.None)) Destroy(projectile.gameObject);
            foreach (var beam in FindObjectsByType<BloodBeam>(FindObjectsSortMode.None)) Destroy(beam.gameObject);
            foreach (var minion in FindObjectsByType<EnemyBase>(FindObjectsSortMode.None)) minion.TakeDamage(int.MaxValue);

            float startVolume = backgroundMusic != null ? backgroundMusic.volume : 0f;
            for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
            {
                var color = spriteRenderer.color;
                color.a = 1f - t / fadeDuration;
                spriteRenderer.color = color;
                if (backgroundMusic != null) backgroundMusic.volume = startVolume * color.a;
                yield return null;
            }
            SceneTransition.Load(endCreditSceneName, Color.white, 2f);
        }
    }
}
