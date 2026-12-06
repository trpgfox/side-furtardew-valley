using System.Collections.Generic;
using UnityEngine;

namespace Furtardew.Core
{
    /// <summary>Ordered timetable. The first phase must start at reveille (offset 0).</summary>
    [CreateAssetMenu(menuName = "Furtardew/Schedule/Daily Schedule", fileName = "SCHEDULE_")]
    public sealed class DailyScheduleSO : ScriptableObject
    {
        [SerializeField] private List<DayPhaseSO> _phases = new List<DayPhaseSO>();
        [Tooltip("Wall-clock hour at which a still-awake player collapses and the day force-ends.")]
        [SerializeField, Range(0, 23)] private int _passOutHour = 4;

        public int Count => _phases.Count;
        public DayPhaseSO this[int index] => _phases[index];

        /// <summary>Minutes since reveille at which the day force-ends.</summary>
        public int PassOutOffset => GameCalendar.ClockToOffset(_passOutHour, 0);

        /// <summary>Index of the phase active at <paramref name="offset"/> minutes since reveille.</summary>
        public int IndexAt(int offset)
        {
            int index = 0;
            for (int i = 1; i < _phases.Count; i++)
            {
                if (_phases[i].StartOffset > offset)
                {
                    break;
                }
                index = i;
            }
            return index;
        }

        public int IndexOf(DayPhaseType phaseType)
        {
            for (int i = 0; i < _phases.Count; i++)
            {
                if (_phases[i].PhaseType == phaseType)
                {
                    return i;
                }
            }
            return -1;
        }

        public bool IsValid(out string error)
        {
            if (_phases.Count == 0)
            {
                error = "Schedule has no phases.";
                return false;
            }
            for (int i = 0; i < _phases.Count; i++)
            {
                if (_phases[i] == null)
                {
                    error = $"Phase slot {i} is empty.";
                    return false;
                }
            }
            if (_phases[0].StartOffset != 0)
            {
                error = $"First phase must start at {GameCalendar.DayStartHour:00}:00.";
                return false;
            }
            for (int i = 1; i < _phases.Count; i++)
            {
                if (_phases[i].StartOffset <= _phases[i - 1].StartOffset)
                {
                    error = $"Phase '{_phases[i].name}' starts before or with '{_phases[i - 1].name}'.";
                    return false;
                }
            }
            if (PassOutOffset <= _phases[_phases.Count - 1].StartOffset)
            {
                error = "Pass-out hour must be after the last phase starts.";
                return false;
            }
            error = null;
            return true;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!IsValid(out string error))
            {
                Debug.LogWarning($"{name}: {error}", this);
            }
        }

        /// <summary>Editor/test authoring only.</summary>
        public void EditorSetup(IEnumerable<DayPhaseSO> phases, int passOutHour)
        {
            _phases = new List<DayPhaseSO>(phases);
            _passOutHour = passOutHour;
        }
#endif
    }
}
