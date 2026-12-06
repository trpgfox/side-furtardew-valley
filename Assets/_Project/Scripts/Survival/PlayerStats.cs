using System;
using Furtardew.Core;
using UnityEngine;

namespace Furtardew.Survival
{
    /// <summary>
    /// Pure survival model: HP / Sanity / Suspicion, status effects, nutrition and daily drift.
    /// All mutations go through <see cref="Modify"/> so thresholds fire exactly once per crossing.
    /// </summary>
    public sealed class PlayerStats
    {
        private const int StatCount = 3;

        private readonly SurvivalConfigSO _config;
        private readonly int[] _values = new int[StatCount];
        private StatusEffects _status;
        private NutritionQuality _bestMealToday;
        private int _gruelStreak;
        private bool _stimulatedToday;
        private int _brigDaysRemaining;

        public PlayerStats(SurvivalConfigSO config)
        {
            _config = config;
            _values[(int)StatType.Health] = config.StartHealth;
            _values[(int)StatType.Sanity] = config.StartSanity;
            _values[(int)StatType.Suspicion] = config.StartSuspicion;
        }

        public event Action<StatChange> Changed;
        public event Action<StatusEffects> StatusChanged;

        /// <summary>Sanity hit zero: instinct frenzy (본능 폭주). Gameplay should send the player to the brig.</summary>
        public event Action SanityDepleted;

        /// <summary>Suspicion crossed the focused-inspection threshold upward.</summary>
        public event Action FocusedInspectionTriggered;

        /// <summary>Suspicion reached max: arrest.</summary>
        public event Action SuspicionMaxed;

        public int Health => Get(StatType.Health);
        public int Sanity => Get(StatType.Sanity);
        public int Suspicion => Get(StatType.Suspicion);
        public StatusEffects Status => _status;
        public int GruelStreak => _gruelStreak;
        public int BrigDaysRemaining => _brigDaysRemaining;
        public bool IsInBrig => _brigDaysRemaining > 0;
        public NutritionQuality BestMealToday => _bestMealToday;

        public int Get(StatType stat) => _values[(int)stat];

        public int GetMax(StatType stat)
        {
            switch (stat)
            {
                case StatType.Health:
                    return HasStatus(StatusEffects.Malnourished)
                        ? Mathf.Max(1, _config.MaxHealth - _config.MalnourishedMaxHealthPenalty)
                        : _config.MaxHealth;
                case StatType.Sanity:
                    return _config.MaxSanity;
                case StatType.Suspicion:
                    return _config.MaxSuspicion;
                default:
                    throw new ArgumentOutOfRangeException(nameof(stat), stat, null);
            }
        }

        public bool HasStatus(StatusEffects effect) => (_status & effect) == effect;

        public void Modify(StatType stat, int delta)
        {
            if (delta == 0)
            {
                return;
            }
            SetValue(stat, _values[(int)stat] + delta);
        }

        /// <summary>Records food eaten today; the best quality of the day decides nutrition at day end.</summary>
        public void RecordMeal(NutritionQuality quality)
        {
            if (quality > _bestMealToday)
            {
                _bestMealToday = quality;
            }
        }

        /// <summary>Stimulant (각성 환약) taken: suppresses hibernation drowsiness for the day.</summary>
        public void ApplyStimulant()
        {
            _stimulatedToday = true;
            SetStatus(StatusEffects.Hibernating, false);
        }

        public void SendToBrig(int days)
        {
            if (days <= 0)
            {
                return;
            }
            _brigDaysRemaining = Mathf.Max(_brigDaysRemaining, days);
            SetStatus(StatusEffects.InBrig, true);
        }

        /// <summary>Day-end simulation step. Order: brig → nutrition → instincts → drift → penalties.</summary>
        public void ProcessDayEnd(in DayEndContext context, SpeciesDataSO species)
        {
            if (_brigDaysRemaining > 0)
            {
                _brigDaysRemaining--;
                Modify(StatType.Sanity, -_config.BrigDailySanityLoss);
                Modify(StatType.Suspicion, -_config.BrigSuspicionRelief);
                if (_brigDaysRemaining == 0)
                {
                    SetStatus(StatusEffects.InBrig, false);
                }
            }

            ProcessNutrition(species);

            int sanityDrain = _config.DailySanityDrain;
            if (species != null)
            {
                sanityDrain += species.GetSeasonalSanityDrain(context.Season);
                if (species.HasTrait(SpeciesTrait.Hibernator) && context.Season == Season.Winter && !_stimulatedToday)
                {
                    sanityDrain += _config.HibernationSanityPenalty;
                }
            }
            Modify(StatType.Sanity, -sanityDrain);
            Modify(StatType.Suspicion, -_config.DailySuspicionDecay);

            if (context.Reason == DayEndReason.PassedOut)
            {
                Modify(StatType.Health, -_config.PassOutHealthPenalty);
                Modify(StatType.Sanity, -_config.PassOutSanityPenalty);
                SetStatus(StatusEffects.Exhausted, true);
            }
            else
            {
                SetStatus(StatusEffects.Exhausted, false);
                if (!HasStatus(StatusEffects.Malnourished))
                {
                    Modify(StatType.Health, _config.DailyHealthRegen);
                }
            }

            if (HasStatus(StatusEffects.Frenzied) && Sanity > 0)
            {
                SetStatus(StatusEffects.Frenzied, false);
            }
        }

        /// <summary>Morning setup for the new day (hibernation drowsiness, meal reset).</summary>
        public void ProcessDayStart(GameTime now, SpeciesDataSO species)
        {
            _bestMealToday = NutritionQuality.None;
            _stimulatedToday = false;
            bool drowsy = species != null && species.HasTrait(SpeciesTrait.Hibernator) && now.Season == Season.Winter;
            SetStatus(StatusEffects.Hibernating, drowsy);
        }

        /// <summary>Recovers from a frenzy after the brig sentence: sanity reset to a floor value.</summary>
        public void RecoverFromFrenzy()
        {
            SetStatus(StatusEffects.Frenzied, false);
            if (Sanity < _config.FrenzySanityRecovery)
            {
                SetValue(StatType.Sanity, _config.FrenzySanityRecovery);
            }
        }

        public PlayerStatsSaveData Capture() => new PlayerStatsSaveData
        {
            health = Health,
            sanity = Sanity,
            suspicion = Suspicion,
            status = (int)_status,
            bestMealToday = (int)_bestMealToday,
            gruelStreak = _gruelStreak,
            stimulatedToday = _stimulatedToday,
            brigDaysRemaining = _brigDaysRemaining,
        };

        /// <summary>Restores silently (no threshold events).</summary>
        public void Restore(PlayerStatsSaveData data)
        {
            _status = (StatusEffects)data.status;
            _bestMealToday = (NutritionQuality)data.bestMealToday;
            _gruelStreak = data.gruelStreak;
            _stimulatedToday = data.stimulatedToday;
            _brigDaysRemaining = data.brigDaysRemaining;
            _values[(int)StatType.Health] = Mathf.Clamp(data.health, 0, GetMax(StatType.Health));
            _values[(int)StatType.Sanity] = Mathf.Clamp(data.sanity, 0, GetMax(StatType.Sanity));
            _values[(int)StatType.Suspicion] = Mathf.Clamp(data.suspicion, 0, GetMax(StatType.Suspicion));
            for (int i = 0; i < StatCount; i++)
            {
                var stat = (StatType)i;
                Changed?.Invoke(new StatChange(stat, _values[i], _values[i], GetMax(stat)));
            }
            StatusChanged?.Invoke(_status);
        }

        private void ProcessNutrition(SpeciesDataSO species)
        {
            switch (_bestMealToday)
            {
                case NutritionQuality.None:
                    _gruelStreak++;
                    Modify(StatType.Health, -_config.StarvationHealthPenalty);
                    break;
                case NutritionQuality.Gruel:
                    _gruelStreak++;
                    if (species != null && species.HasTrait(SpeciesTrait.Carnivore))
                    {
                        Modify(StatType.Sanity, -_config.CarnivoreGruelSanityPenalty);
                    }
                    break;
                default:
                    _gruelStreak = 0;
                    break;
            }

            bool malnourished = _gruelStreak >= _config.GruelDaysForMalnutrition;
            SetStatus(StatusEffects.Malnourished, malnourished);
            if (malnourished)
            {
                SetValue(StatType.Health, Health);
            }
        }

        private void SetValue(StatType stat, int value)
        {
            int index = (int)stat;
            int max = GetMax(stat);
            int previous = _values[index];
            int clamped = Mathf.Clamp(value, 0, max);
            if (clamped == previous)
            {
                return;
            }
            _values[index] = clamped;
            Changed?.Invoke(new StatChange(stat, previous, clamped, max));

            if (stat == StatType.Sanity && clamped == 0 && previous > 0)
            {
                SetStatus(StatusEffects.Frenzied, true);
                SanityDepleted?.Invoke();
            }
            else if (stat == StatType.Suspicion)
            {
                int threshold = _config.FocusedInspectionSuspicion;
                if (previous < threshold && clamped >= threshold)
                {
                    FocusedInspectionTriggered?.Invoke();
                }
                if (clamped == max && previous < max)
                {
                    SuspicionMaxed?.Invoke();
                }
            }
        }

        private void SetStatus(StatusEffects effect, bool active)
        {
            StatusEffects next = active ? _status | effect : _status & ~effect;
            if (next == _status)
            {
                return;
            }
            _status = next;
            StatusChanged?.Invoke(_status);
        }
    }

    [Serializable]
    public sealed class PlayerStatsSaveData
    {
        public int health;
        public int sanity;
        public int suspicion;
        public int status;
        public int bestMealToday;
        public int gruelStreak;
        public bool stimulatedToday;
        public int brigDaysRemaining;
    }
}
