using System.Collections;
using UnityEngine;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Spawns RiderBehaviour capsules at a configurable rate and places them at the lowest chairlift queue.
    /// </summary>
    public class RiderSpawner : MonoBehaviour
    {
        private const float DefaultRidersPerMinute = 6f;

        [SerializeField] private RiderBehaviour riderPrefab;
        [SerializeField] private PlateauManager plateauManager;

        private float ridersPerMinute = DefaultRidersPerMinute;
        private Coroutine spawnCoroutine;

        private void Start()
        {
            StartSpawning();
        }

        /// <summary>Updates the rider spawn rate.</summary>
        public void SetSpawnRate(float ridersPerMinute)
        {
            this.ridersPerMinute = ridersPerMinute;
            if (spawnCoroutine != null) StopCoroutine(spawnCoroutine);
            StartSpawning();
        }

        private void StartSpawning()
        {
            spawnCoroutine = StartCoroutine(SpawnLoop());
        }

        private IEnumerator SpawnLoop()
        {
            while (true)
            {
                float interval = 60f / Mathf.Max(ridersPerMinute, 0.1f);
                yield return new WaitForSeconds(interval);
                SpawnRider();
            }
        }

        private void SpawnRider()
        {
            if (riderPrefab == null || plateauManager == null) return;

            PlateauBehaviour lowestPlateau = plateauManager.GetLowest();
            if (lowestPlateau == null) return;

            Vector3 spawnPosition = lowestPlateau.transform.position + Vector3.up * 1f;
            RiderBehaviour rider = Instantiate(riderPrefab, spawnPosition, Quaternion.identity);
            RiderAI ai = rider.GetComponent<RiderAI>();

            // Find the first available chairlift at the lowest plateau.
            ChairliftBehaviour lift = null;
            foreach (var c in lowestPlateau.Data.PlacedChairlifts)
            {
                if (!c.IsOverCapacity) { lift = c; break; }
            }

            if (GameManager.Instance != null)
                ScoreManager.Instance?.OnRiderSpawned();

            ai?.Initialize(lowestPlateau, lift);
        }
    }
}
