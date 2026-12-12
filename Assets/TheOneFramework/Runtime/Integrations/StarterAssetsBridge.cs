// This file is only used when Unity's Starter Assets are in the project.
// The framework turns THEONEFRAMEWORK_STARTERASSETS on automatically when it finds them.
#if THEONEFRAMEWORK_STARTERASSETS
using StarterAssets;
using Unity.Cinemachine;
using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Connects the framework to the Starter Assets ThirdPersonController, without changing it.
    /// Added to the player automatically.
    /// - While the player is frozen, the movement input is set to zero, so the character stops walking.
    /// - With "Hold Right Mouse Button" (see settings), the camera only turns while the right mouse button is held.
    /// - With "Two Fingers Or Scroll Wheel", two fingers on the trackpad (or the scroll wheel) turn the camera,
    ///   and I and O zoom in and out. The right mouse button still works too.
    /// </summary>
    [DefaultExecutionOrder(-100)] // Run before the ThirdPersonController reads the input.
    public class StarterAssetsBridge : MonoBehaviour, IPlayerControlsBridge
    {
        // Degrees the camera turns for one click of the scroll wheel (at Scroll Look Speed 1).
        private const float DegreesPerScroll = 4f;
        private const float ZoomSpeed = 6f;     // metres per second while I or O is held
        private const float MinDistance = 1.5f;
        private const float MaxDistance = 12f;

        private StarterAssetsInputs input;
        private Player player;
        private CinemachineThirdPersonFollow follow;

        private void Awake()
        {
            input = GetComponent<StarterAssetsInputs>();
            player = GetComponent<Player>();
        }

        private void Update()
        {
            MouseLookMode mode = FrameworkSettings.Instance.mouseLook;
            bool holdToLook = mode != MouseLookMode.AlwaysLookAround;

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

            if (mode == MouseLookMode.TwoFingersOrScrollWheel)
            {
                LookWithScroll();
                ZoomWithKeys();
            }
        }

        private void LookWithScroll()
        {
            if (FrameworkInput.IsLookButtonHeld)
            {
                return; // the right mouse button turns the camera
            }
            Vector2 scroll = FrameworkInput.ScrollThisFrame;
            if (scroll == Vector2.zero)
            {
                return;
            }
            float speed = DegreesPerScroll * FrameworkSettings.Instance.scrollLookSpeed;
            input.LookInput(new Vector2(-scroll.x, scroll.y) * speed);
        }

        private void ZoomWithKeys()
        {
            float zoom = FrameworkInput.ZoomKeys;
            if (zoom == 0f)
            {
                return;
            }
            if (follow == null)
            {
                follow = FindAnyObjectByType<CinemachineThirdPersonFollow>();
                if (follow == null)
                {
                    return;
                }
            }
            follow.CameraDistance = Mathf.Clamp(follow.CameraDistance + zoom * ZoomSpeed * Time.deltaTime, MinDistance, MaxDistance);
        }
    }
}
#endif
