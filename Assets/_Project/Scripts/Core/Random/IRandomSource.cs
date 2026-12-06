namespace Furtardew.Core
{
    /// <summary>Injectable randomness so dice and simulation stay deterministic in tests and save/load.</summary>
    public interface IRandomSource
    {
        /// <summary>Uniform integer in [minInclusive, maxExclusive).</summary>
        int Range(int minInclusive, int maxExclusive);

        /// <summary>Uniform float in [0, 1).</summary>
        float Value01();
    }
}
