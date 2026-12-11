using System;
using UnityEngine;

namespace WoodChop
{
    /// <summary>島に残っている木の数。0 になったらクリア。</summary>
    public sealed class IslandProgress
    {
        public int Total { get; private set; }
        public int Remaining { get; private set; }
        public bool IsCleared => Total > 0 && Remaining <= 0;

        public event Action Changed;

        public void Register(int count)
        {
            if (count <= 0)
            {
                return;
            }

            Total += count;
            Remaining += count;
            Changed?.Invoke();
        }

        public void NotifyFelled()
        {
            if (Remaining <= 0)
            {
                return;
            }

            Remaining--;
            Changed?.Invoke();
        }
    }
}
