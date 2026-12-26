using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RunicArcana
{
    public class CodexEntry : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text descriptionText;

        public void Show(RuneDefinition rune, bool isKnown)
        {
            icon.enabled = isKnown && rune.GlowingSprite != null;
            icon.sprite = rune.GlowingSprite;
            nameText.text = isKnown ? rune.DisplayName : "???";
            descriptionText.text = isKnown ? rune.Description : "";
        }
    }
}
