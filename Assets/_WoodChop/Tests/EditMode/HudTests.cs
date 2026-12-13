using NUnit.Framework;

namespace WoodChop.Tests
{
    public sealed class HudMathTests
    {
        [Test]
        public void FelledRatio_AllRemaining_IsZero()
        {
            Assert.AreEqual(0f, HudMath.FelledRatio(30, 30), 0.0001f);
        }

        [Test]
        public void FelledRatio_NoneRemaining_IsOne()
        {
            Assert.AreEqual(1f, HudMath.FelledRatio(30, 0), 0.0001f);
        }

        [Test]
        public void FelledRatio_NoTrees_IsZero()
        {
            Assert.AreEqual(0f, HudMath.FelledRatio(0, 0), 0.0001f);
        }

        [Test]
        public void FelledRatio_Partial()
        {
            Assert.AreEqual(0.3f, HudMath.FelledRatio(30, 21), 0.0001f);
        }

        [Test]
        public void FelledRatio_RemainingAboveTotal_ClampsToZero()
        {
            Assert.AreEqual(0f, HudMath.FelledRatio(30, 40), 0.0001f);
        }

        [Test]
        public void FelledRatio_NegativeRemaining_ClampsToOne()
        {
            Assert.AreEqual(1f, HudMath.FelledRatio(30, -5), 0.0001f);
        }

        [Test]
        public void FelledPercent_AllRemaining_IsZero()
        {
            Assert.AreEqual(0, HudMath.FelledPercent(30, 30));
        }

        [Test]
        public void FelledPercent_OneFelled_IsThree()
        {
            Assert.AreEqual(3, HudMath.FelledPercent(30, 29));
        }

        [Test]
        public void FelledPercent_NineFelled_IsThirty()
        {
            Assert.AreEqual(30, HudMath.FelledPercent(30, 21));
        }

        [Test]
        public void FelledPercent_TwentyOneFelled_IsSeventy()
        {
            Assert.AreEqual(70, HudMath.FelledPercent(30, 9));
        }

        [Test]
        public void FelledPercent_NoneRemaining_IsHundred()
        {
            Assert.AreEqual(100, HudMath.FelledPercent(30, 0));
        }

        [Test]
        public void FelledPercent_NoTrees_IsZero()
        {
            Assert.AreEqual(0, HudMath.FelledPercent(0, 0));
        }
    }
}
