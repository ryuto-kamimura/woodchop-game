using System;
using UnityEngine;

namespace WoodChop
{
    /// <summary>運搬中のログ。運搬量を超えて持つことはできない。</summary>
    public sealed class LogInventory
    {
        public int Capacity { get; private set; }
        public int Logs { get; private set; }
        public int FreeSpace => Capacity - Logs;
        public bool IsFull => FreeSpace <= 0;

        public event Action Changed;

        public LogInventory(int capacity)
        {
            Capacity = Mathf.Max(0, capacity);
        }

        /// <summary>空きの分だけ追加し、実際に追加できた量を返す。</summary>
        public int Add(int amount)
        {
            if (amount <= 0)
            {
                return 0;
            }

            int added = Mathf.Min(amount, FreeSpace);
            if (added <= 0)
            {
                return 0;
            }

            Logs += added;
            Changed?.Invoke();
            return added;
        }

        /// <summary>すべて取り出して 0 に戻す。取り出した量を返す。</summary>
        public int Clear()
        {
            if (Logs == 0)
            {
                return 0;
            }

            int cleared = Logs;
            Logs = 0;
            Changed?.Invoke();
            return cleared;
        }

        /// <summary>運搬量の強化で使う。</summary>
        public void SetCapacity(int capacity)
        {
            Capacity = Mathf.Max(0, capacity);
            if (Logs > Capacity)
            {
                Logs = Capacity;
            }

            Changed?.Invoke();
        }
    }
}
