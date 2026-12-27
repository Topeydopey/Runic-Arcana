using System.Collections.Generic;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>
    /// Puts a shadow under every tree whose base can be seen. Most trees stand behind others, so placing shadows by hand
    /// would mean thousands of hidden objects in the scene files.
    /// </summary>
    public class TreeShadows : MonoBehaviour
    {
        [SerializeField] private Sprite treeSprite;
        [SerializeField] private Sprite shadowSprite;
        [SerializeField] private Vector2 offset = new(0f, -1.2f);
        [SerializeField] private Color color = new(0f, 0f, 0f, 0.35f);
        [Tooltip("Above the ground, below the player.")]
        [SerializeField] private int sortingOrder = 1;

        private void Start()
        {
            // Bucketed by column so each tree is only compared with its neighbours.
            var columns = new Dictionary<int, List<Vector2>>();
            var trees = new List<Vector2>();
            foreach (var sprite in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                if (sprite.sprite != treeSprite) continue;
                Vector2 position = sprite.transform.position;
                trees.Add(position);
                int column = Mathf.FloorToInt(position.x);
                if (!columns.TryGetValue(column, out var list)) columns.Add(column, list = new List<Vector2>());
                list.Add(position);
            }

            foreach (var tree in trees)
                if (!IsBaseHidden(tree, columns)) AddShadow(tree + offset);
        }

        private static bool IsBaseHidden(Vector2 tree, Dictionary<int, List<Vector2>> columns)
        {
            float baseY = tree.y - 1.2f;
            for (int column = Mathf.FloorToInt(tree.x) - 1; column <= Mathf.FloorToInt(tree.x) + 1; column++)
            {
                if (!columns.TryGetValue(column, out var neighbours)) continue;
                foreach (var other in neighbours)
                    if (other != tree && Mathf.Abs(other.x - tree.x) < 0.65f && baseY > other.y - 1f && baseY < other.y + 1.15f) return true;
            }
            return false;
        }

        private void AddShadow(Vector2 position)
        {
            var shadow = new GameObject("Tree Shadow").AddComponent<SpriteRenderer>();
            shadow.transform.SetParent(transform);
            shadow.transform.position = position;
            shadow.sprite = shadowSprite;
            shadow.color = color;
            shadow.sortingOrder = sortingOrder;
        }
    }
}
