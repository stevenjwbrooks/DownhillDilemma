using UnityEngine;
using UnityEngine.UI;
using DownhillDilemma.Core;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Settings UI with volume sliders. Reads/writes via AudioManager.
    /// </summary>
    public class SettingsUI : MonoBehaviour
    {
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Button backButton;

        private void Start()
        {
            var audio = AudioManager.Instance;

            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.value = audio.MasterVolume;
                masterVolumeSlider.onValueChanged.AddListener(audio.SetMasterVolume);
            }

            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.value = audio.MusicVolume;
                musicVolumeSlider.onValueChanged.AddListener(audio.SetMusicVolume);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.value = audio.SFXVolume;
                sfxVolumeSlider.onValueChanged.AddListener(audio.SetSFXVolume);
            }

            backButton?.onClick.AddListener(OnBack);
        }

        private void OnBack()
        {
            PlayerPrefs.Save();
            SceneFlowManager.Instance.LoadScene(SceneFlowManager.Scenes.MainMenu);
        }
    }
}

