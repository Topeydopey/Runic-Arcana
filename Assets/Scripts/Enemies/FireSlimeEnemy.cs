using System.Collections;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>Stands its ground and spits fireballs.</summary>
    public class FireSlimeEnemy : EnemyBase
    {
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private float shootCooldown = 2f;
        [SerializeField] private AudioClip damageSound;

        private static readonly int IsMovingParam = Animator.StringToHash("IsMoving");

        protected override IEnumerator Attack()
        {
            Animator.SetBool(IsMovingParam, false);
            var direction = DirectionToPlayer();
            Face(direction.x);

            var projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            projectile.GetComponent<EnemyProjectile>().Launch(direction);
            yield return new WaitForSeconds(shootCooldown);
        }

        // No point spitting at a wall.
        protected override bool CanAttack() => !Cover.TryFindBetween(transform.position, Player.position, out _);

        protected override void OnWander() => Animator.SetBool(IsMovingParam, true);

        protected override void PlayHurtSound()
        {
            if (damageSound != null) Audio.PlayOneShot(damageSound);
        }
    }
}
