using Furtardew.Core;
using Furtardew.Items;
using Furtardew.Survival;
using UnityEngine;

namespace Furtardew.Farming
{
    /// <summary>Stateless harvest / quota rules, separated from the scene adapter for testing.</summary>
    public static class FarmingRules
    {
        /// <summary>
        /// Harvests a cell. Quota crops on official plots go to the quota unless the player attempts to skim
        /// (Dexterity check vs. DC + surveillance). Everything else goes to the pockets.
        /// </summary>
        public static HarvestReport Harvest(
            FarmGrid grid,
            Vector2Int cell,
            bool attemptSkim,
            int surveillanceModifier,
            FarmingConfigSO config,
            QuotaLedger ledger,
            Inventory pockets,
            SkillCheckService checks,
            PlayerStats stats,
            IRandomSource random)
        {
            if (!grid.TryGetPlot(cell, out FarmPlot plot))
            {
                return HarvestReport.Failed(FarmActionResult.NotArable);
            }
            FarmZone zone = plot.Zone;

            FarmActionResult result = grid.Harvest(cell, random, out CropDataSO crop, out int yield);
            if (result != FarmActionResult.Ok)
            {
                return HarvestReport.Failed(result);
            }

            ItemDataSO produce = crop.HarvestItem;
            bool isQuotaHarvest = zone == FarmZone.Official && crop.IsQuotaCrop;
            if (!isQuotaHarvest)
            {
                int overflowAll = pockets.Add(produce, yield);
                return new HarvestReport(FarmActionResult.Ok, crop, yield, 0, yield - overflowAll, overflowAll, null);
            }

            int toPocket = 0;
            SkillCheckResult check = null;
            if (attemptSkim && config.SkimCheck != null)
            {
                check = checks.Roll(config.SkimCheck.ToRequest(surveillanceModifier));
                switch (check.Outcome)
                {
                    case SkillCheckOutcome.CriticalSuccess:
                        toPocket = yield;
                        break;
                    case SkillCheckOutcome.Success:
                        toPocket = Mathf.Min(yield, config.MaxSkimPerHarvest);
                        break;
                    case SkillCheckOutcome.Failure:
                        stats.Modify(StatType.Suspicion, config.SkimFailSuspicion);
                        break;
                    case SkillCheckOutcome.CriticalFailure:
                        stats.Modify(StatType.Suspicion, config.SkimCriticalFailSuspicion);
                        break;
                }
            }

            int overflow = toPocket > 0 ? pockets.Add(produce, toPocket) : 0;
            int pocketed = toPocket - overflow;
            int submitted = yield - pocketed;
            ledger.Submit(submitted);
            return new HarvestReport(FarmActionResult.Ok, crop, yield, submitted, pocketed, 0, check);
        }

        /// <summary>End-of-day punishment (기합) for a missed quota. Returns the shortfall.</summary>
        public static int ApplyQuotaShortfall(QuotaLedger ledger, FarmingConfigSO config, PlayerStats stats)
        {
            int shortfall = ledger.Shortfall;
            if (shortfall <= 0)
            {
                return 0;
            }
            stats.Modify(StatType.Health, -config.ShortfallHealthPenalty);
            stats.Modify(StatType.Sanity, -shortfall * config.ShortfallSanityPenaltyPerUnit);
            stats.Modify(StatType.Suspicion, config.ShortfallSuspicion);
            return shortfall;
        }

        /// <summary>Official plots are worked only in sanctioned phases; hidden plots also during sneak phases.</summary>
        public static bool IsWorkAllowed(FarmZone zone, DayPhaseSO phase)
        {
            if (phase.Allows(ActivityFlags.Farming))
            {
                return true;
            }
            return zone == FarmZone.Hidden && phase.Allows(ActivityFlags.Sneak);
        }
    }
}
