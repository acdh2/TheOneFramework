using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Shows the player's health as a number, a bar and/or a row of hearts.
    /// Example format: "{0} / {1}"  →  "3 / 5".
    /// Leave Target empty to follow the player; set it to show any other Health (a boss, a door…).
    /// </summary>
    public class HealthUI : UIValueDisplay
    {
        [Header("Source")]
        [Tooltip("Empty = the player.")]
        public Health target;

        protected override bool ReadValue(out float current, out float max)
        {
            Health h = target ? target : Player;
            current = h ? h.Current : 0f;
            max = h ? h.maxHealth : 0f;
            return h != null;
        }
    }
}
