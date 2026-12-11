using System.Collections;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Flashes the object's renderers when it takes damage, and can show a warning colour before an
    /// enemy attack (MeleeEnemy calls Telegraph automatically). Works in Built-in and URP.
    /// Put it next to a Health component.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class DamageFlash : MonoBehaviour
    {
        public Color hitColor = Color.white;
        public float hitFlashTime = 0.1f;
        public Color telegraphColor = new Color(1f, 0.15f, 0.1f);
        [Tooltip("Leave empty to use all renderers in children.")]
        public Renderer[] renderers;

        static readonly int ColorId = Shader.PropertyToID("_Color");          // Built-in
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");  // URP / HDRP

        MaterialPropertyBlock block;
        Coroutine routine;

        void Awake()
        {
            if (renderers == null || renderers.Length == 0)
                renderers = System.Array.FindAll(GetComponentsInChildren<Renderer>(true),
                    r => r.gameObject.name != VisionCone.ChildName && !(r is ParticleSystemRenderer));
            block = new MaterialPropertyBlock();
            var health = GetComponent<Health>();
            if (health) health.onDamaged.AddListener(() => Flash(hitColor, hitFlashTime));
        }

        public void Flash(Color color, float duration)
        {
            if (!isActiveAndEnabled) return;
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(FlashRoutine(color, duration, false));
        }

        /// <summary>Fade towards the warning colour over 'duration' (the attack windup).</summary>
        public void Telegraph(float duration)
        {
            if (!isActiveAndEnabled) return;
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(FlashRoutine(telegraphColor, duration, true));
        }

        IEnumerator FlashRoutine(Color color, float duration, bool fadeIn)
        {
            if (fadeIn)
            {
                // Remember each renderer's own colour so we can blend from it
                for (float t = 0f; t < duration; t += Time.deltaTime)
                {
                    foreach (var r in renderers)
                    {
                        if (!r) continue;
                        Color start = r.sharedMaterial && r.sharedMaterial.HasProperty(BaseColorId) ? r.sharedMaterial.GetColor(BaseColorId)
                                    : r.sharedMaterial && r.sharedMaterial.HasProperty(ColorId) ? r.sharedMaterial.GetColor(ColorId) : Color.white;
                        Apply(r, Color.Lerp(start, color, t / duration));
                    }
                    yield return null;
                }
            }
            else
            {
                foreach (var r in renderers) if (r) Apply(r, color);
                yield return new WaitForSeconds(duration);
            }

            foreach (var r in renderers)
            {
                if (!r) continue;
                block.Clear();
                r.SetPropertyBlock(block);
            }
            routine = null;
        }

        void Apply(Renderer r, Color c)
        {
            r.GetPropertyBlock(block);
            block.SetColor(ColorId, c);
            block.SetColor(BaseColorId, c);
            r.SetPropertyBlock(block);
        }
    }
}
