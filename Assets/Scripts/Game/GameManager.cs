using UnityEngine;
using DownhillDilemma.Core;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Entry point for GameScene. Reads the selected seed from SceneFlowManager, creates the shared SeededRandom,
    /// and distributes it to all game systems that require deterministic randomness.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private PlateauManager plateauManager;
        [SerializeField] private TrailManager trailManager;
        [SerializeField] private RiderSpawner riderSpawner;
        [SerializeField] private UpgradeOfferManager upgradeOfferManager;
        [SerializeField] private GameDirector gameDirector;

        /// <summary>The shared deterministic RNG for this session.</summary>
        public SeededRandom Rng { get; private set; }

        /// <summary>The map key for the current session (used for high score lookup).</summary>
        public string CurrentMapKey { get; private set; }

        /// <summary>The seed used for the current session. Null if Free Ski (random).</summary>
        public int? SelectedSeed { get; private set; }

        /// <summary>Seconds elapsed since the game session started.</summary>
        public float ElapsedSeconds { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            int? seed = SceneFlowManager.Instance?.SelectedSeed;
            SelectedSeed = seed;

            int actualSeed = seed.HasValue ? seed.Value : System.Environment.TickCount;
            Rng = new SeededRandom(actualSeed);

            // Derive map key from seed for high score storage.
            CurrentMapKey = seed.HasValue ? $"seed_{seed.Value}" : "freesky";
        }

        private void Start()
        {
            plateauManager?.Initialize(Rng);
            trailManager?.Initialize(Rng);
            upgradeOfferManager?.Initialize(Rng);
            gameDirector?.Initialize(Rng);

            // Spawn first plateau on start.
            plateauManager?.AddPlateau();
        }

        private void Update()
        {
            ElapsedSeconds += Time.deltaTime;
        }
    }
}
