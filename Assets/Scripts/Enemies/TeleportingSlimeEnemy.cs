using System.Collections;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>Blinks to a random spot around the player, then charges.</summary>
    public class TeleportingSlimeEnemy : EnemyBase
    {
        private const int TeleportAttempts = 8;

        [SerializeField] private float chargeSpeed = 2f;
        [SerializeField] private float teleportRange = 7f;
        [SerializeField] private float windUp = 0.5f;
        [SerializeField] private float chargeDuration = 1f;
        [SerializeField] private float recovery = 1f;
        [SerializeField] private GameObject teleportParticlePrefab;
        [SerializeField] private AudioClip damageSound;

        private static readonly int IsMovingParam = Animator.StringToHash("IsMoving");

        protected override IEnumerator Attack()
        {
            Teleport();
            Animator.SetBool(IsMovingParam, false);
            yield return new WaitForSeconds(windUp);

            var direction = DirectionToPlayer();
            Face(direction.x);
            Animator.SetBool(IsMovingParam, true);
            yield return Charge(direction, chargeSpeed, chargeDuration);

            Animator.SetBool(IsMovingParam, false);
            yield return new WaitForSeconds(recovery);
        }

        private void Teleport()
        {
            for (int i = 0; i < TeleportAttempts; i++)
            {
                var spot = (Vector2)Player.position + Random.insideUnitCircle.normalized * teleportRange;
                if (IsBlocked(spot)) continue;

                Instantiate(teleportParticlePrefab, transform.position, Quaternion.identity);
                Body.position = spot;
                transform.position = spot;
                Instantiate(teleportParticlePrefab, spot, Quaternion.identity);
                return;
            }
            // Boxed in: charge from where it already stands rather than landing inside a wall.
        }

        private static bool IsBlocked(Vector2 spot)
        {
            foreach (var hit in Physics2D.OverlapCircleAll(spot, 0.4f))
                if (!hit.isTrigger) return true;
            return false;
        }

        protected override void OnWander() => Animator.SetBool(IsMovingParam, true);

        protected override void PlayHurtSound()
        {
            if (damageSound != null) Audio.PlayOneShot(damageSound);
        }
    }
}
