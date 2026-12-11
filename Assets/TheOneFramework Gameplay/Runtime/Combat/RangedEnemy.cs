using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// An enemy that shoots: notices the player, keeps its distance (moves closer when too far,
    /// backs off when too close), aims for a moment – glowing red if it has a DamageFlash – and fires.
    ///
    /// Needed on the same object: AgentMover, Shooter (untick Read Player Input!), Health (faction Enemy).
    /// Give the Shooter a slow projectile (e.g. speed 15–20) so players can dodge.
    /// </summary>
    [RequireComponent(typeof(AgentMover), typeof(Shooter), typeof(Health))]
    public class RangedEnemy : MonoBehaviour
    {
        [Header("Noticing the player")]
        public float aggroRange = 15f;
        public float giveUpRange = 25f;
        public bool needsLineOfSight = true;
        public LayerMask sightBlockers = ~0;

        [Header("Distance")]
        [Tooltip("Back off when the player is closer than this.")]
        public float minDistance = 5f;
        [Tooltip("Move closer when the player is further than this.")]
        public float maxDistance = 11f;
        public float moveSpeed = 3f;

        [Header("Shooting")]
        [Tooltip("Seconds of aiming (warning) before each shot.")]
        public float aimTime = 0.6f;
        public float timeBetweenShots = 1.2f;
        [Tooltip("Misses by up to this many metres. 0 = perfect aim.")]
        public float inaccuracy = 0.6f;
        [Tooltip("How long it's stunned after being hit. 0 = never.")]
        public float hitStunTime = 0.3f;

        [Header("Events")]
        public UnityEvent onAggro = new UnityEvent();
        public UnityEvent onGiveUp = new UnityEvent();

        public bool IsAggro => target != null;

        AgentMover mover;
        Shooter shooter;
        Health health;
        DamageFlash flash;
        Health target;
        float aimTimer;
        float nextShotTime;
        float stunTimer;

        void Awake()
        {
            mover = GetComponent<AgentMover>();
            shooter = GetComponent<Shooter>();
            health = GetComponent<Health>();
            flash = GetComponent<DamageFlash>();
            shooter.readPlayerInput = false;
            shooter.showCrosshair = false;
        }

        void OnEnable() => health.Damaged += OnDamaged;
        void OnDisable() => health.Damaged -= OnDamaged;

        void Update()
        {
            if (health.IsDead) return;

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
                if (target == null) { mover.Stop(); aimTimer = 0f; return; }
                onAggro.Invoke();
            }

            Vector3 targetPos = target.transform.position;
            float dist = FlatDistance(targetPos);
            if (dist > giveUpRange)
            {
                target = null;
                aimTimer = 0f;
                onGiveUp.Invoke();
                return;
            }

            bool canSee = CanSee(target);

            // Movement: keep a comfortable distance, but walk towards the player until we can see them
            if (!canSee || dist > maxDistance) mover.MoveTo(targetPos, moveSpeed);
            else if (dist < minDistance)
            {
                Vector3 away = transform.position - targetPos;
                away.y = 0f;
                mover.MoveTo(transform.position + away.normalized * 2f, moveSpeed);
            }
            else mover.Stop();

            if (!canSee) { aimTimer = 0f; return; }
            mover.TurnTowards(targetPos);

            // Aim, then shoot
            if (Time.time < nextShotTime || dist > maxDistance + 2f || shooter.IsReloading) { aimTimer = 0f; return; }
            if (aimTimer <= 0f && flash) flash.Telegraph(aimTime);
            aimTimer += Time.deltaTime;
            if (aimTimer < aimTime) return;

            Vector3 aim = AimPoint(target) + Random.insideUnitSphere * inaccuracy;
            shooter.ShootAt(aim);
            nextShotTime = Time.time + timeBetweenShots;
            aimTimer = 0f;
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

        static Vector3 AimPoint(Health h)
        {
            var character = h.GetComponent<IPlayerCharacter>();
            return character != null ? character.CenterPosition : h.transform.position + Vector3.up;
        }

        bool CanSee(Health h)
        {
            if (!needsLineOfSight) return true;
            Vector3 eye = shooter.MuzzlePosition();
            Vector3 to = AimPoint(h) - eye;
            if (!Physics.Raycast(eye, to.normalized, out RaycastHit hit, to.magnitude, sightBlockers, QueryTriggerInteraction.Ignore))
                return true;
            return hit.transform.IsChildOf(h.transform) || hit.transform.IsChildOf(transform);
        }

        void OnDamaged(DamageInfo info)
        {
            if (hitStunTime > 0f) { stunTimer = hitStunTime; aimTimer = 0f; }
            if (target == null && info.source)
            {
                var h = info.source.GetComponentInParent<Health>();
                if (h && h.faction == Faction.Player) { target = h; onAggro.Invoke(); }
            }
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
            Gizmos.DrawWireSphere(transform.position, maxDistance);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, minDistance);
        }
    }
}
