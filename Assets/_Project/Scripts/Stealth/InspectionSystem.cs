using System;
using Furtardew.Core;
using Furtardew.Factions;
using Furtardew.Items;
using Furtardew.Survival;
using UnityEngine;

namespace Furtardew.Stealth
{
    /// <summary>
    /// Scene adapter for 관물대 검열: rolls the schedule every morning, runs the inspection when the
    /// trigger phase begins, and publishes the report.
    /// </summary>
    public sealed class InspectionSystem : MonoBehaviour, IDayCycleListener, ISaveable
    {
        private const string SaveKeyValue = "stealth.inspection";

        [SerializeField] private GameManager _game;
        [SerializeField] private TimeScheduleManager _time;
        [SerializeField] private PlayerSurvival _player;
        [SerializeField] private InventoryHolder _locker;
        [SerializeField] private FactionManager _factions;
        [SerializeField] private InspectionConfigSO _config;
        [Tooltip("Flat DC adjustment for this inspector (e.g. a keener hound). Phase surveillance does not apply: the sniff is not a covert action.")]
        [SerializeField] private int _inspectorDifficultyBonus;

        [Header("Event Channels (optional)")]
        [SerializeField] private InspectionEventChannelSO _inspectionResolved;
        [Tooltip("Raised at reveille with 'inspection tonight?' when the forewarning perk is active.")]
        [SerializeField] private BoolEventChannelSO _forewarning;

        private InspectionScheduler _scheduler;

        public event Action<InspectionReport> InspectionResolved;

        public InspectionScheduler Scheduler => _scheduler ??= new InspectionScheduler(_config.ScheduledIntervalDays - 1);
        public bool PlayerKnowsSchedule => _factions != null && _factions.HasPerk(FactionPerk.InspectionForewarning);
        public int DayCycleOrder => DayCycleOrders.Stealth;
        public string SaveKey => SaveKeyValue;

        private void OnEnable()
        {
            _time.PhaseChanged += HandlePhaseChanged;
            _time.Register(this);
        }

        private void OnDisable()
        {
            _time.PhaseChanged -= HandlePhaseChanged;
            _time.Unregister(this);
        }

        private void Start() => RollToday(_time.Now);

        public void OnDayEnding(in DayEndContext context)
        {
        }

        public void OnDayStarted(GameTime now) => RollToday(now);

        /// <summary>Runs an inspection immediately, regardless of schedule.</summary>
        public InspectionReport RunInspection()
        {
            InspectionReport report = InspectionResolver.Resolve(
                _locker.Inventory,
                _config,
                _player.SkillChecks,
                _player.Stats,
                _inspectorDifficultyBonus);
            Scheduler.Consume();
            InspectionResolved?.Invoke(report);
            if (_inspectionResolved != null) _inspectionResolved.Raise(report);
            return report;
        }

        public string CaptureState() => JsonUtility.ToJson(Scheduler.Capture());

        public void RestoreState(string json) => Scheduler.Restore(JsonUtility.FromJson<InspectionSchedulerSaveData>(json));

        private void RollToday(GameTime now)
        {
            bool tonight = Scheduler.RollForDay(now.Day, _player.Stats.Suspicion, _config, _game.Random);
            if (PlayerKnowsSchedule && _forewarning != null)
            {
                _forewarning.Raise(tonight);
            }
        }

        private void HandlePhaseChanged(DayPhaseSO previous, DayPhaseSO current)
        {
            if (current.PhaseType == _config.TriggerPhase && Scheduler.InspectionToday && !_player.Stats.IsInBrig)
            {
                RunInspection();
            }
        }
    }
}
