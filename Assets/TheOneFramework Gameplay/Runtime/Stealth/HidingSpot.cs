using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Tall grass, a locker, a dark corner: while the player is inside, guards can't see them
    /// (unless the guard is already chasing and very close).
    /// Needs a Collider with "Is Trigger" ticked.
    /// </summary>
    public class HidingSpot : MonoBehaviour
    {
        [Tooltip("Only hidden while crouching (good for bushes/grass).")]
        public bool requireCrouch = true;

        void OnTriggerEnter(Collider other)
        {
            var p = other.GetComponentInParent<StealthPlayer>();
            if (p) p.EnterHidingSpot(this);
        }

        void OnTriggerExit(Collider other)
        {
            var p = other.GetComponentInParent<StealthPlayer>();
            if (p) p.ExitHidingSpot(this);
        }

        void OnDrawGizmos()
        {
            var c = GetComponent<Collider>();
            if (!c) return;
            Gizmos.color = new Color(0.2f, 0.8f, 0.3f, 0.25f);
            Gizmos.DrawCube(c.bounds.center, c.bounds.size);
        }
    }
}
