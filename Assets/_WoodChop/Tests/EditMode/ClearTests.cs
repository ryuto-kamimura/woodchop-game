using NUnit.Framework;

namespace WoodChop.Tests
{
    public sealed class RunStatsTests
    {
        [Test]
        public void Advance_AccumulatesElapsedSeconds()
        {
            RunStats stats = new RunStats();

            stats.Advance(0.5f);
            stats.Advance(1.25f);

            Assert.AreEqual(1.75f, stats.ElapsedSeconds, 0.0001f);
        }

        [Test]
        public void Advance_IgnoresNegativeDelta()
        {
            RunStats stats = new RunStats();
            stats.Advance(2f);

            stats.Advance(-1f);

            Assert.AreEqual(2f, stats.ElapsedSeconds, 0.0001f);
        }

        [Test]
        public void AddLogs_Accumulates()
        {
            RunStats stats = new RunStats();

            stats.AddLogs(10);
            stats.AddLogs(5);
            stats.AddLogs(0);

            Assert.AreEqual(15, stats.LogsGained);
        }

        [Test]
        public void AddSpent_Accumulates()
        {
            RunStats stats = new RunStats();

            stats.AddSpent(100);
            stats.AddSpent(50);
            stats.AddSpent(-10);

            Assert.AreEqual(150, stats.MoneySpent);
        }
    }

    public sealed class ClearMathTests
    {
        [Test]
        public void FormatTime_Zero_IsZeroMinute()
        {
            Assert.AreEqual("0:00", ClearMath.FormatTime(0f));
        }

        [Test]
        public void FormatTime_PadsSeconds()
        {
            Assert.AreEqual("1:05", ClearMath.FormatTime(65.9f));
        }

        [Test]
        public void FormatTime_OverTenMinutes()
        {
            Assert.AreEqual("12:00", ClearMath.FormatTime(720f));
        }

        [Test]
        public void FormatTime_Negative_ClampsToZero()
        {
            Assert.AreEqual("0:00", ClearMath.FormatTime(-3f));
        }
    }

    public sealed class WalletSpentTests
    {
        [Test]
        public void TrySpend_RaisesSpentAmount()
        {
            Wallet wallet = new Wallet();
            wallet.Add(100);
            int spent = 0;
            wallet.Spent += amount => spent += amount;

            Assert.IsTrue(wallet.TrySpend(60));

            Assert.AreEqual(60, spent);
            Assert.AreEqual(40, wallet.Money);
        }

        [Test]
        public void TrySpend_WithoutEnoughMoney_DoesNotRaiseSpent()
        {
            Wallet wallet = new Wallet();
            wallet.Add(10);
            bool raised = false;
            wallet.Spent += amount => raised = true;

            Assert.IsFalse(wallet.TrySpend(50));

            Assert.IsFalse(raised);
            Assert.AreEqual(10, wallet.Money);
        }

        [Test]
        public void TrySpend_Zero_DoesNotRaiseSpent()
        {
            Wallet wallet = new Wallet();
            bool raised = false;
            wallet.Spent += amount => raised = true;

            Assert.IsTrue(wallet.TrySpend(0));

            Assert.IsFalse(raised);
        }
    }
}
