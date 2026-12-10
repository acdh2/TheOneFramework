using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace TheOneFramework
{
    /// <summary>
    /// Lets an NPC walk to an object, using the NavMesh. Used by &lt;&lt;walk_to "NPC" "Target"&gt;&gt;.
    /// Bake the NavMeshSurface on your terrain first.
    /// If the NPC has an Animator with "Speed" and "MotionSpeed" parameters
    /// (like the Starter Assets character), the walk animation plays automatically.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class WalkToBehaviour : MonoBehaviour
    {
        private const float MaxAnimationSpeed = 5f;
        private const float TurnSpeed = 0.015f;

        private NavMeshAgent agent;
        private Animator animator;
        private float animationSpeed = 0f;

        private Transform destination;
        private float stopDistance;

        /// <summary>True while the NPC is walking somewhere.</summary>
        public bool IsWalking
        {
            get { return destination != null; }
        }

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();

            // We move the NPC ourselves, so the animation and the movement match.
            agent.updatePosition = false;
        }

        /// <summary>Starts walking to the destination. Stops 'distance' meters before it.</summary>
        public void WalkTo(GameObject target, float distance = 0f)
        {
            destination = target.transform;
            stopDistance = distance;
            UpdateAgentDestination();
        }

        public IEnumerator WaitUntilArrived()
        {
            while (IsWalking)
            {
                yield return null;
            }
        }

        private void Update()
        {
            UpdateAgentDestination();

            if (destination != null && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                destination = null;
            }

            MoveAlongPath();
        }

        private void UpdateAgentDestination()
        {
            if (destination != null)
            {
                agent.destination = destination.position - destination.forward * stopDistance;
            }
        }

        private void MoveAlongPath()
        {
            Vector3 step = agent.nextPosition - transform.position;
            float speed = step.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);

            // Smooth the speed a little, so the animation doesn't flicker.
            animationSpeed = Mathf.Min(Mathf.Lerp(animationSpeed, speed, 0.1f), MaxAnimationSpeed);
            if (animator != null)
            {
                animator.SetFloat("Speed", animationSpeed);
                animator.SetFloat("MotionSpeed", 1f);
            }

            transform.position = agent.nextPosition;
            if (agent.velocity.sqrMagnitude > 0.01f)
            {
                transform.forward = Vector3.Slerp(transform.forward, agent.velocity.normalized, TurnSpeed);
            }
        }

        // The Starter Assets animations call these. They must exist, otherwise Unity shows errors.
        private void OnFootstep(AnimationEvent animationEvent)
        {
        }

        private void OnLand(AnimationEvent animationEvent)
        {
        }
    }
}
