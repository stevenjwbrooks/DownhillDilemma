using UnityEngine;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Carries game session configuration (selected map, seed) between scenes.
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        public string SelectedMapName { get; private set; }
        public int? Seed { get; private set; }

        /// <summary>
        /// Call before loading GameScene to set the current map.
        /// Pass null seed for Free Ski (random).
        /// </summary>
        public void SetMap(string mapName, int? seed)
        {
            SelectedMapName = mapName;
            Seed = seed;
        }
    }
}

