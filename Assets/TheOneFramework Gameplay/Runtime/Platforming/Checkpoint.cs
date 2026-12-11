using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Makes a SpawnPoint feel like a checkpoint: it changes colour and shows a "Checkpoint reached"
    /// popup (CheckpointPopupUI) the first time the player touches it.
    /// The SpawnPoint itself makes it the place where the player respawns.
    /// </summary>
    [RequireComponent(typeof(SpawnPoint))]
    [NoAutoStaticsCleanup]
    public class Checkpoint : MonoBehaviour
    {
        [Tooltip("Optional: renderer that changes colour when the player reaches this checkpoint.")]
        public Renderer indicator;
        public Color activeColor = Color.green;
        [Tooltip("Name shown by CheckpointPopupUI. Empty = no name.")]
        public string displayName = "";

        /// <summary>Any checkpoint reached for the first time (CheckpointPopupUI listens to this).</summary>
        public static event System.Action<Checkpoint> AnyActivated;
        public UnityEvent onActivated = new UnityEvent();

        private bool activated;

        private void OnEnable() => SpawnPoint.Reached += OnSpawnPointReached;
        private void OnDisable() => SpawnPoint.Reached -= OnSpawnPointReached;

        private void OnSpawnPointReached(SpawnPoint spawnPoint)
        {
            if (activated || spawnPoint.gameObject != gameObject)
            {
                return;
            }
            activated = true;
            if (indicator) indicator.material.color = activeColor;
            onActivated.Invoke();
            AnyActivated?.Invoke(this);
        }
    }
}
