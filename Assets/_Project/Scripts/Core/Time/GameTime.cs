using System;
using UnityEngine;

namespace Furtardew.Core
{
    /// <summary>Immutable point in game time: absolute day index + minutes since reveille.</summary>
    [Serializable]
    public struct GameTime : IEquatable<GameTime>
    {
        [SerializeField] private int _day;
        [SerializeField] private int _minute;

        public GameTime(int day, int minute)
        {
            _day = day;
            _minute = minute;
        }

        /// <summary>Absolute 0-based day index since the campaign started.</summary>
        public int Day => _day;

        /// <summary>Minutes elapsed since reveille (06:00) of <see cref="Day"/>.</summary>
        public int Minute => _minute;

        public Season Season => (Season)(_day / GameCalendar.DaysPerSeason % GameCalendar.SeasonsPerYear);
        public int DayOfSeason => _day % GameCalendar.DaysPerSeason + 1;
        public int Year => _day / GameCalendar.DaysPerYear + 1;
        public int DayOfWeek => _day % GameCalendar.DaysPerWeek;
        public int ClockHour => GameCalendar.OffsetToClock(_minute) / GameCalendar.MinutesPerHour;
        public int ClockMinute => GameCalendar.OffsetToClock(_minute) % GameCalendar.MinutesPerHour;

        public bool Equals(GameTime other) => _day == other._day && _minute == other._minute;
        public override bool Equals(object obj) => obj is GameTime other && Equals(other);
        public override int GetHashCode() => (_day * 397) ^ _minute;
        public static bool operator ==(GameTime a, GameTime b) => a.Equals(b);
        public static bool operator !=(GameTime a, GameTime b) => !a.Equals(b);

        public override string ToString() => $"Y{Year} {Season} D{DayOfSeason:00} {ClockHour:00}:{ClockMinute:00}";
    }
}
