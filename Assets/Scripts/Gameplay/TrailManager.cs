using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;
using DownhillDilemma.Core;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// Auto-generates trails between plateaus when new ones are added.
    /// </summary>
    public class TrailManager : MonoBehaviour
    {
        public static TrailManager Instance { get; private set; }

        [Header("Config")]
        [SerializeField] private float maxConnectionDistance = 40f;
        [SerializeField] private int maxTrailsPerPlateau = 3;
        [SerializeField] private Material trailMaterial;

        public List<Trail> Trails { get; private set; } = new();

        private SeededRandom _rng;

        private void Awake() => Instance = this;

        public void Initialize(SeededRandom rng)
        {
            _rng = rng;
            PlateauManager.Instance.OnPlateauAdded += OnPlateauAdded;
        }

        private void OnDestroy()
        {
            if (PlateauManager.Instance != null)
                PlateauManager.Instance.OnPlateauAdded -= OnPlateauAdded;
        }

        private void OnPlateauAdded(Plateau newPlateau)
        {
            // Connect new (higher) plateau to lower plateaus
            var lowerPlateaus = PlateauManager.Instance.GetPlateausBelow(newPlateau.elevation);
            int created = 0;

            foreach (var lower in lowerPlateaus)
            {
                if (created >= maxTrailsPerPlateau) break;
                float dist = Vector3.Distance(newPlateau.transform.position, lower.transform.position);
                if (dist > maxConnectionDistance) continue;

                CreateTrail(newPlateau, lower);
                created++;
            }
        }

        private void CreateTrail(Plateau upper, Plateau lower)
        {
            var go = new GameObject($"Trail_{upper.name}_to_{lower.name}");

            // Build spline
            var splineContainer = go.AddComponent<SplineContainer>();
            var spline = splineContainer.Spline;
            spline.Clear();

            Vector3 start = upper.transform.position + Vector3.up * 0.5f;
            Vector3 end = lower.transform.position + Vector3.up * 0.5f;
            Vector3 mid = (start + end) * 0.5f;
            // Add some random curve
            mid += new Vector3(_rng.NextFloat(-5f, 5f), 0, _rng.NextFloat(-5f, 5f));

            spline.Add(new BezierKnot(start));
            spline.Add(new BezierKnot(mid));
            spline.Add(new BezierKnot(end));

            // Visual: line renderer
            var lr = go.AddComponent<LineRenderer>();
            lr.positionCount = 20;
            lr.startWidth = 0.3f;
            lr.endWidth = 0.3f;
            if (trailMaterial != null) lr.material = trailMaterial;

            for (int i = 0; i < 20; i++)
            {
                float t = i / 19f;
                Vector3 pos = SplineUtility.EvaluatePosition(spline, t);
                lr.SetPosition(i, pos);
            }

            var trail = go.AddComponent<Trail>();
            trail.upperPlateau = upper;
            trail.lowerPlateau = lower;
            trail.splineContainer = splineContainer;
            trail.baseDifficulty = TrailDifficulty.Green;

            Trails.Add(trail);
        }

        /// <summary>Get all enabled trails leading down from a plateau.</summary>
        public List<Trail> GetEnabledTrailsFrom(Plateau plateau)
        {
            return Trails
                .Where(t => t.upperPlateau == plateau && t.isEnabled)
                .ToList();
        }
    }
}

