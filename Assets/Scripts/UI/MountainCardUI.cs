using System;
using UnityEngine;
using UnityEngine.UIElements;
using DownhillDilemma.Data;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Visual element representing a single mountain card in the Mode Selection carousel.
    /// Built from MountainCard.uxml and bound to a MountainDefinition.
    /// </summary>
    public class MountainCardUI : VisualElement
    {
        private readonly Label nameLabel;
        private readonly Label requirementLabel;
        private readonly VisualElement lockedOverlay;
        private readonly Button selectButton;

        private MountainDefinition boundData;
        private Action<MountainDefinition> onSelected;

        public MountainCardUI(VisualTreeAsset template)
        {
            template.CloneTree(this);

            nameLabel = this.Q<Label>("card-name-label");
            requirementLabel = this.Q<Label>("requirement-label");
            lockedOverlay = this.Q<VisualElement>("locked-overlay");
            selectButton = this.Q<Button>("select-button");

            selectButton.clicked += OnSelectPressed;
        }

        /// <summary>Binds a mountain definition and updates the card display state.</summary>
        public void Bind(MountainDefinition data, bool isUnlocked, Action<MountainDefinition> onSelectCallback)
        {
            boundData = data;
            onSelected = onSelectCallback;

            if (nameLabel != null)
                nameLabel.text = data.DisplayName;

            bool locked = !isUnlocked;

            if (lockedOverlay != null)
            {
                if (locked) lockedOverlay.RemoveFromClassList("hidden");
                else lockedOverlay.AddToClassList("hidden");
            }

            if (requirementLabel != null)
            {
                if (locked && !string.IsNullOrEmpty(data.RequiresMapKey))
                    requirementLabel.text = $"Reach {data.RequiresRiderCount} riders on {data.RequiresMapKey}";
                else
                    requirementLabel.text = string.Empty;
            }

            if (selectButton != null)
                selectButton.SetEnabled(isUnlocked);
        }

        private void OnSelectPressed()
        {
            onSelected?.Invoke(boundData);
        }
    }
}
