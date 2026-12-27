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
        [SerializeField] private AudioClip shootSound;
        [SerializeField, Range(0f, 1f)] private float shootVolume = 0.3f;

        private static readonly int IsMovingParam = Animator.StringToHash("IsMoving");

        protected override IEnumerator Attack()
        {
            Animator.SetBool(IsMovingParam, false);
            var direction = DirectionToPlayer();
            Face(direction.x);

            if (shootSound != null) Audio.PlayOneShot(shootSound, shootVolume);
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
