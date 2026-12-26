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
        }

        private void OnMouseUpAsButton()
        {
            if (TimeControl.IsPaused) return;

            switch (action)
            {
                case MenuAction.NewGame:
                    GameProgress.StartNewGame();
                    SceneTransition.Load(GameScenes.Intro);
                    break;
                case MenuAction.Continue:
                    SceneTransition.Load(GameProgress.SavedScene);
                    break;
                case MenuAction.Quit:
                    Application.Quit();
                    break;
            }
        }
    }
}
