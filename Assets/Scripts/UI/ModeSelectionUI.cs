using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DownhillDilemma.Core;
using DownhillDilemma.Data;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Mode Selection carousel. Displays Free Ski + seeded mountains.
    /// Navigate with left/right buttons, select to start.
    /// </summary>
    public class ModeSelectionUI : MonoBehaviour
    {
        [Header("Mountain Data")]
        [SerializeField] private MountainDefinition[] mountains;

        [Header("UI References")]
        [SerializeField] private TMP_Text mountainNameText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text highScoreText;
        [SerializeField] private TMP_Text lockText;
        [SerializeField] private Image thumbnailImage;
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;
        [SerializeField] private Button selectButton;
        [SerializeField] private Button backButton;

        // Index 0 = Free Ski, 1..N = mountains sorted by order
        private int _currentIndex = 0;
        private int _totalCount;

        private void Start()
        {
            _totalCount = 1 + (mountains != null ? mountains.Length : 0);

            leftButton?.onClick.AddListener(() => Navigate(-1));
            rightButton?.onClick.AddListener(() => Navigate(1));
            selectButton?.onClick.AddListener(OnSelect);
            backButton?.onClick.AddListener(OnBack);

            if (mountains != null)
                System.Array.Sort(mountains, (a, b) => a.order.CompareTo(b.order));

            RefreshDisplay();
        }

        private void Navigate(int direction)
        {
            _currentIndex = (_currentIndex + direction + _totalCount) % _totalCount;
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            if (_currentIndex == 0)
            {
                // Free Ski
                if (mountainNameText) mountainNameText.text = "Free Ski";
                if (descriptionText) descriptionText.text = "Random mountain — a new challenge every time!";
                if (highScoreText) highScoreText.text = $"Best: {SaveManager.Instance.GetHighScore("FreeSki")}";
                if (lockText) lockText.text = "";
                if (thumbnailImage) thumbnailImage.sprite = null;
                if (selectButton) selectButton.interactable = true;
            }
            else
            {
                var mountain = mountains[_currentIndex - 1];
                bool unlocked = IsUnlocked(mountain);

                if (mountainNameText) mountainNameText.text = mountain.mountainName;
                if (descriptionText) descriptionText.text = unlocked ? mountain.description : "";
                if (highScoreText) highScoreText.text = unlocked
                    ? $"Best: {SaveManager.Instance.GetHighScore(mountain.mountainName)}"
                    : "";
                if (lockText) lockText.text = unlocked
                    ? ""
                    : $"Score {mountain.unlockRequiresScore} on {mountain.unlockRequiresMap} to unlock";
                if (thumbnailImage) thumbnailImage.sprite = mountain.thumbnail;
                if (selectButton) selectButton.interactable = unlocked;
            }
        }

        private bool IsUnlocked(MountainDefinition mountain)
        {
            if (string.IsNullOrEmpty(mountain.unlockRequiresMap))
                return true;
            return SaveManager.Instance.GetHighScore(mountain.unlockRequiresMap) >= mountain.unlockRequiresScore;
        }

        private void OnSelect()
        {
            if (_currentIndex == 0)
            {
                // Free Ski — no seed
                GameManager.Instance.SetMap("FreeSki", null);
            }
            else
            {
                var mountain = mountains[_currentIndex - 1];
                GameManager.Instance.SetMap(mountain.mountainName, mountain.seed);
            }

            SceneFlowManager.Instance.LoadScene(SceneFlowManager.Scenes.GameScene);
        }

        private void OnBack()
        {
            SceneFlowManager.Instance.LoadScene(SceneFlowManager.Scenes.MainMenu);
        }
    }
}

