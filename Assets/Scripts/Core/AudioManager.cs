using UnityEngine;
using UnityEngine.Audio;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Persistent singleton that manages master, music, and SFX audio volumes and playback.
    /// Reads saved volumes from SaveManager on Awake.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private const string ParamMaster = "MasterVolume";
        private const string ParamMusic = "MusicVolume";
        private const string ParamSFX = "SFXVolume";
        private const float MinDB = -80f;

        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (SaveManager.Instance != null)
            {
                ApplyVolume(ParamMaster, SaveManager.Instance.GetVolume("master"));
                ApplyVolume(ParamMusic, SaveManager.Instance.GetVolume("music"));
                ApplyVolume(ParamSFX, SaveManager.Instance.GetVolume("sfx"));
            }
        }

        /// <summary>Sets the master volume. Value is 0–1.</summary>
        public void SetMasterVolume(float value)
        {
            ApplyVolume(ParamMaster, value);
            SaveManager.Instance?.SetVolume("master", value);
        }

        /// <summary>Sets the music volume. Value is 0–1.</summary>
        public void SetMusicVolume(float value)
        {
            ApplyVolume(ParamMusic, value);
            SaveManager.Instance?.SetVolume("music", value);
        }

        /// <summary>Sets the SFX volume. Value is 0–1.</summary>
        public void SetSFXVolume(float value)
        {
            ApplyVolume(ParamSFX, value);
            SaveManager.Instance?.SetVolume("sfx", value);
        }

        /// <summary>Plays a one-shot SFX clip.</summary>
        public void PlaySFX(AudioClip clip)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip);
        }

        /// <summary>Plays a music clip, optionally looping.</summary>
        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (musicSource == null) return;
            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.Play();
        }

        private void ApplyVolume(string parameter, float value)
        {
            if (audioMixer == null) return;
            float db = value <= 0f ? MinDB : Mathf.Max(MinDB, Mathf.Log10(value) * 20f);
            audioMixer.SetFloat(parameter, db);
        }
    }
}
