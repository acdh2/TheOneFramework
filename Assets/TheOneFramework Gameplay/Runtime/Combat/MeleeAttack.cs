using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// A melee swing with a small combo. Used by the player (readPlayerInput ON) and by MeleeEnemy.
    ///
    /// Every swing has three phases:
    ///   windup   – the "telegraph": the attack is coming but doesn't hurt yet
    ///   hit      – one check for everything inside the hit sphere in front of the attacker
    ///   recovery – can't attack again yet (this is the moment to punish an attacker!)
    ///
    /// Press attack again during or shortly after a swing to continue the combo.
    /// The last hit of the combo (the "finisher") does extra damage and knockback.
    ///
    /// Stealth bonus: hitting an unaware GuardAI from outside its view is an instant takedown.
    /// </summary>
    public class MeleeAttack : MonoBehaviour
    {
        [Header("Who")]
        public bool readPlayerInput = true;
        [Tooltip("Leave empty to use the Health on this object. Decides who we're allowed to hurt.")]
        public Health owner;

        [Header("Damage")]
        public int damage = 1;
        public float knockback = 6f;
        [Tooltip("Number of swings in a combo. 1 = no combo.")]
        [Min(1)] public int comboLength = 3;
        public float finisherDamageMultiplier = 2f;
        public float finisherKnockbackMultiplier = 2f;
        [Tooltip("Sneak attacks on unaware guards. 0 = off.")]
        public int takedownDamage = 999;

        [Header("Timing (seconds)")]
        public float windup = 0.1f;
        public float recovery = 0.25f;
        [Tooltip("Time after a swing in which pressing attack continues the combo.")]
        public float comboWindow = 0.4f;
        [Tooltip("Pause after the full combo.")]
        public float finisherCooldown = 0.5f;

        [Header("Hit area")]
        public float range = 1.1f;
        public float radius = 0.9f;
        [Tooltip("Height of the hit sphere above the pivot. 0.5 works for centre and feet pivots.")]
        public float height = 0.5f;
        public LayerMask hitLayers = ~0;

        [Header("Feel")]
        [Tooltip("Movement speed while swinging (player only).")]
        [Range(0f, 1f)] public float moveSpeedWhileAttacking = 0.25f;
        [Tooltip("Small step forward on every swing (player only).")]
        public float lungeSpeed = 3f;
        [Tooltip("Noise radius for guards. 0 = silent.")]
        public float attackNoise = 4f;
        [Tooltip("Optional: sets this trigger on the Animator every swing (empty = the Animator on this object). Skipped if the Animator has no such trigger.")]
        public Animator animator;
        public string animatorTrigger = "Attack";

        [Header("Events")]
        public UnityEvent<int> onAttackStarted = new UnityEvent<int>();   // combo step (0, 1, 2...)
        public UnityEvent onHit = new UnityEvent();
        public UnityEvent onTakedown = new UnityEvent();

        public bool IsAttacking { get; private set; }
        /// <summary>True during windup – enemies use this to show a warning.</summary>
        public bool IsWindingUp { get; private set; }

        IPlayerCharacter character;   // the player's movement script (PlayerMotor or a bridge), if any
        int animatorTriggerHash;
        bool? animatorHasTrigger;
        int comboStep = -1;
        float comboWindowEnd;
        float nextAttackTime;
        bool queuedAttack;
        Coroutine routine;

        void Awake()
        {
            if (!owner) owner = GetComponent<Health>();
            character = GetComponent<IPlayerCharacter>();
            if (!animator) animator = GetComponent<Animator>();
        }

        void Update()
        {
            if (!readPlayerInput) return;
            if (character != null && !character.InputEnabled) return;
            if (GameInput.AttackPressed) TryAttack();
        }

        /// <summary>Start a swing (or queue the next combo swing). Returns true if anything happened.</summary>
        public bool TryAttack()
        {
            if (owner && owner.IsDead) return false;
            if (IsAttacking)
            {
                if (comboStep < comboLength - 1) queuedAttack = true;
                return queuedAttack;
            }
            if (Time.time < nextAttackTime) return false;

            bool continueCombo = Time.time <= comboWindowEnd && comboStep < comboLength - 1;
            comboStep = continueCombo ? comboStep + 1 : 0;
            routine = StartCoroutine(AttackRoutine());
            return true;
        }

        /// <summary>Interrupt the current swing (e.g. when we get hit).</summary>
        public void Cancel()
        {
            if (routine != null) StopCoroutine(routine);
            routine = null;
            IsAttacking = IsWindingUp = queuedAttack = false;
            comboStep = -1;
            if (character != null) character.SpeedMultiplier = 1f;
        }

        IEnumerator AttackRoutine()
        {
            IsAttacking = true;
            IsWindingUp = true;
            queuedAttack = false;
            bool finisher = comboStep == comboLength - 1 && comboLength > 1;

            if (character != null)
            {
                character.SpeedMultiplier = moveSpeedWhileAttacking;
                if (lungeSpeed > 0f) character.AddImpulse(transform.forward * lungeSpeed);
            }
            if (AnimatorHasTrigger())
            {
                // Which swing of the combo this is (0, 1, 2): the Animator picks the matching animation.
                foreach (var p in animator.parameters)
                    if (p.name == "ComboStep" && p.type == AnimatorControllerParameterType.Float) animator.SetFloat("ComboStep", comboStep);
                animator.SetTrigger(animatorTriggerHash);
            }
            onAttackStarted.Invoke(comboStep);

            yield return new WaitForSeconds(windup);
            IsWindingUp = false;

            DoHit(finisher);
            NoiseSystem.Emit(transform.position, attackNoise, gameObject);

            yield return new WaitForSeconds(recovery);

            if (character != null) character.SpeedMultiplier = 1f;
            IsAttacking = false;
            routine = null;

            if (finisher)
            {
                nextAttackTime = Time.time + finisherCooldown;
                comboStep = -1;
            }
            else
            {
                comboWindowEnd = Time.time + comboWindow;
                if (queuedAttack) TryAttack();
            }
        }

        void DoHit(bool finisher)
        {
            Vector3 center = HitCenter;
            Faction myFaction = owner ? owner.faction : Faction.Neutral;
            var alreadyHit = new HashSet<Health>();
            bool hitSomething = false;

            foreach (var col in Physics.OverlapSphere(center, radius, hitLayers, QueryTriggerInteraction.Ignore))
            {
                var target = col.GetComponentInParent<Health>();
                if (!target || target == owner || target.transform.IsChildOf(transform)) continue;
                if (!alreadyHit.Add(target)) continue;
                if (owner && !target.CanBeHurtBy(myFaction)) continue;

                Vector3 dir = target.transform.position - transform.position;
                dir.y = 0f;
                dir = dir.sqrMagnitude > 0.001f ? dir.normalized : transform.forward;

                int dmg = finisher ? Mathf.RoundToInt(damage * finisherDamageMultiplier) : damage;
                float kb = finisher ? knockback * finisherKnockbackMultiplier : knockback;

                var guard = target.GetComponent<GuardAI>();
                bool takedown = takedownDamage > 0 && guard && guard.CanBeTakenDownBy(transform.position);
                if (takedown) dmg = takedownDamage;

                bool applied = target.TakeDamage(new DamageInfo
                {
                    amount = dmg,
                    direction = dir,
                    knockback = kb,
                    source = gameObject
                });
                if (!applied) continue;

                hitSomething = true;
                if (takedown) onTakedown.Invoke();

                // Knockback for things that aren't the player (player controllers handle it themselves)
                if (target.GetComponent<IPlayerCharacter>() == null)
                {
                    var agent = target.GetComponent<AgentMover>();
                    if (agent) agent.AddKnockback(dir * kb);
                    else if (col.attachedRigidbody && !col.attachedRigidbody.isKinematic)
                        col.attachedRigidbody.AddForce(dir * kb + Vector3.up * kb * 0.3f, ForceMode.VelocityChange);
                }
            }

            // Also shove loose physics objects that have no Health
            foreach (var col in Physics.OverlapSphere(center, radius, hitLayers, QueryTriggerInteraction.Ignore))
            {
                var body = col.attachedRigidbody;
                if (!body || body.isKinematic || body.transform.IsChildOf(transform) || body.GetComponentInParent<Health>()) continue;
                body.AddForce(transform.forward * knockback * 0.5f + Vector3.up, ForceMode.VelocityChange);
            }

            if (hitSomething) onHit.Invoke();
        }

        /// <summary>Only fire the trigger if the Animator really has it (no warnings for models without an attack animation).</summary>
        bool AnimatorHasTrigger()
        {
            if (!animator || string.IsNullOrEmpty(animatorTrigger) || !animator.isActiveAndEnabled) return false;
            if (animatorHasTrigger == null)
            {
                animatorHasTrigger = false;
                animatorTriggerHash = Animator.StringToHash(animatorTrigger);
                foreach (var p in animator.parameters)
                    if (p.nameHash == animatorTriggerHash && p.type == AnimatorControllerParameterType.Trigger)
                        animatorHasTrigger = true;
            }
            return animatorHasTrigger.Value;
        }

        Vector3 HitCenter => transform.position + transform.forward * range + Vector3.up * height;

        void OnDrawGizmosSelected()
        {
            Gizmos.color = IsWindingUp ? Color.yellow : (IsAttacking ? Color.red : new Color(1f, 0.4f, 0.2f, 0.6f));
            Gizmos.DrawWireSphere(HitCenter, radius);
        }
    }
}
