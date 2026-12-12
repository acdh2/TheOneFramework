using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Press the gamepad right shoulder to roll in the direction you're steering (or forward).
    /// (On the keyboard, crouch while running slides instead: see Slide.) You can't be hurt during the first part of the roll, and the capsule is low,
    /// so you can roll under gaps. Works with AirDash: the same button dashes in the air.
    /// </summary>
    [DefaultExecutionOrder(-40)] // before the third person controller
    public class DodgeRoll : StarterAssetsMove
    {
        [Header("Roll")]
        public float distance = 4f;
        public float duration = 0.55f;
        [Tooltip("How the roll speed changes over time (0 → 1). Default: fast start, slow end.")]
        public AnimationCurve progress = new AnimationCurve(new Keyframe(0f, 0f, 2f, 2f), new Keyframe(1f, 1f, 0f, 0f));
        public float cooldown = 0.35f;

        [Header("Safety")]
        [Tooltip("Seconds of invulnerability at the start of the roll ('i-frames').")]
        public float invulnerableTime = 0.35f;
        [Tooltip("Use the crouch capsule while rolling, so you fit under low gaps.")]
        public bool lowCapsule = true;

        [Header("Stealth")]
        [Tooltip("Noise radius of a roll for guards. 0 = silent.")]
        public float noise = 3f;

        [Header("Animation")]
        [Tooltip("Animator trigger played when the roll starts. Ignored if missing.")]
        public string animatorTrigger = "Roll";

        public UnityEvent onRoll = new UnityEvent();

        bool rolling;
        float timer;
        float lastProgress;
        float verticalSpeed;
        float nextAllowed;
        Vector3 direction;

        public bool IsRolling => rolling;

        void Update()
        {
            if (!rolling)
            {
                if (GameInput.DodgePressed && CanStart && bridge.IsGrounded && Time.time >= nextAllowed) StartRoll();
                if (!rolling) return;
            }

            if (!bridge.InputEnabled) { Finish(); return; }

            float dt = Time.deltaTime;
            timer += dt;
            bridge.RotateDuringOverride(Quaternion.LookRotation(direction));
            float n = Mathf.Clamp01(timer / Mathf.Max(0.05f, duration));
            float p = progress.Evaluate(n);

            verticalSpeed = bridge.IsGrounded ? -2f : verticalSpeed + bridge.Gravity * dt;
            bridge.MoveDuringOverride(direction * distance * (p - lastProgress) + Vector3.up * verticalSpeed * dt);
            lastProgress = p;

            if (n >= 1f) Finish();
        }

        void StartRoll()
        {
            if (!BeginOverride()) return;

            direction = Flat(bridge.MoveDirectionWorld);
            if (direction.sqrMagnitude < 0.01f) direction = Flat(transform.forward);
            direction.Normalize();
            bridge.RotateDuringOverride(Quaternion.LookRotation(direction));

            rolling = true;
            timer = 0f;
            lastProgress = 0f;
            verticalSpeed = -2f;

            if (health) health.MakeInvulnerable(invulnerableTime);
            if (lowCapsule) bridge.ForceLowCapsule = true;
            bridge.SetTrigger(animatorTrigger);
            NoiseSystem.Emit(transform.position, noise, gameObject);
            onRoll.Invoke();
        }

        void Finish()
        {
            CancelMove();
            EndOverride();
            bridge.VerticalVelocity = verticalSpeed;
            nextAllowed = Time.time + cooldown;
        }

        public override void CancelMove()
        {
            if (rolling && lowCapsule) bridge.ForceLowCapsule = false; // stays crouched if there's no room to stand
            rolling = false;
        }
    }
}
