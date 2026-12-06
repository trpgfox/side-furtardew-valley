using System.Collections.Generic;
using Furtardew.EditorTools;
using Furtardew.Factions;
using Furtardew.Items;
using NUnit.Framework;

namespace Furtardew.Tests
{
    public sealed class FactionStandingsTests
    {
        private ItemDataSO _steak;
        private ItemDataSO _tea;
        private FactionDataSO _redTusk;
        private FactionDataSO _greyQuill;
        private FactionStandings _standings;

        [SetUp]
        public void SetUp()
        {
            _steak = TestData.Item("steak");
            _tea = TestData.Item("tea");
            _redTusk = TestData.Identified<FactionDataSO>("red_tusk");
            _greyQuill = TestData.Identified<FactionDataSO>("grey_quill");

            _redTusk
                .Set("_giftPreferences", new List<GiftPreference>
                {
                    new GiftPreference { Item = _steak, Affinity = 12 },
                    new GiftPreference { Item = _tea, Affinity = -3 },
                })
                .Set("_tiers", new List<FactionTier>
                {
                    new FactionTier { Threshold = 10, Title = "신병", Perks = FactionPerk.ExtortionImmunity },
                    new FactionTier { Threshold = 35, Title = "형제", Perks = FactionPerk.PrimeFarmPlot },
                })
                .Set("_rivals", new List<FactionDataSO> { _greyQuill });
            _greyQuill.Set("_tiers", new List<FactionTier>());

            _standings = new FactionStandings(new List<FactionDataSO> { _redTusk, _greyQuill, null }, TestData.FactionConfig());
        }

        [Test]
        public void Tribute_UsesPreferenceAndPenalizesRivals()
        {
            TributeResult result = _standings.ApplyTribute(_redTusk, _steak);
            Assert.AreEqual(12, result.Delta);
            Assert.AreEqual(12, _standings.GetAffinity(_redTusk));
            Assert.AreEqual(-3, _standings.GetAffinity(_greyQuill), "25% rival penalty");
        }

        [Test]
        public void RepeatedTributeSameDay_HasDiminishingReturns()
        {
            _standings.ApplyTribute(_redTusk, _steak);
            TributeResult second = _standings.ApplyTribute(_redTusk, _steak);
            Assert.AreEqual(6, second.Delta);

            _standings.ResetDailyTributes();
            Assert.AreEqual(12, _standings.PreviewTribute(_redTusk, _steak, 1));
        }

        [Test]
        public void PerksUnlockAtThresholds()
        {
            var unlocked = new List<FactionPerk>();
            _standings.PerksUnlocked += (_, perks) => unlocked.Add(perks);

            TributeResult result = _standings.ApplyTribute(_redTusk, _steak);

            Assert.AreEqual(FactionPerk.ExtortionImmunity, result.UnlockedPerks);
            Assert.IsTrue(_standings.HasPerk(FactionPerk.ExtortionImmunity));
            Assert.IsFalse(_standings.HasPerk(FactionPerk.PrimeFarmPlot));
            CollectionAssert.AreEqual(new[] { FactionPerk.ExtortionImmunity }, unlocked);

            _standings.Modify(_redTusk, -100);
            Assert.IsFalse(_standings.HasPerk(FactionPerk.ExtortionImmunity), "perks are lost when affinity drops");
        }

        [Test]
        public void Affinity_IsClamped()
        {
            _standings.Modify(_redTusk, 1000);
            Assert.AreEqual(100, _standings.GetAffinity(_redTusk));
            Assert.AreEqual(1, _redTusk.GetTierIndex(100));
        }

        [Test]
        public void CaptureRestore_RoundTripsById()
        {
            _standings.ApplyTribute(_redTusk, _steak);
            FactionSaveData data = _standings.Capture();

            var restored = new FactionStandings(new List<FactionDataSO> { _redTusk, _greyQuill }, TestData.FactionConfig());
            restored.Restore(data);

            Assert.AreEqual(12, restored.GetAffinity(_redTusk));
            Assert.AreEqual(1, restored.GetTributesToday(_redTusk));
            Assert.IsTrue(restored.HasPerk(FactionPerk.ExtortionImmunity));
        }
    }
}
