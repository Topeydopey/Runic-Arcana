using UnityEngine;
using UnityEngine.SceneManagement;

namespace RunicArcana
{
    /// <summary>
    /// Rewards drawing. Learning any rune is announced; carved lore runes also raise maximum mana and refill it.
    /// The restart rune asks to be drawn twice, because a stray X shouldn't throw away a level.
    /// </summary>
    public class RuneAnnouncer : MonoBehaviour
    {
        private const float RestartConfirmWindow = 7f;

        [SerializeField] private AudioClip learnedSound;
        [SerializeField] private AudioClip masterySound;
        [SerializeField, Range(0f, 1f)] private float masteryVolume = 0.5f;

        private float restartConfirmUntil;

        private void OnEnable()
        {
            RuneDrawingController.RuneDrawn += OnRuneDrawn;
            GameProgress.RuneLearned += OnRuneLearned;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            RuneDrawingController.RuneDrawn -= OnRuneDrawn;
            GameProgress.RuneLearned -= OnRuneLearned;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnRuneDrawn(RuneDefinition rune)
        {
            if (rune.Category != RuneCategory.System) restartConfirmUntil = 0f;

            if (rune.Category == RuneCategory.Lore)
            {
                if (!GameProgress.Learn(rune)) Toast.Show(rune.DisplayName, rune.Description, rune.GlowingSprite);
                var spells = FindAnyObjectByType<SpellManager>();
                if (spells != null) spells.RestoreMana();
            }
            else if (rune.Category == RuneCategory.System) ConfirmRestart(rune);
        }

        private void OnRuneLearned(RuneDefinition rune)
        {
            Sfx.Play(learnedSound);
            string body = rune.Category == RuneCategory.Lore
                ? $"{rune.Description}\nMaximum mana increased."
                : rune.Description;
            Toast.Show($"{rune.DisplayName} deciphered", body, rune.GlowingSprite);
            CelebrateMastery();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // The last rune can also be one the story hands out between levels.
            if (GameScenes.IsGameplay(scene.name)) CelebrateMastery();
        }

        private void CelebrateMastery()
        {
            if (!GameProgress.IsRuneMaster || GameProgress.HasSeenMastery) return;
            GameProgress.HasSeenMastery = true;

            Sfx.Play(masterySound, masteryVolume);
            Toast.Show("Rune master", "You know every rune. You gain a heart, and your aura takes on every colour.");
            var health = FindAnyObjectByType<PlayerHealth>();
            if (health != null) health.Heal(health.MaxHealth);
        }

        private void ConfirmRestart(RuneDefinition rune)
        {
            if (Time.unscaledTime < restartConfirmUntil)
            {
                restartConfirmUntil = 0f;
                GameProgress.ClearCheckpoint();
                SceneTransition.ReloadCurrent();
                return;
            }
            restartConfirmUntil = Time.unscaledTime + RestartConfirmWindow;
            Toast.ShowNow("Restart the level?", "Draw the X once more to confirm, or carry on to cancel.", rune.GlowingSprite, RestartConfirmWindow);
        }
    }
}
