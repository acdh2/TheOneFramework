using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Base class for UI items that show a number: health, rocks, ammo, enemies left, detection.
    /// Use any of these, or all at once – they're all optional:
    ///  - Text:   a TextMeshPro text, filled in with Format. {0} = value, {1} = maximum, {2} = percent.
    ///  - Fill:   an Image with Image Type "Filled" (a bar or a circle).
    ///  - Icons:  a row of Images, e.g. hearts. Icon 1..value are "full", the rest "empty".
    ///  - Events: On Increased / On Decreased / On Empty, to play a sound or an animation.
    /// </summary>
    public abstract class UIValueDisplay : UIItem
    {
        [Header("Text")]
        public TMP_Text text;
        [Tooltip("{0} = value, {1} = maximum, {2} = percent. Example: \"Health {0}/{1}\"")]
        public string format = "{0}";
        [Tooltip("Shown instead of the number when there's no limit (e.g. unlimited ammo).")]
        public string unlimitedText = "∞";

        [Header("Bar")]
        [Tooltip("An Image with Image Type set to Filled.")]
        public Image fill;
        [Tooltip("How fast the bar follows the value. 0 = instantly.")]
        public float fillSpeed = 4f;
        [Tooltip("Colour the bar by how full it is (left of the gradient = empty).")]
        public bool colorByValue = false;
        public Gradient fillColors = new Gradient();

        [Header("Icons (e.g. hearts)")]
        public Image[] icons = new Image[0];
        [Tooltip("Sprite for a full icon. Empty = keep the icon's own sprite.")]
        public Sprite fullIcon;
        [Tooltip("Sprite for an empty icon. Empty = hide empty icons.")]
        public Sprite emptyIcon;

        [Header("Hide")]
        public bool hideWhenZero = false;
        [Tooltip("Hide when there's nothing to show (e.g. no Shooter on the player).")]
        public bool hideWithoutSource = true;

        [Header("Events")]
        public UnityEvent onIncreased = new UnityEvent();
        public UnityEvent onDecreased = new UnityEvent();
        public UnityEvent onEmpty = new UnityEvent();

        /// <summary>The value to show. Return false when there's nothing to show. max &lt;= 0 = no maximum, current &lt; 0 = unlimited.</summary>
        protected abstract bool ReadValue(out float current, out float max);

        float shownFill = -1f;
        float lastValue = float.NaN;

        protected virtual void LateUpdate()
        {
            if (!ReadValue(out float current, out float max))
            {
                if (hideWithoutSource) SetShown(false, true);
                return;
            }

            bool unlimited = current < 0f;
            float ratio = unlimited ? 1f : (max > 0f ? Mathf.Clamp01(current / max) : 1f);
            SetShown(!(hideWhenZero && !unlimited && current <= 0f));

            if (text)
            {
                string value = unlimited ? unlimitedText : current.ToString("0");
                string maximum = max > 0f ? max.ToString("0") : "";
                text.text = string.Format(format, value, maximum, Mathf.RoundToInt(ratio * 100f));
            }

            if (fill)
            {
                shownFill = shownFill < 0f || fillSpeed <= 0f ? ratio : Mathf.MoveTowards(shownFill, ratio, fillSpeed * Time.unscaledDeltaTime);
                fill.fillAmount = shownFill;
                if (colorByValue) fill.color = fillColors.Evaluate(shownFill);
            }

            for (int i = 0; i < icons.Length; i++)
            {
                if (!icons[i]) continue;
                bool full = unlimited || i < Mathf.RoundToInt(current);
                bool exists = max <= 0f || i < Mathf.RoundToInt(max) || full;
                if (full && fullIcon) icons[i].sprite = fullIcon;
                if (!full && emptyIcon) icons[i].sprite = emptyIcon;
                icons[i].enabled = exists && (full || emptyIcon != null);
            }

            if (!float.IsNaN(lastValue) && current != lastValue)
            {
                if (current > lastValue) onIncreased.Invoke();
                else onDecreased.Invoke();
                if (!unlimited && current <= 0f) onEmpty.Invoke();
            }
            lastValue = current;
        }
    }
}
