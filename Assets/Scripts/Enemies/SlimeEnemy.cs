using System.Collections;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>Winds up, then leaps at where the player was standing.</summary>
    public class SlimeEnemy : EnemyBase
    {
        [SerializeField] private float leapSpeed = 5f;
        [SerializeField] private float windUp = 0.5f;
        [SerializeField] private float leapDuration = 0.5f;
        [SerializeField] private float recovery = 1f;
        [SerializeField] private AudioClip[] damageSounds;

        private static readonly int IsLeapingParam = Animator.StringToHash("IsLeaping");

        protected override IEnumerator Attack()
        {
            Animator.SetBool(IsLeapingParam, true);
            yield return new WaitForSeconds(windUp);

            var direction = DirectionToPlayer();
            Face(direction.x);
            yield return Charge(direction, leapSpeed, leapDuration);

            yield return new WaitForSeconds(recovery);
            Animator.SetBool(IsLeapingParam, false);
        }

        protected override void PlayHurtSound() => Audio.PlayRandom(damageSounds);
    }
}
