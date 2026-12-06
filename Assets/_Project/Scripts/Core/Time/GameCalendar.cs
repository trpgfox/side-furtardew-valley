namespace Furtardew.Core
{
    /// <summary>
    /// Calendar constants. A game day starts at reveille (06:00) and is measured as minute offsets
    /// from that point, so the night shift past midnight still belongs to the same game day.
    /// </summary>
    public static class GameCalendar
    {
        public const int MinutesPerHour = 60;
        public const int HoursPerDay = 24;
        public const int MinutesPerDay = MinutesPerHour * HoursPerDay;
        public const int DaysPerSeason = 28;
        public const int SeasonsPerYear = 4;
        public const int DaysPerYear = DaysPerSeason * SeasonsPerYear;
        public const int DaysPerWeek = 7;
        public const int DayStartHour = 6;
        public const int DayStartClockMinute = DayStartHour * MinutesPerHour;

        /// <summary>Converts a wall-clock time to minutes since reveille.</summary>
        public static int ClockToOffset(int hour, int minute)
        {
            int clock = hour * MinutesPerHour + minute;
            return (clock - DayStartClockMinute + MinutesPerDay) % MinutesPerDay;
        }

        /// <summary>Converts minutes since reveille to minutes since midnight.</summary>
        public static int OffsetToClock(int offset) => (offset + DayStartClockMinute) % MinutesPerDay;
    }
}
