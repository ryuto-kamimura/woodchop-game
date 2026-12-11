using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using MCPForUnity.Editor.Services;
using UnityEditor;
using UnityEngine;

namespace WoodChop.EditorTools
{
    /// <summary>
    /// Unity 起動時に MCP for Unity へ自動接続する。
    /// WSL の MCP サーバー (127.0.0.1:8080) に Windows 側から localhost 転送で接続する。
    /// </summary>
    [InitializeOnLoad]
    internal static class AiDevBootstrap
    {
        private const string SessionKey = "WoodChop.AiDevBootstrap.Done";
        private const string Host = "127.0.0.1";
        private const int Port = 8080;

        static AiDevBootstrap()
        {
            if (Application.isBatchMode) return;
            if (SessionState.GetBool(SessionKey, false)) return;
            SessionState.SetBool(SessionKey, true);
            EditorApplication.delayCall += ConnectWhenReady;
        }

        private static void ConnectWhenReady()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += ConnectWhenReady;
                return;
            }

            _ = ConnectAsync();
        }

        private static async Task ConnectAsync()
        {
            try
            {
                if (MCPServiceLocator.Bridge.IsRunning)
                {
                    return;
                }

                if (!IsServerReachable())
                {
                    Debug.Log("[WoodChop] MCP サーバー (127.0.0.1:8080) に接続できません。WSL の unity-mcp を確認してください。");
                    return;
                }

                bool ok = await MCPServiceLocator.Bridge.StartAsync();
                if (ok)
                {
                    Debug.Log("[WoodChop] Unity MCP に自動接続しました。");
                }
                else
                {
                    Debug.LogWarning("[WoodChop] Unity MCP への自動接続に失敗しました。Window > MCP for Unity から Connect してください。");
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[WoodChop] MCP 自動接続で例外が発生しました: {e.Message}");
            }
        }

        private static bool IsServerReachable()
        {
            try
            {
                using var client = new TcpClient();
                var result = client.BeginConnect(Host, Port, null, null);
                if (!result.AsyncWaitHandle.WaitOne(500))
                {
                    return false;
                }

                client.EndConnect(result);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
