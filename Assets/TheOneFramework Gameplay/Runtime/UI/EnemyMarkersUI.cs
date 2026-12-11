using System.Collections.Generic;
using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Puts a marker (your EnemyMarkerUI prefab) above every guard and enemy and keeps it there.
    /// Put this on an object inside a Canvas. Markers disappear when the enemy is dead, too far away,
    /// behind the camera, or has nothing to show (calm and not hurt).
    /// </summary>
    public class EnemyMarkersUI : MonoBehaviour
    {
        public EnemyMarkerUI markerPrefab;
        [Tooltip("Metres above the top of the enemy.")]
        public float heightAboveHead = 0.4f;
        [Tooltip("No markers for enemies further away than this.")]
        public float maxDistance = 35f;
        [Tooltip("Smaller markers for enemies further away.")]
        public bool scaleWithDistance = true;

        readonly Dictionary<Health, EnemyMarkerUI> markers = new Dictionary<Health, EnemyMarkerUI>();
        readonly List<Health> toRemove = new List<Health>();
        Camera cam;
        Canvas canvas;
        RectTransform rect;

        void Awake()
        {
            canvas = GetComponentInParent<Canvas>();
            rect = transform as RectTransform;
        }

        void LateUpdate()
        {
            if (!markerPrefab) return;
            if (!cam) cam = Camera.main;
            if (!cam || !canvas) return;

            // new enemies get a marker
            foreach (var h in Health.All)
                if (h.faction == Faction.Enemy && !markers.ContainsKey(h))
                {
                    var m = Instantiate(markerPrefab, transform);
                    m.SetTarget(h);
                    markers[h] = m;
                }

            toRemove.Clear();
            foreach (var pair in markers)
            {
                Health h = pair.Key;
                EnemyMarkerUI m = pair.Value;
                if (!h || !m) { toRemove.Add(h); if (m) Destroy(m.gameObject); continue; }

                Vector3 head = HeadPosition(h) + Vector3.up * heightAboveHead;
                Vector3 screen = cam.WorldToScreenPoint(head);
                float dist = Vector3.Distance(cam.transform.position, head);
                bool visible = !h.IsDead && h.isActiveAndEnabled && screen.z > 0f && dist <= maxDistance && m.Refresh();

                if (m.gameObject.activeSelf != visible) m.gameObject.SetActive(visible);
                if (!visible) continue;

                var mt = (RectTransform)m.transform;
                if (canvas.renderMode == RenderMode.ScreenSpaceOverlay) mt.position = screen;
                else if (RectTransformUtility.ScreenPointToWorldPointInRectangle(rect, screen, canvas.worldCamera, out Vector3 world))
                    mt.position = world;

                if (scaleWithDistance)
                {
                    float s = Mathf.Clamp(8f / Mathf.Max(1f, dist), 0.4f, 1.2f);
                    mt.localScale = new Vector3(s, s, s);
                }
            }
            foreach (var h in toRemove) markers.Remove(h);
        }

        static Vector3 HeadPosition(Health h)
        {
            var c = h.GetComponent<Collider>();
            return c ? new Vector3(c.bounds.center.x, c.bounds.max.y, c.bounds.center.z) : h.transform.position + Vector3.up * 2f;
        }
    }
}
