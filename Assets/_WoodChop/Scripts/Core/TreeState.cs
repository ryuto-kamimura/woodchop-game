using UnityEngine;

namespace WoodChop
{
    /// <summary>木の HP は、その木から取れるログ量そのもの。</summary>
    public sealed class TreeState
    {
        public int MaxLogs { get; }
        public int RemainingLogs { get; private set; }
        public bool IsFelled => RemainingLogs <= 0;

        public TreeState(int maxLogs)
        {
            MaxLogs = Mathf.Max(1, maxLogs);
            RemainingLogs = MaxLogs;
        }

        /// <summary>与えたダメージ分だけログを減らし、実際に取れた量を返す。</summary>
        public int Chop(int damage)
        {
            if (damage <= 0 || IsFelled)
            {
                return 0;
            }

            int gained = Mathf.Min(damage, RemainingLogs);
            RemainingLogs -= gained;
            return gained;
        }
    }
}
