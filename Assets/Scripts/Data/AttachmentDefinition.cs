using UnityEngine;
using DownhillDilemma.Game;

namespace DownhillDilemma.Data
{
    /// <summary>ScriptableObject defining an attachment's ID, target, and gameplay effect flags.</summary>
    [CreateAssetMenu(fileName = "NewAttachment", menuName = "Downhill Dilemma/Attachment Definition")]
    public class AttachmentDefinition : ScriptableObject
    {
        public string AttachmentId;
        public string DisplayName;
        public AttachmentTargetType TargetType;

        // Effect flags — checked by game systems that own the relevant slot.
        public bool IsSecurityGuard;
        public bool IsHeatedSeats;
        public bool IsDoubleChair;
        public bool IsHalfPipe;
        public TrailDifficulty DifficultyOverride;
        public bool IsScenicLookout;
        public bool IsLodge;
    }
}
