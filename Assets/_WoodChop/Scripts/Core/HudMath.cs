using UnityEngine;

namespace WoodChop
{
    /// <summary>HUD の伐採率の計算。純粋 C# なので EditMode でテストする。</summary>
    public static class HudMath
    {
        /// <summary>島全体のうち、倒した木の割合（0〜1）。</summary>
        public static float FelledRatio(int total, int remaining)
        {
            if (total <= 0)
            {
                return 0f;
            }

            int felled = Mathf.Clamp(total - remaining, 0, total);
            return (float)felled / total;
        }

        /// <summary>倒した木の割合を % にする。切り捨てなので、最後の 1 本まで 100 にしない。</summary>
        public static int FelledPercent(int total, int remaining)
        {
            if (total <= 0)
            {
                return 0;
            }

            int felled = Mathf.Clamp(total - remaining, 0, total);
            return felled * 100 / total;
        }
    }
}
