#!/usr/bin/env bash
# Launch the Unity Editor (GUI) for this project from WSL.
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PROJECT_WIN="$(wslpath -w "$PROJECT_DIR")"

UNITY_EXE="$(ls -d /mnt/[c-z]/unity/*/Editor/Unity.exe 2>/dev/null | sort -V | tail -1 || true)"
if [[ -z "${UNITY_EXE}" ]]; then
  echo "Unity Editor が見つかりません。Unity Hub からプロジェクトを開いてください。" >&2
  exit 1
fi

echo "Unity:   ${UNITY_EXE}"
echo "Project: ${PROJECT_WIN}"

mkdir -p "${PROJECT_DIR}/Logs"
nohup "${UNITY_EXE}" -projectPath "${PROJECT_WIN}" >"${PROJECT_DIR}/Logs/unity-launch.log" 2>&1 &
disown
echo "起動しました。Unity が開いたら Window > MCP for Unity で Connect を押してください。"
