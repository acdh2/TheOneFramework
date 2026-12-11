using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// The end of a level. When the player enters: shows a message, fires onReached, and can load
    /// the next scene. Needs a Collider with "Is Trigger" ticked.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class GoalZone : MonoBehaviour
    {
        public string message = "Level complete!";
        [Tooltip("Scene to load after the delay (must be in Build Settings). Empty = stay.")]
        public string nextScene = "";
        public float loadDelay = 2f;

        public UnityEvent onReached = new UnityEvent();

        /// <summary>Any goal reached (LevelCompleteUI listens to this).</summary>
        public static event System.Action<GoalZone> AnyReached;

        /// <summary>The level was completed (a GoalZone, or CompleteLevel from a script or a dialogue): the message.</summary>
        public static event System.Action<string> AnyCompleted;

        /// <summary>Complete the level from anywhere, e.g. at the end of a conversation.</summary>
        public static void CompleteLevel(string message) => AnyCompleted?.Invoke(message);

        /// <summary>Set by LevelCompleteUI: when a real UI shows the message, the simple on-screen text is skipped.</summary>
        public static int customScreens;

        bool reached;

        void OnTriggerEnter(Collider other)
        {
            if (reached || other.GetComponentInParent<IPlayerCharacter>() == null) return;
            reached = true;
            onReached.Invoke();
            AnyReached?.Invoke(this);
            AnyCompleted?.Invoke(message);
            if (!string.IsNullOrEmpty(nextScene)) Invoke(nameof(LoadNext), loadDelay);
        }

        void LoadNext() => SceneManager.LoadScene(nextScene);

        void OnGUI()
        {
            if (customScreens > 0) return;
            if (!reached || string.IsNullOrEmpty(message)) return;
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.RoundToInt(Screen.height * 0.08f),
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), message, style);
        }
    }
}
