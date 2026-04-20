using System.Collections;
using UnityEngine;
using DownhillDilemma.Core;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Drives ramp curves for plateau spawn rate, rider spawn rate, and upgrade offer frequency
    /// over the 30-minute session. References AnimationCurves for per-difficulty tuning.
    /// </summary>
    public class GameDirector : MonoBehaviour
    {
        public AnimationCurve PlateauSpawnCurve;    // x = normalized session time, y = interval seconds
        public AnimationCurve RiderSpawnCurve;      // x = normalized session time, y = riders per minute
        public AnimationCurve UpgradeOfferCurve;    // x = normalized session time, y = interval seconds

        public float SessionDuration = 1800f;       // 30 minutes

        [SerializeField] private PlateauManager plateauManager;
        [SerializeField] private RiderSpawner riderSpawner;
        [SerializeField] private UpgradeOfferManager upgradeOfferManager;

        private SeededRandom rng;

        /// <summary>Injects the seeded RNG and starts the director loop.</summary>
        public void Initialize(SeededRandom seededRandom)
        {
            rng = seededRandom;
            StartCoroutine(DirectorLoop());
        }

        private IEnumerator DirectorLoop()
        {
            float plateauTimer = 0f;
            float offerTimer = 0f;

            while (GameManager.Instance != null && GameManager.Instance.ElapsedSeconds < SessionDuration)
            {
                float normalizedTime = Mathf.Clamp01(GameManager.Instance.ElapsedSeconds / SessionDuration);

                // --- Plateau spawning ---
                float plateauInterval = EvaluateCurve(PlateauSpawnCurve, normalizedTime, 60f);
                plateauTimer += Time.deltaTime;
                if (plateauTimer >= plateauInterval)
                {
                    plateauTimer = 0f;
                    plateauManager?.AddPlateau();
                }

                // --- Rider spawn rate ---
                float ridersPerMinute = EvaluateCurve(RiderSpawnCurve, normalizedTime, 6f);
                riderSpawner?.SetSpawnRate(ridersPerMinute);

                // --- Upgrade offer interval ---
                float offerInterval = EvaluateCurve(UpgradeOfferCurve, normalizedTime, 120f);
                offerTimer += Time.deltaTime;
                if (offerTimer >= offerInterval)
                {
                    offerTimer = 0f;
                    upgradeOfferManager?.SetOfferInterval(offerInterval);
                }

                yield return null;
            }
        }

        private float EvaluateCurve(AnimationCurve curve, float t, float fallback)
        {
            if (curve == null || curve.length == 0) return fallback;
            return curve.Evaluate(t);
        }
    }
}
