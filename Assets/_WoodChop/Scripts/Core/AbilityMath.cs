using UnityEngine;

namespace WoodChop
{
    /// <summary>能力の効果値を求める。</summary>
    public static class AbilityMath
    {
        /// <summary>振り間隔の下限。これ以上速くはならない。</summary>
        public const float MinSwingInterval = 0.2f;

        public static float SwingInterval(float baseInterval, float multiplier)
        {
            return Mathf.Max(MinSwingInterval, baseInterval * multiplier);
        }
    }
}
