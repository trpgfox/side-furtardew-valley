using Furtardew.Survival;

namespace Furtardew.Items
{
    public readonly struct CraftResult
    {
        public readonly bool Crafted;
        public readonly CraftFailureReason Reason;
        public readonly int OutputCount;
        public readonly SkillCheckResult Check;

        public CraftResult(bool crafted, CraftFailureReason reason, int outputCount, SkillCheckResult check)
        {
            Crafted = crafted;
            Reason = reason;
            OutputCount = outputCount;
            Check = check;
        }
    }

    /// <summary>
    /// Stateless crafting rules. A failed covert check still consumes ingredients and raises suspicion;
    /// a critical success yields one bonus output.
    /// </summary>
    public static class Crafting
    {
        private const int CriticalBonusOutput = 1;

        public static CraftFailureReason Validate(RecipeDataSO recipe, Inventory inventory, CraftStation station)
        {
            if (!recipe.CanCraftAt(station))
            {
                return CraftFailureReason.WrongStation;
            }
            for (int i = 0; i < recipe.Ingredients.Count; i++)
            {
                ItemStack ingredient = recipe.Ingredients[i];
                if (!inventory.Contains(ingredient.Item, ingredient.Count))
                {
                    return CraftFailureReason.MissingIngredients;
                }
            }
            return CraftFailureReason.None;
        }

        public static CraftResult Craft(RecipeDataSO recipe, Inventory inventory, CraftStation station, SkillCheckService checks, PlayerStats stats)
        {
            CraftFailureReason reason = Validate(recipe, inventory, station);
            if (reason != CraftFailureReason.None)
            {
                return new CraftResult(false, reason, 0, null);
            }

            SkillCheckResult check = null;
            if (recipe.SkillCheck != null)
            {
                check = checks.Roll(recipe.SkillCheck.ToRequest());
            }

            int outputCount = recipe.Output.Count;
            if (check != null && check.Outcome == SkillCheckOutcome.CriticalSuccess)
            {
                outputCount += CriticalBonusOutput;
            }

            ConsumeIngredients(recipe, inventory);

            if (check != null && !check.IsSuccess)
            {
                stats?.Modify(StatType.Suspicion, recipe.SuspicionOnFailure);
                return new CraftResult(false, CraftFailureReason.CheckFailed, 0, check);
            }

            int overflow = inventory.Add(recipe.Output.Item, outputCount);
            if (overflow > 0)
            {
                inventory.TryRemove(recipe.Output.Item, outputCount - overflow);
                RefundIngredients(recipe, inventory);
                return new CraftResult(false, CraftFailureReason.NoSpace, 0, check);
            }
            return new CraftResult(true, CraftFailureReason.None, outputCount, check);
        }

        private static void ConsumeIngredients(RecipeDataSO recipe, Inventory inventory)
        {
            for (int i = 0; i < recipe.Ingredients.Count; i++)
            {
                inventory.TryRemove(recipe.Ingredients[i].Item, recipe.Ingredients[i].Count);
            }
        }

        private static void RefundIngredients(RecipeDataSO recipe, Inventory inventory)
        {
            for (int i = 0; i < recipe.Ingredients.Count; i++)
            {
                inventory.Add(recipe.Ingredients[i].Item, recipe.Ingredients[i].Count);
            }
        }
    }
}
