using System.Linq;
using UnityEngine;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// Global satisfaction meter (0–100). Angry riders drain it; calm riders restore it.
    /// Satisfaction = 0 → Game Over.
    /// </summary>
    public class SatisfactionManager : MonoBehaviour
    {
        public static SatisfactionManager Instance { get; private set; }

        [Header("Config")]
        [SerializeField] private float maxSatisfaction = 100f;
        [SerializeField] private float drainPerAngryRiderPerSec = 2f;
        [SerializeField] private float restorePerCalmRiderPerSec = 0.1f;

        public float Satisfaction { get; private set; }
        public float SatisfactionNormalized => Satisfaction / maxSatisfaction;
        public bool IsGameOver { get; private set; }

        public event System.Action OnGameOver;
        public event System.Action<float> OnSatisfactionChanged;

        private void Awake()
        {
            Instance = this;
            Satisfaction = maxSatisfaction;
        }

        private void Update()
        {
            if (IsGameOver) return;

            var riders = FindObjectsByType<Rider>(FindObjectsSortMode.None);
            int angry = riders.Count(r => r.IsAngry);
            int calm = riders.Length - angry;

            // Also count chairlift overflow anger
            var chairlifts = FindObjectsByType<Chairlift>(FindObjectsSortMode.None);
            int overflowAngry = chairlifts.Sum(c => c.ExcessRiderCount);
            angry += overflowAngry;

            float delta = (-drainPerAngryRiderPerSec * angry + restorePerCalmRiderPerSec * calm) * Time.deltaTime;
            Satisfaction = Mathf.Clamp(Satisfaction + delta, 0, maxSatisfaction);
            OnSatisfactionChanged?.Invoke(SatisfactionNormalized);

            if (Satisfaction <= 0f)
            {
                IsGameOver = true;
                OnGameOver?.Invoke();
            }
        }
    }
}

