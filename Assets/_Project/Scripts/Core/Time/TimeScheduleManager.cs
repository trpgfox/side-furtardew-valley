using System;
using System.Collections.Generic;
using UnityEngine;

namespace Furtardew.Core
{
    /// <summary>
    /// Drives <see cref="ScheduleClock"/> from real time, dispatches ordered day-cycle listeners
    /// and forwards transitions to event channels for UI.
    /// </summary>
    [DefaultExecutionOrder(ExecutionOrder)]
    public sealed class TimeScheduleManager : MonoBehaviour, ISaveable
    {
        public const int ExecutionOrder = -900;
        private const string SaveKeyValue = "core.time";

        [SerializeField] private DailyScheduleSO _schedule;
        [SerializeField, Min(0.05f)] private float _realSecondsPerTick = 7f;
        [SerializeField, Min(1)] private int _minutesPerTick = 10;
        [SerializeField, Min(0)] private int _startDay;

        [Header("Event Channels (optional)")]
        [SerializeField] private GameTimeEventChannelSO _timeChanged;
        [SerializeField] private DayPhaseEventChannelSO _phaseChanged;
        [SerializeField] private GameTimeEventChannelSO _dayStarted;
        [SerializeField] private DayEndEventChannelSO _dayEnded;

        private readonly List<IDayCycleListener> _listeners = new List<IDayCycleListener>();
        private readonly List<IDayCycleListener> _dispatchBuffer = new List<IDayCycleListener>();
        private readonly HashSet<object> _pauseTokens = new HashSet<object>();
        private ScheduleClock _clock;
        private float _accumulator;
        private bool _listenersDirty;

        public event Action<GameTime> TimeChanged;
        public event Action<DayPhaseSO, DayPhaseSO> PhaseChanged;
        public event Action<DayEndContext> DayEnded;
        public event Action<GameTime> DayStarted;

        public ScheduleClock Clock => _clock;
        public GameTime Now => _clock.Now;
        public DayPhaseSO CurrentPhase => _clock.CurrentPhase;
        public bool IsPaused => _pauseTokens.Count > 0;
        public float TickProgress => _accumulator / _realSecondsPerTick;
        public string SaveKey => SaveKeyValue;

        private void Awake()
        {
            _clock = new ScheduleClock(_schedule, new GameTime(_startDay, 0));
            _clock.TimeChanged += HandleTimeChanged;
            _clock.PhaseChanged += HandlePhaseChanged;
            _clock.DayEnding += HandleDayEnding;
            _clock.DayStarted += HandleDayStarted;
        }

        private void OnDestroy()
        {
            if (_clock == null)
            {
                return;
            }
            _clock.TimeChanged -= HandleTimeChanged;
            _clock.PhaseChanged -= HandlePhaseChanged;
            _clock.DayEnding -= HandleDayEnding;
            _clock.DayStarted -= HandleDayStarted;
        }

        private void Update()
        {
            if (IsPaused)
            {
                return;
            }

            _accumulator += Time.deltaTime;
            while (_accumulator >= _realSecondsPerTick)
            {
                _accumulator -= _realSecondsPerTick;
                _clock.Advance(_minutesPerTick);
            }
        }

        public void Register(IDayCycleListener listener)
        {
            if (listener == null || _listeners.Contains(listener))
            {
                return;
            }
            _listeners.Add(listener);
            _listenersDirty = true;
        }

        public void Unregister(IDayCycleListener listener) => _listeners.Remove(listener);

        /// <summary>Stops the clock while any token is held (dialogue, popups, menus).</summary>
        public void Pause(object token) => _pauseTokens.Add(token);

        public void Resume(object token) => _pauseTokens.Remove(token);

        /// <summary>Consumes in-game minutes immediately (crafting, work actions).</summary>
        public void Spend(int minutes) => _clock.Advance(minutes);

        public void Sleep() => _clock.EndDay(DayEndReason.Slept);

        public void EndDay(DayEndReason reason) => _clock.EndDay(reason);

        public string CaptureState() => JsonUtility.ToJson(new TimeSaveData { now = _clock.Now });

        public void RestoreState(string json)
        {
            TimeSaveData data = JsonUtility.FromJson<TimeSaveData>(json);
            _clock.Restore(data.now);
            _accumulator = 0f;
            HandleTimeChanged(_clock.Now);
        }

        private void HandleTimeChanged(GameTime now)
        {
            TimeChanged?.Invoke(now);
            if (_timeChanged != null) _timeChanged.Raise(now);
        }

        private void HandlePhaseChanged(DayPhaseSO previous, DayPhaseSO current)
        {
            PhaseChanged?.Invoke(previous, current);
            if (_phaseChanged != null) _phaseChanged.Raise(current);
        }

        private void HandleDayEnding(DayEndContext context)
        {
            FillDispatchBuffer();
            for (int i = 0; i < _dispatchBuffer.Count; i++)
            {
                _dispatchBuffer[i].OnDayEnding(in context);
            }
            DayEnded?.Invoke(context);
            if (_dayEnded != null) _dayEnded.Raise(context);
        }

        private void HandleDayStarted(GameTime now)
        {
            _accumulator = 0f;
            FillDispatchBuffer();
            for (int i = 0; i < _dispatchBuffer.Count; i++)
            {
                _dispatchBuffer[i].OnDayStarted(now);
            }
            DayStarted?.Invoke(now);
            if (_dayStarted != null) _dayStarted.Raise(now);
        }

        private void FillDispatchBuffer()
        {
            if (_listenersDirty)
            {
                _listeners.Sort(CompareListeners);
                _listenersDirty = false;
            }
            _dispatchBuffer.Clear();
            _dispatchBuffer.AddRange(_listeners);
        }

        private static int CompareListeners(IDayCycleListener a, IDayCycleListener b) => a.DayCycleOrder.CompareTo(b.DayCycleOrder);

        [Serializable]
        private sealed class TimeSaveData
        {
            public GameTime now;
        }
    }
}
