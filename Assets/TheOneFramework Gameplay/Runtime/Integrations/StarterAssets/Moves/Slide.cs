using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Press crouch (Ctrl / C) while running to slide over the ground. You slide as long as you hold crouch
    /// and still have speed: faster downhill, slower uphill. The capsule is low, so you slide under bars.
    /// Jump during the slide to take its speed with you into the air.
    /// </summary>
    [DefaultExecutionOrder(-40)] // before the third person controller
    public class Slide : StarterAssetsMove
    {
        [Header("Slide")]
        [Tooltip("Extra speed on top of your running speed when the slide starts (metres per second).")]
        public float startBoost = 1.5f;
        [Tooltip("How quickly the slide slows down on flat ground (metres per second, every second).")]
        public float friction = 4f;
        [Tooltip("The slide stops below this speed.")]
        public float minSpeed = 2.5f;
        [Tooltip("The fastest you can slide, also downhill.")]
        public float maxSpeed = 12f;
        [Tooltip("How fast you can steer during the slide (degrees per second).")]
        public float steering = 90f;
        [Tooltip("You must be at least this much faster than walking to start a slide (1 = walking speed).")]
        public float minSpeedToStart = 1.2f;
        public float cooldown = 0.3f;

        [Header("Jump out of the slide")]
        [Tooltip("How long the extra speed of a slide jump lasts once you are back on the ground.")]
        public float carryFadeOnGround = 0.25f;

        [Header("Stealth")]
        [Tooltip("Noise radius of a slide for guards. 0 = silent.")]
        public float noise = 4f;

        [Header("Animation")]
        [Tooltip("Animator bool that is on during the slide. Ignored if missing.")]
        public string animatorBool = "Sliding";

        public UnityEvent onSlide = new UnityEvent();

        bool sliding;
        float speed;
        float verticalSpeed;
        float nextAllowed;
        Vector3 direction;
        Vector3 carry;      // extra speed after jumping out of a slide
        int blockedFrames;
        bool crouchWasHeld;
        float airTime;
        Vector3 lastPosition;

        public bool IsSliding => sliding;

        void Update()
        {
            float dt = Time.deltaTime;
            UpdateCarry(dt);

            bool crouchHeld = bridge.CrouchHeld;
            bool crouchPressed = crouchHeld && !crouchWasHeld;
            crouchWasHeld = crouchHeld;

            if (!sliding)
            {
                bool start = crouchPressed && CanStart && bridge.IsGrounded &&
                             bridge.SpeedRatio > minSpeedToStart && Time.time >= nextAllowed;
                if (start) StartSlide();
                if (!sliding) return;
            }

            if (!bridge.InputEnabled) { Finish(); return; }

            // Jump: take the speed of the slide into the air.
            if (bridge.ConsumeJumpPress() || GameInput.JumpPressed)
            {
                float normalSpeed = GameInput.SprintHeld ? bridge.RunSpeed : bridge.WalkSpeed;
                carry = direction * Mathf.Max(0f, speed - normalSpeed);
                Finish();
                bridge.VerticalVelocity = Mathf.Sqrt(2f * bridge.JumpHeight * Mathf.Abs(bridge.Gravity));
                return;
            }

            // Slid off an edge: fall and keep the speed.
            airTime = bridge.IsGrounded ? 0f : airTime + dt;
            if (airTime > 0.12f)
            {
                carry = direction * Mathf.Max(0f, speed - bridge.RunSpeed);
                Finish();
                return;
            }

            if (!crouchHeld || speed < minSpeed || blockedFrames > 3)
            {
                Finish();
                return;
            }

            // Steer a little.
            Vector3 wanted = Flat(bridge.MoveDirectionWorld);
            if (wanted.sqrMagnitude > 0.01f)
            {
                direction = Vector3.RotateTowards(direction, wanted.normalized, steering * Mathf.Deg2Rad * dt, 0f);
            }

            // Slow down, faster downhill and slower uphill.
            float slope = 0f;
            if (Cast(transform.position + Vector3.up * 0.3f, Vector3.down, out RaycastHit ground, 0.8f))
            {
                Vector3 downhill = Vector3.ProjectOnPlane(Vector3.down, ground.normal);
                slope = Vector3.Dot(direction, downhill) * Mathf.Abs(bridge.Gravity);
            }
            speed = Mathf.Clamp(speed + (slope - friction) * dt, 0f, maxSpeed);

            verticalSpeed = bridge.IsGrounded ? -2f : verticalSpeed + bridge.Gravity * dt;
            bridge.RotateDuringOverride(Quaternion.LookRotation(direction));
            bridge.MoveDuringOverride(direction * speed * dt + Vector3.up * verticalSpeed * dt);

            // Ran into a wall? (moved much less than the slide wanted last frame)
            Vector3 moved = transform.position - lastPosition;
            moved.y = 0f;
            blockedFrames = moved.magnitude < speed * dt * 0.3f ? blockedFrames + 1 : 0;
            lastPosition = transform.position;
        }

        void LateUpdate()
        {
            // The extra speed of a slide jump, on top of the normal movement.
            if (!sliding && carry.sqrMagnitude > 0.0001f && cc.enabled && !bridge.IsOverridden)
            {
                cc.Move(carry * Time.deltaTime);
            }
        }

        void UpdateCarry(float dt)
        {
            if (carry.sqrMagnitude < 0.0001f) return;
            if (bridge.IsOverridden && !sliding) { carry = Vector3.zero; return; } // a climb or roll took over
            if (bridge.IsGrounded && bridge.VerticalVelocity <= 0f)
            {
                carry = Vector3.MoveTowards(carry, Vector3.zero, carry.magnitude / Mathf.Max(0.05f, carryFadeOnGround) * dt);
            }
        }

        void StartSlide()
        {
            if (!BeginOverride()) return;

            direction = Flat(bridge.MoveDirectionWorld);
            if (direction.sqrMagnitude < 0.01f) direction = Flat(transform.forward);
            direction.Normalize();
            bridge.RotateDuringOverride(Quaternion.LookRotation(direction));

            Vector3 velocity = cc.velocity;
            velocity.y = 0f;
            speed = Mathf.Min(maxSpeed, Mathf.Max(velocity.magnitude, bridge.RunSpeed) + startBoost);
            verticalSpeed = -2f;
            blockedFrames = -1; // the first frame has not moved yet
            airTime = 0f;
            lastPosition = transform.position;
            carry = Vector3.zero;
            sliding = true;

            bridge.ForceLowCapsule = true;
            bridge.SetBool(animatorBool, true);
            NoiseSystem.Emit(transform.position, noise, gameObject);
            onSlide.Invoke();
        }

        void Finish()
        {
            float fall = verticalSpeed;
            CancelMove();
            EndOverride();
            bridge.VerticalVelocity = fall;
            nextAllowed = Time.time + cooldown;
        }

        public override void CancelMove()
        {
            if (sliding) bridge.ForceLowCapsule = false; // stays crouched if there's no room to stand
            bridge.SetBool(animatorBool, false);
            sliding = false;
        }

        protected override void OnDisable()
        {
            carry = Vector3.zero;
            base.OnDisable();
        }
    }
}
