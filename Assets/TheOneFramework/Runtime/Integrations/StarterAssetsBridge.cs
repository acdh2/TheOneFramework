// This file is only used when Unity's Starter Assets are in the project.
// The framework turns THEONEFRAMEWORK_STARTERASSETS on automatically when it finds them.
#if THEONEFRAMEWORK_STARTERASSETS
using StarterAssets;
using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Connects the framework to the Starter Assets ThirdPersonController, without changing it.
    /// Added to the player automatically.
    /// - While the player is frozen, the movement input is set to zero, so the character stops walking.
    /// - With "Hold Right Mouse Button" (see settings), the camera only turns while the right mouse button is held.
    /// </summary>
    [DefaultExecutionOrder(-100)] // Run before the ThirdPersonController reads the input.
    public class StarterAssetsBridge : MonoBehaviour, IPlayerControlsBridge
    {
        private StarterAssetsInputs input;
        private Player player;

        private void Awake()
        {
            input = GetComponent<StarterAssetsInputs>();
            player = GetComponent<Player>();
        }

        private void Update()
        {
            bool holdToLook = FrameworkSettings.Instance.mouseLook == MouseLookMode.HoldRightMouseButton;

            // The Player script decides whether the cursor is locked, not the Starter Assets.
            input.cursorLocked = !holdToLook;

            if (!player.ControlsEnabled)
            {
                input.MoveInput(Vector2.zero);
                input.LookInput(Vector2.zero);
                input.JumpInput(false);
                input.SprintInput(false);
                return;
            }

            if (holdToLook && !FrameworkInput.IsLookButtonHeld)
            {
                input.LookInput(Vector2.zero);
            }
        }
    }
}
#endif
