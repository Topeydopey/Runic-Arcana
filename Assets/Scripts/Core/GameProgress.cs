using System;
using System.Collections.Generic;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>What the player has learned and how far they got. Saved to PlayerPrefs whenever it changes.</summary>
    public static class GameProgress
    {
        private const string SaveKey = "RunicArcana.Save";

        [Serializable]
        private class SaveData
        {
            public string scene = "";
            public bool hasCodex;
            public bool hasSeenMastery;
            public List<string> runes = new();
            public string checkpointScene = "";
            public Vector2 checkpoint;
        }

        private static SaveData data;
        private static SaveData Data => data ??= Read();

        /// <summary>Raised the first time a rune is learned, whether drawn, picked up or granted.</summary>
        public static event Action<RuneDefinition> RuneLearned;

        public static bool IsSavingPaused { get; private set; }

        /// <summary>Keeps changes in memory only until the game restarts, for testing without touching the real save.</summary>
        public static void PauseSaving() => IsSavingPaused = true;

        public static bool HasSave => !string.IsNullOrEmpty(Data.scene);
        public static string SavedScene => Data.scene;

        public static bool HasCodex
        {
            get => Data.hasCodex;
            set { if (Data.hasCodex != value) { Data.hasCodex = value; Write(); } }
        }

        public static bool Knows(RuneDefinition rune) => rune != null && Data.runes.Contains(rune.Id);

        /// <returns>True if the rune was new.</returns>
        public static bool Learn(RuneDefinition rune)
        {
            if (rune == null || Knows(rune)) return false;
            Data.runes.Add(rune.Id);
            Write();
            RuneLearned?.Invoke(rune);
            return true;
        }

        /// <summary>Adds runes the story assumes the player already has, without announcing them.</summary>
        public static void GrantSilently(IEnumerable<RuneDefinition> runes)
        {
            foreach (var rune in runes)
                if (rune != null && !Knows(rune)) Data.runes.Add(rune.Id);
            Write();
        }

        /// <summary>The reward for deciphering everything: an extra heart and a rainbow aura.</summary>
        public static bool IsRuneMaster => KnownCount == RuneDatabase.Instance.Runes.Count;

        public static int KnownCount => CountKnown(null);

        /// <summary>Whether mastery has been announced, so it's only celebrated once per save.</summary>
        public static bool HasSeenMastery
        {
            get => Data.hasSeenMastery;
            set { if (Data.hasSeenMastery != value) { Data.hasSeenMastery = value; Write(); } }
        }

        /// <summary>Known runes of one category, or of all of them for null. Read every frame, so it avoids allocating.</summary>
        public static int CountKnown(RuneCategory? category)
        {
            var runes = RuneDatabase.Instance.Runes;
            int count = 0;
            for (int i = 0; i < runes.Count; i++)
                if ((category == null || runes[i].Category == category) && Knows(runes[i])) count++;
            return count;
        }

        public static void StartNewGame()
        {
            data = new SaveData();
            Write();
        }

        public static void EnterScene(string sceneName)
        {
            Data.scene = sceneName;
            if (Data.checkpointScene != sceneName) Data.checkpointScene = "";
            Write();
        }

        public static void SetCheckpoint(string sceneName, Vector2 position)
        {
            Data.checkpointScene = sceneName;
            Data.checkpoint = position;
            Write();
        }

        public static void ClearCheckpoint()
        {
            Data.checkpointScene = "";
            Write();
        }

        public static bool TryGetCheckpoint(string sceneName, out Vector2 position)
        {
            position = Data.checkpoint;
            return Data.checkpointScene == sceneName;
        }

        private static SaveData Read()
        {
            string json = PlayerPrefs.GetString(SaveKey, "");
            if (string.IsNullOrEmpty(json)) return new SaveData();
            try { return JsonUtility.FromJson<SaveData>(json) ?? new SaveData(); }
            catch (ArgumentException) { return new SaveData(); }
        }

        private static void Write()
        {
            if (IsSavingPaused) return;
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        // Statics survive between play sessions when domain reload is disabled in the editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            data = null;
            RuneLearned = null;
            IsSavingPaused = false;
        }
    }
}
