using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Ledge grabbing and climbing for the Starter Assets character.
    ///
    ///  - Grab: jump or fall towards a wall with a flat top within reach (while steering towards it).
    ///  - Hang: steer left/right to shimmy along the ledge.
    ///  - Climb up: press Jump, or keep steering towards the wall.
    ///  - Let go: steer away from the wall, or press Crouch.
    ///  - Mantle: press Jump in front of a low wall (waist to head height) to climb straight onto it.
    ///
    /// Which ledges? With "Climbable Only" on (the default) only objects with a Climbable component –
    /// shown with a yellow strip along the edge – can be grabbed or mantled, so you decide where players can climb.
    /// Turn it off to grab any solid object with a flat top. Shimmying stops where the yellow ends.
    /// Ledges on MovingPlatforms work too: you move along with them.
    /// </summary>
    [DefaultExecutionOrder(-40)] // before the third person controller
    public class LedgeClimb : StarterAssetsMove
    {
        enum State { None, Hanging, Climbing }

        [Header("Which ledges")]
        [Tooltip("Only grab and mantle objects with a Climbable component (yellow). Off = any solid object with a flat top.")]
        public bool climbableOnly = true;

        [Header("Grabbing (heights above the feet, in metres)")]
        public float minGrabHeight = 1.0f;
        public float maxGrabHeight = 2.3f;
        [Tooltip("How far in front of the character a ledge can be grabbed.")]
        public float reach = 0.45f;
        [Tooltip("Only grab while steering towards the wall (so you don't grab by accident).")]
        public bool requireSteering = true;
        [Tooltip("Only grab when not rising faster than this (so you grab near the top of a jump).")]
        public float maxGrabRiseSpeed = 3f;

        [Header("Hanging")]
        [Tooltip("Distance from the ledge top down to the feet while hanging.")]
        public float hangDepth = 1.95f;
        public bool allowShimmy = true;
        public float shimmySpeed = 1.5f;
        [Tooltip("Seconds after letting go before you can grab again.")]
        public float regrabDelay = 0.4f;

        [Header("Climbing up")]
        public float climbDuration = 0.8f;
        [Tooltip("Mantle (climb straight onto) walls between these heights when pressing Jump. Max 0 = no mantling.")]
        public float minMantleHeight = 0.5f;
        public float maxMantleHeight = 1.6f;

        [Header("Animation (ignored if your Animator doesn't have them)")]
        public string hangingBool = "Hanging";
        public string climbTrigger = "Climb";
        [Tooltip("Animator trigger for climbing straight onto a low wall from the ground.")]
        public string mantleTrigger = "Vault";
        public string shimmyFloat = "Shimmy";

        [Header("Events")]
        public UnityEvent onGrab = new UnityEvent();
        public UnityEvent onClimbUp = new UnityEvent();
        public UnityEvent onLetGo = new UnityEvent();

        public bool IsHanging => state == State.Hanging;
        public bool IsClimbing => state == State.Climbing;

        struct Ledge
        {
            public Collider collider;
            public Vector3 edge;     // point on the top edge of the wall, in world space
            public Vector3 normal;  // flat direction out of the wall (towards the player)
        }

        State state;
        Transform anchor;           // the ledge's transform: we store positions relative to it so moving ledges work
        Vector3 localEdge, localNormal, localClimbEnd;
        Vector3 climbStart;
        Quaternion climbRotation;
        float timer;
        float nextGrabTime;

        // ================================================================== update

        void Update()
        {
            switch (state)
            {
                case State.None: LookForLedge(); break;
                case State.Hanging: UpdateHanging(); break;
                case State.Climbing: UpdateClimbing(); break;
            }
        }

        void LookForLedge()
        {
            if (!CanStart || Time.time < nextGrabTime) return;

            Vector3 forward = Flat(transform.forward).normalized;
            bool steeringIn = Vector3.Dot(bridge.MoveDirectionWorld, forward) > 0.3f;

            if (bridge.IsGrounded)
            {
                // Mantle onto a low wall when pressing jump
                if (maxMantleHeight > 0f && bridge.JumpPressed && steeringIn &&
                    FindLedge(minMantleHeight, maxMantleHeight, out Ledge low) && CanStandOnTop(low, out Vector3 end))
                {
                    bridge.ConsumeJumpPress();
                    StartClimb(low, end);
                }
                return;
            }

            if (bridge.VerticalVelocity > maxGrabRiseSpeed) return;
            if (requireSteering && !steeringIn) return;
            if (!FindLedge(minGrabHeight, maxGrabHeight, out Ledge ledge)) return;

            // Too low to hang (feet would go through the floor)? Climb straight up instead.
            Vector3 hangPos = HangPosition(ledge.edge, ledge.normal);
            bool floorInTheWay = Cast(hangPos + Vector3.up * (hangDepth * 0.5f), Vector3.down, hangDepth * 0.5f + 0.05f);
            if (floorInTheWay)
            {
                if (CanStandOnTop(ledge, out Vector3 end)) StartClimb(ledge, end);
                return;
            }

            StartHang(ledge);
        }

        void UpdateHanging()
        {
            if (!bridge.InputEnabled) { LetGo(false); return; }

            if (!anchor) { LetGo(false); return; }
            Vector3 edge = anchor.TransformPoint(localEdge);
            Vector3 normal = Flat(anchor.TransformDirection(localNormal)).normalized;
            Vector3 wallForward = -normal;
            Vector3 right = Vector3.Cross(Vector3.up, wallForward);

            Vector3 steer = bridge.MoveDirectionWorld;
            float toWall = Vector3.Dot(steer, wallForward);
            float side = allowShimmy ? Vector3.Dot(steer, right) : 0f;
            timer += Time.deltaTime;

            // Climb up / let go
            if (bridge.ConsumeJumpPress() || (toWall > 0.6f && timer > 0.3f))
            {
                var ledge = new Ledge { collider = null, edge = edge, normal = normal };
                if (CanStandOnTop(ledge, out Vector3 end)) { StartClimb(ledge, end); return; }
            }
            if (GameInput.CrouchHeld || toWall < -0.6f) { LetGo(true); return; }

            // Shimmy along the ledge, as long as it continues
            if (Mathf.Abs(side) > 0.25f)
            {
                Vector3 candidate = edge + right * Mathf.Sign(side) * shimmySpeed * Time.deltaTime;
                if (CheckEdgeAt(candidate, normal, out Ledge moved))
                {
                    SetAnchor(moved);
                    edge = moved.edge;
                    normal = moved.normal;
                }
                else side = 0f;
            }
            bridge.SetFloat(shimmyFloat, Mathf.Abs(side) > 0.25f ? Mathf.Sign(side) : 0f);

            // Stick to the hang position
            Vector3 target = HangPosition(edge, normal);
            Vector3 pos = transform.position;
            bridge.MoveDuringOverride(Vector3.MoveTowards(pos, target, 8f * Time.deltaTime + shimmySpeed * Time.deltaTime) - pos);
            bridge.RotateDuringOverride(Quaternion.LookRotation(-normal));
        }

        void UpdateClimbing()
        {
            if (!anchor) { FinishClimb(); return; }

            timer += Time.deltaTime;
            float n = Mathf.Clamp01(timer / Mathf.Max(0.1f, climbDuration));
            Vector3 end = anchor.TransformPoint(localClimbEnd);

            // First go up along the wall, then step forward onto the top
            const float upPart = 0.6f;
            Vector3 p;
            if (n < upPart)
            {
                float t = Mathf.SmoothStep(0f, 1f, n / upPart);
                p = new Vector3(climbStart.x, Mathf.Lerp(climbStart.y, end.y, t), climbStart.z);
            }
            else
            {
                float t = Mathf.SmoothStep(0f, 1f, (n - upPart) / (1f - upPart));
                Vector3 top = new Vector3(climbStart.x, end.y, climbStart.z);
                p = Vector3.Lerp(top, end, t);
            }
            bridge.MoveDuringOverride(p - transform.position);
            bridge.RotateDuringOverride(climbRotation);

            if (n >= 1f) FinishClimb();
        }

        // ================================================================== state changes

        void StartHang(Ledge ledge)
        {
            if (!BeginOverride()) return;
            SetAnchor(ledge);
            state = State.Hanging;
            timer = 0f;
            bridge.RotateDuringOverride(Quaternion.LookRotation(-ledge.normal));
            bridge.SetBool(hangingBool, true);
            onGrab.Invoke();
        }

        void StartClimb(Ledge ledge, Vector3 end)
        {
            if (!IsActive && !BeginOverride()) return;
            if (ledge.collider) SetAnchor(ledge);
            if (!anchor) { EndOverride(); return; }

            localClimbEnd = anchor.InverseTransformPoint(end);
            climbStart = transform.position;
            climbRotation = Quaternion.LookRotation(-ledge.normal);
            bridge.RotateDuringOverride(climbRotation);
            state = State.Climbing;
            timer = 0f;
            bridge.ForceLowCapsule = true;           // squeeze over the edge; stands up after if there's room
            bool fromGround = bridge.IsGrounded;
            bridge.SetBool(hangingBool, false);
            bridge.SetFloat(shimmyFloat, 0f);
            bridge.SetTrigger(fromGround ? mantleTrigger : climbTrigger);
        }

        void FinishClimb()
        {
            CancelMove();
            EndOverride();
            bridge.VerticalVelocity = -2f;
            onClimbUp.Invoke();
        }

        void LetGo(bool pushAway)
        {
            Vector3 normal = anchor ? Flat(anchor.TransformDirection(localNormal)).normalized : -transform.forward;
            CancelMove();
            EndOverride();
            bridge.VerticalVelocity = 0f;
            if (pushAway) bridge.AddImpulse(normal * 2f);
            nextGrabTime = Time.time + regrabDelay;
            onLetGo.Invoke();
        }

        public override void CancelMove()
        {
            if (state == State.Climbing) bridge.ForceLowCapsule = false;
            state = State.None;
            anchor = null;
            bridge.SetBool(hangingBool, false);
            bridge.SetFloat(shimmyFloat, 0f);
        }

        void SetAnchor(Ledge ledge)
        {
            anchor = ledge.collider.transform;
            localEdge = anchor.InverseTransformPoint(ledge.edge);
            localNormal = anchor.InverseTransformDirection(ledge.normal);
        }

        // ================================================================== geometry

        Vector3 HangPosition(Vector3 edge, Vector3 normal)
        {
            return edge + normal * (cc.radius + 0.05f) - Vector3.up * hangDepth;
        }

        /// <summary>Find a wall in front with a flat top between minH and maxH above the feet.</summary>
        bool FindLedge(float minH, float maxH, out Ledge ledge)
        {
            ledge = default;
            Vector3 feet = transform.position;
            Vector3 forward = Flat(transform.forward).normalized;
            float range = cc.radius + reach;

            // 1. Wall: forward rays at several heights; keep the highest hit
            bool foundWall = false;
            RaycastHit wall = default;
            for (float h = minH - 0.15f; h <= maxH; h += 0.15f)
            {
                if (Cast(feet + Vector3.up * h, forward, out RaycastHit hit, range) &&
                    Mathf.Abs(hit.normal.y) < 0.3f && IsSolidWorld(hit.collider))
                {
                    wall = hit;
                    foundWall = true;
                }
            }
            if (!foundWall) return false;

            Vector3 normal = Flat(wall.normal).normalized;
            if (Vector3.Dot(normal, -forward) < 0.5f) return false; // wall must face us

            // 2. Top: a ray down just behind the wall face
            return CheckEdgeAt(new Vector3(wall.point.x, feet.y + maxH, wall.point.z), normal, out ledge, feet.y + minH, feet.y + maxH);
        }

        /// <summary>Is there a ledge edge near 'point' (only x/z matter) with this wall normal? Used for grabbing and shimmying.</summary>
        bool CheckEdgeAt(Vector3 point, Vector3 normal, out Ledge ledge, float minY = float.NegativeInfinity, float maxY = float.PositiveInfinity)
        {
            ledge = default;
            bool shimmyCheck = float.IsInfinity(minY);
            if (shimmyCheck) { minY = point.y - 0.3f; maxY = point.y + 0.3f; }

            // Top surface just inside the wall
            Vector3 topStart = new Vector3(point.x, maxY + 0.3f, point.z) - normal * 0.1f;
            if (!Cast(topStart, Vector3.down, out RaycastHit top, (maxY + 0.3f) - (minY - 0.05f)))
                return false;
            if (top.normal.y < 0.7f || top.point.y < minY || top.point.y > maxY || !IsSolidWorld(top.collider)) return false;

            // Wall face just below the top
            Vector3 wallStart = new Vector3(point.x, top.point.y - 0.15f, point.z) + normal * (cc.radius + reach);
            if (!Cast(wallStart, -normal, out RaycastHit wall, cc.radius + reach + 0.3f))
                return false;
            if (Vector3.Dot(Flat(wall.normal).normalized, normal) < 0.7f || !IsSolidWorld(wall.collider)) return false;
            if (climbableOnly && !Climbable.IsClimbable(wall.collider, normal) && !Climbable.IsClimbable(top.collider, normal)) return false;

            // Nothing directly above the edge (otherwise it's a wall, not a ledge)
            Vector3 aboveStart = new Vector3(wall.point.x, top.point.y + 0.15f, wall.point.z) + normal * 0.4f;
            if (Cast(aboveStart, -normal, 0.6f)) return false;

            ledge.collider = wall.collider;
            ledge.edge = new Vector3(wall.point.x, top.point.y, wall.point.z);
            ledge.normal = Flat(wall.normal).normalized;
            return true;
        }

        /// <summary>Is there room to stand (or at least crouch) on top of the ledge?</summary>
        bool CanStandOnTop(Ledge ledge, out Vector3 standPoint)
        {
            standPoint = ledge.edge - ledge.normal * (cc.radius + 0.2f) + Vector3.up * 0.05f;
            float r = cc.radius * 0.95f;
            float crouchHeight = bridge.crouchHeight;
            Vector3 bottom = standPoint + Vector3.up * (r + 0.02f);
            Vector3 topCrouch = standPoint + Vector3.up * Mathf.Max(r + 0.03f, crouchHeight - r);
            return !Blocked(bottom, topCrouch, r);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.2f, 0.8f, 1f);
            Vector3 feet = transform.position;
            Vector3 f = Flat(transform.forward).normalized * (0.3f + reach);
            Gizmos.DrawLine(feet + Vector3.up * minGrabHeight, feet + Vector3.up * minGrabHeight + f);
            Gizmos.DrawLine(feet + Vector3.up * maxGrabHeight, feet + Vector3.up * maxGrabHeight + f);
        }
    }
}
