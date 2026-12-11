using System;
using UnityEngine;

namespace WoodChop
{
    /// <summary>所持金。マイナスにはならない。</summary>
    public sealed class Wallet
    {
        public int Money { get; private set; }

        public event Action Changed;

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
            Changed?.Invoke();
            return true;
        }
    }
}
