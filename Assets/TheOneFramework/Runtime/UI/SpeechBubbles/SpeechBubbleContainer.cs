using System.Collections;
using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Follows a talking object and stacks its speech bubbles on top of each other.
    /// Created automatically by the SpeechBubbleManager.
    /// </summary>
    public class SpeechBubbleContainer : MonoBehaviour
    {
        // How long a bubble stays visible, in seconds.
        private const float DisplayTime = 4.5f;

        // How big the bubbles are on screen.
        private const float ScreenHeight = 0.1f;
        private const float ScaleFactor = 3.6f;
        private const float MaxScale = 3.1f;

        public Transform target;
        public Vector3 offset;

        // Our own clock. Skipping moves it forward, so all current bubbles disappear.
        private float clock = 0f;

        private void Update()
        {
            clock += Time.deltaTime;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                // The object that was talking is gone.
                Destroy(gameObject);
                return;
            }

            transform.position = target.position + offset;

            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }

            // Keep the bubbles the same size on screen, no matter how far away they are.
            float distance = Vector3.Distance(mainCamera.transform.position, transform.position);
            float visibleHeight = 2f * distance * Mathf.Tan(mainCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float scale = visibleHeight * ScreenHeight * ScaleFactor;
            if (scale > MaxScale)
            {
                // Too far away: hide the bubbles.
                scale = 0f;
            }

            transform.localScale = Vector3.one * scale;
            transform.rotation = mainCamera.transform.rotation;
        }

        /// <summary>Shows a bubble until its time is up (or the player skips it).</summary>
        public IEnumerator Show(SpeechBubble bubble)
        {
            // Move the bubbles that are already there up, to make room for the new one.
            float height = bubble.GetHeight();
            foreach (Transform child in transform)
            {
                child.localPosition += new Vector3(0f, height, 0f);
            }

            bubble.transform.SetParent(transform, false);

            float endTime = clock + DisplayTime;
            while (clock < endTime && bubble != null)
            {
                yield return null;
            }

            if (bubble != null)
            {
                Destroy(bubble.gameObject);
            }
        }

        public void Skip()
        {
            clock += DisplayTime;
        }
    }
}
