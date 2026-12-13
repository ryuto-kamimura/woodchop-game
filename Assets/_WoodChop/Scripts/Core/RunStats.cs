using UnityEngine;

namespace WoodChop
{
    /// <summary>1 回のプレイの記録。クリア画面に出すタイム・獲得ログ・使った金額。</summary>
    public sealed class RunStats
    {
        public float ElapsedSeconds { get; private set; }
        public int LogsGained { get; private set; }
        public int MoneySpent { get; private set; }

        /// <summary>経過時間を進める。クリア後は呼ばない。</summary>
        public void Advance(float deltaSeconds)
        {
            if (deltaSeconds <= 0f)
            {
                return;
            }

            ElapsedSeconds += deltaSeconds;
        }

        public void AddLogs(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            LogsGained += amount;
        }

        public void AddSpent(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            MoneySpent += amount;
        }
    }
}
