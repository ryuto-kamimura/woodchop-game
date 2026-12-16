using UnityEngine;

namespace WoodChop
{
    /// <summary>ショップの価格計算。仕様は docs/game.md の「能力」。</summary>
    public static class ShopMath
    {
        /// <summary>初期コスト × 成長率^レベル。</summary>
        public static int Cost(int basePrice, float priceGrowth, int level)
        {
            int safeLevel = Mathf.Max(0, level);
            return Mathf.RoundToInt(basePrice * Mathf.Pow(priceGrowth, safeLevel));
        }

        /// <summary>
        /// 購入ボタンの表示。買えないときは不足額ではなく、必要な金額を出す。
        /// 所持金と同額のときは買える。
        /// </summary>
        public static string PurchaseLabel(string buyVerb, int price, int money, bool owned)
        {
            if (owned)
            {
                return "購入済み";
            }

            if (money >= price)
            {
                return buyVerb + " $" + price;
            }

            return "必要 $" + price;
        }
    }
}
