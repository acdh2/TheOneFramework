using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Moves between waypoints. The player rides along automatically (PlayerMotor reads Delta).
    ///
    /// Setup: add empty GameObjects as waypoints and drag them into the list.
    /// The platform's starting position is always the first point, so one waypoint = back and forth.
    /// Waypoint positions are remembered at Start, so it's fine to make them children of the platform.
    ///
    /// Tip: call Activate() from a button/pressure plate (UnityEvent) and untick startActive.
    /// </summary>
    [DefaultExecutionOrder(-100)] // move BEFORE the player so riding is smooth
    public class MovingPlatform : MonoBehaviour
    {
        public enum LoopMode { PingPong, Loop, Once }

        public Transform[] waypoints;
        public float speed = 2f;
        public float waitAtEachPoint = 0.5f;
        public LoopMode mode = LoopMode.PingPong;
        public bool startActive = true;

        /// <summary>How far the platform moved this frame.</summary>
        public Vector3 Delta { get; private set; }

        Vector3[] points;
        int targetIndex = 1;
        int direction = 1;
        float waitTimer;
        bool active;

        void Start()
        {
            int count = waypoints != null ? waypoints.Length : 0;
            points = new Vector3[count + 1];
            points[0] = transform.position;
            for (int i = 0; i < count; i++) points[i + 1] = waypoints[i] ? waypoints[i].position : transform.position;
            active = startActive;
        }

        public void Activate() => active = true;
        public void Deactivate() => active = false;
        public void Toggle() => active = !active;

        void Update()
        {
            Delta = Vector3.zero;
            if (!active || points == null || points.Length < 2) return;

            if (waitTimer > 0f)
            {
                waitTimer -= Time.deltaTime;
                return;
            }

            Vector3 before = transform.position;
            transform.position = Vector3.MoveTowards(before, points[targetIndex], speed * Time.deltaTime);
            Delta = transform.position - before;

            if ((transform.position - points[targetIndex]).sqrMagnitude < 0.0001f)
            {
                waitTimer = waitAtEachPoint;
                NextTarget();
            }
        }

        void NextTarget()
        {
            int last = points.Length - 1;
            switch (mode)
            {
                case LoopMode.Loop:
                    targetIndex = (targetIndex + 1) % points.Length;
                    break;
                case LoopMode.Once:
                    if (targetIndex < last) targetIndex++;
                    else active = false;
                    break;
                default: // PingPong
                    if (targetIndex + direction > last || targetIndex + direction < 0) direction = -direction;
                    targetIndex += direction;
                    break;
            }
        }

        void OnDrawGizmos()
        {
            if (waypoints == null) return;
            Gizmos.color = Color.cyan;
            Vector3 prev = Application.isPlaying && points != null ? points[0] : transform.position;
            foreach (var w in waypoints)
            {
                if (!w) continue;
                Gizmos.DrawLine(prev, w.position);
                Gizmos.DrawWireCube(w.position, Vector3.one * 0.3f);
                prev = w.position;
            }
        }
    }
}
