using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Launches the player (or any Rigidbody) upward. Needs a Collider with "Is Trigger" ticked.
    /// Add forwardBoost to also throw the player in the pad's forward (blue arrow) direction.
    /// </summary>
    public class JumpPad : MonoBehaviour
    {
        [Tooltip("How high (in metres) the player gets launched.")]
        public float launchHeight = 6f;
        [Tooltip("Optional sideways push along the pad's forward direction.")]
        public float forwardBoost = 0f;

        public UnityEvent onLaunch = new UnityEvent();

        void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponentInParent<IPlayerCharacter>();
            if (player != null)
            {
                player.Launch(launchHeight);
                if (forwardBoost > 0f) player.AddImpulse(transform.forward * forwardBoost);
                onLaunch.Invoke();
                return;
            }

            var body = other.attachedRigidbody;
            if (body && !body.isKinematic)
            {
                float upSpeed = Mathf.Sqrt(2f * launchHeight * -Physics.gravity.y);
                // VelocityChange works the same in every Unity version (no velocity/linearVelocity rename issues)
                body.AddForce(Vector3.up * upSpeed + transform.forward * forwardBoost, ForceMode.VelocityChange);
                onLaunch.Invoke();
            }
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * launchHeight + transform.forward * forwardBoost * 0.5f);
        }
    }
}
