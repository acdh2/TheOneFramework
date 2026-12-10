using System.Collections;
using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Plays the animation of an Animator once.
    /// The animation waits on its first frame until the object is activated.
    /// Make sure "Loop Time" is turned off on the animation clip.
    /// </summary>
    public class SimpleAnimationTrigger : PlayerActivatable
    {
        [Tooltip("The object with the Animator. Leave empty to use this object.")]
        public GameObject target;

        private Animator animator;
        private bool isPlaying = false;

        private void Start()
        {
            GameObject animatedObject = target != null ? target : gameObject;
            animator = animatedObject.GetComponent<Animator>();

            if (animator == null)
            {
                Debug.LogError($"{name}: SimpleAnimationTrigger needs an Animator on {animatedObject.name}.", this);
                return;
            }

            // Pause the animation on its first frame.
            animator.speed = 0f;
        }

        protected override void OnActivate()
        {
            Animate();
        }

        /// <summary>Plays the animation from the start. Also used by &lt;&lt;animate&gt;&gt;.</summary>
        public void Animate()
        {
            if (animator == null)
            {
                return;
            }

            int currentState = animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
            animator.Play(currentState, 0, 0f);
            animator.speed = 1f;
            StartCoroutine(WaitForAnimationToEnd());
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
