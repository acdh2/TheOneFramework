using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Fires onAllDefeated once every Health in the list is dead (or destroyed).
    /// Use it for "kill all enemies to open the door", waves, boss fights, guard takedown goals...
    /// Leave the list empty and tick findAllEnemies to watch every Enemy-faction Health in the scene.
    /// </summary>
    public class GroupDefeatedEvent : MonoBehaviour
    {
        public List<Health> targets = new List<Health>();
        [Tooltip("Ignore the list and wait until no living Enemy is left in the scene.")]
        public bool findAllEnemies = false;

        public UnityEvent onAllDefeated = new UnityEvent();

        bool fired;

        void Update()
        {
            if (fired) return;

            if (findAllEnemies)
            {
                foreach (var h in Health.All)
                    if (h.faction == Faction.Enemy && !h.IsDead) return;
            }
            else
            {
                if (targets.Count == 0) return;
                foreach (var h in targets)
                    if (h != null && !h.IsDead) return;
            }

            fired = true;
            onAllDefeated.Invoke();
        }

        /// <summary>How many in the list are still standing (for UI).</summary>
        public int Remaining
        {
            get
            {
                int n = 0;
                foreach (var h in targets) if (h != null && !h.IsDead) n++;
                return n;
            }
        }
    }
}
