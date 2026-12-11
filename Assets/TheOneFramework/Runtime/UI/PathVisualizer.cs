using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework
{
    /// <summary>
    /// Shows floating arrows from one object to another, to show the player where to go.
    /// The arrows follow the NavMesh, so bake the NavMeshSurface on your terrain first.
    /// Used by &lt;&lt;show_path&gt;&gt; and &lt;&lt;hide_path&gt;&gt;.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class PathVisualizer : MonoBehaviour
    {
        public static PathVisualizer Instance { get; private set; }

        private const float MinPathLength = 2f;

        [Tooltip("The arrow that is placed along the path. Its arrow should point forward (blue axis).")]
        [UnityEngine.Serialization.FormerlySerializedAs("decalPrefab")]
        public GameObject arrowPrefab;

        [Tooltip("How high above the ground the arrows float, in meters.")]
        public float height = 1f;

        [Tooltip("The distance between two arrows, in meters.")]
        public float spacing = 1.2f;

        [Tooltip("How fast the arrows glide towards the target, in meters per second.")]
        public float speed = 1f;

        [Tooltip("No arrows this close to the start, so they don't float through the player.")]
        public float skipAtStart = 1.5f;

        private readonly List<GameObject> arrows = new List<GameObject>();
        private NavMeshPath path;
        private Transform from;
        private Transform to;

        private void Awake()
        {
            Instance = this;
            path = new NavMeshPath();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void ShowPath(Transform fromObject, Transform toObject)
        {
            from = fromObject;
            to = toObject;
        }

        public void HidePath()
        {
            from = null;
            to = null;
        }

        private void Update()
        {
            int arrowCount = 0;

            // When one of the objects is gone (for example after a scene change), we stop.
            if (from != null && to != null)
            {
                arrowCount = PlaceArrowsAlongPath();
            }

            // Hide the arrows we didn't need this frame.
            for (int i = arrowCount; i < arrows.Count; i++)
            {
                arrows[i].SetActive(false);
            }
        }

        private int PlaceArrowsAlongPath()
        {
            // Stop a little before the target, so the path doesn't end inside it.
            Vector3 direction = (to.position - from.position).normalized;
            Vector3 end = to.position - direction;

            NavMesh.CalculatePath(from.position, end, NavMesh.AllAreas, path);
            Vector3[] corners = path.corners;
            float pathLength = GetLength(corners);
            if (corners.Length < 2 || pathLength < MinPathLength)
            {
                return 0;
            }

            // The arrows glide along the path: every frame they start a little further.
            float glide = (Time.time * speed) % spacing;
            Camera mainCamera = Camera.main;

            int arrowCount = 0;
            for (float distance = skipAtStart + glide; distance < pathLength; distance += spacing)
            {
                GetPointOnPath(corners, distance, out Vector3 position, out Vector3 forward);
                position += Vector3.up * height;

                GameObject arrow = GetArrow(arrowCount);
                arrow.transform.SetPositionAndRotation(position, GetRotation(position, forward, mainCamera));
                arrowCount++;
            }
            return arrowCount;
        }

        // The arrow points along the path, and turns around that line to face the camera,
        // so it is never seen from the side.
        private static Quaternion GetRotation(Vector3 position, Vector3 forward, Camera mainCamera)
        {
            Vector3 up = Vector3.up;
            if (mainCamera != null)
            {
                Vector3 toCamera = mainCamera.transform.position - position;
                Vector3 facing = toCamera - Vector3.Project(toCamera, forward);
                if (facing.sqrMagnitude > 0.0001f)
                {
                    up = facing;
                }
            }
            return Quaternion.LookRotation(forward, up);
        }

        // Finds the point that lies 'distance' meters along the path, and the direction of the path there.
        private static void GetPointOnPath(Vector3[] corners, float distance, out Vector3 position, out Vector3 forward)
        {
            for (int i = 1; i < corners.Length; i++)
            {
                Vector3 start = corners[i - 1];
                Vector3 finish = corners[i];
                float segmentLength = Vector3.Distance(start, finish);

                if (distance <= segmentLength || i == corners.Length - 1)
                {
                    forward = finish - start;
                    forward.y = 0f;
                    if (forward.sqrMagnitude < 0.0001f)
                    {
                        forward = Vector3.forward;
                    }
                    position = Vector3.Lerp(start, finish, Mathf.Clamp01(distance / segmentLength));
                    return;
                }
                distance -= segmentLength;
            }

            position = corners[0];
            forward = Vector3.forward;
        }

        // Reuses arrows we made earlier, and only makes new ones when we need more.
        private GameObject GetArrow(int index)
        {
            if (index >= arrows.Count)
            {
                arrows.Add(Instantiate(arrowPrefab, transform));
            }

            GameObject arrow = arrows[index];
            arrow.SetActive(true);
            return arrow;
        }

        private static float GetLength(Vector3[] corners)
        {
            float length = 0f;
            for (int i = 1; i < corners.Length; i++)
            {
                length += Vector3.Distance(corners[i - 1], corners[i]);
            }
            return length;
        }
    }
}
