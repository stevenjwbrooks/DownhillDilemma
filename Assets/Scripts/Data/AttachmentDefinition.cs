using UnityEngine;

namespace DownhillDilemma.Data
{
    public enum AttachmentTargetType { Chairlift, Plateau, Trail }
    public enum AttachmentId
    {
        // Chairlift
        SecurityGuard,
        HeatedSeats,
        DoubleChair,
        // Trail
        HalfPipe,
        BlueSquare,
        BlackDiamond,
        DoubleBlackDiamond,
        // Plateau
        ScenicLookout,
        Lodge
    }

    [CreateAssetMenu(fileName = "NewAttachment", menuName = "DownhillDilemma/Attachment Definition")]
    public class AttachmentDefinition : ScriptableObject
    {
        public AttachmentId id;
        public string displayName;
        public AttachmentTargetType targetType;
        [TextArea] public string description;
        public Sprite icon;

        [Header("Effect Values")]
        [Tooltip("Generic float param — meaning depends on the attachment type.")]
        public float effectValue1;
        [Tooltip("Generic int param — e.g. capacity increase, slot count.")]
        public int effectValue2;
    }
}

