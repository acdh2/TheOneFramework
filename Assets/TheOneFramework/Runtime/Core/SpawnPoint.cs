using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// A place where the player can (re)spawn.
    /// When the player touches a SpawnPoint, it becomes the new respawn location.
    /// </summary>
    public class SpawnPoint : MonoBehaviour
    {
        [Tooltip("The player starts here when this scene begins.")]
        public bool startHere = false;

        /// <summary>
        /// Finds where the player should start:
        /// the SpawnPoint with the given name, otherwise the one marked "Start Here",
        /// otherwise any SpawnPoint. Returns null if the scene has no SpawnPoints.
        /// </summary>
        public static SpawnPoint FindStartPoint(string spawnPointName)
        {
            SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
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
