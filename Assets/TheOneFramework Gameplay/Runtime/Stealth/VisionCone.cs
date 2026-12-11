using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Draws the guard's field of view on the floor, cut off by walls, and colours it by how
    /// alert the guard is: calm → suspicious → chasing. Put it on the same object as GuardAI.
    ///
    /// Leave 'material' empty for an automatic see-through material, or assign your own
    /// (any transparent material whose main colour can be changed).
    /// </summary>
    [RequireComponent(typeof(GuardAI))]
    public class VisionCone : MonoBehaviour
    {
        public const string ChildName = "Vision Cone";

        [Range(8, 120)] public int rayCount = 40;
        [Tooltip("Height of the cone above the floor under the guard.")]
        public float heightAboveGround = 0.05f;
        public Material material;

        [Header("Colours")]
        public Color calmColor = new Color(1f, 1f, 1f, 0.15f);
        public Color suspiciousColor = new Color(1f, 0.8f, 0f, 0.3f);
        public Color chaseColor = new Color(1f, 0.1f, 0.1f, 0.35f);

        GuardAI guard;
        Mesh mesh;
        MeshRenderer meshRenderer;
        Material runtimeMaterial;
        Vector3[] vertices;
        int[] triangles;

        void Awake()
        {
            guard = GetComponent<GuardAI>();

            var go = new GameObject(ChildName);
            go.transform.SetParent(transform, false);
            mesh = new Mesh { name = "Vision Cone" };
            mesh.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            meshRenderer = go.AddComponent<MeshRenderer>();
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;

            if (material) runtimeMaterial = new Material(material);
            else
            {
                // "Sprites/Default" is transparent, unlit and exists in Built-in, URP and HDRP projects
                var shader = Shader.Find("Sprites/Default");
                runtimeMaterial = shader ? new Material(shader) : null;
            }
            meshRenderer.sharedMaterial = runtimeMaterial;

            vertices = new Vector3[rayCount + 2];
            triangles = new int[rayCount * 3];
            for (int i = 0; i < rayCount; i++)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }
        }

        public void SetVisible(bool visible)
        {
            if (meshRenderer) meshRenderer.enabled = visible;
        }

        void LateUpdate()
        {
            if (guard.IsDead) return;

            Vector3 eye = transform.position + Vector3.up * guard.eyeHeight;
            float half = guard.viewAngle * 0.5f;
            // Find the floor so the cone lies on it, whatever the guard's pivot is
            Vector3 s = transform.lossyScale;
            float floorY = transform.position.y - 1f;
            if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out RaycastHit floorHit, 5f, guard.sightBlockers, QueryTriggerInteraction.Ignore))
                floorY = floorHit.point.y;
            float localY = (floorY + heightAboveGround - transform.position.y) / s.y;
            vertices[0] = new Vector3(0f, localY, 0f);

            for (int i = 0; i <= rayCount; i++)
            {
                float angle = -half + guard.viewAngle * i / rayCount;
                Vector3 localDir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                Vector3 worldDir = transform.TransformDirection(localDir);

                float dist = guard.viewDistance;
                if (Physics.Raycast(eye, worldDir, out RaycastHit hit, guard.viewDistance, guard.sightBlockers, QueryTriggerInteraction.Ignore)
                    && !hit.collider.GetComponentInParent<StealthPlayer>())
                    dist = hit.distance;

                // divide by scale so the cone has the right size even on a scaled guard
                Vector3 v = localDir * dist;
                vertices[i + 1] = new Vector3(v.x / s.x, localY, v.z / s.z);
            }

            mesh.Clear();
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();

            if (runtimeMaterial)
            {
                Color c;
                switch (guard.CurrentState)
                {
                    case GuardAI.State.Chase: c = chaseColor; break;
                    case GuardAI.State.Patrol: c = Color.Lerp(calmColor, suspiciousColor, guard.Awareness); break;
                    default: c = Color.Lerp(suspiciousColor, chaseColor, guard.Awareness); break;
                }
                runtimeMaterial.color = c;
            }
        }

        void OnDestroy()
        {
            if (runtimeMaterial) Destroy(runtimeMaterial);
            if (mesh) Destroy(mesh);
        }
    }
}
