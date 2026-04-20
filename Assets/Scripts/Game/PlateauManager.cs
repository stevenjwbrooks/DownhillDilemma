using System.Collections.Generic;
using UnityEngine;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Spawns and tracks all plateaus. Generates plateaus using SeededRandom and notifies TrailManager.
    /// </summary>
    public class PlateauManager : MonoBehaviour
    {
        private const float HorizontalSpread = 10f;
        private const float VerticalStep = 5f;
        private const int ConnectionPointCount = 4;

        [SerializeField] private PlateauBehaviour plateauPrefab;
        [SerializeField] private TrailManager trailManager;

        private readonly List<PlateauBehaviour> plateaus = new();
        private DownhillDilemma.Core.SeededRandom rng;

        /// <summary>All spawned plateaus, ordered by creation time.</summary>
        public IReadOnlyList<PlateauBehaviour> AllPlateaus => plateaus;

        /// <summary>Injects the seeded RNG from GameManager.</summary>
        public void Initialize(DownhillDilemma.Core.SeededRandom seededRandom)
        {
            rng = seededRandom;
        }

        /// <summary>Spawns a new plateau and registers it with TrailManager.</summary>
        public PlateauBehaviour AddPlateau()
        {
            int elevationIndex = plateaus.Count;
            Vector3 offset = rng != null
                ? new Vector3(rng.Range(-HorizontalSpread, HorizontalSpread), elevationIndex * VerticalStep, rng.Range(-HorizontalSpread, HorizontalSpread))
                : new Vector3(0f, elevationIndex * VerticalStep, 0f);

            var plateauData = new PlateauData
            {
                WorldPosition = offset,
                ElevationIndex = elevationIndex
            };

            for (int i = 0; i < ConnectionPointCount; i++)
            {
                float angle = i * (360f / ConnectionPointCount);
                float rad = angle * Mathf.Deg2Rad;
                plateauData.ConnectionPoints.Add(offset + new Vector3(Mathf.Cos(rad) * 2f, 0f, Mathf.Sin(rad) * 2f));
            }

            PlateauBehaviour plateau = Instantiate(plateauPrefab, offset, Quaternion.identity);
            plateau.Initialize(plateauData);
            plateaus.Add(plateau);

            trailManager?.OnPlateauAdded(plateau);

            return plateau;
        }

        /// <summary>Returns the plateau with the lowest elevation index.</summary>
        public PlateauBehaviour GetLowest()
        {
            if (plateaus.Count == 0) return null;
            PlateauBehaviour lowest = plateaus[0];
            foreach (var p in plateaus)
                if (p.Data.ElevationIndex < lowest.Data.ElevationIndex)
                    lowest = p;
            return lowest;
        }

        /// <summary>Returns the plateau with the highest elevation index.</summary>
        public PlateauBehaviour GetHighest()
        {
            if (plateaus.Count == 0) return null;
            PlateauBehaviour highest = plateaus[0];
            foreach (var p in plateaus)
                if (p.Data.ElevationIndex > highest.Data.ElevationIndex)
                    highest = p;
            return highest;
        }
    }
}
