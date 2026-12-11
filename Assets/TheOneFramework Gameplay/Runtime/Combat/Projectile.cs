using UnityEngine;
using UnityEngine.Events;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// A bullet, arrow, fireball… fired by a Shooter. It flies in a straight line (or an arc with Gravity),
    /// hurts the first Health it hits (never its own side), pushes physics objects, and makes a small noise
    /// where it lands that guards can hear.
    ///
    /// The prefab needs no collider or Rigidbody – it checks for hits with raycasts so fast bullets
    /// never fly through thin walls. Add a TrailRenderer to make it easy to see.
    /// Speed, damage and knockback are set by the Shooter that fires it.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class Projectile : MonoBehaviour
    {
        [Tooltip("Used when the projectile isn't fired by a Shooter.")]
        public float speed = 40f;
        public int damage = 1;
        public float knockback = 3f;
        [Tooltip("Downward pull in m/s². 0 = straight line (bullet), ~10 = arc (arrow, grenade).")]
        public float gravity = 0f;
        [Tooltip("Removed after flying this far.")]
        public float maxDistance = 80f;
        [Tooltip("Noise radius where it hits. Guards come to look.")]
        public float impactNoise = 4f;
        [Tooltip("Optional: spawned where it hits (sparks, dust…).")]
        public GameObject impactEffect;

        public UnityEvent onHit = new UnityEvent();

        static readonly RaycastHit[] hits = new RaycastHit[16];

        /// <summary>A projectile hurt something: (what was hit, who fired). CrosshairUI shows a hit marker.</summary>
        public static event System.Action<Health, GameObject> AnyHit;

        Vector3 velocity;
        float travelled;
        Transform owner;        // the shooter – never hit yourself
        GameObject source;
        Faction faction;
        bool hasFaction;
        bool launched;

        /// <summary>Called by Shooter right after spawning the projectile.</summary>
        public void Launch(Vector3 direction, GameObject shooter, Health shooterHealth, int newDamage, float newSpeed, float newKnockback, float range)
        {
            damage = newDamage;
            speed = newSpeed;
            knockback = newKnockback;
            maxDistance = range;
            velocity = direction.normalized * speed;
            source = shooter;
            owner = shooter ? shooter.transform : null;
            hasFaction = shooterHealth;
            if (hasFaction) faction = shooterHealth.faction;
            launched = true;
        }

        void Start()
        {
            if (!launched) velocity = transform.forward * speed; // placed in the scene or spawned by other code
        }

        void Update()
        {
            float dt = Time.deltaTime;
            velocity += Vector3.down * gravity * dt;
            Vector3 step = velocity * dt;
            float distance = step.magnitude;
            if (distance <= 0f) return;

            if (FindHit(transform.position, step / distance, distance, out RaycastHit hit))
            {
                transform.position = hit.point;
                Hit(hit);
                return;
            }

            transform.position += step;
            transform.rotation = Quaternion.LookRotation(velocity);
            travelled += distance;
            if (travelled >= maxDistance) Destroy(gameObject);
        }

        bool FindHit(Vector3 origin, Vector3 direction, float distance, out RaycastHit best)
        {
            best = default;
            float bestDistance = float.MaxValue;
            int n = Physics.RaycastNonAlloc(origin, direction, hits, distance, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var h = hits[i];
                if (h.distance >= bestDistance) continue;
                if (owner && h.collider.transform.IsChildOf(owner)) continue;

                // fly through characters on the shooter's own side (enemies don't shoot each other)
                if (hasFaction)
                {
                    var health = h.collider.GetComponentInParent<Health>();
                    if (health && !health.CanBeHurtBy(faction) && health.faction != Faction.Neutral) continue;
                }

                best = h;
                bestDistance = h.distance;
            }
            return bestDistance < float.MaxValue;
        }

        void Hit(RaycastHit hit)
        {
            Vector3 dir = velocity.normalized;
            Vector3 flat = new Vector3(dir.x, 0f, dir.z).normalized;

            var health = hit.collider.GetComponentInParent<Health>();
            if (health && (!hasFaction || health.CanBeHurtBy(faction)))
            {
                bool applied = health.TakeDamage(new DamageInfo
                {
                    amount = damage,
                    direction = flat,
                    knockback = knockback,
                    source = source ? source : gameObject
                });

                if (applied) AnyHit?.Invoke(health, source);

                // players handle their own knockback through Health; AI movers need a push
                if (applied && health.GetComponent<IPlayerCharacter>() == null)
                {
                    var mover = health.GetComponent<AgentMover>();
                    if (mover) mover.AddKnockback(flat * knockback);
                }
            }
            else if (hit.rigidbody && !hit.rigidbody.isKinematic)
            {
                hit.rigidbody.AddForceAtPosition(dir * knockback, hit.point, ForceMode.Impulse);
            }

            if (impactEffect) Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
            NoiseSystem.Emit(hit.point, impactNoise, gameObject);
            onHit.Invoke();
            Destroy(gameObject);
        }
    }
}
