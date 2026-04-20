using UnityEngine;
using System;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Stub ad manager. Replace with real ad SDK integration later.
    /// </summary>
    public class AdManager : Singleton<AdManager>
    {
        /// <summary>
        /// Shows an interstitial ad. Calls onComplete immediately if ad-free or in stub mode.
        /// </summary>
        public void ShowInterstitial(Action onComplete = null)
        {
            if (SaveManager.Instance != null && SaveManager.Instance.IsAdFree())
            {
                Debug.Log("[AdManager] Ad-free — skipping interstitial.");
                onComplete?.Invoke();
                return;
            }

            Debug.Log("[AdManager] STUB: Showing interstitial ad...");
            // In a real implementation, show the ad and invoke onComplete when it closes.
            onComplete?.Invoke();
        }

        /// <summary>
        /// Shows a rewarded ad. Calls onRewarded if the user watches the full ad.
        /// </summary>
        public void ShowRewarded(Action onRewarded, Action onSkipped = null)
        {
            if (SaveManager.Instance != null && SaveManager.Instance.IsAdFree())
            {
                Debug.Log("[AdManager] Ad-free — granting reward directly.");
                onRewarded?.Invoke();
                return;
            }

            Debug.Log("[AdManager] STUB: Showing rewarded ad...");
            onRewarded?.Invoke();
        }
    }
}

