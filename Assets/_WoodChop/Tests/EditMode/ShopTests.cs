using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace WoodChop.Tests
{
    internal static class ShopTestFactory
    {
        public static ToolDefinition Tool(int price)
        {
            ToolDefinition tool = ScriptableObject.CreateInstance<ToolDefinition>();
            Set(tool, "price", price);
            return tool;
        }

        public static AbilityDefinition Ability(AbilityKind kind, int basePrice, float growth, float perLevel)
        {
            AbilityDefinition ability = ScriptableObject.CreateInstance<AbilityDefinition>();
            Set(ability, "kind", kind);
            Set(ability, "basePrice", basePrice);
            Set(ability, "priceGrowth", growth);
            Set(ability, "perLevelValue", perLevel);
            return ability;
        }

        public static void Set(object target, string name, object value)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(field, "field not found: " + name);
            field.SetValue(target, value);
        }

        public static void Destroy(Object target)
        {
            Object.DestroyImmediate(target);
        }
    }

    public sealed class ShopMathTests
    {
        [Test]
        public void Cost_LevelZero_IsBasePrice()
        {
            Assert.AreEqual(50, ShopMath.Cost(50, 1.6f, 0));
        }

        [Test]
        public void Cost_LevelOne_UsesGrowth()
        {
            Assert.AreEqual(80, ShopMath.Cost(50, 1.6f, 1));
        }

        [Test]
        public void Cost_LevelTwo_UsesPower()
        {
            Assert.AreEqual(256, ShopMath.Cost(100, 1.6f, 2));
        }

        [Test]
        public void PurchaseLabel_WithoutMoney_ShowsRequiredPrice()
        {
            Assert.AreEqual("必要 $100", ShopMath.PurchaseLabel("購入", 100, 40, false));
        }

        [Test]
        public void PurchaseLabel_WithExactMoney_ShowsBuy()
        {
            Assert.AreEqual("購入 $100", ShopMath.PurchaseLabel("購入", 100, 100, false));
        }

        [Test]
        public void PurchaseLabel_WithEnoughMoney_ShowsBuy()
        {
            Assert.AreEqual("購入 $100", ShopMath.PurchaseLabel("購入", 100, 150, false));
        }

        [Test]
        public void PurchaseLabel_Owned_ShowsOwned()
        {
            Assert.AreEqual("購入済み", ShopMath.PurchaseLabel("購入", 100, 150, true));
        }

        [Test]
        public void PurchaseLabel_OwnedWithoutMoney_StillShowsOwned()
        {
            Assert.AreEqual("購入済み", ShopMath.PurchaseLabel("購入", 100, 0, true));
        }

        [Test]
        public void PurchaseLabel_AbilityUsesUpgradeVerb()
        {
            Assert.AreEqual("強化 $70", ShopMath.PurchaseLabel("強化", 70, 100, false));
            Assert.AreEqual("必要 $70", ShopMath.PurchaseLabel("強化", 70, 0, false));
        }
    }

    public sealed class ToolLoadoutTests
    {
        [Test]
        public void TryEquip_UnownedTool_Fails()
        {
            ToolDefinition tool = ShopTestFactory.Tool(100);
            try
            {
                ToolLoadout loadout = new ToolLoadout();

                Assert.IsFalse(loadout.TryEquip(tool));
                Assert.IsNull(loadout.Equipped);
            }
            finally
            {
                ShopTestFactory.Destroy(tool);
            }
        }

        [Test]
        public void TryEquip_OwnedTool_Equips()
        {
            ToolDefinition tool = ShopTestFactory.Tool(100);
            try
            {
                ToolLoadout loadout = new ToolLoadout();
                loadout.Add(tool, false);

                Assert.IsTrue(loadout.TryEquip(tool));
                Assert.AreEqual(tool, loadout.Equipped);
            }
            finally
            {
                ShopTestFactory.Destroy(tool);
            }
        }
    }

    public sealed class ShopLogicToolTests
    {
        [Test]
        public void BuyTool_ChargesPriceAndEquips()
        {
            ToolDefinition tool = ShopTestFactory.Tool(100);
            try
            {
                Wallet wallet = new Wallet();
                wallet.Add(150);
                ToolLoadout loadout = new ToolLoadout();

                Assert.IsTrue(ShopLogic.TryBuyTool(wallet, loadout, tool));
                Assert.AreEqual(50, wallet.Money);
                Assert.IsTrue(loadout.IsOwned(tool));
                Assert.AreEqual(tool, loadout.Equipped);
            }
            finally
            {
                ShopTestFactory.Destroy(tool);
            }
        }

        [Test]
        public void BuyTool_WithoutEnoughMoney_FailsAndKeepsMoney()
        {
            ToolDefinition tool = ShopTestFactory.Tool(100);
            try
            {
                Wallet wallet = new Wallet();
                wallet.Add(40);
                ToolLoadout loadout = new ToolLoadout();

                Assert.IsFalse(ShopLogic.TryBuyTool(wallet, loadout, tool));
                Assert.AreEqual(40, wallet.Money);
                Assert.IsFalse(loadout.IsOwned(tool));
            }
            finally
            {
                ShopTestFactory.Destroy(tool);
            }
        }

        [Test]
        public void BuyTool_WhenAlreadyOwned_Fails()
        {
            ToolDefinition tool = ShopTestFactory.Tool(100);
            try
            {
                Wallet wallet = new Wallet();
                wallet.Add(300);
                ToolLoadout loadout = new ToolLoadout();
                loadout.Add(tool, true);

                Assert.IsFalse(ShopLogic.TryBuyTool(wallet, loadout, tool));
                Assert.AreEqual(300, wallet.Money);
            }
            finally
            {
                ShopTestFactory.Destroy(tool);
            }
        }
    }

    public sealed class ShopLogicAbilityTests
    {
        [Test]
        public void LevelUp_FirstLevelChargesBasePrice()
        {
            AbilityDefinition ability = ShopTestFactory.Ability(AbilityKind.SwingSpeed, 50, 1.6f, 0.95f);
            try
            {
                Wallet wallet = new Wallet();
                wallet.Add(200);
                AbilityLevels levels = new AbilityLevels();

                Assert.IsTrue(ShopLogic.TryLevelUp(wallet, levels, ability));
                Assert.AreEqual(1, levels.GetLevel(AbilityKind.SwingSpeed));
                Assert.AreEqual(150, wallet.Money);
            }
            finally
            {
                ShopTestFactory.Destroy(ability);
            }
        }

        [Test]
        public void LevelUp_SecondLevelChargesGrownPrice()
        {
            AbilityDefinition ability = ShopTestFactory.Ability(AbilityKind.SwingSpeed, 50, 1.6f, 0.95f);
            try
            {
                Wallet wallet = new Wallet();
                wallet.Add(130);
                AbilityLevels levels = new AbilityLevels();

                Assert.IsTrue(ShopLogic.TryLevelUp(wallet, levels, ability));
                Assert.IsTrue(ShopLogic.TryLevelUp(wallet, levels, ability));
                Assert.AreEqual(2, levels.GetLevel(AbilityKind.SwingSpeed));
                Assert.AreEqual(0, wallet.Money);
            }
            finally
            {
                ShopTestFactory.Destroy(ability);
            }
        }

        [Test]
        public void LevelUp_WithoutEnoughMoney_DoesNotLevel()
        {
            AbilityDefinition ability = ShopTestFactory.Ability(AbilityKind.Capacity, 70, 1.5f, 10f);
            try
            {
                Wallet wallet = new Wallet();
                wallet.Add(60);
                AbilityLevels levels = new AbilityLevels();

                Assert.IsFalse(ShopLogic.TryLevelUp(wallet, levels, ability));
                Assert.AreEqual(0, levels.GetLevel(AbilityKind.Capacity));
                Assert.AreEqual(60, wallet.Money);
            }
            finally
            {
                ShopTestFactory.Destroy(ability);
            }
        }
    }

    public sealed class AbilityLevelsTests
    {
        [Test]
        public void SwingMultiplier_AppliesPerLevel()
        {
            AbilityLevels levels = new AbilityLevels();
            levels.LevelUp(AbilityKind.SwingSpeed);
            levels.LevelUp(AbilityKind.SwingSpeed);

            Assert.AreEqual(0.9025f, levels.SwingMultiplier(0.95f), 0.0001f);
        }

        [Test]
        public void MoveSpeedBonus_AddsPerLevel()
        {
            AbilityLevels levels = new AbilityLevels();
            levels.LevelUp(AbilityKind.MoveSpeed);
            levels.LevelUp(AbilityKind.MoveSpeed);

            Assert.AreEqual(0.6f, levels.MoveSpeedBonus(0.3f), 0.0001f);
        }

        [Test]
        public void CapacityBonus_AddsPerLevel()
        {
            AbilityLevels levels = new AbilityLevels();
            levels.LevelUp(AbilityKind.Capacity);

            Assert.AreEqual(10, levels.CapacityBonus(10));
        }

        [Test]
        public void LogPriceBonus_AddsPerLevel()
        {
            AbilityLevels levels = new AbilityLevels();
            levels.LevelUp(AbilityKind.LogValue);
            levels.LevelUp(AbilityKind.LogValue);

            Assert.AreEqual(2, levels.LogPriceBonus(1));
        }

        [Test]
        public void LogPriceBonus_WithNoLevels_IsZero()
        {
            AbilityLevels levels = new AbilityLevels();

            Assert.AreEqual(0, levels.LogPriceBonus(1));
        }
    }

    public sealed class AbilityMathTests
    {
        [Test]
        public void SwingInterval_ScalesWithMultiplier()
        {
            Assert.AreEqual(0.56f, AbilityMath.SwingInterval(0.8f, 0.7f), 0.0001f);
        }

        [Test]
        public void SwingInterval_StopsAtMinimum()
        {
            Assert.AreEqual(AbilityMath.MinSwingInterval, AbilityMath.SwingInterval(0.1f, 1f), 0.0001f);
        }
    }
}
