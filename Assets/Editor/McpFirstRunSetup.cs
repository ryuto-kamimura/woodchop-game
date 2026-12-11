using UnityEditor;
using UnityEngine;

namespace WoodChop.EditorTools
{
    /// <summary>
    /// MCP for Unity をこのプロジェクトの運用（HTTP Local / localhost:8080）に合わせる。
    /// 初回セットアップ時に一度だけ実行すればよい。
    /// </summary>
    internal static class McpFirstRunSetup
    {
        [MenuItem("Tools/WoodChop/MCP 設定を適用")]
        public static void Apply()
        {
            EditorPrefs.SetBool("MCPForUnity.UseHttpTransport", true);
            EditorPrefs.SetString("MCPForUnity.HttpTransportScope", "local");
            EditorPrefs.SetString("MCPForUnity.HttpUrl", "http://127.0.0.1:8080");

            // 初回ウィザードを閉じ、Unity 側でサーバーを自動起動しない。
            EditorPrefs.SetBool("MCPForUnity.SetupCompleted", true);
            EditorPrefs.SetBool("MCPForUnity.SetupDismissed", true);
            EditorPrefs.SetBool("MCPForUnity.AutoStartOnLoad", false);

            Debug.Log("[WoodChop] MCP 設定を適用しました (HTTP Local / http://127.0.0.1:8080)。");
        }
    }
}
