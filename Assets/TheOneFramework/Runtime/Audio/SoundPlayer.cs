using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Plays sounds with Unity audio or with FMOD, depending on the Audio Mode in the settings.
    /// FMOD is optional: everything works without it.
    /// </summary>
    public static class SoundPlayer
    {
        /// <summary>True when FMOD for Unity is installed in this project.</summary>
        public static bool IsFmodInstalled
        {
            get
            {
#if FMOD_INSTALLED
                return true;
#else
                return false;
#endif
            }
        }

        /// <summary>Plays a Unity AudioClip.</summary>
        public static void Play(AudioClip clip, Vector3 position, float volume = 1f)
        {
            if (FrameworkSettings.Instance.audioMode == AudioMode.FMOD)
            {
                Debug.LogWarning("The Audio Mode is set to FMOD, but this sound only has a Unity AudioClip. Playing the AudioClip instead.");
            }
            PlayClip(clip, position, volume);
        }

#if FMOD_INSTALLED
        /// <summary>Plays an FMOD event or a Unity AudioClip, depending on the Audio Mode.</summary>
        public static void Play(AudioClip clip, FMODUnity.EventReference fmodEvent, Vector3 position, float volume = 1f)
        {
            bool hasFmodEvent = !fmodEvent.IsNull;

            bool useFmod;
            switch (FrameworkSettings.Instance.audioMode)
            {
                case AudioMode.UnityAudio:
                    useFmod = false;
                    break;
                case AudioMode.FMOD:
                    useFmod = true;
                    break;
                default:
                    useFmod = hasFmodEvent;
                    break;
            }

            if (useFmod && hasFmodEvent)
            {
                FMODUnity.RuntimeManager.PlayOneShot(fmodEvent, position);
            }
            else if (useFmod)
            {
                Debug.LogWarning("The Audio Mode is set to FMOD, but no FMOD event is set. Playing the AudioClip instead.");
                PlayClip(clip, position, volume);
            }
            else
            {
                PlayClip(clip, position, volume);
            }
        }
#endif

        private static void PlayClip(AudioClip clip, Vector3 position, float volume)
        {
            if (clip == null)
            {
                Debug.LogWarning("There is no AudioClip to play.");
                return;
            }

            // Create a temporary object that plays the sound and removes itself when the sound is done.
            GameObject soundObject = new GameObject("Sound: " + clip.name);
            soundObject.transform.position = position;

            AudioSource audioSource = soundObject.AddComponent<AudioSource>();
            audioSource.clip = clip;
            audioSource.volume = volume;
            audioSource.Play();

            Object.Destroy(soundObject, clip.length);
        }
    }
}
