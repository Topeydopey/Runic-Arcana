using Cinemachine;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>
    /// Scroll wheel zoom around the framing each level was designed with. Only stops at sizes where one art pixel covers
    /// a whole number of screen pixels, which keeps the pixel art even, and never far enough to show much beyond the map.
    /// </summary>
    [RequireComponent(typeof(CinemachineVirtualCamera))]
    public class CameraZoom : MonoBehaviour
    {
        private const float PixelsPerUnit = 16f;

        [Tooltip("Closest view, compared with the level's own framing.")]
        [SerializeField] private float closest = 0.7f;
        [Tooltip("Widest view, compared with the level's own framing.")]
        [SerializeField] private float widest = 1.35f;
        [SerializeField] private float smoothing = 12f;

        private CinemachineVirtualCamera virtualCamera;
        private float designedSize;
        private int screenHeight;
        private int scale;
        private int smallestScale;
        private int largestScale;

        private void Awake()
        {
            virtualCamera = GetComponent<CinemachineVirtualCamera>();
            designedSize = virtualCamera.m_Lens.OrthographicSize;
            FitToScreen();
            virtualCamera.m_Lens.OrthographicSize = SizeAt(scale);
        }

        private void Update()
        {
            if (Screen.height != screenHeight) FitToScreen();

            int scroll = GameInput.ZoomSteps;
            if (scroll != 0) scale = Mathf.Clamp(scale + scroll, smallestScale, largestScale);

            float target = SizeAt(scale);
            float current = virtualCamera.m_Lens.OrthographicSize;
            float next = Mathf.Lerp(current, target, 1f - Mathf.Exp(-smoothing * Time.unscaledDeltaTime));
            virtualCamera.m_Lens.OrthographicSize = Mathf.Abs(next - target) < 0.005f ? target : next;
        }

        /// <summary>Works out the available steps for this resolution, always leaving at least one each way.</summary>
        private void FitToScreen()
        {
            screenHeight = Screen.height;
            int designed = Mathf.Max(1, Mathf.RoundToInt(ScaleFor(designedSize)));
            smallestScale = Mathf.Max(1, Mathf.Min(designed - 1, Mathf.CeilToInt(ScaleFor(designedSize * widest))));
            largestScale = Mathf.Max(designed + 1, Mathf.FloorToInt(ScaleFor(designedSize * closest)));
            scale = designed;
        }

        // Scale is how many screen pixels one art pixel covers.
        private float ScaleFor(float size) => screenHeight / (2f * PixelsPerUnit * size);
        private float SizeAt(int pixelScale) => screenHeight / (2f * PixelsPerUnit * pixelScale);
    }
}
