using UnityEngine;
using System;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Stub IAP manager. Replace with Unity IAP integration later.
    /// </summary>
    public class IAPManager : Singleton<IAPManager>
    {
        public const string ProductRemoveAds = "com.downhilldilemma.removeads";

        /// <summary>
        /// Initiates purchase of ad removal. Stub: immediately succeeds.
        /// </summary>
        public void PurchaseRemoveAds(Action onSuccess = null, Action onFail = null)
        {
            Debug.Log("[IAPManager] STUB: Purchasing Remove Ads...");

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SetAdFree(true);
            }

            Debug.Log("[IAPManager] STUB: Purchase successful.");
            onSuccess?.Invoke();
        }

        /// <summary>
        /// Initiates a cosmetic purchase. Stub: immediately succeeds.
        /// </summary>
        public void PurchaseCosmetic(string cosmeticId, Action onSuccess = null, Action onFail = null)
        {
            Debug.Log($"[IAPManager] STUB: Purchasing cosmetic '{cosmeticId}'...");

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.UnlockCosmetic(cosmeticId);
            }

            Debug.Log($"[IAPManager] STUB: Cosmetic '{cosmeticId}' purchased.");
            onSuccess?.Invoke();
        }

        /// <summary>
        /// Restores previous purchases. Stub: checks PlayerPrefs.
        /// </summary>
        public void RestorePurchases()
        {
            Debug.Log("[IAPManager] STUB: Restoring purchases...");
        }
    }
}

