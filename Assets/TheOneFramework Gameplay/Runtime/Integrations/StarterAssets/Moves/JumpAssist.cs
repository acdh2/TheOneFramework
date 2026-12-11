using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Better jumping for the Starter Assets character:
    ///  - Air jumps: jump again in the air (1 = double jump).
    ///  - Coyote time: you can still jump a moment after running off a ledge.
    ///  - Jump buffer: pressing jump just before landing jumps as soon as you land.
    ///  - Short hops: let go of jump early for a lower jump.
    ///  - Snappier falling: gravity is stronger on the way down.
    /// </summary>
    [DefaultExecutionOrder(-40)] // before the third person controller
    public class JumpAssist : StarterAssetsMove
    {
        [Header("Air jumps")]
        [Min(0)] public int extraAirJumps = 1;
        [Tooltip("Height of an air jump compared to a normal jump.")]
        public float airJumpHeight = 0.9f;

        [Header("Forgiveness (seconds)")]
        public float coyoteTime = 0.12f;
        public float jumpBufferTime = 0.15f;

        [Header("Feel")]
        public bool shortHops = true;
        [Tooltip("Extra gravity while rising with jump released.")]
        public float shortHopGravity = 2.5f;
        [Tooltip("Extra gravity while falling. 1 = the controller's normal gravity.")]
        public float fallGravity = 1.5f;

        [Header("Animation")]
        [Tooltip("Animator trigger for an air jump (e.g. a flip). Ignored if missing.")]
        public string airJumpTrigger = "DoubleJump";

        public UnityEvent onAirJump = new UnityEvent();

        int airJumpsLeft;
        float bufferedUntil = -1f;
        bool wasGrounded = true;
        bool risingFromJump;   // true after a real jump (not a jump pad), so short hops only cut jumps
        bool usedCoyote;
        bool jumpFlagAfterController; // was the controller's jump input still on at the end of last frame?

        float NormalJumpSpeed => Mathf.Sqrt(2f * bridge.JumpHeight * Mathf.Abs(bridge.Gravity));

        void Update()
        {
            if (!bridge.enabled || bridge.IsOverridden || !bridge.InputEnabled)
            {
                wasGrounded = bridge.IsGrounded;
                return;
            }

            float dt = Time.deltaTime;
            bool grounded = bridge.IsGrounded;
            float vv = bridge.VerticalVelocity;

            if (grounded)
            {
                airJumpsLeft = extraAirJumps;
                usedCoyote = false;
                risingFromJump = false;

                // Buffered press from just before landing: jump right away
                // (the controller itself would wait for its JumpTimeout first)
                if (Time.time <= bufferedUntil)
                {
                    bufferedUntil = -1f;
                    bridge.ConsumeJumpPress();
                    Jump(1f);
                }
            }
            else
            {
                // Just left the ground: was it a jump? (jump pads launch much faster)
                if (wasGrounded) risingFromJump = vv > 0.1f && vv <= NormalJumpSpeed * 1.15f;

                // The controller ignores jump presses in the air, so they're ours – but only NEW presses.
                // On the first frame in the air the controller's jump input is often still on from the
                // jump that just happened; counting that would use up the double jump at take-off.
                bool flag = bridge.ConsumeJumpPress();
                bool freshPress = (flag && !jumpFlagAfterController) || (bridge.InputEnabled && GameInput.JumpPressed);
                if (freshPress)
                {
                    bool inCoyote = !usedCoyote && !risingFromJump && vv <= 0f && bridge.TimeSinceGrounded <= coyoteTime;
                    if (inCoyote)
                    {
                        usedCoyote = true;
                        Jump(1f);
                    }
                    else if (airJumpsLeft > 0)
                    {
                        airJumpsLeft--;
                        Jump(airJumpHeight);
                        bridge.SetTrigger(airJumpTrigger);
                        onAirJump.Invoke();
                    }
                    else bufferedUntil = Time.time + jumpBufferTime;
                }

                vv = bridge.VerticalVelocity;
                float g = bridge.Gravity; // negative
                if (vv > 0f && shortHops && risingFromJump && !bridge.JumpHeld)
                    vv += g * (shortHopGravity - 1f) * dt;
                else if (vv < 0f)
                    vv += g * (fallGravity - 1f) * dt;
                bridge.VerticalVelocity = vv;

                if (vv <= 0f) risingFromJump = false;
            }

            wasGrounded = grounded;
        }

        void LateUpdate()
        {
            // after the third person controller ran this frame
            jumpFlagAfterController = bridge.enabled && bridge.JumpPressed;
        }

        void Jump(float heightMultiplier)
        {
            bridge.VerticalVelocity = Mathf.Sqrt(2f * bridge.JumpHeight * heightMultiplier * Mathf.Abs(bridge.Gravity));
            risingFromJump = true;
        }

        /// <summary>Give back air jumps (e.g. a pickup or bouncing off an enemy).</summary>
        public void RefillAirJumps() => airJumpsLeft = extraAirJumps;
    }
}
