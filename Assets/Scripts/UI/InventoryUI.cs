using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DownhillDilemma.Data;
using DownhillDilemma.Gameplay;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Inventory panel UI: shows chairlift count and attachment list.
    /// Player can select an attachment then click a target to equip it.
    /// </summary>
    public class InventoryUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject panel;
        [SerializeField] private Button toggleButton;
        [SerializeField] private Transform itemContainer;
        [SerializeField] private GameObject itemButtonPrefab;
        [SerializeField] private TMP_Text chairliftCountText;

        private AttachmentDefinition _selectedAttachment;

        private void Start()
        {
            if (panel != null) panel.SetActive(false);
            if (toggleButton != null) toggleButton.onClick.AddListener(Toggle);
            if (Inventory.Instance != null) Inventory.Instance.OnChanged += Refresh;
        }

        private void Toggle()
        {
            bool active = panel != null && !panel.activeSelf;
            if (panel != null) panel.SetActive(active);
            if (active) Refresh();
        }

        private void Refresh()
        {
            if (itemContainer == null) return;

            foreach (Transform child in itemContainer)
                Destroy(child.gameObject);

            if (chairliftCountText != null)
                chairliftCountText.text = $"Chairlifts: {Inventory.Instance.ChairliftCount}";

            foreach (var att in Inventory.Instance.Attachments)
            {
                GameObject btn;
                if (itemButtonPrefab != null)
                    btn = Instantiate(itemButtonPrefab, itemContainer);
                else
                {
                    btn = new GameObject(att.displayName, typeof(RectTransform), typeof(Button), typeof(Image));
                    btn.transform.SetParent(itemContainer, false);
                    var txt = new GameObject("Text", typeof(RectTransform), typeof(TMP_Text));
                    txt.transform.SetParent(btn.transform, false);
                }

                var text = btn.GetComponentInChildren<TMP_Text>();
                if (text != null) text.text = att.displayName;

                var captured = att;
                btn.GetComponent<Button>().onClick.AddListener(() => SelectAttachment(captured));
            }
        }

        private void SelectAttachment(AttachmentDefinition def)
        {
            _selectedAttachment = def;
            Debug.Log($"[InventoryUI] Selected {def.displayName} — click a {def.targetType} to equip.");
            // In a full implementation, enable a click-on-target mode here.
        }

        public AttachmentDefinition ConsumeSelectedAttachment()
        {
            var sel = _selectedAttachment;
            _selectedAttachment = null;
            return sel;
        }

        private void OnDestroy()
        {
            if (Inventory.Instance != null) Inventory.Instance.OnChanged -= Refresh;
        }
    }
}

