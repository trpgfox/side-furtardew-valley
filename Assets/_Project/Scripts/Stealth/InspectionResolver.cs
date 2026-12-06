using System.Collections.Generic;
using Furtardew.Items;
using Furtardew.Survival;

namespace Furtardew.Stealth
{
    /// <summary>
    /// Locker inspection rules (관물대 검열). The inspector hound smells the locker's total contraband
    /// scent minus concealers. Fully masked → pass; otherwise a Stealth check with DC rising per unmasked scent.
    /// </summary>
    public static class InspectionResolver
    {
        public static ScentProfile Evaluate(Inventory locker)
        {
            int raw = 0;
            int conceal = 0;
            int contraband = 0;
            for (int i = 0; i < locker.SlotCount; i++)
            {
                ItemStack stack = locker[i];
                if (stack.IsEmpty)
                {
                    continue;
                }
                if (stack.Item.IsContraband)
                {
                    raw += stack.Item.Scent * stack.Count;
                    contraband += stack.Count;
                }
                conceal += stack.Item.ConcealPower * stack.Count;
            }
            return new ScentProfile(raw, conceal, contraband);
        }

        public static int GetDifficulty(ScentProfile scent, InspectionConfigSO config, int extraDifficulty)
        {
            int baseDc = config.ConcealCheck != null ? config.ConcealCheck.Difficulty : 0;
            return baseDc + scent.NetScent / config.ScentPerDifficultyStep + extraDifficulty;
        }

        /// <summary>Runs the inspection, confiscates on failure and applies stat penalties.</summary>
        public static InspectionReport Resolve(
            Inventory locker,
            InspectionConfigSO config,
            SkillCheckService checks,
            PlayerStats stats,
            int extraDifficulty)
        {
            ScentProfile scent = Evaluate(locker);
            var confiscated = new List<ItemStack>();

            if (!scent.HasContraband)
            {
                stats.Modify(StatType.Suspicion, -config.SuspicionReliefOnClean);
                return new InspectionReport(InspectionOutcome.Clean, scent, null, confiscated, 0);
            }
            if (scent.NetScent == 0)
            {
                return new InspectionReport(InspectionOutcome.Concealed, scent, null, confiscated, 0);
            }

            SkillCheckRequest request = config.ConcealCheck.ToRequest()
                .WithDifficulty(GetDifficulty(scent, config, extraDifficulty));
            SkillCheckResult check = checks.Roll(request);

            if (check.IsSuccess)
            {
                stats.Modify(StatType.Suspicion, -config.SuspicionReliefOnBluff);
                return new InspectionReport(InspectionOutcome.Bluffed, scent, check, confiscated, 0);
            }

            locker.RemoveWhere(IsContraband, confiscated);
            bool redHanded = check.Outcome == SkillCheckOutcome.CriticalFailure;
            int brigDays = redHanded ? config.BrigDaysOnCriticalFailure : config.BrigDaysOnCaught;
            stats.Modify(StatType.Suspicion, config.SuspicionOnCaught);
            stats.Modify(StatType.Sanity, -config.SanityOnCaught);
            stats.SendToBrig(brigDays);
            InspectionOutcome outcome = redHanded ? InspectionOutcome.CaughtRedHanded : InspectionOutcome.Caught;
            return new InspectionReport(outcome, scent, check, confiscated, brigDays);
        }

        private static bool IsContraband(ItemDataSO item) => item.IsContraband;
    }
}
