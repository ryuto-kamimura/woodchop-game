using UnityEngine;

namespace WoodChop
{
    /// <summary>ショップの価格計算。仕様は docs/mvp.md「7. 能力」。</summary>
    public static class ShopMath
    {
        /// <summary>初期コスト × 成長率^レベル。</summary>
        public static int Cost(int basePrice, float priceGrowth, int level)
        {
            int safeLevel = Mathf.Max(0, level);
            return Mathf.RoundToInt(basePrice * Mathf.Pow(priceGrowth, safeLevel));
        }
    }
}
