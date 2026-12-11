using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Wall running: jump next to a wall with a WallRunSurface and keep moving forward to run along it.
    /// Press Jump while wall running to jump off (a wall jump), away from the wall.
    /// You can only run along walls that have a WallRunSurface component (blue), so the level designer decides where.
    /// </summary>
    [DefaultExecutionOrder(-40)] // before the third person controller
    public class WallRun : StarterAssetsMove
    {
        [Header("Wall run")]
        [Tooltip("Speed along the wall.")]
        public float speed = 7f;
        [Tooltip("Longest wall run, in seconds.")]
        public float maxDuration = 1.6f;
        [Tooltip("Upward speed when the wall run starts. It slowly turns into falling.")]
        public float startUpSpeed = 2.5f;
        [Tooltip("Gravity while wall running (normal falling is about -15).")]
        public float gravity = -4f;
        [Tooltip("How far a wall may be from the middle of the player to start running along it.")]
        public float reach = 0.9f;
        [Tooltip("Off = you can wall run along any solid wall, not only walls with a WallRunSurface.")]
        public bool wallRunSurfaceOnly = true;

        [Header("Wall jump")]
        public float jumpHeight = 1.6f;
        [Tooltip("How hard a wall jump pushes you away from the wall.")]
        public float jumpPush = 6f;

        [Header("Stealth")]
        [Tooltip("Noise radius of wall running for guards. 0 = silent.")]
        public float noise = 6f;

        [Header("Animation")]
        public string runningBool = "WallRunning";
        [Tooltip("Animator float: -1 when the wall is on your left, 1 when it is on your right.")]
        public string sideFloat = "WallSide";
        public string wallJumpTrigger = "WallJump";

        public UnityEvent onWallRun = new UnityEvent();
        public UnityEvent onWallJump = new UnityEvent();

        public bool IsWallRunning => running;

        private bool running;
        private float timer;
        private float upSpeed;
        private float side;
        private Vector3 wallNormal;
        private Vector3 runDirection;
        private Collider lastWall;
        private float lastWallTime;
        private Collider wall;

        private void Update()
        {
            if (!running)
            {
                if (CanStart && !bridge.IsGrounded && bridge.MoveInput.y > 0.3f && FindWall(out RaycastHit hit, out float wallSide))
                {
                    // Don't grab the same wall again right after leaving it.
                    if (hit.collider != lastWall || Time.time - lastWallTime > 0.6f)
                    {
                        StartRun(hit, wallSide);
                    }
                }
                if (!running) return;
            }

            if (!bridge.InputEnabled || bridge.IsGrounded) { Finish(false); return; }

            if (bridge.ConsumeJumpPress() || GameInput.JumpPressed) { Finish(true); return; }

            // Still next to the wall, and still pushing forward?
            if (bridge.MoveInput.y < 0.1f || !StillOnWall()) { Finish(false); return; }

            float dt = Time.deltaTime;
            timer += dt;
            upSpeed += gravity * dt;
            Vector3 stick = -wallNormal * 0.5f; // keep touching the wall
            bridge.MoveDuringOverride((runDirection * speed + Vector3.up * upSpeed + stick) * dt);
            bridge.RotateDuringOverride(Quaternion.LookRotation(runDirection));
            if (timer >= maxDuration) Finish(false);
        }

        private bool FindWall(out RaycastHit hit, out float wallSide)
        {
            Vector3 center = bridge.CenterPosition;
            Vector3 right = Flat(transform.right).normalized;
            if (CheckWall(center, right, out hit)) { wallSide = 1f; return true; }
            if (CheckWall(center, -right, out hit)) { wallSide = -1f; return true; }
            wallSide = 0f;
            return false;
        }

        private bool CheckWall(Vector3 center, Vector3 direction, out RaycastHit hit)
        {
            if (!Cast(center, direction, out hit, reach)) return false;
            if (!IsSolidWorld(hit.collider)) return false;
            if (Mathf.Abs(hit.normal.y) > 0.3f) return false; // not a wall, but a floor or a slope
            if (wallRunSurfaceOnly)
            {
                WallRunSurface surface = hit.collider.GetComponentInParent<WallRunSurface>();
                if (surface == null || !surface.isActiveAndEnabled) return false;
            }
            return true;
        }

        private bool StillOnWall()
        {
            return Cast(bridge.CenterPosition, -wallNormal, out RaycastHit hit, reach + 0.3f) && hit.collider == wall;
        }

        private void StartRun(RaycastHit hit, float wallSide)
        {
            if (!BeginOverride()) return;
            running = true;
            timer = 0f;
            wall = hit.collider;
            side = wallSide;
            wallNormal = Flat(hit.normal).normalized;
            // Run along the wall, in the direction the player is facing.
            runDirection = Vector3.ProjectOnPlane(Flat(transform.forward), wallNormal).normalized;
            if (runDirection.sqrMagnitude < 0.01f) runDirection = Vector3.Cross(Vector3.up, wallNormal) * side;
            upSpeed = Mathf.Max(startUpSpeed, bridge.VerticalVelocity);
            // Touching a wall gives the double jump back, so wall runs and jumps can be chained.
            JumpAssist jumpAssist = GetComponent<JumpAssist>();
            if (jumpAssist && jumpAssist.enabled) jumpAssist.RefillAirJumps();
            bridge.SetBool(runningBool, true);
            bridge.SetFloat(sideFloat, side);
            NoiseSystem.Emit(transform.position, noise, gameObject);
            onWallRun.Invoke();
        }

        private void Finish(bool jump)
        {
            CancelMove();
            EndOverride();
            lastWall = wall;
            lastWallTime = Time.time;
            if (jump)
            {
                bridge.SetTrigger(wallJumpTrigger);
                bridge.VerticalVelocity = Mathf.Sqrt(2f * jumpHeight * Mathf.Abs(bridge.Gravity));
                bridge.AddImpulse(wallNormal * jumpPush + runDirection * speed * 0.5f);
                onWallJump.Invoke();
            }
            else
            {
                bridge.VerticalVelocity = Mathf.Min(upSpeed, 0f);
            }
        }

        public override void CancelMove()
        {
            if (running) bridge.SetBool(runningBool, false);
            running = false;
        }
    }
}
