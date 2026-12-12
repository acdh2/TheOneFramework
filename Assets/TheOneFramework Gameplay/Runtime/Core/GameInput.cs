using UnityEngine;
using Unity.Scripting.LifecycleManagement;
#if !ENABLE_LEGACY_INPUT_MANAGER && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// The ONE place where keys and buttons are read.
    /// Every other script asks GameInput ("is jump pressed?") instead of reading keys itself,
    /// so if you want different controls you only change this file.
    ///
    /// Works with the old Input Manager AND the new Input System package:
    /// Unity picks the right half automatically (Project Settings > Player > Active Input Handling).
    ///
    ///   Move ........ WASD / arrow keys / left stick
    ///   Look ........ mouse / right stick
    ///   Jump ........ Space / gamepad South (A)
    ///   Attack ...... Left mouse / J / gamepad West (X)
    ///   Crouch ...... Left Ctrl / C / gamepad East (B)  (hold)
    ///   Sprint ...... Left Shift / left stick press      (hold)
    ///   Throw ....... Q / gamepad North (Y)   (not right mouse: many cameras use it to look around)
    ///   Slide ....... Ctrl / C while running (in the air: dash); gamepad right shoulder rolls
    ///   Shoot ....... F / gamepad right trigger   (Shooter can use the Attack button instead)
    ///   Reload ...... R / gamepad left shoulder
    ///   Interact .... E
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class GameInput
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        // ---------------- Old Input Manager ----------------
        public static Vector2 Move
        {
            get
            {
                float x = 0f, y = 0f;
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) x -= 1f;
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x += 1f;
                if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) y -= 1f;
                if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) y += 1f;
                return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
            }
        }

        public static Vector2 Look => new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        public static bool JumpPressed => Input.GetKeyDown(KeyCode.Space);
        public static bool JumpHeld => Input.GetKey(KeyCode.Space);
        public static bool AttackPressed => Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J);
        public static bool CrouchHeld => Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C);
        public static bool SprintHeld => Input.GetKey(KeyCode.LeftShift);
        public static bool ThrowPressed => Input.GetKeyDown(KeyCode.Q);
        public static bool InteractPressed => Input.GetKeyDown(KeyCode.E);
        public static bool HelpPressed => Input.GetKeyDown(KeyCode.H);
        public static bool EscapePressed => Input.GetKeyDown(KeyCode.Escape);
        public static bool DodgePressed => false; // roll: press crouch while running (see DodgeRoll)
        public static bool CrouchPressed => Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.C);
        public static bool AttackHeld => Input.GetMouseButton(0) || Input.GetKey(KeyCode.J);
        public static bool ShootPressed => Input.GetKeyDown(KeyCode.F);
        public static bool ShootHeld => Input.GetKey(KeyCode.F);
        public static bool ReloadPressed => Input.GetKeyDown(KeyCode.R);

#elif ENABLE_INPUT_SYSTEM
        // ---------------- New Input System ----------------
        static Keyboard K => Keyboard.current;
        static Mouse M => Mouse.current;
        static Gamepad G => Gamepad.current;

        public static Vector2 Move
        {
            get
            {
                Vector2 v = Vector2.zero;
                if (K != null)
                {
                    if (K.aKey.isPressed || K.leftArrowKey.isPressed) v.x -= 1f;
                    if (K.dKey.isPressed || K.rightArrowKey.isPressed) v.x += 1f;
                    if (K.sKey.isPressed || K.downArrowKey.isPressed) v.y -= 1f;
                    if (K.wKey.isPressed || K.upArrowKey.isPressed) v.y += 1f;
                }
                if (G != null) v += G.leftStick.ReadValue();
                return Vector2.ClampMagnitude(v, 1f);
            }
        }

        public static Vector2 Look
        {
            get
            {
                Vector2 v = Vector2.zero;
                if (M != null) v += M.delta.ReadValue() * 0.1f; // roughly matches old "Mouse X" scale
                if (G != null) v += G.rightStick.ReadValue() * 0.5f;
                return v;
            }
        }

        public static bool JumpPressed => (K != null && K.spaceKey.wasPressedThisFrame) || (G != null && G.buttonSouth.wasPressedThisFrame);
        public static bool JumpHeld => (K != null && K.spaceKey.isPressed) || (G != null && G.buttonSouth.isPressed);
        public static bool AttackPressed => (M != null && M.leftButton.wasPressedThisFrame) || (K != null && K.jKey.wasPressedThisFrame) || (G != null && G.buttonWest.wasPressedThisFrame);
        public static bool CrouchHeld => (K != null && (K.leftCtrlKey.isPressed || K.cKey.isPressed)) || (G != null && G.buttonEast.isPressed);
        public static bool SprintHeld => (K != null && K.leftShiftKey.isPressed) || (G != null && G.leftStickButton.isPressed);
        public static bool ThrowPressed => (K != null && K.qKey.wasPressedThisFrame) || (G != null && G.buttonNorth.wasPressedThisFrame);
        public static bool InteractPressed => K != null && K.eKey.wasPressedThisFrame;
        public static bool HelpPressed => K != null && K.hKey.wasPressedThisFrame;
        public static bool EscapePressed => K != null && K.escapeKey.wasPressedThisFrame;
        public static bool DodgePressed => G != null && G.rightShoulder.wasPressedThisFrame; // keyboard: press crouch while running
        public static bool CrouchPressed => (K != null && (K.leftCtrlKey.wasPressedThisFrame || K.cKey.wasPressedThisFrame)) || (G != null && G.buttonEast.wasPressedThisFrame);
        public static bool AttackHeld => (M != null && M.leftButton.isPressed) || (K != null && K.jKey.isPressed) || (G != null && G.buttonWest.isPressed);
        public static bool ShootPressed => (K != null && K.fKey.wasPressedThisFrame) || (G != null && G.rightTrigger.wasPressedThisFrame);
        public static bool ShootHeld => (K != null && K.fKey.isPressed) || (G != null && G.rightTrigger.isPressed);
        public static bool ReloadPressed => (K != null && K.rKey.wasPressedThisFrame) || (G != null && G.leftShoulder.wasPressedThisFrame);
#endif
    }
}
