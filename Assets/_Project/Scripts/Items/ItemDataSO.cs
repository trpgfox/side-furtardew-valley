using System.Collections.Generic;
using Furtardew.Core;
using Furtardew.Survival;
using UnityEngine;

namespace Furtardew.Items
{
    [CreateAssetMenu(menuName = "Furtardew/Items/Item", fileName = "ITEM_")]
    public sealed class ItemDataSO : IdentifiedSO
    {
        [SerializeField, TextArea] private string _description;
        [SerializeField] private Sprite _icon;
        [SerializeField] private ItemCategory _category;
        [SerializeField, Min(1)] private int _maxStack = 20;

        [Header("Contraband (금제품)")]
        [SerializeField] private bool _isContraband;
        [Tooltip("Scent units per item. Inspector dogs smell the sum of all contraband scent in a locker.")]
        [SerializeField, Min(0)] private int _scent;
        [Tooltip("Scent units masked per item when stored alongside contraband.")]
        [SerializeField, Min(0)] private int _concealPower;

        [Header("Consumable")]
        [SerializeField] private NutritionQuality _nutrition;
        [SerializeField] private int _healthRestore;
        [SerializeField] private int _sanityRestore;
        [SerializeField] private int _suspicionChange;
        [SerializeField] private bool _isStimulant;

        [Header("Economy")]
        [SerializeField, Min(0)] private int _blackMarketValue;

        [Header("Skill bonuses while carried")]
        [SerializeField] private List<AttributeBonus> _carriedBonuses = new List<AttributeBonus>();

        public string Description => _description;
        public Sprite Icon => _icon;
        public ItemCategory Category => _category;
        public int MaxStack => _maxStack;
        public bool IsContraband => _isContraband;
        public int Scent => _scent;
        public int ConcealPower => _concealPower;
        public NutritionQuality Nutrition => _nutrition;
        public int HealthRestore => _healthRestore;
        public int SanityRestore => _sanityRestore;
        public int SuspicionChange => _suspicionChange;
        public bool IsStimulant => _isStimulant;
        public int BlackMarketValue => _blackMarketValue;
        public IReadOnlyList<AttributeBonus> CarriedBonuses => _carriedBonuses;

        public bool IsConsumable =>
            _nutrition != NutritionQuality.None || _healthRestore != 0 || _sanityRestore != 0 || _isStimulant;

        public int GetCarriedBonus(AttributeType attribute)
        {
            int total = 0;
            for (int i = 0; i < _carriedBonuses.Count; i++)
            {
                if (_carriedBonuses[i].Attribute == attribute)
                {
                    total += _carriedBonuses[i].Value;
                }
            }
            return total;
        }
    }
}
