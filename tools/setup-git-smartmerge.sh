#!/usr/bin/env bash
# Configure UnityYAMLMerge (SmartMerge) for this repository (WSL git).
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

MERGE_EXE="$(ls -d /mnt/[c-z]/unity/*/Editor/Data/Tools/UnityYAMLMerge.exe 2>/dev/null | sort -V | tail -1 || true)"
if [[ -z "${MERGE_EXE}" ]]; then
  echo "UnityYAMLMerge.exe が見つかりません。Unity のインストール先を確認してください。" >&2
  exit 1
fi

git -C "${PROJECT_DIR}" config merge.unityyamlmerge.name "Unity SmartMerge"
git -C "${PROJECT_DIR}" config merge.unityyamlmerge.driver "\"${MERGE_EXE}\" merge -p %O %B %A %A"
git -C "${PROJECT_DIR}" config core.fileMode false
git -C "${PROJECT_DIR}" config core.autocrlf false

echo "SmartMerge を設定しました:"
echo "  ${MERGE_EXE}"
