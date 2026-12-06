using Furtardew.Items;
using Furtardew.Stealth;
using Furtardew.Survival;
using NUnit.Framework;

namespace Furtardew.Tests
{
    public sealed class InspectionTests
    {
        private ItemDataSO _liquor;
        private ItemDataSO _herbPouch;
        private ItemDataSO _corn;
        private InspectionConfigSO _config;
        private PlayerStats _stats;

        [SetUp]
        public void SetUp()
        {
            _liquor = TestData.Item("liquor", contraband: true, scent: 5);
            _herbPouch = TestData.Item("herb_pouch", conceal: 6);
            _corn = TestData.Item("corn");
            _config = TestData.InspectionConfig(TestData.Check("scent", AttributeType.Stealth, 7));
            _stats = new PlayerStats(TestData.SurvivalConfig());
        }

        private Inventory Locker(params (ItemDataSO item, int count)[] items)
        {
            var locker = new Inventory(8);
            foreach (var (item, count) in items) locker.Add(item, count);
            return locker;
        }

        [Test]
        public void Evaluate_SumsScentAndConcealment()
        {
            ScentProfile scent = InspectionResolver.Evaluate(Locker((_liquor, 2), (_herbPouch, 1), (_corn, 5)));
            Assert.AreEqual(10, scent.RawScent);
            Assert.AreEqual(6, scent.Concealment);
            Assert.AreEqual(4, scent.NetScent);
            Assert.AreEqual(2, scent.ContrabandCount);
        }

        [Test]
        public void NoContraband_IsCleanAndRelievesSuspicion()
        {
            _stats.Modify(StatType.Suspicion, 20);
            int before = _stats.Suspicion;
            InspectionReport report = InspectionResolver.Resolve(Locker((_corn, 3)), _config, new SkillCheckService(new FixedRandom()), _stats, 0);
            Assert.AreEqual(InspectionOutcome.Clean, report.Outcome);
            Assert.AreEqual(before - _config.SuspicionReliefOnClean, _stats.Suspicion);
        }

        [Test]
        public void FullyMaskedScent_PassesWithoutRoll()
        {
            InspectionReport report = InspectionResolver.Resolve(Locker((_liquor, 1), (_herbPouch, 1)), _config,
                new SkillCheckService(new FixedRandom()), _stats, 0);
            Assert.AreEqual(InspectionOutcome.Concealed, report.Outcome);
            Assert.IsNull(report.Check);
        }

        [Test]
        public void Difficulty_RisesWithUnmaskedScent()
        {
            ScentProfile scent = InspectionResolver.Evaluate(Locker((_liquor, 2)));
            Assert.AreEqual(7 + 10 / _config.ScentPerDifficultyStep + 2, InspectionResolver.GetDifficulty(scent, _config, 2));
        }

        [Test]
        public void FailedCheck_ConfiscatesContrabandAndSendsToBrig()
        {
            Inventory locker = Locker((_liquor, 2), (_corn, 3));
            int suspicion = _stats.Suspicion;

            InspectionReport report = InspectionResolver.Resolve(locker, _config, new SkillCheckService(new FixedRandom(2, 3)), _stats, 0);

            Assert.AreEqual(InspectionOutcome.Caught, report.Outcome);
            Assert.AreEqual(0, locker.Count(_liquor));
            Assert.AreEqual(3, locker.Count(_corn));
            Assert.AreEqual(1, report.Confiscated.Count);
            Assert.AreEqual(suspicion + _config.SuspicionOnCaught, _stats.Suspicion);
            Assert.AreEqual(_config.BrigDaysOnCaught, _stats.BrigDaysRemaining);
        }

        [Test]
        public void CriticalFailure_IsRedHandedWithLongerSentence()
        {
            InspectionReport report = InspectionResolver.Resolve(Locker((_liquor, 1)), _config, new SkillCheckService(new FixedRandom(1, 1)), _stats, 0);
            Assert.AreEqual(InspectionOutcome.CaughtRedHanded, report.Outcome);
            Assert.AreEqual(_config.BrigDaysOnCriticalFailure, report.BrigDays);
        }

        [Test]
        public void SuccessfulCheck_Bluffs()
        {
            Inventory locker = Locker((_liquor, 1));
            InspectionReport report = InspectionResolver.Resolve(locker, _config, new SkillCheckService(new FixedRandom(6, 5)), _stats, 0);
            Assert.AreEqual(InspectionOutcome.Bluffed, report.Outcome);
            Assert.AreEqual(1, locker.Count(_liquor));
        }

        [Test]
        public void Scheduler_TriggersOnScheduleFocusAndOnlyRollsOncePerDay()
        {
            var scheduler = new InspectionScheduler(firstScheduledDay: 6);
            var noRandomHit = new FixedRandom(99, 99, 99, 0);

            Assert.IsFalse(scheduler.RollForDay(0, 0, _config, noRandomHit));
            Assert.IsTrue(scheduler.RollForDay(1, _config.FocusedSuspicionThreshold, _config, noRandomHit), "focused");
            Assert.IsTrue(scheduler.RollForDay(1, 0, _config, noRandomHit), "same day is cached");
            Assert.IsTrue(scheduler.RollForDay(6, 0, _config, noRandomHit), "scheduled");
            Assert.AreEqual(6 + _config.ScheduledIntervalDays, scheduler.NextScheduledDay);
            Assert.IsTrue(scheduler.RollForDay(7, 0, _config, noRandomHit), "random hit");
        }
    }
}
