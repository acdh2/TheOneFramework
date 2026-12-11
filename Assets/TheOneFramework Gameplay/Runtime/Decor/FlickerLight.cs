using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>Makes a light flicker like a torch, a fire or a candle.</summary>
    [RequireComponent(typeof(Light))]
    public class FlickerLight : MonoBehaviour
    {
        [Range(0f, 1f)] public float amount = 0.25f;
        public float speed = 8f;

        Light lamp;
        float baseIntensity, seed;

        void Awake()
        {
            lamp = GetComponent<Light>();
            baseIntensity = lamp.intensity;
            seed = Random.value * 10f;
        }

        void Update()
        {
            float n = Mathf.PerlinNoise(seed, Time.time * speed) - 0.5f;
            lamp.intensity = baseIntensity * (1f + n * 2f * amount);
        }
    }
}
