using UnityEngine;
using UnityEngine.UI;
using DownhillDilemma.Core;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Store UI with cosmetic purchases and ad removal.
    /// </summary>
    public class StoreUI : MonoBehaviour
    {
        [SerializeField] private Button removeAdsButton;
        [SerializeField] private Button backButton;

        [Header("Cosmetic Buttons (placeholder)")]
        [SerializeField] private Button cosmeticButton1;
        [SerializeField] private Button cosmeticButton2;
        [SerializeField] private Button cosmeticButton3;

        private void Start()
        {
            removeAdsButton?.onClick.AddListener(OnRemoveAds);
            backButton?.onClick.AddListener(OnBack);

            cosmeticButton1?.onClick.AddListener(() => OnBuyCosmetic("skin_red"));
            cosmeticButton2?.onClick.AddListener(() => OnBuyCosmetic("skin_blue"));
            cosmeticButton3?.onClick.AddListener(() => OnBuyCosmetic("trail_gold"));

            UpdateRemoveAdsButton();
        }

        private void OnRemoveAds()
        {
            IAPManager.Instance.PurchaseRemoveAds(
                onSuccess: () =>
                {
                    Debug.Log("[StoreUI] Ads removed!");
                    UpdateRemoveAdsButton();
                },
                onFail: () =>
                {
                    Debug.Log("[StoreUI] Purchase failed.");
                }
            );
        }

        private void OnBuyCosmetic(string cosmeticId)
        {
            IAPManager.Instance.PurchaseCosmetic(cosmeticId,
                onSuccess: () => Debug.Log($"[StoreUI] Purchased {cosmeticId}!"),
                onFail: () => Debug.Log($"[StoreUI] Failed to purchase {cosmeticId}.")
            );
        }

        private void UpdateRemoveAdsButton()
        {
            if (removeAdsButton != null && SaveManager.Instance.IsAdFree())
            {
                removeAdsButton.interactable = false;
                var text = removeAdsButton.GetComponentInChildren<TMPro.TMP_Text>();
                if (text != null) text.text = "Ads Removed ✓";
            }
        }

        private void OnBack()
        {
            SceneFlowManager.Instance.LoadScene(SceneFlowManager.Scenes.MainMenu);
        }
    }
}

