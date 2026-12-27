using UnityEngine;

namespace RunicArcana
{
    /// <summary>A rock or dead tree that any spell can clear.</summary>
    public class Obstacle : MonoBehaviour, IDamageable
    {
        public void TakeDamage(int damage) => Destroy(gameObject);
    }
}
