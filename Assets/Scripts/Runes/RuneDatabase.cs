using System;
using System.Collections.Generic;
using System.Linq;
using GestureRecognizer;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>Every rune in the game. Lives in Resources so there is one list instead of one per scene.</summary>
    [CreateAssetMenu(menuName = "Runic Arcana/Rune Database")]
    public class RuneDatabase : ScriptableObject
    {
        [Serializable]
        private class StoryRunes
        {
            public string sceneName;
            public bool hasCodex;
            public List<RuneDefinition> runes = new();
        }

        [SerializeField] private List<RuneDefinition> runes = new();
        [Tooltip("What the player must already know on entering a scene, so later levels work when opened directly.")]
        [SerializeField] private List<StoryRunes> storyRunes = new();

        private static RuneDatabase instance;
        public static RuneDatabase Instance => instance != null ? instance : instance = Resources.Load<RuneDatabase>("RuneDatabase");

        public IReadOnlyList<RuneDefinition> Runes => runes;

        public RuneDefinition Find(string id) => runes.Find(rune => rune.Id == id);

        public List<GesturePattern> AllPatterns() => runes.SelectMany(rune => rune.Patterns).ToList();

        public void GrantStoryRunes(string sceneName)
        {
            var entry = storyRunes.Find(e => e.sceneName == sceneName);
            if (entry == null) return;
            if (entry.hasCodex) GameProgress.HasCodex = true;
            GameProgress.GrantSilently(entry.runes);
        }
    }
}
