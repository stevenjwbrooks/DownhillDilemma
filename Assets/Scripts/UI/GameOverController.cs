using UnityEngine;
using UnityEngine.UIElements;
using DownhillDilemma.Core;
using DownhillDilemma.Game;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Game Over overlay driven by UI Toolkit. Shows after an interstitial ad, then displays results and navigation.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class GameOverController : MonoBehaviour
    {
        private VisualElement root;
        private Label sessionPeakLabel;
        private Label highScoreLabel;
        private Label newRecordLabel;
        private Label unlockLabel;
        private VisualElement navigationButtons;

        private void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;

            if (root == null)
            {
                Debug.LogError("[GameOverController] UIDocument has no Source Asset assigned.", this);
                return;
            }

            sessionPeakLabel = root.Q<Label>("session-peak-label");
            highScoreLabel = root.Q<Label>("high-score-label");
            newRecordLabel = root.Q<Label>("new-record-label");
            unlockLabel = root.Q<Label>("unlock-label");
            navigationButtons = root.Q<VisualElement>("navigation-buttons");

            Button restartButton = root.Q<Button>("restart-button");
            Button modeSelectionButton = root.Q<Button>("mode-selection-button");

            if (restartButton != null) restartButton.clicked += OnRestartPressed;
            if (modeSelectionButton != null) modeSelectionButton.clicked += OnModeSelectionPressed;

            // Hidden by default until game over fires.
            root.AddToClassList("hidden");

            if (SatisfactionManager.Instance != null)
                SatisfactionManager.Instance.OnGameOver += HandleGameOver;
        }

        private void OnDisable()
        {
            if (SatisfactionManager.Instance != null)
                SatisfactionManager.Instance.OnGameOver -= HandleGameOver;
        }

        private void HandleGameOver()
        {
            int peak = ScoreManager.Instance?.SessionPeak ?? 0;
            int hs = 0;
            bool newRecord = ScoreManager.Instance?.NewRecord ?? false;
            string unlocked = ScoreManager.Instance?.UnlockedMountainName ?? string.Empty;

            if (SaveManager.Instance != null && GameManager.Instance != null)
                hs = SaveManager.Instance.GetHighScore(GameManager.Instance.CurrentMapKey);

            Show(peak, hs, newRecord, unlocked);
        }

        /// <summary>Reveals the game over panel and shows an interstitial ad before enabling navigation.</summary>
        public void Show(int sessionPeak, int highScore, bool newRecord, string unlockedMountain)
        {
            root?.RemoveFromClassList("hidden");

            if (sessionPeakLabel != null)
                sessionPeakLabel.text = $"Your Peak: {sessionPeak}";

            if (highScoreLabel != null)
                highScoreLabel.text = $"Best: {highScore}";

            if (newRecordLabel != null)
            {
                if (newRecord) newRecordLabel.RemoveFromClassList("hidden");
                else newRecordLabel.AddToClassList("hidden");
            }

            if (unlockLabel != null)
            {
                bool hasUnlock = !string.IsNullOrEmpty(unlockedMountain);
                if (hasUnlock)
                {
                    unlockLabel.RemoveFromClassList("hidden");
                    unlockLabel.text = $"Unlocked: {unlockedMountain}!";
                }
                else
                {
                    unlockLabel.AddToClassList("hidden");
                }
            }

            AdManager.Instance?.ShowInterstitial(ActivateNavigation);
        }

        private void ActivateNavigation()
        {
            navigationButtons?.RemoveFromClassList("hidden");
        }

        /// <summary>Restarts the current session.</summary>
        public void OnRestartPressed()
        {
            SceneFlowManager.Instance?.LoadGame(GameManager.Instance?.SelectedSeed);
        }

        /// <summary>Returns to the Mode Selection screen.</summary>
        public void OnModeSelectionPressed()
        {
            SceneFlowManager.Instance?.LoadModeSelection();
        }
    }
}
