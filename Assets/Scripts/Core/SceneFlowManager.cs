using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Manages all scene transitions. Provides async loading with optional callback.
    /// </summary>
    public class SceneFlowManager : Singleton<SceneFlowManager>
    {
        public static class Scenes
        {
            public const string Boot = "Boot";
            public const string Intro = "Intro";
            public const string MainMenu = "MainMenu";
            public const string Settings = "Settings";
            public const string Store = "Store";
            public const string ModeSelection = "ModeSelection";
            public const string GameScene = "GameScene";
        }

        public void LoadScene(string sceneName, Action onComplete = null)
        {
            StartCoroutine(LoadSceneAsync(sceneName, onComplete));
        }

        private IEnumerator LoadSceneAsync(string sceneName, Action onComplete)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            while (!op.isDone)
                yield return null;
            onComplete?.Invoke();
        }
    }
}

