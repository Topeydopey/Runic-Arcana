using System.Collections;
using System.Collections.Generic;
using GestureRecognizer;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RunicArcana
{
    /// <summary>What the drawing board shows: a reference card for each known spell, and the name of the last rune drawn.</summary>
    public class RuneBoard : MonoBehaviour
    {
        [SerializeField] private Text textResult;
        [SerializeField] private Transform referenceRoot;

        private readonly Dictionary<RuneDefinition, GameObject> cards = new();
        private GameObject cardTemplate;

        private void Awake()
        {
            // The first card in the prefab is the template; the rest are only there to preview the layout.
            cardTemplate = referenceRoot.GetChild(0).gameObject;
            foreach (Transform card in referenceRoot) card.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            textResult.text = "";
            foreach (var rune in RuneDatabase.Instance.Runes) ShowCardIfKnown(rune);
            RuneDrawingController.RuneDrawn += OnRuneDrawn;
            RuneDrawingController.DrawingFailed += OnDrawingFailed;
        }

        private void OnDisable()
        {
            RuneDrawingController.RuneDrawn -= OnRuneDrawn;
            RuneDrawingController.DrawingFailed -= OnDrawingFailed;
        }

        private void ShowCardIfKnown(RuneDefinition rune)
        {
            if (rune.Category == RuneCategory.Lore || !GameProgress.Knows(rune)) return;
            if (!cards.TryGetValue(rune, out var card))
            {
                card = Instantiate(cardTemplate, referenceRoot);
                card.name = rune.DisplayName;
                card.GetComponentInChildren<GesturePatternDraw>(true).pattern = rune.Patterns[0];
                card.GetComponentInChildren<TMP_Text>(true).text = rune.Category == RuneCategory.System
                    ? $"{rune.DisplayName}\n(draw twice)"
                    : rune.DisplayName;
                cards.Add(rune, card);
            }
            card.SetActive(true);

            // Keep the codex's order, whichever rune was learned first.
            foreach (var known in RuneDatabase.Instance.Runes)
                if (cards.TryGetValue(known, out var other)) other.transform.SetAsLastSibling();
        }

        private void OnRuneDrawn(RuneDefinition rune)
        {
            textResult.text = rune.DisplayName;
            // Closing the board announces the last drawing just before this object switches off.
            if (!isActiveAndEnabled) return;

            ShowCardIfKnown(rune);
            StopAllCoroutines();
            if (cards.TryGetValue(rune, out var card)) StartCoroutine(Blink(card));
        }

        private void OnDrawingFailed() => textResult.text = "?";

        private static IEnumerator Blink(GameObject card)
        {
            for (int i = 0; i < 6; i++)
            {
                card.SetActive(!card.activeSelf);
                yield return new WaitForSecondsRealtime(0.1f);
            }
            card.SetActive(true);
        }
    }
}
