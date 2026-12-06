using System.Collections.Generic;
using Furtardew.Core;
using Furtardew.Survival;
using UnityEngine;

namespace Furtardew.Items
{
    /// <summary>Underground crafting recipe (강냉이 밀주, 대체육 스테이크, 허브 주머니 ...).</summary>
    [CreateAssetMenu(menuName = "Furtardew/Items/Recipe", fileName = "RECIPE_")]
    public sealed class RecipeDataSO : IdentifiedSO
    {
        [SerializeField] private List<ItemStack> _ingredients = new List<ItemStack>();
        [SerializeField] private ItemStack _output;
        [SerializeField] private CraftStation _station;
        [SerializeField, Min(0)] private int _craftMinutes = 30;
        [Tooltip("Optional. Illicit recipes usually require a covert check.")]
        [SerializeField] private SkillCheckDefinitionSO _skillCheck;
        [SerializeField, Min(0)] private int _suspicionOnFailure = 5;
        [SerializeField] private bool _isIllicit;

        public IReadOnlyList<ItemStack> Ingredients => _ingredients;
        public ItemStack Output => _output;
        public CraftStation Station => _station;
        public int CraftMinutes => _craftMinutes;
        public SkillCheckDefinitionSO SkillCheck => _skillCheck;
        public int SuspicionOnFailure => _suspicionOnFailure;
        public bool IsIllicit => _isIllicit;

        public bool CanCraftAt(CraftStation station) => _station == CraftStation.Anywhere || _station == station;
    }
}
