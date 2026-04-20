using UnityEngine;
using UnityEngine.UIElements;
using DownhillDilemma.Core;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Drives the Settings panel via UI Toolkit. Reads volumes from SaveManager on enable; writes back on change.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class SettingsController : MonoBehaviour
    {
        private Slider masterSlider;
        private Slider musicSlider;
        private Slider sfxSlider;

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            masterSlider = root.Q<Slider>("master-slider");
            musicSlider = root.Q<Slider>("music-slider");
            sfxSlider = root.Q<Slider>("sfx-slider");

            if (SaveManager.Instance != null)
            {
                masterSlider.SetValueWithoutNotify(SaveManager.Instance.GetVolume("master"));
                musicSlider.SetValueWithoutNotify(SaveManager.Instance.GetVolume("music"));
                sfxSlider.SetValueWithoutNotify(SaveManager.Instance.GetVolume("sfx"));
            }

            masterSlider.RegisterValueChangedCallback(e => OnMasterVolumeChanged(e.newValue));
            musicSlider.RegisterValueChangedCallback(e => OnMusicVolumeChanged(e.newValue));
            sfxSlider.RegisterValueChangedCallback(e => OnSFXVolumeChanged(e.newValue));

            root.Q<Button>("back-button").clicked += OnBackPressed;
        }

        /// <summary>Called when the master volume slider changes.</summary>
        public void OnMasterVolumeChanged(float value)
        {
            AudioManager.Instance?.SetMasterVolume(value);
        }

        /// <summary>Called when the music volume slider changes.</summary>
        public void OnMusicVolumeChanged(float value)
        {
            AudioManager.Instance?.SetMusicVolume(value);
        }

        /// <summary>Called when the SFX volume slider changes.</summary>
        public void OnSFXVolumeChanged(float value)
        {
            AudioManager.Instance?.SetSFXVolume(value);
        }

        /// <summary>Called when the Back button is pressed.</summary>
        public void OnBackPressed()
        {
            SceneFlowManager.Instance.LoadMainMenu();
        }
    }
}
