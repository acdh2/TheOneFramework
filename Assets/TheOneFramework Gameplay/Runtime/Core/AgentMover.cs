using UnityEngine;
using UnityEngine.AI;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Moves an AI character (guard, enemy). Used by GuardAI and MeleeEnemy.
    ///
    /// Two modes, picked automatically:
    ///  - WITH a NavMeshAgent on the same object and a baked NavMesh: walks around walls properly.
    ///  - WITHOUT: walks in a straight line to the target. Fine for open rooms and quick prototypes,
    ///    but it will walk into walls. Add a NavMeshAgent + bake a NavMesh when that becomes a problem.
    /// </summary>
    [DisallowMultipleComponent]
    public class AgentMover : MonoBehaviour
    {
        public float speed = 3f;
        [Tooltip("Degrees per second.")]
        public float turnSpeed = 540f;
        [Tooltip("How fast knockback slows down.")]
        public float knockbackDrag = 12f;

        NavMeshAgent agent;
        Vector3 knockback;
        Vector3 lastDestination = new Vector3(float.NaN, 0, 0);

        public bool UsingNavMesh => agent != null && agent.enabled && agent.isOnNavMesh;
        public bool IsKnockedBack => knockback.sqrMagnitude > 0.25f;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            if (agent) agent.updateRotation = false; // we rotate ourselves so it's consistent in both modes
        }

        /// <summary>Call every frame while you want to keep moving toward target.</summary>
        public void MoveTo(Vector3 target, float moveSpeed)
        {
            if (UsingNavMesh)
            {
                agent.isStopped = false;
                agent.speed = moveSpeed;
                if (float.IsNaN(lastDestination.x) || (lastDestination - target).sqrMagnitude > 0.04f)
                {
                    agent.SetDestination(target);
                    lastDestination = target;
                }
                if (agent.desiredVelocity.sqrMagnitude > 0.01f) TurnTowards(transform.position + agent.desiredVelocity);
            }
            else
            {
                Vector3 to = Flat(target - transform.position);
                if (to.sqrMagnitude < 0.0001f) return;
                transform.position += Vector3.ClampMagnitude(to.normalized * moveSpeed * Time.deltaTime, to.magnitude);
                TurnTowards(target);
            }
        }

        public void MoveTo(Vector3 target) => MoveTo(target, speed);

        public void Stop()
        {
            if (UsingNavMesh)
            {
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
                lastDestination = new Vector3(float.NaN, 0, 0);
            }
        }

        /// <summary>True when we're within 'tolerance' metres of target (ignoring height).</summary>
        public bool HasArrived(Vector3 target, float tolerance = 0.3f)
        {
            return Flat(target - transform.position).sqrMagnitude <= tolerance * tolerance;
        }

        /// <summary>Rotate (over time) to look at a point. Returns true when facing it.</summary>
        public bool TurnTowards(Vector3 point)
        {
            Vector3 dir = Flat(point - transform.position);
            if (dir.sqrMagnitude < 0.0001f) return true;
            Quaternion goal = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, turnSpeed * Time.deltaTime);
            return Quaternion.Angle(transform.rotation, goal) < 5f;
        }

        /// <summary>Rotate by a fixed yaw angle (used for "looking around").</summary>
        public void TurnTowardsYaw(float yaw)
        {
            Quaternion goal = Quaternion.Euler(0f, yaw, 0f);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, turnSpeed * 0.3f * Time.deltaTime);
        }

        public void AddKnockback(Vector3 velocity)
        {
            knockback += Flat(velocity);
        }

        void Update()
        {
            if (knockback.sqrMagnitude < 0.0001f) return;
            Vector3 step = knockback * Time.deltaTime;
            if (UsingNavMesh) agent.Move(step);
            else transform.position += step;
            knockback = Vector3.MoveTowards(knockback, Vector3.zero, knockbackDrag * Time.deltaTime);
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
    }
}
