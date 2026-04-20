using UnityEngine;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Generic MonoBehaviour singleton that persists across scenes.
    /// </summary>
    public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        public static T Instance { get; private set; }

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = (T)(MonoBehaviour)this;
            DontDestroyOnLoad(gameObject);
            OnInitialized();
        }

        /// <summary>Called once when this singleton is first created.</summary>
        protected virtual void OnInitialized() { }
    }
}

