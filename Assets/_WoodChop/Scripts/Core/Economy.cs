namespace WoodChop
{
    /// <summary>売却などの経済処理。MonoBehaviour から切り離してテストできるようにする。</summary>
    public static class Economy
    {
        /// <summary>持っているログをすべて売り、売上を返す。</summary>
        public static int SellAll(Wallet wallet, LogInventory inventory, int pricePerLog)
        {
            int logs = inventory.Clear();
            int earned = logs * pricePerLog;
            wallet.Add(earned);
            return earned;
        }
    }
}
