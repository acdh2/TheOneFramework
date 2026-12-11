using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Plays footstep sounds while this character walks. The sound comes from the character (3D),
    /// so you hear a guard or a zombie coming before you see it.
    /// Put a few different steps in Clips: they are played in turn, each a little different.
    /// </summary>
    public class FootstepSounds : MonoBehaviour
    {
        public AudioClip[] clips = new AudioClip[0];
        [Range(0f, 1f)] public float volume = 0.8f;
        [Tooltip("Seconds between steps when walking at Walk Speed. Faster walking: faster steps.")]
        public float stepInterval = 0.55f;
        [Tooltip("Speed (metres per second) that goes with Step Interval.")]
        public float walkSpeed = 1.5f;
        [Tooltip("Below this speed there are no steps.")]
        public float minSpeed = 0.3f;
        [Tooltip("How far away you can hear the steps.")]
        public float hearingDistance = 18f;
        [Tooltip("Random change in pitch, so the steps don't all sound the same.")]
        [Range(0f, 0.3f)] public float pitchVariation = 0.08f;

        private AudioSource source;
        private Vector3 lastPosition;
        private float timer;
        private int next;

        private void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 1f;
            source.maxDistance = hearingDistance;
            lastPosition = transform.position;
        }

        private void Update()
        {
            Vector3 delta = transform.position - lastPosition;
            delta.y = 0f;
            lastPosition = transform.position;
            if (clips.Length == 0 || Time.deltaTime <= 0f) return;

            float speed = delta.magnitude / Time.deltaTime;
            if (speed < minSpeed) { timer = 0f; return; }

            timer -= Time.deltaTime * speed / Mathf.Max(0.01f, walkSpeed);
            if (timer > 0f) return;
            timer = stepInterval;

            AudioClip clip = clips[next % clips.Length];
            next++;
            if (clip == null) return;
            source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            source.PlayOneShot(clip, volume);
        }
    }
}
