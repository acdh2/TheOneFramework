using UnityEngine;
using UnityEngine.Serialization;

namespace TheOneFramework
{
    /// <summary>
    /// Base class for everything the player can activate.
    ///
    /// An object is activated when:
    /// - the player holds E near it (add a ProximityTrigger to the object), or
    /// - the player touches it ("Activate On Touch"), or
    /// - the scene starts ("Activate On Start"), or
    /// - a Yarn script calls &lt;&lt;activate "ObjectName"&gt;&gt;.
    ///
    /// To make your own: inherit from PlayerActivatable and override OnActivate().
    /// </summary>
    public abstract class PlayerActivatable : MonoBehaviour
    {
        // How long (in seconds) an object waits before it can be activated again.
        private const float CooldownTime = 1f;

        [Tooltip("Can this be activated more than once?")]
        public bool canRepeat = false;

        [Tooltip("Activate when the player touches this object.")]
        [FormerlySerializedAs("shouldActivateOnCollision")]
        public bool activateOnTouch = false;

        [Tooltip("Activate as soon as the scene starts.")]
        public bool activateOnStart = false;

        /// <summary>
        /// When false, this object can't be activated. Used by &lt;&lt;set_enabled&gt;&gt; and UseInventoryItem.
        /// </summary>
        [HideInInspector]
        public bool canBeActivated = true;

        private bool hasBeenActivated = false;
        private float lastActivationTime = float.NegativeInfinity;

        /// <summary>Is it possible to activate this object right now?</summary>
        public bool IsAvailable()
        {
            if (!canBeActivated || !enabled)
            {
                return false;
            }
            if (hasBeenActivated && !canRepeat)
            {
                return false;
            }
            return !IsBusy();
        }

        /// <summary>Activates this object, if it is available.</summary>
        public void Activate()
        {
            if (!IsAvailable())
            {
                return;
            }

            hasBeenActivated = true;
            lastActivationTime = Time.time;
            OnActivate();
        }

        /// <summary>Called by the player when it touches this object.</summary>
        public void OnTouchedByPlayer()
        {
            if (activateOnTouch)
            {
                Activate();
            }
        }

        /// <summary>What happens when this object is activated. Write this in your own class.</summary>
        protected abstract void OnActivate();

        /// <summary>
        /// Returns true while this object is still busy (for example: an animation is playing).
        /// It can't be activated again until it is done.
        /// </summary>
        protected virtual bool IsBusy()
        {
            return Time.time - lastActivationTime < CooldownTime;
        }

        /// <summary>Lets the object be activated again, even if "Can Repeat" is off.</summary>
        protected void AllowAnotherActivation()
        {
            hasBeenActivated = false;
        }
    }
}
