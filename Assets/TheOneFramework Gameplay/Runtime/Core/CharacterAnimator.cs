using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Connects a character's Animator to the gameplay scripts on it, so you don't have to:
    /// - "Hit" (trigger) when its Health takes damage, "Dead" (bool) while it is dead.
    /// - "Attack" (trigger) when its MeleeAttack swings.
    /// - "Speed" (float, metres per second) from how fast it moves. Turn this off on the player:
    ///   the Starter Assets controller sets Speed itself.
    /// - "Searching" (bool) while a GuardAI searches for the player.
    /// Parameters the Animator doesn't have are skipped.
    /// </summary>
    public class CharacterAnimator : MonoBehaviour
    {
        [Tooltip("Empty = the Animator on this object or its children.")]
        public Animator animator;
        [Tooltip("Set the Animator's Speed from how fast this object moves (enemies). Off for the player.")]
        public bool driveSpeed = true;
        [Tooltip("How quickly the Speed parameter follows the real speed.")]
        public float speedSmoothing = 8f;

        private Health health;
        private MeleeAttack melee;
        private GuardAI guard;
        private Vector3 lastPosition;
        private float speed;

        private void Awake()
        {
            if (!animator) animator = GetComponentInChildren<Animator>();
            health = GetComponent<Health>();
            melee = GetComponent<MeleeAttack>();
            guard = GetComponent<GuardAI>();
            lastPosition = transform.position;
        }

        private void OnEnable()
        {
            if (health)
            {
                health.Damaged += OnDamaged;
                health.onDied.AddListener(OnDied);
            }
            if (melee) melee.onAttackStarted.AddListener(OnAttack);
        }

        private void OnDisable()
        {
            if (health)
            {
                health.Damaged -= OnDamaged;
                health.onDied.RemoveListener(OnDied);
            }
            if (melee) melee.onAttackStarted.RemoveListener(OnAttack);
        }

        private void Update()
        {
            if (!animator) return;
            if (health) SetBool("Dead", health.IsDead);
            if (guard) SetBool("Searching", (guard.CurrentState == GuardAI.State.Suspicious || guard.CurrentState == GuardAI.State.Investigate) && speed < 0.3f);

            if (driveSpeed && Time.deltaTime > 0f)
            {
                Vector3 delta = transform.position - lastPosition;
                delta.y = 0f;
                float now = delta.magnitude / Time.deltaTime;
                speed = Mathf.Lerp(speed, now, 1f - Mathf.Exp(-speedSmoothing * Time.deltaTime));
                SetFloat("Speed", speed);
            }
            lastPosition = transform.position;
        }

        private void OnDamaged(DamageInfo info)
        {
            if (health && !health.IsDead) SetTrigger("Hit");
        }

        private void OnDied() => SetBool("Dead", true);

        private void OnAttack(int comboStep)
        {
            // The player's MeleeAttack sets the trigger itself; enemies use this.
            if (melee && melee.readPlayerInput) return;
            SetTrigger("Attack");
        }

        private bool Has(string name, AnimatorControllerParameterType type)
        {
            if (!animator || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null) return false;
            foreach (AnimatorControllerParameter p in animator.parameters)
            {
                if (p.name == name && p.type == type) return true;
            }
            return false;
        }

        private void SetTrigger(string name) { if (Has(name, AnimatorControllerParameterType.Trigger)) animator.SetTrigger(name); }
        private void SetBool(string name, bool value) { if (Has(name, AnimatorControllerParameterType.Bool)) animator.SetBool(name, value); }
        private void SetFloat(string name, float value) { if (Has(name, AnimatorControllerParameterType.Float)) animator.SetFloat(name, value); }
    }
}
