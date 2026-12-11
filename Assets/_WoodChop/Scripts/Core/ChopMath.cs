using UnityEngine;

namespace WoodChop
{
    /// <summary>
    /// 1 回の攻撃で取れるログ量を求める。
    /// 木の残り HP と運搬の空きを超えないので、切りすぎや持ちすぎが起きない。
    /// </summary>
    public static class ChopMath
    {
        public static int Amount(int damage, int remainingLogs, int freeSpace)
        {
            if (damage <= 0 || remainingLogs <= 0 || freeSpace <= 0)
            {
                return 0;
            }

            return Mathf.Min(damage, Mathf.Min(remainingLogs, freeSpace));
        }
    }
}
