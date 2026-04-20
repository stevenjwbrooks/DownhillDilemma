using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using DownhillDilemma.Game;
using DownhillDilemma.Data;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Inventory overlay driven by UI Toolkit. Lists inventory items and exposes equip/unequip interactions.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class InventoryUIController : MonoBehaviour
    {
        private VisualElement root;
        private VisualElement itemList;
        private Button unequipButton;

        private AttachmentSlot selectedSlot;
        private Label selectedItemLabel;

        private void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;

            itemList = root.Q<VisualElement>("item-list");
            unequipButton = root.Q<Button>("unequip-button");
            unequipButton.clicked += UnequipFromSlot;
            root.Q<Button>("close-button").clicked += Close;

            // Hidden by default.
            root.AddToClassList("hidden");
        }

        /// <summary>Opens the inventory panel targeting a specific attachment slot.</summary>
        public void Open(AttachmentSlot targetSlot)
        {
            selectedSlot = targetSlot;
            root?.RemoveFromClassList("hidden");
            Refresh();
        }

        /// <summary>Closes the inventory panel.</summary>
        public void Close()
        {
            root?.AddToClassList("hidden");
        }

        /// <summary>Equips the given attachment into the selected slot and refreshes the list.</summary>
        public void EquipAttachment(AttachmentDefinition attachment)
        {
            if (selectedSlot == null) return;
            bool success = selectedSlot.TryEquip(attachment);
            if (success) Refresh();
        }

        /// <summary>Unequips the attachment from the selected slot and returns it to inventory.</summary>
        public void UnequipFromSlot()
        {
            if (selectedSlot == null) return;
            AttachmentDefinition returned = selectedSlot.Unequip();
            if (returned != null)
                InventoryManager.Instance?.AddItem(InventoryItem.CreateAttachment(returned));
            Refresh();
        }

        private void Refresh()
        {
            if (itemList == null) return;

            itemList.Clear();
            selectedItemLabel = null;

            if (InventoryManager.Instance == null) return;

            foreach (InventoryItem item in InventoryManager.Instance.Items)
            {
                string displayName = item.ItemType == InventoryItemType.ChairliftToken
                    ? "Chairlift Token"
                    : item.Attachment?.DisplayName ?? "Unknown";

                var entry = new Label(displayName);
                entry.AddToClassList("inventory-item-entry");

                AttachmentDefinition attachment = item.Attachment;
                if (attachment != null)
                {
                    entry.RegisterCallback<ClickEvent>(_ =>
                    {
                        selectedItemLabel?.RemoveFromClassList("inventory-item-selected");
                        selectedItemLabel = entry;
                        selectedItemLabel.AddToClassList("inventory-item-selected");
                        EquipAttachment(attachment);
                    });
                }

                itemList.Add(entry);
            }
        }
    }
}
