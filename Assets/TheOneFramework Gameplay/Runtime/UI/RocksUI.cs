using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Shows how many rocks (or other throwables) the player's Thrower has left.
    /// {1} (the maximum) is the number the player started with; a bar empties as rocks are used.
    /// </summary>
    public class RocksUI : UIValueDisplay
    {
        float startAmmo = -1f;

        protected override bool ReadValue(out float current, out float max)
        {
            var thrower = OnPlayer<Thrower>();
            current = 0f; max = 0f;
            if (!thrower || !thrower.enabled) return false;

            current = thrower.ammo;                              // -1 = unlimited
            if (current > startAmmo) startAmmo = current;        // picked up more: new maximum
            max = Mathf.Max(0f, startAmmo);
            return true;
        }
    }
}
