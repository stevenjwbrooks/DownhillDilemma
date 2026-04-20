using DownhillDilemma.Data;

namespace DownhillDilemma.Game
{
    /// <summary>Types of items that can exist in the player's inventory.</summary>
    public enum InventoryItemType
    {
        ChairliftToken,
        Attachment
    }

    /// <summary>A single item in the player's inventory — either a chairlift placement token or an attachment.</summary>
    public class InventoryItem
    {
        public InventoryItemType ItemType { get; }
        public AttachmentDefinition Attachment { get; }

        public InventoryItem(InventoryItemType type, AttachmentDefinition attachment = null)
        {
            ItemType = type;
            Attachment = attachment;
        }

        /// <summary>Creates a chairlift token inventory item.</summary>
        public static InventoryItem CreateChairliftToken() => new(InventoryItemType.ChairliftToken);

        /// <summary>Creates an attachment inventory item.</summary>
        public static InventoryItem CreateAttachment(AttachmentDefinition definition) =>
            new(InventoryItemType.Attachment, definition);
    }
}
