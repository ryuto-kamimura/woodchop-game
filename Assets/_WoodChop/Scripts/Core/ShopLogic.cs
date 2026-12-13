namespace WoodChop
{
    /// <summary>道具と能力の購入。所持金が足りなければ何も変えない。</summary>
    public static class ShopLogic
    {
        /// <summary>未所持の道具を買って即装備する。</summary>
        public static bool TryBuyTool(Wallet wallet, ToolLoadout loadout, ToolDefinition tool)
        {
            if (wallet == null || loadout == null || tool == null)
            {
                return false;
            }

            if (loadout.IsOwned(tool))
            {
                return false;
            }

            if (!wallet.TrySpend(tool.Price))
            {
                return false;
            }

            loadout.Add(tool, true);
            return true;
        }

        /// <summary>能力を 1 レベル上げる。コストは現在のレベルで決まる。</summary>
        public static bool TryLevelUp(Wallet wallet, AbilityLevels levels, AbilityDefinition ability)
        {
            if (wallet == null || levels == null || ability == null)
            {
                return false;
            }

            int cost = ShopMath.Cost(
                ability.BasePrice,
                ability.PriceGrowth,
                levels.GetLevel(ability.Kind));

            if (!wallet.TrySpend(cost))
            {
                return false;
            }

            levels.LevelUp(ability.Kind);
            return true;
        }
    }
}
