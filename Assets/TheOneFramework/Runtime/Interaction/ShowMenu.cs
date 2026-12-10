using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Shows a UI screen (for example a letter or a code lock).
    /// The player can't move while the screen is open. Close it with a button
    /// that turns the screen off (GameObject.SetActive(false)).
    /// </summary>
    public class ShowMenu : PlayerActivatable
    {
        [Tooltip("The UI object to show. It should be turned off (hidden) at the start.")]
        public GameObject menuToActivate;

        protected override void OnActivate()
        {
            if (menuToActivate == null)
            {
                Debug.LogError($"{name}: ShowMenu has no menu set.", this);
                return;
            }
            Menus.Show(menuToActivate);
        }

        // Can't be activated again while the menu is still open.
        protected override bool IsBusy()
        {
            return base.IsBusy() || (menuToActivate != null && menuToActivate.activeInHierarchy);
        }
    }
}
