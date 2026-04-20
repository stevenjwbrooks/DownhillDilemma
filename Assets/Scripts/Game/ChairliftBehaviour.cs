using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// MonoBehaviour managing a single chairlift: its queue, dispatch logic, and capacity rules.
    /// </summary>
    public class ChairliftBehaviour : MonoBehaviour
    {
        public const int DefaultCapacity = 5;

        public PlateauBehaviour ReceivesFrom;
        public PlateauBehaviour SendsTo;
        public AttachmentSlot Slot;

        [SerializeField] private TextMeshPro queueCountLabel;

        private readonly List<RiderBehaviour> queue = new();

        /// <summary>Fired when a rider is angered due to overcapacity.</summary>
        public event Action<RiderBehaviour> OnRiderAngered;

        /// <summary>Current number of riders in queue.</summary>
        public int QueueCount => queue.Count;

        /// <summary>Effective capacity, doubled if a DoubleChair attachment is equipped.</summary>
        public int EffectiveCapacity
        {
            get
            {
                bool hasDoubleChair = Slot?.Equipped != null && Slot.Equipped.IsDoubleChair;
                return hasDoubleChair ? DefaultCapacity * 2 : DefaultCapacity;
            }
        }

        /// <summary>True when the queue has exceeded its effective capacity.</summary>
        public bool IsOverCapacity => queue.Count > EffectiveCapacity;

        private void Update()
        {
            UpdateQueueLabel();
        }

        /// <summary>
        /// Tries to enqueue a rider. If over capacity, the rider is angered immediately.
        /// </summary>
        public bool TryEnqueue(RiderBehaviour rider)
        {
            if (queue.Contains(rider)) return false;

            queue.Add(rider);

            if (IsOverCapacity)
            {
                OnRiderAngered?.Invoke(rider);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Dispatches the next rider from the queue, sorted by Excitement descending.
        /// Returns null if the queue is empty.
        /// </summary>
        public RiderBehaviour Dispatch()
        {
            if (queue.Count == 0) return null;

            queue.Sort((a, b) => b.Excitement.CompareTo(a.Excitement));
            RiderBehaviour rider = queue[0];
            queue.RemoveAt(0);
            UpdateQueueLabel();
            return rider;
        }

        private void UpdateQueueLabel()
        {
            if (queueCountLabel != null)
                queueCountLabel.text = queue.Count.ToString();
        }
    }
}
