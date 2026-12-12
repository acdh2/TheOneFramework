using UnityEngine.InputSystem;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework
{
    /// <summary>
    /// The keys the framework listens to. The framework has its own input,
    /// so it works with any player controller.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class FrameworkInput
    {
        private static InputAction interact;
        private static InputAction toggleInventory;
        private static InputAction inventoryKeyI;
        private static InputAction advanceText;

        /// <summary>Hold to interact with objects (E).</summary>
        public static InputAction Interact
        {
            get { return GetOrCreate(ref interact, "Interact", "<Keyboard>/e", "<Gamepad>/buttonWest"); }
        }

        /// <summary>Show or hide the inventory (Tab).</summary>
        public static InputAction ToggleInventory
        {
            get { return GetOrCreate(ref toggleInventory, "Inventory", "<Keyboard>/tab", "<Gamepad>/buttonNorth"); }
        }

        /// <summary>
        /// True in the frame the inventory key is pressed: Tab, or I.
        /// With "Two Fingers Or Scroll Wheel" I zooms in, so then only Tab opens the inventory.
        /// </summary>
        public static bool InventoryPressedThisFrame
        {
            get
            {
                if (ToggleInventory.WasPressedThisFrame())
                {
                    return true;
                }
                return !UsesScrollToLook && GetOrCreate(ref inventoryKeyI, "InventoryI", "<Keyboard>/i").WasPressedThisFrame();
            }
        }

        /// <summary>Skip to the next speech bubble (E or Enter).</summary>
        public static InputAction AdvanceText
        {
            get { return GetOrCreate(ref advanceText, "AdvanceText", "<Keyboard>/e", "<Keyboard>/enter"); }
        }

        /// <summary>True while the right mouse button is held down.</summary>
        public static bool IsLookButtonHeld
        {
            get { return Mouse.current != null && Mouse.current.rightButton.isPressed; }
        }

        /// <summary>True when the setting Mouse Look is "Two Fingers Or Scroll Wheel".</summary>
        public static bool UsesScrollToLook
        {
            get { return FrameworkSettings.Instance.mouseLook == MouseLookMode.TwoFingersOrScrollWheel; }
        }

        /// <summary>
        /// Two fingers on the trackpad, or the scroll wheel, this frame, in the computer's own units.
        /// A Mac counts pixels (one swipe across a MacBook trackpad is about 1000);
        /// Windows counts 120 for one click of a scroll wheel.
        /// </summary>
        public static UnityEngine.Vector2 ScrollThisFrame
        {
            get
            {
                if (Mouse.current == null)
                {
                    return UnityEngine.Vector2.zero;
                }
                UnityEngine.Vector2 scroll = Mouse.current.scroll.ReadValue();
                if (InputSystem.settings.scrollDeltaBehavior == InputSettings.ScrollDeltaBehavior.UniformAcrossAllPlatforms)
                {
                    scroll *= 120f; // this project setting makes one click 1, so go back to the computer's units
                }
                return scroll;
            }
        }

        /// <summary>Zoom keys: +1 while O is held (zoom out), -1 while I is held (zoom in).</summary>
        public static float ZoomKeys
        {
            get
            {
                if (Keyboard.current == null)
                {
                    return 0f;
                }
                float zoom = 0f;
                if (Keyboard.current.oKey.isPressed) zoom += 1f;
                if (Keyboard.current.iKey.isPressed) zoom -= 1f;
                return zoom;
            }
        }

        private static InputAction GetOrCreate(ref InputAction action, string name, params string[] bindings)
        {
            if (action == null)
            {
                action = new InputAction(name, InputActionType.Button);
                foreach (string binding in bindings)
                {
                    action.AddBinding(binding);
                }
            }

            // The Input System turns all actions off when you stop playing, so we turn it on again.
            if (!action.enabled)
            {
                action.Enable();
            }
            return action;
        }

        // Start with fresh actions every time the game starts,
        // also when Unity doesn't reload scripts on Play (Enter Play Mode Settings).
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetActions()
        {
            interact?.Dispose();
            toggleInventory?.Dispose();
            inventoryKeyI?.Dispose();
            inventoryKeyI = null;
            advanceText?.Dispose();
            interact = null;
            toggleInventory = null;
            advanceText = null;
        }
    }
}
