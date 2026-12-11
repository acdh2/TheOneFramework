using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// When the player walks in, the objective changes (shown by ObjectiveUI).
    /// Needs a Collider with "Is Trigger" ticked. Place one at the entrance of every part of your level.
    /// </summary>
    public class ObjectiveZone : MonoBehaviour
    {
        [TextArea] public string objective = "Reach the exit";
        [Tooltip("Only the first time the player enters.")]
        public bool onlyOnce = true;

        bool used;

        void OnTriggerEnter(Collider other)
        {
            if (used && onlyOnce) return;
            var h = other.GetComponentInParent<Health>();
            if (!h || h.faction != Faction.Player) return;
            used = true;
            ObjectiveUI.SetObjective(objective);
        }

        void OnDrawGizmos()
        {
            var c = GetComponent<Collider>();
            if (!c) return;
            Gizmos.color = new Color(0.3f, 0.6f, 1f, 0.2f);
            Gizmos.DrawCube(c.bounds.center, c.bounds.size);
        }
    }
}
