using UnityEngine;

namespace WoodChop
{
    /// <summary>
    /// 能力のレベル。Lv あたりの効果値は AbilityDefinition から受け取り、
    /// ここではレベルと効果の計算だけを扱う。
    /// </summary>
    public sealed class AbilityLevels
    {
        private const int AbilityCount = 4;

        private readonly int[] _levels = new int[AbilityCount];

        public int GetLevel(AbilityKind kind)
        {
            return _levels[(int)kind];
        }

        public void LevelUp(AbilityKind kind)
        {
            _levels[(int)kind]++;
        }

        /// <summary>腕力: 振り間隔の倍率。Lv ごとに perLevel を掛ける。</summary>
        public float SwingMultiplier(float perLevel)
        {
            return Mathf.Pow(perLevel, GetLevel(AbilityKind.SwingSpeed));
        }

        /// <summary>脚力: 移動速度の加算値。</summary>
        public float MoveSpeedBonus(float perLevel)
        {
            return perLevel * GetLevel(AbilityKind.MoveSpeed);
        }

        /// <summary>運搬量: 運搬量の加算値。</summary>
        public int CapacityBonus(int perLevel)
        {
            return perLevel * GetLevel(AbilityKind.Capacity);
        }

        /// <summary>目利き: ログ単価の加算値。</summary>
        public int LogPriceBonus(int perLevel)
        {
            return perLevel * GetLevel(AbilityKind.LogValue);
        }
    }
}
