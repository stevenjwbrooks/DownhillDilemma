using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using DownhillDilemma.Core;
using DownhillDilemma.Data;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Manages the mountain selection carousel via UI Toolkit. Evaluates unlock states and handles navigation.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class ModeSelectionController : MonoBehaviour
    {
        [SerializeField] private List<MountainDefinition> mountains;
        [SerializeField] private VisualTreeAsset cardTemplate;

        private readonly List<MountainCardUI> spawnedCards = new();
        private int currentIndex;

        private VisualElement cardContainer;
        private Button leftArrow;
        private Button rightArrow;

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            cardContainer = root.Q<VisualElement>("card-container");
            leftArrow = root.Q<Button>("left-arrow");
            rightArrow = root.Q<Button>("right-arrow");

            leftArrow.clicked += ScrollLeft;
            rightArrow.clicked += ScrollRight;

            root.Q<Button>("back-button").clicked += OnBackPressed;

            BuildCards();
            UpdateArrows();
        }

        /// <summary>Triggers game load for the given mountain definition.</summary>
        public void SelectMountain(MountainDefinition mountain)
        {
            int? seed = mountain.IsFreeSki ? null : (int?)mountain.Seed;
            SceneFlowManager.Instance.LoadGame(seed);
        }

        /// <summary>Scrolls the carousel one step to the left.</summary>
        public void ScrollLeft()
        {
            if (currentIndex <= 0) return;
            currentIndex--;
            FocusCard(currentIndex);
            UpdateArrows();
        }

        /// <summary>Scrolls the carousel one step to the right.</summary>
        public void ScrollRight()
        {
            if (currentIndex >= spawnedCards.Count - 1) return;
            currentIndex++;
            FocusCard(currentIndex);
            UpdateArrows();
        }

        private void OnBackPressed()
        {
            SceneFlowManager.Instance.LoadMainMenu();
        }

        private void BuildCards()
        {
            if (cardContainer == null || cardTemplate == null || mountains == null) return;

            cardContainer.Clear();
            spawnedCards.Clear();

            foreach (var mountain in mountains)
            {
                var card = new MountainCardUI(cardTemplate);
                card.Bind(mountain, mountain.IsUnlocked, SelectMountain);
                spawnedCards.Add(card);
                cardContainer.Add(card);
            }

            FocusCard(0);
        }

        private void FocusCard(int index)
        {
            for (int i = 0; i < spawnedCards.Count; i++)
            {
                if (i == index) spawnedCards[i].RemoveFromClassList("hidden");
                else spawnedCards[i].AddToClassList("hidden");
            }
        }

        private void UpdateArrows()
        {
            leftArrow?.SetEnabled(currentIndex > 0);
            rightArrow?.SetEnabled(currentIndex < spawnedCards.Count - 1);
        }
    }
}
