#!/usr/bin/env bash
# Start the MCP for Unity HTTP server in WSL (systemd user service preferred).
set -euo pipefail

PORT="${UNITY_MCP_PORT:-8080}"

if curl -sf "http://127.0.0.1:${PORT}/health" >/dev/null 2>&1; then
  echo "MCP サーバーは既に起動しています (port ${PORT})。"
  exit 0
fi

if systemctl --user list-unit-files 2>/dev/null | grep -q '^unity-mcp.service'; then
  systemctl --user start unity-mcp.service
  echo "systemd サービス unity-mcp を起動しました。"
else
  BIN="${HOME}/.local/bin/mcp-for-unity"
  if [[ ! -x "${BIN}" ]]; then
    echo "mcp-for-unity が見つかりません。インストールします..." >&2
    export PATH="${HOME}/.local/bin:${PATH}"
    uv tool install mcpforunityserver==10.3.0
  fi
  LOG_DIR="${HOME}/.local/share/unity-mcp"
  mkdir -p "${LOG_DIR}"
  nohup "${BIN}" --transport http --http-host 0.0.0.0 --http-port "${PORT}" \
    >"${LOG_DIR}/server.log" 2>&1 &
  echo $! >"${LOG_DIR}/server.pid"
  echo "MCP サーバーを起動しました (PID $(cat "${LOG_DIR}/server.pid"), log ${LOG_DIR}/server.log)。"
fi

for _ in $(seq 1 20); do
  if curl -sf "http://127.0.0.1:${PORT}/health" >/dev/null 2>&1; then
    echo "OK: http://127.0.0.1:${PORT}/health"
    exit 0
  fi
  sleep 0.5
done

echo "起動確認に失敗しました。ログを確認してください。" >&2
exit 1
