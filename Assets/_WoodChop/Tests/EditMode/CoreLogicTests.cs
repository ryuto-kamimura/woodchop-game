using NUnit.Framework;

namespace WoodChop.Tests
{
    public sealed class WalletTests
    {
        [Test]
        public void Add_IncreasesMoney()
        {
            Wallet wallet = new Wallet();

            wallet.Add(40);

            Assert.AreEqual(40, wallet.Money);
        }

        [Test]
        public void TrySpend_WithEnoughMoney_DecreasesMoney()
        {
            Wallet wallet = new Wallet();
            wallet.Add(100);

            bool spent = wallet.TrySpend(60);

            Assert.IsTrue(spent);
            Assert.AreEqual(40, wallet.Money);
        }

        [Test]
        public void TrySpend_WithoutEnoughMoney_KeepsMoney()
        {
            Wallet wallet = new Wallet();
            wallet.Add(10);

            bool spent = wallet.TrySpend(50);

            Assert.IsFalse(spent);
            Assert.AreEqual(10, wallet.Money);
        }
    }

    public sealed class LogInventoryTests
    {
        [Test]
        public void Add_StopsAtCapacity()
        {
            LogInventory inventory = new LogInventory(20);

            Assert.AreEqual(15, inventory.Add(15));
            Assert.AreEqual(5, inventory.Add(10));
            Assert.AreEqual(20, inventory.Logs);
            Assert.IsTrue(inventory.IsFull);
        }

        [Test]
        public void Add_WhenFull_ReturnsZero()
        {
            LogInventory inventory = new LogInventory(1);
            inventory.Add(1);

            Assert.AreEqual(0, inventory.Add(1));
        }

        [Test]
        public void Clear_EmptiesInventoryAndReturnsLogs()
        {
            LogInventory inventory = new LogInventory(20);
            inventory.Add(8);

            Assert.AreEqual(8, inventory.Clear());
            Assert.AreEqual(0, inventory.Logs);
        }

        [Test]
        public void SetCapacity_TrimsLogsOverCapacity()
        {
            LogInventory inventory = new LogInventory(20);
            inventory.Add(15);

            inventory.SetCapacity(10);

            Assert.AreEqual(10, inventory.Capacity);
            Assert.AreEqual(10, inventory.Logs);
        }
    }

    public sealed class TreeStateTests
    {
        [Test]
        public void Chop_ReturnsDamageAndReducesRemainingLogs()
        {
            TreeState tree = new TreeState(10);

            Assert.AreEqual(3, tree.Chop(3));
            Assert.AreEqual(7, tree.RemainingLogs);
        }

        [Test]
        public void Chop_DoesNotTakeMoreThanRemaining()
        {
            TreeState tree = new TreeState(10);

            Assert.AreEqual(10, tree.Chop(25));
            Assert.IsTrue(tree.IsFelled);
        }

        [Test]
        public void Chop_AfterFelled_ReturnsZero()
        {
            TreeState tree = new TreeState(1);
            tree.Chop(1);

            Assert.AreEqual(0, tree.Chop(1));
        }
    }

    public sealed class IslandProgressTests
    {
        [Test]
        public void Register_AddsToTotalAndRemaining()
        {
            IslandProgress progress = new IslandProgress();

            progress.Register(30);

            Assert.AreEqual(30, progress.Total);
            Assert.AreEqual(30, progress.Remaining);
            Assert.IsFalse(progress.IsCleared);
        }

        [Test]
        public void NotifyFelled_ClearsIslandWhenAllTreesGone()
        {
            IslandProgress progress = new IslandProgress();
            progress.Register(2);

            progress.NotifyFelled();
            Assert.IsFalse(progress.IsCleared);

            progress.NotifyFelled();
            Assert.IsTrue(progress.IsCleared);
            Assert.AreEqual(0, progress.Remaining);
        }

        [Test]
        public void NotifyFelled_BeforeRegister_DoesNothing()
        {
            IslandProgress progress = new IslandProgress();

            progress.NotifyFelled();

            Assert.AreEqual(0, progress.Remaining);
            Assert.IsFalse(progress.IsCleared);
        }
    }

    public sealed class EconomyTests
    {
        [Test]
        public void SellAll_AddsMoneyAndClearsLogs()
        {
            Wallet wallet = new Wallet();
            LogInventory inventory = new LogInventory(20);
            inventory.Add(10);

            int earned = Economy.SellAll(wallet, inventory, 2);

            Assert.AreEqual(20, earned);
            Assert.AreEqual(20, wallet.Money);
            Assert.AreEqual(0, inventory.Logs);
        }

        [Test]
        public void SellAll_WithNoLogs_EarnsNothing()
        {
            Wallet wallet = new Wallet();
            LogInventory inventory = new LogInventory(20);

            int earned = Economy.SellAll(wallet, inventory, 2);

            Assert.AreEqual(0, earned);
            Assert.AreEqual(0, wallet.Money);
        }

        [Test]
        public void SellAll_WithPriceOne_EarnsOnePerLog()
        {
            Wallet wallet = new Wallet();
            LogInventory inventory = new LogInventory(20);
            inventory.Add(10);

            int earned = Economy.SellAll(wallet, inventory, 1);

            Assert.AreEqual(10, earned);
            Assert.AreEqual(10, wallet.Money);
        }
    }

    public sealed class ChopMathTests
    {
        [Test]
        public void Amount_StopsAtFreeSpace()
        {
            Assert.AreEqual(3, ChopMath.Amount(5, 30, 3));
        }

        [Test]
        public void Amount_StopsAtRemainingLogs()
        {
            Assert.AreEqual(2, ChopMath.Amount(5, 2, 20));
        }

        [Test]
        public void Amount_WhenFull_IsZero()
        {
            Assert.AreEqual(0, ChopMath.Amount(5, 30, 0));
        }

        [Test]
        public void Amount_WithNoDamage_IsZero()
        {
            Assert.AreEqual(0, ChopMath.Amount(0, 30, 20));
        }
    }
}
