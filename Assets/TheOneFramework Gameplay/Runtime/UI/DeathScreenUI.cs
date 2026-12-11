using TMPro;
using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Shown while the player is dead: "You died", with an optional countdown until the respawn.
    /// Works with PlayerRespawn and with ExternalRespawnBridge (your own respawn script) – it hides
    /// itself as soon as the player has health again.
    /// </summary>
    public class DeathScreenUI : UIItem
    {
        [Tooltip("Optional countdown text. {0} = seconds left.")]
        public TMP_Text countdownText;
        public string countdownFormat = "Respawning in {0}";
        [Tooltip("Seconds to wait before showing the screen (e.g. let a death animation play).")]
        public float showDelay = 0f;

        float diedAt = -1f;

        void Start() => SetShown(false, true);

        void Update()
        {
            var p = Player;
            bool dead = p && p.IsDead;
            if (dead && diedAt < 0f) diedAt = Time.time;
            if (!dead) diedAt = -1f;

            SetShown(dead && Time.time - diedAt >= showDelay);

            if (dead && countdownText)
            {
                float left = Mathf.Max(0f, RespawnDelay(p) - (Time.time - diedAt));
                countdownText.text = string.Format(countdownFormat, Mathf.CeilToInt(left));
            }
        }

        static float RespawnDelay(Health p)
        {
            var respawn = p.GetComponent<PlayerRespawn>();
            return respawn ? respawn.respawnDelay : 0f;
        }
    }
}
