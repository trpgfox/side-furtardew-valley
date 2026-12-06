using System.Collections.Generic;
using Furtardew.EditorTools;
using Furtardew.Items;
using Furtardew.Survival;
using NUnit.Framework;

namespace Furtardew.Tests
{
    public sealed class InventoryTests
    {
        private ItemDataSO _corn;
        private ItemDataSO _liquor;

        [SetUp]
        public void SetUp()
        {
            _corn = TestData.Item("corn", maxStack: 10);
            _liquor = TestData.Item("liquor", maxStack: 5, contraband: true, scent: 5);
        }

        [Test]
        public void Add_FillsStacksThenSpillsToNewSlots()
        {
            var inventory = new Inventory(3);
            Assert.AreEqual(0, inventory.Add(_corn, 7));
            Assert.AreEqual(0, inventory.Add(_corn, 7));
            Assert.AreEqual(10, inventory[0].Count);
            Assert.AreEqual(4, inventory[1].Count);
            Assert.AreEqual(14, inventory.Count(_corn));
        }

        [Test]
        public void Add_ReturnsRemainderWhenFull()
        {
            var inventory = new Inventory(1);
            Assert.AreEqual(5, inventory.Add(_corn, 15));
            Assert.AreEqual(10, inventory.Count(_corn));
            Assert.IsFalse(inventory.CanAdd(_liquor, 1));
        }

        [Test]
        public void TryRemove_IsAllOrNothing()
        {
            var inventory = new Inventory(2);
            inventory.Add(_corn, 4);
            Assert.IsFalse(inventory.TryRemove(_corn, 5));
            Assert.AreEqual(4, inventory.Count(_corn));
            Assert.IsTrue(inventory.TryRemove(_corn, 4));
            Assert.IsTrue(inventory.IsEmpty);
        }

        [Test]
        public void RemoveWhere_ConfiscatesContrabandOnly()
        {
            var inventory = new Inventory(4);
            inventory.Add(_corn, 3);
            inventory.Add(_liquor, 2);
            var removed = new List<ItemStack>();

            int count = inventory.RemoveWhere(item => item.IsContraband, removed);

            Assert.AreEqual(2, count);
            Assert.AreEqual(1, removed.Count);
            Assert.AreSame(_liquor, removed[0].Item);
            Assert.AreEqual(3, inventory.Count(_corn));
        }

        [Test]
        public void CaptureRestore_RoundTripsById()
        {
            var inventory = new Inventory(4);
            inventory.Add(_corn, 3);
            inventory.Add(_liquor, 1);
            InventorySaveData data = inventory.Capture();

            var restored = new Inventory(4);
            restored.Restore(data, TestData.ItemDb(_corn, _liquor));

            Assert.AreEqual(3, restored.Count(_corn));
            Assert.AreEqual(1, restored.Count(_liquor));
        }

        [Test]
        public void CarriedItems_GrantBonusOncePerItemType()
        {
            ItemDataSO trowel = TestData.Item("trowel", maxStack: 1)
                .Set("_carriedBonuses", new List<AttributeBonus> { new AttributeBonus(AttributeType.Dexterity, 1) });
            var inventory = new Inventory(3);
            inventory.Add(trowel, 2);
            var source = new CarriedItemModifierSource(inventory);
            var results = new List<SkillModifier>();

            source.CollectModifiers(new SkillCheckRequest("x", "x", AttributeType.Dexterity, 8), results);

            Assert.AreEqual(1, results.Count);
            Assert.AreEqual(1, results[0].Value);
        }
    }

    public sealed class CraftingTests
    {
        private ItemDataSO _corn;
        private ItemDataSO _liquor;
        private RecipeDataSO _recipe;
        private PlayerStats _stats;

        [SetUp]
        public void SetUp()
        {
            _corn = TestData.Item("corn");
            _liquor = TestData.Item("liquor", contraband: true, scent: 5);
            _recipe = TestData.Identified<RecipeDataSO>("recipe_liquor")
                .Set("_ingredients", new List<ItemStack> { new ItemStack(_corn, 3) })
                .Set("_output", new ItemStack(_liquor, 1))
                .Set("_station", CraftStation.Kitchen)
                .Set("_suspicionOnFailure", 8);
            _stats = new PlayerStats(TestData.SurvivalConfig());
        }

        [Test]
        public void Craft_WithoutCheck_ConsumesAndProduces()
        {
            var inventory = new Inventory(4);
            inventory.Add(_corn, 4);

            CraftResult result = Crafting.Craft(_recipe, inventory, CraftStation.Kitchen, new SkillCheckService(new FixedRandom()), _stats);

            Assert.IsTrue(result.Crafted);
            Assert.AreEqual(1, inventory.Count(_corn));
            Assert.AreEqual(1, inventory.Count(_liquor));
        }

        [Test]
        public void Craft_RejectsWrongStationAndMissingIngredients()
        {
            var inventory = new Inventory(4);
            inventory.Add(_corn, 2);
            Assert.AreEqual(CraftFailureReason.WrongStation, Crafting.Validate(_recipe, inventory, CraftStation.Workshop));
            Assert.AreEqual(CraftFailureReason.MissingIngredients, Crafting.Validate(_recipe, inventory, CraftStation.Kitchen));
        }

        [Test]
        public void Craft_FailedCovertCheck_LosesIngredientsAndRaisesSuspicion()
        {
            _recipe.Set("_skillCheck", TestData.Check("covert", AttributeType.Stealth, 9));
            var inventory = new Inventory(4);
            inventory.Add(_corn, 3);
            int suspicionBefore = _stats.Suspicion;

            CraftResult result = Crafting.Craft(_recipe, inventory, CraftStation.Kitchen, new SkillCheckService(new FixedRandom(2, 3)), _stats);

            Assert.IsFalse(result.Crafted);
            Assert.AreEqual(CraftFailureReason.CheckFailed, result.Reason);
            Assert.AreEqual(0, inventory.Count(_corn));
            Assert.AreEqual(0, inventory.Count(_liquor));
            Assert.AreEqual(suspicionBefore + 8, _stats.Suspicion);
        }

        [Test]
        public void Craft_CriticalSuccess_GivesBonusOutput()
        {
            _recipe.Set("_skillCheck", TestData.Check("covert", AttributeType.Stealth, 9));
            var inventory = new Inventory(4);
            inventory.Add(_corn, 3);

            CraftResult result = Crafting.Craft(_recipe, inventory, CraftStation.Kitchen, new SkillCheckService(new FixedRandom(6, 6)), _stats);

            Assert.IsTrue(result.Crafted);
            Assert.AreEqual(2, inventory.Count(_liquor));
        }

        [Test]
        public void Craft_NoSpace_RollsBack()
        {
            ItemDataSO filler = TestData.Item("filler", maxStack: 1);
            var inventory = new Inventory(2);
            inventory.Add(_corn, 3);
            inventory.Add(filler, 1);
            _recipe.Set("_output", new ItemStack(_liquor, 2)).Set("_ingredients", new List<ItemStack> { new ItemStack(_corn, 1) });
            ItemDataSO tinyLiquor = _liquor.Set("_maxStack", 1);

            CraftResult result = Crafting.Craft(_recipe, inventory, CraftStation.Kitchen, new SkillCheckService(new FixedRandom()), _stats);

            Assert.IsFalse(result.Crafted);
            Assert.AreEqual(CraftFailureReason.NoSpace, result.Reason);
            Assert.AreEqual(3, inventory.Count(_corn));
            Assert.AreEqual(0, inventory.Count(tinyLiquor));
        }
    }
}
