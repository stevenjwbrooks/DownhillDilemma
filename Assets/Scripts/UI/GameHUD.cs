using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DownhillDilemma.Gameplay;
using DownhillDilemma.Core;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// In-game HUD: satisfaction bar, rider count, peak, high score, elapsed time.
    /// </summary>
    public class GameHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Slider satisfactionBar;
        [SerializeField] private TMP_Text currentRidersText;
        [SerializeField] private TMP_Text peakRidersText;
        [SerializeField] private TMP_Text highScoreText;
        [SerializeField] private TMP_Text elapsedTimeText;
        [SerializeField] private TMP_Text chairliftCountText;

        private void Start()
        {
            string mapName = GameManager.Instance?.SelectedMapName ?? "FreeSki";
            int hs = SaveManager.Instance?.GetHighScore(mapName) ?? 0;
            if (highScoreText != null) highScoreText.text = $"Best: {hs}";
        }

        private void Update()
        {
            if (SatisfactionManager.Instance != null && satisfactionBar != null)
                satisfactionBar.value = SatisfactionManager.Instance.SatisfactionNormalized;

            var tracker = RiderTracker.Instance;
            if (tracker != null)
            {
                if (currentRidersText != null) currentRidersText.text = $"Riders: {tracker.CurrentRiderCount}";
                if (peakRidersText != null) peakRidersText.text = $"Peak: {tracker.PeakRiderCount}";
            }

            var director = FindAnyObjectByType<GameDirector>();
            if (director != null && elapsedTimeText != null)
            {
                int mins = (int)(director.ElapsedTime / 60);
                int secs = (int)(director.ElapsedTime % 60);
                elapsedTimeText.text = $"{mins:00}:{secs:00}";
            }

            if (Inventory.Instance != null && chairliftCountText != null)
                chairliftCountText.text = $"Lifts: {Inventory.Instance.ChairliftCount}";
        }
    }
}

