using System;
using System.Collections;
using UnityEngine;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Persistent singleton stub for ads. Calls onComplete immediately if ad-removal is purchased or in Editor.
    /// Otherwise simulates a 1-second ad delay.
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        private const float SimulatedAdDuration = 1f;

        public static AdManager Instance { get; private set; }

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

        /// <summary>
        /// Shows an interstitial ad (stub). Calls onComplete when done.
        /// Skips if ad-removal is purchased or running in the Editor.
        /// </summary>
        public void ShowInterstitial(Action onComplete)
        {
#if UNITY_EDITOR
            Debug.Log("[AdManager] Editor mode — skipping interstitial ad.");
            onComplete?.Invoke();
#else
            if (SaveManager.Instance != null && SaveManager.Instance.IsAdRemovalPurchased())
            {
                onComplete?.Invoke();
                return;
            }

            StartCoroutine(SimulateAd(onComplete));
#endif
        }

        private IEnumerator SimulateAd(Action onComplete)
        {
            Debug.Log("[AdManager] Showing interstitial ad (stub)...");
            yield return new WaitForSeconds(SimulatedAdDuration);
            Debug.Log("[AdManager] Interstitial ad complete.");
            onComplete?.Invoke();
        }
    }
}
