using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Shows how many enemies are left: those in a GroupDefeatedEvent (e.g. the arena), or – with Group
    /// empty – every enemy in the scene. {1} is how many there were. On Empty fires when the last one falls.
    /// </summary>
    public class EnemiesRemainingUI : UIValueDisplay
    {
        [Header("Source")]
        [Tooltip("Empty = all enemies in the scene.")]
        public GroupDefeatedEvent group;
        float most;

        protected override bool ReadValue(out float current, out float max)
        {
            if (group) current = group.Remaining;
            else
            {
                current = 0f;
                foreach (var h in Health.All)
                    if (h.faction == Faction.Enemy && !h.IsDead) current++;
            }
            most = Mathf.Max(most, current);
            max = most;
            return group != null || most > 0f;
        }
    }
}
