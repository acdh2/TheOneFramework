using UnityEngine;
using UnityEngine.UI;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// One marker above one guard or enemy: a "?" when it's suspicious or searching, a "!" when it's
    /// after the player, and a small health bar once it's hurt. Make it into a prefab and drag it into
    /// EnemyMarkersUI – one copy is made for every enemy.
    /// Design it however you like; all fields are optional.
    /// </summary>
    public class EnemyMarkerUI : MonoBehaviour
    {
        [Tooltip("Shown while a guard is suspicious or searching (e.g. a yellow \"?\").")]
        public GameObject suspiciousIcon;
        [Tooltip("Shown while a guard chases the player or an enemy fights them (e.g. a red \"!\").")]
        public GameObject alertIcon;

        [Header("Health bar")]
        public GameObject healthBar;
        [Tooltip("An Image with Image Type set to Filled.")]
        public Image healthFill;
        [Tooltip("Show the bar even when the enemy isn't hurt.")]
        public bool showHealthWhenFull = false;

        public Health Target { get; private set; }
        GuardAI guard;
        MeleeEnemy melee;
        RangedEnemy ranged;

        public void SetTarget(Health target)
        {
            Target = target;
            guard = target.GetComponent<GuardAI>();
            melee = target.GetComponent<MeleeEnemy>();
            ranged = target.GetComponent<RangedEnemy>();
        }

        /// <summary>Update the icons and bar. Returns false when there's nothing to show.</summary>
        public bool Refresh()
        {
            if (!Target) return false;

            bool alert = false, suspicious = false;
            if (guard)
            {
                alert = guard.CurrentState == GuardAI.State.Chase;
                suspicious = guard.CurrentState == GuardAI.State.Suspicious || guard.CurrentState == GuardAI.State.Investigate;
            }
            if (melee && melee.IsAggro) alert = true;
            if (ranged && ranged.IsAggro) alert = true;

            bool hurt = Target.Current < Target.maxHealth;
            bool bar = showHealthWhenFull || hurt;

            if (alertIcon) alertIcon.SetActive(alert);
            if (suspiciousIcon) suspiciousIcon.SetActive(suspicious && !alert);
            if (healthBar) healthBar.SetActive(bar);
            if (healthFill) healthFill.fillAmount = Target.maxHealth > 0 ? (float)Target.Current / Target.maxHealth : 0f;

            return alert || suspicious || (bar && (healthBar || healthFill));
        }
    }
}
