using UnityEngine;
using UnityEngine.UIElements;
using DownhillDilemma.Core;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Drives the Main Menu scene via UI Toolkit. Wires Play, Settings, Store, and Quit buttons.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class MainMenuController : MonoBehaviour
    {
        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            root.Q<Button>("play-button").clicked += OnPlayPressed;
            root.Q<Button>("settings-button").clicked += OnSettingsPressed;
            root.Q<Button>("store-button").clicked += OnStorePressed;
            root.Q<Button>("quit-button").clicked += OnQuitPressed;
        }

        /// <summary>Navigates to the Mode Selection scene.</summary>
        public void OnPlayPressed()
        {
            SceneFlowManager.Instance.LoadModeSelection();
        }

        /// <summary>Navigates to the Settings scene.</summary>
        public void OnSettingsPressed()
        {
            SceneFlowManager.Instance.LoadScene("Settings");
        }

        /// <summary>Navigates to the Store scene.</summary>
        public void OnStorePressed()
        {
            SceneFlowManager.Instance.LoadScene("Store");
        }

        /// <summary>Quits the application (or stops play mode in the Editor).</summary>
        public void OnQuitPressed()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
