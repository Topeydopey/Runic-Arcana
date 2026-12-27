#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RunicArcana
{
    /// <summary>
    /// Testing shortcuts, opened with F9 or the ` key: jump to any level, teleport to landmarks in the current one, and cheats.
    /// Creates itself in the editor and development builds, and isn't compiled into release builds at all.
    /// Using a jump or cheat turns saving off until the game restarts, so testing never touches the real save.
    /// </summary>
    public class DebugPanel : MonoBehaviour
    {
        private const KeyCode ToggleKey = KeyCode.F9;
        // The usual console key, but keyboard layouts put it in different places.
        private const KeyCode AlternateToggleKey = KeyCode.BackQuote;
        private const float DesignHeight = 720f;
        private const float Width = 560f;

        private static readonly string[] Levels =
            { GameScenes.Intro, "Level 1", "House", "Level 2", "Dungeon", "Level 3", "Boss", GameScenes.Credits, GameScenes.MainMenu };

        private readonly List<(string label, Vector2 position)> landmarks = new();
        private bool isOpen;
        private Vector2 scroll;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Create() => DontDestroyOnLoad(new GameObject(nameof(DebugPanel), typeof(DebugPanel)));

        private void Update()
        {
            bool isToggled = Input.GetKeyDown(ToggleKey) || Input.GetKeyDown(AlternateToggleKey);
            if (isToggled && !SceneTransition.IsTransitioning) SetOpen(!isOpen);
        }

        private void SetOpen(bool open)
        {
            isOpen = open;
            TimeControl.SetPaused(this, open);
            if (open) FindLandmarks();
        }

        private void OnGUI()
        {
            if (!isOpen) return;

            float scale = Screen.height / DesignHeight;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            var area = new Rect(20f, 20f, Width, DesignHeight - 40f);
            GUI.color = new Color(0f, 0f, 0f, 0.9f);
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUILayout.BeginArea(area, GUI.skin.box);
            scroll = GUILayout.BeginScrollView(scroll);

            GUILayout.Label($"Debug ({SceneManager.GetActiveScene().name})   close with F9 or `");
            GUILayout.Label(GameProgress.IsSavingPaused
                ? "Saving is off until you restart the game. Your real save is untouched."
                : "Using anything here turns saving off until you restart the game.");

            Section("Go to level");
            Grid(Levels, level => level, GoToLevel, 3);

            var player = FindAnyObjectByType<PlayerHealth>();
            if (player != null)
            {
                Section("Teleport in this level");
                Grid(landmarks, landmark => landmark.label, landmark => TeleportTo(player, landmark.position), 3);

                Section("Player");
                Toggle("Invincible", DebugCheats.Invincible, value => DebugCheats.Invincible = value);
                Toggle("Infinite mana", DebugCheats.InfiniteMana, value => DebugCheats.InfiniteMana = value);
                GUILayout.BeginHorizontal();
                Button("Full health and mana", () => Refill(player));
                Button("Learn every rune", () => { LearnEveryRune(); Refill(player); });
                GUILayout.EndHorizontal();

                Section("Enemies");
                GUILayout.BeginHorizontal();
                Button("Defeat all in level", DefeatEnemies);
                var boss = FindAnyObjectByType<BossEnemy>();
                if (boss != null) Button("Boss: second phase", () => boss.TakeDamage(boss.Health - boss.MaxHealth / 2));
                GUILayout.EndHorizontal();

                Section("Cast without drawing");
                GUILayout.Label("F1 fireball   F2 lightning   F3 wave   F4 shield   F5 heal");
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void GoToLevel(string sceneName)
        {
            // Each level hands out the runes the story expects, so arriving early still works.
            GameProgress.ClearCheckpoint();
            SceneTransition.Load(sceneName);
        }

        private static void TeleportTo(PlayerHealth player, Vector2 position)
        {
            player.GetComponent<Rigidbody2D>().position = position;
            player.transform.position = new Vector3(position.x, position.y, player.transform.position.z);
        }

        private static void Refill(PlayerHealth player)
        {
            player.Heal(player.MaxHealth);
            player.GetComponent<SpellManager>().RestoreMana();
        }

        private static void LearnEveryRune()
        {
            GameProgress.HasCodex = true;
            var unknown = RuneDatabase.Instance.Runes.Where(rune => !GameProgress.Knows(rune)).ToList();
            if (unknown.Count == 0) return;
            // Learning the last one properly shows the reward now, instead of when the next level loads.
            GameProgress.GrantSilently(unknown.Skip(1));
            GameProgress.Learn(unknown[0]);
        }

        private static void DefeatEnemies()
        {
            foreach (var enemy in FindObjectsByType<EnemyBase>(FindObjectsSortMode.None)) enemy.TakeDamage(int.MaxValue);
        }

        /// <summary>Lists whatever this level contains, so new levels and objects show up without editing the panel.</summary>
        private void FindLandmarks()
        {
            landmarks.Clear();
            Add<CodexPickup>("Codex");
            Add<RunePickup>("Rune pickup");
            Add<Checkpoint>("Campfire");
            Add<RunePuzzle>("Rune puzzle");
            Add<ReadableSign>("Bookshelf");
            Add<MimicChest>("Mimic");
            Add<SceneDoor>("Door");
            Add<BossEnemy>("Boss");
            Add<IntroFinale>("Intro ending");
            Add<SceneExitTrigger>("Level exit");
        }

        private void Add<T>(string label) where T : Component
        {
            var found = FindObjectsByType<T>(FindObjectsSortMode.None).OrderBy(item => item.transform.position.y).ToArray();
            for (int i = 0; i < found.Length; i++)
            {
                float distance = typeof(T) == typeof(BossEnemy) ? 5f : 1.5f;
                landmarks.Add((found.Length > 1 ? $"{label} {i + 1}" : label, FindOpenSpot(found[i], distance)));
            }
        }

        /// <summary>
        /// The nearest place to stand beside something, looking below it first. Prefers spots with nothing solid in between,
        /// so the player doesn't end up on the wrong side of a wall.
        /// </summary>
        private static Vector2 FindOpenSpot(Component landmark, float distance)
        {
            Vector2 centre = landmark.transform.position;
            // A puzzle's own position can be anywhere, but its tiles are always in the room.
            var tiles = landmark.GetComponentsInChildren<RunePuzzleTile>();
            if (tiles.Length > 0) centre = tiles.Aggregate(Vector2.zero, (sum, tile) => sum + (Vector2)tile.transform.position) / tiles.Length;

            Vector2? fallback = null;
            for (float radius = distance; radius < distance + 4f; radius += 0.5f)
            {
                for (int step = 0; step < 16; step++)
                {
                    // Fans out from straight down: 0, 22.5, -22.5, 45, -45...
                    float angle = -90f + 22.5f * ((step + 1) / 2) * (step % 2 == 0 ? 1f : -1f);
                    var spot = centre + (Vector2)(Quaternion.Euler(0f, 0f, angle) * Vector2.right) * radius;
                    if (Physics2D.OverlapCircleAll(spot, 0.6f).Any(hit => !hit.isTrigger && !hit.CompareTag("Player"))) continue;

                    bool isBlocked = Physics2D.LinecastAll(spot, centre)
                        .Any(hit => Cover.Blocks(hit.collider) && !hit.transform.IsChildOf(landmark.transform));
                    if (!isBlocked) return spot;
                    fallback ??= spot;
                }
            }
            return fallback ?? centre;
        }

        private static void Section(string title)
        {
            GUILayout.Space(8f);
            GUILayout.Label(title, GUI.skin.box, GUILayout.ExpandWidth(true));
        }

        private void Grid<T>(IReadOnlyList<T> items, Func<T, string> label, Action<T> onClick, int columns)
        {
            for (int i = 0; i < items.Count; i += columns)
            {
                GUILayout.BeginHorizontal();
                for (int j = i; j < Mathf.Min(i + columns, items.Count); j++)
                {
                    var item = items[j];
                    Button(label(item), () => { SetOpen(false); onClick(item); });
                }
                GUILayout.EndHorizontal();
            }
        }

        private static void Button(string label, Action onClick)
        {
            if (!GUILayout.Button(label, GUILayout.Height(30f))) return;
            GameProgress.PauseSaving();
            onClick();
        }

        private static void Toggle(string label, bool value, Action<bool> onChange)
        {
            bool changed = GUILayout.Toggle(value, " " + label);
            if (changed == value) return;
            GameProgress.PauseSaving();
            onChange(changed);
        }
    }
}
#endif
