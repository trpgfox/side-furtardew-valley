using System;

namespace Furtardew.Core
{
    /// <summary>Stable semantic identity of a schedule block. Systems key behaviour off this, not asset names.</summary>
    public enum DayPhaseType
    {
        Reveille = 0,       // 기상 / 아침 점호
        FarmLabor = 1,      // 오전 부업밭 노역
        Meal = 2,           // 식사
        Duty = 3,           // 오후 보직 작업
        FreeTime = 4,       // 개인 정비 / 내무반 정치
        SelfCriticism = 5,  // 생활총화 & 관물대 검열
        LightsOut = 6,      // 소등 / 불침번 순찰
        Night = 7,          // 심야
    }

    /// <summary>What the player may openly do during a phase. Anything else is a violation if observed.</summary>
    [Flags]
    public enum ActivityFlags
    {
        None = 0,
        Farming = 1 << 0,
        Crafting = 1 << 1,
        Tribute = 1 << 2,
        Trade = 1 << 3,
        Eat = 1 << 4,
        Rest = 1 << 5,
        Sneak = 1 << 6,
    }

    public enum SurveillanceLevel
    {
        None = 0,
        Low = 1,
        Normal = 2,
        High = 3,
        Lockdown = 4,
    }

    public static class SurveillanceLevelExtensions
    {
        private const int NoneModifier = -2;
        private const int LowModifier = 0;
        private const int NormalModifier = 1;
        private const int HighModifier = 3;
        private const int LockdownModifier = 5;

        /// <summary>DC adjustment applied to covert skill checks attempted under this surveillance level.</summary>
        public static int DifficultyModifier(this SurveillanceLevel level)
        {
            switch (level)
            {
                case SurveillanceLevel.None: return NoneModifier;
                case SurveillanceLevel.Low: return LowModifier;
                case SurveillanceLevel.Normal: return NormalModifier;
                case SurveillanceLevel.High: return HighModifier;
                case SurveillanceLevel.Lockdown: return LockdownModifier;
                default: return NormalModifier;
            }
        }
    }

    public enum DayEndReason
    {
        Slept = 0,
        PassedOut = 1,
        Jailed = 2,
    }

    /// <summary>Payload delivered to day-cycle listeners just before the calendar rolls over.</summary>
    [Serializable]
    public struct DayEndContext
    {
        public GameTime Time;
        public DayEndReason Reason;

        public DayEndContext(GameTime time, DayEndReason reason)
        {
            Time = time;
            Reason = reason;
        }

        public int Day => Time.Day;
        public Season Season => Time.Season;
        public Season NextDaySeason => new GameTime(Time.Day + 1, 0).Season;
    }
}
