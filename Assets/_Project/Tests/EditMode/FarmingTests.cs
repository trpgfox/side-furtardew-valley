using Furtardew.Core;
using Furtardew.Farming;
using Furtardew.Items;
using Furtardew.Survival;
using NUnit.Framework;
using UnityEngine;

namespace Furtardew.Tests
{
    public sealed class FarmingTests
    {
        private static readonly Vector2Int Official = new Vector2Int(0, 0);
        private static readonly Vector2Int Hidden = new Vector2Int(5, 5);

        private ItemDataSO _cornSeed;
        private ItemDataSO _corn;
        private ItemDataSO _catnip;
        private CropDataSO _cornCrop;
        private CropDataSO _catnipCrop;
        private FarmGrid _grid;

        [SetUp]
        public void SetUp()
        {
            _cornSeed = TestData.Item("seed_corn");
            _corn = TestData.Item("corn", maxStack: 50);
            _catnip = TestData.Item("catnip", contraband: true, scent: 3);
            _cornCrop = TestData.Crop("crop_corn", _cornSeed, _corn, new[] { 1, 2 }, SeasonMask.Spring, yieldMin: 3, yieldMax: 3, quota: true);
            _catnipCrop = TestData.Crop("crop_catnip", TestData.Item("seed_catnip"), _catnip, new[] { 1 }, SeasonMask.Spring | SeasonMask.Summer, regrow: 1);
            _grid = new FarmGrid(TestData.CropDb(_cornCrop, _catnipCrop));
            _grid.AddArableCell(Official, FarmZone.Official);
            _grid.AddArableCell(Hidden, FarmZone.Hidden);
        }

        private void GrowToMaturity(Vector2Int cell, int days)
        {
            for (int i = 0; i < days; i++)
            {
                _grid.Water(cell);
                _grid.AdvanceDay(Season.Spring);
            }
        }

        [Test]
        public void Plant_RequiresTilledSoilAndMatchingSeason()
        {
            Assert.AreEqual(FarmActionResult.NotTilled, _grid.Plant(Official, _cornCrop, Season.Spring));
            _grid.Till(Official);
            Assert.AreEqual(FarmActionResult.WrongSeason, _grid.Plant(Official, _cornCrop, Season.Winter));
            Assert.AreEqual(FarmActionResult.Ok, _grid.Plant(Official, _cornCrop, Season.Spring));
            Assert.AreEqual(FarmActionResult.Occupied, _grid.Plant(Official, _cornCrop, Season.Spring));
            Assert.AreEqual(FarmActionResult.NotArable, _grid.Till(new Vector2Int(99, 99)));
        }

        [Test]
        public void Crops_GrowOnlyOnWateredDays()
        {
            _grid.Till(Official);
            _grid.Plant(Official, _cornCrop, Season.Spring);
            _grid.TryGetPlot(Official, out FarmPlot plot);

            _grid.AdvanceDay(Season.Spring);
            Assert.AreEqual(0, plot.DaysGrown, "unwatered day must not grow");

            GrowToMaturity(Official, 2);
            Assert.AreEqual(1, _cornCrop.GetStage(plot.DaysGrown));
            Assert.IsFalse(plot.IsHarvestable);

            GrowToMaturity(Official, 1);
            Assert.IsTrue(plot.IsHarvestable);
            Assert.IsFalse(plot.IsWatered, "water dries overnight");
        }

        [Test]
        public void OutOfSeasonCrops_WitherAtSeasonChange()
        {
            _grid.Till(Official);
            _grid.Plant(Official, _cornCrop, Season.Spring);
            _grid.AdvanceDay(Season.Summer);
            _grid.TryGetPlot(Official, out FarmPlot plot);
            Assert.IsTrue(plot.IsWithered);
            Assert.AreEqual(FarmActionResult.Withered, _grid.Harvest(Official, new FixedRandom(), out _, out _));
        }

        [Test]
        public void RegrowingCrop_ResetsToRegrowStage()
        {
            _grid.Till(Hidden);
            _grid.Plant(Hidden, _catnipCrop, Season.Spring);
            GrowToMaturity(Hidden, 1);

            Assert.AreEqual(FarmActionResult.Ok, _grid.Harvest(Hidden, new FixedRandom(1), out CropDataSO crop, out int yield));
            Assert.AreSame(_catnipCrop, crop);
            Assert.AreEqual(1, yield);
            _grid.TryGetPlot(Hidden, out FarmPlot plot);
            Assert.IsTrue(plot.HasCrop);
            Assert.AreEqual(0, plot.DaysGrown);
        }

        [Test]
        public void Harvest_QuotaCropOnOfficialPlot_GoesToQuota()
        {
            var (config, ledger, pockets, stats) = Rules();
            PlantMature(Official, _cornCrop, 3);

            HarvestReport report = FarmingRules.Harvest(_grid, Official, false, 0, config, ledger, pockets,
                new SkillCheckService(new FixedRandom()), stats, new FixedRandom(3));

            Assert.AreEqual(3, report.SubmittedToQuota);
            Assert.AreEqual(0, report.Pocketed);
            Assert.AreEqual(3, ledger.Submitted);
            Assert.AreEqual(0, pockets.Count(_corn));
        }

        [Test]
        public void Harvest_SuccessfulSkim_PocketsUpToLimit()
        {
            var (config, ledger, pockets, stats) = Rules();
            PlantMature(Official, _cornCrop, 3);

            HarvestReport report = FarmingRules.Harvest(_grid, Official, true, 0, config, ledger, pockets,
                new SkillCheckService(new FixedRandom(5, 4)), stats, new FixedRandom(3));

            Assert.IsTrue(report.SkimCheck.IsSuccess);
            Assert.AreEqual(2, report.Pocketed);
            Assert.AreEqual(1, report.SubmittedToQuota);
            Assert.AreEqual(2, pockets.Count(_corn));
        }

        [Test]
        public void Harvest_FailedSkim_RaisesSuspicionAndSubmitsAll()
        {
            var (config, ledger, pockets, stats) = Rules();
            PlantMature(Official, _cornCrop, 3);
            int before = stats.Suspicion;

            HarvestReport report = FarmingRules.Harvest(_grid, Official, true, 0, config, ledger, pockets,
                new SkillCheckService(new FixedRandom(2, 3)), stats, new FixedRandom(3));

            Assert.IsFalse(report.SkimCheck.IsSuccess);
            Assert.AreEqual(3, report.SubmittedToQuota);
            Assert.AreEqual(before + config.SkimFailSuspicion, stats.Suspicion);
        }

        [Test]
        public void Harvest_HiddenPlot_GoesToPockets()
        {
            var (config, ledger, pockets, stats) = Rules();
            PlantMature(Hidden, _catnipCrop, 1);

            HarvestReport report = FarmingRules.Harvest(_grid, Hidden, false, 0, config, ledger, pockets,
                new SkillCheckService(new FixedRandom()), stats, new FixedRandom(1));

            Assert.AreEqual(1, report.Pocketed);
            Assert.AreEqual(0, ledger.Submitted);
            Assert.AreEqual(1, pockets.Count(_catnip));
        }

        [Test]
        public void QuotaShortfall_AppliesPenalties()
        {
            var (config, ledger, _, stats) = Rules();
            ledger.Reset(5);
            ledger.Submit(2);
            int hp = stats.Health;
            int sanity = stats.Sanity;

            int shortfall = FarmingRules.ApplyQuotaShortfall(ledger, config, stats);

            Assert.AreEqual(3, shortfall);
            Assert.AreEqual(hp - config.ShortfallHealthPenalty, stats.Health);
            Assert.AreEqual(sanity - 3 * config.ShortfallSanityPenaltyPerUnit, stats.Sanity);
        }

        [Test]
        public void HiddenPlots_WorkableDuringSneakPhases()
        {
            DayPhaseSO night = TestData.Phase(DayPhaseType.Night, 23, ActivityFlags.Sneak);
            Assert.IsTrue(FarmingRules.IsWorkAllowed(FarmZone.Hidden, night));
            Assert.IsFalse(FarmingRules.IsWorkAllowed(FarmZone.Official, night));
        }

        [Test]
        public void CaptureRestore_RoundTrip()
        {
            PlantMature(Hidden, _catnipCrop, 1);
            var saved = _grid.Capture();

            var restored = new FarmGrid(TestData.CropDb(_cornCrop, _catnipCrop));
            restored.AddArableCell(Hidden, FarmZone.Hidden);
            restored.Restore(saved);

            restored.TryGetPlot(Hidden, out FarmPlot plot);
            Assert.AreSame(_catnipCrop, plot.Crop);
            Assert.IsTrue(plot.IsHarvestable);
        }

        private void PlantMature(Vector2Int cell, CropDataSO crop, int days)
        {
            _grid.Till(cell);
            _grid.Plant(cell, crop, Season.Spring);
            GrowToMaturity(cell, days);
        }

        private static (FarmingConfigSO, QuotaLedger, Inventory, PlayerStats) Rules()
        {
            FarmingConfigSO config = TestData.FarmingConfig(TestData.Check("skim", AttributeType.Dexterity, 8));
            var ledger = new QuotaLedger();
            ledger.Reset(config.DailyQuota);
            return (config, ledger, new Inventory(6), new PlayerStats(TestData.SurvivalConfig()));
        }
    }
}
