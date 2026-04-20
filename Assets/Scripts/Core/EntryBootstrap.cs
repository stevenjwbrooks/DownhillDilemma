using UnityEngine;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Placed in the Entry scene. Triggers the transition to Intro in Start(),
    /// after all DontDestroyOnLoad singletons have completed their Awake calls.
    /// </summary>
    public class EntryBootstrap : MonoBehaviour
    {
        private void Start()
        {
            SceneFlowManager.Instance.LoadIntro();
        }
    }
}
