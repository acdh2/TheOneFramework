using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Climb Ladders (see the Ladder component) with the Starter Assets character.
    ///  - Get on: walk into the ladder's trigger and steer towards the ladder (also works while falling).
    ///  - Climb: forward/back (W/S) moves up and down.
    ///  - Get off: climb to the top (steps off onto the floor), climb down to the bottom,
    ///    press Jump to jump off backwards, or press Crouch to let go.
    /// </summary>
    [DefaultExecutionOrder(-40)] // before the third person controller
    public class LadderClimber : StarterAssetsMove
    {
        enum State { None, Climbing, ExitingTop }

        public float snapSpeed = 6f;
        public float topExitDuration = 0.5f;
        public float jumpOffSpeed = 4f;

        [Header("Animation (ignored if your Animator doesn't have them)")]
        public string onLadderBool = "OnLadder";
        [Tooltip("Float: -1 climbing down … 1 climbing up. Use it as the ladder state's speed multiplier.")]
        public string climbSpeedFloat = "LadderSpeed";
        public string topExitTrigger = "Climb";

        public UnityEvent onGrab = new UnityEvent();
        public UnityEvent onLetGo = new UnityEvent();

        public bool IsClimbing => state != State.None;
        /// <summary>Standing next to a ladder, not on it yet (InteractionPromptUI uses this).</summary>
        public bool LadderNearby
        {
            get
            {
                if (IsClimbing) return false;
                foreach (var l in nearby) if (l && l.isActiveAndEnabled) return true;
                return false;
            }
        }

        readonly List<Ladder> nearby = new List<Ladder>();
        Ladder ladder;
        State state;
        float height;       // how far up the ladder the feet are
        float timer;
        Vector3 exitStart;
        float nextGrabTime;

        void OnTriggerEnter(Collider other)
        {
            var l = other.GetComponentInParent<Ladder>();
            if (l && !nearby.Contains(l)) nearby.Add(l);
        }

        void OnTriggerExit(Collider other)
        {
            var l = other.GetComponentInParent<Ladder>();
            if (l) nearby.Remove(l);
        }

        void Update()
        {
            switch (state)
            {
                case State.None: TryGrab(); break;
                case State.Climbing: UpdateClimbing(); break;
                case State.ExitingTop: UpdateExit(); break;
            }
        }

        void TryGrab()
        {
            nearby.RemoveAll(l => !l || !l.isActiveAndEnabled);
            if (nearby.Count == 0 || !CanStart || Time.time < nextGrabTime) return;

            Vector3 steer = bridge.MoveDirectionWorld;
            foreach (var l in nearby)
            {
                float h = transform.position.y - l.Bottom.y;
                if (h > l.height - 0.25f) continue;                 // standing at the top: don't grab
                if (Vector3.Dot(steer, l.Forward) < 0.5f) continue;  // must steer towards the ladder
                if (!BeginOverride()) return;

                ladder = l;
                height = Mathf.Clamp(h, 0f, l.height);
                state = State.Climbing;
                bridge.SetBool(onLadderBool, true);
                onGrab.Invoke();
                return;
            }
        }

        void UpdateClimbing()
        {
            if (!ladder || !bridge.InputEnabled) { LetGo(Vector3.zero, 0f); return; }

            float dt = Time.deltaTime;
            float input = bridge.MoveInput.y; // W = up, S = down

            if (bridge.ConsumeJumpPress()) { LetGo(-ladder.Forward * jumpOffSpeed, jumpOffSpeed * 0.8f); return; }
            if (GameInput.CrouchHeld) { LetGo(Vector3.zero, 0f); return; }

            height += input * ladder.climbSpeed * dt;

            if (height <= 0f && input < -0.1f && bridge.IsGrounded) { LetGo(Vector3.zero, -2f); return; }
            if (height >= ladder.height)
            {
                height = ladder.height;
                if (input > 0.1f && ladder.canExitAtTop) { StartExit(); return; }
            }
            height = Mathf.Max(0f, height);

            Vector3 target = ladder.Bottom + Vector3.up * height;
            Vector3 pos = transform.position;
            float speed = snapSpeed + Mathf.Abs(input) * ladder.climbSpeed;
            bridge.MoveDuringOverride(Vector3.MoveTowards(pos, target, speed * dt) - pos);
            bridge.RotateDuringOverride(Quaternion.LookRotation(ladder.Forward));

            bridge.SetFloat(climbSpeedFloat, input);
        }

        void StartExit()
        {
            state = State.ExitingTop;
            timer = 0f;
            exitStart = transform.position;
            bridge.ForceLowCapsule = true;
            bridge.SetBool(onLadderBool, false);
            bridge.SetTrigger(topExitTrigger);
        }

        void UpdateExit()
        {
            if (!ladder) { LetGo(Vector3.zero, -2f); return; }

            timer += Time.deltaTime;
            float n = Mathf.Clamp01(timer / Mathf.Max(0.1f, topExitDuration));
            Vector3 end = ladder.Top + ladder.Forward * ladder.topExitDistance + Vector3.up * 0.05f;

            // a little higher first, then forward onto the floor
            Vector3 up = new Vector3(exitStart.x, end.y + 0.1f, exitStart.z);
            Vector3 p = n < 0.4f
                ? Vector3.Lerp(exitStart, up, Mathf.SmoothStep(0f, 1f, n / 0.4f))
                : Vector3.Lerp(up, end, Mathf.SmoothStep(0f, 1f, (n - 0.4f) / 0.6f));
            bridge.MoveDuringOverride(p - transform.position);
            bridge.RotateDuringOverride(Quaternion.LookRotation(ladder.Forward));

            if (n >= 1f) LetGo(Vector3.zero, -2f);
        }

        void LetGo(Vector3 push, float verticalSpeed)
        {
            CancelMove();
            EndOverride();
            bridge.VerticalVelocity = verticalSpeed;
            if (push != Vector3.zero) bridge.AddImpulse(push);
            nextGrabTime = Time.time + 0.4f;
            onLetGo.Invoke();
        }

        public override void CancelMove()
        {
            if (state == State.ExitingTop) bridge.ForceLowCapsule = false;
            state = State.None;
            ladder = null;
            bridge.SetBool(onLadderBool, false);
            bridge.SetFloat(climbSpeedFloat, 0f);
        }
    }
}
