using System.Linq;
using UnityEngine;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// Tracks current rider count on the mountain and peak (high score for this session).
    /// </summary>
    public class RiderTracker : MonoBehaviour
    {
        public static RiderTracker Instance { get; private set; }

        public int CurrentRiderCount { get; private set; }
        public int PeakRiderCount { get; private set; }

        public event System.Action OnCountChanged;

        private void Awake() => Instance = this;

        public void OnRiderAdded()
        {
            CurrentRiderCount++;
            if (CurrentRiderCount > PeakRiderCount)
                PeakRiderCount = CurrentRiderCount;
            OnCountChanged?.Invoke();
        }

        public void OnRiderRemoved()
        {
            CurrentRiderCount = Mathf.Max(0, CurrentRiderCount - 1);
            OnCountChanged?.Invoke();
        }

        /// <summary>Recount from actual scene objects (safety fallback).</summary>
        public void Recount()
        {
            CurrentRiderCount = FindObjectsByType<Rider>(FindObjectsSortMode.None)
                .Count(r => r.State != RiderState.Exiting);
            if (CurrentRiderCount > PeakRiderCount)
                PeakRiderCount = CurrentRiderCount;
            OnCountChanged?.Invoke();
        }
    }
}

