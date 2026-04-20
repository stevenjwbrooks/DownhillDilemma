using System;
using System.Collections.Generic;
using UnityEngine;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Singleton tracking player satisfaction (0–100). Angry riders drain it; calm riders restore it.
    /// Fires OnGameOver when satisfaction reaches 0.
    /// </summary>
    public class SatisfactionManager : MonoBehaviour
    {
        private const float StartingSatisfaction = 100f;
        public const float DrainRatePerAngryRider = 2f;
        public const float RestoreRate = 0.5f;

        public static SatisfactionManager Instance { get; private set; }

        private readonly HashSet<RiderBehaviour> angryRiders = new();

        /// <summary>Current satisfaction value in range [0, 100].</summary>
        public float CurrentSatisfaction { get; private set; } = StartingSatisfaction;

        /// <summary>Fired when satisfaction reaches 0.</summary>
        public event Action OnGameOver;

        private bool gameOverFired;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Update()
        {
            if (gameOverFired) return;

            float delta = angryRiders.Count * DrainRatePerAngryRider - RestoreRate;
            CurrentSatisfaction -= delta * Time.deltaTime;
            CurrentSatisfaction = Mathf.Clamp(CurrentSatisfaction, 0f, 100f);

            if (CurrentSatisfaction <= 0f)
            {
                gameOverFired = true;
                OnGameOver?.Invoke();
            }
        }

        /// <summary>Registers a rider as angry so they begin draining satisfaction.</summary>
        public void RegisterAngryRider(RiderBehaviour rider)
        {
            angryRiders.Add(rider);
        }

        /// <summary>Unregisters a rider from the angry set.</summary>
        public void UnregisterAngryRider(RiderBehaviour rider)
        {
            angryRiders.Remove(rider);
        }
    }
}
