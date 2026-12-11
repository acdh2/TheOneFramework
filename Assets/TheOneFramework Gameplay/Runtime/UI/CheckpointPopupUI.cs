using TMPro;
using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Pops up for a few seconds when the player reaches a new Checkpoint.
    /// {0} in Format = the checkpoint's Display Name (empty if it has none).
    /// </summary>
    public class CheckpointPopupUI : UIItem
    {
        public TMP_Text text;
        public string format = "Checkpoint reached";
        public float showTime = 2f;

        float hideAt;

        void OnEnable() => Checkpoint.AnyActivated += OnCheckpoint;
        void OnDisable() => Checkpoint.AnyActivated -= OnCheckpoint;
        void Start() => SetShown(false, true);

        void OnCheckpoint(Checkpoint c)
        {
            // the start checkpoint is touched the moment the game begins – no popup for that one
            if (Time.timeSinceLevelLoad < 1f) return;
            if (text) text.text = string.Format(format, c.displayName);
            hideAt = Time.unscaledTime + showTime;
            SetShown(true);
        }

        void Update()
        {
            if (IsShown && Time.unscaledTime >= hideAt) SetShown(false);
        }
    }
}
