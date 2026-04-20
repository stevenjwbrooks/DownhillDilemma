using System;

namespace DownhillDilemma.Core
{
    /// <summary>
    /// Deterministic random number generator wrapper.
    /// All gameplay RNG must use this to ensure seeded maps are reproducible.
    /// </summary>
    public class SeededRandom
    {
        private readonly System.Random _random;

        public int Seed { get; }

        public SeededRandom(int seed)
        {
            Seed = seed;
            _random = new System.Random(seed);
        }

        /// <summary>Creates an unseeded (time-based) instance for Free Ski.</summary>
        public SeededRandom()
        {
            Seed = Environment.TickCount;
            _random = new System.Random(Seed);
        }

        /// <summary>Returns a random int in [0, max).</summary>
        public int Next(int max) => _random.Next(max);

        /// <summary>Returns a random int in [min, max).</summary>
        public int Next(int min, int max) => _random.Next(min, max);

        /// <summary>Returns a random float in [0, 1).</summary>
        public float NextFloat() => (float)_random.NextDouble();

        /// <summary>Returns a random float in [min, max).</summary>
        public float NextFloat(float min, float max) => min + (max - min) * NextFloat();

        /// <summary>Returns true with the given probability [0..1].</summary>
        public bool Chance(float probability) => NextFloat() < probability;
    }
}

