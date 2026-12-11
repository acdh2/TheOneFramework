using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework
{
    /// <summary>
    /// Added to the player automatically when a scene starts. You don't add this yourself.
    ///
    /// The framework looks for the GameObject with the tag "Player".
    /// If there is none, it uses the first object with a CharacterController.
    /// This works with the ThirdPersonController from Unity's Starter Assets,
    /// but also with your own player.
    /// </summary>
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class Player : MonoBehaviour
    {
        public static Player Instance { get; private set; }

        public CharacterController CharacterController { get; private set; }

        /// <summary>False while something (a menu, a dialogue choice, a cutscene) has frozen the player.</summary>
        public bool ControlsEnabled
        {
            get { return controlLocks.Count == 0; }
        }

        // Everything that currently wants the player frozen. The player can move again when this list is empty.
        private readonly List<object> controlLocks = new List<object>();
        private bool controlsWereEnabled = true;

        // Used for players that are not Starter Assets players: the scripts we turned off.
        private readonly List<Behaviour> disabledBehaviours = new List<Behaviour>();

        private Vector3 respawnPosition;
        private Quaternion respawnRotation;

        private bool hasPendingTeleport;
        private Vector3 teleportPosition;
        private Quaternion teleportRotation;

        private CursorLockMode lastCursorState = (CursorLockMode)(-1);

        /// <summary>
        /// Finds the player in the current scene and adds everything the framework needs.
        /// Called by the FrameworkManager every time a scene is loaded.
        /// </summary>
        public static void SetUp(string spawnPointName)
        {
            GameObject playerObject = FindPlayerObject();
            if (playerObject == null)
            {
                Debug.LogWarning("TheOneFramework: there is no player in this scene. Add a player with the tag 'Player' and a CharacterController.");
                return;
            }

            Player player = AddIfMissing<Player>(playerObject);
            AddIfMissing<PlayerInteractor>(playerObject);
#if THEONEFRAMEWORK_STARTERASSETS
            if (playerObject.GetComponent<StarterAssets.StarterAssetsInputs>() != null)
            {
                AddIfMissing<StarterAssetsBridge>(playerObject);
            }
#endif
            player.MoveToStart(spawnPointName);
        }

        private static GameObject FindPlayerObject()
        {
            GameObject taggedObject = GameObject.FindWithTag("Player");
            if (taggedObject != null && taggedObject.GetComponent<CharacterController>() != null)
            {
                return taggedObject;
            }

            CharacterController characterController = FindAnyObjectByType<CharacterController>();
            if (characterController != null)
            {
                return characterController.gameObject;
            }

            return taggedObject;
        }

        private static T AddIfMissing<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            if (component == null)
            {
                component = target.AddComponent<T>();
            }
            return component;
        }

        private void Awake()
        {
            Instance = this;
            CharacterController = GetComponent<CharacterController>();
            respawnPosition = transform.position;
            respawnRotation = transform.rotation;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (transform.position.y < FrameworkSettings.Instance.fallHeight)
            {
                Respawn();
            }

            if (ControlsEnabled != controlsWereEnabled)
            {
                controlsWereEnabled = ControlsEnabled;
                ApplyControlState();
            }

            UpdateCursor();
        }

        private void LateUpdate()
        {
            if (hasPendingTeleport)
            {
                hasPendingTeleport = false;
                TeleportImmediately(teleportPosition, teleportRotation);
            }
        }

        // ---------- Controls ----------

        /// <summary>
        /// Freezes the player. Pass something that identifies who froze the player,
        /// so the player only moves again when everyone has called EnableControls.
        /// </summary>
        public void DisableControls(object owner)
        {
            if (!controlLocks.Contains(owner))
            {
                controlLocks.Add(owner);
            }
        }

        public void EnableControls(object owner)
        {
            controlLocks.Remove(owner);
        }

        private void ApplyControlState()
        {
            // A Starter Assets player is handled by the StarterAssetsBridge.
            if (GetComponent<IPlayerControlsBridge>() != null)
            {
                return;
            }

            // Any other player: turn off its scripts while the player is frozen.
            if (ControlsEnabled)
            {
                foreach (Behaviour behaviour in disabledBehaviours)
                {
                    if (behaviour != null)
                    {
                        behaviour.enabled = true;
                    }
                }
                disabledBehaviours.Clear();
            }
            else
            {
                foreach (MonoBehaviour behaviour in GetComponents<MonoBehaviour>())
                {
                    bool isFrameworkScript = behaviour.GetType().Namespace == typeof(Player).Namespace;
                    if (!isFrameworkScript && behaviour.enabled)
                    {
                        behaviour.enabled = false;
                        disabledBehaviours.Add(behaviour);
                    }
                }
            }
        }

        private void UpdateCursor()
        {
            bool cursorIsFree = !ControlsEnabled;
            if (FrameworkSettings.Instance.mouseLook == MouseLookMode.HoldRightMouseButton && !FrameworkInput.IsLookButtonHeld)
            {
                cursorIsFree = true;
            }

            CursorLockMode wantedState = cursorIsFree ? CursorLockMode.None : CursorLockMode.Locked;
            if (wantedState != lastCursorState)
            {
                lastCursorState = wantedState;
                Cursor.lockState = wantedState;
                Cursor.visible = cursorIsFree;
            }
        }

        // ---------- Spawning, respawning and teleporting ----------

        private void MoveToStart(string spawnPointName)
        {
            SpawnPoint spawnPoint = SpawnPoint.FindStartPoint(spawnPointName);
            if (spawnPoint != null)
            {
                SetRespawnPoint(spawnPoint.transform);
                Respawn();
            }
        }

        /// <summary>The player will respawn here from now on.</summary>
        public void SetRespawnPoint(Transform point)
        {
            respawnPosition = point.position;
            respawnRotation = point.rotation;
        }

        /// <summary>Moves the player back to the last SpawnPoint.</summary>
        public void Respawn()
        {
            TeleportTo(respawnPosition, respawnRotation);
        }

        public void TeleportTo(Transform destination)
        {
            TeleportTo(destination.position, destination.rotation);
        }

        public void TeleportTo(Vector3 position, Quaternion rotation)
        {
            // The actual move happens in LateUpdate, after the player controller has moved.
            hasPendingTeleport = true;
            teleportPosition = position;
            teleportRotation = rotation;
        }

        private void TeleportImmediately(Vector3 position, Quaternion rotation)
        {
            Vector3 oldPosition = transform.position;

            // A CharacterController must be turned off before you can move it directly.
            if (CharacterController != null)
            {
                CharacterController.enabled = false;
            }
            transform.SetPositionAndRotation(position, rotation);
            if (CharacterController != null)
            {
                CharacterController.enabled = true;
            }

            // Tell the cameras that follow the player that it jumped, so they don't slowly fly after it.
            Vector3 delta = transform.position - oldPosition;
            foreach (CinemachineCamera cinemachineCamera in FindObjectsByType<CinemachineCamera>())
            {
                Transform target = cinemachineCamera.Follow;
                if (target != null && target.IsChildOf(transform))
                {
                    cinemachineCamera.OnTargetObjectWarped(target, delta);
                }
            }
        }
    }

    /// <summary>
    /// Implemented by scripts that know how to freeze a specific kind of player,
    /// like the StarterAssetsBridge.
    /// </summary>
    public interface IPlayerControlsBridge
    {
    }
}
