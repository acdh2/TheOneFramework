using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Plays the next animation from a list each time it is activated.
    /// For example: a drawer that opens, then closes, then opens again.
    /// </summary>
    public class AnimationToggle : PlayerActivatable
    {
        public enum ToggleMode
        {
            [Tooltip("Play the animations in order, and start over at the end.")]
            Looped,
            [Tooltip("Play the animations in order once, then stop.")]
            Once,
            [Tooltip("Play the animations in a random order.")]
            Random
        }

        [Tooltip("The object with the Animator. Leave empty to use this object.")]
        public GameObject target;

        [Tooltip("The names of the animation states in the Animator, in the order they should play.")]
        public List<string> animationStates = new List<string>();

        [UnityEngine.Serialization.FormerlySerializedAs("toggleMode")]
        public ToggleMode mode = ToggleMode.Looped;

        private Animator animator;
        private readonly List<string> statesToPlay = new List<string>();
        private bool isPlaying = false;

        private void Start()
        {
            GameObject animatedObject = target != null ? target : gameObject;
            animator = animatedObject.GetComponent<Animator>();

            if (animator == null)
            {
                Debug.LogError($"{name}: AnimationToggle needs an Animator on {animatedObject.name}.", this);
            }

            FillStatesToPlay();
        }

        protected override void OnActivate()
        {
            PlayNextAnimation();
        }

        /// <summary>Plays the next animation. Also used by &lt;&lt;toggle_animation&gt;&gt;.</summary>
        public void PlayNextAnimation()
        {
            if (animator == null)
            {
                return;
            }

            if (statesToPlay.Count == 0)
            {
                if (mode == ToggleMode.Once)
                {
                    return;
                }
                FillStatesToPlay();
            }

            if (statesToPlay.Count == 0)
            {
                return;
            }

            string nextState = statesToPlay[0];
            statesToPlay.RemoveAt(0);

            animator.Play(nextState);
            StartCoroutine(WaitForAnimationToEnd());
        }

        private void FillStatesToPlay()
        {
            statesToPlay.Clear();
            statesToPlay.AddRange(animationStates);

            if (mode == ToggleMode.Random)
            {
                // Shuffle the list: swap every item with a random other item.
                for (int i = 0; i < statesToPlay.Count; i++)
                {
                    int randomIndex = UnityEngine.Random.Range(i, statesToPlay.Count);
                    (statesToPlay[i], statesToPlay[randomIndex]) = (statesToPlay[randomIndex], statesToPlay[i]);
                }
            }
        }

        private IEnumerator WaitForAnimationToEnd()
        {
            isPlaying = true;
            yield return AnimationHelper.WaitForAnimationToEnd(animator);
            isPlaying = false;
        }

        protected override bool IsBusy()
        {
            return isPlaying;
        }
    }
}
