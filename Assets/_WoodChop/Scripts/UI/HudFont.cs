using UnityEngine;

namespace WoodChop
{
    /// <summary>日本語を表示するための OS フォント。HUD とショップで共有する。</summary>
    public static class HudFont
    {
        private static Font _font;

        public static Font Get()
        {
            if (_font == null)
            {
                _font = Font.CreateDynamicFontFromOSFont(
                    new[] { "Yu Gothic UI", "Meiryo", "MS Gothic", "Arial" },
                    24);
            }

            return _font;
        }
    }
}
