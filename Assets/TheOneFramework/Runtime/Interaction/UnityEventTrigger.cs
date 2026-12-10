using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework
{
    /// <summary>
    /// Runs a UnityEvent. With this you can call almost anything in Unity:
    /// turn objects on or off, play a particle effect, start an animation, ...
    /// </summary>
    public class UnityEventTrigger : PlayerActivatable
    {
        [Tooltip("What should happen when this object is activated.")]
        public UnityEvent targetEvent;

        protected override void OnActivate()
        {
            targetEvent.Invoke();
        }
    }
}
