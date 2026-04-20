using System.Collections.Generic;
using UnityEngine;
using DownhillDilemma.Data;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Singleton managing the player's inventory of chairlift tokens and attachments.
    /// Starts with 2 chairlift tokens.
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        private const int StartingChairliftTokens = 2;

        public static InventoryManager Instance { get; private set; }

        [SerializeField] private ChairliftBehaviour chairliftPrefab;

        private readonly List<InventoryItem> items = new();

        /// <summary>All current inventory items.</summary>
        public IReadOnlyList<InventoryItem> Items => items;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            for (int i = 0; i < StartingChairliftTokens; i++)
                items.Add(InventoryItem.CreateChairliftToken());
        }

        /// <summary>Adds an item to the inventory.</summary>
        public void AddItem(InventoryItem item)
        {
            items.Add(item);
        }

        /// <summary>Removes an item from the inventory. Returns true if found and removed.</summary>
        public bool RemoveItem(InventoryItem item)
        {
            return items.Remove(item);
        }

        /// <summary>Places a chairlift between two plateaus, consuming a chairlift token from inventory.</summary>
        public void PlaceChairlift(PlateauBehaviour from, PlateauBehaviour to)
        {
            InventoryItem token = items.Find(i => i.ItemType == InventoryItemType.ChairliftToken);
            if (token == null)
            {
                Debug.LogWarning("[InventoryManager] No chairlift tokens available.");
                return;
            }

            items.Remove(token);

            if (chairliftPrefab == null) return;

            ChairliftBehaviour lift = Instantiate(chairliftPrefab, from.transform.position, Quaternion.identity);
            lift.ReceivesFrom = from;
            lift.SendsTo = to;
            lift.Slot = new AttachmentSlot(AttachmentTargetType.Chairlift);
            from.Data.PlacedChairlifts.Add(lift);

            GondolaAnimator gondola = lift.GetComponent<GondolaAnimator>();
            gondola?.SetEndpoints(from.transform.position, to.transform.position);
        }

        /// <summary>Recalls a placed chairlift, returning a token to the inventory.</summary>
        public void RecallChairlift(ChairliftBehaviour chairlift)
        {
            if (chairlift == null) return;

            chairlift.ReceivesFrom?.Data.PlacedChairlifts.Remove(chairlift);
            items.Add(InventoryItem.CreateChairliftToken());
            Destroy(chairlift.gameObject);
        }
    }
}
