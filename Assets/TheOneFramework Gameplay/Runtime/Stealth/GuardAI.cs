using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// A guard that patrols, sees and hears the player, gets suspicious, investigates and chases.
    ///
    ///   Patrol ──sees player──▶ Suspicious ──awareness full──▶ Chase ──reaches player──▶ Catch!
    ///     ▲                        │                             │
    ///     │                   loses player                  loses player
    ///     │                        ▼                             ▼
    ///     └────── gives up ◀── Investigate ◀──────── hears a noise / gets alerted
    ///
    /// Awareness (0..1) fills up while the guard can see you – faster when you're close, slower when
    /// you crouch. When it's full, you're spotted.
    ///
    /// Tick "stationary" to make a security camera / sentry that only turns and raises the alarm.
    /// Add a Health component to make the guard defeatable (sneak up from behind for a takedown!).
    /// Add a VisionCone component to show what the guard sees.
    /// </summary>
    [RequireComponent(typeof(AgentMover))]
    [NoAutoStaticsCleanup]
    public class GuardAI : MonoBehaviour
    {
        public static readonly List<GuardAI> All = new List<GuardAI>();

        public enum State { Patrol, Suspicious, Investigate, Chase }
        public enum CatchAction { KillPlayer, DamagePlayer, EventOnly }

        [Header("Patrol")]
        public Transform[] patrolPoints;
        public float patrolSpeed = 2f;
        public float waitAtPoint = 1.5f;
        [Tooltip("Never walks, only turns. For security cameras and sentries.")]
        public bool stationary = false;
        [Tooltip("When standing still, look left and right by this many degrees (0 = don't).")]
        public float lookAroundAngle = 45f;
        public float lookAroundPeriod = 4f;

        [Header("Vision")]
        public float viewDistance = 10f;
        [Range(10f, 360f)] public float viewAngle = 90f;
        [Tooltip("Eye height above this object's pivot. A default Unity capsule has its pivot in the middle, so ~0.6.")]
        public float eyeHeight = 0.6f;
        [Tooltip("What blocks the guard's sight. Usually everything.")]
        public LayerMask sightBlockers = ~0;

        [Header("Detection")]
        [Tooltip("Seconds of seeing the player (far away, standing) before they are spotted.")]
        public float timeToSpot = 1.5f;
        [Tooltip("How much faster you are spotted when right in front of the guard.")]
        public float closeRangeSpeedup = 4f;
        [Tooltip("How fast awareness drops when the guard can't see you.")]
        public float awarenessDecay = 0.25f;

        [Header("Hearing")]
        [Tooltip("1 = normal. 0 = deaf. 2 = hears noises twice as far.")]
        public float hearingMultiplier = 1f;

        [Header("Chase & search")]
        public float investigateSpeed = 3f;
        public float chaseSpeed = 4.5f;
        [Tooltip("Seconds without seeing the player before the chase turns into a search.")]
        public float loseSightTime = 2f;
        [Tooltip("Seconds spent looking around at a suspicious spot.")]
        public float searchTime = 4f;
        public float catchDistance = 1.2f;
        public CatchAction catchAction = CatchAction.KillPlayer;
        public int catchDamage = 1;
        [Tooltip("When this guard spots the player, guards within this radius come to help. 0 = off.")]
        public float alertOthersRadius = 0f;

        [Header("Events")]
        public UnityEvent onSpotted = new UnityEvent();
        public UnityEvent onLostPlayer = new UnityEvent();
        public UnityEvent onCaughtPlayer = new UnityEvent();
        public UnityEvent<State> onStateChanged = new UnityEvent<State>();

        public State CurrentState { get; private set; } = State.Patrol;
        public float Awareness { get; private set; }
        public bool IsDead => health && health.IsDead;

        AgentMover mover;
        Health health;
        StealthPlayer target;
        Vector3 lastKnownPosition;
        Vector3 investigatePoint;
        float lastSeenTime = -999f;
        float stateTime;
        float catchCooldown;
        float sweepBaseYaw;
        float homeYaw;
        Vector3 homePosition;
        int patrolIndex;
        float waitTimer;
        bool canSeeTarget;

        // --------------------------------------------------------------- setup

        void Awake()
        {
            mover = GetComponent<AgentMover>();
            health = GetComponent<Health>();
            homePosition = transform.position;
            homeYaw = sweepBaseYaw = transform.eulerAngles.y;
        }

        void OnEnable()
        {
            All.Add(this);
            NoiseSystem.NoiseMade += OnNoise;
            if (health)
            {
                health.Damaged += OnDamaged;
                health.onDied.AddListener(OnDied);
            }
        }

        void OnDisable()
        {
            All.Remove(this);
            NoiseSystem.NoiseMade -= OnNoise;
            if (health)
            {
                health.Damaged -= OnDamaged;
                health.onDied.RemoveListener(OnDied);
            }
        }

        // --------------------------------------------------------------- main loop

        /// <summary>Freeze every guard (e.g. while a conversation is running). Set back to false to continue.</summary>
        /// <summary>Set to true to freeze every guard. Guards also stand still while a dialogue runs.</summary>
        public static bool PauseAll
        {
            get => pauseAll || (FrameworkManager.Instance != null && FrameworkManager.Instance.IsDialogueRunning);
            set => pauseAll = value;
        }
        private static bool pauseAll;

        float ignorePlayerUntil;

        /// <summary>Don't see or chase the player for a while (a successful bluff, a disguise, a bribe).</summary>
        public void IgnorePlayerFor(float seconds)
        {
            ignorePlayerUntil = Time.time + seconds;
            ResetToPatrol();
        }

        void Update()
        {
            if (IsDead) return;
            if (PauseAll) { mover.Stop(); return; }
            stateTime += Time.deltaTime;
            catchCooldown -= Time.deltaTime;

            StealthPlayer seen = LookForPlayer(out float distance);
            canSeeTarget = seen != null;
            UpdateAwareness(seen, distance);

            switch (CurrentState)
            {
                case State.Patrol: UpdatePatrol(); break;
                case State.Suspicious: UpdateSuspicious(); break;
                case State.Investigate: UpdateInvestigate(); break;
                case State.Chase: UpdateChase(); break;
            }
        }

        void UpdateAwareness(StealthPlayer seen, float distance)
        {
            if (seen)
            {
                target = seen;
                lastKnownPosition = seen.transform.position;
                lastSeenTime = Time.time;

                float closeness = 1f - Mathf.Clamp01(distance / viewDistance);       // 0 = far, 1 = touching
                float rate = Mathf.Lerp(1f, closeRangeSpeedup, closeness) * seen.Visibility / Mathf.Max(0.05f, timeToSpot);
                if (CurrentState == State.Investigate) rate *= 2f;                 // already on edge
                Awareness = Mathf.Min(1f, Awareness + rate * Time.deltaTime);

                if (Awareness >= 1f && CurrentState != State.Chase) StartChase();
                else if (CurrentState == State.Patrol) SetState(State.Suspicious);
            }
            else if (CurrentState != State.Chase)
            {
                Awareness = Mathf.Max(0f, Awareness - awarenessDecay * Time.deltaTime);
            }
        }

        // --------------------------------------------------------------- states

        void UpdatePatrol()
        {
            if (stationary || patrolPoints == null || patrolPoints.Length == 0)
            {
                if (!stationary && !mover.HasArrived(homePosition))
                {
                    mover.MoveTo(homePosition, patrolSpeed);
                    sweepBaseYaw = homeYaw;
                    return;
                }
                mover.Stop();
                LookAround(homeYaw);
                return;
            }

            Transform point = patrolPoints[patrolIndex];
            if (!point) { patrolIndex = (patrolIndex + 1) % patrolPoints.Length; return; }

            if (waitTimer > 0f)
            {
                waitTimer -= Time.deltaTime;
                mover.Stop();
                LookAround(sweepBaseYaw);
                if (waitTimer <= 0f) patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                return;
            }

            mover.MoveTo(point.position, patrolSpeed);
            if (mover.HasArrived(point.position))
            {
                waitTimer = waitAtPoint;
                sweepBaseYaw = transform.eulerAngles.y;
                stateTime = 0f;
            }
        }

        void UpdateSuspicious()
        {
            mover.Stop();
            mover.TurnTowards(lastKnownPosition);

            if (Awareness <= 0f) SetState(State.Patrol);
            else if (!canSeeTarget && Time.time - lastSeenTime > 1f && Awareness > 0.4f && !stationary)
            {
                investigatePoint = lastKnownPosition;
                SetState(State.Investigate);
            }
        }

        void UpdateInvestigate()
        {
            bool arrived = stationary || mover.HasArrived(investigatePoint, 0.8f);

            if (!arrived)
            {
                mover.MoveTo(investigatePoint, investigateSpeed);
                stateTime = 0f;              // search timer starts when we get there
                sweepBaseYaw = transform.eulerAngles.y;
                return;
            }

            mover.Stop();
            if (stationary) mover.TurnTowards(investigatePoint);
            else LookAround(sweepBaseYaw, 1.5f);

            if (stateTime > searchTime)
            {
                Awareness = Mathf.Min(Awareness, 0.3f);
                SetState(State.Patrol);
            }
        }

        void UpdateChase()
        {
            Vector3 goal = canSeeTarget && target ? target.transform.position : lastKnownPosition;

            if (stationary) mover.TurnTowards(goal);
            else mover.MoveTo(goal, chaseSpeed);

            if (!stationary && target && catchCooldown <= 0f &&
                Vector3.Distance(transform.position, target.transform.position) <= catchDistance)
            {
                Catch(target);
                return;
            }

            if (Time.time - lastSeenTime > loseSightTime)
            {
                onLostPlayer.Invoke();
                Awareness = 0.6f;
                investigatePoint = lastKnownPosition;
                SetState(State.Investigate);
            }
        }

        // --------------------------------------------------------------- senses

        StealthPlayer LookForPlayer(out float distance)
        {
            distance = 0f;
            if (Time.time < ignorePlayerUntil) return null;
            Vector3 eye = transform.position + Vector3.up * eyeHeight;

            foreach (var p in StealthPlayer.All)
            {
                if (!p) continue;
                var ph = p.GetComponent<Health>();
                if (ph && ph.IsDead) continue;

                Vector3 to = p.AimPoint - eye;
                float dist = to.magnitude;
                if (dist > viewDistance) continue;

                bool alerted = CurrentState == State.Chase;
                bool veryClose = alerted && dist < 2f;          // can't hide right under a chasing guard's nose
                if (p.IsHidden && !veryClose) continue;

                Vector3 flat = new Vector3(to.x, 0f, to.z);
                if (!veryClose && Vector3.Angle(transform.forward, flat) > viewAngle * 0.5f) continue;

                if (Physics.Raycast(eye, to / dist, out RaycastHit hit, dist, sightBlockers, QueryTriggerInteraction.Ignore)
                    && !hit.transform.IsChildOf(p.transform))
                    continue; // something in the way

                distance = dist;
                return p;
            }
            return null;
        }

        void OnNoise(Vector3 position, float radius, GameObject source)
        {
            if (IsDead || !isActiveAndEnabled || source == gameObject || CurrentState == State.Chase || PauseAll) return;
            if (Vector3.Distance(transform.position, position) > radius * hearingMultiplier) return;

            investigatePoint = position;
            Awareness = Mathf.Max(Awareness, 0.35f);
            SetState(State.Investigate);
            if (stationary) mover.TurnTowards(position);
        }

        // --------------------------------------------------------------- actions

        void StartChase()
        {
            Awareness = 1f;
            SetState(State.Chase);
            onSpotted.Invoke();

            if (alertOthersRadius > 0f)
                foreach (var g in All)
                    if (g != this && Vector3.Distance(g.transform.position, transform.position) <= alertOthersRadius)
                        g.Alert(lastKnownPosition);
        }

        /// <summary>Send this guard to check out a position (alarms, other guards, buttons...).</summary>
        public void Alert(Vector3 position)
        {
            if (IsDead || CurrentState == State.Chase) return;
            investigatePoint = position;
            Awareness = Mathf.Max(Awareness, 0.7f);
            SetState(State.Investigate);
        }

        /// <summary>Overload for UnityEvents: alert towards a Transform.</summary>
        public void Alert(Transform where) { if (where) Alert(where.position); }

        void Catch(StealthPlayer p)
        {
            onCaughtPlayer.Invoke();
            var h = p.GetComponent<Health>();

            switch (catchAction)
            {
                case CatchAction.KillPlayer:
                    if (h) h.Kill();
                    break;
                case CatchAction.DamagePlayer:
                    if (h) h.TakeDamage(new DamageInfo
                    {
                        amount = catchDamage,
                        direction = (p.transform.position - transform.position).normalized,
                        knockback = 10f,
                        source = gameObject
                    });
                    catchCooldown = 1f;
                    break;
            }

            // Player is gone (dead/respawning) or this was just an event: go back to work
            if (catchAction != CatchAction.DamagePlayer || (h && h.IsDead)) ResetToPatrol();
        }

        public void ResetToPatrol()
        {
            Awareness = 0f;
            target = null;
            SetState(State.Patrol);
        }

        /// <summary>Takedowns: true when the attacker is outside the guard's view and it isn't chasing.</summary>
        public bool CanBeTakenDownBy(Vector3 attackerPosition)
        {
            if (IsDead || CurrentState == State.Chase) return false;
            Vector3 to = attackerPosition - transform.position;
            to.y = 0f;
            return Vector3.Angle(transform.forward, to) > viewAngle * 0.5f;
        }

        void OnDamaged(DamageInfo info)
        {
            if (health.IsDead) return;
            // Getting hit means we definitely know where the player is
            var attacker = info.source ? info.source.GetComponentInParent<StealthPlayer>() : null;
            if (attacker)
            {
                target = attacker;
                lastKnownPosition = attacker.transform.position;
                lastSeenTime = Time.time;
                if (CurrentState != State.Chase) StartChase();
            }
            else if (info.source) Alert(info.source.transform.position);
        }

        void OnDied()
        {
            mover.Stop();
            var cone = GetComponent<VisionCone>();
            if (cone) cone.SetVisible(false);
        }

        // --------------------------------------------------------------- helpers

        void SetState(State s)
        {
            if (s == CurrentState) { stateTime = 0f; return; }
            CurrentState = s;
            stateTime = 0f;
            waitTimer = 0f;
            sweepBaseYaw = transform.eulerAngles.y;
            onStateChanged.Invoke(s);
        }

        void LookAround(float baseYaw, float speedMultiplier = 1f)
        {
            if (lookAroundAngle <= 0f) { mover.TurnTowardsYaw(baseYaw); return; }
            float t = stateTime * speedMultiplier * Mathf.PI * 2f / Mathf.Max(0.1f, lookAroundPeriod);
            mover.TurnTowardsYaw(baseYaw + Mathf.Sin(t) * lookAroundAngle);
        }

        void OnDrawGizmosSelected()
        {
            Vector3 eye = transform.position + Vector3.up * eyeHeight;
            Gizmos.color = Color.yellow;
            Vector3 left = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward * viewDistance;
            Vector3 right = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward * viewDistance;
            Gizmos.DrawLine(eye, eye + left);
            Gizmos.DrawLine(eye, eye + right);
            Gizmos.DrawLine(eye + left, eye + transform.forward * viewDistance);
            Gizmos.DrawLine(eye + right, eye + transform.forward * viewDistance);

            if (patrolPoints == null) return;
            Gizmos.color = Color.red;
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                var a = patrolPoints[i];
                var b = patrolPoints[(i + 1) % patrolPoints.Length];
                if (a && b) Gizmos.DrawLine(a.position + Vector3.up * 0.1f, b.position + Vector3.up * 0.1f);
                if (a) Gizmos.DrawSphere(a.position, 0.2f);
            }
        }
    }
}
