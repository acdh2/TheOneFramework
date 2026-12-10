using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Plays a sound. Set a Unity AudioClip, an FMOD event, or both.
    /// Which one is used depends on the Audio Mode in the framework settings.
    /// </summary>
    public class PlaySound : PlayerActivatable
    {
        [Tooltip("The sound to play with Unity audio.")]
        public AudioClip audioClip;

        [Range(0f, 1f)]
        public float volume = 1f;

#if FMOD_INSTALLED
        [Tooltip("The FMOD event to play when FMOD is used.")]
        public FMODUnity.EventReference fmodEvent;
#endif

        protected override void OnActivate()
        {
#if FMOD_INSTALLED
            SoundPlayer.Play(audioClip, fmodEvent, transform.position, volume);
#else
            SoundPlayer.Play(audioClip, transform.position, volume);
#endif
        }
    }
}
