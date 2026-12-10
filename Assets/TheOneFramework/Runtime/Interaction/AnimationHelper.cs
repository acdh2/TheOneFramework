using System.Collections;
using UnityEngine;

namespace TheOneFramework
{
    public static class AnimationHelper
    {
        /// <summary>
        /// Waits until the animation that is playing on layer 0 has finished.
        /// Call this right after Animator.Play().
        /// </summary>
        public static IEnumerator WaitForAnimationToEnd(Animator animator)
        {
            // Wait one frame, so the Animator has actually switched to the new animation.
            yield return null;

            int stateWeStarted = animator.GetCurrentAnimatorStateInfo(0).fullPathHash;

            while (animator != null)
            {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

                // Stop waiting when the animation is done, or when another animation has started.
                if (state.fullPathHash != stateWeStarted || state.normalizedTime >= 1f)
                {
                    break;
                }
                yield return null;
            }
        }
    }
}
