using UnityEngine;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Manages music and SFX playback. Persists volume settings to PlayerPrefs.
    /// </summary>
    public class AudioManager : Singleton<AudioManager>
    {
        private const string MusicVolumeKey = "MusicVolume";
        private const string SFXVolumeKey = "SFXVolume";
        private const string MasterVolumeKey = "MasterVolume";

        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        public float MasterVolume { get; private set; } = 1f;
        public float MusicVolume { get; private set; } = 1f;
        public float SFXVolume { get; private set; } = 1f;

        protected override void OnInitialized()
        {
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }

            MasterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
            MusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
            SFXVolume = PlayerPrefs.GetFloat(SFXVolumeKey, 1f);
            ApplyVolumes();
        }

        public void SetMasterVolume(float value)
        {
            MasterVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MasterVolumeKey, MasterVolume);
            ApplyVolumes();
        }

        public void SetMusicVolume(float value)
        {
            MusicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
            ApplyVolumes();
        }

        public void SetSFXVolume(float value)
        {
            SFXVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(SFXVolumeKey, SFXVolume);
            ApplyVolumes();
        }

        public void PlaySFX(AudioClip clip)
        {
            if (clip != null)
                sfxSource.PlayOneShot(clip, SFXVolume * MasterVolume);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (musicSource.clip == clip && musicSource.isPlaying) return;
            musicSource.clip = clip;
            musicSource.Play();
        }

        public void StopMusic() => musicSource.Stop();

        private void ApplyVolumes()
        {
            musicSource.volume = MusicVolume * MasterVolume;
            sfxSource.volume = SFXVolume * MasterVolume;
        }
    }
}

