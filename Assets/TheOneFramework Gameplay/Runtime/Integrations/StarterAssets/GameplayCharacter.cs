using System.Reflection;
using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Connects Unity's "Starter Assets – Third Person" character (PlayerArmature with ThirdPersonController,
    /// or a modified copy of it such as ThirdPersonControllerFixed) to GameplayKit, and adds what it's missing:
    ///  - Crouch (Ctrl / C): lower capsule, slower, quiet, harder to see, hides in bushes. Camera dips down.
    ///    Sets the Animator bool "Crouch" if your Animator has one (see the animation setup tool).
    ///  - Combat: works with GameplayKit's MeleeAttack (slows you during a swing, small lunge),
    ///    and you get knocked back when hit.
    ///  - Rides MovingPlatforms, breaks CrumblingPlatforms, launched by JumpPads, respawns at Checkpoints.
    ///  - Lets extra move components (JumpAssist, DodgeRoll, AirDash, LedgeClimb, LadderClimber) plug in.
    ///    Those use the "override" functions below to briefly take over movement from the controller.
    ///
    /// Put it on the PlayerArmature, or use Tools > GameplayKit > Starter Assets > Set Up Third Person Character.
    ///
    /// It recognises the controller by its fields (MoveSpeed, SprintSpeed, Grounded, Gravity, _verticalVelocity),
    /// not by its class name, so renamed or edited copies of ThirdPersonController work too. This file compiles
    /// even without Starter Assets and doesn't need any changes to Unity's scripts.
    /// </summary>
    [DefaultExecutionOrder(-50)] // Update runs just BEFORE ThirdPersonController (speeds, crouch, input); LateUpdate after it moved
    [RequireComponent(typeof(CharacterController))]
    public class GameplayCharacter : MonoBehaviour, IPlayerCharacter
    {
        [Header("Crouch")]
        public bool allowCrouch = true;
        [Tooltip("Capsule height while crouching (standing is 1.8 on the Starter Assets character).")]
        public float crouchHeight = 1.1f;
        public float crouchSpeed = 1.2f;
        [Tooltip("How far the camera follow point drops while crouching.")]
        public float cameraDrop = 0.5f;
        [Tooltip("Animator bool set while crouching. Ignored if your Animator doesn't have it.")]
        public string crouchParameter = "Crouch";

        [Header("Crawl")]
        [Tooltip("Crouch towards an opening that is too low to crouch through (under a table) and you crawl.")]
        public bool allowCrawl = true;
        [Tooltip("Capsule height while crawling.")]
        public float crawlHeight = 0.6f;
        public float crawlSpeed = 0.8f;
        [Tooltip("Animator bool set while crawling. Ignored if your Animator doesn't have it.")]
        public string crawlParameter = "Crawling";

        [Header("Knockback")]
        public float knockbackDrag = 10f;

        [Header("Platforms")]
        public bool rideKitPlatforms = true;

        [Header("Controller")]
        [Tooltip("Leave empty to find it automatically: any script on this object with MoveSpeed, SprintSpeed, " +
                 "Grounded, Gravity and _verticalVelocity (ThirdPersonController and modified copies of it).")]
        public MonoBehaviour controllerOverride;

        /// <summary>True for ThirdPersonController and any copy of it that kept the same field names.</summary>
        public static bool IsThirdPersonController(System.Type t)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            return t != null &&
                   t.GetField("MoveSpeed", flags) != null &&
                   t.GetField("SprintSpeed", flags) != null &&
                   t.GetField("Grounded", flags) != null &&
                   t.GetField("Gravity", flags) != null &&
                   t.GetField("_verticalVelocity", flags) != null;
        }

        // ---------------- IPlayerCharacter ----------------
        public bool IsGrounded => tpc != null && Get(fGrounded, tpc, true);
        public bool IsCrouching { get; private set; }
        /// <summary>Crawling on the ground (also counts as crouching: quiet and hard to see).</summary>
        public bool IsCrawling { get; private set; }
        /// <summary>Crouch as if the crouch key is held (for on-screen buttons or your own scripts).</summary>
        public bool CrouchRequested { get; set; }
        /// <summary>Crouch key held, or CrouchRequested set from a script.</summary>
        public bool CrouchHeld => GameInput.CrouchHeld || CrouchRequested;
        /// <summary>Crawling under something low, like a table: guards can't see you there.</summary>
        public bool IsUnderCover => IsCrawling && !HasRoomAbove(crawlHeight, 1.2f);
        public bool IsSprinting => !IsCrouching && inputs != null && Get(fSprint, inputs, false) && CurrentSpeed > baseMoveSpeed + 0.5f;
        public float SpeedRatio => CurrentSpeed / Mathf.Max(0.01f, baseMoveSpeed);
        /// <summary>The controller's normal walking and running speed (without crouching).</summary>
        public float WalkSpeed => baseMoveSpeed;
        public float RunSpeed => baseSprintSpeed;
        public Vector3 CenterPosition => transform.TransformPoint(cc.center);
        public bool InputEnabled => inputEnabled && !(health && health.IsDead) && (FrameworkPlayer == null || FrameworkPlayer.ControlsEnabled);
        public event System.Action Landed;
        public float SpeedMultiplier { get; set; } = 1f;

        // ================================================================== API for move components
        // JumpAssist, DodgeRoll, AirDash, LedgeClimb and LadderClimber use these. Your own moves can too:
        //  1. Run your Update before the controller: [DefaultExecutionOrder(-40)]
        //  2. TryBeginOverride(this) – the controller's own movement is cancelled while you own it
        //  3. Every Update: MoveDuringOverride(delta) and RotateDuringOverride(rotation)
        //  4. EndOverride(this) when done (and set VerticalVelocity if you want to keep falling/jumping)

        public CharacterController Controller => cc;
        public Animator Animator => animator;
        /// <summary>The controller's gravity (negative, e.g. -15).</summary>
        public float Gravity => Get(fGravity, tpc, -15f);
        public float JumpHeight => Get(fJumpHeight, tpc, 1.2f);
        public float StandingHeight => standingHeight;
        /// <summary>The controller's up/down speed. Positive = going up.</summary>
        public float VerticalVelocity
        {
            get => Get(fVertical, tpc, 0f);
            set => Set(fVertical, tpc, value);
        }
        public float TimeSinceGrounded => IsGrounded ? 0f : Time.time - lastGroundedTime;

        /// <summary>Move stick / WASD, (0,0) when input is disabled.</summary>
        public Vector2 MoveInput => InputEnabled ? Get(fMove, inputs, GameInput.Move) : Vector2.zero;

        /// <summary>Move input turned into a world direction relative to the camera (flat, length 0..1).</summary>
        public Vector3 MoveDirectionWorld
        {
            get
            {
                Vector2 m = MoveInput;
                if (m.sqrMagnitude < 0.01f) return Vector3.zero;
                Camera cam = Camera.main;
                float yaw = cam ? cam.transform.eulerAngles.y : transform.eulerAngles.y;
                return Quaternion.Euler(0f, yaw, 0f) * Vector3.ClampMagnitude(new Vector3(m.x, 0f, m.y), 1f);
            }
        }

        /// <summary>True once per press of the controller's Jump input (call before the controller runs).</summary>
        public bool ConsumeJumpPress()
        {
            if (!InputEnabled || !Get(fJump, inputs, false)) return false;
            Set(fJump, inputs, false);
            return true;
        }

        /// <summary>Was Jump pressed this frame? (doesn't use it up – the controller will still jump)</summary>
        public bool JumpPressed => InputEnabled && Get(fJump, inputs, false);

        /// <summary>Let the controller see a jump press (e.g. a buffered jump).</summary>
        public void PressJump() => Set(fJump, inputs, true);

        public bool JumpHeld => InputEnabled && GameInput.JumpHeld;

        /// <summary>Which component currently controls movement (null = the normal controller).</summary>
        public MonoBehaviour OverrideOwner { get; private set; }
        public bool IsOverridden => OverrideOwner != null;

        public bool TryBeginOverride(MonoBehaviour owner)
        {
            if (OverrideOwner != null && OverrideOwner != owner) return false;
            OverrideOwner = owner;
            externalVelocity = Vector3.zero;
            return true;
        }

        public void EndOverride(MonoBehaviour owner)
        {
            if (OverrideOwner != owner) return;
            OverrideOwner = null;
            if (overrideRotation.HasValue) transform.rotation = overrideRotation.Value;
            overrideRotation = null;
        }

        /// <summary>While you own the override: move the character by this much this frame.</summary>
        public void MoveDuringOverride(Vector3 delta) => overrideMotion += delta;

        /// <summary>While you own the override: face this way (call every frame; the controller would turn the character otherwise).</summary>
        public void RotateDuringOverride(Quaternion rotation) => overrideRotation = rotation;

        /// <summary>Keep the capsule low (rolling, crawling). Stays low afterwards if there's no room to stand.</summary>
        public bool ForceLowCapsule { get; set; }

        /// <summary>Animator helpers that do nothing if the Animator doesn't have that parameter.</summary>
        public void SetTrigger(string name) { if (HasParameter(name, AnimatorControllerParameterType.Trigger)) animator.SetTrigger(name); }
        public void SetBool(string name, bool value) { if (HasParameter(name, AnimatorControllerParameterType.Bool)) animator.SetBool(name, value); }
        public void SetFloat(string name, float value) { if (HasParameter(name, AnimatorControllerParameterType.Float)) animator.SetFloat(name, value); }

        public bool HasParameter(string name, AnimatorControllerParameterType type)
        {
            if (!animator || !animator.isActiveAndEnabled || string.IsNullOrEmpty(name)) return false;
            if (cachedController != animator.runtimeAnimatorController)
            {
                cachedController = animator.runtimeAnimatorController;
                parameters.Clear();
                foreach (var p in animator.parameters) parameters[p.nameHash] = p.type;
            }
            return parameters.TryGetValue(Animator.StringToHash(name), out var t) && t == type;
        }

        readonly System.Collections.Generic.Dictionary<int, AnimatorControllerParameterType> parameters =
            new System.Collections.Generic.Dictionary<int, AnimatorControllerParameterType>();
        RuntimeAnimatorController cachedController;
        Vector3 overrideMotion;
        Quaternion? overrideRotation;
        Vector3 positionBeforeController;
        Quaternion rotationBeforeController;
        float lastGroundedTime;

        // ==================================================================

        float CurrentSpeed
        {
            get
            {
                if (fSpeed != null) return Get(fSpeed, tpc, 0f);
                Vector3 v = cc.velocity;
                v.y = 0f;
                return v.magnitude;
            }
        }

        // ---------------- references (found by name) ----------------
        Component tpc;         // StarterAssets.ThirdPersonController
        Component inputs;      // StarterAssets.StarterAssetsInputs
        Behaviour playerInput; // UnityEngine.InputSystem.PlayerInput
        FieldInfo fGrounded, fMoveSpeed, fSprintSpeed, fGravity, fCamTarget, fVertical, fSpeed, fJumpHeight;
        FieldInfo fMove, fLook, fJump, fSprint;

        CharacterController cc;
        Animator animator;
        Health health;
        Player frameworkPlayer;
        // The framework adds its Player component when the game starts, so look it up when needed.
        Player FrameworkPlayer
        {
            get
            {
                if (frameworkPlayer == null) frameworkPlayer = GetComponent<Player>();
                return frameworkPlayer;
            }
        }
        int crouchHash;
        bool animatorHasCrouch;

        float baseMoveSpeed = 2f, baseSprintSpeed = 5.3f;
        float standingHeight;
        Vector3 standingCenter;
        Transform cameraTarget;
        float cameraTargetBaseY;
        Vector3 externalVelocity;
        bool inputEnabled = true;
        bool wasGrounded = true;
        int groundMask;

        void Awake()
        {
            cc = GetComponent<CharacterController>();
            animator = GetComponent<Animator>();
            health = GetComponent<Health>();
            groundMask = ~0; // our rays start inside our own capsule, so they never hit it

            tpc = controllerOverride;
            foreach (var c in GetComponents<Component>())
            {
                if (c == null || c == this) continue;
                System.Type type = c.GetType();
                if (IsThirdPersonController(type))
                {
                    // prefer the override, then an enabled controller (e.g. original left on but disabled)
                    bool better = controllerOverride == null &&
                                  (tpc == null || (!((Behaviour)tpc).enabled && ((Behaviour)c).enabled));
                    if (better) tpc = c;
                }
                else if (type.Name == "StarterAssetsInputs") inputs = c;
                else if (type.FullName == "UnityEngine.InputSystem.PlayerInput") playerInput = c as Behaviour;
            }

            if (tpc == null)
            {
                Debug.LogError("GameplayCharacter: no third person controller found on this GameObject " +
                               "(a script with MoveSpeed, SprintSpeed, Grounded, Gravity and _verticalVelocity).", this);
                enabled = false;
                return;
            }

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var t = tpc.GetType();
            fGrounded = t.GetField("Grounded", flags);
            fMoveSpeed = t.GetField("MoveSpeed", flags);
            fSprintSpeed = t.GetField("SprintSpeed", flags);
            fGravity = t.GetField("Gravity", flags);
            fCamTarget = t.GetField("CinemachineCameraTarget", flags);
            fVertical = t.GetField("_verticalVelocity", flags);
            fSpeed = t.GetField("_speed", flags);
            fJumpHeight = t.GetField("JumpHeight", flags);
            if (inputs != null)
            {
                var it = inputs.GetType();
                fMove = it.GetField("move", flags);
                fLook = it.GetField("look", flags);
                fJump = it.GetField("jump", flags);
                fSprint = it.GetField("sprint", flags);
            }
            if (fMoveSpeed == null || fSprintSpeed == null || fVertical == null)
                Debug.LogWarning("GameplayCharacter: this ThirdPersonController version is different from the one it was written for. " +
                                 "Crouch speed, jump pads or knockback may not work.", this);

            baseMoveSpeed = Get(fMoveSpeed, tpc, baseMoveSpeed);
            baseSprintSpeed = Get(fSprintSpeed, tpc, baseSprintSpeed);
            standingHeight = cc.height;
            standingCenter = cc.center;

            var camGo = fCamTarget != null ? fCamTarget.GetValue(tpc) as GameObject : null;
            if (camGo)
            {
                cameraTarget = camGo.transform;
                cameraTargetBaseY = cameraTarget.localPosition.y;
            }

            if (animator && !string.IsNullOrEmpty(crouchParameter))
            {
                crouchHash = Animator.StringToHash(crouchParameter);
                foreach (var p in animator.parameters)
                    if (p.nameHash == crouchHash && p.type == AnimatorControllerParameterType.Bool) animatorHasCrouch = true;
            }

            if (health)
            {
                health.faction = Faction.Player;
                health.Damaged += OnDamaged;
            }
        }

        void OnDestroy()
        {
            if (health) health.Damaged -= OnDamaged;
        }

        // Runs BEFORE ThirdPersonController.Update
        void Update()
        {
            // Did something else move the player since last frame (a spawn system, a cutscene, a script)?
            // A CharacterController can ignore such a move and snap back to its old spot – which may be
            // in mid-air. Syncing physics makes the teleport stick.
            if (!hasLastPosition || (transform.position - lastPositionAfterMove).sqrMagnitude > 0.25f)
            {
                Physics.SyncTransforms();
                if (hasLastPosition) Set(fVertical, tpc, 0f); // don't keep the speed of a fall from before the teleport
            }

            bool grounded = IsGrounded;
            if (grounded) lastGroundedTime = Time.time;
            positionBeforeController = transform.position;

            rotationBeforeController = transform.rotation;
            if (IsOverridden)
            {
                // A move component is in charge. The controller still runs (camera, animator), but we undo
                // its movement and rotation in LateUpdate. Its move input is left alone on purpose:
                // clearing it would make the character stand still after the move until the key is re-pressed.
                Set(fJump, inputs, false);
                Set(fVertical, tpc, 0f);
            }
            if (!inputEnabled)
            {
                Set(fMove, inputs, Vector2.zero);
                Set(fLook, inputs, Vector2.zero);
                Set(fJump, inputs, false);
                Set(fSprint, inputs, false);
            }

            bool wantCrouch = ForceLowCapsule || IsCrawling ||
                              (allowCrouch && InputEnabled && grounded && !IsOverridden && CrouchHeld);
            if (wantCrouch != IsCrouching && (wantCrouch || CanStandUp())) SetCrouching(wantCrouch);
            UpdateCrawl(grounded);
            if (IsCrouching)
            {
                Set(fJump, inputs, false);
                Set(fSprint, inputs, false);
            }
            else if (InputEnabled && fSprint != null)
            {
                // Follow the Shift key itself: the controller only hears about it when it is pressed or
                // released, so after a crouch, roll or landing it would forget that Shift is still held.
                Set(fSprint, inputs, GameInput.SprintHeld);
            }

            float mul = Mathf.Max(0f, SpeedMultiplier);
            float lowSpeed = IsCrawling ? crawlSpeed : crouchSpeed;
            Set(fMoveSpeed, tpc, (IsCrouching ? lowSpeed : baseMoveSpeed) * mul);
            Set(fSprintSpeed, tpc, (IsCrouching ? lowSpeed : baseSprintSpeed) * mul);

            if (animatorHasCrouch) animator.SetBool(crouchHash, IsCrouching && !IsCrawling && !IsOverridden); // a roll or slide has its own animation
            SetBool(crawlParameter, IsCrawling);
        }

        // Runs AFTER ThirdPersonController moved the character
        void LateUpdate()
        {
            float dt = Time.deltaTime;

            if (IsOverridden)
            {
                // Cancel whatever the controller did this frame, then apply the move component's motion
                Vector3 undo = positionBeforeController - transform.position;
                if (cc.enabled) cc.Move(undo + overrideMotion);
                transform.rotation = overrideRotation ?? rotationBeforeController;
                overrideMotion = Vector3.zero;
                wasGrounded = true; // no "landing" (and landing noise) just because a roll or climb ended
                UpdateCameraTarget(dt);
                RememberPosition();
                return;
            }
            overrideMotion = Vector3.zero;
            overrideRotation = null;

            bool grounded = IsGrounded;
            if (grounded && !wasGrounded) Landed?.Invoke();
            wasGrounded = grounded;

            Vector3 extra = Vector3.zero;

            if (externalVelocity.sqrMagnitude > 0.0001f)
            {
                extra += externalVelocity * dt;
                externalVelocity = Vector3.MoveTowards(externalVelocity, Vector3.zero, knockbackDrag * dt);
            }

            if (rideKitPlatforms && grounded &&
                Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 1f, groundMask, QueryTriggerInteraction.Ignore))
            {
                var platform = hit.collider.GetComponentInParent<MovingPlatform>();
                if (platform) extra += platform.Delta;
                var listener = hit.collider.GetComponentInParent<IPlayerStandListener>();
                if (listener != null) listener.OnPlayerStanding(gameObject);
            }

            if (extra != Vector3.zero && cc.enabled) cc.Move(extra);
            UpdateCameraTarget(dt);
            RememberPosition();
        }

        Vector3 lastPositionAfterMove;
        bool hasLastPosition;

        void RememberPosition()
        {
            lastPositionAfterMove = transform.position;
            hasLastPosition = true;
        }

        void UpdateCameraTarget(float dt)
        {
            if (cameraTarget)
            {
                Vector3 p = cameraTarget.localPosition;
                float goal = cameraTargetBaseY - (IsCrawling ? cameraDrop * 2f : IsCrouching ? cameraDrop : 0f);
                p.y = Mathf.Lerp(p.y, goal, 1f - Mathf.Exp(-10f * dt));
                cameraTarget.localPosition = p;
            }
        }

        // ---------------- IPlayerCharacter actions ----------------

        public void SetInputEnabled(bool enabled)
        {
            // The framework's Player freezes the character (dialogue, menus), so ask it.
            if (FrameworkPlayer != null)
            {
                if (enabled) FrameworkPlayer.EnableControls(this);
                else FrameworkPlayer.DisableControls(this);
                return;
            }
            inputEnabled = enabled;
            if (playerInput) playerInput.enabled = enabled;
        }

        public void Teleport(Vector3 position, Quaternion rotation)
        {
            if (OverrideOwner) OverrideOwner.SendMessage("CancelMove", SendMessageOptions.DontRequireReceiver);
            OverrideOwner = null;
            ForceLowCapsule = false;
            cc.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            cc.enabled = true;
            externalVelocity = Vector3.zero;
            Set(fVertical, tpc, 0f);
            RememberPosition();
        }

        public void Launch(float height)
        {
            float g = Mathf.Abs(Get(fGravity, tpc, -15f));
            Set(fVertical, tpc, Mathf.Sqrt(2f * height * Mathf.Max(0.01f, g)));
        }

        public void AddImpulse(Vector3 impulse)
        {
            externalVelocity += new Vector3(impulse.x, 0f, impulse.z);
            if (impulse.y > 0f) Set(fVertical, tpc, Mathf.Max(Get(fVertical, tpc, 0f), impulse.y));
        }

        void OnDamaged(DamageInfo info)
        {
            if (info.knockback <= 0f) return;
            Vector3 dir = info.direction;
            dir.y = 0f;
            AddImpulse(dir.normalized * info.knockback + Vector3.up * info.knockback * 0.35f);
        }

        // ---------------- crouch ----------------

        void UpdateCrawl(bool grounded)
        {
            if (!allowCrawl) { if (IsCrawling) SetCrawling(false); return; }
            if (IsCrawling)
            {
                // Keep crawling while there's something low above, or while crouch is held and there's no room to crouch.
                bool stillLow = !HasRoomAbove(crawlHeight, crouchHeight - crawlHeight);
                if (!stillLow && !CrouchHeld) SetCrawling(false);
                else if (!stillLow && CrouchHeld && !LowOpeningAhead()) SetCrawling(false);
                return;
            }
            if (IsCrouching && grounded && !IsOverridden && InputEnabled && LowOpeningAhead()) SetCrawling(true);
        }

        // Moving towards a gap you can crawl through but not crouch through.
        bool LowOpeningAhead()
        {
            Vector3 dir = MoveDirectionWorld;
            if (dir.sqrMagnitude < 0.01f) return false;
            dir.Normalize();
            float reach = 0.5f;
            float r = cc.radius * 0.9f;
            Vector3 feet = transform.position;
            // Sweep a crawling body and a crouching body forward: the first fits, the second doesn't.
            bool lowFree = !Physics.CapsuleCast(feet + Vector3.up * (r + 0.05f), feet + Vector3.up * Mathf.Max(r + 0.05f, crawlHeight - r),
                                               r, dir, reach, groundMask, QueryTriggerInteraction.Ignore);
            bool crouchBlocked = Physics.CapsuleCast(feet + Vector3.up * (r + 0.05f), feet + Vector3.up * (crouchHeight - r),
                                                    r, dir, reach, groundMask, QueryTriggerInteraction.Ignore);
            return lowFree && crouchBlocked;
        }

        bool HasRoomAbove(float fromHeight, float room)
        {
            float r = cc.radius * 0.9f;
            Vector3 start = transform.position + Vector3.up * Mathf.Max(r, fromHeight - r);
            return !Physics.SphereCast(start, r, Vector3.up, out _, room, groundMask, QueryTriggerInteraction.Ignore);
        }

        void SetCrawling(bool crawl)
        {
            IsCrawling = crawl;
            float h = crawl ? crawlHeight : crouchHeight;
            cc.height = h;
            cc.center = standingCenter - Vector3.up * (standingHeight - h) * 0.5f;
        }

        void SetCrouching(bool crouch)
        {
            IsCrouching = crouch;
            if (!crouch) IsCrawling = false;
            float h = crouch ? (IsCrawling ? crawlHeight : crouchHeight) : standingHeight;
            cc.height = h;
            cc.center = standingCenter - Vector3.up * (standingHeight - h) * 0.5f;
        }

        bool CanStandUp()
        {
            if (!IsCrouching) return true;
            float r = cc.radius * 0.9f;
            Vector3 top = transform.TransformPoint(cc.center + Vector3.up * (cc.height * 0.5f - cc.radius));
            return !Physics.SphereCast(top, r, Vector3.up, out _, standingHeight - crouchHeight, groundMask, QueryTriggerInteraction.Ignore);
        }

        // ---------------- reflection helpers ----------------

        static T Get<T>(FieldInfo f, object target, T fallback)
        {
            if (f == null || target == null) return fallback;
            object v = f.GetValue(target);
            return v is T t ? t : fallback;
        }

        static void Set(FieldInfo f, object target, object value)
        {
            if (f != null && target != null && f.FieldType.IsInstanceOfType(value)) f.SetValue(target, value);
        }
    }
}
