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

        [Header("Hearing")]
        [Tooltip("Walk to noises (a thrown rock, footsteps, a fight). Easy to lure away.")]
        public bool hearsNoises = true;
        [Tooltip("How long it keeps looking for a noise before it forgets.")]
        public float investigateTime = 6f;
        [Tooltip("A noise closer than the player makes it forget the player for this long. 0 = never distracted while chasing.")]
        public float distractionTime = 3f;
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
        Vector3 noisePoint;
        float investigateUntil;
        float distractedUntil;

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
            NoiseSystem.NoiseMade += OnNoise;
            health.Damaged += OnDamaged;
            health.onDied.AddListener(OnDied);
        }

        void OnDisable()
        {
            NoiseSystem.NoiseMade -= OnNoise;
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

            // Distracted by a noise: forget the player for a moment.
            if (target != null && Time.time < distractedUntil) { target = null; onGiveUp.Invoke(); }

            if (target == null || target.IsDead)
            {
                if (target != null) { target = null; onGiveUp.Invoke(); }
                target = Time.time < distractedUntil ? null : FindTarget();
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

        void OnNoise(Vector3 position, float radius, GameObject source)
        {
            if (!hearsNoises || health.IsDead || source == gameObject) return;
            float distance = FlatDistance(position);
            if (distance > radius) return;

            // Chasing the player, but something closer makes a noise: go and look (zombies are not smart).
            if (target != null && source != target.gameObject && distractionTime > 0f && distance < FlatDistance(target.transform.position))
            {
                distractedUntil = Time.time + distractionTime;
            }
            if (target == null || Time.time < distractedUntil)
            {
                noisePoint = position;
                investigateUntil = Time.time + investigateTime;
            }
        }

        void Idle()
        {
            if (Time.time < investigateUntil)
            {
                if (mover.HasArrived(noisePoint, 0.8f)) { home = wanderPoint = noisePoint; investigateUntil = 0f; }
                else { mover.MoveTo(noisePoint, chaseSpeed); return; }
            }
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
