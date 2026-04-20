using System.Collections.Generic;
using UnityEngine;
using DownhillDilemma.Core;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Manages trail generation and lookup. Auto-generates trails when a new plateau is added.
    /// </summary>
    public class TrailManager : MonoBehaviour
    {
        private const float ConnectionDistanceThreshold = 25f;

        [SerializeField] private TrailBehaviour trailPrefab;

        private readonly List<TrailBehaviour> allTrails = new();
        private readonly Dictionary<PlateauBehaviour, List<TrailBehaviour>> trailsFrom = new();
        private readonly Dictionary<PlateauBehaviour, List<TrailBehaviour>> trailsTo = new();

        private SeededRandom rng;

        /// <summary>Injects the seeded RNG from GameManager.</summary>
        public void Initialize(SeededRandom seededRandom)
        {
            rng = seededRandom;
        }

        /// <summary>
        /// Called when a new plateau is added. Auto-generates spline trails to nearby lower plateaus.
        /// </summary>
        public void OnPlateauAdded(PlateauBehaviour newPlateau)
        {
            if (trailPrefab == null) return;

            // Ensure tracking collections exist for this plateau.
            if (!trailsFrom.ContainsKey(newPlateau)) trailsFrom[newPlateau] = new List<TrailBehaviour>();
            if (!trailsTo.ContainsKey(newPlateau)) trailsTo[newPlateau] = new List<TrailBehaviour>();

            // Find existing plateaus that are lower and within range.
            foreach (var existing in FindObjectsByType<PlateauBehaviour>(FindObjectsSortMode.None))
            {
                if (existing == newPlateau) continue;
                if (existing.Data.ElevationIndex >= newPlateau.Data.ElevationIndex) continue;

                float distance = Vector3.Distance(newPlateau.transform.position, existing.transform.position);
                if (distance > ConnectionDistanceThreshold) continue;

                CreateTrail(newPlateau, existing);
            }
        }

        /// <summary>Returns all trails originating from a given plateau.</summary>
        public IReadOnlyList<TrailBehaviour> GetTrailsFrom(PlateauBehaviour plateau)
        {
            return trailsFrom.TryGetValue(plateau, out var list) ? list : System.Array.Empty<TrailBehaviour>();
        }

        /// <summary>Returns all trails arriving at a given plateau.</summary>
        public IReadOnlyList<TrailBehaviour> GetTrailsTo(PlateauBehaviour plateau)
        {
            return trailsTo.TryGetValue(plateau, out var list) ? list : System.Array.Empty<TrailBehaviour>();
        }

        private void CreateTrail(PlateauBehaviour upper, PlateauBehaviour lower)
        {
            TrailBehaviour trail = Instantiate(trailPrefab, upper.transform.position, Quaternion.identity);
            trail.UpperPlateau = upper;
            trail.LowerPlateau = lower;
            trail.Difficulty = TrailDifficulty.Green;
            trail.IsEnabled = true;

            if (!trailsFrom.ContainsKey(upper)) trailsFrom[upper] = new List<TrailBehaviour>();
            if (!trailsTo.ContainsKey(lower)) trailsTo[lower] = new List<TrailBehaviour>();

            trailsFrom[upper].Add(trail);
            trailsTo[lower].Add(trail);
            allTrails.Add(trail);
        }
    }
}
