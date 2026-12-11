using UnityEngine;
using UnityEngine.Events;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework
{
    /// <summary>
    /// A place where the player can (re)spawn.
    /// When the player touches a SpawnPoint, it becomes the new respawn location.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class SpawnPoint : MonoBehaviour
    {
        [Tooltip("The player starts here when this scene begins.")]
        public bool startHere = false;

        [Tooltip("Called when the player touches this SpawnPoint.")]
        public UnityEvent onReached = new UnityEvent();

        /// <summary>Called when the player touches any SpawnPoint.</summary>
        public static event System.Action<SpawnPoint> Reached;

        /// <summary>Called by the player when it touches this SpawnPoint.</summary>
        public void NotifyReached()
        {
            onReached.Invoke();
            Reached?.Invoke(this);
        }

        /// <summary>
        /// Finds where the player should start:
        /// the SpawnPoint with the given name, otherwise the one marked "Start Here",
        /// otherwise any SpawnPoint. Returns null if the scene has no SpawnPoints.
        /// </summary>
        public static SpawnPoint FindStartPoint(string spawnPointName)
        {
            SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>();
            if (spawnPoints.Length == 0)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(spawnPointName))
            {
                foreach (SpawnPoint spawnPoint in spawnPoints)
                {
                    if (spawnPoint.name == spawnPointName)
                    {
                        return spawnPoint;
                    }
                }
                Debug.LogWarning($"There is no SpawnPoint called '{spawnPointName}' in this scene.");
            }

            foreach (SpawnPoint spawnPoint in spawnPoints)
            {
                if (spawnPoint.startHere)
                {
                    return spawnPoint;
                }
            }

            return spawnPoints[0];
        }
    }
}
