using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// Builds up tension in a stealth level with sound:
    /// - Music: a loop that plays the whole time.
    /// - Heartbeat: gets louder and faster when a guard is close, and when a guard is about to spot you.
    /// - Caught: a short sound when a guard catches the player.
    /// Put it on any object in the scene (for example the Framework). Every slot is optional.
    /// </summary>
    public class TensionAudio : MonoBehaviour
    {
        [Header("Music")]
        public AudioClip music;
        [Range(0f, 1f)] public float musicVolume = 0.5f;

        [Header("Heartbeat")]
        public AudioClip heartbeat;
        [Range(0f, 1f)] public float heartbeatVolume = 0.9f;
        [Tooltip("A guard closer than this starts the heartbeat.")]
        public float dangerDistance = 9f;
        [Tooltip("Heartbeat speed when you are almost spotted (1 = normal speed).")]
        public float maxHeartbeatSpeed = 1.6f;

        [Header("Caught")]
        public AudioClip caught;
        [Range(0f, 1f)] public float caughtVolume = 1f;

        /// <summary>0 = calm, 1 = a guard is about to spot you or right next to you.</summary>
        public float Tension { get; private set; }

        private AudioSource musicSource;
        private AudioSource heartbeatSource;
        private AudioSource caughtSource;
        private GuardAI[] guards = new GuardAI[0];

        private void Start()
        {
            musicSource = MakeSource(music, true);
            heartbeatSource = MakeSource(heartbeat, true);
            caughtSource = MakeSource(null, false);
            if (musicSource.clip) { musicSource.volume = musicVolume; musicSource.Play(); }
            if (heartbeatSource.clip) { heartbeatSource.volume = 0f; heartbeatSource.Play(); }

            guards = FindObjectsByType<GuardAI>();
            foreach (GuardAI guard in guards)
            {
                guard.onCaughtPlayer.AddListener(OnCaught);
            }
        }

        private void OnDestroy()
        {
            foreach (GuardAI guard in guards)
            {
                if (guard) guard.onCaughtPlayer.RemoveListener(OnCaught);
            }
        }

        private void Update()
        {
            float tension = 0f;
            Player player = Player.Instance;
            if (player != null)
            {
                foreach (GuardAI guard in GuardAI.All)
                {
                    if (!guard || guard.IsDead) continue;
                    float distance = Vector3.Distance(guard.transform.position, player.transform.position);
                    float closeness = 1f - Mathf.Clamp01(distance / Mathf.Max(0.1f, dangerDistance));
                    tension = Mathf.Max(tension, closeness * 0.7f, guard.Awareness);
                    if (guard.CurrentState == GuardAI.State.Chase) tension = 1f;
                }
            }
            Tension = Mathf.MoveTowards(Tension, tension, Time.deltaTime * 1.5f);

            if (heartbeatSource.clip)
            {
                heartbeatSource.volume = heartbeatVolume * Tension;
                heartbeatSource.pitch = Mathf.Lerp(1f, maxHeartbeatSpeed, Tension);
            }
            if (musicSource.clip)
            {
                // The music steps back a little when the heartbeat takes over.
                musicSource.volume = musicVolume * Mathf.Lerp(1f, 0.6f, Tension);
            }
        }

        private void OnCaught()
        {
            if (caught) caughtSource.PlayOneShot(caught, caughtVolume);
        }

        private AudioSource MakeSource(AudioClip clip, bool loop)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = loop;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }
    }
}
