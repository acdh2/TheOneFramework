using TMPro;
using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// A single speech bubble. Resizes itself to fit the text.
    /// </summary>
    public class SpeechBubble : MonoBehaviour
    {
        private const float MinWidth = 0.1f;
        private const float MaxWidth = 2.0f;
        private const float MinHeight = 0.12f;
        private const float MaxHeight = 1.5f;
        private const float BorderSize = 0.05f;
        private const float TailSize = 0.05f;

        private RectTransform body;
        private TextMeshPro text;

        private void Awake()
        {
            body = (RectTransform)transform.Find("Body");
            text = body.Find("Text").GetComponent<TextMeshPro>();
        }

        /// <summary>The total height of the bubble, including the border and the tail.</summary>
        public float GetHeight()
        {
            return body.sizeDelta.y + BorderSize + TailSize;
        }

        public void SetMessage(string message)
        {
            Vector2 preferredSize = text.GetPreferredValues(message, MaxWidth, float.MaxValue);
            float width = Mathf.Clamp(preferredSize.x, MinWidth, MaxWidth);
            float height = Mathf.Clamp(preferredSize.y, MinHeight, MaxHeight);

            body.sizeDelta = new Vector2(width, height);
            text.SetText(message);
        }
    }
}
