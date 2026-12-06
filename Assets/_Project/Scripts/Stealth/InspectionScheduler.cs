using System;
using Furtardew.Core;

namespace Furtardew.Stealth
{
    /// <summary>
    /// Decides each morning whether tonight's locker inspection happens, so the result can be
    /// leaked in advance (밤안개 상단 forewarning perk). Inspections are scheduled weekly,
    /// guaranteed under high suspicion, and otherwise random with suspicion-weighted odds.
    /// </summary>
    public sealed class InspectionScheduler
    {
        private const int CentiPercentPerPercent = 100;
        private const int PercentRange = 100;

        private int _nextScheduledDay;
        private int _lastRolledDay = -1;

        public InspectionScheduler(int firstScheduledDay)
        {
            _nextScheduledDay = firstScheduledDay;
        }

        public bool InspectionToday { get; private set; }
        public int NextScheduledDay => _nextScheduledDay;

        /// <summary>Rolls once per day; repeated calls for the same day return the cached decision.</summary>
        public bool RollForDay(int day, int suspicion, InspectionConfigSO config, IRandomSource random)
        {
            if (day == _lastRolledDay)
            {
                return InspectionToday;
            }
            _lastRolledDay = day;

            bool scheduled = day >= _nextScheduledDay;
            if (scheduled)
            {
                _nextScheduledDay = day + config.ScheduledIntervalDays;
            }

            bool focused = suspicion >= config.FocusedSuspicionThreshold;
            int chance = config.BaseRandomChancePercent + suspicion * config.SuspicionChanceCentiPercent / CentiPercentPerPercent;
            bool randomHit = random.Range(0, PercentRange) < chance;

            InspectionToday = scheduled || focused || randomHit;
            return InspectionToday;
        }

        /// <summary>Forces an inspection tonight (e.g. after a snitch event).</summary>
        public void ForceToday() => InspectionToday = true;

        public void Consume() => InspectionToday = false;

        public InspectionSchedulerSaveData Capture() => new InspectionSchedulerSaveData
        {
            nextScheduledDay = _nextScheduledDay,
            lastRolledDay = _lastRolledDay,
            inspectionToday = InspectionToday,
        };

        public void Restore(InspectionSchedulerSaveData data)
        {
            _nextScheduledDay = data.nextScheduledDay;
            _lastRolledDay = data.lastRolledDay;
            InspectionToday = data.inspectionToday;
        }
    }

    [Serializable]
    public sealed class InspectionSchedulerSaveData
    {
        public int nextScheduledDay;
        public int lastRolledDay;
        public bool inspectionToday;
    }
}
