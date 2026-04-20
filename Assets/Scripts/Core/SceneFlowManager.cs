using UnityEngine;
using UnityEngine.SceneManagement;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Persistent singleton that manages all scene transitions and stores the selected seed for GameScene.
    /// </summary>
    public class SceneFlowManager : MonoBehaviour
    {
        private const string SceneEntry = "Entry";
        private const string SceneIntro = "Intro";
        private const string SceneMainMenu = "MainMenu";
        private const string SceneModeSelection = "ModeSelection";
        private const string SceneGame = "GameScene";

        public static SceneFlowManager Instance { get; private set; }

        /// <summary>The seed to use when loading GameScene. Null means Free Ski (random seed).</summary>
        public int? SelectedSeed { get; private set; }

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

        /// <summary>Loads the Intro scene.</summary>
        public void LoadIntro()
        {
            SceneManager.LoadScene(SceneIntro, LoadSceneMode.Single);
        }

        /// <summary>Loads the MainMenu scene.</summary>
        public void LoadMainMenu()
        {
            SceneManager.LoadScene(SceneMainMenu, LoadSceneMode.Single);
        }

        /// <summary>Loads the ModeSelection scene.</summary>
        public void LoadModeSelection()
        {
            SceneManager.LoadScene(SceneModeSelection, LoadSceneMode.Single);
        }

        /// <summary>Stores the seed and loads GameScene. Pass null for Free Ski (random seed).</summary>
        public void LoadGame(int? seed)
        {
            SelectedSeed = seed;
            SceneManager.LoadScene(SceneGame, LoadSceneMode.Single);
        }

        /// <summary>Loads a scene by name.</summary>
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
    }
}
