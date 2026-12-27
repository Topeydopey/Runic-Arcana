using UnityEngine;

namespace RunicArcana
{
    /// <summary>
    /// What stops a shot. Walls, trees, rocks and furniture do. Water has a solid collider to keep the player out,
    /// but sits on the Water layer so shots pass over it.
    /// </summary>
    public static class Cover
    {
        private static readonly int WaterLayer = LayerMask.NameToLayer("Water");

        public static bool Blocks(Collider2D collider) =>
            !collider.isTrigger
            && collider.gameObject.layer != WaterLayer
            && !collider.CompareTag("Player")
            && !collider.CompareTag("Enemy")
            && !collider.CompareTag("Barrier");

        /// <summary>The first piece of cover between two points.</summary>
        public static bool TryFindBetween(Vector2 from, Vector2 to, out RaycastHit2D cover)
        {
            // Sorted nearest first.
            foreach (var hit in Physics2D.LinecastAll(from, to))
            {
                if (!Blocks(hit.collider)) continue;
                cover = hit;
                return true;
            }
            cover = default;
            return false;
        }
    }
}
