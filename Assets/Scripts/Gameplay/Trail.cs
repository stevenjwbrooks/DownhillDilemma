using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using DownhillDilemma.Core;
using DownhillDilemma.Data;

namespace DownhillDilemma.Gameplay
{
    public enum TrailDifficulty { Green, Blue, Black, DoubleBlack }

    /// <summary>
    /// A trail connecting a higher plateau to a lower one via a spline.
    /// </summary>
    public class Trail : MonoBehaviour
    {
        public Plateau upperPlateau;
        public Plateau lowerPlateau;
        public SplineContainer splineContainer;
        public TrailDifficulty baseDifficulty = TrailDifficulty.Green;
        public bool isEnabled = true;
        public AttachmentSlot attachmentSlot = new();

        // Half-pipe holding slots
        [HideInInspector] public List<Rider> halfPipeRiders = new();

        public float SpeedMultiplier
        {
            get
            {
                // Check for difficulty attachment override
                if (!attachmentSlot.IsEmpty)
                {
                    switch (attachmentSlot.Current.id)
                    {
                        case AttachmentId.BlueSquare: return 0.75f;
                        case AttachmentId.BlackDiamond: return 0.5f;
                        case AttachmentId.DoubleBlackDiamond: return 0.3f;
                    }
                }
                // Base difficulty
                return baseDifficulty switch
                {
                    TrailDifficulty.Green => 1.0f,
                    TrailDifficulty.Blue => 0.75f,
                    TrailDifficulty.Black => 0.5f,
                    TrailDifficulty.DoubleBlack => 0.3f,
                    _ => 1.0f
                };
            }
        }

        public bool HasHalfPipe => !attachmentSlot.IsEmpty && attachmentSlot.Current.id == AttachmentId.HalfPipe;
        public int HalfPipeCapacity => HasHalfPipe ? attachmentSlot.Current.effectValue2 : 0; // e.g. 5
        public float HalfPipeExcitementDrain => HasHalfPipe ? attachmentSlot.Current.effectValue1 : 0f;
    }
}

