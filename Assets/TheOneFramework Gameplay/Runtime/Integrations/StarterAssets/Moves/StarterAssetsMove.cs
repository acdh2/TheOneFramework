using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Base class for extra moves on the Starter Assets character (JumpAssist, DodgeRoll, AirDash,
    /// LedgeClimb, LadderClimber). Each move is its own component: add the ones you want, remove the rest.
    ///
    /// Moves that take over movement (a roll, hanging on a ledge…) call BeginOverride() and EndOverride().
    /// Only one move can be in charge at a time, so e.g. you can't roll while hanging.
    ///
    /// Writing your own move? Copy DodgeRoll – it's the simplest one that takes over movement.
    /// Put [DefaultExecutionOrder(-40)] on your class so it runs before the third person controller.
    /// </summary>
    [RequireComponent(typeof(GameplayCharacter))]
    [NoAutoStaticsCleanup]
    public abstract class StarterAssetsMove : MonoBehaviour
    {
        protected GameplayCharacter bridge;
        protected Health health;
        protected CharacterController cc;

        /// <summary>True while this move controls the character.</summary>
        public bool IsActive => bridge && bridge.OverrideOwner == this;

        protected virtual void Awake()
        {
            bridge = GetComponent<GameplayCharacter>();
            health = GetComponent<Health>();
            cc = GetComponent<CharacterController>();
        }

        /// <summary>Can a new move start now? (alive, input on, nothing else in charge)</summary>
        protected bool CanStart => bridge.enabled && bridge.InputEnabled && !bridge.IsOverridden;

        protected bool BeginOverride() => bridge.TryBeginOverride(this);

        protected void EndOverride() => bridge.EndOverride(this);

        protected virtual void OnDisable()
        {
            if (IsActive) { CancelMove(); EndOverride(); }
        }

        /// <summary>Called when the move is interrupted (respawn, teleport, disabled). Reset your state here.</summary>
        public virtual void CancelMove() { }

        // ---------------- physics queries that ignore the character itself ----------------
        // (the character may be on any layer, even Default, so we can't just leave its layer out)

        static readonly RaycastHit[] hitBuffer = new RaycastHit[16];
        static readonly Collider[] overlapBuffer = new Collider[16];

        protected bool IsSelf(Collider c) => c && c.transform.IsChildOf(transform);

        /// <summary>Raycast that skips triggers and the character's own colliders.</summary>
        protected bool Cast(Vector3 origin, Vector3 direction, out RaycastHit hit, float distance)
        {
            hit = default;
            int n = Physics.RaycastNonAlloc(origin, direction, hitBuffer, distance, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                if (IsSelf(hitBuffer[i].collider) || hitBuffer[i].distance >= best) continue;
                best = hitBuffer[i].distance;
                hit = hitBuffer[i];
                found = true;
            }
            return found;
        }

        protected bool Cast(Vector3 origin, Vector3 direction, float distance) => Cast(origin, direction, out _, distance);

        /// <summary>Is anything (except triggers and the character) inside this capsule?</summary>
        protected bool Blocked(Vector3 bottom, Vector3 top, float radius)
        {
            int n = Physics.OverlapCapsuleNonAlloc(bottom, top, radius, overlapBuffer, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (!IsSelf(overlapBuffer[i])) return true;
            return false;
        }

        /// <summary>A collider we may stand on / grab: solid, not a loose physics object, not a character.</summary>
        protected static bool IsSolidWorld(Collider c)
        {
            if (!c || c.isTrigger) return false;
            var body = c.attachedRigidbody;
            if (body && !body.isKinematic) return false;
            if (c.GetComponentInParent<Health>()) return false;
            if (c.GetComponentInParent<CharacterController>()) return false;
            return true;
        }

        protected static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
    }
}
