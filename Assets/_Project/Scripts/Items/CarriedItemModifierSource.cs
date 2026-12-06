using System.Collections.Generic;
using Furtardew.Survival;

namespace Furtardew.Items
{
    /// <summary>Items in an inventory grant their carried skill bonuses once per item type (no stacking).</summary>
    public sealed class CarriedItemModifierSource : ISkillModifierSource
    {
        private readonly Inventory _inventory;
        private readonly HashSet<ItemDataSO> _seen = new HashSet<ItemDataSO>();

        public CarriedItemModifierSource(Inventory inventory)
        {
            _inventory = inventory;
        }

        public void CollectModifiers(in SkillCheckRequest request, List<SkillModifier> results)
        {
            _seen.Clear();
            for (int i = 0; i < _inventory.SlotCount; i++)
            {
                ItemStack stack = _inventory[i];
                if (stack.IsEmpty || !_seen.Add(stack.Item))
                {
                    continue;
                }
                int bonus = stack.Item.GetCarriedBonus(request.Attribute);
                if (bonus != 0)
                {
                    results.Add(new SkillModifier(stack.Item.DisplayName, bonus));
                }
            }
        }
    }
}
