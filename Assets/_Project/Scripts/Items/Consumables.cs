using Furtardew.Survival;

namespace Furtardew.Items
{
    public static class Consumables
    {
        /// <summary>Eats/uses one <paramref name="item"/> from <paramref name="inventory"/> and applies its effects.</summary>
        public static bool TryConsume(Inventory inventory, ItemDataSO item, PlayerStats stats)
        {
            if (item == null || !item.IsConsumable || !inventory.TryRemove(item, 1))
            {
                return false;
            }
            Apply(item, stats);
            return true;
        }

        public static void Apply(ItemDataSO item, PlayerStats stats)
        {
            if (item.Nutrition != NutritionQuality.None)
            {
                stats.RecordMeal(item.Nutrition);
            }
            stats.Modify(StatType.Health, item.HealthRestore);
            stats.Modify(StatType.Sanity, item.SanityRestore);
            stats.Modify(StatType.Suspicion, item.SuspicionChange);
            if (item.IsStimulant)
            {
                stats.ApplyStimulant();
            }
        }
    }
}
