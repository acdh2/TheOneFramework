using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Marks a ladder (or climbable vine, pipe…). Used by LadderClimber.
    ///
    /// Setup:
    ///  1. Put this on an empty GameObject at the FOOT of the ladder, where the player stands to climb.
    ///  2. Turn it so the blue arrow (forward) points AT the ladder.
    ///  3. Set Height to how high the player climbs (feet at the top = height).
    ///  4. Add a BoxCollider with "Is Trigger" ticked covering the area where the player can grab it.
    /// The yellow line in the Scene view shows the climbing path.
    /// </summary>
    public class Ladder : MonoBehaviour
    {
        public float height = 4f;
        public float climbSpeed = 2f;
        [Tooltip("Step off at the top onto a floor (otherwise the top is a dead end).")]
        public bool canExitAtTop = true;
        [Tooltip("How far forward the player steps off at the top.")]
        public float topExitDistance = 0.7f;

        public Vector3 Bottom => transform.position;
        public Vector3 Top => transform.position + Vector3.up * height;
        public Vector3 Forward
        {
            get
            {
                Vector3 f = transform.forward;
                f.y = 0f;
                return f.sqrMagnitude > 0.0001f ? f.normalized : Vector3.forward;
            }
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(Bottom, Top);
            Gizmos.DrawWireSphere(Bottom, 0.15f);
            Gizmos.DrawLine(Top, Top + Forward * topExitDistance);
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(Bottom + Vector3.up * 0.1f, Bottom + Vector3.up * 0.1f + Forward * 0.6f);
        }
    }
}
