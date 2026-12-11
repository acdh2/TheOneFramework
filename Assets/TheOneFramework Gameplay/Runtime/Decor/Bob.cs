using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>Floats up and down and drifts a little (a will-o'-wisp, a ghost, a floating pickup).</summary>
    public class Bob : MonoBehaviour
    {
        public float height = 0.3f;
        [Tooltip("How far it drifts sideways. 0 = only up and down.")]
        public float wander = 1f;
        public float speed = 1f;

        Vector3 start;
        float seed;

        void Start()
        {
            start = transform.position;
            seed = Random.value * 100f;
        }

        void Update()
        {
            float t = Time.time * speed + seed;
            transform.position = start + new Vector3(Mathf.Sin(t * 0.7f) * wander, Mathf.Sin(t * 1.3f) * height, Mathf.Cos(t * 0.5f) * wander);
        }
    }
}
