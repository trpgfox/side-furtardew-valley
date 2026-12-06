using UnityEngine;

namespace Furtardew.Core
{
    /// <summary>One block of the military timetable (일과표).</summary>
    [CreateAssetMenu(menuName = "Furtardew/Schedule/Day Phase", fileName = "PHASE_")]
    public sealed class DayPhaseSO : IdentifiedSO
    {
        [SerializeField] private DayPhaseType _phaseType;
        [SerializeField, Range(0, 23)] private int _startHour = GameCalendar.DayStartHour;
        [SerializeField, Range(0, 59)] private int _startMinute;
        [SerializeField] private ActivityFlags _allowedActivities;
        [SerializeField] private SurveillanceLevel _surveillance = SurveillanceLevel.Normal;
        [Tooltip("Global 2D light intensity hint for the lighting rig (0 = pitch dark, 1 = full daylight).")]
        [SerializeField, Range(0f, 1f)] private float _ambientLight = 1f;
        [SerializeField, TextArea] private string _announcement;

        public DayPhaseType PhaseType => _phaseType;
        public int StartHour => _startHour;
        public int StartMinute => _startMinute;
        public ActivityFlags AllowedActivities => _allowedActivities;
        public SurveillanceLevel Surveillance => _surveillance;
        public float AmbientLight => _ambientLight;
        public string Announcement => _announcement;

        /// <summary>Minutes since reveille at which this phase begins.</summary>
        public int StartOffset => GameCalendar.ClockToOffset(_startHour, _startMinute);

        public bool Allows(ActivityFlags activity) => (_allowedActivities & activity) == activity;
    }
}
