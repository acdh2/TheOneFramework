using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Flashes when the player gets hurt – typically a full-screen red Image (or a red border sprite)
    /// on this object. Low Health keeps it softly pulsing when the player is almost dead.
    /// Untick "Raycast Target" on the Image so it doesn't block clicks.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class DamageFlashUI : UIItem
    {
        [Tooltip("How visible the flash is right after a hit (0–1).")]
        [Range(0f, 1f)] public float flashStrength = 0.6f;
        [Tooltip("Seconds for the flash to fade away.")]
        public float flashTime = 0.4f;

        [Header("Low health")]
        [Tooltip("Pulse while health is at or below this. 0 = off.")]
        public int lowHealth = 1;
        [Range(0f, 1f)] public float lowHealthStrength = 0.25f;
        public float pulseSpeed = 3f;

        CanvasGroup flashGroup;
        Health watched;
        float flash;

        void Awake()
        {
            flashGroup = GetComponent<CanvasGroup>();
            flashGroup.alpha = 0f;
            flashGroup.blocksRaycasts = false;
            flashGroup.interactable = false;
        }

        void OnDisable() => Watch(null);

        void Watch(Health h)
        {
            if (watched) watched.onDamaged.RemoveListener(OnDamaged);
            watched = h;
            if (watched) watched.onDamaged.AddListener(OnDamaged);
        }

        void OnDamaged() => flash = flashStrength;

        void Update()
        {
            var p = Player;
            if (p != watched) Watch(p);

            flash = Mathf.MoveTowards(flash, 0f, flashStrength / Mathf.Max(0.01f, flashTime) * Time.unscaledDeltaTime);
            float low = 0f;
            if (p && !p.IsDead && lowHealth > 0 && p.Current <= lowHealth)
                low = lowHealthStrength * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * pulseSpeed * Mathf.PI));
            flashGroup.alpha = Mathf.Max(flash, low);
        }
    }
}
