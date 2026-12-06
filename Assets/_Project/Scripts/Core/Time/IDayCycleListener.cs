namespace Furtardew.Core
{
    /// <summary>
    /// Ordered day-boundary simulation step. Unlike event channels (fire-and-forget, unordered),
    /// listeners run in ascending <see cref="DayCycleOrder"/> so e.g. crops grow before inspections roll.
    /// </summary>
    public interface IDayCycleListener
    {
        int DayCycleOrder { get; }

        void OnDayEnding(in DayEndContext context);

        void OnDayStarted(GameTime now);
    }

    public static class DayCycleOrders
    {
        public const int Farming = 100;
        public const int Survival = 200;
        public const int Factions = 300;
        public const int Stealth = 400;
        public const int Default = 1000;
    }
}
