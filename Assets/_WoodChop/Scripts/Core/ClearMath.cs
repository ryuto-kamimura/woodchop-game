using UnityEngine;

namespace WoodChop
{
    /// <summary>クリア画面の表示計算。</summary>
    public static class ClearMath
    {
        /// <summary>秒を「分:秒」にする。例: 65.9 → 1:05。</summary>
        public static string FormatTime(float seconds)
        {
            int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int minutes = totalSeconds / 60;
            int rest = totalSeconds % 60;
            return minutes + ":" + rest.ToString("00");
        }
    }
}
