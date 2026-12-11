using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Heals the player on touch. Needs a Collider with "Is Trigger" ticked.
    /// Tip: drag a HealthPickup prefab into an enemy's or crate's Health > Spawn On Death.
    /// </summary>
    public class HealthPickup : MonoBehaviour
    {
        public int amount = 1;
        [Tooltip("Don't pick it up if health is already full.")]
        public bool onlyWhenHurt = true;
        public float spinSpeed = 90f;

        public UnityEvent onPickedUp = new UnityEvent();

        void Update() => transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);

        void OnTriggerEnter(Collider other)
        {
            var health = other.GetComponentInParent<Health>();
            if (!health || health.faction != Faction.Player || health.IsDead) return;
            if (onlyWhenHurt && health.Current >= health.maxHealth) return;

            health.Heal(amount);
            onPickedUp.Invoke();
            Destroy(gameObject);
        }
    }
}
