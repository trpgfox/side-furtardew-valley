using Furtardew.Survival;
using UnityEngine;

namespace Furtardew.Farming
{
    [CreateAssetMenu(menuName = "Furtardew/Farming/Farming Config", fileName = "CFG_Farming")]
    public sealed class FarmingConfigSO : ScriptableObject
    {
        [Header("Quota (군량미 할당량)")]
        [SerializeField, Min(0)] private int _dailyQuota = 6;
        [SerializeField, Min(0)] private int _shortfallSanityPenaltyPerUnit = 1;
        [Tooltip("기합: flat health loss when the quota is missed.")]
        [SerializeField, Min(0)] private int _shortfallHealthPenalty = 8;
        [SerializeField, Min(0)] private int _shortfallSuspicion = 3;

        [Header("Skimming (빼돌리기)")]
        [SerializeField] private SkillCheckDefinitionSO _skimCheck;
        [SerializeField, Min(1)] private int _maxSkimPerHarvest = 2;
        [SerializeField, Min(0)] private int _skimFailSuspicion = 8;
        [SerializeField, Min(0)] private int _skimCriticalFailSuspicion = 20;

        [Header("Action Costs (game minutes)")]
        [SerializeField, Min(0)] private int _tillMinutes = 10;
        [SerializeField, Min(0)] private int _plantMinutes = 5;
        [SerializeField, Min(0)] private int _waterMinutes = 5;
        [SerializeField, Min(0)] private int _harvestMinutes = 5;

        public int DailyQuota => _dailyQuota;
        public int ShortfallSanityPenaltyPerUnit => _shortfallSanityPenaltyPerUnit;
        public int ShortfallHealthPenalty => _shortfallHealthPenalty;
        public int ShortfallSuspicion => _shortfallSuspicion;
        public SkillCheckDefinitionSO SkimCheck => _skimCheck;
        public int MaxSkimPerHarvest => _maxSkimPerHarvest;
        public int SkimFailSuspicion => _skimFailSuspicion;
        public int SkimCriticalFailSuspicion => _skimCriticalFailSuspicion;
        public int TillMinutes => _tillMinutes;
        public int PlantMinutes => _plantMinutes;
        public int WaterMinutes => _waterMinutes;
        public int HarvestMinutes => _harvestMinutes;
    }
}
