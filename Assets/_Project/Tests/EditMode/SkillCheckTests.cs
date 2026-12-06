using Furtardew.Survival;
using NUnit.Framework;

namespace Furtardew.Tests
{
    public sealed class SkillCheckTests
    {
        private static readonly SkillCheckRequest Request = new SkillCheckRequest("test", "Test", AttributeType.Dexterity, 8);

        [Test]
        public void DoubleSix_AlwaysSucceeds()
        {
            Assert.AreEqual(SkillCheckOutcome.CriticalSuccess, SkillCheck.Evaluate(6, 6, -10, 99));
        }

        [Test]
        public void DoubleOne_AlwaysFails()
        {
            Assert.AreEqual(SkillCheckOutcome.CriticalFailure, SkillCheck.Evaluate(1, 1, 20, 2));
        }

        [TestCase(3, 4, 1, 8, SkillCheckOutcome.Success)]
        [TestCase(3, 4, 0, 8, SkillCheckOutcome.Failure)]
        [TestCase(2, 1, 5, 8, SkillCheckOutcome.Success)]
        public void TotalVersusDifficulty(int d1, int d2, int mod, int dc, SkillCheckOutcome expected)
        {
            Assert.AreEqual(expected, SkillCheck.Evaluate(d1, d2, mod, dc));
        }

        [Test]
        public void SuccessChance_MatchesDistribution()
        {
            Assert.AreEqual(21f / 36f, SkillCheck.SuccessChance(0, 7), 1e-5f);
            Assert.AreEqual(1f / 36f, SkillCheck.SuccessChance(0, 13), 1e-5f, "only double six");
            Assert.AreEqual(35f / 36f, SkillCheck.SuccessChance(20, 2), 1e-5f, "only double one fails");
        }

        [Test]
        public void Service_CollectsModifiersAndRaisesResolved()
        {
            var service = new SkillCheckService(new FixedRandom(3, 4));
            service.AddSource(new FlatModifier("기본", 1));
            service.AddSource(new FlatModifier("모종삽", 2));
            SkillCheckResult raised = null;
            service.Resolved += r => raised = r;

            SkillCheckResult result = service.Roll(Request);

            Assert.AreSame(result, raised);
            Assert.AreEqual(7, result.DiceTotal);
            Assert.AreEqual(3, result.ModifierTotal);
            Assert.AreEqual(10, result.Total);
            Assert.AreEqual(2, result.Margin);
            Assert.AreEqual(2, result.Modifiers.Count);
            Assert.IsTrue(result.IsSuccess);
        }

        [Test]
        public void PlayerAttributes_IncludeSpeciesBonus()
        {
            SurvivalConfigSO config = TestData.SurvivalConfig();
            Furtardew.EditorTools.DataAuthoring.Set(config, "_baseAttributes",
                new System.Collections.Generic.List<AttributeBonus> { new AttributeBonus(AttributeType.Dexterity, 1) });
            SpeciesDataSO raccoon = TestData.Identified<SpeciesDataSO>("raccoon");
            Furtardew.EditorTools.DataAuthoring.Set(raccoon, "_attributeBonuses",
                new System.Collections.Generic.List<AttributeBonus> { new AttributeBonus(AttributeType.Dexterity, 2) });

            var attributes = new PlayerAttributes(config, raccoon);
            var service = new SkillCheckService(new FixedRandom(1, 2));
            service.AddSource(attributes);

            Assert.AreEqual(3, attributes.Get(AttributeType.Dexterity));
            Assert.AreEqual(3, SkillCheck.Sum(service.PreviewModifiers(Request)));
            Assert.AreEqual(0, SkillCheck.Sum(service.PreviewModifiers(new SkillCheckRequest("x", "x", AttributeType.Might, 8))));
        }
    }
}
