using System.Collections.Generic;
using UnityEngine;

namespace Furtardew.Survival
{
    /// <summary>All survival balancing numbers in one asset.</summary>
    [CreateAssetMenu(menuName = "Furtardew/Survival/Survival Config", fileName = "CFG_Survival")]
    public sealed class SurvivalConfigSO : ScriptableObject
    {
        [Header("Caps")]
        [SerializeField, Min(1)] private int _maxHealth = 100;
        [SerializeField, Min(1)] private int _maxSanity = 100;
        [SerializeField, Min(1)] private int _maxSuspicion = 100;

        [Header("Starting Values")]
        [SerializeField, Min(0)] private int _startHealth = 80;
        [SerializeField, Min(0)] private int _startSanity = 70;
        [SerializeField, Min(0)] private int _startSuspicion = 10;
        [SerializeField] private List<AttributeBonus> _baseAttributes = new List<AttributeBonus>();

        [Header("Daily Drift")]
        [SerializeField, Min(0)] private int _dailySanityDrain = 4;
        [SerializeField, Min(0)] private int _dailySuspicionDecay = 3;
        [SerializeField, Min(0)] private int _dailyHealthRegen = 5;

        [Header("Nutrition")]
        [SerializeField, Min(1)] private int _gruelDaysForMalnutrition = 3;
        [SerializeField, Min(0)] private int _malnourishedMaxHealthPenalty = 25;
        [SerializeField, Min(0)] private int _starvationHealthPenalty = 15;
        [SerializeField, Min(0)] private int _carnivoreGruelSanityPenalty = 4;

        [Header("Day End Penalties")]
        [SerializeField, Min(0)] private int _passOutHealthPenalty = 15;
        [SerializeField, Min(0)] private int _passOutSanityPenalty = 5;
        [SerializeField, Min(0)] private int _hibernationSanityPenalty = 8;

        [Header("Thresholds")]
        [Tooltip("Suspicion at or above this triggers focused (guaranteed) locker inspections.")]
        [SerializeField, Min(0)] private int _focusedInspectionSuspicion = 60;
        [SerializeField, Min(0)] private int _frenzySanityRecovery = 30;

        [Header("Brig (영창)")]
        [SerializeField, Min(0)] private int _brigDailySanityLoss = 10;
        [SerializeField, Min(0)] private int _brigSuspicionRelief = 10;

        public int MaxHealth => _maxHealth;
        public int MaxSanity => _maxSanity;
        public int MaxSuspicion => _maxSuspicion;
        public int StartHealth => _startHealth;
        public int StartSanity => _startSanity;
        public int StartSuspicion => _startSuspicion;
        public IReadOnlyList<AttributeBonus> BaseAttributes => _baseAttributes;
        public int DailySanityDrain => _dailySanityDrain;
        public int DailySuspicionDecay => _dailySuspicionDecay;
        public int DailyHealthRegen => _dailyHealthRegen;
        public int GruelDaysForMalnutrition => _gruelDaysForMalnutrition;
        public int MalnourishedMaxHealthPenalty => _malnourishedMaxHealthPenalty;
        public int StarvationHealthPenalty => _starvationHealthPenalty;
        public int CarnivoreGruelSanityPenalty => _carnivoreGruelSanityPenalty;
        public int PassOutHealthPenalty => _passOutHealthPenalty;
        public int PassOutSanityPenalty => _passOutSanityPenalty;
        public int HibernationSanityPenalty => _hibernationSanityPenalty;
        public int FocusedInspectionSuspicion => _focusedInspectionSuspicion;
        public int FrenzySanityRecovery => _frenzySanityRecovery;
        public int BrigDailySanityLoss => _brigDailySanityLoss;
        public int BrigSuspicionRelief => _brigSuspicionRelief;

        public int GetBaseAttribute(AttributeType attribute)
        {
            int total = 0;
            for (int i = 0; i < _baseAttributes.Count; i++)
            {
                if (_baseAttributes[i].Attribute == attribute)
                {
                    total += _baseAttributes[i].Value;
                }
            }
            return total;
        }
    }
}
