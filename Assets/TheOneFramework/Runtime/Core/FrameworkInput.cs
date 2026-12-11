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
        private static InputAction advanceText;

        /// <summary>Hold to interact with objects (E).</summary>
        public static InputAction Interact
        {
            get { return GetOrCreate(ref interact, "Interact", "<Keyboard>/e", "<Gamepad>/buttonWest"); }
        }

        /// <summary>Show or hide the inventory (Tab or I).</summary>
        public static InputAction ToggleInventory
        {
            get { return GetOrCreate(ref toggleInventory, "Inventory", "<Keyboard>/tab", "<Keyboard>/i", "<Gamepad>/buttonNorth"); }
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
            advanceText?.Dispose();
            interact = null;
            toggleInventory = null;
            advanceText = null;
        }
    }
}
