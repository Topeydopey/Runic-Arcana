using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace RunicArcana
{
    /// <summary>Turns the mage's mana light into a slow rainbow once every rune is known.</summary>
    [RequireComponent(typeof(Light2D))]
    public class RuneMasterAura : MonoBehaviour
    {
        [SerializeField] private float cycleDuration = 5f;

        private Light2D aura;

        private void Awake() => aura = GetComponent<Light2D>();

        private void Update()
        {
            if (GameProgress.IsRuneMaster) aura.color = Color.HSVToRGB(Mathf.Repeat(Time.time / cycleDuration, 1f), 0.85f, 1f);
        }
    }
}
