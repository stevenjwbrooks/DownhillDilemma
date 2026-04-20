using UnityEngine;
using DownhillDilemma.Core;

namespace DownhillDilemma.Data
{
    /// <summary>ScriptableObject defining a mountain's data, seed, and unlock requirements.</summary>
    [CreateAssetMenu(fileName = "NewMountain", menuName = "Downhill Dilemma/Mountain Definition")]
    public class MountainDefinition : ScriptableObject
    {
        public string MapKey;
        public string DisplayName;
        public int Seed;
        public string RequiresMapKey;
        public int RequiresRiderCount;
        public bool IsFreeSki;

        /// <summary>Returns true if this mountain is available to play based on SaveManager state.</summary>
        public bool IsUnlocked
        {
            get
            {
                // Always unlocked if no prerequisite
                if (string.IsNullOrEmpty(RequiresMapKey)) return true;

                if (SaveManager.Instance == null) return false;

                // Prerequisite mountain must be unlocked and the rider count threshold beaten
                bool prereqUnlocked = SaveManager.Instance.IsMountainUnlocked(RequiresMapKey);
                bool scoreReached = SaveManager.Instance.GetHighScore(RequiresMapKey) >= RequiresRiderCount;

                return prereqUnlocked && scoreReached;
            }
        }
    }
}
