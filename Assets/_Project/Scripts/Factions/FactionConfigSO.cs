using UnityEngine;

namespace Furtardew.Factions
{
    [CreateAssetMenu(menuName = "Furtardew/Factions/Faction Config", fileName = "CFG_Factions")]
    public sealed class FactionConfigSO : ScriptableObject
    {
        [SerializeField] private int _minAffinity = -100;
        [SerializeField] private int _maxAffinity = 100;
        [SerializeField] private int _startingAffinity;
        [Tooltip("Rivals lose this % of the affinity gained from a tribute.")]
        [SerializeField, Range(0, 100)] private int _rivalPenaltyPercent = 25;
        [Tooltip("Each additional tribute to the same faction on the same day is worth this % of the previous one.")]
        [SerializeField, Range(0, 100)] private int _repeatTributePercent = 50;
        [SerializeField, Min(0)] private int _tributeMinutes = 10;

        public int MinAffinity => _minAffinity;
        public int MaxAffinity => _maxAffinity;
        public int StartingAffinity => _startingAffinity;
        public int RivalPenaltyPercent => _rivalPenaltyPercent;
        public int RepeatTributePercent => _repeatTributePercent;
        public int TributeMinutes => _tributeMinutes;
    }
}
