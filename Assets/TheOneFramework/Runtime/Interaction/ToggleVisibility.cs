using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Makes an object invisible when it is activated, and visible again the next time
    /// (check "Can Repeat" for that). The object stays where it is: only its look is hidden.
    /// </summary>
    public class ToggleVisibility : PlayerActivatable
    {
        [Tooltip("The object to show or hide. Leave empty to use this object.")]
        public GameObject target;

        protected override void OnActivate()
        {
            GameObject objectToToggle = target != null ? target : gameObject;

            foreach (Renderer objectRenderer in objectToToggle.GetComponentsInChildren<Renderer>())
            {
                objectRenderer.enabled = !objectRenderer.enabled;
            }
        }
    }
}
