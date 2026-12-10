using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// The 'E' icon above an object the player can interact with.
    /// It fills up while the player holds E. Used by the PlayerInteractor.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class ProximityIcon : MonoBehaviour
    {
        private static readonly int ProgressProperty = Shader.PropertyToID("_Progress");

        private SpriteRenderer spriteRenderer;
        private MaterialPropertyBlock propertyBlock;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            propertyBlock = new MaterialPropertyBlock();
        }

        /// <summary>Sets how full the icon is, from 0 (empty) to 1 (full).</summary>
        public void SetProgress(float progress)
        {
            spriteRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetFloat(ProgressProperty, Mathf.Clamp01(progress) * 100f);
            spriteRenderer.SetPropertyBlock(propertyBlock);
        }

        private void LateUpdate()
        {
            // Always face the camera.
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                transform.rotation = mainCamera.transform.rotation;
            }
        }
    }
}
