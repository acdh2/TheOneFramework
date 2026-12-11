using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Shows how close the guards are to spotting the player (the highest awareness of all guards):
    /// 0 = nobody noticed you, 100 = spotted. Best as a bar or an eye icon that fills up;
    /// tick Color By Value to go from white to yellow to red. Hidden at 0 by default.
    /// </summary>
    public class DetectionMeterUI : UIValueDisplay
    {
        [Header("Source")]
        [Tooltip("Count security cameras (stationary guards) too.")]
        public bool includeCameras = true;

        void Reset() => hideWhenZero = true;

        protected override bool ReadValue(out float current, out float max)
        {
            float highest = 0f;
            bool anyGuard = false;
            foreach (var g in GuardAI.All)
            {
                if (!g || g.IsDead || (!includeCameras && g.stationary)) continue;
                anyGuard = true;
                highest = Mathf.Max(highest, g.Awareness);
            }
            current = highest * 100f;
            max = 100f;
            return anyGuard;
        }
    }
}
