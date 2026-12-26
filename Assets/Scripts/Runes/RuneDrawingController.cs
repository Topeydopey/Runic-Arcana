using System;
using GestureRecognizer;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace RunicArcana
{
    /// <summary>
    /// Holding right mouse opens the drawing board in slow motion. Recognized drawings are announced through
    /// <see cref="RuneDrawn"/>; spells, puzzles and the codex each decide what the rune means to them.
    /// </summary>
    public class RuneDrawingController : MonoBehaviour
    {
        private const float StrictScore = 0.8f;
        private const float LenientScore = 0.68f;

        [SerializeField] private GameObject drawUI;
        [SerializeField] private DrawDetector drawDetector;
        [SerializeField] private Volume slowMoVolume;

        private ColorAdjustments colorAdjustments;
        private bool isOpen;

        public static event Action<RuneDefinition> RuneDrawn;
        public static event Action DrawingFailed;
        public static event Action<bool> BoardToggled;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            RuneDrawn = null;
            DrawingFailed = null;
            BoardToggled = null;
        }

        private void Awake()
        {
            if (slowMoVolume != null && slowMoVolume.profile.TryGet(out colorAdjustments))
                colorAdjustments.active = false;

            if (drawDetector == null) drawDetector = drawUI.GetComponentInChildren<DrawDetector>(true);
            drawDetector.recognizer.patterns = RuneDatabase.Instance.AllPatterns();
            drawDetector.OnRecognize.AddListener(OnRecognize);
            drawUI.SetActive(false);
        }

        private void OnDestroy()
        {
            if (drawDetector != null) drawDetector.OnRecognize.RemoveListener(OnRecognize);
        }

        private void Update()
        {
            bool wantsOpen = GameInput.DrawHeld && !PlayerHealth.IsPlayerDead;
            if (wantsOpen != isOpen) SetOpen(wantsOpen);
        }

        private void SetOpen(bool open)
        {
            // Letting go finishes the drawing, so a rune still counts when the player releases quickly.
            if (!open) drawDetector.FinishDrawing();

            isOpen = open;
            drawUI.SetActive(open);
            if (open) drawDetector.scoreToAccept = Mathf.Lerp(StrictScore, LenientScore, GameSettings.RuneLeniency);
            else drawDetector.ClearLines();

            TimeControl.SetSlowMotion(open);
            if (colorAdjustments != null)
            {
                colorAdjustments.active = open;
                colorAdjustments.saturation.value = open ? -50f : 0f;
            }
            BoardToggled?.Invoke(open);
        }

        private static void OnRecognize(RecognitionResult result)
        {
            var rune = result.gesture != null ? RuneDatabase.Instance.Find(result.gesture.id) : null;
            if (rune != null) RuneDrawn?.Invoke(rune);
            else DrawingFailed?.Invoke();
        }
    }
}
