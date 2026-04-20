using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DownhillDilemma.Gameplay;
using DownhillDilemma.Core;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Game Over screen: shows score, high score, new record, restart/menu buttons.
    /// Shows an interstitial ad before enabling navigation.
    /// </summary>
    public class GameOverUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text sessionScoreText;
        [SerializeField] private TMP_Text highScoreText;
        [SerializeField] private TMP_Text newRecordText;
        [SerializeField] private TMP_Text unlockText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;

        private void Start()
        {
            if (panel != null) panel.SetActive(false);

            if (SatisfactionManager.Instance != null)
                SatisfactionManager.Instance.OnGameOver += ShowGameOver;

            if (restartButton != null) restartButton.onClick.AddListener(OnRestart);
            if (menuButton != null) menuButton.onClick.AddListener(OnMenu);
        }

        private void ShowGameOver()
        {
            var tracker = RiderTracker.Instance;
            int peak = tracker != null ? tracker.PeakRiderCount : 0;
            string mapName = GameManager.Instance?.SelectedMapName ?? "FreeSki";
            int previousBest = SaveManager.Instance?.GetHighScore(mapName) ?? 0;
            bool isNewRecord = peak > previousBest;

            if (sessionScoreText != null) sessionScoreText.text = $"Riders: {peak}";
            if (highScoreText != null) highScoreText.text = $"Best: {Mathf.Max(peak, previousBest)}";
            if (newRecordText != null)
            {
                newRecordText.gameObject.SetActive(isNewRecord);
                newRecordText.text = "NEW RECORD!";
            }
            if (unlockText != null) unlockText.gameObject.SetActive(false); // TODO: check unlocks

            // Disable buttons until ad finishes
            SetButtonsInteractable(false);
            if (panel != null) panel.SetActive(true);

            // Show ad, then enable buttons
            if (AdManager.Instance != null)
                AdManager.Instance.ShowInterstitial(() => SetButtonsInteractable(true));
            else
                SetButtonsInteractable(true);
        }

        private void SetButtonsInteractable(bool v)
        {
            if (restartButton != null) restartButton.interactable = v;
            if (menuButton != null) menuButton.interactable = v;
        }

        private void OnRestart()
        {
            Time.timeScale = 1f;
            SceneFlowManager.Instance?.LoadScene(SceneFlowManager.Scenes.GameScene);
        }

        private void OnMenu()
        {
            Time.timeScale = 1f;
            SceneFlowManager.Instance?.LoadScene(SceneFlowManager.Scenes.ModeSelection);
        }

        private void OnDestroy()
        {
            if (SatisfactionManager.Instance != null)
                SatisfactionManager.Instance.OnGameOver -= ShowGameOver;
        }
    }
}

