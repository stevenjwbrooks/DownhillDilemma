using System.Collections.Generic;
using UnityEngine;
using DownhillDilemma.Core;
using DownhillDilemma.Data;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// Periodically offers the player a choice of 2–3 random attachments.
    /// Uses SeededRandom for deterministic offers on seeded maps.
    /// </summary>
    public class UpgradeOfferManager : MonoBehaviour
    {
        public static UpgradeOfferManager Instance { get; private set; }

        [Header("Config")]
        [SerializeField] private float offerInterval = 60f;
        [SerializeField] private int choicesPerOffer = 3;
        [SerializeField] private List<AttachmentDefinition> masterPool = new();

        public event System.Action<List<AttachmentDefinition>> OnOfferPresented;
        public event System.Action OnOfferDismissed;

        private SeededRandom _rng;
        private float _timer;
        private bool _offerActive;

        private void Awake() => Instance = this;

        public void Initialize(SeededRandom rng)
        {
            _rng = rng;
            _timer = 0f;
        }

        public void SetOfferInterval(float interval) => offerInterval = Mathf.Max(10f, interval);

        private void Update()
        {
            if (_rng == null || _offerActive) return;
            if (SatisfactionManager.Instance != null && SatisfactionManager.Instance.IsGameOver) return;

            _timer += Time.deltaTime;
            if (_timer >= offerInterval)
            {
                _timer = 0f;
                PresentOffer();
            }
        }

        private void PresentOffer()
        {
            if (masterPool.Count == 0) return;

            var choices = new List<AttachmentDefinition>();
            var used = new HashSet<int>();

            int count = Mathf.Min(choicesPerOffer, masterPool.Count);
            while (choices.Count < count)
            {
                int idx = _rng.Next(masterPool.Count);
                if (used.Add(idx))
                    choices.Add(masterPool[idx]);
            }

            _offerActive = true;
            Time.timeScale = 0f; // pause during selection
            OnOfferPresented?.Invoke(choices);
        }

        /// <summary>Called by UI when player picks an upgrade.</summary>
        public void SelectUpgrade(AttachmentDefinition chosen)
        {
            Inventory.Instance.AddAttachment(chosen);
            DismissOffer();
        }

        public void DismissOffer()
        {
            _offerActive = false;
            Time.timeScale = 1f;
            OnOfferDismissed?.Invoke();
        }
    }
}

