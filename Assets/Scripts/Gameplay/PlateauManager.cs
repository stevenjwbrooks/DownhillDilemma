using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DownhillDilemma.Core;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// Spawns plateaus over time at increasing elevations using SeededRandom.
    /// </summary>
    public class PlateauManager : MonoBehaviour
    {
        public static PlateauManager Instance { get; private set; }

        [Header("Spawning")]
        [SerializeField] private float baseSpawnInterval = 30f;
        [SerializeField] private float elevationStep = 10f;
        [SerializeField] private float horizontalRange = 20f;
        [SerializeField] private float plateauRadius = 5f;
        [SerializeField] private int connectionPointsPerPlateau = 3;
        [SerializeField] private Material plateauMaterial;

        [Header("Initial")]
        [SerializeField] private int initialPlateauCount = 2;

        public List<Plateau> Plateaus { get; private set; } = new();
        public event System.Action<Plateau> OnPlateauAdded;

        private SeededRandom _rng;
        private float _timer;
        private float _currentInterval;
        private int _nextElevationIndex;

        private void Awake() => Instance = this;

        public void Initialize(SeededRandom rng)
        {
            _rng = rng;
            _currentInterval = baseSpawnInterval;
            _nextElevationIndex = 0;

            for (int i = 0; i < initialPlateauCount; i++)
                SpawnPlateau();
        }

        private void Update()
        {
            if (_rng == null) return;
            _timer += Time.deltaTime;
            if (_timer >= _currentInterval)
            {
                _timer = 0f;
                SpawnPlateau();
            }
        }

        public void SetSpawnInterval(float interval) => _currentInterval = Mathf.Max(5f, interval);

        private void SpawnPlateau()
        {
            float elevation = _nextElevationIndex * elevationStep;
            float x = _rng.NextFloat(-horizontalRange, horizontalRange);
            float z = _rng.NextFloat(-horizontalRange, horizontalRange);
            Vector3 pos = new Vector3(x, elevation, z);

            // Create plateau mesh (flat cylinder)
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = $"Plateau_{_nextElevationIndex}";
            go.transform.position = pos;
            go.transform.localScale = new Vector3(plateauRadius * 2, 0.5f, plateauRadius * 2);

            if (plateauMaterial != null)
                go.GetComponent<Renderer>().material = plateauMaterial;

            var plateau = go.AddComponent<Plateau>();
            plateau.elevation = elevation;

            // Create connection points around the edge
            for (int i = 0; i < connectionPointsPerPlateau; i++)
            {
                float angle = (360f / connectionPointsPerPlateau) * i + _rng.NextFloat(0, 30f);
                float rad = angle * Mathf.Deg2Rad;
                Vector3 cpLocal = new Vector3(Mathf.Cos(rad) * plateauRadius, 0.5f, Mathf.Sin(rad) * plateauRadius);
                var cp = new GameObject($"CP_{i}");
                cp.transform.SetParent(go.transform);
                cp.transform.localPosition = cpLocal;
                plateau.connectionPoints.Add(cp.transform);
            }

            Plateaus.Add(plateau);
            _nextElevationIndex++;
            OnPlateauAdded?.Invoke(plateau);
        }

        /// <summary>Get all plateaus below a given elevation, sorted descending.</summary>
        public List<Plateau> GetPlateausBelow(float elevation)
        {
            return Plateaus
                .Where(p => p.elevation < elevation)
                .OrderByDescending(p => p.elevation)
                .ToList();
        }

        /// <summary>Get the lowest plateau that has a chairlift.</summary>
        public Plateau GetLowestChairliftPlateau()
        {
            return Plateaus
                .Where(p => p.chairlift != null)
                .OrderBy(p => p.elevation)
                .FirstOrDefault();
        }
    }
}

