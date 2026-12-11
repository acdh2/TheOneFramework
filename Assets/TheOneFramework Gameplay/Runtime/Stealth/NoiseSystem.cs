using System;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// A "radio" for sounds that guards can hear. Anything can call
    ///     NoiseSystem.Emit(position, radius, gameObject);
    /// and every guard within 'radius' metres hears it (walls don't block sound – keep it simple).
    ///
    /// Footsteps (StealthPlayer), attacks (MeleeAttack) and thrown objects (NoiseMaker) all use this.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class NoiseSystem
    {
        /// <summary>Draw a circle in the Scene view for every noise. Great for testing.</summary>
        public static bool debugDraw = true;

        /// <summary>(position, radius, source)</summary>
        public static event Action<Vector3, float, GameObject> NoiseMade;

        public static void Emit(Vector3 position, float radius, GameObject source = null)
        {
            if (radius <= 0f) return;
            NoiseMade?.Invoke(position, radius, source);

            if (debugDraw)
            {
                const int segments = 24;
                Vector3 c = position + Vector3.up * 0.1f;
                for (int i = 0; i < segments; i++)
                {
                    float a = i * Mathf.PI * 2f / segments, b = (i + 1) * Mathf.PI * 2f / segments;
                    Debug.DrawLine(c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius,
                                   c + new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * radius,
                                   Color.yellow, 0.4f);
                }
            }
        }
    }
}
