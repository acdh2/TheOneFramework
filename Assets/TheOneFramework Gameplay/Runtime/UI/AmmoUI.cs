using TMPro;
using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Shows the ammo of the player's Shooter. The main Text/Bar/Icons show the magazine
    /// ({0} = in the magazine, {1} = magazine size), Reserve Text shows the spare ammo,
    /// and Reloading is switched on while reloading. Hidden when the player has no Shooter.
    /// Tip: icons work well for a few bullets – e.g. 6 bullet icons for a revolver.
    /// </summary>
    public class AmmoUI : UIValueDisplay
    {
        [Header("Ammo")]
        [Tooltip("Spare ammo. {0} = reserve.")]
        public TMP_Text reserveText;
        public string reserveFormat = "{0}";
        [Tooltip("Switched on while reloading (e.g. a \"Reloading…\" text).")]
        public GameObject reloading;

        protected override bool ReadValue(out float current, out float max)
        {
            var shooter = OnPlayer<Shooter>();
            current = 0f; max = 0f;
            bool active = shooter && shooter.enabled && shooter.readPlayerInput;
            if (reloading) reloading.SetActive(active && shooter.IsReloading);
            if (!active) return false;

            if (shooter.magazineSize > 0)
            {
                current = shooter.AmmoInMagazine;
                max = shooter.magazineSize;
            }
            else current = shooter.ReserveAmmo; // no magazine: everything comes from the reserve

            if (reserveText)
                reserveText.text = string.Format(reserveFormat, shooter.ReserveAmmo < 0 ? unlimitedText : shooter.ReserveAmmo.ToString());
            return true;
        }
    }
}
