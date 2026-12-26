using System;
using System.Collections;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>The Uruz shield. Stands where it was raised and blocks enemies and their projectiles.</summary>
    [RequireComponent(typeof(Animator))]
    public class Barrier : MonoBehaviour
    {
        private const float LowerAnimationTime = 0.3f;
        private const float FlashTime = 0.18f;

        [Header("Blocking")]
        [Tooltip("The raised dome drawn in white. Shown in place of the dome for a moment when it stops something.")]
        [SerializeField] private SpriteRenderer flashRenderer;
        [SerializeField] private AudioClip blockSound;
        [SerializeField] private AudioClip heavyBlockSound;

        private static readonly int UpTrigger = Animator.StringToHash("BarrierUp");
        private static readonly int DownTrigger = Animator.StringToHash("BarrierDown");

        private Animator animator;
        private Coroutine routine;
        private SpriteRenderer domeRenderer;
        private Coroutine flashRoutine;

        public bool IsRaised { get; private set; }

        private void Awake()
        {
            animator = GetComponent<Animator>();
            domeRenderer = GetComponent<SpriteRenderer>();
            gameObject.SetActive(false);
        }

        public void Raise(Vector3 position, float duration, Action onExpired)
        {
            transform.position = position;
            gameObject.SetActive(true);
            EndFlash();
            IsRaised = true;
            animator.SetTrigger(UpTrigger);
            Restart(ExpireAfter(duration, onExpired));
        }

        /// <summary>Flashes the dome. A beam or a pushing slime counts once per flash, not every frame.</summary>
        public void Block(bool isHeavy = false)
        {
            if (!IsRaised || flashRoutine != null) return;
            Sfx.Play(isHeavy ? heavyBlockSound : blockSound);
            flashRoutine = StartCoroutine(Flash());
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Enemy")) Block();
        }

        private IEnumerator Flash()
        {
            domeRenderer.enabled = false;
            flashRenderer.enabled = true;
            for (float t = 0f; t < FlashTime; t += Time.deltaTime)
            {
                // Dents under the hit, then springs back.
                float squash = Mathf.Lerp(0.88f, 1f, t / FlashTime);
                flashRenderer.transform.localScale = new Vector3(1f, squash, 1f);
                yield return null;
            }
            EndFlash();
        }

        private void EndFlash()
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = null;
            flashRenderer.enabled = false;
            domeRenderer.enabled = true;
        }

        public void Lower()
        {
            if (IsRaised) Restart(LowerRoutine());
        }

        private IEnumerator ExpireAfter(float duration, Action onExpired)
        {
            yield return new WaitForSeconds(duration);
            onExpired?.Invoke();
            yield return LowerRoutine();
        }

        private IEnumerator LowerRoutine()
        {
            IsRaised = false;
            EndFlash();
            animator.SetTrigger(DownTrigger);
            yield return new WaitForSeconds(LowerAnimationTime);
            gameObject.SetActive(false);
        }

        private void Restart(IEnumerator next)
        {
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(next);
        }
    }
}
