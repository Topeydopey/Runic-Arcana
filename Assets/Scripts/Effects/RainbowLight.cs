using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace RunicArcana
{
    [RequireComponent(typeof(Light2D))]
    public class RainbowLight : MonoBehaviour
    {
        [SerializeField] private float duration = 3f;

        private Light2D light2D;

        private void Awake() => light2D = GetComponent<Light2D>();

        private void Update() => light2D.color = Color.HSVToRGB(Mathf.Repeat(Time.time / duration, 1f), 1f, 1f);
    }
}
