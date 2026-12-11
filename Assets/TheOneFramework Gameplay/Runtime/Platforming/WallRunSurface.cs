using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Marks a wall the player can run along (see WallRun). Put it on a wall with a collider.
    /// The wall gets a blue colour, so players can see where they can wall run.
    /// Turn the component off to make the wall a normal wall again.
    /// </summary>
    [DisallowMultipleComponent]
    public class WallRunSurface : MonoBehaviour
    {
        [Tooltip("Colour the wall gets, so players can see it. Untick Show Color to keep your own material.")]
        public Color color = new Color(0.25f, 0.6f, 1f);
        public bool showColor = true;

        private Renderer[] renderers;
        private MaterialPropertyBlock block;

        private void OnEnable()
        {
            if (!showColor) return;
            renderers = GetComponentsInChildren<Renderer>();
            block = new MaterialPropertyBlock();
            foreach (Renderer r in renderers)
            {
                r.GetPropertyBlock(block);
                block.SetColor("_BaseColor", color);
                block.SetColor("_Color", color);
                r.SetPropertyBlock(block);
            }
        }

        private void OnDisable()
        {
            if (renderers == null) return;
            foreach (Renderer r in renderers)
            {
                if (r) r.SetPropertyBlock(null);
            }
        }
    }
}
