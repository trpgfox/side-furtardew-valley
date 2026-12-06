using System.Collections.Generic;
using Furtardew.Core;
using NUnit.Framework;

namespace Furtardew.Tests
{
    public sealed class ScheduleClockTests
    {
        private ScheduleClock _clock;
        private List<string> _log;

        [SetUp]
        public void SetUp()
        {
            _clock = new ScheduleClock(TestData.Schedule(), new GameTime(0, 0));
            _log = new List<string>();
            _clock.PhaseChanged += (_, current) => _log.Add("phase:" + current.PhaseType);
            _clock.DayEnding += ctx => _log.Add("end:" + ctx.Reason);
            _clock.DayStarted += now => _log.Add("start:" + now.Day);
        }

        [Test]
        public void StartsInFirstPhase()
        {
            Assert.AreEqual(DayPhaseType.Reveille, _clock.CurrentPhase.PhaseType);
            Assert.AreEqual(6, _clock.Now.ClockHour);
        }

        [Test]
        public void Advance_CrossingBoundary_RaisesPhaseChanged()
        {
            _clock.Advance(50);
            Assert.IsEmpty(_log);
            _clock.Advance(10);
            CollectionAssert.AreEqual(new[] { "phase:FarmLabor" }, _log);
        }

        [Test]
        public void Advance_LargeJump_RaisesEveryIntermediatePhaseInOrder()
        {
            _clock.Advance(GameCalendar.ClockToOffset(23, 30));
            CollectionAssert.AreEqual(new[] { "phase:FarmLabor", "phase:SelfCriticism", "phase:Night" }, _log);
            Assert.AreEqual(23, _clock.Now.ClockHour);
        }

        [Test]
        public void Advance_PastPassOut_EndsDayAsPassedOut()
        {
            _clock.Advance(GameCalendar.MinutesPerDay);
            Assert.Contains("end:PassedOut", _log);
            Assert.AreEqual(1, _clock.Now.Day);
            Assert.AreEqual(0, _clock.Now.Minute);
            Assert.AreEqual(DayPhaseType.Reveille, _clock.CurrentPhase.PhaseType);
        }

        [Test]
        public void EndDay_RaisesEndingThenStartThenPhaseReset()
        {
            _clock.Advance(120);
            _log.Clear();
            _clock.EndDay(DayEndReason.Slept);
            CollectionAssert.AreEqual(new[] { "end:Slept", "start:1", "phase:Reveille" }, _log);
        }

        [Test]
        public void AdvanceToPhase_OnlyMovesForward()
        {
            Assert.IsTrue(_clock.AdvanceToPhase(DayPhaseType.SelfCriticism));
            Assert.AreEqual(19, _clock.Now.ClockHour);
            Assert.IsFalse(_clock.AdvanceToPhase(DayPhaseType.FarmLabor));
        }

        [Test]
        public void Restore_DoesNotRaiseEvents()
        {
            _clock.Restore(new GameTime(3, GameCalendar.ClockToOffset(20, 0)));
            Assert.IsEmpty(_log);
            Assert.AreEqual(DayPhaseType.SelfCriticism, _clock.CurrentPhase.PhaseType);
        }

        [Test]
        public void GameTime_CalendarMath()
        {
            var summerFirst = new GameTime(GameCalendar.DaysPerSeason, 0);
            Assert.AreEqual(Season.Summer, summerFirst.Season);
            Assert.AreEqual(1, summerFirst.DayOfSeason);

            var nextYear = new GameTime(GameCalendar.DaysPerYear, 0);
            Assert.AreEqual(2, nextYear.Year);
            Assert.AreEqual(Season.Spring, nextYear.Season);

            var twoAm = new GameTime(0, GameCalendar.ClockToOffset(2, 0));
            Assert.AreEqual(2, twoAm.ClockHour);
            Assert.AreEqual(20 * GameCalendar.MinutesPerHour, twoAm.Minute);
        }

        [Test]
        public void Schedule_Validation_RejectsUnsortedPhases()
        {
            DailyScheduleSO bad = TestData.So<DailyScheduleSO>();
            bad.EditorSetup(new[]
            {
                TestData.Phase(DayPhaseType.Reveille, 6),
                TestData.Phase(DayPhaseType.Night, 23),
                TestData.Phase(DayPhaseType.FarmLabor, 7),
            }, 4);
            Assert.IsFalse(bad.IsValid(out _));
        }
    }
}
