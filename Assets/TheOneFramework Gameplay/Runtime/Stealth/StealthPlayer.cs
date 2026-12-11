using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Makes the player something guards can see and hear. Put it on the player, next to PlayerMotor
    /// or any other controller that implements IPlayerCharacter (e.g. GameplayCharacter).
    ///
    ///  - Visibility: how quickly guards notice you. Crouching makes you harder to spot,
    ///    sprinting makes you easier. Inside a HidingSpot you are invisible.
    ///  - Footsteps: walking and sprinting make noise guards can hear. Crouch-walking is silent.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class StealthPlayer : MonoBehaviour
    {
        public static readonly List<StealthPlayer> All = new List<StealthPlayer>();

        [Header("Visibility (1 = normal)")]
        public float standingVisibility = 1f;
        public float crouchingVisibility = 0.4f;
        public float sprintingVisibility = 1.5f;

        [Header("Footstep noise (radius in metres)")]
        public float walkNoise = 3f;
        public float sprintNoise = 9f;
        public float crouchNoise = 0f;
        public float stepInterval = 0.45f;
        [Tooltip("Noise when landing from a jump.")]
        public float landingNoise = 6f;

        [Header("Events")]
        public UnityEvent<bool> onHiddenChanged = new UnityEvent<bool>();

        /// <summary>The movement script we read crouching/sprinting/speed from.</summary>
        public IPlayerCharacter Character { get; private set; }
        public bool IsHidden { get; private set; }
        /// <summary>Point guards aim their eyes at (middle of the body).</summary>
        public Vector3 AimPoint => Character != null ? Character.CenterPosition : transform.position + Vector3.up;

        public float Visibility
        {
            get
            {
                if (IsHidden) return 0f;
                if (Character == null) return standingVisibility;
                if (Character.IsCrouching) return crouchingVisibility;
                if (Character.IsSprinting) return sprintingVisibility;
                return standingVisibility;
            }
        }

        readonly List<HidingSpot> spots = new List<HidingSpot>();
        float stepTimer;

        void Awake()
        {
            Character = GetComponent<IPlayerCharacter>();
            if (Character == null)
            {
                Debug.LogError("StealthPlayer needs a movement script that implements IPlayerCharacter " +
                               "(GameplayCharacter) on the same GameObject. Use TheOneFramework > Gameplay > Set Up Player.", this);
                enabled = false;
                return;
            }
            Character.Landed += () => NoiseSystem.Emit(transform.position, landingNoise, gameObject);
        }

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        void Update()
        {
            UpdateHidden();

            // Footsteps
            if (Character.IsGrounded && Character.SpeedRatio > 0.2f)
            {
                float interval = Character.IsSprinting ? stepInterval * 0.7f : stepInterval;
                stepTimer += Time.deltaTime;
                if (stepTimer >= interval)
                {
                    stepTimer = 0f;
                    float radius = Character.IsCrouching ? crouchNoise : (Character.IsSprinting ? sprintNoise : walkNoise);
                    NoiseSystem.Emit(transform.position, radius, gameObject);
                }
            }
            else stepTimer = 0f;
        }

        void UpdateHidden()
        {
            spots.RemoveAll(s => s == null || !s.isActiveAndEnabled);
            // Crawling under something low (a table, a bed) hides you too.
            bool hidden = Character is GameplayCharacter gc && gc.IsUnderCover;
            if (!hidden)
            foreach (var s in spots)
                if (!s.requireCrouch || Character.IsCrouching) { hidden = true; break; }

            if (hidden != IsHidden)
            {
                IsHidden = hidden;
                onHiddenChanged.Invoke(hidden);
            }
        }

        public void EnterHidingSpot(HidingSpot spot) { if (!spots.Contains(spot)) spots.Add(spot); }
        public void ExitHidingSpot(HidingSpot spot) => spots.Remove(spot);
    }
}
