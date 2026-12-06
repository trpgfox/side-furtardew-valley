using System.Collections.Generic;
using Furtardew.Core;

namespace Furtardew.Survival
{
    /// <summary>
    /// TRPG rule: 2d6 + modifiers ≥ DC. Double six always succeeds, double one always fails.
    /// </summary>
    public static class SkillCheck
    {
        public const int CriticalFace = Dice.D6Sides;
        public const int FumbleFace = 1;
        private const int OutcomeSpace = Dice.D6Sides * Dice.D6Sides;

        public static SkillCheckResult Resolve(in SkillCheckRequest request, IReadOnlyList<SkillModifier> modifiers, IRandomSource random)
        {
            int die1 = Dice.RollD6(random);
            int die2 = Dice.RollD6(random);
            int modifierTotal = Sum(modifiers);
            SkillCheckOutcome outcome = Evaluate(die1, die2, modifierTotal, request.Difficulty);
            return new SkillCheckResult(request, die1, die2, modifiers, modifierTotal, outcome);
        }

        public static SkillCheckOutcome Evaluate(int die1, int die2, int modifierTotal, int difficulty)
        {
            if (die1 == CriticalFace && die2 == CriticalFace)
            {
                return SkillCheckOutcome.CriticalSuccess;
            }
            if (die1 == FumbleFace && die2 == FumbleFace)
            {
                return SkillCheckOutcome.CriticalFailure;
            }
            return die1 + die2 + modifierTotal >= difficulty ? SkillCheckOutcome.Success : SkillCheckOutcome.Failure;
        }

        /// <summary>Exact success probability (0..1) including crit rules, for UI odds preview.</summary>
        public static float SuccessChance(int modifierTotal, int difficulty)
        {
            int successes = 0;
            for (int a = 1; a <= Dice.D6Sides; a++)
            {
                for (int b = 1; b <= Dice.D6Sides; b++)
                {
                    if (Evaluate(a, b, modifierTotal, difficulty) >= SkillCheckOutcome.Success)
                    {
                        successes++;
                    }
                }
            }
            return successes / (float)OutcomeSpace;
        }

        public static int Sum(IReadOnlyList<SkillModifier> modifiers)
        {
            int total = 0;
            if (modifiers == null)
            {
                return total;
            }
            for (int i = 0; i < modifiers.Count; i++)
            {
                total += modifiers[i].Value;
            }
            return total;
        }
    }
}
