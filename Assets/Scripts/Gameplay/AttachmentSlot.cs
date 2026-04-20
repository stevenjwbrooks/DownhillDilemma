using UnityEngine;
using DownhillDilemma.Data;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// A single attachment slot that can be placed on a Chairlift, Plateau, or Trail.
    /// </summary>
    [System.Serializable]
    public class AttachmentSlot
    {
        public AttachmentDefinition Current { get; private set; }
        public bool IsEmpty => Current == null;

        /// <summary>Equip from inventory. Returns false if slot is occupied or wrong target type.</summary>
        public bool TryEquip(AttachmentDefinition def, AttachmentTargetType expectedTarget)
        {
            if (!IsEmpty) return false;
            if (def.targetType != expectedTarget) return false;
            if (!Inventory.Instance.RemoveAttachment(def)) return false;
            Current = def;
            return true;
        }

        /// <summary>Unequip and return to inventory.</summary>
        public bool TryUnequip()
        {
            if (IsEmpty) return false;
            Inventory.Instance.AddAttachment(Current);
            Current = null;
            return true;
        }
    }
}

