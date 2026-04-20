using UnityEngine;
using DownhillDilemma.Core;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Singleton that tracks the peak concurrent rider count for the session, compares against high scores,
    /// and checks mountain unlock conditions on game over.
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        private int currentRiderCount;

        /// <summary>Live concurrent rider count.</summary>
        public int CurrentRiderCount => currentRiderCount;

        /// <summary>Highest concurrent rider count this session.</summary>
        public int SessionPeak { get; private set; }

        /// <summary>True if the session peak beat the stored high score.</summary>
        public bool NewRecord { get; private set; }

        /// <summary>True if a new mountain was unlocked at session end.</summary>
        public bool NewMountainUnlocked { get; private set; }

        /// <summary>Display name of the newly unlocked mountain, or empty string.</summary>
        public string UnlockedMountainName { get; private set; } = string.Empty;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnEnable()
        {
            if (SatisfactionManager.Instance != null)
                SatisfactionManager.Instance.OnGameOver += HandleGameOver;
        }

        private void OnDisable()
        {
            if (SatisfactionManager.Instance != null)
                SatisfactionManager.Instance.OnGameOver -= HandleGameOver;
        }

        /// <summary>Called by RiderSpawner when a rider enters the mountain.</summary>
        public void OnRiderSpawned()
        {
            currentRiderCount++;
            if (currentRiderCount > SessionPeak)
                SessionPeak = currentRiderCount;
        }

        /// <summary>Called when a rider leaves the mountain (left angry or otherwise).</summary>
        public void OnRiderLeft()
        {
            currentRiderCount = Mathf.Max(0, currentRiderCount - 1);
        }

        private void HandleGameOver()
        {
            if (GameManager.Instance == null || SaveManager.Instance == null) return;

            string mapKey = GameManager.Instance.CurrentMapKey;
            int storedHigh = SaveManager.Instance.GetHighScore(mapKey);

            if (SessionPeak > storedHigh)
            {
                NewRecord = true;
                SaveManager.Instance.SetHighScore(mapKey, SessionPeak);
                SaveManager.Instance.UnlockMountain(mapKey);
            }

            // Check if a new mountain was unlocked based on the updated score.
            CheckMountainUnlocks(mapKey);
        }

        private void CheckMountainUnlocks(string mapKey)
        {
            var allMountains = Resources.FindObjectsOfTypeAll<DownhillDilemma.Data.MountainDefinition>();
            foreach (var mountain in allMountains)
            {
                if (mountain.RequiresMapKey != mapKey) continue;
                if (SaveManager.Instance.IsMountainUnlocked(mountain.MapKey)) continue;

                if (SaveManager.Instance.GetHighScore(mapKey) >= mountain.RequiresRiderCount)
                {
                    SaveManager.Instance.UnlockMountain(mountain.MapKey);
                    NewMountainUnlocked = true;
                    UnlockedMountainName = mountain.DisplayName;
                    break;
                }
            }
        }
    }
}
