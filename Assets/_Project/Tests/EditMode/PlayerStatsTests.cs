using Furtardew.Core;
using Furtardew.EditorTools;
using Furtardew.Survival;
using NUnit.Framework;

namespace Furtardew.Tests
{
    public sealed class PlayerStatsTests
    {
        private SurvivalConfigSO _config;
        private PlayerStats _stats;

        [SetUp]
        public void SetUp()
        {
            _config = TestData.SurvivalConfig();
            _stats = new PlayerStats(_config);
        }

        private static DayEndContext DayEnd(Season season = Season.Spring, DayEndReason reason = DayEndReason.Slept) =>
            new DayEndContext(new GameTime((int)season * GameCalendar.DaysPerSeason, 0), reason);

        [Test]
        public void Modify_ClampsToRange()
        {
            _stats.Modify(StatType.Health, 1000);
            Assert.AreEqual(_config.MaxHealth, _stats.Health);
            _stats.Modify(StatType.Health, -1000);
            Assert.AreEqual(0, _stats.Health);
        }

        [Test]
        public void SanityDepleted_FiresOnceOnCrossing()
        {
            int fired = 0;
            _stats.SanityDepleted += () => fired++;
            _stats.Modify(StatType.Sanity, -1000);
            _stats.Modify(StatType.Sanity, -5);
            Assert.AreEqual(1, fired);
            Assert.IsTrue(_stats.HasStatus(StatusEffects.Frenzied));
        }

        [Test]
        public void FocusedInspection_FiresWhenCrossingThresholdUpward()
        {
            int fired = 0;
            _stats.FocusedInspectionTriggered += () => fired++;
            _stats.Modify(StatType.Suspicion, _config.FocusedInspectionSuspicion);
            _stats.Modify(StatType.Suspicion, 5);
            Assert.AreEqual(1, fired);
        }

        [Test]
        public void GruelOnlyDiet_CausesMalnutritionAndCapsHealth()
        {
            _stats.Modify(StatType.Health, 1000);
            for (int i = 0; i < _config.GruelDaysForMalnutrition; i++)
            {
                _stats.ProcessDayStart(new GameTime(i, 0), null);
                _stats.RecordMeal(NutritionQuality.Gruel);
                _stats.ProcessDayEnd(DayEnd(), null);
            }
            Assert.IsTrue(_stats.HasStatus(StatusEffects.Malnourished));
            Assert.AreEqual(_config.MaxHealth - _config.MalnourishedMaxHealthPenalty, _stats.GetMax(StatType.Health));
            Assert.LessOrEqual(_stats.Health, _stats.GetMax(StatType.Health));

            _stats.ProcessDayStart(new GameTime(10, 0), null);
            _stats.RecordMeal(NutritionQuality.Rich);
            _stats.ProcessDayEnd(DayEnd(), null);
            Assert.IsFalse(_stats.HasStatus(StatusEffects.Malnourished));
        }

        [Test]
        public void Hibernator_LosesExtraSanityInWinterUnlessStimulated()
        {
            SpeciesDataSO bear = TestData.Identified<SpeciesDataSO>("bear").Set("_traits", SpeciesTrait.Hibernator);

            var drowsy = new PlayerStats(_config);
            drowsy.RecordMeal(NutritionQuality.Normal);
            drowsy.ProcessDayEnd(DayEnd(Season.Winter), bear);

            var awake = new PlayerStats(_config);
            awake.RecordMeal(NutritionQuality.Normal);
            awake.ApplyStimulant();
            awake.ProcessDayEnd(DayEnd(Season.Winter), bear);

            Assert.AreEqual(awake.Sanity - _config.HibernationSanityPenalty, drowsy.Sanity);
        }

        [Test]
        public void PassingOut_AppliesPenaltyAndExhaustion()
        {
            _stats.RecordMeal(NutritionQuality.Normal);
            int hp = _stats.Health;
            _stats.ProcessDayEnd(DayEnd(reason: DayEndReason.PassedOut), null);
            Assert.AreEqual(hp - _config.PassOutHealthPenalty, _stats.Health);
            Assert.IsTrue(_stats.HasStatus(StatusEffects.Exhausted));
        }

        [Test]
        public void Brig_CountsDownAndReleases()
        {
            _stats.SendToBrig(2);
            Assert.IsTrue(_stats.IsInBrig);
            _stats.RecordMeal(NutritionQuality.Gruel);
            _stats.ProcessDayEnd(DayEnd(), null);
            Assert.IsTrue(_stats.IsInBrig);
            _stats.ProcessDayEnd(DayEnd(), null);
            Assert.IsFalse(_stats.IsInBrig);
            Assert.IsFalse(_stats.HasStatus(StatusEffects.InBrig));
        }

        [Test]
        public void CaptureRestore_RoundTrip()
        {
            _stats.Modify(StatType.Suspicion, 33);
            _stats.SendToBrig(3);
            PlayerStatsSaveData data = _stats.Capture();

            var restored = new PlayerStats(_config);
            restored.Restore(data);

            Assert.AreEqual(_stats.Suspicion, restored.Suspicion);
            Assert.AreEqual(3, restored.BrigDaysRemaining);
            Assert.IsTrue(restored.HasStatus(StatusEffects.InBrig));
        }
    }
}
