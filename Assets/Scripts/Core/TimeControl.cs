using System.Collections.Generic;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>
    /// The only code that writes Time.timeScale. Pausing and drawing slow-motion can overlap safely:
    /// pause always wins, and slow-motion comes back when the pause ends.
    /// </summary>
    public static class TimeControl
    {
        private const float SlowMotionScale = 0.3f;

        private static readonly HashSet<object> pauseRequests = new();
        private static bool slowMotion;

        public static bool IsPaused => pauseRequests.Count > 0;

        public static void SetPaused(object owner, bool paused)
        {
            if (paused) pauseRequests.Add(owner);
            else pauseRequests.Remove(owner);
            Apply();
        }

        public static void SetSlowMotion(bool active)
        {
            slowMotion = active;
            Apply();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset()
        {
            pauseRequests.Clear();
            slowMotion = false;
            Apply();
        }

        private static void Apply()
        {
            Time.timeScale = IsPaused ? 0f : slowMotion ? SlowMotionScale : 1f;
            AudioListener.pause = IsPaused;
        }
    }
}
