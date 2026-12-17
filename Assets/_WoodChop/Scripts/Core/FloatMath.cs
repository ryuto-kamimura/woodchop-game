using System;

namespace WoodChop
{
    /// <summary>
    /// 計算クラスが使う丸めと大小比較。
    /// このフォルダは Unity を参照しないため、Mathf の代わりに置く。
    /// </summary>
    internal static class FloatMath
    {
        public static int Max(int a, int b)
        {
            return a > b ? a : b;
        }

        public static float Max(float a, float b)
        {
            return a > b ? a : b;
        }

        public static int Min(int a, int b)
        {
            return a < b ? a : b;
        }

        public static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        public static float Pow(float value, int exponent)
        {
            return (float)Math.Pow(value, exponent);
        }

        public static int RoundToInt(float value)
        {
            return (int)Math.Round(value, MidpointRounding.AwayFromZero);
        }

        public static int FloorToInt(float value)
        {
            return (int)Math.Floor(value);
        }
    }
}
