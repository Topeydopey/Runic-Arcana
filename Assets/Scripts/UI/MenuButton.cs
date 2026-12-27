using UnityEngine;

namespace RunicArcana
{
    /// <summary>A clickable sprite or text on the main menu.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class MenuButton : MonoBehaviour
    {
        private enum MenuAction { NewGame, Continue, Quit }

        [SerializeField] private MenuAction action;

        private void Start()
        {
            if (action == MenuAction.Continue) gameObject.SetActive(GameProgress.HasSave);
            if (action == MenuAction.Quit) gameObject.SetActive(GameInput.CanQuit);
        }

        private void OnMouseUpAsButton()
        {
            if (TimeControl.IsPaused) return;

            switch (action)
            {
                case MenuAction.NewGame:
                    if (GameProgress.HasSave)
                        ConfirmDialog.Show("Start over?", "Your saved progress and every rune you've learned will be lost.", "Start Over", StartNewGame);
                    else
                        StartNewGame();
                    break;
                case MenuAction.Continue:
                    SceneTransition.Load(GameProgress.SavedScene);
                    break;
                case MenuAction.Quit:
                    Application.Quit();
                    break;
            }
        }

        private static void StartNewGame()
        {
            GameProgress.StartNewGame();
            SceneTransition.Load(GameScenes.Intro);
        }
    }
}
