using System;

namespace Furtardew.Core
{
    /// <summary>Small, fast, serializable PRNG (xorshift32). State round-trips through save files.</summary>
    public sealed class XorShiftRandom : IRandomSource
    {
        private const uint FallbackSeed = 0x9E3779B9u;
        private const float FloatScale = 1f / 16777216f;
        private const int FloatShift = 8;

        private uint _state;

        public XorShiftRandom(uint seed)
        {
            _state = seed == 0 ? FallbackSeed : seed;
        }

        public uint State
        {
            get => _state;
            set => _state = value == 0 ? FallbackSeed : value;
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentException($"Empty range [{minInclusive}, {maxExclusive}).");
            }
            uint span = (uint)(maxExclusive - minInclusive);
            return minInclusive + (int)(NextUInt() % span);
        }

        public float Value01() => (NextUInt() >> FloatShift) * FloatScale;

        private uint NextUInt()
        {
            uint x = _state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            _state = x;
            return x;
        }
    }
}
