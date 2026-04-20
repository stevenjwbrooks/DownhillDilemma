using System;
using UnityEngine;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Persistent singleton stub for in-app purchases. Wire real Unity IAP by replacing stub bodies only.
    /// </summary>
    public class IAPManager : MonoBehaviour
    {
        public static IAPManager Instance { get; private set; }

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
        /// Stubs a purchase for ad removal. In Editor, immediately succeeds and persists via SaveManager.
        /// Replace the body with real Unity Purchasing calls when the package is added.
        /// </summary>
        public void PurchaseAdRemoval(Action<bool> onResult)
        {
#if UNITY_EDITOR
            Debug.Log("[IAPManager] Editor stub — ad removal purchase successful.");
            SaveManager.Instance?.SetAdRemovalPurchased();
            onResult?.Invoke(true);
#else
            // TODO: Replace with real Unity Purchasing implementation.
            Debug.Log("[IAPManager] IAP not yet integrated. Simulating purchase...");
            SaveManager.Instance?.SetAdRemovalPurchased();
            onResult?.Invoke(true);
#endif
        }
    }
}
