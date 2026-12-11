using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Shakes when the player stands on it, then falls away. Comes back after respawnTime (0 = never).
    /// Needs a (non-trigger) Collider. The visual can be the same object or a child.
    /// </summary>
    public class CrumblingPlatform : MonoBehaviour, IPlayerStandListener
    {
        public float timeBeforeCrumble = 0.6f;
        public float shakeAmount = 0.05f;
        [Tooltip("Seconds until it comes back. 0 = gone for good.")]
        public float respawnTime = 3f;

        public UnityEvent onCrumble = new UnityEvent();
        public UnityEvent onRespawn = new UnityEvent();

        Collider[] colliders;
        Renderer[] renderers;
        Vector3 startPosition;
        bool crumbling;

        void Awake()
        {
            colliders = GetComponentsInChildren<Collider>();
            renderers = GetComponentsInChildren<Renderer>();
            startPosition = transform.position;
        }

        public void OnPlayerStanding(GameObject player)
        {
            if (!crumbling) StartCoroutine(Crumble());
        }

        IEnumerator Crumble()
        {
            crumbling = true;

            for (float t = 0f; t < timeBeforeCrumble; t += Time.deltaTime)
            {
                transform.position = startPosition + Random.insideUnitSphere * shakeAmount;
                yield return null;
            }
            transform.position = startPosition;

            SetSolid(false);
            onCrumble.Invoke();

            if (respawnTime <= 0f) yield break;
            yield return new WaitForSeconds(respawnTime);

            SetSolid(true);
            onRespawn.Invoke();
            crumbling = false;
        }

        void SetSolid(bool solid)
        {
            foreach (var c in colliders) c.enabled = solid;
            foreach (var r in renderers) r.enabled = solid;
        }
    }
}
