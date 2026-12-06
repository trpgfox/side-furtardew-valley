using Furtardew.Core;
using Furtardew.Survival;
using UnityEngine;

namespace Furtardew.Stealth
{
    [CreateAssetMenu(menuName = "Furtardew/Stealth/Inspection Config", fileName = "CFG_Inspection")]
    public sealed class InspectionConfigSO : ScriptableObject
    {
        [Header("Scheduling")]
        [SerializeField] private DayPhaseType _triggerPhase = DayPhaseType.SelfCriticism;
        [SerializeField, Min(1)] private int _scheduledIntervalDays = GameCalendar.DaysPerWeek;
        [SerializeField, Range(0, 100)] private int _baseRandomChancePercent = 10;
        [Tooltip("Extra % chance per point of suspicion, in hundredths (50 = +0.5% per point).")]
        [SerializeField, Min(0)] private int _suspicionChanceCentiPercent = 50;
        [SerializeField, Min(0)] private int _focusedSuspicionThreshold = 60;

        [Header("Scent Check (냄새 은폐)")]
        [SerializeField] private SkillCheckDefinitionSO _concealCheck;
        [Tooltip("Every N points of unmasked scent add +1 DC.")]
        [SerializeField, Min(1)] private int _scentPerDifficultyStep = 3;

        [Header("Outcomes")]
        [SerializeField, Min(0)] private int _suspicionOnCaught = 25;
        [SerializeField, Min(0)] private int _sanityOnCaught = 10;
        [SerializeField, Min(0)] private int _brigDaysOnCaught = 1;
        [SerializeField, Min(0)] private int _brigDaysOnCriticalFailure = 3;
        [SerializeField, Min(0)] private int _suspicionReliefOnClean = 5;
        [SerializeField, Min(0)] private int _suspicionReliefOnBluff = 2;

        public DayPhaseType TriggerPhase => _triggerPhase;
        public int ScheduledIntervalDays => _scheduledIntervalDays;
        public int BaseRandomChancePercent => _baseRandomChancePercent;
        public int SuspicionChanceCentiPercent => _suspicionChanceCentiPercent;
        public int FocusedSuspicionThreshold => _focusedSuspicionThreshold;
        public SkillCheckDefinitionSO ConcealCheck => _concealCheck;
        public int ScentPerDifficultyStep => _scentPerDifficultyStep;
        public int SuspicionOnCaught => _suspicionOnCaught;
        public int SanityOnCaught => _sanityOnCaught;
        public int BrigDaysOnCaught => _brigDaysOnCaught;
        public int BrigDaysOnCriticalFailure => _brigDaysOnCriticalFailure;
        public int SuspicionReliefOnClean => _suspicionReliefOnClean;
        public int SuspicionReliefOnBluff => _suspicionReliefOnBluff;
    }
}
