using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework
{
    /// <summary>
    /// Add this to an object to let the player activate it by holding E nearby.
    /// It activates all PlayerActivatable components on the object.
    /// </summary>
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class ProximityTrigger : MonoBehaviour
    {
        /// <summary>All ProximityTriggers that are currently active in the game.</summary>
        public static readonly List<ProximityTrigger> All = new List<ProximityTrigger>();

        [Tooltip("How many seconds the player has to hold E.")]
        public float holdDuration = 1.5f;

        [Tooltip("Moves the 'E' icon. By default it appears just above the object.")]
        public Vector3 iconOffset = new Vector3(0f, 0.5f, 0f);

        [Tooltip("The object to activate. Leave empty to activate this object.")]
        public GameObject target;

        private Collider ownCollider;
        private Renderer ownRenderer;

        // Clears the list when the game starts, also when Unity doesn't reload scripts on Play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticValues()
        {
            All.Clear();
        }

        private void Awake()
        {
            ownCollider = GetComponent<Collider>();
            ownRenderer = GetComponent<Renderer>();
        }

        private void OnEnable()
        {
            All.Add(this);
        }

        private void OnDisable()
        {
            All.Remove(this);
        }

        private GameObject GetTarget()
        {
            return target != null ? target : gameObject;
        }

        /// <summary>
        /// True if the E should be shown: when at least one PlayerActivatable on the target can be activated now.
        /// Without any PlayerActivatable the E is shown too, so you can see that the trigger works;
        /// activating it then gives a warning in the Console.
        /// </summary>
        public bool IsAvailable()
        {
            PlayerActivatable[] activatables = GetTarget().GetComponents<PlayerActivatable>();
            if (activatables.Length == 0)
            {
                return true;
            }

            foreach (PlayerActivatable activatable in activatables)
            {
                if (activatable.IsAvailable())
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Activates all PlayerActivatables on the target.</summary>
        public void Activate()
        {
            PlayerActivatable[] activatables = GetTarget().GetComponents<PlayerActivatable>();
            if (activatables.Length == 0)
            {
                Debug.LogWarning($"GameObject '{GetTarget().name}' was activated but has no PlayerActivatable on it.", GetTarget());
                return;
            }

            foreach (PlayerActivatable activatable in activatables)
            {
                activatable.Activate();
            }
        }

        /// <summary>The distance from a point to the edge of this object.</summary>
        public float DistanceTo(Vector3 point)
        {
            Vector3 closestPoint = transform.position;

            if (ownCollider != null && ownCollider.enabled)
            {
                // ClosestPoint only works for simple colliders, so we use the bounds for mesh colliders.
                bool isSimpleCollider = !(ownCollider is MeshCollider meshCollider) || meshCollider.convex;
                closestPoint = isSimpleCollider ? ownCollider.ClosestPoint(point) : ownCollider.bounds.ClosestPoint(point);
            }

            return Vector3.Distance(point, closestPoint);
        }

        /// <summary>Where the 'E' icon should be shown.</summary>
        public Vector3 GetIconPosition()
        {
            Bounds bounds;
            if (ownRenderer != null)
            {
                bounds = ownRenderer.bounds;
            }
            else if (ownCollider != null)
            {
                bounds = ownCollider.bounds;
            }
            else
            {
                return transform.position + iconOffset;
            }

            Vector3 topOfObject = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
            return topOfObject + iconOffset;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, FrameworkSettings.Instance.interactionDistance);
        }
    }
}
