using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DownhillDilemma.Data;
using DownhillDilemma.Gameplay;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// UI panel for choosing an upgrade when UpgradeOfferManager presents options.
    /// </summary>
    public class UpgradeOfferUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject panel;
        [SerializeField] private Transform choiceContainer;
        [SerializeField] private GameObject choiceButtonPrefab; // needs TMP_Text child + Button

        private void Start()
        {
            if (panel != null) panel.SetActive(false);

            if (UpgradeOfferManager.Instance != null)
            {
                UpgradeOfferManager.Instance.OnOfferPresented += ShowOffer;
                UpgradeOfferManager.Instance.OnOfferDismissed += HideOffer;
            }
        }

        private void ShowOffer(List<AttachmentDefinition> choices)
        {
            // Clear old
            foreach (Transform child in choiceContainer)
                Destroy(child.gameObject);

            foreach (var def in choices)
            {
                GameObject btn;
                if (choiceButtonPrefab != null)
                {
                    btn = Instantiate(choiceButtonPrefab, choiceContainer);
                }
                else
                {
                    btn = new GameObject(def.displayName, typeof(RectTransform), typeof(Button), typeof(Image));
                    btn.transform.SetParent(choiceContainer, false);
                    var txt = new GameObject("Text", typeof(RectTransform), typeof(TMP_Text));
                    txt.transform.SetParent(btn.transform, false);
                }

                var text = btn.GetComponentInChildren<TMP_Text>();
                if (text != null)
                    text.text = $"{def.displayName}\n<size=70%>{def.description}";

                var captured = def;
                btn.GetComponent<Button>().onClick.AddListener(() =>
                {
                    UpgradeOfferManager.Instance.SelectUpgrade(captured);
                });
            }

            if (panel != null) panel.SetActive(true);
        }

        private void HideOffer()
        {
            if (panel != null) panel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (UpgradeOfferManager.Instance != null)
            {
                UpgradeOfferManager.Instance.OnOfferPresented -= ShowOffer;
                UpgradeOfferManager.Instance.OnOfferDismissed -= HideOffer;
            }
        }
    }
}

