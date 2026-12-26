using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace RunicArcana
{
    [RequireComponent(typeof(Light2D))]
    public class FadeLight : MonoBehaviour
    {
        [SerializeField] private float fadeDuration = 2f;

        private IEnumerator Start()
        {
            var light2D = GetComponent<Light2D>();
            float initialIntensity = light2D.intensity;
            for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
            {
                light2D.intensity = Mathf.Lerp(initialIntensity, 0f, t / fadeDuration);
                yield return null;
            }
            light2D.intensity = 0f;
        }
    }
}
