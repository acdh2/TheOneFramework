using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

namespace TheOneFramework
{
    /// <summary>
    /// Draws arrows on the ground from one object to another, to show the player where to go.
    /// Uses the NavMesh, so bake the NavMeshSurface on your terrain first.
    /// Used by &lt;&lt;show_path&gt;&gt; and &lt;&lt;hide_path&gt;&gt;.
    /// </summary>
    public class PathVisualizer : MonoBehaviour
    {
        public static PathVisualizer Instance { get; private set; }

        private const float ArrowSpacing = 1f;
        private const float MinPathLength = 2f;
        private const float ScrollSpeed = 2f;

        [Tooltip("The arrow that is placed along the path.")]
        [UnityEngine.Serialization.FormerlySerializedAs("decalPrefab")]
        public GameObject arrowPrefab;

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
            if (corners.Length < 2 || GetLength(corners) < MinPathLength)
            {
                return 0;
            }

            int arrowCount = 0;
            for (int i = 1; i < corners.Length; i++)
            {
                Vector3 start = corners[i - 1];
                Vector3 finish = corners[i];
                float distance = Vector3.Distance(start, finish);
                Quaternion rotation = Quaternion.LookRotation(finish - start) * Quaternion.Euler(0f, -90f, 0f);

                for (float travelled = 0f; travelled < distance; travelled += ArrowSpacing)
                {
                    GameObject arrow = GetArrow(arrowCount);
                    arrow.transform.SetPositionAndRotation(Vector3.Lerp(start, finish, travelled / distance), rotation);
                    arrowCount++;
                }
            }
            return arrowCount;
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

            // Make the arrows look like they are moving.
            DecalProjector projector = arrow.GetComponentInChildren<DecalProjector>();
            if (projector != null)
            {
                projector.uvBias = new Vector2(-Time.time * ScrollSpeed, 0f);
            }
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
