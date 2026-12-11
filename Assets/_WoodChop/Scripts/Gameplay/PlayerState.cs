using System;
using UnityEngine;

namespace WoodChop
{
    /// <summary>
    /// プレイヤーのお金・運搬中のログ・島の進行をまとめて持つ。
    /// HUD と売り場はこのコンポーネントだけを見ればよい。
    /// </summary>
    public sealed class PlayerState : MonoBehaviour
    {
        [SerializeField] private EconomyConfig config;
        [SerializeField] private int fallbackCapacity = 20;
        [SerializeField] private int fallbackLogPrice = 2;

        private Wallet _wallet;
        private LogInventory _inventory;
        private IslandProgress _progress;

        public Wallet Wallet => _wallet;
        public LogInventory Inventory => _inventory;
        public IslandProgress Progress => _progress;

        public int LogPrice => config != null ? config.LogPrice : fallbackLogPrice;

        public event Action Changed;

        private void Awake()
        {
            int capacity = config != null ? config.InitialCapacity : fallbackCapacity;
            _wallet = new Wallet();
            _inventory = new LogInventory(capacity);
            _progress = new IslandProgress();

            _wallet.Changed += RaiseChanged;
            _inventory.Changed += RaiseChanged;
            _progress.Changed += RaiseChanged;
        }

        private void OnDestroy()
        {
            if (_wallet == null)
            {
                return;
            }

            _wallet.Changed -= RaiseChanged;
            _inventory.Changed -= RaiseChanged;
            _progress.Changed -= RaiseChanged;
        }

        /// <summary>持っているログをすべて売り、売上を返す。</summary>
        public int SellAll()
        {
            return Economy.SellAll(_wallet, _inventory, LogPrice);
        }

        private void RaiseChanged()
        {
            Changed?.Invoke();
        }
    }
}
