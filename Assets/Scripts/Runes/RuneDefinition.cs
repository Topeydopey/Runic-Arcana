using System.Collections.Generic;
using GestureRecognizer;
using UnityEngine;

namespace RunicArcana
{
    public enum RuneCategory
    {
        /// <summary>Casts something.</summary>
        Spell,
        /// <summary>Carved into the world. Drawing one is optional and rewards curiosity.</summary>
        Lore,
        /// <summary>Controls the game itself, like restarting the level.</summary>
        System
    }

    [CreateAssetMenu(menuName = "Runic Arcana/Rune")]
    public class RuneDefinition : ScriptableObject
    {
        [Tooltip("Must match the id on every gesture pattern below.")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private RuneCategory category;
        [SerializeField, TextArea] private string description;
        [SerializeField] private Sprite carvedSprite;
        [SerializeField] private Sprite glowingSprite;
        [Tooltip("One pattern per way of drawing the rune, since the recognizer compares stroke counts.")]
        [SerializeField] private List<GesturePattern> patterns = new();

        public string Id => id;
        public string DisplayName => displayName;
        public RuneCategory Category => category;
        public string Description => description;
        public Sprite CarvedSprite => carvedSprite;
        public Sprite GlowingSprite => glowingSprite != null ? glowingSprite : carvedSprite;
        public IReadOnlyList<GesturePattern> Patterns => patterns;
    }
}
