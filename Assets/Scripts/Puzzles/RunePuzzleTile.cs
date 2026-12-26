using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace RunicArcana
{
    [RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
    public class RunePuzzleTile : MonoBehaviour
    {
        private const float DimTorch = 0.12f;

        private static readonly Color LitColor = new(0.1f, 0.75f, 1f);
        private static readonly Color WrongColor = new(1f, 0.12f, 0.08f);

        [SerializeField] private RuneDefinition rune;
        [SerializeField] private bool isPartOfSolution;
        [Tooltip("Whispered when the player steps on the tile. Only the right ones make a sound.")]
        [SerializeField] private AudioClip stepSound;
        [Tooltip("Optional. Stay dim until this rune is lit, so the player can see progress while standing on the tile.")]
        [SerializeField] private Light2D[] torches = new Light2D[0];

        private SpriteRenderer spriteRenderer;
        private Light2D glow;
        private Color carvedColor;
        private Vector3 restingScale;
        private float[] torchIntensities;

        public RuneDefinition Rune => rune;
        public bool IsPartOfSolution => isPartOfSolution;
        public bool IsLit { get; private set; }
        public bool PlayerIsOn { get; private set; }

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            restingScale = transform.localScale;
            if (TryGetComponent(out glow)) carvedColor = glow.color;

            torchIntensities = new float[torches.Length];
            for (int i = 0; i < torches.Length; i++) torchIntensities[i] = torches[i].intensity;
            Refresh();
        }

        public void SetLit(bool lit)
        {
            bool isNewlyLit = lit && !IsLit;
            IsLit = lit;
            StopAllCoroutines();
            Refresh();
            if (isNewlyLit) StartCoroutine(Pop());
        }

        /// <summary>Puts the rune out with a red flash.</summary>
        public void Reject()
        {
            SetLit(false);
            StartCoroutine(FlashWrong());
        }

        private void Refresh()
        {
            transform.localScale = restingScale;
            spriteRenderer.sprite = IsLit ? rune.GlowingSprite : rune.CarvedSprite;
            spriteRenderer.color = Color.white;
            if (glow != null) glow.color = IsLit ? LitColor : carvedColor;

            for (int i = 0; i < torches.Length; i++)
            {
                torches[i].intensity = torchIntensities[i] * (IsLit ? 1f : DimTorch);
                if (torches[i].TryGetComponent<SpriteRenderer>(out var flame)) flame.color = IsLit ? Color.white : new Color(0.25f, 0.25f, 0.3f);
            }
        }

        private IEnumerator Pop()
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.35f)
            {
                transform.localScale = restingScale * Mathf.Lerp(1.6f, 1f, t);
                yield return null;
            }
            transform.localScale = restingScale;
        }

        private IEnumerator FlashWrong()
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.6f)
            {
                spriteRenderer.color = Color.Lerp(WrongColor, Color.white, t);
                if (glow != null) glow.color = Color.Lerp(WrongColor, carvedColor, t);
                yield return null;
            }
            Refresh();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            PlayerIsOn = true;
            Sfx.Play(stepSound);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player")) PlayerIsOn = false;
        }
    }
}
