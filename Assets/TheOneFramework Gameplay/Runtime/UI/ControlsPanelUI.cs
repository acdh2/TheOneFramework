using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// A help panel with the controls, toggled with H. Esc frees the mouse (handy while testing).
    /// Write the controls of YOUR game in the panel's text.
    /// </summary>
    public class ControlsPanelUI : UIItem
    {
        public bool startShown = true;
        public bool escapeFreesMouse = true;

        void Start() => SetShown(startShown, true);

        void Update()
        {
            if (GameInput.HelpPressed) SetShown(!IsShown);
            if (escapeFreesMouse && GameInput.EscapePressed)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}
