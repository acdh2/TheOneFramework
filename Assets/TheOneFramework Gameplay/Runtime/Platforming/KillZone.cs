using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Instantly kills anything with Health that touches it (pits, lava, the bottom of the level).
    ///  - Trigger collider ("Is Trigger" ticked): kills what falls INTO it.
    ///  - Solid collider: kills the player when they LAND ON it – e.g. put it on the floor under a
    ///    platforming course, so falling off sends you back to the last checkpoint.
    /// Objects without Health (crates, thrown rocks) are destroyed too.
    /// </summary>
    public class KillZone : MonoBehaviour
    {
        public bool destroyObjectsWithoutHealth = true;

        void OnTriggerEnter(Collider other)
        {
            var health = other.GetComponentInParent<Health>();
            if (health) health.Kill();
            else if (destroyObjectsWithoutHealth && other.attachedRigidbody) Destroy(other.attachedRigidbody.gameObject);
        }

        // solid KillZone: physics objects landing on it (the player is handled by PlayerRespawn)
        void OnCollisionEnter(Collision collision) => OnTriggerEnter(collision.collider);
    }
}
