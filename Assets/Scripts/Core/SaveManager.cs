using UnityEngine;
using System.Collections.Generic;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Wraps PlayerPrefs for game save data: high scores, unlocks, cosmetics, ad-free flag.
    /// </summary>
    public class SaveManager : Singleton<SaveManager>
    {
        private const string AdFreeKey = "AdFree";
        private const string CoinsKey = "Coins";
        private const string UnlockedCosmeticsKey = "UnlockedCosmetics";

        // --- Ad Free ---
        public bool IsAdFree()
        {
            return PlayerPrefs.GetInt(AdFreeKey, 0) == 1;
        }

        public void SetAdFree(bool value)
        {
            PlayerPrefs.SetInt(AdFreeKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }

        // --- Coins ---
        public int GetCoins() => PlayerPrefs.GetInt(CoinsKey, 0);

        public void SetCoins(int value)
        {
            PlayerPrefs.SetInt(CoinsKey, Mathf.Max(0, value));
            PlayerPrefs.Save();
        }

        // --- High Scores (per map) ---
        public int GetHighScore(string mapName)
        {
            return PlayerPrefs.GetInt($"HighScore_{mapName}", 0);
        }

        public bool TrySetHighScore(string mapName, int score)
        {
            int current = GetHighScore(mapName);
            if (score > current)
            {
                PlayerPrefs.SetInt($"HighScore_{mapName}", score);
                PlayerPrefs.Save();
                return true;
            }
            return false;
        }

        // --- Unlocked Cosmetics ---
        public List<string> GetUnlockedCosmetics()
        {
            string json = PlayerPrefs.GetString(UnlockedCosmeticsKey, "");
            if (string.IsNullOrEmpty(json)) return new List<string>();
            var wrapper = JsonUtility.FromJson<StringListWrapper>(json);
            return wrapper?.items ?? new List<string>();
        }

        public void UnlockCosmetic(string cosmeticId)
        {
            var list = GetUnlockedCosmetics();
            if (!list.Contains(cosmeticId))
            {
                list.Add(cosmeticId);
                var wrapper = new StringListWrapper { items = list };
                PlayerPrefs.SetString(UnlockedCosmeticsKey, JsonUtility.ToJson(wrapper));
                PlayerPrefs.Save();
            }
        }

        public bool IsCosmeticUnlocked(string cosmeticId)
        {
            return GetUnlockedCosmetics().Contains(cosmeticId);
        }

        [System.Serializable]
        private class StringListWrapper
        {
            public List<string> items = new List<string>();
        }
    }
}

