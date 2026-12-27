using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RunicArcana
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private CodexScreen codex;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Slider leniencySlider;

        private void Awake()
        {
            root.SetActive(false);
            resumeButton.onClick.AddListener(() => SetOpen(false));
            restartButton.onClick.AddListener(RestartLevel);
            menuButton.onClick.AddListener(() => LeaveTo(GameScenes.MainMenu));
            quitButton.onClick.AddListener(Application.Quit);
            quitButton.gameObject.SetActive(GameInput.CanQuit);

            volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
            volumeSlider.onValueChanged.AddListener(value => GameSettings.Volume = value);
            leniencySlider.SetValueWithoutNotify(GameSettings.RuneLeniency);
            leniencySlider.onValueChanged.AddListener(value => GameSettings.RuneLeniency = value);
        }

        private void Update()
        {
            if (!GameInput.PausePressed) return;

            if (codex.IsOpen) codex.SetOpen(false);
            else if (root.activeSelf) SetOpen(false);
            else if (!TimeControl.IsPaused && GameScenes.IsGameplay(SceneManager.GetActiveScene().name)) SetOpen(true);
        }

        private void SetOpen(bool open)
        {
            root.SetActive(open);
            TimeControl.SetPaused(this, open);
        }

        private void RestartLevel()
        {
            GameProgress.ClearCheckpoint();
            LeaveTo(SceneManager.GetActiveScene().name);
        }

        private void LeaveTo(string sceneName)
        {
            SetOpen(false);
            SceneTransition.Load(sceneName);
        }
    }
}
