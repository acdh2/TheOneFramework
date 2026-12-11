using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Gives the player spare ammo for their Shooter on touch. Needs a Collider with "Is Trigger" ticked.
    /// Tip: drag an AmmoPickup prefab into an enemy's or crate's Health > Spawn On Death.
    /// </summary>
    public class AmmoPickup : MonoBehaviour
    {
        public int amount = 12;
        public float spinSpeed = 90f;

        public UnityEvent onPickedUp = new UnityEvent();

        void Update() => transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);

        void OnTriggerEnter(Collider other)
        {
            var shooter = other.GetComponentInParent<Shooter>();
            if (!shooter || !shooter.readPlayerInput || !shooter.enabled) return;
            if (shooter.ReserveAmmo < 0) return; // unlimited ammo: leave it for later

            shooter.AddAmmo(amount);
            onPickedUp.Invoke();
            Destroy(gameObject);
        }
    }
}
