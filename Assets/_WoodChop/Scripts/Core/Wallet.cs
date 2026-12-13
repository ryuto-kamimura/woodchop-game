using System;
using UnityEngine;

namespace WoodChop
{
    /// <summary>所持金。マイナスにはならない。</summary>
    public sealed class Wallet
    {
        public int Money { get; private set; }

        public event Action Changed;

        /// <summary>実際に使った金額。クリア画面の「使った金額」に使う。</summary>
        public event Action<int> Spent;

        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Money += amount;
            Changed?.Invoke();
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || Money < amount)
            {
                return false;
            }

            if (amount == 0)
            {
                return true;
            }

            Money -= amount;
            Spent?.Invoke(amount);
            Changed?.Invoke();
            return true;
        }
    }
}
