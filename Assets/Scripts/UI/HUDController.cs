using UnityEngine;
using UnityEngine.UIElements;
using DownhillDilemma.Game;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Binds the in-game HUD via UI Toolkit to SatisfactionManager, ScoreManager, and GameManager.
    /// Updates satisfaction bar fill, rider count, session peak, high score, and elapsed time each frame.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class HUDController : MonoBehaviour
    {
        private Label riderCountLabel;
        private Label sessionPeakLabel;
        private Label highScoreLabel;
        private Label timerLabel;
        private VisualElement satisfactionBarFill;
        private Button inventoryButton;

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            riderCountLabel = root.Q<Label>("rider-count-label");
            sessionPeakLabel = root.Q<Label>("session-peak-label");
            highScoreLabel = root.Q<Label>("high-score-label");
            timerLabel = root.Q<Label>("timer-label");
            satisfactionBarFill = root.Q<VisualElement>("satisfaction-bar-fill");
            inventoryButton = root.Q<Button>("inventory-button");
        }

        private void Update()
        {
            RefreshSatisfaction();
            RefreshScores();
            RefreshTimer();
        }

        private void RefreshSatisfaction()
        {
            if (satisfactionBarFill == null || SatisfactionManager.Instance == null) return;
            float fillPercent = SatisfactionManager.Instance.CurrentSatisfaction;
            satisfactionBarFill.style.width = new StyleLength(new Length(fillPercent, LengthUnit.Percent));
        }

        private void RefreshScores()
        {
            if (ScoreManager.Instance == null) return;

            if (riderCountLabel != null)
                riderCountLabel.text = $"Riders: {ScoreManager.Instance.CurrentRiderCount}";

            if (sessionPeakLabel != null)
                sessionPeakLabel.text = $"Peak: {ScoreManager.Instance.SessionPeak}";

            if (highScoreLabel != null && GameManager.Instance != null)
            {
                int hs = DownhillDilemma.Core.SaveManager.Instance != null
                    ? DownhillDilemma.Core.SaveManager.Instance.GetHighScore(GameManager.Instance.CurrentMapKey)
                    : 0;
                highScoreLabel.text = $"Best: {hs}";
            }
        }

        private void RefreshTimer()
        {
            if (timerLabel == null || GameManager.Instance == null) return;

            float elapsed = GameManager.Instance.ElapsedSeconds;
            int minutes = Mathf.FloorToInt(elapsed / 60f);
            int seconds = Mathf.FloorToInt(elapsed % 60f);
            timerLabel.text = $"{minutes:00}:{seconds:00}";
        }

        /// <summary>Returns the inventory button so external systems can register click callbacks.</summary>
        public Button GetInventoryButton() => inventoryButton;
    }
}
