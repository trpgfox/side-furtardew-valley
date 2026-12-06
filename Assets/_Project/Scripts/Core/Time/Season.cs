using System;

namespace Furtardew.Core
{
    public enum Season
    {
        Spring = 0,
        Summer = 1,
        Autumn = 2,
        Winter = 3,
    }

    [Flags]
    public enum SeasonMask
    {
        None = 0,
        Spring = 1 << Season.Spring,
        Summer = 1 << Season.Summer,
        Autumn = 1 << Season.Autumn,
        Winter = 1 << Season.Winter,
        All = Spring | Summer | Autumn | Winter,
    }

    public static class SeasonExtensions
    {
        public static SeasonMask ToMask(this Season season) => (SeasonMask)(1 << (int)season);

        public static bool Contains(this SeasonMask mask, Season season) => (mask & season.ToMask()) != 0;
    }
}
