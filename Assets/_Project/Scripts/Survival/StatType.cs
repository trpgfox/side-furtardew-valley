using System;

namespace Furtardew.Survival
{
    public enum StatType
    {
        Health = 0,     // 체력 / 영양
        Sanity = 1,     // 정신력 / 본능 억제
        Suspicion = 2,  // 의심도
    }

    [Flags]
    public enum StatusEffects
    {
        None = 0,
        Malnourished = 1 << 0,  // 영양실조
        Exhausted = 1 << 1,     // 탈진 (기절, 동면 저항 실패)
        Hibernating = 1 << 2,   // 동면 졸음
        InBrig = 1 << 3,        // 영창 수감 중
        Frenzied = 1 << 4,      // 본능 폭주
    }

    public enum NutritionQuality
    {
        None = 0,
        Gruel = 1,   // 짬밥 (강냉이 죽)
        Normal = 2,
        Rich = 3,    // 고단백 / 특식
    }

    [Serializable]
    public struct StatChange
    {
        public StatType Stat;
        public int Previous;
        public int Current;
        public int Max;

        public StatChange(StatType stat, int previous, int current, int max)
        {
            Stat = stat;
            Previous = previous;
            Current = current;
            Max = max;
        }

        public int Delta => Current - Previous;
    }
}
