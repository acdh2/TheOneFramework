using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Shows a hint (through InteractionPromptUI) while the player is inside, e.g. "Hold forward on the
    /// jump pad" or "E: open the door". Needs a Collider with "Is Trigger" ticked.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class PromptZone : MonoBehaviour
    {
        [TextArea] public string prompt = "E: interact";
        [Tooltip("Wins over other hints when zones overlap.")]
        public int priority = 0;

        /// <summary>Zones the player is in right now.</summary>
        public static readonly List<PromptZone> Active = new List<PromptZone>();

        void OnTriggerEnter(Collider other)
        {
            if (IsPlayer(other) && !Active.Contains(this)) Active.Add(this);
        }

        void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other)) Active.Remove(this);
        }

        void OnDisable() => Active.Remove(this);

        static bool IsPlayer(Collider c)
        {
            var h = c.GetComponentInParent<Health>();
            return h && h.faction == Faction.Player;
        }

        void OnDrawGizmos()
        {
            var c = GetComponent<Collider>();
            if (!c) return;
            Gizmos.color = new Color(1f, 1f, 1f, 0.15f);
            Gizmos.DrawCube(c.bounds.center, c.bounds.size);
        }
    }
}
