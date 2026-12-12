using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Press crouch (Ctrl / C) or the gamepad right shoulder in the air to dash a short distance in the
    /// direction you're steering (or forward). No gravity during the dash. Recharges when you land.
    /// Great for crossing gaps that are just too wide to jump.
    /// </summary>
    [DefaultExecutionOrder(-40)] // before the third person controller
    public class AirDash : StarterAssetsMove
    {
        public float distance = 4f;
        public float duration = 0.2f;
        [Tooltip("Dashes allowed before landing again.")]
        [Min(1)] public int dashesPerJump = 1;
        [Tooltip("Also dash on the ground (only if there's no DodgeRoll on the character).")]
        public bool alsoOnGround = false;
        [Tooltip("Upward speed after the dash ends (0 = start falling).")]
        public float endVerticalSpeed = 0f;

        [Header("Animation")]
        [Tooltip("Animator trigger played when the dash starts. Ignored if missing.")]
        public string animatorTrigger = "Dash";

        public UnityEvent onDash = new UnityEvent();

        int dashesLeft;
        bool dashing;
        float timer;
        Vector3 direction;
        DodgeRoll roll;

        protected override void Awake()
        {
            base.Awake();
            roll = GetComponent<DodgeRoll>();
        }

        void Update()
        {
            bool grounded = bridge.IsGrounded;
            if (grounded && !dashing) dashesLeft = dashesPerJump;

            if (!dashing)
            {
                bool groundAllowed = alsoOnGround && !(roll && roll.enabled);
                if ((GameInput.DodgePressed || (GameInput.CrouchPressed && !grounded)) && CanStart && dashesLeft > 0 && (!grounded || groundAllowed)) StartDash();
                if (!dashing) return;
            }

            if (!bridge.InputEnabled) { Finish(); return; }

            float dt = Time.deltaTime;
            timer += dt;
            bridge.RotateDuringOverride(Quaternion.LookRotation(direction));
            bridge.MoveDuringOverride(direction * (distance / Mathf.Max(0.05f, duration)) * dt);
            if (timer >= duration) Finish();
        }

        void StartDash()
        {
            if (!BeginOverride()) return;
            direction = Flat(bridge.MoveDirectionWorld);
            if (direction.sqrMagnitude < 0.01f) direction = Flat(transform.forward);
            direction.Normalize();
            bridge.RotateDuringOverride(Quaternion.LookRotation(direction));

            dashing = true;
            timer = 0f;
            dashesLeft--;
            bridge.SetTrigger(animatorTrigger);
            onDash.Invoke();
        }

        void Finish()
        {
            CancelMove();
            EndOverride();
            bridge.VerticalVelocity = endVerticalSpeed;
        }

        public override void CancelMove() => dashing = false;

        /// <summary>Give back dashes (e.g. touching a crystal mid-air).</summary>
        public void RefillDashes() => dashesLeft = dashesPerJump;
    }
}
