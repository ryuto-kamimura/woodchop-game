#!/usr/bin/env bash
# Stop the MCP for Unity HTTP server.
set -euo pipefail

if systemctl --user is-active --quiet unity-mcp.service 2>/dev/null; then
  systemctl --user stop unity-mcp.service
  echo "systemd サービス unity-mcp を停止しました。"
  exit 0
fi

PID_FILE="${HOME}/.local/share/unity-mcp/server.pid"
if [[ -f "${PID_FILE}" ]]; then
  kill "$(cat "${PID_FILE}")" 2>/dev/null || true
  rm -f "${PID_FILE}"
  echo "MCP サーバーを停止しました。"
else
  echo "起動中の MCP サーバーは見つかりませんでした。"
fi
