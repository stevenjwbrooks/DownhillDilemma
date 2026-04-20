using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DownhillDilemma.Core;
using DownhillDilemma.Data;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// On a configurable timer, presents 2–3 random attachment offers using SeededRandom.
    /// Fires OnOfferReady when offers are available; accepts the player's chosen pick.
    /// </summary>
    public class UpgradeOfferManager : MonoBehaviour
    {
        private const int MinOfferCount = 2;
        private const int MaxOfferCount = 3;
        private const float DefaultOfferInterval = 120f;

        [SerializeField] private List<AttachmentDefinition> availableAttachments;

        private SeededRandom rng;
        private float offerInterval = DefaultOfferInterval;

        /// <summary>Fired when a new set of upgrade offers is ready. Argument is the list of choices.</summary>
        public event Action<List<AttachmentDefinition>> OnOfferReady;

        /// <summary>Injects the seeded RNG and starts the offer timer.</summary>
        public void Initialize(SeededRandom seededRandom)
        {
            rng = seededRandom;
            StartCoroutine(OfferLoop());
        }

        /// <summary>Sets the interval between upgrade offers (in seconds).</summary>
        public void SetOfferInterval(float intervalSeconds)
        {
            offerInterval = intervalSeconds;
        }

        /// <summary>Called by the player when they choose an offer. Adds the chosen attachment to inventory.</summary>
        public void AcceptOffer(AttachmentDefinition chosen)
        {
            if (chosen == null) return;
            InventoryManager.Instance?.AddItem(InventoryItem.CreateAttachment(chosen));
        }

        private IEnumerator OfferLoop()
        {
            while (true)
            {
                yield return new WaitForSeconds(offerInterval);

                if (availableAttachments == null || availableAttachments.Count == 0) continue;

                List<AttachmentDefinition> pool = new(availableAttachments);
                rng?.Shuffle(pool);

                int count = rng != null ? rng.Range(MinOfferCount, MaxOfferCount + 1) : MinOfferCount;
                count = Mathf.Min(count, pool.Count);

                List<AttachmentDefinition> offers = pool.GetRange(0, count);
                OnOfferReady?.Invoke(offers);
            }
        }
    }
}
