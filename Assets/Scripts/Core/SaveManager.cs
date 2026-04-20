using UnityEngine;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Persistent singleton that wraps PlayerPrefs. All reads and writes go through this class.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        private const string PrefixHighScore = "hs_";
        private const string PrefixUnlock = "unlock_";
        private const string KeyAdRemoved = "adRemoved";
        private const string PrefixVolume = "vol_";

        public static SaveManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>Returns the stored high score for a given map key.</summary>
        public int GetHighScore(string mapKey)
        {
            return PlayerPrefs.GetInt(PrefixHighScore + mapKey, 0);
        }

        /// <summary>Writes a high score for a given map key.</summary>
        public void SetHighScore(string mapKey, int score)
        {
            PlayerPrefs.SetInt(PrefixHighScore + mapKey, score);
            PlayerPrefs.Save();
        }

        /// <summary>Returns whether a mountain has been unlocked.</summary>
        public bool IsMountainUnlocked(string mapKey)
        {
            return PlayerPrefs.GetInt(PrefixUnlock + mapKey, 0) == 1;
        }

        /// <summary>Marks a mountain as unlocked.</summary>
        public void UnlockMountain(string mapKey)
        {
            PlayerPrefs.SetInt(PrefixUnlock + mapKey, 1);
            PlayerPrefs.Save();
        }

        /// <summary>Returns whether ad removal has been purchased.</summary>
        public bool IsAdRemovalPurchased()
        {
            return PlayerPrefs.GetInt(KeyAdRemoved, 0) == 1;
        }

        /// <summary>Marks ad removal as purchased.</summary>
        public void SetAdRemovalPurchased()
        {
            PlayerPrefs.SetInt(KeyAdRemoved, 1);
            PlayerPrefs.Save();
        }

        /// <summary>Returns a saved volume value (0–1) for a given key: "master", "music", "sfx".</summary>
        public float GetVolume(string key)
        {
            return PlayerPrefs.GetFloat(PrefixVolume + key, 1f);
        }

        /// <summary>Saves a volume value (0–1) for a given key.</summary>
        public void SetVolume(string key, float val)
        {
            PlayerPrefs.SetFloat(PrefixVolume + key, val);
            PlayerPrefs.Save();
        }
    }
}
