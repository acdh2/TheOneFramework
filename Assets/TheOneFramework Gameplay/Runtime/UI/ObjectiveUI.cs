using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Shows the current objective ("Reach the gate unseen"). Change it during the game with:
    ///  - an ObjectiveZone (a trigger the player walks into), or
    ///  - a UnityEvent calling ObjectiveUI > Set (e.g. GroupDefeatedEvent > On All Defeated), or
    ///  - code: ObjectiveUI.SetObjective("…").
    /// "New Objective" (optional) is shown for a moment whenever it changes – e.g. a flashing label.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class ObjectiveUI : UIItem
    {
        public TMP_Text text;
        [Tooltip("{0} = the objective.")]
        public string format = "{0}";
        [Tooltip("Objective at the start of the level.")]
        [TextArea] public string startObjective = "";
        [Tooltip("Shown for a few seconds when the objective changes.")]
        public GameObject newObjective;
        public float newObjectiveTime = 2.5f;

        /// <summary>The objective right now (shared by all ObjectiveUIs).</summary>
        public static string Current { get; private set; } = "";
        static event System.Action Changed;

        /// <summary>Change the objective everywhere. Empty = no objective (the UI hides).</summary>
        public static void SetObjective(string objective)
        {
            Current = objective ?? "";
            Changed?.Invoke();
        }

        /// <summary>For UnityEvents: change the objective.</summary>
        public void Set(string objective) => SetObjective(objective);

        /// <summary>For UnityEvents: remove the objective.</summary>
        public void Clear() => SetObjective("");

        float newUntil;

        // A new (or restarted) level starts without the old level's objective.
        // (Scenes load like this: Awake → sceneLoaded → Start, so the start objective is set in Start.)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLoad()
        {
            Current = "";
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single) Current = "";
        }

        void Start()
        {
            if (!string.IsNullOrEmpty(startObjective)) SetObjective(startObjective);
        }

        void OnEnable() { Changed += OnChanged; Show(false); }
        void OnDisable() => Changed -= OnChanged;

        void OnChanged() => Show(true);

        void Show(bool isNew)
        {
            if (text) text.text = string.Format(format, Current);
            SetShown(!string.IsNullOrEmpty(Current), !isNew);
            if (isNew && !string.IsNullOrEmpty(Current)) newUntil = Time.unscaledTime + newObjectiveTime;
        }

        void Update()
        {
            if (newObjective) newObjective.SetActive(IsShown && Time.unscaledTime < newUntil);
        }
    }
}
