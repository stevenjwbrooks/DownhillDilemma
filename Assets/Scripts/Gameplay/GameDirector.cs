using UnityEngine;
using DownhillDilemma.Core;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// Orchestrates the game session: initializes all systems, ramps difficulty over time.
    /// Attach to a root GameObject in GameScene.
    /// </summary>
    public class GameDirector : MonoBehaviour
    {
        [Header("References (assign in inspector or auto-find)")]
        [SerializeField] private PlateauManager plateauManager;
        [SerializeField] private TrailManager trailManager;
        [SerializeField] private RiderSpawner riderSpawner;
        [SerializeField] private SatisfactionManager satisfactionManager;
        [SerializeField] private UpgradeOfferManager upgradeOfferManager;
        [SerializeField] private RiderTracker riderTracker;
        [SerializeField] private Inventory inventory;

        [Header("Difficulty Ramp")]
        [SerializeField] private float plateauIntervalDecreasePerMin = 2f;
        [SerializeField] private float riderIntervalDecreasePerMin = 0.3f;

        private SeededRandom _rng;
        private float _elapsedTime;

        public float ElapsedTime => _elapsedTime;

        private void Start()
        {
            // Build RNG
            var gm = GameManager.Instance;
            _rng = (gm != null && gm.Seed.HasValue)
                ? new SeededRandom(gm.Seed.Value)
                : new SeededRandom();

            // Auto-find if not assigned
            if (plateauManager == null) plateauManager = FindAnyObjectByType<PlateauManager>();
            if (trailManager == null) trailManager = FindAnyObjectByType<TrailManager>();
            if (riderSpawner == null) riderSpawner = FindAnyObjectByType<RiderSpawner>();
            if (satisfactionManager == null) satisfactionManager = FindAnyObjectByType<SatisfactionManager>();
            if (upgradeOfferManager == null) upgradeOfferManager = FindAnyObjectByType<UpgradeOfferManager>();
            if (riderTracker == null) riderTracker = FindAnyObjectByType<RiderTracker>();
            if (inventory == null) inventory = FindAnyObjectByType<Inventory>();

            // Initialize systems
            plateauManager.Initialize(_rng);
            trailManager.Initialize(_rng);
            riderSpawner.Initialize(_rng);
            upgradeOfferManager.Initialize(_rng);

            satisfactionManager.OnGameOver += HandleGameOver;
        }

        private void Update()
        {
            if (satisfactionManager.IsGameOver) return;

            _elapsedTime += Time.deltaTime;

            // Ramp difficulty every minute
            float minutes = _elapsedTime / 60f;
            float newPlateauInterval = 30f - minutes * plateauIntervalDecreasePerMin;
            plateauManager.SetSpawnInterval(newPlateauInterval);

            float newRiderInterval = 4f - minutes * riderIntervalDecreasePerMin;
            riderSpawner.SetSpawnInterval(newRiderInterval);
        }

        private void HandleGameOver()
        {
            Debug.Log($"[GameDirector] GAME OVER — Peak riders: {riderTracker.PeakRiderCount}");

            string mapName = GameManager.Instance?.SelectedMapName ?? "FreeSki";
            SaveManager.Instance?.TrySetHighScore(mapName, riderTracker.PeakRiderCount);

            // GameOverUI handles display (subscribes to OnGameOver)
        }

        private void OnDestroy()
        {
            if (satisfactionManager != null)
                satisfactionManager.OnGameOver -= HandleGameOver;
        }
    }
}

