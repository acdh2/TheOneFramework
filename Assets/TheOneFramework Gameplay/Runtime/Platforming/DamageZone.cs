using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Hurts things that touch it, again every 'interval' seconds while they stay (spikes, fire, electric floor).
    /// Needs a Collider with "Is Trigger" ticked. Combine with MovingPlatform for moving saw blades!
    /// </summary>
    public class DamageZone : MonoBehaviour
    {
        public int damage = 1;
        public float interval = 1f;
        public float knockback = 8f;
        [Tooltip("Push away from the centre of this object. Off = push in this object's forward direction.")]
        public bool pushAwayFromCenter = true;
        public Faction faction = Faction.Neutral;

        readonly Dictionary<Health, float> nextHitTime = new Dictionary<Health, float>();

        void OnTriggerStay(Collider other)
        {
            var health = other.GetComponentInParent<Health>();
            if (!health || !health.CanBeHurtBy(faction)) return;
            if (nextHitTime.TryGetValue(health, out float t) && Time.time < t) return;

            Vector3 dir = pushAwayFromCenter ? health.transform.position - transform.position : transform.forward;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) dir = -health.transform.forward;

            bool hit = health.TakeDamage(new DamageInfo
            {
                amount = damage,
                direction = dir.normalized,
                knockback = knockback,
                source = gameObject
            });
            if (hit) nextHitTime[health] = Time.time + interval;
        }

        void OnTriggerExit(Collider other)
        {
            var health = other.GetComponentInParent<Health>();
            if (health) nextHitTime.Remove(health);
        }
    }
}
