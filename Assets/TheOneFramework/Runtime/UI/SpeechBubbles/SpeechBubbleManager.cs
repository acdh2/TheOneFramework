using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework
{
    /// <summary>
    /// Shows speech bubbles above objects. Used by &lt;&lt;say "NPC" "Hello!"&gt;&gt;.
    /// Press E or Enter to skip to the next bubble.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class SpeechBubbleManager : MonoBehaviour
    {
        public static SpeechBubbleManager Instance { get; private set; }

        [Tooltip("The prefab for a single speech bubble.")]
        public GameObject speechBubblePrefab;

        // One container per object that is talking. A container stacks its bubbles.
        private readonly List<SpeechBubbleContainer> containers = new List<SpeechBubbleContainer>();

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            // Remove containers of objects that no longer exist (for example after a scene change).
            containers.RemoveAll(container => container == null);

            if (FrameworkInput.AdvanceText.WasPressedThisFrame())
            {
                foreach (SpeechBubbleContainer container in containers)
                {
                    container.Skip();
                }
            }
        }

        /// <summary>Shows a speech bubble above the speaker. The coroutine ends when the bubble disappears.</summary>
        public IEnumerator Say(GameObject speaker, string message, Vector3 offset)
        {
            SpeechBubbleContainer container = GetContainer(speaker, offset);

            GameObject bubbleObject = Instantiate(speechBubblePrefab);
            SpeechBubble bubble = bubbleObject.GetComponent<SpeechBubble>();
            bubble.SetMessage(message);

            return container.Show(bubble);
        }

        private SpeechBubbleContainer GetContainer(GameObject speaker, Vector3 offset)
        {
            SpeechBubbleContainer container = containers.Find(existing => existing.target == speaker.transform);

            if (container == null)
            {
                GameObject containerObject = new GameObject("Speech bubbles of " + speaker.name);
                containerObject.transform.SetParent(transform, false);
                container = containerObject.AddComponent<SpeechBubbleContainer>();
                containers.Add(container);
            }

            container.target = speaker.transform;
            container.offset = offset;
            return container;
        }
    }
}
