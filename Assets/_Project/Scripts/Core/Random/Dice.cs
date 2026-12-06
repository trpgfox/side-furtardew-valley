namespace Furtardew.Core
{
    public static class Dice
    {
        public const int D6Sides = 6;

        public static int RollD6(IRandomSource random) => random.Range(1, D6Sides + 1);

        /// <summary>Rolls a d100 (1..100) for percentage gates.</summary>
        public static bool RollPercent(IRandomSource random, int chancePercent) => random.Range(0, 100) < chancePercent;
    }
}
