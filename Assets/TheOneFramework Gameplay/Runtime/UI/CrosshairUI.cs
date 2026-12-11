using UnityEngine;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// The crosshair for the player's Shooter. Put it in the middle of the screen (anchor: centre).
    ///  - Changes colour (and size) while aiming at an enemy.
    ///  - Hit Marker is shown for a moment when one of the player's bullets hurts something.
    ///  - Hidden while the player has no Shooter (Only With Shooter), and replaces the Shooter's simple "+".
    /// </summary>
    [NoAutoStaticsCleanup]
    public class CrosshairUI : UIItem
    {
        [Tooltip("Images/texts to colour. Empty = all Graphics on this object and its children (except the hit marker).")]
        public Graphic[] parts = new Graphic[0];
        public Color normalColor = Color.white;
        public Color enemyColor = new Color(1f, 0.25f, 0.2f);
        [Tooltip("Size while aiming at an enemy (1 = normal).")]
        public float enemyScale = 1.25f;

        [Header("Hit marker")]
        public GameObject hitMarker;
        public float hitMarkerTime = 0.15f;

        [Header("When")]
        public bool onlyWithShooter = true;

        float hitMarkerUntil;
        Camera cam;
        static readonly RaycastHit[] hits = new RaycastHit[16];

        void OnEnable() => Projectile.AnyHit += OnProjectileHit;
        void OnDisable() => Projectile.AnyHit -= OnProjectileHit;

        void Start()
        {
            if (parts.Length == 0)
                parts = System.Array.FindAll(GetComponentsInChildren<Graphic>(true),
                    g => !hitMarker || !g.transform.IsChildOf(hitMarker.transform));
            if (hitMarker) hitMarker.SetActive(false);
        }

        void OnProjectileHit(Health target, GameObject source)
        {
            var p = Player;
            if (p && source && source.transform.IsChildOf(p.transform) && target != p)
                hitMarkerUntil = Time.unscaledTime + hitMarkerTime;
        }

        void Update()
        {
            var p = Player;
            var shooter = OnPlayer<Shooter>();
            bool hasGun = shooter && shooter.enabled && shooter.readPlayerInput;
            if (hasGun) shooter.showCrosshair = false; // this one replaces the simple "+"

            SetShown(p && !p.IsDead && (hasGun || !onlyWithShooter));
            if (hitMarker) hitMarker.SetActive(IsShown && Time.unscaledTime < hitMarkerUntil);
            if (!IsShown) return;

            bool onEnemy = AimingAtEnemy(p, hasGun ? shooter.range : 100f);
            foreach (var g in parts) if (g) g.color = onEnemy ? enemyColor : normalColor;
            float s = onEnemy ? enemyScale : 1f;
            transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(s, s, s), 1f - Mathf.Exp(-20f * Time.unscaledDeltaTime));
        }

        bool AimingAtEnemy(Health p, float range)
        {
            if (!cam) cam = Camera.main;
            if (!cam || !p) return false;
            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            int n = Physics.RaycastNonAlloc(ray, hits, range + 10f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            Collider nearest = null;
            for (int i = 0; i < n; i++)
            {
                if (hits[i].collider.transform.IsChildOf(p.transform) || hits[i].distance >= best) continue;
                best = hits[i].distance;
                nearest = hits[i].collider;
            }
            var h = nearest ? nearest.GetComponentInParent<Health>() : null;
            return h && !h.IsDead && h.faction == Faction.Enemy;
        }
    }
}
