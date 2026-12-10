using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// When the player touches this object, they go back to the last SpawnPoint.
    /// Use it for water, lava, pits, ... The object needs a collider.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class RespawnZone : MonoBehaviour
    {
    }
}
