using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Put on the player next to Health. When the player dies, they come back at the last SpawnPoint
    /// they touched (the same place the framework respawns them after a fall).
    /// Touching a solid object with a KillZone (a lava floor) also kills the player.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class PlayerRespawn : MonoBehaviour
    {
        [Tooltip("Seconds between dying and coming back.")]
        public float respawnDelay = 1f;
        [Tooltip("Restart the whole scene instead of respawning at the last SpawnPoint.")]
        public bool reloadSceneInstead = false;
        [Tooltip("Objects to hide while dead (for example the player model).")]
        public GameObject[] hideWhileDead = new GameObject[0];

        public UnityEvent onRespawned = new UnityEvent();

        public bool IsRespawning { get; private set; }

        private Health health;

        private void Awake()
        {
            health = GetComponent<Health>();
        }

        private void OnEnable() => health.onDied.AddListener(OnDied);
        private void OnDisable() => health.onDied.RemoveListener(OnDied);

        private void OnDied()
        {
            if (!IsRespawning)
            {
                StartCoroutine(RespawnRoutine(respawnDelay));
            }
        }

        // Landing on a SOLID object with a KillZone (a lava floor, the ground under a platforming course).
        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (!IsRespawning && !health.IsDead && hit.collider.GetComponentInParent<KillZone>())
            {
                health.Kill();
            }
        }

        /// <summary>Respawns right away, without dying first.</summary>
        public void Respawn()
        {
            if (!IsRespawning)
            {
                StartCoroutine(RespawnRoutine(0f));
            }
        }

        private IEnumerator RespawnRoutine(float delay)
        {
            IsRespawning = true;
            Player player = GetComponent<Player>();
            if (player != null)
            {
                player.DisableControls(this);
            }
            foreach (GameObject go in hideWhileDead)
            {
                if (go) go.SetActive(false);
            }

            yield return new WaitForSeconds(delay);

            if (reloadSceneInstead)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                yield break;
            }

            if (player != null)
            {
                player.Respawn();
            }
            // The framework moves the player in LateUpdate: wait for that before giving back control.
            yield return null;

            health.ResetHealth();
            foreach (GameObject go in hideWhileDead)
            {
                if (go) go.SetActive(true);
            }
            if (player != null)
            {
                player.EnableControls(this);
            }

            IsRespawning = false;
            onRespawned.Invoke();
        }
    }
}
