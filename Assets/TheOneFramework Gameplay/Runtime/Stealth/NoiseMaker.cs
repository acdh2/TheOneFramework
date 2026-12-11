using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Makes a noise guards can hear when this object hits something hard enough.
    /// Put it on a Rigidbody: a thrown rock, a bottle, a crate the player knocks over.
    /// You can also call MakeNoise() from any UnityEvent (an alarm bell, a radio, a button).
    /// </summary>
    public class NoiseMaker : MonoBehaviour
    {
        public float noiseRadius = 8f;
        [Tooltip("Minimum impact speed to make a noise.")]
        public float minImpactSpeed = 2f;
        [Tooltip("Only make noise on the first impact (then go quiet).")]
        public bool onlyOnce = true;
        [Tooltip("Destroy this object this many seconds after its first noise. 0 = never.")]
        public float destroyAfter = 0f;

        public UnityEvent onNoise = new UnityEvent();

        bool used;

        void OnCollisionEnter(Collision collision)
        {
            if (used && onlyOnce) return;
            if (collision.relativeVelocity.magnitude < minImpactSpeed) return;
            MakeNoise();
        }

        public void MakeNoise()
        {
            bool first = !used;
            used = true;
            NoiseSystem.Emit(transform.position, noiseRadius, gameObject);
            onNoise.Invoke();
            if (first && destroyAfter > 0f) Destroy(gameObject, destroyAfter);
        }
    }
}
