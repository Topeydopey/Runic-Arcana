using UnityEngine;

namespace RunicArcana
{
    /// <summary>Anything the player's spells can hurt or break: enemies, the boss, rocks.</summary>
    public interface IDamageable
    {
        void TakeDamage(int damage);
    }

    public static class SpellHit
    {
        /// <summary>Damages whatever owns this collider. Returns false if it isn't something spells affect.</summary>
        public static bool TryDamage(Collider2D hit, int damage)
        {
            if (hit.CompareTag("Player")) return false;

            var target = hit.GetComponentInParent<IDamageable>();
            if (target == null) return false;

            target.TakeDamage(damage);
            return true;
        }
    }
}
