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

        private static readonly int UpTrigger = Animator.StringToHash("BarrierUp");
        private static readonly int DownTrigger = Animator.StringToHash("BarrierDown");

        private Animator animator;
        private Coroutine routine;

        public bool IsRaised { get; private set; }

        private void Awake()
        {
            animator = GetComponent<Animator>();
            gameObject.SetActive(false);
        }

        public void Raise(Vector3 position, float duration, Action onExpired)
        {
            transform.position = position;
            gameObject.SetActive(true);
            IsRaised = true;
            animator.SetTrigger(UpTrigger);
            Restart(ExpireAfter(duration, onExpired));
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
