using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace RunicArcana
{
    /// <summary>
    /// Turns drawn runes into spells and owns the player's mana. Drawing an aimed rune readies it, then left click
    /// casts it as often as mana allows. Shield and heal happen as soon as they are drawn.
    /// </summary>
    public class SpellManager : MonoBehaviour
    {
        private class Spell
        {
            public string RuneId;
            public float ManaCost;
            public bool IsAimed;
            public Func<bool> CanCast = () => true;
            public Action Cast;
        }

        [Header("References")]
        [SerializeField] private CursorRotationAim cursorRotationAim;
        [SerializeField] private GameObject barrierPrefab;
        [SerializeField] private GameObject lightningBoltPrefab;
        [SerializeField] private GameObject waterWavePrefab;
        [SerializeField] private Light2D manaLight;

        [Header("Mana")]
        [SerializeField] private float maxMana = 100f;
        [SerializeField] private float manaRegenRate = 10f;
        [SerializeField] private float fireballManaCost = 20f;
        [SerializeField] private float lightningManaCost = 45f;
        [SerializeField] private float waterWaveManaCost = 15f;
        [SerializeField] private float healManaCost = 60f;
        [Tooltip("Permanent extra mana for each carved rune the player has deciphered.")]
        [SerializeField] private float manaPerLoreRune = 5f;

        [Header("Casting")]
        [Tooltip("Lets the staff swing read before the spell leaves it.")]
        [SerializeField] private float castDelay = 0.15f;
        [SerializeField] private float barrierDuration = 5f;
        [SerializeField] private int healAmount = 1;

        [Header("Sounds")]
        [SerializeField] private AudioClip spellSelectSound;
        [SerializeField] private AudioClip fireballCastSound;
        [SerializeField] private AudioClip lightningCastSound;
        [SerializeField] private AudioClip waterWaveCastSound;
        [SerializeField] private AudioClip barrierActivateSound;
        [SerializeField] private AudioClip barrierDeactivateSound;
        [SerializeField] private AudioClip lowManaSound;

        private static readonly int CastTrigger = Animator.StringToHash("Cast");

        private readonly Dictionary<string, Spell> spells = new();
        private Animator animator;
        private AudioSource audioSource;
        private PlayerHealth health;
        private Barrier barrier;
        private Spell readied;
        private Spell previous;
        private bool isCasting;

        public float Mana { get; private set; }
        public float MaxMana => maxMana + manaPerLoreRune * GameProgress.CountKnown(RuneCategory.Lore);
        public RuneDefinition ReadiedRune => readied != null ? RuneDatabase.Instance.Find(readied.RuneId) : null;

        public event Action ManaChanged;
        public event Action ReadiedSpellChanged;
        public event Action CastRefused;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            health = GetComponent<PlayerHealth>();
            // Separate from the footstep source, which gets stopped whenever the player stands still.
            audioSource = gameObject.AddComponent<AudioSource>();

            AddSpell(new Spell { RuneId = "kenaz", ManaCost = fireballManaCost, IsAimed = true, Cast = CastFireball });
            AddSpell(new Spell { RuneId = "thurisaz", ManaCost = lightningManaCost, IsAimed = true, Cast = CastLightning });
            AddSpell(new Spell { RuneId = "laguz", ManaCost = waterWaveManaCost, IsAimed = true, Cast = CastWaterWave });
            AddSpell(new Spell { RuneId = "uruz", Cast = ToggleBarrier });
            AddSpell(new Spell { RuneId = "berkana", ManaCost = healManaCost, CanCast = () => !health.IsFull, Cast = CastHeal });
        }

        private void Start()
        {
            barrier = Instantiate(barrierPrefab).GetComponent<Barrier>();
            Mana = MaxMana;
            OnManaChanged();
        }

        private void OnEnable() => RuneDrawingController.RuneDrawn += OnRuneDrawn;
        private void OnDisable() => RuneDrawingController.RuneDrawn -= OnRuneDrawn;

        private void Update()
        {
            if (Mana < MaxMana) ChangeMana(manaRegenRate * Time.deltaTime);
            if (health.IsDead || GameInput.DrawHeld) return;

            if (GameInput.SwapSpellPressed && previous != null) Ready(previous);
            if (GameInput.CastPressed && readied != null) TryCast(readied);

            HandleDebugKeys();
        }

        public void RestoreMana() => ChangeMana(MaxMana);

        private void AddSpell(Spell spell) => spells.Add(spell.RuneId, spell);

        private void OnRuneDrawn(RuneDefinition rune)
        {
            if (rune.Category != RuneCategory.Spell || health.IsDead) return;

            // Drawing a spell rune before finding its pickup is allowed: the player worked it out themselves.
            GameProgress.Learn(rune);
            UseSpell(rune.Id);
        }

        private void UseSpell(string runeId)
        {
            if (!spells.TryGetValue(runeId, out var spell)) return;

            if (spell.IsAimed) Ready(spell);
            else TryCast(spell);
        }

        private void Ready(Spell spell)
        {
            if (readied != spell)
            {
                previous = readied;
                readied = spell;
            }
            Play(spellSelectSound);
            ReadiedSpellChanged?.Invoke();
        }

        private void TryCast(Spell spell)
        {
            if (isCasting || !spell.CanCast()) return;

            if (Mana < spell.ManaCost)
            {
                Play(lowManaSound);
                CastRefused?.Invoke();
                return;
            }
            StartCoroutine(CastRoutine(spell));
        }

        private IEnumerator CastRoutine(Spell spell)
        {
            isCasting = true;
            ChangeMana(-spell.ManaCost);
            animator.SetTrigger(CastTrigger);
            yield return new WaitForSeconds(castDelay);

            if (!health.IsDead) spell.Cast();
            isCasting = false;
        }

        private void CastFireball()
        {
            Play(fireballCastSound);
            var rotation = Quaternion.Euler(0f, 0f, cursorRotationAim.AimAngle);
            var fireball = Instantiate(cursorRotationAim.FireballPrefab, cursorRotationAim.SpawnPosition, rotation);
            fireball.GetComponent<Fireball>().Initialize(cursorRotationAim.AimDirection);
        }

        private void CastLightning()
        {
            Play(lightningCastSound);
            Vector2 from = transform.position;
            var target = cursorRotationAim.PointerPosition;
            // Lightning can't reach behind walls. It strikes whatever is in the way, just deep enough to break rocks.
            if (Cover.TryFindBetween(from, target, out var cover)) target = cover.point + (target - from).normalized * 0.3f;
            Instantiate(lightningBoltPrefab, target, Quaternion.identity);
        }

        private void CastWaterWave()
        {
            Play(waterWaveCastSound);
            var direction = cursorRotationAim.PointerPosition.x < transform.position.x ? Vector2.left : Vector2.right;
            var wave = Instantiate(waterWavePrefab, cursorRotationAim.SpawnPosition, Quaternion.identity);
            wave.GetComponent<WaterWave>().Initialize(direction);
        }

        private void ToggleBarrier()
        {
            if (barrier.IsRaised)
            {
                Play(barrierDeactivateSound);
                barrier.Lower();
            }
            else
            {
                Play(barrierActivateSound);
                barrier.Raise(transform.position, barrierDuration, () => Play(barrierDeactivateSound));
            }
        }

        private void CastHeal()
        {
            Play(spellSelectSound);
            health.Heal(healAmount);
        }

        private void ChangeMana(float amount)
        {
            Mana = DebugCheats.InfiniteMana ? MaxMana : Mathf.Clamp(Mana + amount, 0f, MaxMana);
            OnManaChanged();
        }

        private void OnManaChanged()
        {
            if (manaLight != null)
            {
                float fraction = Mana / MaxMana;
                manaLight.intensity = Mathf.Lerp(4f, 6f, fraction);
                // A rune master's aura is driven by RuneMasterAura instead.
                if (!GameProgress.IsRuneMaster) manaLight.color = Color.Lerp(Color.red, Color.blue, fraction);
            }
            ManaChanged?.Invoke();
        }

        private void Play(AudioClip clip)
        {
            if (clip != null) audioSource.PlayOneShot(clip);
        }

        /// <summary>Casts without drawing, for testing in the editor and development builds only.</summary>
        [System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        private void HandleDebugKeys()
        {
            if (Input.GetKeyDown(KeyCode.F1)) UseSpell("kenaz");
            if (Input.GetKeyDown(KeyCode.F2)) UseSpell("thurisaz");
            if (Input.GetKeyDown(KeyCode.F3)) UseSpell("laguz");
            if (Input.GetKeyDown(KeyCode.F4)) UseSpell("uruz");
            if (Input.GetKeyDown(KeyCode.F5)) UseSpell("berkana");
        }
    }
}
