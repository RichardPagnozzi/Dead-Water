using System;
using System.IO;
using DeadWater.Application.Persistence;
using UnityEngine;

namespace DeadWater.Application.Audio
{
    public sealed class AudioService : IDisposable
    {
        private readonly AudioSource _music;
        private readonly AudioSource _effects;
        private ISaveService _saves;

        // Keep both playback channels on the persistent application object.
        public AudioService(GameObject host)
        {
            _music = host.AddComponent<AudioSource>();
            _music.playOnAwake = false;
            _music.loop = true;
            _effects = host.AddComponent<AudioSource>();
            _effects.playOnAwake = false;
        }

        // Follow the active scene's settings, including the sandbox's isolated copy.
        public void UseSceneSettings(ISaveService saves)
        {
            if (_saves != null)
            {
                _saves.SettingsChanged -= ApplyVolumeSettings;
            }

            _saves = saves;
            try
            {
                ApplyVolumeSettings(saves.CurrentSettings);
            }
            catch (Exception error) when (error is IOException or InvalidDataException
                or UnauthorizedAccessException or NotSupportedException)
            {
                Debug.LogWarning($"Using default audio levels because settings could not be read. {error.Message}");
                ApplyVolumeSettings(new GameSettings());
            }

            _saves.SettingsChanged += ApplyVolumeSettings;
        }

        // Combine channel volume with master volume without changing Unity's global listener.
        public void ApplyVolumeSettings(GameSettings settings)
        {
            _music.volume = settings.MasterVolume * settings.MusicVolume;
            _effects.volume = settings.MasterVolume * settings.EffectsVolume;
        }

        // Continue the current track when another scene requests the same music.
        public void PlayMusic(AudioClip clip)
        {
            if (clip == null)
            {
                throw new ArgumentNullException(nameof(clip));
            }

            if (_music.clip == clip && _music.isPlaying)
            {
                return;
            }

            _music.clip = clip;
            _music.Play();
        }

        // Stop the music without cutting off active effects.
        public void StopMusic()
        {
            _music.Stop();
            _music.clip = null;
        }

        // Allow multiple short effects to overlap on the same 2D channel.
        public void PlayEffect(AudioClip clip)
        {
            if (clip == null)
            {
                throw new ArgumentNullException(nameof(clip));
            }

            _effects.PlayOneShot(clip);
        }

        // Release the settings subscription when the application root shuts down.
        public void Dispose()
        {
            if (_saves != null)
            {
                _saves.SettingsChanged -= ApplyVolumeSettings;
            }
        }
    }
}
