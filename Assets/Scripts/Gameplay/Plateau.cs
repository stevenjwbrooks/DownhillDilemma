using System.Collections.Generic;
using UnityEngine;
using DownhillDilemma.Data;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// A flat area on the mountain at a given elevation.
    /// Has connection points for trails and can host a chairlift and an attachment.
    /// </summary>
    public class Plateau : MonoBehaviour
    {
        [Header("Config")]
        public float elevation;
        public List<Transform> connectionPoints = new();

        [Header("Runtime")]
        public Chairlift chairlift;
        public AttachmentSlot attachmentSlot = new();

        // Riders currently idling on this plateau (not in a chairlift queue or lookout)
        public List<Rider> idleRiders = new();

        // --- Scenic Lookout slots ---
        public List<Rider> lookoutRiders = new();

        // --- Lodge buffer ---
        public List<Rider> lodgeRiders = new();

        /// <summary>Max idle riders before anger (default no limit via lodge).</summary>
        public int ComfortableIdleCapacity
        {
            get
            {
                if (!attachmentSlot.IsEmpty && attachmentSlot.Current.id == AttachmentId.Lodge)
                    return attachmentSlot.Current.effectValue2; // e.g. 10
                return 0; // 0 means no buffering — riders must move on or get angry
            }
        }

        public int LookoutCapacity
        {
            get
            {
                if (!attachmentSlot.IsEmpty && attachmentSlot.Current.id == AttachmentId.ScenicLookout)
                    return attachmentSlot.Current.effectValue2; // e.g. 5
                return 0;
            }
        }

        public bool HasScenicLookout => !attachmentSlot.IsEmpty && attachmentSlot.Current.id == AttachmentId.ScenicLookout;
        public bool HasLodge => !attachmentSlot.IsEmpty && attachmentSlot.Current.id == AttachmentId.Lodge;
    }
}

