using DownhillDilemma.Data;

namespace DownhillDilemma.Game
{
    /// <summary>Target types that attachment slots can accept.</summary>
    public enum AttachmentTargetType
    {
        Chairlift,
        Trail,
        Plateau
    }

    /// <summary>
    /// Plain C# class representing a single attachment slot on a plateau, trail, or chairlift.
    /// </summary>
    public class AttachmentSlot
    {
        public AttachmentTargetType TargetType { get; }

        /// <summary>The currently equipped attachment, or null if empty.</summary>
        public AttachmentDefinition Equipped { get; private set; }

        public AttachmentSlot(AttachmentTargetType targetType)
        {
            TargetType = targetType;
        }

        /// <summary>Equips an attachment if the slot is empty and types match. Returns true on success.</summary>
        public bool TryEquip(AttachmentDefinition attachment)
        {
            if (attachment == null) return false;
            if (Equipped != null) return false;
            if (attachment.TargetType != TargetType) return false;

            Equipped = attachment;
            return true;
        }

        /// <summary>Removes and returns the equipped attachment, freeing the slot.</summary>
        public AttachmentDefinition Unequip()
        {
            AttachmentDefinition removed = Equipped;
            Equipped = null;
            return removed;
        }
    }
}
