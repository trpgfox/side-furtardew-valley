using System;

namespace Furtardew.Core
{
    /// <summary>
    /// Pure day/phase state machine. Owns the current <see cref="GameTime"/> and walks the timetable
    /// one phase at a time so no phase transition is ever skipped, even on large time jumps.
    /// </summary>
    public sealed class ScheduleClock
    {
        private readonly DailyScheduleSO _schedule;
        private GameTime _now;
        private int _phaseIndex;

        public ScheduleClock(DailyScheduleSO schedule, GameTime start)
        {
            if (schedule == null)
            {
                throw new ArgumentNullException(nameof(schedule));
            }
            if (!schedule.IsValid(out string error))
            {
                throw new ArgumentException(error, nameof(schedule));
            }
            _schedule = schedule;
            _now = start;
            _phaseIndex = schedule.IndexAt(start.Minute);
        }

        /// <summary>Raised whenever the clock moves.</summary>
        public event Action<GameTime> TimeChanged;

        /// <summary>(previous, current). Raised once per phase boundary crossed, in order.</summary>
        public event Action<DayPhaseSO, DayPhaseSO> PhaseChanged;

        /// <summary>Raised before rollover, while <see cref="Now"/> still reports the ending day.</summary>
        public event Action<DayEndContext> DayEnding;

        /// <summary>Raised after rollover at reveille of the new day, before the phase reset notification.</summary>
        public event Action<GameTime> DayStarted;

        public GameTime Now => _now;
        public DailyScheduleSO Schedule => _schedule;
        public DayPhaseSO CurrentPhase => _schedule[_phaseIndex];
        public int CurrentPhaseIndex => _phaseIndex;
        public int MinutesUntilPassOut => _schedule.PassOutOffset - _now.Minute;

        /// <summary>Advances the clock. Reaching the pass-out hour force-ends the day.</summary>
        public void Advance(int minutes)
        {
            if (minutes <= 0)
            {
                return;
            }

            int passOut = _schedule.PassOutOffset;
            int target = _now.Minute + minutes;
            bool passedOut = target >= passOut;
            if (passedOut)
            {
                target = passOut;
            }

            _now = new GameTime(_now.Day, target);
            SyncPhase();
            TimeChanged?.Invoke(_now);

            if (passedOut)
            {
                EndDay(DayEndReason.PassedOut);
            }
        }

        /// <summary>Jumps forward to the start of the next phase of <paramref name="phaseType"/> today, if still ahead.</summary>
        public bool AdvanceToPhase(DayPhaseType phaseType)
        {
            int index = _schedule.IndexOf(phaseType);
            if (index <= _phaseIndex)
            {
                return false;
            }
            Advance(_schedule[index].StartOffset - _now.Minute);
            return true;
        }

        /// <summary>Ends the current day (sleep, collapse, arrest) and rolls over to reveille.</summary>
        public void EndDay(DayEndReason reason)
        {
            DayEnding?.Invoke(new DayEndContext(_now, reason));

            DayPhaseSO previous = CurrentPhase;
            _now = new GameTime(_now.Day + 1, 0);
            _phaseIndex = 0;

            DayStarted?.Invoke(_now);
            PhaseChanged?.Invoke(previous, CurrentPhase);
            TimeChanged?.Invoke(_now);
        }

        /// <summary>Restores time from a save without raising transition events.</summary>
        public void Restore(GameTime time)
        {
            _now = time;
            _phaseIndex = _schedule.IndexAt(time.Minute);
        }

        private void SyncPhase()
        {
            int targetIndex = _schedule.IndexAt(_now.Minute);
            while (_phaseIndex < targetIndex)
            {
                DayPhaseSO previous = CurrentPhase;
                _phaseIndex++;
                PhaseChanged?.Invoke(previous, CurrentPhase);
            }
        }
    }
}
