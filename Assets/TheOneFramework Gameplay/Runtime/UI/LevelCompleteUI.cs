using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// The "level complete" screen, shown when the player reaches a GoalZone (or a script or dialogue
    /// calls GoalZone.CompleteLevel). It replaces the GoalZone's
    /// simple text. Add buttons and connect their On Click to Restart, Load Scene or Quit.
    /// The mouse is freed while it's shown so the buttons can be clicked.
    /// </summary>
    public class LevelCompleteUI : UIItem
    {
        [Tooltip("{0} = the GoalZone's Message.")]
        public TMP_Text titleText;
        public string titleFormat = "{0}";
        [Tooltip("{0} = seconds the level took.")]
        public TMP_Text timeText;
        public string timeFormat = "Time: {0:0.0} s";
        [Tooltip("Stop the game while the screen is shown.")]
        public bool pauseGame = false;

        void OnEnable()
        {
            GoalZone.AnyCompleted += OnComplete;
            GoalZone.customScreens++;
        }

        void OnDisable()
        {
            GoalZone.AnyCompleted -= OnComplete;
            GoalZone.customScreens--;
            if (pauseGame && IsShown) Time.timeScale = 1f;
        }

        void Start() => SetShown(false, true);

        void OnComplete(string message)
        {
            if (titleText) titleText.text = string.Format(titleFormat, message);
            if (timeText) timeText.text = string.Format(timeFormat, Time.timeSinceLevelLoad);
            SetShown(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (pauseGame) Time.timeScale = 0f;
        }

        // ---------------- for buttons ----------------

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>The scene must be in File > Build Profiles / Build Settings.</summary>
        public void LoadScene(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
