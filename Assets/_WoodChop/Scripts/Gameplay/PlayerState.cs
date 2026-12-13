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
        [SerializeField] private int fallbackLogPrice = 1;

        private Wallet _wallet;
        private LogInventory _inventory;
        private IslandProgress _progress;
        private RunStats _stats;
        private int _logPriceBonus;

        public Wallet Wallet => _wallet;
        public LogInventory Inventory => _inventory;
        public IslandProgress Progress => _progress;
        public RunStats Stats => _stats;

        public int LogPrice => (config != null ? config.LogPrice : fallbackLogPrice) + _logPriceBonus;
        public int LogPriceBonus => _logPriceBonus;

        public event Action Changed;

        /// <summary>目利きなどで増えるログ単価のボーナス。マイナスにはしない。</summary>
        public void SetLogPriceBonus(int bonus)
        {
            _logPriceBonus = Mathf.Max(0, bonus);
        }

        private void Awake()
        {
            int capacity = config != null ? config.InitialCapacity : fallbackCapacity;
            _wallet = new Wallet();
            _inventory = new LogInventory(capacity);
            _progress = new IslandProgress();
            _stats = new RunStats();

            _wallet.Changed += RaiseChanged;
            _wallet.Spent += OnSpent;
            _inventory.Changed += RaiseChanged;
            _progress.Changed += RaiseChanged;
        }

        /// <summary>クリアするまでタイムを進める。</summary>
        private void Update()
        {
            if (_stats != null && _progress != null && !_progress.IsCleared)
            {
                _stats.Advance(Time.deltaTime);
            }
        }

        private void OnDestroy()
        {
            if (_wallet == null)
            {
                return;
            }

            _wallet.Changed -= RaiseChanged;
            _wallet.Spent -= OnSpent;
            _inventory.Changed -= RaiseChanged;
            _progress.Changed -= RaiseChanged;
        }

        /// <summary>持っているログをすべて売り、売上を返す。</summary>
        public int SellAll()
        {
            return Economy.SellAll(_wallet, _inventory, LogPrice);
        }

        /// <summary>木から実際に獲得したログを記録する。</summary>
        public void AddLogs(int amount)
        {
            if (_stats != null)
            {
                _stats.AddLogs(amount);
            }
        }

        private void OnSpent(int amount)
        {
            if (_stats != null)
            {
                _stats.AddSpent(amount);
            }
        }

        private void RaiseChanged()
        {
            Changed?.Invoke();
        }
    }
}
