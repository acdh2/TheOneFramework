using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// A simple melee enemy: waits (or wanders near home), chases the player when they come close,
    /// telegraphs its attack, swings, and gets staggered when hit.
    ///
    /// Needed on the same object: AgentMover, MeleeAttack (untick readPlayerInput!), Health (faction Enemy).
    /// Optional: DamageFlash for hit feedback and a red attack warning.
    /// </summary>
    [RequireComponent(typeof(AgentMover), typeof(MeleeAttack), typeof(Health))]
    public class MeleeEnemy : MonoBehaviour
    {
        [Header("Noticing the player")]
        public float aggroRange = 8f;
        [Tooltip("Stop chasing when the player gets this far away.")]
        public float giveUpRange = 14f;
        public bool needsLineOfSight = true;
        public LayerMask sightBlockers = ~0;

        [Header("Fighting")]
        public float chaseSpeed = 3.5f;
        [Tooltip("Start a swing when the player is this close. Should be about MeleeAttack range + radius.")]
        public float attackDistance = 1.8f;
        [Tooltip("Extra wait between swings so the player gets a chance to hit back.")]
        public float timeBetweenAttacks = 0.8f;
        [Tooltip("How long the enemy is stunned after being hit. 0 = never stunned (heavy enemy).")]
        public float hitStunTime = 0.35f;

        [Header("When idle")]
        public bool wander = true;
        public float wanderRadius = 3f;
        public float wanderSpeed = 1.5f;

        [Header("Events")]
        public UnityEvent onAggro = new UnityEvent();
        public UnityEvent onGiveUp = new UnityEvent();

        public bool IsAggro => target != null;

        AgentMover mover;
        MeleeAttack attack;
        Health health;
        DamageFlash flash;
        Health target;
        Vector3 home;
        Vector3 wanderPoint;
        float wanderTimer;
        float stunTimer;
        float nextAttackTime;
        bool wasWindingUp;

        void Awake()
        {
            mover = GetComponent<AgentMover>();
            attack = GetComponent<MeleeAttack>();
            health = GetComponent<Health>();
            flash = GetComponent<DamageFlash>();
            attack.readPlayerInput = false;
            home = wanderPoint = transform.position;
        }

        void OnEnable()
        {
            health.Damaged += OnDamaged;
            health.onDied.AddListener(OnDied);
        }

        void OnDisable()
        {
            health.Damaged -= OnDamaged;
            health.onDied.RemoveListener(OnDied);
        }

        void Update()
        {
            if (health.IsDead) return;

            // Warning flash during the windup
            if (flash && attack.IsWindingUp && !wasWindingUp) flash.Telegraph(attack.windup);
            wasWindingUp = attack.IsWindingUp;

            if (stunTimer > 0f)
            {
                stunTimer -= Time.deltaTime;
                mover.Stop();
                return;
            }

            if (target == null || target.IsDead)
            {
                if (target != null) { target = null; onGiveUp.Invoke(); }
                target = FindTarget();
                if (target != null) onAggro.Invoke();
                else { Idle(); return; }
            }

            float dist = FlatDistance(target.transform.position);
            if (dist > giveUpRange)
            {
                target = null;
                onGiveUp.Invoke();
                return;
            }

            if (attack.IsAttacking)
            {
                mover.Stop();
                if (attack.IsWindingUp) mover.TurnTowards(target.transform.position); // aim during windup only
                return;
            }

            if (dist > attackDistance)
            {
                mover.MoveTo(target.transform.position, chaseSpeed);
            }
            else
            {
                mover.Stop();
                bool facing = mover.TurnTowards(target.transform.position);
                if (facing && Time.time >= nextAttackTime && attack.TryAttack())
                    nextAttackTime = Time.time + attack.windup + attack.recovery + timeBetweenAttacks;
            }
        }

        Health FindTarget()
        {
            Health best = null;
            float bestDist = aggroRange;
            foreach (var h in Health.All)
            {
                if (h.faction != Faction.Player || h.IsDead) continue;
                float d = FlatDistance(h.transform.position);
                if (d > bestDist || !CanSee(h)) continue;
                best = h;
                bestDist = d;
            }
            return best;
        }

        bool CanSee(Health h)
        {
            if (!needsLineOfSight) return true;
            Vector3 eye = transform.position + Vector3.up * 0.5f;
            Vector3 to = h.transform.position + Vector3.up * 0.5f - eye;
            if (!Physics.Raycast(eye, to.normalized, out RaycastHit hit, to.magnitude, sightBlockers, QueryTriggerInteraction.Ignore))
                return true;
            return hit.transform.IsChildOf(h.transform);
        }

        void Idle()
        {
            if (!wander) { mover.Stop(); return; }

            if (mover.HasArrived(wanderPoint, 0.4f))
            {
                mover.Stop();
                wanderTimer -= Time.deltaTime;
                if (wanderTimer <= 0f)
                {
                    Vector2 r = Random.insideUnitCircle * wanderRadius;
                    wanderPoint = home + new Vector3(r.x, 0f, r.y);
                    wanderTimer = Random.Range(1f, 3f);
                }
            }
            else mover.MoveTo(wanderPoint, wanderSpeed);
        }

        void OnDamaged(DamageInfo info)
        {
            if (hitStunTime > 0f)
            {
                stunTimer = hitStunTime;
                attack.Cancel();
            }
            // Getting hit from out of range still makes us fight back
            if (target == null && info.source)
            {
                var h = info.source.GetComponentInParent<Health>();
                if (h && h.faction == Faction.Player) { target = h; onAggro.Invoke(); }
            }
        }

        void OnDied()
        {
            attack.Cancel();
            mover.Stop();
        }

        float FlatDistance(Vector3 p)
        {
            p.y = transform.position.y;
            return Vector3.Distance(transform.position, p);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0f);
            Gizmos.DrawWireSphere(transform.position, aggroRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackDistance);
        }
    }
}
