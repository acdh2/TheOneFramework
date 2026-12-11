using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Marks a ledge the player can grab, hang from, shimmy along and climb up (see LedgeClimb).
    /// Put it on an object with a BoxCollider and a flat top – a wall, a crate, a window sill,
    /// a moving platform. Children count too: put it on a parent to make a whole building climbable.
    ///
    /// Look (Style):
    ///  - Ledge Strip (default): a thin yellow strip along the top edges you can grab. Tick only
    ///    the sides you want (Front/Back/Left/Right, as seen from the object) – the other sides
    ///    can't be grabbed.
    ///  - Whole Object: colour the whole object yellow.
    ///  - None: keep the object's own look.
    ///
    /// Disable the component to make the ledge unclimbable again – the yellow goes away too,
    /// so you can switch ledges on and off with a UnityEvent.
    ///
    /// Quick way: select objects and choose GameObject > GameplayKit > Make Climbable.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class Climbable : MonoBehaviour
    {
        public enum Style { LedgeStrip, WholeObject, None }

        public Style style = Style.LedgeStrip;
        public Color color = new Color(1f, 0.82f, 0.1f);

        [Header("Grabbable sides (as seen from the object: Front = its blue arrow)")]
        public bool front = true;
        public bool back = true;
        public bool left = true;
        public bool right = true;

        [Header("Ledge strip")]
        [Tooltip("Height of the yellow strip, in metres.")]
        public float stripHeight = 0.12f;
        [Tooltip("How far the strip sticks out of the wall, in metres.")]
        public float stripDepth = 0.06f;

        static readonly int ColorId = Shader.PropertyToID("_Color");          // Built-in
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");  // URP / HDRP
        const string StripName = "Ledge Strip (generated)";

        // The strips are separate hidden objects (never saved) that follow the box every frame.
        // They aren't children, because Unity doesn't allow destroying children while their parent is
        // being switched on or off – which is exactly when we need to add or remove them.
        struct Strip
        {
            public GameObject go;
            public Transform follow;
            public Vector3 localPos, localScale;
        }

        readonly List<Strip> strips = new List<Strip>();
        readonly List<BoxCollider> boxes = new List<BoxCollider>();
        readonly List<Vector3> boxSizes = new List<Vector3>();
        static Mesh cubeMesh;
        static Material fallbackMaterial;

        // ================================================================== climbing rules

        /// <summary>True if this collider belongs to an enabled Climbable and this side may be grabbed.</summary>
        /// <param name="wallNormal">Direction pointing out of the wall, towards the player.</param>
        public static bool IsClimbable(Collider c, Vector3 wallNormal)
        {
            if (!c) return false;
            var climbable = c.GetComponentInParent<Climbable>();
            return climbable && climbable.isActiveAndEnabled && climbable.SideAllowed(c.transform, wallNormal);
        }

        /// <summary>Any side.</summary>
        public static bool IsClimbable(Collider c)
        {
            if (!c) return false;
            var climbable = c.GetComponentInParent<Climbable>();
            return climbable && climbable.isActiveAndEnabled;
        }

        bool SideAllowed(Transform colliderTransform, Vector3 worldNormal)
        {
            if (front && back && left && right) return true;
            Vector3 n = colliderTransform.InverseTransformDirection(worldNormal);
            if (Mathf.Abs(n.z) >= Mathf.Abs(n.x)) return n.z >= 0f ? front : back;
            return n.x >= 0f ? right : left;
        }

        // ================================================================== looks

        void OnEnable() => Refresh();
        void OnDisable() => ClearLooks();
        void OnDestroy() => ClearLooks();

#if UNITY_EDITOR
        void OnValidate()
        {
            // objects can't be created inside OnValidate, so rebuild just after it
            UnityEditor.EditorApplication.delayCall += () => { if (this && isActiveAndEnabled) Refresh(); };
        }
#endif

        void LateUpdate()
        {
            if (strips.Count == 0) return;

            // In the editor: rebuild when a box was resized
            if (!Application.isPlaying)
                for (int i = 0; i < boxes.Count; i++)
                    if (!boxes[i] || boxes[i].size + boxes[i].center * 3.1f != boxSizes[i]) { Refresh(); return; }

            foreach (var s in strips)
            {
                if (!s.go || !s.follow) continue;
                Transform t = s.go.transform;
                t.SetPositionAndRotation(s.follow.TransformPoint(s.localPos), s.follow.rotation);
                t.localScale = Vector3.Scale(s.follow.lossyScale, s.localScale);
                bool visible = s.follow.gameObject.activeInHierarchy;
                if (s.go.activeSelf != visible) s.go.SetActive(visible);
            }
        }

        /// <summary>Rebuild the yellow strips / colour (call after resizing the object from code).</summary>
        [ContextMenu("Refresh Ledge Strips")]
        public void Refresh()
        {
            ClearLooks();
            if (style == Style.WholeObject) TintRenderers(GetComponentsInChildren<Renderer>(true));
            else if (style == Style.LedgeStrip) BuildStrips();
        }

        void BuildStrips()
        {
            if (!cubeMesh) cubeMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            foreach (var box in GetComponentsInChildren<BoxCollider>(true))
            {
                if (box.isTrigger) continue;
                boxes.Add(box);
                boxSizes.Add(box.size + box.center * 3.1f);
                Transform t = box.transform;
                Vector3 scale = t.lossyScale;
                Vector3 c = box.center, s = box.size;

                // strip size in the box's local units
                float h = stripHeight / Mathf.Max(0.0001f, Mathf.Abs(scale.y));
                float dz = stripDepth / Mathf.Max(0.0001f, Mathf.Abs(scale.z));
                float dx = stripDepth / Mathf.Max(0.0001f, Mathf.Abs(scale.x));
                float top = c.y + s.y * 0.5f;
                float y = top - h * 0.5f + h * 0.05f; // a hair above the top, so it doesn't flicker

                Material mat = MaterialFor(box);
                if (front) AddStrip(t, new Vector3(c.x, y, c.z + s.z * 0.5f - dz * 0.4f), new Vector3(s.x + dx * 0.2f, h, dz), mat);
                if (back) AddStrip(t, new Vector3(c.x, y, c.z - s.z * 0.5f + dz * 0.4f), new Vector3(s.x + dx * 0.2f, h, dz), mat);
                if (right) AddStrip(t, new Vector3(c.x + s.x * 0.5f - dx * 0.4f, y, c.z), new Vector3(dx, h, s.z + dz * 0.2f), mat);
                if (left) AddStrip(t, new Vector3(c.x - s.x * 0.5f + dx * 0.4f, y, c.z), new Vector3(dx, h, s.z + dz * 0.2f), mat);
            }

            // Objects without a BoxCollider can't get strips: colour them instead
            if (strips.Count == 0) TintRenderers(GetComponentsInChildren<Renderer>(true));
        }

        void AddStrip(Transform follow, Vector3 localPos, Vector3 localScale, Material mat)
        {
            var go = new GameObject(StripName);
            go.hideFlags = HideFlags.HideAndDontSave;   // never saved, rebuilt when the scene opens
            go.layer = follow.gameObject.layer;
            go.transform.SetPositionAndRotation(follow.TransformPoint(localPos), follow.rotation);
            go.transform.localScale = Vector3.Scale(follow.lossyScale, localScale);
            go.AddComponent<MeshFilter>().sharedMesh = cubeMesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            TintRenderers(new Renderer[] { r });
            strips.Add(new Strip { go = go, follow = follow, localPos = localPos, localScale = localScale });
        }

        static Material MaterialFor(BoxCollider box)
        {
            var own = box.GetComponent<Renderer>();
            if (own && own.sharedMaterial) return own.sharedMaterial; // same shader as the wall (Built-in or URP)
            if (!fallbackMaterial)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (!shader) shader = Shader.Find("Standard");
                if (!shader) shader = Shader.Find("Sprites/Default");
                fallbackMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            }
            return fallbackMaterial;
        }

        void TintRenderers(Renderer[] renderers)
        {
            var block = new MaterialPropertyBlock();
            foreach (var r in renderers)
            {
                if (!r) continue;
                r.GetPropertyBlock(block);
                block.SetColor(ColorId, color);
                block.SetColor(BaseColorId, color);
                r.SetPropertyBlock(block);
            }
        }

        void ClearLooks()
        {
            foreach (var s in strips)
            {
                if (!s.go) continue;
                if (Application.isPlaying) Destroy(s.go);
                else DestroyImmediate(s.go);
            }
            strips.Clear();
            boxes.Clear();
            boxSizes.Clear();

            // remove whole-object colour
            foreach (var r in GetComponentsInChildren<Renderer>(true))
                if (r) r.SetPropertyBlock(null);
        }
    }
}
