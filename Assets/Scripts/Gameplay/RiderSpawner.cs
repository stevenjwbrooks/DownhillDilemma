using UnityEngine;
using DownhillDilemma.Core;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// Periodically spawns riders at the lowest chairlift.
    /// Spawn rate ramps up over time.
    /// </summary>
    public class RiderSpawner : MonoBehaviour
    {
        public static RiderSpawner Instance { get; private set; }

        [Header("Config")]
        [SerializeField] private float baseSpawnInterval = 4f;
        [SerializeField] private float minSpawnInterval = 1f;
        [SerializeField] private float rampRate = 0.02f; // interval decrease per spawn

        private SeededRandom _rng;
        private float _timer;
        private float _currentInterval;
        private int _totalSpawned;

        private void Awake() => Instance = this;

        public void Initialize(SeededRandom rng)
        {
            _rng = rng;
            _currentInterval = baseSpawnInterval;
        }

        public void SetSpawnInterval(float interval) => _currentInterval = Mathf.Max(minSpawnInterval, interval);

        private void Update()
        {
            if (_rng == null) return;

            _timer += Time.deltaTime;
            if (_timer < _currentInterval) return;
            _timer = 0f;

            SpawnRider();

            // Ramp up
            _currentInterval = Mathf.Max(minSpawnInterval, _currentInterval - rampRate);
        }

        private void SpawnRider()
        {
            var plateau = PlateauManager.Instance.GetLowestChairliftPlateau();
            if (plateau == null || plateau.chairlift == null) return;

            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = $"Rider_{_totalSpawned}";
            go.transform.localScale = Vector3.one * 0.4f;
            Destroy(go.GetComponent<Collider>());

            var rider = go.AddComponent<Rider>();
            rider.Excitement = _rng.NextFloat(0f, 1f);
            rider.BaseSpeed = _rng.NextFloat(1.5f, 3f);
            rider.Initialize(_rng);

            rider.BeginWaitingAt(plateau.chairlift);
            _totalSpawned++;
            RiderTracker.Instance?.OnRiderAdded();
        }

        public int TotalSpawned => _totalSpawned;
    }
}

