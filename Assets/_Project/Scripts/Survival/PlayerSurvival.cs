using Furtardew.Core;
using UnityEngine;

namespace Furtardew.Survival
{
    /// <summary>
    /// Scene adapter for the player's survival model. Owns <see cref="PlayerStats"/>, attributes and the
    /// <see cref="SkillCheckService"/>, runs the survival day step and forwards changes to event channels.
    /// </summary>
    public sealed class PlayerSurvival : MonoBehaviour, IDayCycleListener, ISaveable
    {
        private const string SaveKeyValue = "survival.player";

        [SerializeField] private GameManager _game;
        [SerializeField] private TimeScheduleManager _time;
        [SerializeField] private SurvivalConfigSO _config;
        [SerializeField] private SpeciesDataSO _species;

        [Header("Event Channels (optional)")]
        [SerializeField] private StatChangedEventChannelSO _statChanged;
        [SerializeField] private IntEventChannelSO _statusChanged;
        [SerializeField] private SkillCheckEventChannelSO _skillCheckResolved;
        [SerializeField] private VoidEventChannelSO _sanityDepleted;
        [SerializeField] private VoidEventChannelSO _focusedInspectionTriggered;
        [SerializeField] private VoidEventChannelSO _suspicionMaxed;

        private PlayerStats _stats;
        private PlayerAttributes _attributes;
        private SkillCheckService _skillChecks;

        public PlayerStats Stats => EnsureInitialized()._stats;
        public PlayerAttributes Attributes => EnsureInitialized()._attributes;
        public SkillCheckService SkillChecks => EnsureInitialized()._skillChecks;
        public SpeciesDataSO Species => _species;
        public SurvivalConfigSO Config => _config;
        public int DayCycleOrder => DayCycleOrders.Survival;
        public string SaveKey => SaveKeyValue;

        private void Awake() => EnsureInitialized();

        private void OnEnable()
        {
            EnsureInitialized();
            _stats.Changed += ForwardStatChanged;
            _stats.StatusChanged += ForwardStatusChanged;
            _stats.SanityDepleted += ForwardSanityDepleted;
            _stats.FocusedInspectionTriggered += ForwardFocusedInspection;
            _stats.SuspicionMaxed += ForwardSuspicionMaxed;
            _skillChecks.Resolved += ForwardSkillCheck;
            if (_time != null) _time.Register(this);
        }

        private void OnDisable()
        {
            _stats.Changed -= ForwardStatChanged;
            _stats.StatusChanged -= ForwardStatusChanged;
            _stats.SanityDepleted -= ForwardSanityDepleted;
            _stats.FocusedInspectionTriggered -= ForwardFocusedInspection;
            _stats.SuspicionMaxed -= ForwardSuspicionMaxed;
            _skillChecks.Resolved -= ForwardSkillCheck;
            if (_time != null) _time.Unregister(this);
        }

        public void OnDayEnding(in DayEndContext context) => _stats.ProcessDayEnd(context, _species);

        public void OnDayStarted(GameTime now) => _stats.ProcessDayStart(now, _species);

        public string CaptureState() => JsonUtility.ToJson(_stats.Capture());

        public void RestoreState(string json) => _stats.Restore(JsonUtility.FromJson<PlayerStatsSaveData>(json));

        private PlayerSurvival EnsureInitialized()
        {
            if (_stats != null)
            {
                return this;
            }
            _stats = new PlayerStats(_config);
            _attributes = new PlayerAttributes(_config, _species);
            _skillChecks = new SkillCheckService(_game.Random);
            _skillChecks.AddSource(_attributes);
            return this;
        }

        private void ForwardStatChanged(StatChange change)
        {
            if (_statChanged != null) _statChanged.Raise(change);
        }

        private void ForwardStatusChanged(StatusEffects status)
        {
            if (_statusChanged != null) _statusChanged.Raise((int)status);
        }

        private void ForwardSkillCheck(SkillCheckResult result)
        {
            if (_skillCheckResolved != null) _skillCheckResolved.Raise(result);
        }

        private void ForwardSanityDepleted()
        {
            if (_sanityDepleted != null) _sanityDepleted.Raise();
        }

        private void ForwardFocusedInspection()
        {
            if (_focusedInspectionTriggered != null) _focusedInspectionTriggered.Raise();
        }

        private void ForwardSuspicionMaxed()
        {
            if (_suspicionMaxed != null) _suspicionMaxed.Raise();
        }
    }
}
