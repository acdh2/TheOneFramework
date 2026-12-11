using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Base class for every GameplayKit UI item. You design the look yourself (Images, TextMeshPro texts,
    /// your own sprites and fonts, anywhere on a Canvas); the UI item only fills in values and shows or
    /// hides things at the right moment.
    ///
    /// Showing and hiding: if "Content" is set, that child object is switched on and off. Otherwise this
    /// object gets a CanvasGroup and is faded in and out (Fade Time). The script itself keeps running.
    /// </summary>
    public abstract class UIItem : MonoBehaviour
    {
        [Header("Show / hide")]
        [Tooltip("The part that is shown and hidden. Empty = this object, faded with a CanvasGroup.")]
        public GameObject content;
        [Tooltip("Seconds to fade in/out (only without Content).")]
        public float fadeTime = 0.15f;

        public UnityEvent onShown = new UnityEvent();
        public UnityEvent onHidden = new UnityEvent();

        public bool IsShown { get; private set; } = true;

        CanvasGroup canvasGroup;
        Coroutine fade;
        bool initialised;

        /// <summary>Show or hide the item. Instant = no fade.</summary>
        protected void SetShown(bool shown, bool instant = false)
        {
            if (initialised && shown == IsShown) return;
            bool first = !initialised;
            initialised = true;
            IsShown = shown;

            if (content && content != gameObject)
            {
                content.SetActive(shown);
            }
            else
            {
                if (!canvasGroup) canvasGroup = GetComponent<CanvasGroup>();
                if (!canvasGroup) canvasGroup = gameObject.AddComponent<CanvasGroup>();
                canvasGroup.interactable = shown;
                canvasGroup.blocksRaycasts = shown;
                if (fade != null) StopCoroutine(fade);
                if (instant || fadeTime <= 0f || !isActiveAndEnabled) canvasGroup.alpha = shown ? 1f : 0f;
                else fade = StartCoroutine(Fade(shown ? 1f : 0f));
            }

            if (first) return; // no events for the starting state
            if (shown) onShown.Invoke();
            else onHidden.Invoke();
        }

        IEnumerator Fade(float to)
        {
            float from = canvasGroup.alpha;
            for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
            {
                canvasGroup.alpha = Mathf.Lerp(from, to, t / fadeTime);
                yield return null;
            }
            canvasGroup.alpha = to;
            fade = null;
        }

        // ---------------- finding the player ----------------

        Health player;

        /// <summary>The player's Health (the first Health on the Player side).</summary>
        protected Health Player
        {
            get
            {
                if (player && player.isActiveAndEnabled) return player;
                player = null;
                foreach (var h in Health.All)
                    if (h.faction == Faction.Player) { player = h; break; }
                return player;
            }
        }

        /// <summary>A component on the player (Thrower, Shooter, StealthPlayer…), or null.</summary>
        protected T OnPlayer<T>() where T : Component
        {
            var p = Player;
            return p ? p.GetComponent<T>() : null;
        }
    }
}
