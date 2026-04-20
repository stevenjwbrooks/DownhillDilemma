using System.Collections.Generic;
using UnityEngine;
using DownhillDilemma.Data;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// Player inventory: holds chairlifts and attachment items.
    /// Lives on GameScene; not a persistent singleton.
    /// </summary>
    public class Inventory : MonoBehaviour
    {
        public static Inventory Instance { get; private set; }

        [Header("Starting Items")]
        [SerializeField] private int startingChairlifts = 2;

        public int ChairliftCount { get; private set; }
        public List<AttachmentDefinition> Attachments { get; private set; } = new();

        public event System.Action OnChanged;

        private void Awake()
        {
            Instance = this;
            ChairliftCount = startingChairlifts;
        }

        // --- Chairlifts ---
        public bool TakeChairlift()
        {
            if (ChairliftCount <= 0) return false;
            ChairliftCount--;
            OnChanged?.Invoke();
            return true;
        }

        public void ReturnChairlift()
        {
            ChairliftCount++;
            OnChanged?.Invoke();
        }

        // --- Attachments ---
        public void AddAttachment(AttachmentDefinition def)
        {
            Attachments.Add(def);
            OnChanged?.Invoke();
        }

        public bool RemoveAttachment(AttachmentDefinition def)
        {
            bool removed = Attachments.Remove(def);
            if (removed) OnChanged?.Invoke();
            return removed;
        }

        public bool HasAttachment(AttachmentDefinition def) => Attachments.Contains(def);
    }
}

