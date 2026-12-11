using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Press Throw (Q) to throw an object – e.g. a rock with a Rigidbody and a NoiseMaker, to lure guards away.
    /// Put it on the player. By default it throws where the camera is looking (the player turns that way),
    /// so you aim with the mouse; untick Aim With Camera to always throw straight ahead.
    ///
    /// Animation: if the character's Animator has a trigger called "Throw", it's played, and the rock
    /// leaves the hand after Release Delay (set it to the moment in the clip where the hand lets go).
    /// No animation? Set Release Delay to 0 and the rock flies immediately.
    /// </summary>
    public class Thrower : MonoBehaviour
    {
        [Tooltip("Needs a Rigidbody. Add a NoiseMaker to distract guards.")]
        public Rigidbody throwablePrefab;
        [Tooltip("-1 = unlimited.")]
        public int ammo = 3;
        public float throwSpeed = 12f;
        [Tooltip("Degrees upward.")]
        public float throwAngle = 25f;
        [Tooltip("Where the rock appears (relative to the player) if it isn't thrown from the hand.")]
        public Vector3 spawnOffset = new Vector3(0f, 0.5f, 0.7f);
        public float cooldown = 0.5f;
        [Tooltip("Throw in the direction the camera looks (aim with the mouse). Off = the way the player faces.")]
        public bool aimWithCamera = true;
        [Tooltip("Thrown objects are removed after this many seconds. 0 = never.")]
        public float lifetime = 10f;

        [Header("Animation")]
        [Tooltip("Animator to play the throw on. Empty = the Animator on this object.")]
        public Animator animator;
        [Tooltip("Animator trigger for the throw. Skipped if the Animator doesn't have it.")]
        public string animatorTrigger = "Throw";
        [Tooltip("Seconds from pressing Throw until the rock leaves the hand (match it to your animation).")]
        public float releaseDelay = 0.35f;
        [Tooltip("Spawn the rock at the right hand (humanoid characters only), otherwise at Spawn Offset.")]
        public bool throwFromHand = true;
        [Tooltip("Movement speed while throwing (player only). 1 = full speed.")]
        [Range(0f, 1f)] public float moveSpeedWhileThrowing = 0.3f;

        public UnityEvent onThrowStarted = new UnityEvent();  // the wind-up starts
        public UnityEvent onThrow = new UnityEvent();         // the rock leaves the hand
        public UnityEvent<int> onAmmoChanged = new UnityEvent<int>();

        public bool IsThrowing { get; private set; }

        float nextThrowTime;
        IPlayerCharacter character;
        bool? animatorHasTrigger;

        void Awake()
        {
            character = GetComponent<IPlayerCharacter>();
            if (!animator) animator = GetComponent<Animator>();
        }

        void OnDisable()
        {
            if (IsThrowing && character != null) character.SpeedMultiplier = 1f;
            IsThrowing = false;
        }

        void Update()
        {
            if (character != null && !character.InputEnabled) return;
            if (GameInput.ThrowPressed) Throw();
        }

        public void Throw()
        {
            if (!throwablePrefab || ammo == 0 || IsThrowing || Time.time < nextThrowTime) return;
            StartCoroutine(ThrowRoutine());
        }

        IEnumerator ThrowRoutine()
        {
            IsThrowing = true;
            nextThrowTime = Time.time + Mathf.Max(cooldown, releaseDelay);

            // Aim now (at the press), so the player turns before the animation plays
            Vector3 flat = AimDirection();
            transform.rotation = Quaternion.LookRotation(flat);

            bool animated = AnimatorHasTrigger();
            if (animated) animator.SetTrigger(animatorTrigger);
            if (character != null) character.SpeedMultiplier = moveSpeedWhileThrowing;
            onThrowStarted.Invoke();

            float wait = animated ? releaseDelay : 0f;
            for (float t = 0f; t < wait; t += Time.deltaTime)
            {
                transform.rotation = Quaternion.LookRotation(flat); // keep facing the throw
                yield return null;
            }

            Release(flat);

            if (character != null) character.SpeedMultiplier = 1f;
            IsThrowing = false;
        }

        void Release(Vector3 flat)
        {
            Vector3 right = Vector3.Cross(Vector3.up, flat);
            Vector3 dir = Quaternion.AngleAxis(-throwAngle, right) * flat;

            Vector3 pos = transform.TransformPoint(spawnOffset);
            if (throwFromHand && animator && animator.isHuman)
            {
                Transform hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
                if (hand) pos = hand.position + flat * 0.15f;
            }

            Rigidbody body = Instantiate(throwablePrefab, pos, Quaternion.LookRotation(dir));
            body.AddForce(dir * throwSpeed, ForceMode.VelocityChange);
            if (lifetime > 0f) Destroy(body.gameObject, lifetime);

            // don't collide with the thrower
            foreach (var mine in GetComponentsInChildren<Collider>())
                foreach (var theirs in body.GetComponentsInChildren<Collider>())
                    Physics.IgnoreCollision(mine, theirs);

            if (ammo > 0)
            {
                ammo--;
                onAmmoChanged.Invoke(ammo);
            }
            onThrow.Invoke();
        }

        /// <summary>The camera's view direction (flattened), or the player's facing.</summary>
        Vector3 AimDirection()
        {
            Vector3 flat = transform.forward;
            flat.y = 0f;
            Camera cam = aimWithCamera ? Camera.main : null;
            if (cam)
            {
                Vector3 look = cam.transform.forward;
                look.y = 0f;
                if (look.sqrMagnitude > 0.001f) flat = look;
            }
            return flat.sqrMagnitude > 0.001f ? flat.normalized : Vector3.forward;
        }

        bool AnimatorHasTrigger()
        {
            if (!animator || !animator.isActiveAndEnabled || string.IsNullOrEmpty(animatorTrigger)) return false;
            if (animatorHasTrigger == null)
            {
                animatorHasTrigger = false;
                int hash = Animator.StringToHash(animatorTrigger);
                foreach (var p in animator.parameters)
                    if (p.nameHash == hash && p.type == AnimatorControllerParameterType.Trigger) animatorHasTrigger = true;
            }
            return animatorHasTrigger.Value;
        }

        public void AddAmmo(int amount)
        {
            if (ammo < 0) return;
            ammo += amount;
            onAmmoChanged.Invoke(ammo);
        }
    }
}
