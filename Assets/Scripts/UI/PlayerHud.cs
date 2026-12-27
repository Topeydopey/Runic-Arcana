using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RunicArcana
{
    /// <summary>Hearts, mana and the readied spell. Binds itself to whichever player the loaded scene contains.</summary>
    public class PlayerHud : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [Header("Health")]
        [SerializeField] private Image heartTemplate;
        [SerializeField] private Sprite fullHeart;
        [SerializeField] private Sprite emptyHeart;
        [Header("Mana")]
        [SerializeField] private Image manaFill;
        [SerializeField] private Color manaColor = new(0.35f, 0.6f, 1f);
        [SerializeField] private Color refusedColor = new(1f, 0.3f, 0.3f);
        [Header("Spell")]
        [SerializeField] private GameObject spellRoot;
        [SerializeField] private Image spellIcon;
        [SerializeField] private TMP_Text spellName;
        [Header("Boss")]
        [SerializeField] private GameObject bossRoot;
        [SerializeField] private Image bossFill;
        [SerializeField] private TMP_Text bossName;

        private readonly List<Image> hearts = new();
        private PlayerHealth health;
        private SpellManager spells;
        private BossEnemy boss;

        private void Awake()
        {
            heartTemplate.gameObject.SetActive(false);
            root.SetActive(false);
            bossRoot.SetActive(false);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            health = FindAnyObjectByType<PlayerHealth>();
            root.SetActive(health != null);
            boss = FindAnyObjectByType<BossEnemy>();
            bossRoot.SetActive(false);

            if (health != null)
            {
                spells = health.GetComponent<SpellManager>();
                health.HealthChanged += RefreshHearts;
                spells.ManaChanged += RefreshMana;
                spells.ReadiedSpellChanged += RefreshSpell;
                spells.CastRefused += OnCastRefused;
                manaFill.color = manaColor;
                RefreshHearts();
                RefreshMana();
                RefreshSpell();
            }
            if (boss != null)
            {
                boss.StateChanged += RefreshBoss;
                RefreshBoss();
            }
        }

        private void RefreshHearts()
        {
            while (hearts.Count < health.MaxHealth)
            {
                var heart = Instantiate(heartTemplate, heartTemplate.transform.parent);
                heart.gameObject.SetActive(true);
                hearts.Add(heart);
            }
            for (int i = 0; i < hearts.Count; i++)
            {
                hearts[i].gameObject.SetActive(i < health.MaxHealth);
                hearts[i].sprite = i < health.Health ? fullHeart : emptyHeart;
            }
        }

        private void RefreshMana() => manaFill.fillAmount = spells.Mana / spells.MaxMana;

        private void RefreshSpell()
        {
            var rune = spells.ReadiedRune;
            spellRoot.SetActive(rune != null);
            if (rune == null) return;
            spellIcon.sprite = rune.GlowingSprite;
            spellName.text = rune.DisplayName;
        }

        private void RefreshBoss()
        {
            bossRoot.SetActive(boss.HasEngaged);
            bossName.text = boss.IsEnraged ? $"{boss.DisplayName} - Enraged" : boss.DisplayName;
            bossFill.fillAmount = (float)boss.Health / boss.MaxHealth;
        }

        private void OnCastRefused()
        {
            StopAllCoroutines();
            StartCoroutine(FlashMana());
        }

        private IEnumerator FlashMana()
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.5f)
            {
                manaFill.color = Color.Lerp(refusedColor, manaColor, t);
                yield return null;
            }
            manaFill.color = manaColor;
        }
    }
}
