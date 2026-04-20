using UnityEngine;

namespace DownhillDilemma.Data
{
    /// <summary>
    /// Defines a mountain map: name, seed, difficulty, unlock requirements.
    /// </summary>
    [CreateAssetMenu(fileName = "NewMountain", menuName = "DownhillDilemma/Mountain Definition")]
    public class MountainDefinition : ScriptableObject
    {
        public string mountainName;
        public int seed;
        [Tooltip("Display order in the carousel (0 = first seeded map)")]
        public int order;
        [Tooltip("Map name of the mountain that must be beaten to unlock this one. Empty = unlocked by default.")]
        public string unlockRequiresMap;
        [Tooltip("Minimum high score on the required map to unlock this one.")]
        public int unlockRequiresScore;
        [Tooltip("Optional thumbnail for mode selection carousel.")]
        public Sprite thumbnail;
        [TextArea]
        public string description;
    }
}

