using UnityEngine;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// MonoBehaviour on each trail GameObject. Provides spline-based path sampling for riders.
    /// Requires com.unity.splines to be installed for SplineContainer support.
    /// </summary>
    public class TrailBehaviour : MonoBehaviour
    {
        public PlateauBehaviour UpperPlateau;
        public PlateauBehaviour LowerPlateau;
        public TrailDifficulty Difficulty;
        public bool IsEnabled = true;
        public AttachmentSlot Slot;

        // Cached length derived from control points when no Splines package is present.
        private float cachedLength = -1f;

        /// <summary>Speed multiplier based on trail difficulty.</summary>
        public float SpeedMultiplier
        {
            get
            {
                switch (Difficulty)
                {
                    case TrailDifficulty.Green: return 1.0f;
                    case TrailDifficulty.Blue: return 0.75f;
                    case TrailDifficulty.Black: return 0.5f;
                    case TrailDifficulty.DoubleBlack: return 0.3f;
                    default: return 1.0f;
                }
            }
        }

        /// <summary>
        /// Returns the world position along the trail at normalized parameter t (0=top, 1=bottom).
        /// Uses SplineUtility if the Splines package is available; otherwise linearly interpolates.
        /// </summary>
        public Vector3 GetPositionAt(float t)
        {
#if UNITY_SPLINES
            var splineContainer = GetComponent<UnityEngine.Splines.SplineContainer>();
            if (splineContainer != null && splineContainer.Splines.Count > 0)
            {
                UnityEngine.Splines.SplineUtility.EvaluatePosition(
                    splineContainer.Splines[0], t, out Unity.Mathematics.float3 pos);
                return splineContainer.transform.TransformPoint(pos);
            }
#endif
            // Fallback: linear interpolation between upper and lower plateau positions.
            Vector3 start = UpperPlateau != null ? UpperPlateau.transform.position : transform.position;
            Vector3 end = LowerPlateau != null ? LowerPlateau.transform.position : transform.position;
            return Vector3.Lerp(start, end, t);
        }

        /// <summary>Approximate trail length in world units.</summary>
        public float Length
        {
            get
            {
                if (cachedLength < 0f)
                {
                    Vector3 start = UpperPlateau != null ? UpperPlateau.transform.position : transform.position;
                    Vector3 end = LowerPlateau != null ? LowerPlateau.transform.position : transform.position;
                    cachedLength = Vector3.Distance(start, end);
                }
                return cachedLength;
            }
        }

        private void OnValidate()
        {
            cachedLength = -1f;
        }
    }
}
