using System.Collections.Generic;
using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Added to the player automatically. Lets the player interact with the world:
    /// - shows the 'E' icon above the closest ProximityTrigger and activates it when E is held;
    /// - activates objects the player touches (when "Activate On Touch" is checked);
    /// - handles touching SpawnPoints and RespawnZones.
    /// </summary>
    [DisallowMultipleComponent]
    public class PlayerInteractor : MonoBehaviour
    {
        private Player player;
        private CharacterController characterController;

        private ProximityIcon icon;
        private ProximityTrigger closestTrigger;
        private float holdTime;
        private bool waitForRelease;

        // Trigger colliders we are inside of, this frame and the previous frame.
        private List<Collider> currentTriggers = new List<Collider>();
        private List<Collider> previousTriggers = new List<Collider>();
        private HashSet<Collider> currentSolids = new HashSet<Collider>();
        private HashSet<Collider> previousSolids = new HashSet<Collider>();

        private void Awake()
        {
            player = GetComponent<Player>();
            characterController = GetComponent<CharacterController>();
        }

        private void OnDestroy()
        {
            if (icon != null)
            {
                Destroy(icon.gameObject);
            }
        }

        private void Update()
        {
            UpdateClosestTrigger();
            UpdateHoldToInteract();
            CheckTriggerColliders();
        }

        // ---------- Hold E to interact ----------

        private void UpdateClosestTrigger()
        {
            ProximityTrigger closest = null;

            if (player.ControlsEnabled)
            {
                Vector3 playerCenter = GetPlayerCenter();
                float closestDistance = FrameworkSettings.Instance.interactionDistance;

                foreach (ProximityTrigger trigger in ProximityTrigger.All)
                {
                    if (!trigger.IsAvailable())
                    {
                        continue;
                    }

                    float distance = trigger.DistanceTo(playerCenter);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closest = trigger;
                    }
                }
            }

            if (closest != closestTrigger)
            {
                closestTrigger = closest;
                holdTime = 0f;
            }
        }

        private void UpdateHoldToInteract()
        {
            bool isHolding = FrameworkInput.Interact.IsPressed();

            if (!isHolding)
            {
                waitForRelease = false;
                holdTime = 0f;
            }
            else if (closestTrigger != null && !waitForRelease)
            {
                holdTime += Time.deltaTime;
                if (holdTime >= closestTrigger.holdDuration)
                {
                    closestTrigger.Activate();
                    holdTime = 0f;
                    // The player has to let go of E before activating something again.
                    waitForRelease = true;
                }
            }

            UpdateIcon();
        }

        private void UpdateIcon()
        {
            if (icon == null)
            {
                icon = CreateIcon();
                if (icon == null)
                {
                    return;
                }
            }

            bool showIcon = closestTrigger != null;
            icon.gameObject.SetActive(showIcon);
            if (showIcon)
            {
                icon.transform.position = closestTrigger.GetIconPosition();
                icon.SetProgress(holdTime / closestTrigger.holdDuration);
            }
        }

        private ProximityIcon CreateIcon()
        {
            FrameworkManager framework = FrameworkManager.Instance;
            if (framework == null || framework.proximityIconPrefab == null)
            {
                return null;
            }
            return Instantiate(framework.proximityIconPrefab, framework.transform);
        }

        private Vector3 GetPlayerCenter()
        {
            if (characterController != null)
            {
                return transform.TransformPoint(characterController.center);
            }
            return transform.position;
        }

        // ---------- Touching objects ----------

        // Called by Unity when the CharacterController bumps into a (non-trigger) collider.
        // That happens every frame while the player stands on it or walks against it, so only
        // the first touch counts: walk away and come back to touch it again.
        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (currentSolids.Add(hit.collider) && !previousSolids.Contains(hit.collider))
            {
                HandleTouch(hit.gameObject);
            }
        }

        // After everything has moved this frame: this frame's touches become last frame's.
        private void LateUpdate()
        {
            HashSet<Collider> swap = previousSolids;
            previousSolids = currentSolids;
            currentSolids = swap;
            currentSolids.Clear();
        }

        // A CharacterController doesn't always get trigger messages, so we check trigger colliders ourselves.
        private void CheckTriggerColliders()
        {
            if (characterController == null)
            {
                return;
            }

            float radius = characterController.radius;
            float halfHeight = Mathf.Max(0f, characterController.height / 2f - radius);
            Vector3 center = GetPlayerCenter();
            Vector3 top = center + Vector3.up * halfHeight;
            Vector3 bottom = center - Vector3.up * halfHeight;

            currentTriggers.Clear();
            Collider[] hits = Physics.OverlapCapsule(top, bottom, radius, Physics.AllLayers, QueryTriggerInteraction.Collide);
            foreach (Collider hit in hits)
            {
                if (!hit.isTrigger)
                {
                    continue;
                }

                currentTriggers.Add(hit);
                if (!previousTriggers.Contains(hit))
                {
                    HandleTouch(hit.gameObject);
                }
            }

            // Swap the lists, so this frame becomes the previous frame.
            List<Collider> swap = previousTriggers;
            previousTriggers = currentTriggers;
            currentTriggers = swap;
        }

        private void HandleTouch(GameObject touchedObject)
        {
            if (touchedObject.TryGetComponent(out SpawnPoint spawnPoint))
            {
                player.SetRespawnPoint(spawnPoint.transform);
                spawnPoint.NotifyReached();
            }

            if (touchedObject.TryGetComponent(out RespawnZone _))
            {
                player.Respawn();
            }

            foreach (PlayerActivatable activatable in touchedObject.GetComponents<PlayerActivatable>())
            {
                activatable.OnTouchedByPlayer();
            }
        }
    }
}
