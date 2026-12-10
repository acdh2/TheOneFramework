using System.Collections;
using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Shows UI screens. While a screen is open the player is frozen and the mouse cursor is free.
    /// </summary>
    public static class Menus
    {
        public static void Show(GameObject menu)
        {
            menu.SetActive(true);

            if (Player.Instance != null)
            {
                Player.Instance.DisableControls(menu);
            }

            if (FrameworkManager.Instance != null)
            {
                FrameworkManager.Instance.StartCoroutine(UnfreezePlayerWhenClosed(menu));
            }
        }

        public static void Hide(GameObject menu)
        {
            menu.SetActive(false);
        }

        /// <summary>Waits until the menu is closed (turned off or removed).</summary>
        public static IEnumerator WaitUntilClosed(GameObject menu)
        {
            while (menu != null && menu.activeInHierarchy)
            {
                yield return null;
            }
        }

        private static IEnumerator UnfreezePlayerWhenClosed(GameObject menu)
        {
            yield return WaitUntilClosed(menu);

            if (Player.Instance != null)
            {
                Player.Instance.EnableControls(menu);
            }
        }
    }
}
