using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RunicArcana
{
    /// <summary>The codex: the book's own pages, beside a list of every rune the player has learned or deciphered.</summary>
    public class CodexScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Image pageImage;
        [SerializeField] private Sprite[] pages;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private CodexEntry entryTemplate;
        [SerializeField] private TMP_Text progressText;

        private CodexEntry[] entries;
        private int page;

        public bool IsOpen => root.activeSelf;

        private void Awake()
        {
            root.SetActive(false);
            previousButton.onClick.AddListener(() => ShowPage(page - 1));
            nextButton.onClick.AddListener(() => ShowPage(page + 1));

            var runes = RuneDatabase.Instance.Runes;
            entries = new CodexEntry[runes.Count];
            for (int i = 0; i < runes.Count; i++)
            {
                entries[i] = Instantiate(entryTemplate, entryTemplate.transform.parent);
                entries[i].gameObject.SetActive(true);
            }
            entryTemplate.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!GameInput.CodexPressed) return;

            if (IsOpen) SetOpen(false);
            else if (GameProgress.HasCodex && !TimeControl.IsPaused && GameScenes.IsGameplay(SceneManager.GetActiveScene().name)) SetOpen(true);
        }

        public void SetOpen(bool open)
        {
            root.SetActive(open);
            TimeControl.SetPaused(this, open);
            if (!open) return;

            ShowPage(page);
            var runes = RuneDatabase.Instance.Runes;
            int known = 0;
            for (int i = 0; i < runes.Count; i++)
            {
                bool isKnown = GameProgress.Knows(runes[i]);
                if (isKnown) known++;
                entries[i].Show(runes[i], isKnown);
            }
            progressText.text = $"Runes known: {known} / {runes.Count}";
        }

        private void ShowPage(int index)
        {
            page = Mathf.Clamp(index, 0, pages.Length - 1);
            pageImage.sprite = pages[page];
            previousButton.interactable = page > 0;
            nextButton.interactable = page < pages.Length - 1;
        }
    }
}
