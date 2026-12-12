using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework
{
    public enum AudioMode
    {
        [Tooltip("Use FMOD when it is installed and an FMOD event is set. Otherwise use the Unity AudioClip.")]
        Automatic,
        [Tooltip("Always use Unity's own audio (AudioClips).")]
        UnityAudio,
        [Tooltip("Always use FMOD events.")]
        FMOD
    }

    public enum MouseLookMode
    {
        [Tooltip("The mouse cursor is free. Hold the right mouse button to look around.")]
        HoldRightMouseButton,
        [Tooltip("The mouse cursor is hidden and always controls the camera.")]
        AlwaysLookAround,
        [Tooltip("The mouse cursor is free. Swipe with two fingers on the trackpad, or turn the scroll wheel, to look around. Zoom in and out with I and O. The inventory then opens with Tab only.")]
        TwoFingersOrScrollWheel
    }

    /// <summary>
    /// Settings for the whole framework. Open them via the menu TheOneFramework > Settings.
    /// The settings file is created automatically in Assets/Resources.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class FrameworkSettings : ScriptableObject
    {
        public const string ResourceName = "TheOneFrameworkSettings";

        [Header("Player")]
        [Tooltip("How the mouse controls the camera.")]
        public MouseLookMode mouseLook = MouseLookMode.HoldRightMouseButton;

        [Tooltip("Only for Two Fingers Or Scroll Wheel: how fast the camera turns.")]
        public float scrollLookSpeed = 0.05f;

        [Tooltip("How close the player must be to an object to see the 'E'.")]
        public float interactionDistance = 2.5f;

        [Tooltip("When the player falls below this height, they respawn.")]
        public float fallHeight = -10f;

        [Header("Audio")]
        public AudioMode audioMode = AudioMode.Automatic;

        [Header("Inventory")]
        [Tooltip("How many items fit in the inventory.")]
        public int inventorySlots = 5;

        [Tooltip("All InventoryItems in the project. This list is filled automatically.")]
        public List<InventoryItem> inventoryItems = new List<InventoryItem>();

        private static FrameworkSettings instance;

        public static FrameworkSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<FrameworkSettings>(ResourceName);
                }
                if (instance == null)
                {
                    // No settings file found: use the default values.
                    instance = CreateInstance<FrameworkSettings>();
                }
                return instance;
            }
        }

        public InventoryItem FindInventoryItem(string itemName)
        {
            foreach (InventoryItem item in inventoryItems)
            {
                if (item != null && item.name == itemName)
                {
                    return item;
                }
            }
            return null;
        }
    }
}
