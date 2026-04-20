using UnityEngine;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Attached to a GameObject in the Boot scene.
    /// Creates all singleton services then transitions to Intro.
    /// </summary>
    public class Bootstrapper : MonoBehaviour
    {
        private void Awake()
        {
            EnsureSingleton<SceneFlowManager>("SceneFlowManager");
            EnsureSingleton<AudioManager>("AudioManager");
            EnsureSingleton<SaveManager>("SaveManager");
            EnsureSingleton<AdManager>("AdManager");
            EnsureSingleton<IAPManager>("IAPManager");
            EnsureSingleton<GameManager>("GameManager");
        }

        private void Start()
        {
            SceneFlowManager.Instance.LoadScene(SceneFlowManager.Scenes.Intro);
        }

        private void EnsureSingleton<T>(string objectName) where T : MonoBehaviour
        {
            if (FindAnyObjectByType<T>() == null)
            {
                var go = new GameObject(objectName);
                go.AddComponent<T>();
            }
        }
    }
}

