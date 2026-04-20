using UnityEngine;
using UnityEngine.UI;
using DownhillDilemma.Core;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Main Menu UI. Wire buttons in the Inspector.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button storeButton;
        [SerializeField] private Button quitButton;

        private void Start()
        {
            playButton?.onClick.AddListener(OnPlay);
            settingsButton?.onClick.AddListener(OnSettings);
            storeButton?.onClick.AddListener(OnStore);
            quitButton?.onClick.AddListener(OnQuit);
        }

        private void OnPlay()
        {
            SceneFlowManager.Instance.LoadScene(SceneFlowManager.Scenes.ModeSelection);
        }

        private void OnSettings()
        {
            SceneFlowManager.Instance.LoadScene(SceneFlowManager.Scenes.Settings);
        }

        private void OnStore()
        {
            SceneFlowManager.Instance.LoadScene(SceneFlowManager.Scenes.Store);
        }

        private void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}

