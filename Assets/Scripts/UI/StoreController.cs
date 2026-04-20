using UnityEngine;
using UnityEngine.UIElements;
using DownhillDilemma.Core;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Drives the Store scene via UI Toolkit. Manages the Cosmetics and Remove Ads tabs.
    /// Cosmetic selections are persisted via SaveManager; Remove Ads triggers IAPManager.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class StoreController : MonoBehaviour
    {
        private const string PrefixCosmeticSelection = "cosmetic_";

        private VisualElement cosmeticsPanel;
        private VisualElement removeAdsPanel;
        private Button tabCosmeticsButton;
        private Button tabRemoveAdsButton;

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            cosmeticsPanel = root.Q<VisualElement>("cosmetics-panel");
            removeAdsPanel = root.Q<VisualElement>("remove-ads-panel");
            tabCosmeticsButton = root.Q<Button>("tab-cosmetics-button");
            tabRemoveAdsButton = root.Q<Button>("tab-remove-ads-button");

            tabCosmeticsButton.clicked += OnTabCosmetics;
            tabRemoveAdsButton.clicked += OnTabRemoveAds;
            root.Q<Button>("remove-ads-button").clicked += OnRemoveAdsPressed;
            root.Q<Button>("back-button").clicked += OnBackPressed;

            ShowCosmeticsTab();
        }

        /// <summary>Switches to the Cosmetics tab.</summary>
        public void OnTabCosmetics()
        {
            ShowCosmeticsTab();
        }

        /// <summary>Switches to the Remove Ads tab.</summary>
        public void OnTabRemoveAds()
        {
            cosmeticsPanel?.AddToClassList("hidden");
            removeAdsPanel?.RemoveFromClassList("hidden");

            tabCosmeticsButton?.RemoveFromClassList("tab-active");
            tabRemoveAdsButton?.AddToClassList("tab-active");
        }

        /// <summary>Triggers the IAP flow to remove ads.</summary>
        public void OnRemoveAdsPressed()
        {
            IAPManager.Instance?.PurchaseAdRemoval(success =>
            {
                if (success)
                    Debug.Log("[StoreController] Ad removal purchased successfully.");
                else
                    Debug.Log("[StoreController] Ad removal purchase failed.");
            });
        }

        /// <summary>Persists the selected cosmetic skin ID via PlayerPrefs.</summary>
        public void OnCosmeticSelected(string skinId)
        {
            PlayerPrefs.SetString(PrefixCosmeticSelection + skinId, skinId);
            PlayerPrefs.Save();
            Debug.Log($"[StoreController] Cosmetic selected: {skinId}");
        }

        /// <summary>Returns to the Main Menu.</summary>
        public void OnBackPressed()
        {
            SceneFlowManager.Instance.LoadMainMenu();
        }

        private void ShowCosmeticsTab()
        {
            cosmeticsPanel?.RemoveFromClassList("hidden");
            removeAdsPanel?.AddToClassList("hidden");

            tabCosmeticsButton?.AddToClassList("tab-active");
            tabRemoveAdsButton?.RemoveFromClassList("tab-active");
        }
    }
}
