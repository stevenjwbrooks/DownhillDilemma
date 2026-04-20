using System;
using System.Collections.Generic;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Deterministic RNG wrapper around System.Random. All game randomness must go through GameManager.Instance.Rng.
    /// Not thread-safe — keep usage on the main thread.
    /// </summary>
    public class SeededRandom
    {
        private readonly Random random;

        public SeededRandom(int seed)
        {
            random = new Random(seed);
        }

        /// <summary>Returns a random integer in [min, max).</summary>
        public int Range(int min, int max)
        {
            return random.Next(min, max);
        }

        /// <summary>Returns a random float in [min, max).</summary>
        public float Range(float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }

        /// <summary>Returns a random element from the list.</summary>
        public T Pick<T>(IList<T> list)
        {
            if (list == null || list.Count == 0)
                throw new ArgumentException("Cannot pick from null or empty list.", nameof(list));

            return list[random.Next(0, list.Count)];
        }

        /// <summary>Shuffles the list in place using Fisher–Yates.</summary>
        public void Shuffle<T>(IList<T> list)
        {
            if (list == null) return;

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
