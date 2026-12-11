using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// A gun (or bow, wand, slingshot…) for the player or an enemy. Fires Projectile prefabs.
    ///
    /// Player (Read Player Input on):
    ///  - Shoot: F, or the Attack button (left mouse) if Use Attack Button is ticked. R reloads.
    ///  - Aims at whatever is under the crosshair in the middle of the screen; the player turns that way.
    /// Enemy (Read Player Input off): RangedEnemy calls ShootAt(target) itself.
    ///
    /// Shotgun? Projectiles Per Shot 6, Spread 6. Machine gun? Automatic on, Fire Rate 10.
    /// Silenced? Noise 0. Unlimited ammo? Magazine Size 0 and Reserve Ammo -1.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class Shooter : MonoBehaviour
    {
        [Header("Who")]
        public bool readPlayerInput = true;
        [Tooltip("Shoot with the Attack button (left mouse) instead of F. Remove or disable MeleeAttack then.")]
        public bool useAttackButton = false;

        [Header("Projectile")]
        public Projectile projectilePrefab;
        public int damage = 1;
        public float projectileSpeed = 40f;
        public float knockback = 3f;
        [Tooltip("How far a projectile flies before it disappears.")]
        public float range = 60f;
        [Min(1)] public int projectilesPerShot = 1;
        [Tooltip("Random spread in degrees.")]
        public float spread = 1f;

        [Header("Firing")]
        [Tooltip("Keep shooting while the button is held.")]
        public bool automatic = false;
        [Tooltip("Shots per second.")]
        public float fireRate = 4f;

        [Header("Ammo")]
        [Tooltip("Shots before reloading. 0 = no magazine (shoot straight from Reserve Ammo).")]
        public int magazineSize = 12;
        [Tooltip("Spare ammo. -1 = unlimited.")]
        public int reserveAmmo = 48;
        public float reloadTime = 1.2f;
        public bool autoReload = true;

        [Header("Aiming")]
        [Tooltip("Player: aim at the middle of the screen. Off = shoot straight ahead.")]
        public bool aimWithCamera = true;
        [Tooltip("Turn the character towards where it shoots.")]
        public bool turnToAim = true;
        [Tooltip("Where projectiles come from. Empty = right hand (humanoids) or Muzzle Offset.")]
        public Transform muzzle;
        public bool fromRightHand = true;
        public Vector3 muzzleOffset = new Vector3(0f, 1.4f, 0.6f);
        public bool showCrosshair = true;

        [Header("Stealth")]
        [Tooltip("Noise radius of a shot (guards hear it). 0 = silenced.")]
        public float noise = 15f;

        [Header("Animation (ignored if your Animator doesn't have them)")]
        public Animator animator;
        public string shootTrigger = "Shoot";
        public string reloadTrigger = "Reload";

        [Header("Events")]
        public UnityEvent onShoot = new UnityEvent();
        public UnityEvent onReloadStarted = new UnityEvent();
        public UnityEvent onEmpty = new UnityEvent();
        /// <summary>(in magazine, reserve)</summary>
        public UnityEvent<int, int> onAmmoChanged = new UnityEvent<int, int>();

        public int AmmoInMagazine { get; private set; }
        public int ReserveAmmo => reserveAmmo;
        public bool IsReloading { get; private set; }

        Health owner;
        IPlayerCharacter character;
        float nextShotTime;
        Camera cam;
        static readonly RaycastHit[] aimHits = new RaycastHit[16];

        void Awake()
        {
            owner = GetComponent<Health>();
            character = GetComponent<IPlayerCharacter>();
            if (!animator) animator = GetComponent<Animator>();
            AmmoInMagazine = Mathf.Max(0, magazineSize);
        }

        void OnDisable()
        {
            StopAllCoroutines();
            IsReloading = false;
        }

        void Update()
        {
            if (!readPlayerInput) return;
            if (owner && owner.IsDead) return;
            if (character != null && !character.InputEnabled) return;

            if (GameInput.ReloadPressed) Reload();

            bool fire = useAttackButton
                ? (automatic ? GameInput.AttackHeld : GameInput.AttackPressed)
                : (automatic ? GameInput.ShootHeld : GameInput.ShootPressed);
            if (fire) ShootAt(PlayerAimPoint());
        }

        // ================================================================== shooting

        /// <summary>Fire at a point in the world. Returns false if it couldn't (reloading, no ammo, too soon).</summary>
        public bool ShootAt(Vector3 target)
        {
            if (!projectilePrefab || IsReloading || Time.time < nextShotTime) return false;
            if (owner && owner.IsDead) return false;

            if (!HasAmmoToShoot())
            {
                onEmpty.Invoke();
                if (autoReload) Reload();
                return false;
            }

            nextShotTime = Time.time + 1f / Mathf.Max(0.01f, fireRate);

            Vector3 from = MuzzlePosition();
            Vector3 dir = target - from;
            if (dir.sqrMagnitude < 0.0001f) dir = transform.forward;
            dir.Normalize();

            if (turnToAim)
            {
                Vector3 flat = new Vector3(dir.x, 0f, dir.z);
                if (flat.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(flat);
            }

            for (int i = 0; i < projectilesPerShot; i++)
            {
                Vector3 d = Quaternion.LookRotation(dir) *
                            Quaternion.Euler(Random.Range(-spread, spread), Random.Range(-spread, spread), 0f) * Vector3.forward;
                Projectile p = Instantiate(projectilePrefab, from, Quaternion.LookRotation(d));
                p.Launch(d, gameObject, owner, damage, projectileSpeed, knockback, range);
            }

            UseAmmo();
            Trigger(shootTrigger);
            NoiseSystem.Emit(transform.position, noise, gameObject);
            onShoot.Invoke();

            if (autoReload && magazineSize > 0 && AmmoInMagazine == 0) Reload();
            return true;
        }

        public void Reload()
        {
            if (magazineSize <= 0 || IsReloading || AmmoInMagazine >= magazineSize || reserveAmmo == 0) return;
            if (!isActiveAndEnabled) return;
            StartCoroutine(ReloadRoutine());
        }

        IEnumerator ReloadRoutine()
        {
            IsReloading = true;
            Trigger(reloadTrigger);
            onReloadStarted.Invoke();
            yield return new WaitForSeconds(reloadTime);

            int needed = magazineSize - AmmoInMagazine;
            int taken = reserveAmmo < 0 ? needed : Mathf.Min(needed, reserveAmmo);
            AmmoInMagazine += taken;
            if (reserveAmmo > 0) reserveAmmo -= taken;
            IsReloading = false;
            onAmmoChanged.Invoke(AmmoInMagazine, reserveAmmo);
        }

        /// <summary>Add spare ammo (AmmoPickup uses this).</summary>
        public void AddAmmo(int amount)
        {
            if (reserveAmmo < 0) return; // unlimited already
            reserveAmmo += amount;
            onAmmoChanged.Invoke(AmmoInMagazine, reserveAmmo);
            if (autoReload && magazineSize > 0 && AmmoInMagazine == 0) Reload();
        }

        bool HasAmmoToShoot()
        {
            if (magazineSize > 0) return AmmoInMagazine > 0;
            return reserveAmmo != 0;
        }

        void UseAmmo()
        {
            if (magazineSize > 0) AmmoInMagazine--;
            else if (reserveAmmo > 0) reserveAmmo--;
            onAmmoChanged.Invoke(AmmoInMagazine, reserveAmmo);
        }

        // ================================================================== aiming

        public Vector3 MuzzlePosition()
        {
            if (muzzle) return muzzle.position;
            if (fromRightHand && animator && animator.isHuman)
            {
                Transform hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
                if (hand) return hand.position;
            }
            return transform.TransformPoint(muzzleOffset);
        }

        /// <summary>What's under the middle of the screen (ignoring this character and anything between the camera and it).</summary>
        public Vector3 PlayerAimPoint()
        {
            if (!cam) cam = Camera.main;
            if (!aimWithCamera || !cam) return MuzzlePosition() + transform.forward * range;

            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            float skip = Mathf.Max(0f, Vector3.Dot(transform.position - ray.origin, ray.direction)); // things behind the player
            float maxDistance = range + skip;

            int n = Physics.RaycastNonAlloc(ray, aimHits, maxDistance, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            Vector3 point = ray.GetPoint(maxDistance);
            for (int i = 0; i < n; i++)
            {
                var h = aimHits[i];
                if (h.distance < skip || h.distance >= best || h.collider.transform.IsChildOf(transform)) continue;
                best = h.distance;
                point = h.point;
            }
            return point;
        }

        void Trigger(string name)
        {
            if (!animator || !animator.isActiveAndEnabled || string.IsNullOrEmpty(name)) return;
            int hash = Animator.StringToHash(name);
            foreach (var p in animator.parameters)
                if (p.nameHash == hash && p.type == AnimatorControllerParameterType.Trigger)
                {
                    animator.SetTrigger(hash);
                    return;
                }
        }

        void OnGUI()
        {
            if (!readPlayerInput || !showCrosshair || !aimWithCamera) return;
            if (owner && owner.IsDead) return;
            float size = Mathf.Max(16f, Screen.height / 30f);
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.RoundToInt(size),
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = IsReloading ? new Color(1f, 1f, 1f, 0.35f) : Color.white;
            GUI.Label(new Rect(Screen.width * 0.5f - size, Screen.height * 0.5f - size, size * 2f, size * 2f), "+", style);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Vector3 m = Application.isPlaying ? MuzzlePosition() : (muzzle ? muzzle.position : transform.TransformPoint(muzzleOffset));
            Gizmos.DrawWireSphere(m, 0.06f);
            Gizmos.DrawLine(m, m + transform.forward * 1.5f);
        }
    }
}
